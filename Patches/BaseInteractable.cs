using HarmonyLib;

namespace AutoInteract.Patches;

[HarmonyPatch(typeof(BaseInteractable), nameof(BaseInteractable.Start))]
internal class BaseInteractable_Start_Patch
{
    [HarmonyPostfix]
    public static void BaseInteractable_Start_Postfix(BaseInteractable __instance)
    {
        InteractableService.TryRegisterInteractable(__instance);
    }
}