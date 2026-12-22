namespace TextTools;

/// <summary>Builds statistics reports about text.</summary>
public static class TextStats
{
    /// <summary>
    /// Returns a <see cref="TextReport"/> for <paramref name="text"/>. Words, sentences and
    /// paragraphs are counted by <see cref="WordCount.Of(string)"/>,
    /// <see cref="SentenceCount.Of(string)"/> and <see cref="ParagraphCount.Of(string)"/>. The
    /// average word length is the total length of all words, punctuation included, divided by
    /// the number of words; it is 0 when there are no words. The keywords are the five most
    /// frequent words found by <see cref="Keywords.Top(string, int)"/>. The reading time is
    /// <see cref="ReadingTime.Minutes(string?, int)"/> at the default speed.
    /// </summary>
    public static TextReport Analyze(string text)
    {
        ArgumentNullException.ThrowIfNull(text);

        var words = WordCount.Of(text);
        var sentences = SentenceCount.Of(text);
        var paragraphs = ParagraphCount.Of(text);

        // Words are maximal runs of non-white-space characters, so their total length is the
        // number of non-white-space characters.
        var totalWordLength = 0;
        foreach (var c in text)
        {
            if (!char.IsWhiteSpace(c))
            {
                totalWordLength++;
            }
        }

        var averageWordLength = words == 0 ? 0 : (double)totalWordLength / words;
        return new TextReport(
            words,
            sentences,
            paragraphs,
            averageWordLength,
            Keywords.Top(text, 5),
            ReadingTime.Minutes(text));
    }
}
