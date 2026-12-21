using System.Collections.Frozen;

namespace TextTools;

/// <summary>Recognizes common English stop words.</summary>
public static class StopWords
{
    private static readonly FrozenSet<string> Words = FrozenSet.Create(
        StringComparer.OrdinalIgnoreCase,
        "a", "an", "and", "are", "as", "at", "be", "but", "by", "for",
        "from", "has", "have", "he", "her", "his", "i", "if", "in", "is",
        "it", "its", "not", "of", "on", "or", "she", "so", "that", "the",
        "their", "they", "this", "to", "was", "we", "were", "what", "which", "who",
        "will", "with", "you", "your");

    /// <summary>
    /// Returns whether <paramref name="word"/> is one of a fixed list of common English stop
    /// words, ignoring case. The word is compared as given: a word with punctuation attached,
    /// such as <c>"the,"</c>, is not a stop word.
    /// </summary>
    /// <exception cref="ArgumentNullException"><paramref name="word"/> is <see langword="null"/>.</exception>
    public static bool Contains(string word)
    {
        ArgumentNullException.ThrowIfNull(word);

        return Words.Contains(word);
    }
}
