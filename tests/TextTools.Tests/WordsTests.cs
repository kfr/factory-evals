using System.Globalization;

namespace TextTools.Tests;

public sealed class WordsTests
{
    [Fact]
    public void Keeps_the_words_in_order() =>
        Assert.Equal(["one", "two", "three"], Words.Split("one two three"));

    [Fact]
    public void Lower_cases_each_word() =>
        Assert.Equal(["hello", "world"], Words.Split("HeLLo WORLD"));

    [Fact]
    public void Lower_cases_the_same_regardless_of_the_current_culture()
    {
        var original = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = new CultureInfo("tr-TR");

            Assert.Equal(["title"], Words.Split("TITLE"));
        }
        finally
        {
            CultureInfo.CurrentCulture = original;
        }
    }

    [Fact]
    public void Punctuation_stays_attached_to_the_word_it_touches() =>
        Assert.Equal(["hello,", "world!"], Words.Split("Hello, world!"));

    [Theory]
    [InlineData("  hello world  ")]
    [InlineData("hello   world")]
    [InlineData("hello\tworld")]
    [InlineData("hello\r\n\r\nworld\n")]
    public void Leading_trailing_and_repeated_white_space_adds_no_words(string text) =>
        Assert.Equal(["hello", "world"], Words.Split(text));

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(" \t\r\n ")]
    public void Empty_or_white_space_only_text_has_no_words(string text) =>
        Assert.Empty(Words.Split(text));

    [Fact]
    public void Null_is_refused() =>
        Assert.Throws<ArgumentNullException>(() => Words.Split(null!));

    [Theory]
    [InlineData("hello")]
    [InlineData("hello world")]
    [InlineData("one two three")]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(" \t\r\n ")]
    [InlineData("  hello world  ")]
    [InlineData("hello   world")]
    [InlineData("hello\tworld")]
    [InlineData("hello\r\n\r\nworld\n")]
    [InlineData("\t one \n\n two \t three ")]
    [InlineData("Hello, world!")]
    [InlineData("Wait... what?!")]
    [InlineData("don't stop")]
    public void Word_count_equals_the_number_of_split_words(string text) =>
        Assert.Equal(Words.Split(text).Count, WordCount.Of(text));
}
