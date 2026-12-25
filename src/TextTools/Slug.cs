using System.Globalization;
using System.Text;

namespace TextTools;

/// <summary>
/// Turns titles into URL slugs, e.g. "Hello, World!" becomes "hello-world".
/// Apostrophes, straight or typographic, are dropped so "Don't" becomes "dont".
/// </summary>
public static class Slug
{
    private const char StraightApostrophe = '\'';
    private const char TypographicApostrophe = '\u2019';

    public static string From(string text)
    {
        ArgumentNullException.ThrowIfNull(text);

        var slug = new StringBuilder(text.Length);
        var pendingDash = false;
        foreach (var c in text.Normalize(NormalizationForm.FormD))
        {
            if (CharUnicodeInfo.GetUnicodeCategory(c) == UnicodeCategory.NonSpacingMark)
            {
                continue;
            }

            if (c is StraightApostrophe or TypographicApostrophe)
            {
                continue;
            }

            if (char.IsAsciiLetterOrDigit(c))
            {
                if (pendingDash && slug.Length > 0)
                {
                    slug.Append('-');
                }

                slug.Append(char.ToLowerInvariant(c));
                pendingDash = false;
            }
            else
            {
                pendingDash = true;
            }
        }

        return slug.ToString();
    }

    /// <summary>
    /// Makes a slug of at most <paramref name="maxLength"/> characters, cutting at the last dash
    /// that fits, or at <paramref name="maxLength"/> when no dash fits.
    /// </summary>
    public static string From(string text, int maxLength)
    {
        ArgumentNullException.ThrowIfNull(text);
        ArgumentOutOfRangeException.ThrowIfLessThan(maxLength, 1);

        var slug = From(text);
        if (slug.Length <= maxLength)
        {
            return slug;
        }

        var lastDash = slug.LastIndexOf('-', maxLength);
        var cut = lastDash > 0 ? lastDash : maxLength;
        return slug[..cut].TrimEnd('-');
    }
}
