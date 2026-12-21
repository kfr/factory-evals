namespace TextTools;

/// <summary>Finds the most frequent words in text that are not stop words.</summary>
public static class Keywords
{
    /// <summary>
    /// Returns up to <paramref name="count"/> of the most frequent words in
    /// <paramref name="text"/>, as counted by <see cref="WordFrequency.Of(string)"/>, leaving out
    /// words for which <see cref="StopWords.Contains(string)"/> is true. Words are ordered by
    /// count, highest first, and ties are ordered alphabetically using ordinal comparison. When
    /// there are fewer keywords than <paramref name="count"/>, all of them are returned. Empty or
    /// white-space-only text gives an empty list.
    /// </summary>
    /// <exception cref="ArgumentNullException"><paramref name="text"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="count"/> is less than 1.</exception>
    public static IReadOnlyList<string> Top(string text, int count)
    {
        ArgumentNullException.ThrowIfNull(text);
        ArgumentOutOfRangeException.ThrowIfLessThan(count, 1);

        return WordFrequency.Of(text)
            .Where(entry => !StopWords.Contains(entry.Key))
            .OrderByDescending(entry => entry.Value)
            .ThenBy(entry => entry.Key, StringComparer.Ordinal)
            .Take(count)
            .Select(entry => entry.Key)
            .ToList();
    }
}
