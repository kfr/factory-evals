namespace TextTools.Tests;

public sealed class SentenceCountTests
{
    [Theory]
    [InlineData("Hello world.", 1)]
    [InlineData("Hi! How are you? Fine.", 3)]
    [InlineData("One.\n\nTwo.", 2)]
    public void Each_terminator_after_content_ends_a_sentence(string text, int expected) =>
        Assert.Equal(expected, SentenceCount.Of(text));

    [Theory]
    [InlineData("Wait... what?!", 2)]
    [InlineData("Really?!?", 1)]
    [InlineData("Well. . . fine.", 2)]
    public void A_run_of_terminators_ends_one_sentence(string text, int expected) =>
        Assert.Equal(expected, SentenceCount.Of(text));

    [Theory]
    [InlineData("Hello", 1)]
    [InlineData("Hello. World", 2)]
    [InlineData("Hello.   ", 1)]
    public void Text_after_the_last_terminator_is_a_sentence(string text, int expected) =>
        Assert.Equal(expected, SentenceCount.Of(text));

    [Theory]
    [InlineData("...")]
    [InlineData("!")]
    [InlineData(" ?! . ")]
    public void Terminators_without_content_are_not_a_sentence(string text) =>
        Assert.Equal(0, SentenceCount.Of(text));

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(" \t\r\n ")]
    public void Empty_or_white_space_only_text_has_no_sentences(string text) =>
        Assert.Equal(0, SentenceCount.Of(text));

    [Theory]
    [InlineData("Mr. Smith", 2)]
    [InlineData("3.14", 2)]
    public void Abbreviations_and_decimals_are_not_special(string text, int expected) =>
        Assert.Equal(expected, SentenceCount.Of(text));

    [Fact]
    public void Null_is_refused() =>
        Assert.Throws<ArgumentNullException>(() => SentenceCount.Of(null!));
}
