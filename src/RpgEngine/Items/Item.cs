using RpgEngine.Entities;

namespace RpgEngine.Items;

public abstract class Item
{
    public string Name { get; set; }
    public string Description { get; set; }
    public int Value { get; set; }

    protected Item(string name, string description, int value)
    {
        Name = name;
        Description = description;
        Value = value;
    }

    public abstract void Use(Character target);
}
