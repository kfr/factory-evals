namespace TextTools.Tests;

public sealed class KeywordsTests
{
    [Fact]
    public void Returns_the_most_frequent_word_first() =>
        Assert.Equal(["dog", "cat"], Keywords.Top("cat dog dog", 2));

    [Fact]
    public void Orders_ties_alphabetically() =>
        Assert.Equal(["apple", "banana", "cherry"], Keywords.Top("cherry banana apple", 3));

    [Fact]
    public void Excludes_stop_words() =>
        Assert.Equal(["cat", "hat"], Keywords.Top("the cat and the hat and the cat", 5));

    [Fact]
    public void Limits_the_result_to_count() =>
        Assert.Equal(["cat", "dog"], Keywords.Top("cat cat cat dog dog fish", 2));

    [Fact]
    public void Returns_fewer_words_when_fewer_keywords_exist() =>
        Assert.Equal(["cat", "dog"], Keywords.Top("cat dog", 10));

    [Fact]
    public void Folds_case() =>
        Assert.Equal(["cat", "dog"], Keywords.Top("Cat cat dog", 2));

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(" \t\r\n ")]
    public void Empty_or_white_space_only_text_gives_an_empty_list(string text) =>
        Assert.Empty(Keywords.Top(text, 3));

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Count_less_than_one_is_refused(int count) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => Keywords.Top("cat", count));

    [Fact]
    public void Null_is_refused() =>
        Assert.Throws<ArgumentNullException>(() => Keywords.Top(null!, 1));
}
