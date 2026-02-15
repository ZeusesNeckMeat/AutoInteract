using Assets.Scripts.Inventory__Items__Pickups.Chests;
using Assets.Scripts.Inventory__Items__Pickups.Interactables;

using Il2CppInterop.Runtime;

using System.Collections.Generic;
using System.Linq;

namespace AutoInteract;

internal static class AvailableInteractables
{
    private static readonly Dictionary<string, InteractableType> _interactableTypes = new()
    {
        { Il2CppType.Of<InteractablePot>().Name, InteractableType.Pot },
        { Il2CppType.Of<InteractableTumbleWeed>().Name, InteractableType.Tumbleweed },
        { Il2CppType.Of<InteractableChest>().Name, InteractableType.Chest },
        { Il2CppType.Of<InteractableShadyGuy>().Name, InteractableType.ShadyGuy },
        { Il2CppType.Of<InteractableShrineBalance>().Name, InteractableType.BaldHead },
        { Il2CppType.Of<InteractableGravestone>().Name, InteractableType.Gravestone },
        { Il2CppType.Of<InteractableShrineChallenge>().Name, InteractableType.ChallengeShrine },
        { Il2CppType.Of<InteractableShrineCursed>().Name, InteractableType.BossCurseShrine },
        { Il2CppType.Of<InteractableShrineGreed>().Name, InteractableType.GreedShrine },
        { Il2CppType.Of<InteractableShrineMagnet>().Name, InteractableType.MagnetShrine },
        { Il2CppType.Of<InteractableShrineMoai>().Name, InteractableType.MoaiShrine },
    };

    private static readonly Dictionary<InteractableType, bool> _defaultAutoInteractValues = new()
    {
        { InteractableType.Pot, true },
        { InteractableType.Tumbleweed, true },
        { InteractableType.Chest, true },
        { InteractableType.ShadyGuy, false },
        { InteractableType.BaldHead, false },
        { InteractableType.Gravestone, false },
        { InteractableType.ChallengeShrine, false },
        { InteractableType.BossCurseShrine, false },
        { InteractableType.GreedShrine, false },
        { InteractableType.MagnetShrine, false },
        { InteractableType.MoaiShrine, false }
    };

    public static HashSet<string> GetAllTypeNames() => _interactableTypes.Keys.ToHashSet();
    public static HashSet<InteractableType> GetAllTypes() => _interactableTypes.Values.ToHashSet();

    public static bool TryGetType(string il2CppTypeName, out InteractableType type) => _interactableTypes.TryGetValue(il2CppTypeName, out type);
    public static bool TryGetType(Il2CppSystem.Type il2CppType, out InteractableType type) => TryGetType(il2CppType?.Name, out type);
    public static bool TryGetType(BaseInteractable interactable, out InteractableType type) => TryGetType(interactable?.GetIl2CppType(), out type);

    public static bool IsSupportedType(string il2CppTypeName) => _interactableTypes.ContainsKey(il2CppTypeName);
    public static bool IsSupportedType(Il2CppSystem.Type il2CppType) => IsSupportedType(il2CppType?.Name);
    public static bool IsSupportedType(BaseInteractable interactable) => IsSupportedType(interactable?.GetIl2CppType());

    public static bool GetDefaultAutoInteractValue(InteractableType type) => _defaultAutoInteractValues.TryGetValue(type, out var value) && value;
}

public enum InteractableType
{
    Pot,
    Tumbleweed,
    Chest,
    ShadyGuy,
    BaldHead,
    Gravestone,
    ChallengeShrine,
    BossCurseShrine,
    GreedShrine,
    MagnetShrine,
    MoaiShrine
}