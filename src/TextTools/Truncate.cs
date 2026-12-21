namespace TextTools;

/// <summary>Shortens text to a maximum length, marking the cut with an ellipsis.</summary>
public static class Truncate
{
    private const char Ellipsis = '\u2026';

    /// <summary>
    /// Returns <paramref name="text"/> unchanged when it has at most <paramref name="maxLength"/>
    /// characters. Otherwise keeps the first <paramref name="maxLength"/> - 1 characters and appends
    /// an ellipsis (U+2026). When the cut would split a surrogate pair, it cuts one character
    /// earlier, so the result is shorter than <paramref name="maxLength"/>.
    /// </summary>
    public static string WithEllipsis(string text, int maxLength)
    {
        ArgumentNullException.ThrowIfNull(text);
        ArgumentOutOfRangeException.ThrowIfLessThan(maxLength, 1);

        if (text.Length <= maxLength)
        {
            return text;
        }

        var keep = maxLength - 1;
        if (keep > 0 && char.IsSurrogatePair(text[keep - 1], text[keep]))
        {
            keep--;
        }

        return string.Concat(text.AsSpan(0, keep), Ellipsis.ToString());
    }
}
