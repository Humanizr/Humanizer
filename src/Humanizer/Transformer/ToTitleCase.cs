namespace Humanizer;

partial class ToTitleCase : ICulturedStringTransformer
{
    public string Transform(string input) =>
        Transform(input, CultureInfo.CurrentCulture);

    // Apostrophes, the Catalan middle dot, Armenian intonation marks and format characters join letters but never start or end a word.
    private const string WordPart = $@"{WordCharacter}*(?:[\u2019\u00AD\u00B7\u055A-\u055E\p{{Cf}}]+{WordCharacter}+)*";

    // \uDB40 starts the supplementary variation selectors.
    private const string WordCharacter = $@"(?:[\w\p{{M}}]|{SupplementaryLetter}|\uDB40[\uDC00-\uDFFF])";

    // \w never matches surrogates. These ranges leave out the emoji planes.
    private const string SupplementaryLetter = @"[\uD800-\uD83B\uD840-\uD888][\uDC00-\uDFFF]";

    private const string WordPattern = $"(?:\\w|{SupplementaryLetter}){WordPart}(?:'{WordPart})?";

#if NET7_0_OR_GREATER
    [GeneratedRegex(WordPattern)]
    private static partial Regex WordRegexGenerated();

    private static Regex WordRegex() => WordRegexGenerated();
#else
    private static readonly Regex WordRegexDefinition = new(WordPattern, RegexOptions.Compiled);

    private static Regex WordRegex() => WordRegexDefinition;
#endif

    public string Transform(string input, CultureInfo culture)
    {
        if (TryTransformAscii(input, culture, out var transformed))
        {
            return transformed;
        }

        return TransformWithRegex(input, culture);
    }

    static bool TryTransformAscii(string input, CultureInfo culture, [NotNullWhen(true)] out string? result)
    {
        result = null;
        char[]? buffer = null;
        var textInfo = culture.TextInfo;
        var useCultureSensitiveCasing = UsesCultureSensitiveAsciiCasing(culture);
        var wordIndex = 0;
        for (var i = 0; i < input.Length;)
        {
            var current = input[i];
            if (current > '\u007F')
            {
                return false;
            }

            if (!IsAsciiWord(current))
            {
                i++;
                continue;
            }

            var wordStart = i;
            i++;
            while (i < input.Length)
            {
                current = input[i];
                if (current > '\u007F')
                {
                    return false;
                }

                if (!IsAsciiWord(current))
                {
                    break;
                }

                i++;
            }

            if (i < input.Length && input[i] == '\'')
            {
                i++;
                while (i < input.Length)
                {
                    current = input[i];
                    if (current > '\u007F')
                    {
                        return false;
                    }

                    if (!IsAsciiWord(current))
                    {
                        break;
                    }

                    i++;
                }
            }

            var wordLength = i - wordStart;
            if (IsAcronym(input.AsSpan(wordStart, wordLength)) ||
                (wordIndex > 0 && IsArticleOrConjunctionOrPreposition(input.AsSpan(wordStart, wordLength))))
            {
                wordIndex++;
                continue;
            }

            SetCharIfChanged(input, ref buffer, wordStart, ToUpperAscii(input[wordStart], textInfo, useCultureSensitiveCasing));
            for (var j = wordStart + 1; j < wordStart + wordLength; j++)
            {
                SetCharIfChanged(input, ref buffer, j, ToLowerAscii(input[j], textInfo, useCultureSensitiveCasing));
            }

            wordIndex++;
        }

        result = buffer is null ? input : new(buffer);
        return true;
    }

    static void SetCharIfChanged(string input, ref char[]? buffer, int index, char value)
    {
        if (input[index] == value)
        {
            return;
        }

        buffer ??= input.ToCharArray();
        buffer[index] = value;
    }

    static bool IsAsciiWord(char c) =>
        c is >= 'a' and <= 'z' ||
        c is >= 'A' and <= 'Z' ||
        c is >= '0' and <= '9' ||
        c == '_';

    static char ToUpperAscii(char c, TextInfo textInfo, bool useCultureSensitiveCasing) =>
        useCultureSensitiveCasing
            ? textInfo.ToUpper(c)
            : c is >= 'a' and <= 'z'
                ? (char)(c - ('a' - 'A'))
                : c;

    static char ToLowerAscii(char c, TextInfo textInfo, bool useCultureSensitiveCasing) =>
        useCultureSensitiveCasing
            ? textInfo.ToLower(c)
            : c is >= 'A' and <= 'Z'
                ? (char)(c + ('a' - 'A'))
                : c;

    static bool UsesCultureSensitiveAsciiCasing(CultureInfo culture) =>
        culture.Name.StartsWith("tr", StringComparison.OrdinalIgnoreCase) ||
        culture.Name.StartsWith("az", StringComparison.OrdinalIgnoreCase);

    static string TransformWithRegex(string input, CultureInfo culture)
    {
        var matches = WordRegex().Matches(input);
        var builder = new StringBuilder(input);
        var textInfo = culture.TextInfo;
        for (var i = 0; i < matches.Count; i++)
        {
            var word = matches[i];
            if (IsAcronym(input.AsSpan(word.Index, word.Length)) ||
                (i > 0 && IsArticleOrConjunctionOrPreposition(input.AsSpan(word.Index, word.Length))))
            {
                continue;
            }

            var end = word.Index + word.Length;
            var first = word.Index;
            while (first < end && CharUnicodeInfo.GetUnicodeCategory(input, first) is UnicodeCategory.ModifierLetter)
            {
                first += CharacterLength(input, first);
            }

            if (first == end)
            {
                continue;
            }

            var length = CharacterLength(input, first);
            Overwrite(builder, first, textInfo.ToUpper(input.Substring(first, length)));
            OverwriteLowercase(builder, input, first + length, end - first - length, textInfo);
        }

        return builder.ToString();
    }

    static int CharacterLength(string input, int index) =>
        char.IsSurrogatePair(input, index) ? 2 : 1;

    static void OverwriteLowercase(StringBuilder builder, string input, int index, int length, TextInfo textInfo)
    {
        if (ContainsNonAscii(input, index, length))
        {
            Overwrite(builder, index, textInfo.ToLower(input.Substring(index, length)));
            return;
        }

        var end = index + length;
        for (var i = index; i < end; i++)
        {
            builder[i] = textInfo.ToLower(input[i]);
        }
    }

    static void Overwrite(StringBuilder builder, int index, string replacement)
    {
        for (var i = 0; i < replacement.Length; i++)
        {
            builder[index + i] = replacement[i];
        }
    }

    static bool ContainsNonAscii(string input, int index, int length)
    {
        var end = index + length;
        for (var i = index; i < end; i++)
        {
            if (input[i] > '\u007F')
            {
                return true;
            }
        }

        return false;
    }

    static bool IsAcronym(ReadOnlySpan<char> word)
    {
        var apostrophe = word.IndexOfAny('\'', '\u2019');
        if (apostrophe >= 0)
        {
            // A single capital is a prefix or a pronoun, as in O'Brien and I'm.
            if (apostrophe < 2)
            {
                return false;
            }

            word = word[..apostrophe];
        }

        foreach (var c in word)
        {
            if (!char.IsUpper(c) && !char.IsDigit(c))
            {
                return false;
            }
        }

        return true;
    }

    private static bool IsArticleOrConjunctionOrPreposition(ReadOnlySpan<char> word) =>
        word switch
        {
            "a" or "an" or "as" or "at" or "by" or "if" or "in" or "of" or "on" or "or" or "so" or "to" or "up" => true,
            "and" or "but" or "for" or "nor" or "off" or "the" or "via" or "yet" => true,
            _ => false
        };
}