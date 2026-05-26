using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace RpgEngine.Core;

public class ScreenManager
{
    private readonly Stack<GameScreen> _screens = new();
    private readonly Game _game;

    public InputManager Input { get; } = new();

    public ScreenManager(Game game)
    {
        _game = game;
    }

    public void Push(GameScreen screen)
    {
        screen.Initialize(this);
        screen.LoadContent(_game.Content);
        screen.OnEnter();
        _screens.Push(screen);
    }

    public void Pop()
    {
        if (_screens.Count == 0) return;
        _screens.Peek().OnExit();
        _screens.Pop();
    }

    public void Replace(GameScreen screen)
    {
        Pop();
        Push(screen);
    }

    public void Update(GameTime gameTime)
    {
        Input.Update();
        if (_screens.Count > 0)
            _screens.Peek().Update(gameTime);
    }

    public void Draw(GameTime gameTime, SpriteBatch spriteBatch)
    {
        if (_screens.Count > 0)
            _screens.Peek().Draw(gameTime, spriteBatch);
    }
}
