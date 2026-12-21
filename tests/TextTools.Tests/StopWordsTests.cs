namespace TextTools.Tests;

public sealed class StopWordsTests
{
    [Theory]
    [InlineData("the")]
    [InlineData("a")]
    [InlineData("an")]
    [InlineData("and")]
    [InlineData("or")]
    [InlineData("of")]
    [InlineData("to")]
    [InlineData("in")]
    [InlineData("is")]
    [InlineData("it")]
    [InlineData("your")]
    public void Listed_words_are_stop_words(string word) =>
        Assert.True(StopWords.Contains(word));

    [Theory]
    [InlineData("keyword")]
    [InlineData("text")]
    [InlineData("")]
    public void Ordinary_words_are_not_stop_words(string word) =>
        Assert.False(StopWords.Contains(word));

    [Theory]
    [InlineData("The")]
    [InlineData("AND")]
    public void Matching_ignores_case(string word) =>
        Assert.True(StopWords.Contains(word));

    [Theory]
    [InlineData("the,")]
    [InlineData("and.")]
    public void A_word_with_punctuation_attached_is_not_a_stop_word(string word) =>
        Assert.False(StopWords.Contains(word));

    [Fact]
    public void Null_is_refused() =>
        Assert.Throws<ArgumentNullException>(() => StopWords.Contains(null!));
}
