using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using RpgEngine.Components;

namespace RpgEngine.Entities;

/// <summary>
/// Base class for any character in the game: player, NPCs, enemies.
/// Holds Stats and Inventory as components. Subclasses handle movement, AI, and rendering.
/// </summary>
public abstract class Character : Entity
{
    public string Name { get; set; }

    /// <summary>Combat and progression stats.</summary>
    public Stats Stats { get; protected set; }

    /// <summary>Items carried by this character.</summary>
    public Inventory Inventory { get; protected set; }

    protected Character(string name)
    {
        Name = name;
        Stats = new Stats();
        Inventory = new Inventory();
    }

    public override void Update(GameTime gameTime) { }
    public override void Draw(GameTime gameTime, SpriteBatch spriteBatch) { }
}
