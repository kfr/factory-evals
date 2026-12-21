namespace TextTools;

/// <summary>Counts the paragraphs in text.</summary>
public static class ParagraphCount
{
    /// <summary>
    /// Returns the number of paragraphs in <paramref name="text"/>. The text is split into lines
    /// at '\n', ignoring a trailing '\r' on each line. A line is blank when it is empty or white
    /// space only. A paragraph is a maximal run of non-blank lines; one or more blank lines
    /// separate paragraphs, and leading or trailing blank lines add nothing.
    /// </summary>
    public static int Of(string text)
    {
        ArgumentNullException.ThrowIfNull(text);

        var count = 0;
        var inParagraph = false;
        foreach (var line in text.Split('\n'))
        {
            if (string.IsNullOrWhiteSpace(line.TrimEnd('\r')))
            {
                inParagraph = false;
            }
            else if (!inParagraph)
            {
                inParagraph = true;
                count++;
            }
        }

        return count;
    }
}
