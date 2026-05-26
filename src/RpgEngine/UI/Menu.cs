using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using RpgEngine.Content;
using RpgEngine.Core;

namespace RpgEngine.UI;

/// <summary>
/// A navigable vertical list of MenuItems. Handles input, selection, and rendering.
/// Confirm: Z or Enter. Cancel: X or Escape. Navigate: Up/Down arrows.
/// </summary>
public class Menu : UIElement
{
    private readonly List<MenuItem> _items;
    private readonly InputManager _input;
    private SpriteFont? _font;
    private int _selectedIndex;
    private int _blinkTick;

    /// <summary>Extra pixels between items, in addition to line height.</summary>
    public int ItemGap { get; set; } = 0;

    /// <summary>When true, Up/Down navigation is disabled. Selection still works.</summary>
    public bool IsStatic { get; set; } = false;

    /// <summary>Invoked when the player navigates up or down.</summary>
    public Action? OnNavigate { get; set; }

    /// <summary>Invoked when the player presses the cancel key.</summary>
    public Action? OnCancel { get; set; }

    /// <summary>The currently highlighted menu item.</summary>
    public MenuItem SelectedItem => _items[_selectedIndex];

    /// <summary>Index of the currently highlighted item.</summary>
    public int SelectedIndex => _selectedIndex;

    public Menu(List<MenuItem> items, InputManager input)
    {
        _items = items;
        _input = input;
    }

    /// <summary>Must be called from the owning screen's LoadContent before this menu is used.</summary>
    public void LoadContent(ContentManager content)
    {
        _font = content.Load<SpriteFont>(AssetPaths.UI.Font);
    }

    public override void Update(GameTime gameTime)
    {
        if (!IsVisible) return;

        _blinkTick++;

        if (!IsStatic)
        {
            if (_input.WasJustPressed(Keys.Up))
            {
                _selectedIndex = (_selectedIndex - 1 + _items.Count) % _items.Count;
                _blinkTick = 0;
                OnNavigate?.Invoke();
            }
            if (_input.WasJustPressed(Keys.Down))
            {
                _selectedIndex = (_selectedIndex + 1) % _items.Count;
                _blinkTick = 0;
                OnNavigate?.Invoke();
            }
        }

        if (_input.WasJustPressed(Keys.Enter) || _input.WasJustPressed(Keys.Z))
        {
            if (SelectedItem.IsEnabled)
                SelectedItem.OnSelect.Invoke();
        }

        if (_input.WasJustPressed(Keys.Escape) || _input.WasJustPressed(Keys.X))
            OnCancel?.Invoke();
    }

    public override void Draw(GameTime gameTime, SpriteBatch spriteBatch)
    {
        if (!IsVisible || _font == null) return;

        int lineHeight = _font.LineSpacing;
        bool cursorVisible = (_blinkTick / 30) % 2 == 0;
        int currentY = Bounds.Y;

        for (int i = 0; i < _items.Count; i++)
        {
            var item = _items[i];
            int itemHeight = item.HeightPx > 0 ? item.HeightPx : lineHeight;
            var itemBounds = new Rectangle(Bounds.X, currentY, Bounds.Width, itemHeight);
            bool isFocused = i == _selectedIndex;

            if (item.DrawItem != null)
            {
                item.DrawItem(spriteBatch, itemBounds, isFocused, cursorVisible);
            }
            else
            {
                var color = item.IsEnabled ? Color.White : Color.Gray;
                string prefix = (isFocused && cursorVisible) ? "> " : "  ";
                spriteBatch.DrawString(_font, prefix + item.Label, new Vector2(itemBounds.X, itemBounds.Y), color);
            }

            currentY += itemHeight + ItemGap;
        }
    }
}
