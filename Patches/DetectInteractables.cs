using Assets.Scripts.Inventory__Items__Pickups.Interactables;

using HarmonyLib;

namespace AutoInteract.Patches;

[HarmonyPatch(typeof(DetectInteractables), nameof(DetectInteractables.Update))]
internal class DetectInteractables_Update_Patch
{
    [HarmonyPostfix]
    public static void DetectInteractables_Update_Postfix(DetectInteractables __instance)
    {
        InteractableService.TryUseInteractable(__instance);
    }
}

[HarmonyPatch(typeof(DetectInteractables), nameof(DetectInteractables.Awake))]
internal class DetectInteractables_Awake_Patch
{
    [HarmonyPostfix]
    public static void DetectInteractables_Awake_Postfix(DetectInteractables __instance)
    {
        if (!ModConfig.IsEnabled)
            return;
        
        if (__instance == null)
            return;
        
        AutoInteract.Logger.LogInfo($"Setting interactable range to {ModConfig.InteractableRange}");
        __instance.interactableRange = ModConfig.InteractableRange;
    }
}