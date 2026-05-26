using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace RpgEngine.UI;

/// <summary>
/// Base class for all UI elements: menus, dialog boxes, HUD components.
/// </summary>
public abstract class UIElement
{
    /// <summary>Screen-space position and size of this element.</summary>
    public Rectangle Bounds { get; set; }

    /// <summary>When false, Update and Draw calls should be skipped.</summary>
    public bool IsVisible { get; set; } = true;

    public abstract void Update(GameTime gameTime);

    /// <summary>Assumes SpriteBatch.Begin has already been called by the owning screen.</summary>
    public abstract void Draw(GameTime gameTime, SpriteBatch spriteBatch);
}
