using System.Globalization;

namespace TextTools;

/// <summary>Statistics about a text, as made by TextStats.Analyze.</summary>
public sealed record TextReport(
    int Words,
    int Sentences,
    int Paragraphs,
    double AverageWordLength,
    IReadOnlyList<string> Keywords,
    int ReadingMinutes)
{
    private readonly IReadOnlyList<string> _keywords =
        Keywords ?? throw new ArgumentNullException(nameof(Keywords));

    /// <summary>The keywords of the text, most frequent first.</summary>
    /// <exception cref="ArgumentNullException">The value is <see langword="null"/>.</exception>
    public IReadOnlyList<string> Keywords
    {
        get => _keywords;
        init => _keywords = value ?? throw new ArgumentNullException(nameof(Keywords));
    }

    /// <summary>
    /// Returns whether <paramref name="other"/> has the same members as this report. Keywords
    /// are compared element by element.
    /// </summary>
    public bool Equals(TextReport? other) =>
        other is not null
        && Words == other.Words
        && Sentences == other.Sentences
        && Paragraphs == other.Paragraphs
        && AverageWordLength.Equals(other.AverageWordLength)
        && Keywords.SequenceEqual(other.Keywords, StringComparer.Ordinal)
        && ReadingMinutes == other.ReadingMinutes;

    /// <summary>Returns a hash code that is consistent with <see cref="Equals(TextReport?)"/>.</summary>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(Words);
        hash.Add(Sentences);
        hash.Add(Paragraphs);
        hash.Add(AverageWordLength);
        foreach (var keyword in Keywords)
        {
            hash.Add(keyword, StringComparer.Ordinal);
        }

        hash.Add(ReadingMinutes);
        return hash.ToHashCode();
    }

    /// <summary>
    /// Renders the report as a Markdown table. Lines end with "\n" and the average word length
    /// has exactly two decimals in the invariant culture. The reading time row follows the
    /// average word length row as "&lt;n&gt; min". The last row lists the keywords joined by
    /// ", ", with any "|" in a keyword escaped as "\|"; it is left empty when there are no
    /// keywords.
    /// </summary>
    public string ToMarkdown()
    {
        var words = Words.ToString(CultureInfo.InvariantCulture);
        var sentences = Sentences.ToString(CultureInfo.InvariantCulture);
        var paragraphs = Paragraphs.ToString(CultureInfo.InvariantCulture);
        var average = AverageWordLength.ToString("0.00", CultureInfo.InvariantCulture);
        var readingMinutes = ReadingMinutes.ToString(CultureInfo.InvariantCulture);
        var keywords = string.Join(", ", Keywords.Select(keyword => keyword.Replace("|", "\\|", StringComparison.Ordinal)));

        return "| Statistic | Value |\n"
            + "| --- | --- |\n"
            + $"| Words | {words} |\n"
            + $"| Sentences | {sentences} |\n"
            + $"| Paragraphs | {paragraphs} |\n"
            + $"| Average word length | {average} |\n"
            + $"| Reading time | {readingMinutes} min |\n"
            + $"| Keywords | {keywords} |\n";
    }
}
