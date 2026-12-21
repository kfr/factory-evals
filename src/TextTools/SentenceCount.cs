namespace TextTools;

/// <summary>Counts the sentences in text.</summary>
public static class SentenceCount
{
    /// <summary>
    /// Returns the number of sentences in <paramref name="text"/>. A sentence ends with '.', '!'
    /// or '?'; a run of these terminators, such as "..." or "?!", ends one sentence. A terminator
    /// only ends a sentence when the sentence has content: at least one character that is neither
    /// white space, as defined by <see cref="char.IsWhiteSpace(char)"/>, nor a terminator. Content
    /// after the last terminator counts as one more sentence. Abbreviations and decimals are not
    /// special, so "Mr. Smith" and "3.14" are two sentences each.
    /// </summary>
    public static int Of(string text)
    {
        ArgumentNullException.ThrowIfNull(text);

        var count = 0;
        var hasContent = false;
        foreach (var c in text)
        {
            if (c is '.' or '!' or '?')
            {
                if (hasContent)
                {
                    count++;
                    hasContent = false;
                }
            }
            else if (!char.IsWhiteSpace(c))
            {
                hasContent = true;
            }
        }

        return hasContent ? count + 1 : count;
    }
}
