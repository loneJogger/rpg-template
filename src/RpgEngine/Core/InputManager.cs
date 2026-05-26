using Microsoft.Xna.Framework.Input;

namespace RpgEngine.Core;

public class InputManager
{
    private KeyboardState _current;
    private KeyboardState _previous;

    public void Update()
    {
        _previous = _current;
        _current = Keyboard.GetState();
    }

    public bool IsDown(Keys key) => _current.IsKeyDown(key);
    public bool WasJustPressed(Keys key) => _current.IsKeyDown(key) && _previous.IsKeyUp(key);
    public bool WasJustReleased(Keys key) => _current.IsKeyUp(key) && _previous.IsKeyDown(key);
}
