using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;

namespace poopooVR.ColorNametag
{
    internal static class NametagPatches
    {
        private static readonly Dictionary<VRRig, (bool RichText, bool OverrideColorTags)> OriginalSettings =
            new Dictionary<VRRig, (bool, bool)>();

        [HarmonyPatch(typeof(VRRig), nameof(VRRig.SetNameTagText), typeof(string))]
        private static class NameChanged
        {
            private static void Postfix(VRRig __instance)
            {
                Refresh(__instance);
            }
        }

        [HarmonyPatch(typeof(VRRig), nameof(VRRig.SetColor), typeof(Color))]
        private static class ColorChanged
        {
            private static void Postfix(VRRig __instance)
            {
                Refresh(__instance);
            }
        }

        [HarmonyPatch(typeof(VRRig), nameof(VRRig.OnDisable))]
        private static class RigDisabled
        {
            private static void Postfix(VRRig __instance)
            {
                Restore(__instance);
            }
        }

        internal static void Refresh(VRRig rig)
        {
            if (rig == null || rig.isOfflineVRRig || rig.playerText1 == null ||
                !rig.colorInitialized || string.IsNullOrEmpty(rig.playerNameVisible))
                return;

            var nametag = rig.playerText1;
            if (!OriginalSettings.ContainsKey(rig))
                OriginalSettings.Add(rig, (nametag.richText, nametag.overrideColorTags));

            nametag.richText = true;
            nametag.overrideColorTags = false;

            Color color = rig.playerColor;
            string hex = ColorUtility.ToHtmlStringRGB(color);
            string name = $"<color=#{hex}><noparse>{rig.playerNameVisible}</noparse></color>";

            if (color.grayscale < 0.2f)
                name = $"<mark=#FFFFFFB0>{name}</mark>";

            string text = $"{name}\n<color=#FFFFFF>{ColorCode(color.r)}, {ColorCode(color.g)}, {ColorCode(color.b)}</color>";

            if (nametag.text != text)
                nametag.text = text;
        }

        internal static void Restore(VRRig rig)
        {
            if (!OriginalSettings.TryGetValue(rig, out var settings))
                return;

            OriginalSettings.Remove(rig);
            if (rig == null || rig.playerText1 == null)
                return;

            rig.playerText1.richText = settings.RichText;
            rig.playerText1.overrideColorTags = settings.OverrideColorTags;
            rig.playerText1.text = rig.playerNameVisible;
        }

        private static int ColorCode(float channel)
        {
            return Mathf.RoundToInt(Mathf.Clamp01(channel) * 9f);
        }
    }
}
