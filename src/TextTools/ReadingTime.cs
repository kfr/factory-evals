namespace TextTools;

/// <summary>Estimates how long text takes to read.</summary>
public static class ReadingTime
{
    /// <summary>
    /// Returns the minutes needed to read <paramref name="text"/> at
    /// <paramref name="wordsPerMinute"/>, rounded up. Words are counted with
    /// <see cref="Words.Split(string)"/>. Null, empty or white-space-only text takes 0 minutes.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="wordsPerMinute"/> is 0 or negative.
    /// </exception>
    public static int Minutes(string? text, int wordsPerMinute = 200)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(wordsPerMinute);

        if (string.IsNullOrWhiteSpace(text))
        {
            return 0;
        }

        var words = Words.Split(text).Count;
        return (int)(((long)words + wordsPerMinute - 1) / wordsPerMinute);
    }
}
