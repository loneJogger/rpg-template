using Microsoft.Xna.Framework.Input;

namespace RpgEngine.Core;

/// <summary>
/// Tracks keyboard state across frames to support held-key and just-pressed queries.
/// Updated once per frame by ScreenManager before the active screen's Update.
/// </summary>
public class InputManager
{
    private KeyboardState _current;
    private KeyboardState _previous;

    /// <summary>Captures the current frame's keyboard state. Called automatically by ScreenManager.</summary>
    public void Update()
    {
        _previous = _current;
        _current = Keyboard.GetState();
    }

    /// <summary>Returns true while the key is held down.</summary>
    public bool IsDown(Keys key) => _current.IsKeyDown(key);

    /// <summary>Returns true only on the frame the key was first pressed.</summary>
    public bool WasJustPressed(Keys key) => _current.IsKeyDown(key) && _previous.IsKeyUp(key);

    /// <summary>Returns true only on the frame the key was released.</summary>
    public bool WasJustReleased(Keys key) => _current.IsKeyUp(key) && _previous.IsKeyDown(key);
}
