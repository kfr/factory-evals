using System.Globalization;

namespace TextTools.Tests;

public sealed class TextReportTests
{
    [Fact]
    public void Renders_a_typical_report_as_a_markdown_table()
    {
        var expected =
            "| Statistic | Value |\n" +
            "| --- | --- |\n" +
            "| Words | 12 |\n" +
            "| Sentences | 3 |\n" +
            "| Paragraphs | 2 |\n" +
            "| Average word length | 4.25 |\n";

        Assert.Equal(expected, new TextReport(12, 3, 2, 4.25).ToMarkdown());
    }

    [Fact]
    public void Renders_a_zero_report_with_zero_counts_and_a_two_decimal_average()
    {
        var expected =
            "| Statistic | Value |\n" +
            "| --- | --- |\n" +
            "| Words | 0 |\n" +
            "| Sentences | 0 |\n" +
            "| Paragraphs | 0 |\n" +
            "| Average word length | 0.00 |\n";

        Assert.Equal(expected, new TextReport(0, 0, 0, 0).ToMarkdown());
    }

    [Theory]
    [InlineData(4.0, "4.00")]
    [InlineData(4.256, "4.26")]
    [InlineData(4.254, "4.25")]
    [InlineData(4.1, "4.10")]
    public void Rounds_the_average_word_length_to_two_decimals(double average, string expected) =>
        Assert.EndsWith(
            $"| Average word length | {expected} |\n",
            new TextReport(1, 1, 1, average).ToMarkdown(),
            StringComparison.Ordinal);

    [Fact]
    public void Renders_the_same_output_regardless_of_the_current_culture()
    {
        var report = new TextReport(1234, 3, 2, 4.25);
        var invariant = report.ToMarkdown();

        var original = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = new CultureInfo("de-DE");
            var german = report.ToMarkdown();

            Assert.Equal(invariant, german);
            Assert.Contains("| Average word length | 4.25 |\n", german, StringComparison.Ordinal);
            Assert.Contains("| Words | 1234 |\n", german, StringComparison.Ordinal);
        }
        finally
        {
            CultureInfo.CurrentCulture = original;
        }
    }
}
