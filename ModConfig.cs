using BepInEx.Configuration;

using System.Collections.Generic;

namespace AutoInteract;

internal class ModConfig
{
    private static ConfigEntry<bool> _isEnabled;
    private static readonly Dictionary<InteractableType, ConfigEntry<bool>> _interactableSettings = new();
    private static ConfigEntry<float> _interactableRange;

    public static void Init(ConfigFile config)
    {
        _isEnabled = config.Bind("General", "Is Enabled", true, "Enable or disable the AutoInteract mod.");
        _interactableRange = config.Bind("General", "Interaction Range", 3f, "Maximum distance for interacting with interactables. This is a GLOBAL change, meaning it will affect the interaction range of ALL interactables, including ones not available for auto interaction with this mod.");

        // Dynamically create config entries for each interactable type
        foreach (var interactableType in AvailableInteractables.GetAllTypes())
        {
            var configKey = $"Auto Interact with {interactableType}s";
            var description = $"Allow auto-interacting with {interactableType.ToString().ToLower()}s.";
            var defaultValue = AvailableInteractables.GetDefaultAutoInteractValue(interactableType);

            _interactableSettings[interactableType] = config.Bind(
                "Interactables",
                configKey,
                defaultValue,
                description
            );
        }
    }

    public static bool IsEnabled => _isEnabled.Value;
    public static float InteractableRange => _interactableRange.Value;

    public static bool CanAutoInteract(InteractableType type)
    {
        return _interactableSettings.TryGetValue(type, out var setting) && setting.Value;
    }
}