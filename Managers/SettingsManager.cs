using CustomFPS.Properties;
using MelonLoader;

namespace CustomFPS.Managers;

public class SettingsManager
{
    private const string SettingsFileName = $"{MelonBuildInfo.ModName}.cfg";

    private const string SettingsPath = $"UserData/{SettingsFileName}";

    private static readonly MelonPreferences_Category Category;

    private static readonly MelonPreferences_Entry<List<int>> FPSListEntry;

    static SettingsManager()
    {
        Category = MelonPreferences.CreateCategory(MelonBuildInfo.ModName);
        Category.SetFilePath(SettingsPath, false, false);

        FPSListEntry = Category.CreateEntry<List<int>>("CustomFPSList", [75, 480]);
    }

    public static List<int> FPSList
    {
        get => FPSListEntry.Value;
    }
}
