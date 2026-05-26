using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace RpgEngine.Entities;

/// <summary>
/// Base class for all game objects that exist in the world: characters, NPCs, interactive objects.
/// </summary>
public abstract class Entity
{
    /// <summary>World-space position in pixels.</summary>
    public Vector2 Position { get; set; }

    /// <summary>Inactive entities are skipped by update and draw loops.</summary>
    public bool IsActive { get; set; } = true;

    public abstract void Update(GameTime gameTime);
    public abstract void Draw(GameTime gameTime, SpriteBatch spriteBatch);
}
