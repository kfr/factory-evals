namespace TextTools.Tests;

public sealed class AcronymTests
{
    [Theory]
    [InlineData("portable network graphics", "PNG")]
    [InlineData("Portable Network Graphics", "PNG")]
    [InlineData("  portable \t network\r\ngraphics  ", "PNG")]
    public void Takes_the_upper_cased_first_letter_of_each_word(string text, string expected) =>
        Assert.Equal(expected, Acronym.Of(text));

    [Fact]
    public void Skips_stop_words() =>
        Assert.Equal("LR", Acronym.Of("The Lord of the Rings"));

    [Theory]
    [InlineData("3 little pigs", "LP")]
    [InlineData("\"quoted\" title", "T")]
    [InlineData("- dash -", "D")]
    public void Skips_words_that_do_not_start_with_a_letter(string text, string expected) =>
        Assert.Equal(expected, Acronym.Of(text));

    [Fact]
    public void Keeps_only_the_first_character_of_a_word_with_punctuation() =>
        Assert.Equal("HW", Acronym.Of("hello, world!"));

    [Fact]
    public void Text_with_only_stop_words_gives_an_empty_string() =>
        Assert.Equal(string.Empty, Acronym.Of("of the and"));

    [Theory]
    [InlineData("")]
    [InlineData(" \t\r\n ")]
    public void Empty_or_white_space_only_text_gives_an_empty_string(string text) =>
        Assert.Equal(string.Empty, Acronym.Of(text));

    [Fact]
    public void Null_text_is_refused() =>
        Assert.Throws<ArgumentNullException>(() => Acronym.Of(null!));
}
