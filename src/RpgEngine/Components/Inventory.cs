using RpgEngine.Items;

namespace RpgEngine.Components;

/// <summary>
/// Holds a character's collection of items.
/// Attached to Character — not inherited.
/// </summary>
public class Inventory
{
    private readonly List<Item> _items = new();

    /// <summary>Read-only view of the current items.</summary>
    public IReadOnlyList<Item> Items => _items;

    /// <summary>Adds an item to the inventory.</summary>
    public void Add(Item item) => _items.Add(item);

    /// <summary>Removes an item from the inventory. Returns false if the item was not found.</summary>
    public bool Remove(Item item) => _items.Remove(item);

    /// <summary>Returns true if the inventory contains the given item.</summary>
    public bool Contains(Item item) => _items.Contains(item);
}
