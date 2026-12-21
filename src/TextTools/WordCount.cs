namespace TextTools;

/// <summary>Counts the words in text.</summary>
public static class WordCount
{
    /// <summary>
    /// Returns the number of words in <paramref name="text"/>, as split by
    /// <see cref="Words.Split(string)"/>. A word is a maximal run of characters that are not
    /// white space, as defined by <see cref="char.IsWhiteSpace(char)"/>. Punctuation counts as
    /// part of the word it touches.
    /// </summary>
    public static int Of(string text)
    {
        ArgumentNullException.ThrowIfNull(text);

        return Words.Split(text).Count;
    }
}
