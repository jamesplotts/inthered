using System.Collections.Generic;
using HarmonyLib;
using Model;
using TMPro;
using UI.EngineRoster;
using UnityEngine;

namespace InTheRed
{
    [HarmonyPatch(typeof(EngineRosterRow), nameof(EngineRosterRow.Refresh))]
    internal static class RosterColorPatch
    {
        private const float YellowThreshold = 0.20f;
        private const float RedThreshold = 0.10f;

        private static readonly Color YellowColor = new Color(1f, 0.85f, 0.20f, 1f);
        private static readonly Color RedColor = new Color(1f, 0.30f, 0.25f, 1f);

        private static readonly AccessTools.FieldRef<EngineRosterRow, TMP_Text> NameLabel =
            AccessTools.FieldRefAccess<EngineRosterRow, TMP_Text>("nameLabel");

        private static readonly AccessTools.FieldRef<EngineRosterRow, BaseLocomotive> Engine =
            AccessTools.FieldRefAccess<EngineRosterRow, BaseLocomotive>("_engine");

        private static readonly Dictionary<int, (TMP_Text label, Color original)> Originals =
            new Dictionary<int, (TMP_Text label, Color original)>();

        private static void Postfix(EngineRosterRow __instance)
        {
            TMP_Text label = NameLabel(__instance);
            BaseLocomotive engine = Engine(__instance);
            if (label == null || engine == null)
                return;

            int id = label.GetInstanceID();
            if (!Originals.TryGetValue(id, out var entry) || entry.label == null)
            {
                entry = (label, label.color);
                Originals[id] = entry;
            }

            float level = FuelLevel.LowestRatio(engine);
            if (level >= 0f && level < RedThreshold)
                label.color = RedColor;
            else if (level >= 0f && level < YellowThreshold)
                label.color = YellowColor;
            else
                label.color = entry.original;
        }

        internal static void RestoreAll()
        {
            foreach (var entry in Originals.Values)
            {
                if (entry.label != null)
                    entry.label.color = entry.original;
            }
            Originals.Clear();
        }
    }
}
