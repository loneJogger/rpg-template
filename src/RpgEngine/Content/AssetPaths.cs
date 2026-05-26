namespace RpgEngine.Content;

/// <summary>
/// Content pipeline asset paths. Pass these to ContentManager.Load&lt;T&gt;() to load assets.
/// Paths are relative to the Content/ directory and omit the .xnb extension.
/// Add new entries here as assets are imported into Content.mgcb.
/// </summary>
public static class AssetPaths
{
    public static class UI
    {
        public const string TitleGraphic = "UI/title_graphic";
        public const string DialogBorder = "UI/dialog_border";
        public const string Font         = "UI/font";           // SpriteFont
    }

    public static class Sprites
    {
        public const string Player = "Sprites/player";
    }

    public static class Tilesets
    {
        public const string Town = "Tilesets/town";
        public const string Cave = "Tilesets/cave";
    }

    public static class Maps
    {
        public const string Town = "Maps/town";
        public const string Cave = "Maps/cave";
        public const string Shop = "Maps/shop";
    }

    public static class SFX
    {
        public const string MenuNav     = "SFX/menu_nav";
        public const string MenuSelect  = "SFX/menu_select";
        public const string MenuCancel  = "SFX/menu_cancel";
        public const string MenuUp      = "SFX/menu_up";
        public const string MenuDown    = "SFX/menu_down";
        public const string GameStart   = "SFX/game_start";
        public const string BattleStart = "SFX/battle_start";
        public const string VoiceOne    = "SFX/voice_one";
        public const string VoiceTwo    = "SFX/voice_two";
    }

    public static class BGM
    {
        public const string Title  = "BGM/title_theme";
        public const string Town   = "BGM/town_theme";
        public const string Battle = "BGM/battle_theme";
    }
}
