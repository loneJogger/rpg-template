using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace RpgEngine.UI;

public abstract class UIElement
{
    public Rectangle Bounds { get; set; }
    public bool IsVisible { get; set; } = true;

    public abstract void Update(GameTime gameTime);
    public abstract void Draw(GameTime gameTime, SpriteBatch spriteBatch);
}
