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

    [Fact]
    public void Null_is_refused() =>
        Assert.Throws<ArgumentNullException>(() => Slug.From(null!));
}
