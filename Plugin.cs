using BepInEx;
using HarmonyLib;
using UnityEngine;

namespace poopooVR.ColorNametag
{
    [BepInPlugin(Guid, PluginName, Version)]
    public sealed class Plugin : BaseUnityPlugin
    {
        public const string Guid = "poopooVR.ColorNametag";
        public const string PluginName = "Color Nametag";
        public const string Version = "1.2.0";

        private Harmony harmony;

        private void OnEnable()
        {
            harmony = new Harmony(Guid);
            harmony.PatchAll(typeof(Plugin).Assembly);

            foreach (VRRig rig in FindObjectsByType<VRRig>(FindObjectsSortMode.None))
                NametagPatches.Refresh(rig);
        }

        private void OnDisable()
        {
            harmony?.UnpatchSelf();
            harmony = null;

            foreach (VRRig rig in FindObjectsByType<VRRig>(FindObjectsSortMode.None))
                NametagPatches.Restore(rig);
        }
    }
}
