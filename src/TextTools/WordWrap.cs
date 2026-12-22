namespace TextTools;

/// <summary>Wraps text into lines of a maximum width, breaking only at spaces and tabs.</summary>
public static class WordWrap
{
    /// <summary>
    /// Splits <paramref name="text"/> into lines of at most <paramref name="width"/> characters.
    /// Tabs count as spaces: runs of spaces and tabs collapse into one space, and each line is
    /// trimmed. Existing line breaks are kept as paragraph breaks, and blank paragraphs are
    /// dropped. A word longer than <paramref name="width"/> goes on its own line, unbroken.
    /// </summary>
    public static IReadOnlyList<string> Lines(string text, int width)
    {
        ArgumentNullException.ThrowIfNull(text);
        ArgumentOutOfRangeException.ThrowIfLessThan(width, 1);

        var lines = new List<string>();
        foreach (var paragraph in text.Split('\n'))
        {
            var words = paragraph.TrimEnd('\r').Split([' ', '\t'], StringSplitOptions.RemoveEmptyEntries);
            var line = "";
            foreach (var word in words)
            {
                if (line.Length == 0)
                {
                    line = word;
                }
                else if (line.Length + 1 + word.Length <= width)
                {
                    line += " " + word;
                }
                else
                {
                    lines.Add(line);
                    line = word;
                }
            }

            if (line.Length > 0)
            {
                lines.Add(line);
            }
        }

        return lines;
    }
}
