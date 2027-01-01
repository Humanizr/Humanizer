namespace Humanizer;

/// <summary>
/// Formats Spanish collections, writing the conjunction "y" as "e" before a word that starts with an "i" sound.
/// </summary>
class SpanishCollectionFormatter(string conjunction) : DefaultCollectionFormatter(conjunction)
{
    protected override string GetDefaultSeparator(string lastItem) =>
        StartsWithVowelI(lastItem)
            ? "e"
            : DefaultSeparator;

    static bool StartsWithVowelI(string word)
    {
        var index = word[0] is 'h' or 'H' ? 1 : 0;
        if (word.Length <= index || word[index] is not ('i' or 'I' or 'í' or 'Í'))
        {
            return false;
        }

        // "hielo" and "ion" start with a diphthong, unlike "íes", and "iPhone" is read as in English.
        return word.Length == index + 1 ||
            word[index] is 'í' or 'Í' ||
            !IsOtherVowel(word[index + 1]) && !(word[index] is 'i' && char.IsUpper(word[index + 1]));
    }

    static bool IsOtherVowel(char character) =>
        character is 'a' or 'e' or 'o' or 'u' or 'á' or 'é' or 'ó' or 'ú' or 'A' or 'E' or 'O' or 'U' or 'Á' or 'É' or 'Ó' or 'Ú';
}