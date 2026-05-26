namespace RpgEngine.UI;

public class MenuItem
{
    public string Label { get; set; }
    public Action OnSelect { get; set; }
    public bool IsEnabled { get; set; } = true;

    public MenuItem(string label, Action onSelect)
    {
        Label = label;
        OnSelect = onSelect;
    }
}
