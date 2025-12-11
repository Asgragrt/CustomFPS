using CustomFPS.Managers;
using HarmonyLib;
using Il2Cpp;
using Il2CppAssets.Scripts.Database;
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
        var fps = DataHelper.fps;
        var fsv = __instance.fpsFsv;
        var content = fsv.content;
        var firstChild = content.GetChild(0);
        if (content.childCount >= 1 && content.childCount < __instance.m_Fps.Length)
        {
            var missingItems = __instance.m_Fps.Length - content.childCount;
            for (int i = 0; i < missingItems; i++)
            {
                UnityEngine.Object.Instantiate(firstChild, content);
            }
        }

        for (int i = 0; i < __instance.m_Fps.Length; i++)
        {
            var child = content.GetChild(i);
            var textComponent = child.GetComponent<Text>();
            if (textComponent != null)
            {
                var fpsValue = __instance.m_Fps[i];
                textComponent.text = fpsValue > 0 ? $"{fpsValue} FPS" : "Unlimited";
            }
        }

        Melon<Main>.Logger.Msg($"Current selected fps value: {fps} FPS");
        var index = __instance.m_Fps.ToList().FindIndex(v => v == fps);
        Melon<Main>.Logger.Msg($"Setting selected index to: {string.Join(", ", index)}");
        fsv.Rebuild();
        // TODO fix selected index not applying correctly
    }

    [HarmonyPatch(nameof(GraphicSettingSelect.OnInit))]
    [HarmonyPrefix]
    internal static void Prefix(GraphicSettingSelect __instance)
    {
        Melon<Main>.Logger.Msg("Applying custom FPS settings...");

        IEnumerable<int> fps = [.. SettingsManager.FPSList, .. __instance.m_Fps];
        fps = fps.Distinct().Where(v => v > 0).OrderBy(v => v).Append(-1);

        Melon<Main>.Logger.Msg($"Original fps values");
        foreach (var current in __instance.m_Fps)
        {
            Melon<Main>.Logger.Msg($"{current} FPS");
        }
        Melon<Main>.Logger.Msg("New fps values");
        foreach (var current in fps)
        {
            Melon<Main>.Logger.Msg($"{current} FPS");
        }
        __instance.m_Fps = fps.ToArray();

        Melon<Main>.Logger.Msg($"Source type: {__instance.fpsFsv.sourceType}");
        // foreach (var current in fps)
        // {
        //     __instance.fpsFsv.
        // }
        // __instance.fpsFsv.content.
        // __instance?.fpsFsv.CreateNewCell();
    }
}
