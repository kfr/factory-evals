namespace TextTools.Tests;

public sealed class TextStatsTests
{
    [Fact]
    public void Builds_the_full_report_for_a_multi_paragraph_text() =>
        Assert.Equal(
            new TextReport(7, 3, 2, 33.0 / 7, ["fine,", "hello", "how", "thanks!", "world."], 1),
            TextStats.Analyze("Hello world. How are you?\n\nFine, thanks!"));

    [Theory]
    [InlineData("one")]
    [InlineData("  one two\tthree\n")]
    [InlineData("Hello, world! How are you?")]
    [InlineData("a\r\n\r\nb c")]
    public void Word_count_matches_WordCount(string text) =>
        Assert.Equal(WordCount.Of(text), TextStats.Analyze(text).Words);

    [Theory]
    [InlineData("Hello, world!", 6.0)]
    [InlineData("a bb ccc", 2.0)]
    [InlineData("ab abc", 2.5)]
    [InlineData("  one\n\ntwo  ", 3.0)]
    [InlineData("...", 3.0)]
    public void Average_word_length_counts_punctuation_toward_length(string text, double expected) =>
        Assert.Equal(expected, TextStats.Analyze(text).AverageWordLength);

    [Fact]
    public void Average_word_length_is_not_rounded() =>
        Assert.Equal(4.0 / 3, TextStats.Analyze("a b cc").AverageWordLength);

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(" \t\r\n\n ")]
    public void Empty_or_white_space_only_text_gives_a_report_of_zeros(string text) =>
        Assert.Equal(new TextReport(0, 0, 0, 0, [], 0), TextStats.Analyze(text));

    [Fact]
    public void Null_is_refused() =>
        Assert.Throws<ArgumentNullException>(() => TextStats.Analyze(null!));

    [Theory]
    [InlineData("The cat sat on the mat. The cat ran.")]
    [InlineData("one two three four five six seven eight")]
    [InlineData("Apple apple banana")]
    public void Keywords_match_the_top_five_from_Keywords(string text) =>
        Assert.Equal(Keywords.Top(text, 5), TextStats.Analyze(text).Keywords);

    [Fact]
    public void Returns_at_most_five_keywords() =>
        Assert.Equal(
            ["eight", "five", "four", "one", "seven"],
            TextStats.Analyze("one two three four five six seven eight").Keywords);

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(" \t\r\n\n ")]
    public void Empty_or_white_space_only_text_gives_no_keywords(string text) =>
        Assert.Empty(TextStats.Analyze(text).Keywords);

    [Theory]
    [InlineData("")]
    [InlineData("one")]
    [InlineData("Hello world. How are you?\n\nFine, thanks!")]
    public void Reading_minutes_match_ReadingTime_at_the_default_speed(string text) =>
        Assert.Equal(ReadingTime.Minutes(text), TextStats.Analyze(text).ReadingMinutes);

    [Fact]
    public void Reading_minutes_round_up_at_two_hundred_words_per_minute()
    {
        var text = string.Join(' ', Enumerable.Repeat("word", 201));

        Assert.Equal(2, TextStats.Analyze(text).ReadingMinutes);
    }
}
