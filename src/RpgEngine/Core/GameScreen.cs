using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;

namespace RpgEngine.Core;

/// <summary>
/// Base class for all game screens (title, world, battle, menus, etc.).
/// Each screen owns its own content loading, update logic, and rendering.
/// </summary>
public abstract class GameScreen
{
    /// <summary>Reference to the screen manager, available after Initialize is called.</summary>
    protected ScreenManager ScreenManager { get; private set; } = null!;

    internal void Initialize(ScreenManager screenManager)
    {
        ScreenManager = screenManager;
    }

    /// <summary>Load textures, fonts, sounds, and other content needed by this screen.</summary>
    public abstract void LoadContent(ContentManager content);

    /// <summary>Update game logic for this screen. Called once per frame.</summary>
    public abstract void Update(GameTime gameTime);

    /// <summary>Render this screen. SpriteBatch.Begin/End should be called here.</summary>
    public abstract void Draw(GameTime gameTime, SpriteBatch spriteBatch);

    /// <summary>Called when this screen becomes the active screen. Use for setup that depends on prior state.</summary>
    public virtual void OnEnter() { }

    /// <summary>Called when this screen is popped or replaced. Use for cleanup.</summary>
    public virtual void OnExit() { }
}
