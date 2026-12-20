using System.Globalization;
using System.Text;

namespace TextTools;

/// <summary>Turns titles into URL slugs, e.g. "Hello, World!" becomes "hello-world".</summary>
public static class Slug
{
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
}
