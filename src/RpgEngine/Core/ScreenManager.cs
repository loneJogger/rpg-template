using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace RpgEngine.Core;

/// <summary>
/// Manages a stack of GameScreens. Only the top screen receives Update and Draw calls.
/// </summary>
public class ScreenManager
{
    private readonly Stack<GameScreen> _screens = new();
    private readonly Game _game;

    /// <summary>Shared input state for all screens.</summary>
    public InputManager Input { get; } = new();

    public ScreenManager(Game game)
    {
        _game = game;
    }

    /// <summary>Pushes a new screen onto the stack, making it the active screen.</summary>
    public void Push(GameScreen screen)
    {
        screen.Initialize(this);
        screen.LoadContent(_game.Content);
        screen.OnEnter();
        _screens.Push(screen);
    }

    /// <summary>Removes the top screen and returns control to the screen below it.</summary>
    public void Pop()
    {
        if (_screens.Count == 0) return;
        _screens.Peek().OnExit();
        _screens.Pop();
    }

    /// <summary>Replaces the top screen with a new one without returning to the screen below.</summary>
    public void Replace(GameScreen screen)
    {
        Pop();
        Push(screen);
    }

    /// <summary>Updates input state then forwards to the active screen.</summary>
    public void Update(GameTime gameTime)
    {
        Input.Update();
        if (_screens.Count > 0)
            _screens.Peek().Update(gameTime);
    }

    /// <summary>Forwards draw call to the active screen.</summary>
    public void Draw(GameTime gameTime, SpriteBatch spriteBatch)
    {
        if (_screens.Count > 0)
            _screens.Peek().Draw(gameTime, spriteBatch);
    }

    /// <summary>Exits the application cleanly.</summary>
    public void ExitGame() => _game.Exit();
}
