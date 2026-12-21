using System.Globalization;

namespace TextTools;

/// <summary>Statistics about a text, as made by TextStats.Analyze.</summary>
public sealed record TextReport(int Words, int Sentences, int Paragraphs, double AverageWordLength)
{
    /// <summary>
    /// Renders the report as a Markdown table. Lines end with "\n" and the average word length
    /// has exactly two decimals in the invariant culture.
    /// </summary>
    public string ToMarkdown()
    {
        var words = Words.ToString(CultureInfo.InvariantCulture);
        var sentences = Sentences.ToString(CultureInfo.InvariantCulture);
        var paragraphs = Paragraphs.ToString(CultureInfo.InvariantCulture);
        var average = AverageWordLength.ToString("0.00", CultureInfo.InvariantCulture);

        return "| Statistic | Value |\n"
            + "| --- | --- |\n"
            + $"| Words | {words} |\n"
            + $"| Sentences | {sentences} |\n"
            + $"| Paragraphs | {paragraphs} |\n"
            + $"| Average word length | {average} |\n";
    }
}
