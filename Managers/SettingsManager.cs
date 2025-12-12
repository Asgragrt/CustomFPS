using CustomFPS.Properties;
using MelonLoader;

namespace CustomFPS.Managers;

public class SettingsManager
{
    private const string SettingsFileName = $"{MelonBuildInfo.ModName}.cfg";

    private const string SettingsPath = $"UserData/{SettingsFileName}";

    private static MelonPreferences_Category Category;

    private static MelonPreferences_Entry<List<int>> FPSListEntry;

    public static List<int> FPSList
    {
        get => FPSListEntry.Value;
    }

    public static void Init()
    {
        Category = MelonPreferences.CreateCategory(MelonBuildInfo.ModName);
        Category.SetFilePath(SettingsPath, false, false);

        FPSListEntry = Category.CreateEntry<List<int>>("CustomFPSList", [75, 480]);
    }
}
