using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using RpgEngine.Core;

namespace RpgEngine.UI;

/// <summary>A run of characters sharing the same draw color.</summary>
public record TextSegment(string Text, Color Color);

/// <summary>
/// Typewriter-style paged text display. Parses {COLOR} tags, wraps text to pixel
/// width, paginates by line count, and reveals characters one at a time.
/// Call Update each frame and Draw within a SpriteBatch.Begin/End block.
/// </summary>
public class TextScroll
{
    private const int CharsPerSecond = 40;
    private const int FastCharsPerSecond = 200;
    private const int BlinkHalfPeriod = 30; // frames per blink half

    private readonly SpriteFont _font;
    private readonly Rectangle _bounds;
    private readonly InputManager _input;

    // Parsed and laid-out data — pages > lines > segments
    private List<List<List<TextSegment>>> _pages = new();

    // Playback state
    private int _page;
    private int _charCount;
    private float _timer;
    private int _blinkTick;
    private bool _waitingForNext;

    /// <summary>True once the player has advanced past the final page.</summary>
    public bool IsDone { get; private set; }

    /// <summary>Fired each time a new character is revealed (for tick sounds).</summary>
    public Action? OnBeep { get; set; }

    /// <summary>Fired when the player advances past the last page.</summary>
    public Action? OnComplete { get; set; }

    /// <param name="text">Raw text with optional {COLOR} tags.</param>
    /// <param name="font">SpriteFont used for measurement and drawing.</param>
    /// <param name="bounds">Drawable area (text renders inside this rectangle).</param>
    /// <param name="input">InputManager for advance/fast-forward input.</param>
    public TextScroll(string text, SpriteFont font, Rectangle bounds, InputManager input)
    {
        _font   = font;
        _bounds = bounds;
        _input  = input;

        var chars   = ParseTags(text);
        var lines   = Wrap(chars, bounds.Width);
        _pages      = Paginate(lines, bounds.Height / font.LineSpacing);
    }

    /// <summary>Advances the typewriter, handles input for paging and fast-forward.</summary>
    public void Update(GameTime gameTime)
    {
        if (IsDone) return;

        _blinkTick++;

        bool fast = _input.IsDown(Microsoft.Xna.Framework.Input.Keys.Z);

        if (_waitingForNext)
        {
            if (_input.WasJustPressed(Microsoft.Xna.Framework.Input.Keys.Z) ||
                _input.WasJustPressed(Microsoft.Xna.Framework.Input.Keys.Enter))
            {
                AdvancePage();
            }
            return;
        }

        float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;
        float rate = fast ? FastCharsPerSecond : CharsPerSecond;
        _timer += dt * rate;

        int currentTotal = TotalCharsOnPage(_pages[_page]);

        while (_timer >= 1f && _charCount < currentTotal)
        {
            _charCount++;
            _timer -= 1f;
            OnBeep?.Invoke();
        }
        _timer = Math.Min(_timer, 1f);

        if (_charCount >= currentTotal)
        {
            _timer = 0f;
            _waitingForNext = true;
            _blinkTick = 0;
        }
    }

    /// <summary>Draws the current page with typewriter reveal and ▼ page indicator.</summary>
    public void Draw(GameTime gameTime, SpriteBatch spriteBatch)
    {
        if (_pages.Count == 0) return;

        var page = _pages[_page];
        int x = _bounds.X;
        int y = _bounds.Y;
        int revealed = _charCount;

        foreach (var line in page)
        {
            if (revealed <= 0) break;

            int lineX = x;
            foreach (var seg in line)
            {
                if (revealed <= 0) break;

                string visible = revealed >= seg.Text.Length
                    ? seg.Text
                    : seg.Text[..revealed];

                spriteBatch.DrawString(_font, visible, new Vector2(lineX, y), seg.Color);
                lineX   += (int)_font.MeasureString(visible).X;
                revealed -= seg.Text.Length;
            }

            y        += _font.LineSpacing;
            revealed -= 0; // line segments already consumed above
        }

        // ▼ page-advance indicator — blink when waiting
        if (_waitingForNext && !IsDone)
        {
            bool blink = (_blinkTick / BlinkHalfPeriod) % 2 == 0;
            if (blink)
            {
                var indicator = "▼";
                var sz = _font.MeasureString(indicator);
                var pos = new Vector2(
                    _bounds.Right  - sz.X,
                    _bounds.Bottom - sz.Y);
                spriteBatch.DrawString(_font, indicator, pos, TextColors.Default);
            }
        }
    }

    // -------------------------------------------------------------------------
    // Private helpers
    // -------------------------------------------------------------------------

    private void AdvancePage()
    {
        if (_page < _pages.Count - 1)
        {
            _page++;
            _charCount      = 0;
            _timer          = 0f;
            _waitingForNext = false;
            _blinkTick      = 0;
        }
        else
        {
            IsDone = true;
            OnComplete?.Invoke();
        }
    }

    private static int TotalCharsOnPage(List<List<TextSegment>> page) =>
        page.Sum(line => line.Sum(seg => seg.Text.Length));

    // -- Tag parser -----------------------------------------------------------
    // Returns a flat list of (char, Color) pairs by walking the raw string and
    // toggling the active color whenever a {TAG} is encountered.

    private static List<(char Ch, Color Color)> ParseTags(string raw)
    {
        var result = new List<(char, Color)>(raw.Length);
        Color current = TextColors.Default;
        int i = 0;

        while (i < raw.Length)
        {
            if (raw[i] == '{')
            {
                int close = raw.IndexOf('}', i + 1);
                if (close > i)
                {
                    string tag = raw[(i + 1)..close];
                    current = TextColors.Resolve(tag);
                    i = close + 1;
                    continue;
                }
            }
            result.Add((raw[i], current));
            i++;
        }

        return result;
    }

    // -- Word wrapper ---------------------------------------------------------
    // Splits char-color pairs into lines that fit within maxWidthPx pixels.
    // \n\n in the source forces a blank line (page-break hint handled in Paginate).
    // \n forces a line break.

    private List<List<TextSegment>> Wrap(List<(char Ch, Color Color)> chars, int maxWidthPx)
    {
        var lines  = new List<List<TextSegment>>();
        var words  = SplitIntoWords(chars);

        var currentLine  = new List<(char Ch, Color Color)>();
        float currentWidth = 0f;

        foreach (var word in words)
        {
            if (word.Count == 1 && word[0].Ch == '\n')
            {
                lines.Add(MergeSegments(currentLine));
                currentLine  = new();
                currentWidth = 0f;
                continue;
            }

            float wordWidth = MeasureWord(word);

            if (currentLine.Count > 0 && currentWidth + wordWidth > maxWidthPx)
            {
                lines.Add(MergeSegments(currentLine));
                currentLine  = new();
                currentWidth = 0f;
            }

            currentLine.AddRange(word);
            currentWidth += wordWidth;
        }

        if (currentLine.Count > 0)
            lines.Add(MergeSegments(currentLine));

        return lines;
    }

    // Splits the char stream into "words" (runs ending at whitespace) and
    // newline tokens. Spaces are kept attached to the preceding word so that
    // line-start trimming isn't needed.
    private static List<List<(char Ch, Color Color)>> SplitIntoWords(
        List<(char Ch, Color Color)> chars)
    {
        var words   = new List<List<(char, Color)>>();
        var current = new List<(char, Color)>();

        for (int i = 0; i < chars.Count; i++)
        {
            var (ch, col) = chars[i];

            if (ch == '\n')
            {
                if (current.Count > 0) { words.Add(current); current = new(); }
                words.Add(new List<(char, Color)> { ('\n', col) });
                continue;
            }

            current.Add((ch, col));

            // Flush after a space so the space stays with the word before it
            if (ch == ' ') { words.Add(current); current = new(); }
        }

        if (current.Count > 0) words.Add(current);
        return words;
    }

    private float MeasureWord(List<(char Ch, Color Color)> word)
    {
        // Build a plain string — MeasureString doesn't care about color
        var sb = new System.Text.StringBuilder(word.Count);
        foreach (var (ch, _) in word) sb.Append(ch);
        return _font.MeasureString(sb.ToString()).X;
    }

    // Merges consecutive chars of the same color into TextSegment runs.
    private static List<TextSegment> MergeSegments(List<(char Ch, Color Color)> chars)
    {
        var segments = new List<TextSegment>();
        if (chars.Count == 0) return segments;

        var sb  = new System.Text.StringBuilder();
        Color c = chars[0].Color;

        foreach (var (ch, col) in chars)
        {
            if (col != c)
            {
                segments.Add(new TextSegment(sb.ToString(), c));
                sb.Clear();
                c = col;
            }
            sb.Append(ch);
        }

        segments.Add(new TextSegment(sb.ToString(), c));
        return segments;
    }

    // -- Paginator ------------------------------------------------------------
    // Groups wrapped lines into pages of at most maxLines each.

    private static List<List<List<TextSegment>>> Paginate(
        List<List<TextSegment>> lines, int maxLines)
    {
        var pages    = new List<List<List<TextSegment>>>();
        var page     = new List<List<TextSegment>>();

        foreach (var line in lines)
        {
            page.Add(line);
            if (page.Count >= maxLines)
            {
                pages.Add(page);
                page = new();
            }
        }

        if (page.Count > 0) pages.Add(page);
        if (pages.Count == 0) pages.Add(new List<List<TextSegment>>());

        return pages;
    }
}
