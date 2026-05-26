using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace RpgEngine.UI;

/// <summary>
/// A stack of Menus within a single screen. Used for nested menus (e.g. inventory → use/equip/drop)
/// without pushing a whole new GameScreen. Only the top menu receives input.
/// Cancel automatically pops back to the parent menu.
/// </summary>
public class MenuStack
{
    private readonly List<Menu> _menus = new();

    /// <summary>The currently active (top) menu.</summary>
    public Menu Active => _menus[^1];

    /// <summary>
    /// Read-only view of the full stack. Useful for screens that need to draw
    /// multiple panels simultaneously (e.g. always showing the root nav menu).
    /// </summary>
    public IReadOnlyList<Menu> Stack => _menus;

    /// <summary>Invoked when cancel is pressed while the root menu is active.</summary>
    public Action? OnRootCancel { get; set; }

    public MenuStack(Menu root)
    {
        WireCancel(root);
        _menus.Add(root);
    }

    /// <summary>Pushes a new menu onto the stack, making it the active menu.</summary>
    public void Push(Menu menu)
    {
        WireCancel(menu);
        _menus.Add(menu);
    }

    /// <summary>Pops the active menu. If already at the root, invokes OnRootCancel.</summary>
    public void Pop()
    {
        if (_menus.Count > 1)
            _menus.RemoveAt(_menus.Count - 1);
        else
            OnRootCancel?.Invoke();
    }

    /// <summary>Forwards update to the active menu.</summary>
    public void Update(GameTime gameTime) => Active.Update(gameTime);

    /// <summary>Draws the active menu.</summary>
    public void Draw(GameTime gameTime, SpriteBatch spriteBatch) => Active.Draw(gameTime, spriteBatch);

    // Hooks the menu's OnCancel into this stack's Pop so cancel navigation
    // flows through the stack automatically without MenuStack needing its own input handling.
    private void WireCancel(Menu menu) => menu.OnCancel = Pop;
}
