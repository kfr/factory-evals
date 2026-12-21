namespace TextTools.Tests;

public sealed class WordFrequencyTests
{
    [Fact]
    public void Counts_repeated_words()
    {
        var expected = new Dictionary<string, int> { ["a"] = 2, ["b"] = 1 };

        Assert.Equal(expected, WordFrequency.Of("a b a"));
    }

    [Fact]
    public void Different_casings_count_as_one_word()
    {
        var expected = new Dictionary<string, int> { ["cat"] = 3 };

        Assert.Equal(expected, WordFrequency.Of("Cat cat CAT"));
    }

    [Fact]
    public void Punctuation_makes_a_different_word()
    {
        var expected = new Dictionary<string, int> { ["end"] = 1, ["end."] = 1 };

        Assert.Equal(expected, WordFrequency.Of("end end."));
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(" \t\r\n ")]
    public void Empty_or_white_space_only_text_gives_an_empty_dictionary(string text) =>
        Assert.Empty(WordFrequency.Of(text));

    [Fact]
    public void Null_is_refused() =>
        Assert.Throws<ArgumentNullException>(() => WordFrequency.Of(null!));
}
