using Assets.Scripts.Managers;

using HarmonyLib;

using Main = AutoInteract.AutoInteract;

namespace AutoInteract.Patches;

[HarmonyPatch(typeof(MapController), nameof(MapController.StartNewMap))]
internal static class MapController_StartNewMap_Patch
{
    [HarmonyPostfix]
    public static void Postfix()
    {
        if (!ModConfig.IsEnabled)
            return;

        if (!MapController.IsFirstStage())
        {
            Main.Logger.LogDebug("MapController.StartNewMap called. Not first stage, skipping cache clear.");
            return;
        }

        Main.Logger.LogDebug("MapController.StartNewMap called. First stage detected, clearing interactable cache.");
        InteractableCache.Clear();
    }
}
