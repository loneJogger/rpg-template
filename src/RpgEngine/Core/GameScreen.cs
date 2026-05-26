using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;

namespace RpgEngine.Core;

public abstract class GameScreen
{
    protected ScreenManager ScreenManager { get; private set; } = null!;

    internal void Initialize(ScreenManager screenManager)
    {
        ScreenManager = screenManager;
    }

    public abstract void LoadContent(ContentManager content);
    public abstract void Update(GameTime gameTime);
    public abstract void Draw(GameTime gameTime, SpriteBatch spriteBatch);

    public virtual void OnEnter() { }
    public virtual void OnExit() { }
}
