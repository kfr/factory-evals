namespace TextTools.Tests;

public sealed class SlugTests
{
    [Theory]
    [InlineData("Hello, World!", "hello-world")]
    [InlineData("  Leading and trailing  ", "leading-and-trailing")]
    [InlineData("Crème brûlée", "creme-brulee")]
    [InlineData("C# 15 unions", "c-15-unions")]
    [InlineData("", "")]
    [InlineData("!!!", "")]
    public void Makes_a_lowercase_slug_with_single_dashes(string text, string expected) =>
        Assert.Equal(expected, Slug.From(text));

    [Theory]
    [InlineData("Don't stop", "dont-stop")]
    [InlineData("Don\u2019t stop", "dont-stop")]
    [InlineData("It's Bob's", "its-bobs")]
    [InlineData("Rock 'n' roll", "rock-n-roll")]
    [InlineData("'Quoted'", "quoted")]
    public void Removes_apostrophes_without_leaving_a_dash(string text, string expected) =>
        Assert.Equal(expected, Slug.From(text));

    [Theory]
    [InlineData("Don't stop believing", 10, "dont-stop")]
    [InlineData("Don\u2019t stop believing", 10, "dont-stop")]
    public void Removes_apostrophes_without_leaving_a_dash_with_a_max_length(string text, int maxLength, string expected) =>
        Assert.Equal(expected, Slug.From(text, maxLength));

    [Theory]
    [InlineData("Hello-world/again", "hello-world-again")]
    [InlineData("Don\"t stop", "don-t-stop")]
    [InlineData("Don`t stop", "don-t-stop")]
    public void Turns_other_punctuation_into_a_dash(string text, string expected) =>
        Assert.Equal(expected, Slug.From(text));

    [Fact]
    public void Null_is_refused() =>
        Assert.Throws<ArgumentNullException>(() => Slug.From(null!));

    [Theory]
    [InlineData("Hello brave new world", 11, "hello-brave")]
    [InlineData("Hello brave new world", 14, "hello-brave")]
    [InlineData("Hello brave new world", 15, "hello-brave-new")]
    [InlineData("Hello brave new world", 6, "hello")]
    public void Cuts_at_the_last_dash_that_fits(string text, int maxLength, string expected) =>
        Assert.Equal(expected, Slug.From(text, maxLength));

    [Theory]
    [InlineData("Supercalifragilistic word", 5, "super")]
    [InlineData("Hello world", 3, "hel")]
    public void Cuts_at_max_length_when_no_dash_fits(string text, int maxLength, string expected) =>
        Assert.Equal(expected, Slug.From(text, maxLength));

    [Theory]
    [InlineData("Hello brave new world", 1)]
    [InlineData("Hello brave new world", 5)]
    [InlineData("Hello brave new world", 6)]
    [InlineData("Hello brave new world", 12)]
    [InlineData("a b c d e f", 4)]
    public void Never_ends_with_a_dash(string text, int maxLength)
    {
        var slug = Slug.From(text, maxLength);

        Assert.False(slug.EndsWith('-'));
        Assert.True(slug.Length <= maxLength);
    }

    [Theory]
    [InlineData("Hello, World!", 11, "hello-world")]
    [InlineData("Hello, World!", 50, "hello-world")]
    public void Keeps_a_slug_that_already_fits(string text, int maxLength, string expected) =>
        Assert.Equal(expected, Slug.From(text, maxLength));

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Max_length_below_one_is_refused(int maxLength) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => Slug.From("Hello", maxLength));

    [Fact]
    public void Null_is_refused_with_a_max_length() =>
        Assert.Throws<ArgumentNullException>(() => Slug.From(null!, 10));
}
