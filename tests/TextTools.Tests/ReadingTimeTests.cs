namespace TextTools.Tests;

public sealed class ReadingTimeTests
{
    private static string WordsOf(int count) => string.Join(' ', Enumerable.Repeat("word", count));

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" \t\r\n ")]
    public void Null_empty_or_white_space_only_text_takes_no_time(string? text) =>
        Assert.Equal(0, ReadingTime.Minutes(text));

    [Fact]
    public void A_single_word_takes_one_minute() =>
        Assert.Equal(1, ReadingTime.Minutes("hello"));

    [Fact]
    public void Exactly_200_words_take_one_minute() =>
        Assert.Equal(1, ReadingTime.Minutes(WordsOf(200)));

    [Fact]
    public void Rounds_201_words_up_to_two_minutes() =>
        Assert.Equal(2, ReadingTime.Minutes(WordsOf(201)));

    [Theory]
    [InlineData(100, 100, 1)]
    [InlineData(101, 100, 2)]
    [InlineData(300, 100, 3)]
    [InlineData(5, 1, 5)]
    public void Uses_a_custom_reading_speed(int words, int wordsPerMinute, int expected) =>
        Assert.Equal(expected, ReadingTime.Minutes(WordsOf(words), wordsPerMinute));

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(int.MinValue)]
    public void Zero_or_negative_reading_speed_is_refused(int wordsPerMinute) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => ReadingTime.Minutes("hello", wordsPerMinute));
}
