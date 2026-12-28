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

        private const string YellowHex = "#FFD933";
        private const string RedHex = "#FF4D40";

        private static readonly Color YellowColor = new Color(1f, 0.85f, 0.20f, 1f);
        private static readonly Color RedColor = new Color(1f, 0.30f, 0.25f, 1f);

        private static readonly AccessTools.FieldRef<EngineRosterRow, TMP_Text> NameLabel =
            AccessTools.FieldRefAccess<EngineRosterRow, TMP_Text>("nameLabel");

        private static readonly AccessTools.FieldRef<EngineRosterRow, BaseLocomotive> Engine =
            AccessTools.FieldRefAccess<EngineRosterRow, BaseLocomotive>("_engine");

        private static readonly Dictionary<int, (TMP_Text label, Color original)> Originals =
            new Dictionary<int, (TMP_Text label, Color original)>();

        // Last logged state per engine id: 0 = normal, 1 = yellow, 2 = red.
        private static readonly Dictionary<string, int> LastState = new Dictionary<string, int>();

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
            int state;
            if (level >= 0f && level <= RedThreshold)
            {
                state = 2;
                label.richText = true;
                label.overrideColorTags = false;
                label.text = "<color=" + RedHex + ">" + engine.DisplayName + "</color>";
                label.color = RedColor;
            }
            else if (level >= 0f && level <= YellowThreshold)
            {
                state = 1;
                label.richText = true;
                label.overrideColorTags = false;
                label.text = "<color=" + YellowHex + ">" + engine.DisplayName + "</color>";
                label.color = YellowColor;
            }
            else
            {
                state = 0;
                label.color = entry.original;
            }

            if (!LastState.TryGetValue(engine.id, out int prev) || prev != state)
            {
                LastState[engine.id] = state;
                if (state != 0 || prev != 0)
                {
                    string labelState = state == 2 ? "red" : state == 1 ? "yellow" : "normal";
                    ModEntry.Log?.Info($"In The Red: {engine.DisplayName} -> {labelState} ({level * 100f:0.0}%)");
                }
            }
        }

        internal static void RestoreAll()
        {
            foreach (var entry in Originals.Values)
            {
                if (entry.label != null)
                    entry.label.color = entry.original;
            }
            Originals.Clear();
            LastState.Clear();
        }
    }
}
