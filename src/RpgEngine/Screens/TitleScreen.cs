using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using RpgEngine.Audio;
using RpgEngine.Content;
using RpgEngine.Core;
using RpgEngine.UI;

namespace RpgEngine.Screens;

/// <summary>Title screen — shows the main menu. Upper area reserved for title graphic.</summary>
public class TitleScreen : GameScreen
{
    // Lower-left position leaves the upper-right area for the title graphic.
    private const int BoxWidth  = 128;
    private const int BoxHeight = 80;
    private const int BoxBottom = 24;

    private readonly DialogBox _dialog = new();

    public override void LoadContent(ContentManager content)
    {
        _dialog.Bounds = new Rectangle(
            (GameSettings.VirtualWidth - BoxWidth) / 2,
            GameSettings.VirtualHeight - BoxHeight - BoxBottom,
            BoxWidth,
            BoxHeight);

        _dialog.IsVisible = true;
        _dialog.LoadContent(content, ScreenManager.Input);

        var navSound = content.Load<SoundEffect>(AssetPaths.SFX.MenuNav);

        _dialog.ShowMenu(new List<MenuItem>
        {
            new("New Game", () => { }),
            new("Continue", () => { }),
            new("Exit",     () => ScreenManager.ExitGame()),
        }, ScreenManager.Input,
        onNavigate: () => navSound.Play(AudioManager.VolumeSfxSoft, 0f, 0f));
    }

    /// <summary>Called when this screen is pushed onto the stack.</summary>
    public override void OnEnter() { }

    public override void Update(GameTime gameTime) => _dialog.Update(gameTime);

    public override void Draw(GameTime gameTime, SpriteBatch spriteBatch) =>
        _dialog.Draw(gameTime, spriteBatch);
}
