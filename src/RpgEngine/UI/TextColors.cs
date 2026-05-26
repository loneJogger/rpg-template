using Microsoft.Xna.Framework;

namespace RpgEngine.UI;

/// <summary>
/// Maps color tag names (e.g. {PINK}) to their Color values.
/// Use DEFAULT for plain unstyled text.
/// </summary>
public static class TextColors
{
    /// <summary>Plain text color — white.</summary>
    public static readonly Color Default = Color.White;

    /// <summary>Soft pink for names, highlights.</summary>
    public static readonly Color Pink = new Color(255, 182, 193);

    /// <summary>Mint green for items, pickups.</summary>
    public static readonly Color Mint = new Color(152, 255, 200);

    /// <summary>Icy blue for magic, cold effects.</summary>
    public static readonly Color IcyBlue = new Color(173, 216, 230);

    /// <summary>Deep red for damage, danger.</summary>
    public static readonly Color Bloody = new Color(180, 30, 30);

    /// <summary>
    /// Looks up a tag name and returns its Color, or Default if not found.
    /// Tag names are case-insensitive (e.g. "PINK", "pink", "Pink" all resolve).
    /// </summary>
    public static Color Resolve(string tagName) =>
        tagName.ToUpperInvariant() switch
        {
            "DEFAULT" => Default,
            "PINK"    => Pink,
            "MINT"    => Mint,
            "ICY_BLUE" => IcyBlue,
            "BLOODY"  => Bloody,
            _         => Default,
        };
}
