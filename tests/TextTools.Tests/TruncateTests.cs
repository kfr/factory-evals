namespace TextTools.Tests;

public sealed class TruncateTests
{
    [Theory]
    [InlineData("Hello", 5)]
    [InlineData("Hello", 10)]
    [InlineData("", 1)]
    public void Returns_text_unchanged_when_it_fits(string text, int maxLength) =>
        Assert.Equal(text, Truncate.WithEllipsis(text, maxLength));

    [Theory]
    [InlineData("Hello world", 6, "Hello\u2026")]
    [InlineData("Hello world", 10, "Hello wor\u2026")]
    [InlineData("Hello", 4, "Hel\u2026")]
    [InlineData("Hello", 1, "\u2026")]
    public void Cuts_to_exactly_max_length_ending_with_an_ellipsis(string text, int maxLength, string expected)
    {
        var result = Truncate.WithEllipsis(text, maxLength);

        Assert.Equal(expected, result);
        Assert.Equal(maxLength, result.Length);
    }

    [Fact]
    public void Cuts_one_character_earlier_instead_of_splitting_a_surrogate_pair()
    {
        // "ab" followed by U+1F600 (two UTF-16 code units) and "cd".
        var text = "ab\U0001F600cd";

        var result = Truncate.WithEllipsis(text, 4);

        Assert.Equal("ab\u2026", result);
        Assert.Equal(3, result.Length);
    }

    [Fact]
    public void Keeps_a_whole_surrogate_pair_that_fits()
    {
        var text = "ab\U0001F600cd";

        Assert.Equal("ab\U0001F600\u2026", Truncate.WithEllipsis(text, 5));
    }

    [Fact]
    public void Null_is_refused() =>
        Assert.Throws<ArgumentNullException>(() => Truncate.WithEllipsis(null!, 5));

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Max_length_below_one_is_refused(int maxLength) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => Truncate.WithEllipsis("Hello", maxLength));
}
