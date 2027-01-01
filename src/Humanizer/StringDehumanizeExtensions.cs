namespace Humanizer;

/// <summary>
/// Contains extension methods for dehumanizing strings.
/// </summary>
public static class StringDehumanizeExtensions
{
    /// <summary>
    /// Converts a humanized string back to PascalCase format by removing spaces and capitalizing each word.
    /// </summary>
    /// <param name="input">The string to be dehumanized. Must not be null.</param>
    /// <returns>
    /// A PascalCase string with all spaces removed and each word capitalized.
    /// If the input is already in PascalCase (contains no spaces), it is returned unchanged.
    /// </returns>
    /// <remarks>
    /// This method reverses the humanization process by:
    /// 1. Splitting the input on spaces
    /// 2. Humanizing each word (to handle any edge cases)
    /// 3. Pascalizing each word (capitalizing first letter)
    /// 4. Removing all spaces
    /// This is the inverse operation of <see cref="StringHumanizeExtensions.Humanize(string)"/>.
    /// </remarks>
    /// <example>
    /// <code>
    /// "some string".Dehumanize() => "SomeString"
    /// "Some String".Dehumanize() => "SomeString"
    /// "Some string".Dehumanize() => "SomeString"
    /// "SomeStringAndAnotherString".Dehumanize() => "SomeStringAndAnotherString" // Already dehumanized, returned unchanged
    /// </code>
    /// </example>
    public static string Dehumanize(this string input)
    {
        var words = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (words.Length == 0)
        {
            return input;
        }

        if (words.Length == 1)
        {
            return PascalizeWord(words[0]);
        }

        return string.Concat(words.Select(PascalizeWord));
    }

    // The result is an identifier, so its casing must not depend on the current culture.
    static string PascalizeWord(string word) =>
        StringHumanizeExtensions.Humanize(word, CultureInfo.InvariantCulture.TextInfo).Pascalize();
}