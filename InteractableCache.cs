using System.Collections.Generic;

namespace AutoInteract;

internal static class InteractableCache
{
    // Unified set for O(1) lookups across all types
    private static readonly HashSet<int> _interactables = new();

    // Will likely remove later, but keeping for now in case I want type-specific logic or optimizations
    private static readonly Dictionary<InteractableType, HashSet<int>> _typeSpecificCaches = new();

    public static void AddInteractable(int id, InteractableType interactableType)
    {
        _interactables.Add(id);
        if (!_typeSpecificCaches.ContainsKey(interactableType))
        {
            _typeSpecificCaches[interactableType] = new HashSet<int>();
        }

        _typeSpecificCaches[interactableType].Add(id);
    }

    public static bool RemoveInteractable(int id, InteractableType interactableType)
    {
        _interactables.Remove(id);
        if (_typeSpecificCaches.TryGetValue(interactableType, out var typeCache))
        {
            typeCache.Remove(id);
        }
        return true;
    }

    public static bool HasInteractable(int id) => _interactables.Contains(id);

    public static void Clear()
    {
        _interactables.Clear();
        _typeSpecificCaches.Clear();
    }
}