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
            "| Average word length | 4.25 |\n" +
            "| Reading time | 1 min |\n" +
            "| Keywords | alpha, beta |\n";

        Assert.Equal(expected, new TextReport(12, 3, 2, 4.25, ["alpha", "beta"], 1).ToMarkdown());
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
            "| Average word length | 0.00 |\n" +
            "| Reading time | 0 min |\n" +
            "| Keywords |  |\n";

        Assert.Equal(expected, new TextReport(0, 0, 0, 0, [], 0).ToMarkdown());
    }

    [Theory]
    [InlineData(4.0, "4.00")]
    [InlineData(4.256, "4.26")]
    [InlineData(4.254, "4.25")]
    [InlineData(4.1, "4.10")]
    public void Rounds_the_average_word_length_to_two_decimals(double average, string expected) =>
        Assert.Contains(
            $"| Average word length | {expected} |\n",
            new TextReport(1, 1, 1, average, [], 1).ToMarkdown(),
            StringComparison.Ordinal);

    [Theory]
    [InlineData(0, "0 min")]
    [InlineData(1, "1 min")]
    [InlineData(12, "12 min")]
    public void Renders_the_reading_time_in_minutes_right_after_the_average_word_length(int minutes, string expected) =>
        Assert.Contains(
            $"| Average word length | 4.00 |\n| Reading time | {expected} |\n| Keywords |",
            new TextReport(1, 1, 1, 4, ["word"], minutes).ToMarkdown(),
            StringComparison.Ordinal);

    [Fact]
    public void Renders_the_same_output_regardless_of_the_current_culture()
    {
        var report = new TextReport(1234, 3, 2, 4.25, ["alpha"], 1234);
        var invariant = report.ToMarkdown();

        var original = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = new CultureInfo("de-DE");
            var german = report.ToMarkdown();

            Assert.Equal(invariant, german);
            Assert.Contains("| Average word length | 4.25 |\n", german, StringComparison.Ordinal);
            Assert.Contains("| Words | 1234 |\n", german, StringComparison.Ordinal);
            Assert.Contains("| Reading time | 1234 min |\n", german, StringComparison.Ordinal);
        }
        finally
        {
            CultureInfo.CurrentCulture = original;
        }
    }

    [Fact]
    public void Renders_several_keywords_joined_by_commas_in_the_last_row() =>
        Assert.EndsWith(
            "| Keywords | cat, dog, bird |\n",
            new TextReport(3, 1, 1, 3, ["cat", "dog", "bird"], 1).ToMarkdown(),
            StringComparison.Ordinal);

    [Fact]
    public void Renders_an_empty_keywords_row_when_there_are_no_keywords() =>
        Assert.EndsWith(
            "| Keywords |  |\n",
            new TextReport(0, 0, 0, 0, [], 0).ToMarkdown(),
            StringComparison.Ordinal);

    [Fact]
    public void Escapes_a_pipe_inside_a_keyword() =>
        Assert.EndsWith(
            "| Keywords | a\\|b, c |\n",
            new TextReport(2, 1, 1, 2, ["a|b", "c"], 1).ToMarkdown(),
            StringComparison.Ordinal);

    [Fact]
    public void Exposes_the_reading_minutes_it_was_built_with() =>
        Assert.Equal(7, new TextReport(1400, 1, 1, 4, [], 7).ReadingMinutes);

    [Fact]
    public void Reports_with_equal_but_distinct_keyword_lists_are_equal()
    {
        var first = new TextReport(2, 1, 1, 3, new List<string> { "cat", "dog" }, 1);
        IReadOnlyList<string> secondKeywords = ["cat", "dog"];
        var second = new TextReport(2, 1, 1, 3, secondKeywords, 1);

        Assert.Equal(first, second);
        Assert.Equal(first.GetHashCode(), second.GetHashCode());
    }

    [Fact]
    public void Reports_with_different_keywords_are_not_equal()
    {
        var report = new TextReport(2, 1, 1, 3, ["cat", "dog"], 1);

        Assert.NotEqual(report, new TextReport(2, 1, 1, 3, ["dog", "cat"], 1));
        Assert.NotEqual(report, new TextReport(2, 1, 1, 3, ["cat"], 1));
        Assert.NotEqual(report, new TextReport(2, 1, 1, 3, [], 1));
    }

    [Fact]
    public void Reports_with_different_reading_minutes_are_not_equal()
    {
        var report = new TextReport(2, 1, 1, 3, ["cat", "dog"], 1);

        Assert.NotEqual(report, report with { ReadingMinutes = 2 });
    }

    [Fact]
    public void Null_keywords_are_refused()
    {
        Assert.Throws<ArgumentNullException>(() => new TextReport(0, 0, 0, 0, null!, 0));
        Assert.Throws<ArgumentNullException>(() => new TextReport(0, 0, 0, 0, [], 0) with { Keywords = null! });
    }
}
