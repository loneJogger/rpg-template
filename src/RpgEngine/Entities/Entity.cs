using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace RpgEngine.Entities;

public abstract class Entity
{
    public Vector2 Position { get; set; }
    public bool IsActive { get; set; } = true;

    public abstract void Update(GameTime gameTime);
    public abstract void Draw(GameTime gameTime, SpriteBatch spriteBatch);
}
