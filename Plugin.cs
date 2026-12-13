using BepInEx;
using HarmonyLib;

namespace BetterShotgun
{
    [BepInPlugin("HexiBetterShotgun", "HexiBetterShotgun", "0.3.4")]
    [BepInProcess("Lethal Company.exe")]
    public class Plugin : BaseUnityPlugin
    {
        private Harmony h;
        private void Awake()
        {
            // Plugin startup logic
            Logger.LogInfo($"Plugin {Info.Metadata.GUID} is loaded!");
            ShotgunConfig.LoadConfig(Config);
            Logger.LogInfo("Config loaded");

            h = Harmony.CreateAndPatchAll(typeof(ShotgunPatch));
            h.PatchAll(typeof(ShotgunConfig));
        }

        private void OnDestroy()
        {
            h?.UnpatchSelf();
        }
    }
}
