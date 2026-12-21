namespace TextTools;

/// <summary>Splits text into words.</summary>
public static class Words
{
    /// <summary>
    /// Returns the words in <paramref name="text"/>, in order, each lower-cased with
    /// <see cref="string.ToLowerInvariant()"/>. A word is a maximal run of characters that are
    /// not white space, as defined by <see cref="char.IsWhiteSpace(char)"/>. Punctuation stays
    /// part of the word it touches. Empty or white-space-only text gives an empty list.
    /// </summary>
    public static IReadOnlyList<string> Split(string text)
    {
        ArgumentNullException.ThrowIfNull(text);

        var words = new List<string>();
        var start = -1;
        for (var i = 0; i < text.Length; i++)
        {
            if (char.IsWhiteSpace(text[i]))
            {
                if (start >= 0)
                {
                    words.Add(text[start..i].ToLowerInvariant());
                    start = -1;
                }
            }
            else if (start < 0)
            {
                start = i;
            }
        }

        if (start >= 0)
        {
            words.Add(text[start..].ToLowerInvariant());
        }

        return words;
    }
}
