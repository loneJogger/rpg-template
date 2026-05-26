using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using MonoGame.Extended.Graphics;
using RpgEngine.Content;
using RpgEngine.Core;

namespace RpgEngine.UI;

/// <summary>
/// Displays a bordered dialog box that can show either scrolling text or a menu.
/// Position and size are set via Bounds. Call LoadContent before Show methods.
/// </summary>
public class DialogBox : UIElement
{
    /// <summary>Size of each corner/edge tile in the 24x24 nine-patch border image.</summary>
    private const int TileSize = 8;

    private ContentManager? _content;
    private SpriteFont? _font;
    private Texture2D? _pixel;
    private NinePatch? _border;
    private DialogMode _mode;
    private Menu? _menu;
    private TextScroll? _textScroll;
    private InputManager? _input;

    /// <summary>True while the dialog box is visible and processing input.</summary>
    public bool Active { get; private set; }

    /// <summary>Loads the border texture, font, and background pixel.</summary>
    public void LoadContent(ContentManager content, InputManager input)
    {
        _content = content;
        _input   = input;

        var borderTexture = content.Load<Texture2D>(AssetPaths.UI.DialogBorder);
        _border = new Texture2DRegion(borderTexture).CreateNinePatch(TileSize);

        _font = content.Load<SpriteFont>(AssetPaths.UI.Font);

        var gds = (IGraphicsDeviceService)content.ServiceProvider.GetService(typeof(IGraphicsDeviceService))!;
        _pixel = new Texture2D(gds.GraphicsDevice, 1, 1);
        _pixel.SetData(new[] { Color.White });
    }

    /// <summary>
    /// Opens the dialog box in text mode with typewriter scrolling.
    /// onComplete is called when the player finishes reading all pages.
    /// </summary>
    public void ShowText(string text, Action? onComplete = null, Action? onBeep = null)
    {
        _textScroll = new TextScroll(text, _font!, InnerBounds, _input!)
        {
            OnComplete = () => { Close(); onComplete?.Invoke(); },
            OnBeep = onBeep,
        };
        _mode = DialogMode.Text;
        Active = true;
    }

    /// <summary>Opens the dialog box in menu mode with the given items.</summary>
    public void ShowMenu(List<MenuItem> items, InputManager input, Action? onNavigate = null)
    {
        _menu = new Menu(items, input) { Bounds = InnerBounds, OnNavigate = onNavigate };
        _menu.LoadContent(_content!);
        _mode = DialogMode.Menu;
        Active = true;
    }

    /// <summary>Closes the dialog box and clears its content.</summary>
    public void Close()
    {
        Active      = false;
        _menu       = null;
        _textScroll = null;
    }

    public override void Update(GameTime gameTime)
    {
        if (!Active) return;

        switch (_mode)
        {
            case DialogMode.Text:
                _textScroll?.Update(gameTime);
                break;
            case DialogMode.Menu:
                _menu?.Update(gameTime);
                break;
        }
    }

    public override void Draw(GameTime gameTime, SpriteBatch spriteBatch)
    {
        if (!Active || !IsVisible || _pixel == null || _border == null) return;

        // Solid black background behind the border
        spriteBatch.Draw(_pixel, Bounds, Color.Black);

        // Nine-patch border stretches to fill Bounds with sharp corners
        spriteBatch.Draw(_border, Bounds, Color.White);

        switch (_mode)
        {
            case DialogMode.Text:
                _textScroll?.Draw(gameTime, spriteBatch);
                break;
            case DialogMode.Menu:
                _menu?.Draw(gameTime, spriteBatch);
                break;
        }
    }

    /// <summary>The drawable area inside the border tiles.</summary>
    private Rectangle InnerBounds => new(
        Bounds.X + TileSize,
        Bounds.Y + TileSize,
        Bounds.Width  - TileSize * 2,
        Bounds.Height - TileSize * 2
    );
}

/// <summary>Controls what the dialog box is currently displaying.</summary>
public enum DialogMode
{
    Text,
    Menu
}
