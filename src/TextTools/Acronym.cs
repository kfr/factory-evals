using System.Text;

namespace TextTools;

/// <summary>Makes acronyms from titles.</summary>
public static class Acronym
{
    /// <summary>
    /// Returns the acronym of <paramref name="text"/>: the first character of each word,
    /// upper-cased with <see cref="char.ToUpperInvariant(char)"/>. Words come from
    /// <see cref="Words.Split(string)"/>; stop words (<see cref="StopWords.Contains(string)"/>)
    /// and words whose first character is not a letter are skipped. Empty or white-space-only
    /// text gives an empty string.
    /// </summary>
    /// <exception cref="ArgumentNullException"><paramref name="text"/> is <see langword="null"/>.</exception>
    public static string Of(string text)
    {
        ArgumentNullException.ThrowIfNull(text);

        var acronym = new StringBuilder();
        foreach (var word in Words.Split(text))
        {
            if (StopWords.Contains(word) || !char.IsLetter(word[0]))
            {
                continue;
            }

            acronym.Append(char.ToUpperInvariant(word[0]));
        }

        return acronym.ToString();
    }
}
