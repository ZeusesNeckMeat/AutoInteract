using Assets.Scripts.Inventory__Items__Pickups.Interactables;

using BepInEx;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;

using HarmonyLib;

namespace AutoInteract;

[BepInPlugin(Constants.GUID, Constants.MODNAME, Constants.VERSION)]
public class AutoInteract : BasePlugin
{
    private static ManualLogSource _logger;
    public static ManualLogSource Logger => _logger;

    public AutoInteract()
    {
        _logger = base.Log;
    }

    public override void Load()
    {
        _logger.LogInfo($"Loading {Constants.MODNAME} v{Constants.VERSION} by {Constants.AUTHOR}");

        var harmony = new Harmony(Constants.GUID);
        harmony.PatchAll();

        ModConfig.Init(Config);
        if (!ModConfig.IsEnabled)
        {
            _logger.LogInfo("AutoInteract is disabled in config. Skipping cache initialization.");
            return;
        }
    }
}