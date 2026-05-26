using RpgEngine.Entities;

namespace RpgEngine.Items;

/// <summary>
/// Base class for all items. Concrete item types (consumables, equipment, key items)
/// inherit from this and implement Use().
/// </summary>
public abstract class Item
{
    public string Name { get; set; }
    public string Description { get; set; }

    /// <summary>Gold value used by shops for buy/sell pricing.</summary>
    public int Value { get; set; }

    protected Item(string name, string description, int value)
    {
        Name = name;
        Description = description;
        Value = value;
    }

    /// <summary>Apply this item's effect to the target character.</summary>
    public abstract void Use(Character target);
}
