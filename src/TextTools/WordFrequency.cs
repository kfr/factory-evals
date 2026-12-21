namespace TextTools;

/// <summary>Counts how often each word occurs in text.</summary>
public static class WordFrequency
{
    /// <summary>
    /// Returns a dictionary that maps each distinct word in <paramref name="text"/>, as split by
    /// <see cref="Words.Split(string)"/>, to the number of times it occurs. Words are lower-cased,
    /// so different casings count as one word, and keys are compared ordinally. Punctuation is
    /// part of a word, so "end" and "end." are different words. Empty or white-space-only text
    /// gives an empty dictionary.
    /// </summary>
    public static IReadOnlyDictionary<string, int> Of(string text)
    {
        ArgumentNullException.ThrowIfNull(text);

        var counts = new Dictionary<string, int>(StringComparer.Ordinal);
        foreach (var word in Words.Split(text))
        {
            counts[word] = counts.GetValueOrDefault(word) + 1;
        }

        return counts;
    }
}
