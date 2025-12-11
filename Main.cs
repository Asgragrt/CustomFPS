using CustomFPS.Properties;
using MelonLoader;

namespace CustomFPS;

public class Main : MelonMod
{
    public override void OnInitializeMelon()
    {
        LoggerInstance.Msg($"{MelonBuildInfo.ModName} has loaded correctly!");
    }
}
