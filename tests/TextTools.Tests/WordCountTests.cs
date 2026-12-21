namespace TextTools.Tests;

public sealed class WordCountTests
{
    [Theory]
    [InlineData("hello", 1)]
    [InlineData("hello world", 2)]
    [InlineData("one two three", 3)]
    public void Counts_runs_of_non_white_space_as_words(string text, int expected) =>
        Assert.Equal(expected, WordCount.Of(text));

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(" \t\r\n ")]
    public void Empty_or_white_space_only_text_has_no_words(string text) =>
        Assert.Equal(0, WordCount.Of(text));

    [Theory]
    [InlineData("  hello world  ", 2)]
    [InlineData("hello   world", 2)]
    [InlineData("hello\tworld", 2)]
    [InlineData("hello\r\n\r\nworld\n", 2)]
    [InlineData("\t one \n\n two \t three ", 3)]
    public void Leading_trailing_and_repeated_white_space_adds_no_words(string text, int expected) =>
        Assert.Equal(expected, WordCount.Of(text));

    [Theory]
    [InlineData("Hello, world!", 2)]
    [InlineData("Wait... what?!", 2)]
    [InlineData("don't stop", 2)]
    public void Punctuation_belongs_to_the_word_it_touches(string text, int expected) =>
        Assert.Equal(expected, WordCount.Of(text));

    [Fact]
    public void Null_is_refused() =>
        Assert.Throws<ArgumentNullException>(() => WordCount.Of(null!));
}
