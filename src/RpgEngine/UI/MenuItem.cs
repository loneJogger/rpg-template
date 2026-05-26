using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework;

namespace RpgEngine.UI;

/// <summary>
/// A single selectable entry in a Menu: a label, a callback, and an enabled state.
/// Supply DrawItem to override the default text rendering with a custom layout.
/// </summary>
public class MenuItem
{
    /// <summary>Text shown by the default renderer. Ignored when DrawItem is set.</summary>
    public string Label { get; set; }

    /// <summary>Invoked when the player confirms this item.</summary>
    public Action OnSelect { get; set; }

    /// <summary>Disabled items are rendered in grey and cannot be confirmed.</summary>
    public bool IsEnabled { get; set; } = true;

    /// <summary>
    /// Optional custom renderer. When set, replaces the default text draw entirely.
    /// Parameters: spriteBatch, itemBounds, isFocused, cursorVisible.
    /// Use isFocused and cursorVisible together to decide whether to show the cursor.
    /// </summary>
    public Action<SpriteBatch, Rectangle, bool, bool>? DrawItem { get; set; }

    /// <summary>
    /// Height of this item in pixels. 0 falls back to the menu's font line height.
    /// Set this when using DrawItem to render multi-line content.
    /// </summary>
    public int HeightPx { get; set; } = 0;

    public MenuItem(string label, Action onSelect)
    {
        Label = label;
        OnSelect = onSelect;
    }
}
