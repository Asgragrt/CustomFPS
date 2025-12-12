using CustomFPS.Managers;
using HarmonyLib;
using Il2Cpp;
using Il2CppAssets.Scripts.Database;
using Il2CppAssets.Scripts.PeroTools.Nice.Interface;
using MelonLoader;
using UnityEngine.UI;

namespace CustomFPS.Patches;

[HarmonyPatch(typeof(GraphicSettingSelect))]
internal static class PnlGraphicSettingPatch
{
    [HarmonyPatch(nameof(GraphicSettingSelect.OnInit))]
    [HarmonyPostfix]
    internal static void Postfix(GraphicSettingSelect __instance)
    {
        var availableFps = __instance.m_Fps;
        var fps = DataHelper.fps;
        var fsv = __instance.fpsFsv;
        var content = fsv.content;
        var firstChild = content.GetChild(0);
        if (content.childCount >= 1 && content.childCount < availableFps.Length)
        {
            var missingItems = availableFps.Length - content.childCount;
            for (int i = 0; i < missingItems; i++)
            {
                UnityEngine.Object.Instantiate(firstChild, content);
            }
        }

        for (int i = 0; i < availableFps.Length; i++)
        {
            var child = content.GetChild(i);
            var textComponent = child.GetComponent<Text>();
            if (textComponent != null)
            {
                var fpsValue = availableFps[i];
                textComponent.text = fpsValue > 0 ? $"{fpsValue} FPS" : "Unlimited";
            }
        }

        var index = __instance.m_Fps.ToList().FindIndex(v => v == fps);
        fsv.startIndex.SetResult(index);
        fsv.Rebuild();
    }

    [HarmonyPatch(nameof(GraphicSettingSelect.OnInit))]
    [HarmonyPrefix]
    internal static void Prefix(GraphicSettingSelect __instance)
    {
        IEnumerable<int> fps = [.. SettingsManager.FPSList, .. __instance.m_Fps];
        fps = fps.Distinct().Where(v => v > 0).OrderBy(v => v).Append(-1);
        __instance.m_Fps = fps.ToArray();
    }
}
