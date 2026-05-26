namespace RpgEngine.Core;

/// <summary>
/// Central constants for the game's virtual resolution.
/// All gameplay and UI code should reference these rather than hardcoding pixel values.
/// The actual window can be any size — Game1 scales the virtual canvas up to fill it.
/// </summary>
public static class GameSettings
{
    /// <summary>Internal render width in pixels. Window size does not affect this.</summary>
    public const int VirtualWidth  = 480;

    /// <summary>Internal render height in pixels. Window size does not affect this.</summary>
    public const int VirtualHeight = 270;
}
