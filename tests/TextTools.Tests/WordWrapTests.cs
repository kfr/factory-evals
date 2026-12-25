namespace TextTools.Tests;

public sealed class WordWrapTests
{
    [Fact]
    public void Breaks_lines_at_spaces_within_the_width() =>
        Assert.Equal(["the quick", "brown fox", "jumps"], WordWrap.Lines("the quick brown fox jumps", 10));

    [Fact]
    public void Fills_a_line_up_to_exactly_the_width() =>
        Assert.Equal(["ab cd", "ef"], WordWrap.Lines("ab cd ef", 5));

    [Fact]
    public void Keeps_text_that_fits_on_one_line() =>
        Assert.Equal(["hello world"], WordWrap.Lines("hello world", 50));

    [Fact]
    public void Puts_a_word_longer_than_the_width_on_its_own_line_unbroken() =>
        Assert.Equal(["a", "supercalifragilistic", "b"], WordWrap.Lines("a supercalifragilistic b", 5));

    [Fact]
    public void Collapses_runs_of_spaces_into_one() =>
        Assert.Equal(["a b c"], WordWrap.Lines("a   b    c", 10));

    [Fact]
    public void Drops_leading_and_trailing_spaces_on_each_line() =>
        Assert.Equal(["hello", "world"], WordWrap.Lines("   hello    world   ", 7));

    [Fact]
    public void Keeps_line_breaks_as_paragraph_breaks() =>
        Assert.Equal(["one", "two three"], WordWrap.Lines("one\ntwo three", 20));

    [Fact]
    public void Never_joins_a_paragraph_with_the_next_one() =>
        Assert.Equal(["aaa bbb", "ccc", "d e"], WordWrap.Lines("aaa bbb ccc\nd e", 7));

    [Fact]
    public void Treats_windows_line_breaks_as_paragraph_breaks() =>
        Assert.Equal(["one", "two"], WordWrap.Lines("one\r\ntwo", 20));

    [Fact]
    public void Breaks_lines_at_tabs_like_at_spaces() =>
        Assert.Equal(["one", "two"], WordWrap.Lines("one\ttwo", 5));

    [Fact]
    public void Joins_words_separated_by_a_tab_with_a_space() =>
        Assert.Equal(["one two"], WordWrap.Lines("one\ttwo", 20));

    [Fact]
    public void Collapses_runs_of_spaces_and_tabs_into_one_space() =>
        Assert.Equal(["a b c d"], WordWrap.Lines("a \t b\t\tc \td", 20));

    [Fact]
    public void Drops_leading_and_trailing_tabs_on_each_line() =>
        Assert.Equal(["hello", "world"], WordWrap.Lines("\t hello\t\tworld\t", 7));

    [Fact]
    public void Never_puts_a_tab_in_a_line() =>
        Assert.All(WordWrap.Lines("a\tb \tc\t\td\ne\tf", 3), line => Assert.DoesNotContain('\t', line));

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("    ")]
    [InlineData(" \n  \n ")]
    [InlineData("\t")]
    [InlineData(" \t \n\t\t")]
    public void Empty_or_whitespace_only_text_gives_no_lines(string text) =>
        Assert.Empty(WordWrap.Lines(text, 10));

    [Fact]
    public void Null_text_is_refused() =>
        Assert.Throws<ArgumentNullException>(() => WordWrap.Lines(null!, 10));

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Width_below_one_is_refused(int width) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => WordWrap.Lines("hello", width));
}
