namespace RpgEngine.UI;

/// <summary>
/// A single selectable entry in a Menu: a label, a callback, and an enabled state.
/// </summary>
public class MenuItem
{
    public string Label { get; set; }

    /// <summary>Invoked when the player confirms this item.</summary>
    public Action OnSelect { get; set; }

    /// <summary>Disabled items are rendered in grey and cannot be selected.</summary>
    public bool IsEnabled { get; set; } = true;

    public MenuItem(string label, Action onSelect)
    {
        Label = label;
        OnSelect = onSelect;
    }
}
