using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.Interactables;

using System;

using Main = AutoInteract.AutoInteract;

namespace AutoInteract;

internal static class InteractableService
{
    public static void TryRegisterInteractable(BaseInteractable interactable)
    {
        try
        {
            if (!ModConfig.IsEnabled)
                return;

            if (!IsInteractableValid(interactable))
                return;

            if (!AvailableInteractables.TryGetType(interactable, out var interactableType))
                return;

            if (!ModConfig.CanAutoInteract(interactableType))
                return;

            InteractableCache.AddInteractable(interactable.GetInstanceID(), interactableType);
        }
        catch (Exception ex)
        {
            Main.Logger.LogError($"Failed to register interactable: {ex}");
        }
    }

    public static void TryUseInteractable(DetectInteractables detector)
    {
        try
        {
            if (!ModConfig.IsEnabled)
                return;

            if (detector == null || detector.WasCollected)
                return;

            if (detector.IsInvoking(nameof(DetectInteractables.TryInteract)))
                return;

            var interactable = detector.currentInteractable;
            if (!IsInteractableValid(interactable))
                return;

            if (!AvailableInteractables.TryGetType(interactable, out var interactableType))
                return;

            if (!ModConfig.CanAutoInteract(interactableType))
                return;

            if (detector.currentInteractable.GetInstanceID() != interactable.GetInstanceID())
                return;

            if (!InteractableCache.HasInteractable(interactable.GetInstanceID()))
                return;

            if (!interactable.isActiveAndEnabled)
                return;

            detector.TryInteract();
            InteractableCache.RemoveInteractable(interactable.GetInstanceID(), interactableType);
        }
        catch (Exception ex)
        {
            Main.Logger.LogError($"Failed to use interactable: {ex}");
        }
    }

    private static bool IsInteractableValid(BaseInteractable interactable)
    {
        return interactable != null
            && !interactable.WasCollected
            && interactable.gameObject != null
            && !interactable.gameObject.WasCollected
            && interactable.gameObject.scene.name == "GeneratedMap";
    }
}