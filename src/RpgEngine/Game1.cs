using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using RpgEngine.Core;

namespace RpgEngine;

public class Game1 : Game
{
    private GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch = null!;
    private RenderTarget2D _renderTarget = null!;
    private ScreenManager _screenManager = null!;

    public Game1()
    {
        _graphics = new GraphicsDeviceManager(this);
        _graphics.PreferredBackBufferWidth  = GameSettings.VirtualWidth  * 2;
        _graphics.PreferredBackBufferHeight = GameSettings.VirtualHeight * 2;
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
        Window.AllowUserResizing = true;
    }

    protected override void Initialize()
    {
        _renderTarget  = new RenderTarget2D(GraphicsDevice, GameSettings.VirtualWidth, GameSettings.VirtualHeight);
        _screenManager = new ScreenManager(this);
        base.Initialize();
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);
        _screenManager.Push(new Screens.TitleScreen());
    }

    protected override void Update(GameTime gameTime)
    {
        if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
            Exit();

        _screenManager.Update(gameTime);
        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        // First pass: render game at virtual resolution
        GraphicsDevice.SetRenderTarget(_renderTarget);
        GraphicsDevice.Clear(Color.Black);

        _spriteBatch.Begin(samplerState: SamplerState.PointClamp);
        _screenManager.Draw(gameTime, _spriteBatch);
        _spriteBatch.End();

        // Second pass: scale virtual canvas to window using nearest-neighbour (PointClamp)
        // to keep pixel edges sharp. Finds the largest integer scale that fits,
        // then centres the result with equal bars on each side.
        GraphicsDevice.SetRenderTarget(null);
        GraphicsDevice.Clear(Color.Black);

        _spriteBatch.Begin(samplerState: SamplerState.PointClamp);
        _spriteBatch.Draw(_renderTarget, GetScaledDestination(), Color.White);
        _spriteBatch.End();

        base.Draw(gameTime);
    }

    /// <summary>
    /// Calculates the largest integer-scaled rectangle that fits the current window,
    /// centred with black bars if the aspect ratio doesn't match exactly.
    /// </summary>
    private Rectangle GetScaledDestination()
    {
        int windowWidth  = GraphicsDevice.PresentationParameters.BackBufferWidth;
        int windowHeight = GraphicsDevice.PresentationParameters.BackBufferHeight;

        int scale = Math.Max(1, Math.Min(
            windowWidth  / GameSettings.VirtualWidth,
            windowHeight / GameSettings.VirtualHeight
        ));

        int scaledWidth  = GameSettings.VirtualWidth  * scale;
        int scaledHeight = GameSettings.VirtualHeight * scale;

        return new Rectangle(
            (windowWidth  - scaledWidth)  / 2,
            (windowHeight - scaledHeight) / 2,
            scaledWidth,
            scaledHeight
        );
    }
}
