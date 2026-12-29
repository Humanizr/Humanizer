//The Inflector class was cloned from Inflector (https://github.com/srkirkland/Inflector)

//The MIT License (MIT)

//Copyright (c) 2013 Scott Kirkland

//Permission is hereby granted, free of charge, to any person obtaining a copy of
//this software and associated documentation files (the "Software"), to deal in
//the Software without restriction, including without limitation the rights to
//use, copy, modify, merge, publish, distribute, sublicense, and/or sell copies of
//the Software, and to permit persons to whom the Software is furnished to do so,
//subject to the following conditions:

//The above copyright notice and this permission notice shall be included in all
//copies or substantial portions of the Software.

//THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
//IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY, FITNESS
//FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE AUTHORS OR
//COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER LIABILITY, WHETHER
//IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM, OUT OF OR IN
//CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE SOFTWARE.

namespace Humanizer;

public static partial class InflectorExtensions
{
    private const string PascalizePattern = @"(?:[ _.-]+|^)(.)?";
    private const string UnderscorePattern1 = @"([\p{Lu}\p{Lt}]\p{M}*)([\p{Lu}\p{Lt}]\p{M}*\p{Ll})";
    private const string UnderscorePattern2 = @"([\p{Ll}\d]\p{M}*)([\p{Lu}\p{Lt}])";
    private const string UnderscorePattern3 = @"[-\s]";

#if NET7_0_OR_GREATER
    [GeneratedRegex(PascalizePattern)]
    private static partial Regex PascalizeRegexGenerated();

    private static Regex PascalizeRegex() => PascalizeRegexGenerated();

    [GeneratedRegex(UnderscorePattern1)]
    private static partial Regex UnderscoreRegex1Generated();

    private static Regex UnderscoreRegex1() => UnderscoreRegex1Generated();

    [GeneratedRegex(UnderscorePattern2)]
    private static partial Regex UnderscoreRegex2Generated();

    private static Regex UnderscoreRegex2() => UnderscoreRegex2Generated();

    [GeneratedRegex(UnderscorePattern3)]
    private static partial Regex UnderscoreRegex3Generated();

    private static Regex UnderscoreRegex3() => UnderscoreRegex3Generated();
#else
    private static readonly Regex PascalizeRegexField = new(PascalizePattern, RegexOptions.Compiled);
    private static Regex PascalizeRegex() => PascalizeRegexField;

    private static readonly Regex UnderscoreRegex1Field = new(UnderscorePattern1, RegexOptions.Compiled);
    private static Regex UnderscoreRegex1() => UnderscoreRegex1Field;

    private static readonly Regex UnderscoreRegex2Field = new(UnderscorePattern2, RegexOptions.Compiled);
    private static Regex UnderscoreRegex2() => UnderscoreRegex2Field;

    private static readonly Regex UnderscoreRegex3Field = new(UnderscorePattern3, RegexOptions.Compiled);
    private static Regex UnderscoreRegex3() => UnderscoreRegex3Field;
#endif

    /// <summary>
    /// Converts a singular word to its plural form, handling both regular and irregular pluralizations.
    /// </summary>
    /// <param name="word">The word to be pluralized. Can be null.</param>
    /// <param name="inputIsKnownToBeSingular">
    /// Indicates whether the input is known to be in singular form. 
    /// Set to true (default) if you're certain the word is singular.
    /// Set to false if the word might already be plural, in which case the method will check and avoid double-pluralization.
    /// </param>
    /// <returns>
    /// The plural form of the word, or null if the input was null.
    /// Handles irregular plurals (e.g., "person" → "people", "child" → "children") and regular plurals (e.g., "cat" → "cats").
    /// </returns>
    /// <remarks>
    /// Uses the default vocabulary which includes English pluralization rules and common irregular forms.
    /// In compound rates separated by the word "per", the numerator is pluralized and the denominator is preserved.
    /// </remarks>
    /// <example>
    /// <code>
    /// "person".Pluralize() => "people"
    /// "cat".Pluralize() => "cats"
    /// "box".Pluralize() => "boxes"
    /// "man".Pluralize() => "men"
    /// "meter per second".Pluralize() => "meters per second"
    /// "PERSON".Pluralize() => "PEOPLE"
    /// "cats".Pluralize(inputIsKnownToBeSingular: false) => "cats" (avoids double pluralization)
    /// </code>
    /// </example>
    [return: NotNullIfNotNull(nameof(word))]
    public static string? Pluralize(this string? word, bool inputIsKnownToBeSingular = true) =>
        Vocabularies.Default.Pluralize(word, inputIsKnownToBeSingular);

    /// <summary>
    /// Converts a plural word to its singular form, handling both regular and irregular singularizations.
    /// </summary>
    /// <param name="word">The word to be singularized. Must not be null.</param>
    /// <param name="inputIsKnownToBePlural">
    /// Indicates whether the input is known to be in plural form.
    /// Set to true (default) if you're certain the word is plural.
    /// Set to false if the word might already be singular, in which case the method will check and avoid incorrect singularization.
    /// </param>
    /// <param name="skipSimpleWords">
    /// When true, skips singularization of simple words that just end in 's'.
    /// This helps avoid incorrectly singularizing words like "ross" to "ros".
    /// </param>
    /// <returns>
    /// The singular form of the word.
    /// Handles irregular singulars (e.g., "people" → "person", "children" → "child") and regular singulars (e.g., "cats" → "cat").
    /// </returns>
    /// <remarks>
    /// Uses the default vocabulary which includes English singularization rules and common irregular forms.
    /// In compound rates separated by the word "per", the numerator is singularized and the denominator is preserved.
    /// </remarks>
    /// <example>
    /// <code>
    /// "people".Singularize() => "person"
    /// "cats".Singularize() => "cat"
    /// "boxes".Singularize() => "box"
    /// "men".Singularize() => "man"
    /// "meters per second".Singularize() => "meter per second"
    /// "PEOPLE".Singularize() => "PERSON"
    /// "person".Singularize(inputIsKnownToBePlural: false) => "person" (avoids incorrect singularization)
    /// </code>
    /// </example>
    public static string Singularize(this string word, bool inputIsKnownToBePlural = true, bool skipSimpleWords = false) =>
        Vocabularies.Default.Singularize(word, inputIsKnownToBePlural, skipSimpleWords);

    /// <summary>
    /// Converts a string to title case by humanizing it first and then applying title casing.
    /// Each word in the result will start with an uppercase letter.
    /// </summary>
    /// <param name="input">The string to be converted to title case. Must not be null.</param>
    /// <returns>
    /// A humanized string with each word capitalized (title case).
    /// If humanization produces an empty string, returns the original input unchanged.
    /// </returns>
    /// <remarks>
    /// This method first humanizes the input (breaking up PascalCase, underscores, etc.) and then applies title casing.
    /// </remarks>
    /// <example>
    /// <code>
    /// "some_title".Titleize() => "Some Title"
    /// "someTitle".Titleize() => "Some Title"
    /// "some-package_name".Titleize() => "Some Package Name"
    /// </code>
    /// </example>
    public static string Titleize(this string input)
    {
        var humanized = input.Humanize();
        // If humanization returns empty string (no recognized letters), preserve original input
        return humanized.Length == 0 ? input : humanized.ApplyCase(LetterCasing.Title);
    }

    /// <summary>
    /// Converts a string to PascalCase (UpperCamelCase) by capitalizing the first letter of each word
    /// and removing spaces, underscores, dashes, and dots.
    /// </summary>
    /// <param name="input">The string to be pascalized. Must not be null.</param>
    /// <returns>
    /// A PascalCase version of the input where each word starts with an uppercase letter and 
    /// spaces, underscores, dashes, and dots are removed.
    /// </returns>
    /// <remarks>
    /// PascalCase (also known as UpperCamelCase) is commonly used for class names and type names in .NET.
    /// Casing is culture-invariant.
    /// </remarks>
    /// <example>
    /// <code>
    /// "some_property_name".Pascalize() => "SomePropertyName"
    /// "some property name".Pascalize() => "SomePropertyName"
    /// "some-property-name".Pascalize() => "SomePropertyName"
    /// "some.property.name".Pascalize() => "SomePropertyName"
    /// </code>
    /// </example>
    public static string Pascalize(this string input) =>
        TryPascalizeAscii(input, lowerFirst: false, out var result)
            ? result
            : PascalizeRegex().Replace(input, match => match
                .Groups[1]
                .Value.ToUpperInvariant());

    /// <summary>
    /// Converts a string to PascalCase (UpperCamelCase), optionally normalizing uppercase sequences as words.
    /// </summary>
    /// <param name="input">The string to be pascalized. Must not be null.</param>
    /// <param name="preserveUppercase">
    /// <see langword="true"/> to preserve uppercase sequences; <see langword="false"/> to normalize them as words.
    /// </param>
    /// <returns>A PascalCase version of the input.</returns>
    /// <remarks>
    /// Uppercase sequences are split using identifier word boundaries, and casing is culture-invariant.
    /// </remarks>
    /// <example>
    /// <code>
    /// "SMS parameter provider".Pascalize(preserveUppercase: true) => "SMSParameterProvider"
    /// "HTTP IO module".Pascalize(preserveUppercase: false) => "HttpIoModule"
    /// </code>
    /// </example>
    public static string Pascalize(this string input, bool preserveUppercase) =>
        preserveUppercase ? input.Pascalize() : input.Underscore().Pascalize();

    /// <summary>
    /// Converts a string to camelCase (lowerCamelCase) by preserving leading underscores, capitalizing
    /// the first letter of each word except the first word, and removing other spaces, underscores, dashes, and dots.
    /// </summary>
    /// <param name="input">The string to be camelized. Must not be null.</param>
    /// <returns>
    /// A camelCase version of the input where leading underscores are preserved, the first word starts
    /// with a lowercase letter, subsequent words start with uppercase letters, and other separators are removed.
    /// </returns>
    /// <remarks>
    /// camelCase is the same as PascalCase except any leading underscores are preserved and the first
    /// character after them is lowercase.
    /// It's commonly used for variable and method parameter names in .NET.
    /// Casing is culture-invariant.
    /// </remarks>
    /// <example>
    /// <code>
    /// "some_property_name".Camelize() => "somePropertyName"
    /// "some property name".Camelize() => "somePropertyName"
    /// "some.property.name".Camelize() => "somePropertyName"
    /// "SomePropertyName".Camelize() => "somePropertyName"
    /// "_some_property_name".Camelize() => "_somePropertyName"
    /// </code>
    /// </example>
    public static string Camelize(this string input)
    {
        var leadingUnderscoreCount = 0;
        while (leadingUnderscoreCount < input.Length && input[leadingUnderscoreCount] == '_')
        {
            leadingUnderscoreCount++;
        }

        var suffix = leadingUnderscoreCount > 0 ? input[leadingUnderscoreCount..] : input;
        string camelized;
        if (TryPascalizeAscii(suffix, lowerFirst: true, out var result))
        {
            camelized = result;
        }
        else
        {
            var word = suffix.Pascalize();
            camelized = word.Length > 0
                ? StringHumanizeExtensions.Concat(
                    char.ToLowerInvariant(word[0]),
                    word.AsSpan(1))
                : word;
        }

        return leadingUnderscoreCount > 0
            ? StringHumanizeExtensions.Concat(
                input.AsSpan(0, leadingUnderscoreCount),
                camelized.AsSpan())
            : camelized;
    }

    /// <summary>
    /// Converts a string to camelCase while preserving leading underscores and normalizing uppercase sequences as words.
    /// </summary>
    /// <param name="input">The string to be converted. Must not be null.</param>
    /// <returns>A camelCase version of the input with leading underscores preserved and uppercase sequences normalized.</returns>
    /// <remarks>
    /// Uppercase sequences are split using identifier word boundaries, and casing is culture-invariant.
    /// </remarks>
    /// <example>
    /// <code>
    /// "IOModule".ToCamelCase() => "ioModule"
    /// "__XMLHttpRequest".ToCamelCase() => "__xmlHttpRequest"
    /// </code>
    /// </example>
    public static string ToCamelCase(this string input)
    {
        var leadingUnderscoreCount = input.Length - input.TrimStart('_').Length;
        var camelized = input[leadingUnderscoreCount..].Underscore().TrimStart('_').Camelize();
        return leadingUnderscoreCount > 0
            ? StringHumanizeExtensions.Concat(
                input.AsSpan(0, leadingUnderscoreCount),
                camelized.AsSpan())
            : camelized;
    }

    static bool TryPascalizeAscii(string input, bool lowerFirst, [NotNullWhen(true)] out string? result)
    {
        result = null;
        if (!IsAscii(input))
        {
            return false;
        }

        var textInfo = CultureInfo.InvariantCulture.TextInfo;
        var buffer = new char[input.Length];
        var pos = 0;
        var capitalizeNext = true;
        for (var i = 0; i < input.Length; i++)
        {
            var c = input[i];
            if (c is ' ' or '_' or '-' or '.')
            {
                capitalizeNext = true;
                continue;
            }

            if (capitalizeNext)
            {
                c = pos == 0 && lowerFirst ? textInfo.ToLower(c) : textInfo.ToUpper(c);
                capitalizeNext = false;
            }

            buffer[pos++] = c;
        }

        result = new(buffer, 0, pos);
        return true;
    }

    /// <summary>
    /// Converts a string to lowercase and separates words with underscores, transforming 
    /// PascalCase, camelCase, and spaces into underscore_case.
    /// </summary>
    /// <param name="input">The string to be underscored. Must not be null.</param>
    /// <returns>
    /// A lowercase string with words separated by underscores instead of spaces, case changes, or dashes.
    /// </returns>
    /// <remarks>
    /// This transformation is commonly used for database column names, file names, and URL slugs in some conventions.
    /// Casing is culture-invariant.
    /// </remarks>
    /// <example>
    /// <code>
    /// "SomePropertyName".Underscore() => "some_property_name"
    /// "somePropertyName".Underscore() => "some_property_name"
    /// "some-property-name".Underscore() => "some_property_name"
    /// "some property name".Underscore() => "some_property_name"
    /// </code>
    /// </example>
    public static string Underscore(this string input) =>
        input.Underscore(preserveCase: false);

    /// <summary>
    /// Separates words with underscores, optionally preserving the input casing.
    /// </summary>
    /// <param name="input">The string to be underscored. Must not be null.</param>
    /// <param name="preserveCase">
    /// <see langword="true"/> to preserve the input casing; <see langword="false"/> to convert the result to lowercase.
    /// </param>
    /// <returns>A string with words separated by underscores.</returns>
    /// <remarks>
    /// Acronyms are split using identifier word boundaries, and lowercasing is culture-invariant.
    /// </remarks>
    /// <example>
    /// <code>
    /// "SomePropertyName".Underscore(preserveCase: true) => "Some_Property_Name"
    /// "HTMLParser".Underscore(preserveCase: true) => "HTML_Parser"
    /// </code>
    /// </example>
    public static string Underscore(this string input, bool preserveCase)
    {
        if (TryUnderscoreAscii(input, separator: '_', replaceUnderscore: false, preserveCase: preserveCase, out var result))
            return result;

        result = UnderscoreRegex3()
            .Replace(
                UnderscoreRegex2().Replace(
                    UnderscoreRegex1().Replace(input, "$1_$2"), "$1_$2"), "_");
        return preserveCase ? result : result.ToLowerInvariant();
    }

    /// <summary>
    /// Replaces all underscores in the string with dashes (hyphens).
    /// </summary>
    /// <param name="underscoredWord">The string containing underscores to be replaced with dashes. Must not be null.</param>
    /// <returns>
    /// A string with all underscores replaced by dashes.
    /// </returns>
    /// <remarks>
    /// This is typically used after calling <see cref="Underscore(string)"/> to convert from underscore_case to dash-case (kebab-case).
    /// </remarks>
    /// <example>
    /// <code>
    /// "some_property_name".Dasherize() => "some-property-name"
    /// "some_longer_property_name".Dasherize() => "some-longer-property-name"
    /// </code>
    /// </example>
    public static string Dasherize(this string underscoredWord) =>
        underscoredWord.Replace('_', '-');

    /// <summary>
    /// Replaces all underscores in the string with hyphens. This is an alias for <see cref="Dasherize"/>.
    /// </summary>
    /// <param name="underscoredWord">The string containing underscores to be replaced with hyphens. Must not be null.</param>
    /// <returns>
    /// A string with all underscores replaced by hyphens.
    /// </returns>
    /// <remarks>
    /// This method is functionally identical to <see cref="Dasherize"/> and is provided for API clarity.
    /// </remarks>
    /// <example>
    /// <code>
    /// "some_property_name".Hyphenate() => "some-property-name"
    /// </code>
    /// </example>
    public static string Hyphenate(this string underscoredWord) =>
        Dasherize(underscoredWord);

    /// <summary>
    /// Converts a string to kebab-case (lowercase words separated by hyphens), transforming
    /// PascalCase, camelCase, spaces, and underscores into hyphenated lowercase text.
    /// </summary>
    /// <param name="input">The string to be converted to kebab-case. Must not be null.</param>
    /// <returns>
    /// A lowercase string with words separated by hyphens.
    /// </returns>
    /// <remarks>
    /// Kebab-case is commonly used for CSS class names, HTML attributes, and URL slugs.
    /// This is equivalent to calling <see cref="Underscore(string)"/> followed by <see cref="Dasherize"/>.
    /// Casing is culture-invariant.
    /// </remarks>
    /// <example>
    /// <code>
    /// "SomePropertyName".Kebaberize() => "some-property-name"
    /// "somePropertyName".Kebaberize() => "some-property-name"
    /// "some property name".Kebaberize() => "some-property-name"
    /// "some_property_name".Kebaberize() => "some-property-name"
    /// </code>
    /// </example>
    public static string Kebaberize(this string input) =>
        TryUnderscoreAscii(input, separator: '-', replaceUnderscore: true, preserveCase: false, out var result)
            ? result
            : Underscore(input)
                .Dasherize();

    /// <summary>
    /// Converts an English noun or noun phrase to its possessive form.
    /// </summary>
    /// <param name="word">The noun or noun phrase to convert.</param>
    /// <param name="inputIsPlural">Whether <paramref name="word"/> is plural.</param>
    /// <param name="useApostropheOnlyForSingularWordsEndingInS">
    /// Whether singular words ending in <c>s</c> should use only an apostrophe instead of <c>'s</c>.
    /// </param>
    /// <returns>The possessive form of <paramref name="word"/>.</returns>
    [return: NotNullIfNotNull(nameof(word))]
    public static string? ToPossessive(
        this string? word,
        bool inputIsPlural = false,
        bool useApostropheOnlyForSingularWordsEndingInS = false)
    {
        if (word is null || string.IsNullOrWhiteSpace(word))
        {
            return word;
        }

        var endsInS = word.EndsWith("s", StringComparison.OrdinalIgnoreCase);
        return inputIsPlural && endsInS || useApostropheOnlyForSingularWordsEndingInS && endsInS
            ? StringHumanizeExtensions.Concat(word.AsSpan(), '\'')
            : StringHumanizeExtensions.Concat(word.AsSpan(), "'s".AsSpan());
    }

    static bool TryUnderscoreAscii(
        string input,
        char separator,
        bool replaceUnderscore,
        bool preserveCase,
        [NotNullWhen(true)] out string? result)
    {
        result = null;
        if (!IsAscii(input))
        {
            return false;
        }

        var textInfo = CultureInfo.InvariantCulture.TextInfo;
        var buffer = new char[Math.Max(1, input.Length * 2)];
        var pos = 0;
        for (var i = 0; i < input.Length; i++)
        {
            var c = input[i];
            if (c == '-' || char.IsWhiteSpace(c) || (replaceUnderscore && c == '_'))
            {
                buffer[pos++] = separator;
                continue;
            }

            if (IsAsciiUpper(c))
            {
                if (pos > 0 && buffer[pos - 1] != separator &&
                    (IsPreviousLowerOrDigit(input, i) || IsAcronymBoundary(input, i)))
                {
                    buffer[pos++] = separator;
                }

                buffer[pos++] = preserveCase ? c : textInfo.ToLower(c);
                continue;
            }

            buffer[pos++] = preserveCase ? c : textInfo.ToLower(c);
        }

        result = new(buffer, 0, pos);
        return true;
    }

    static bool IsPreviousLowerOrDigit(string input, int index) =>
        index > 0 && (IsAsciiLower(input[index - 1]) || IsAsciiDigit(input[index - 1]));

    static bool IsAcronymBoundary(string input, int index) =>
        index > 0 && IsAsciiUpper(input[index - 1]) &&
        index + 1 < input.Length && IsAsciiLower(input[index + 1]);

    static bool IsAscii(string input)
    {
        for (var i = 0; i < input.Length; i++)
        {
            if (input[i] > '\u007F')
            {
                return false;
            }
        }

        return true;
    }

    static bool IsAsciiUpper(char c) =>
        c is >= 'A' and <= 'Z';

    static bool IsAsciiLower(char c) =>
        c is >= 'a' and <= 'z';

    static bool IsAsciiDigit(char c) =>
        c is >= '0' and <= '9';
}