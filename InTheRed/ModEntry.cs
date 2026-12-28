using System;
using HarmonyLib;
using Railroader.Modding;

namespace InTheRed
{
    public sealed class ModEntry : IModEntryPoint
    {
        internal static IModLogger Log;
        private const string HarmonyId = "jamesplotts.inthered";
        private Harmony _harmony;

        public void OnModLoad(IModContext context)
        {
            Log = context.Log;
            try
            {
                _harmony = new Harmony(HarmonyId);
                _harmony.PatchAll(typeof(ModEntry).Assembly);
                Log.Info("In The Red loaded.");
            }
            catch (Exception ex)
            {
                _harmony?.UnpatchAll(HarmonyId);
                _harmony = null;
                Log.Error("In The Red: patching failed: " + ex);
            }
        }

        public void OnModUnload()
        {
            RosterColorPatch.RestoreAll();
            _harmony?.UnpatchAll(HarmonyId);
            _harmony = null;
            Log = null;
        }
    }
}
