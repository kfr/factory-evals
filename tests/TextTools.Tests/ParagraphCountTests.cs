namespace TextTools.Tests;

public sealed class ParagraphCountTests
{
    [Theory]
    [InlineData("one")]
    [InlineData("one\ntwo")]
    [InlineData("one\ntwo\nthree")]
    public void Lines_without_a_blank_line_between_them_are_one_paragraph(string text) =>
        Assert.Equal(1, ParagraphCount.Of(text));

    [Theory]
    [InlineData("one\n\ntwo", 2)]
    [InlineData("one\n\n\n\ntwo", 2)]
    [InlineData("one\n\ntwo\n\nthree", 3)]
    public void One_or_more_blank_lines_separate_paragraphs(string text, int expected) =>
        Assert.Equal(expected, ParagraphCount.Of(text));

    [Theory]
    [InlineData("one\n \ntwo", 2)]
    [InlineData("one\n\t\ntwo", 2)]
    [InlineData("one\n \n\t\n\ntwo\r\n\r\nthree", 3)]
    public void Lines_of_white_space_count_as_blank(string text, int expected) =>
        Assert.Equal(expected, ParagraphCount.Of(text));

    [Theory]
    [InlineData("one\r\ntwo", 1)]
    [InlineData("one\r\n\r\ntwo", 2)]
    [InlineData("one\r\n\r\ntwo\r\n", 2)]
    public void Windows_line_endings_are_handled(string text, int expected) =>
        Assert.Equal(expected, ParagraphCount.Of(text));

    [Theory]
    [InlineData("\n\none\n\n", 1)]
    [InlineData("\r\n \r\none\ntwo\n\nthree\n \n", 2)]
    public void Leading_and_trailing_blank_lines_add_no_paragraphs(string text, int expected) =>
        Assert.Equal(expected, ParagraphCount.Of(text));

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(" \n \n")]
    [InlineData("\r\n\t\r\n")]
    public void Empty_or_white_space_only_text_has_no_paragraphs(string text) =>
        Assert.Equal(0, ParagraphCount.Of(text));

    [Fact]
    public void Null_is_refused() =>
        Assert.Throws<ArgumentNullException>(() => ParagraphCount.Of(null!));
}
