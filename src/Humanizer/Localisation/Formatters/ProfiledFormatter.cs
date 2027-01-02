using System.Diagnostics;

namespace Humanizer;

/// <summary>
/// Describes how a profile detects grammatical-number forms.
/// </summary>
enum FormatterNumberDetectorKind
{
    /// <summary>
    /// Use the default grammatical form without applying a number-specific override.
    /// </summary>
    None,

    /// <summary>
    /// Use singular for one item and plural for every other item.
    /// </summary>
    SingularPlural,

    /// <summary>
    /// Use singular, dual, plural, and default forms in the style of Arabic plural rules.
    /// </summary>
    ArabicLike,

    /// <summary>
    /// Use the full Arabic cardinal categories, including modulo-100 few and many forms.
    /// </summary>
    ArabicCardinal,

    /// <summary>
    /// Use the Maltese categories, where eleven through nineteen take a linked singular noun.
    /// </summary>
    Maltese,

    /// <summary>
    /// Use the Irish categories, with separate noun forms after three through six and after seven through ten.
    /// </summary>
    Irish,

    /// <summary>
    /// Use singular for values ending in one, except eleven, and the default form for every other value.
    /// </summary>
    SingularEndingInOne,

    /// <summary>
    /// Use a paucal form for values between two and four.
    /// </summary>
    Between2And4Paucal,

    /// <summary>
    /// Use the Polish paucal form for values ending in two through four, except twelve through fourteen.
    /// </summary>
    Polish,

    /// <summary>
    /// Use the South Slavic singular, paucal, and default rules.
    /// </summary>
    SouthSlavic,

    /// <summary>
    /// Use the Slovenian singular, dual, paucal, and default rules.
    /// </summary>
    Slovenian,

    /// <summary>
    /// Use the Russian grammatical-number detector.
    /// </summary>
    Russian,

    /// <summary>
    /// Use the Lithuanian grammatical-number detector.
    /// </summary>
    Lithuanian
}

/// <summary>
/// Represents the grammatical form selected by a profile detector.
/// </summary>
enum FormatterNumberForm
{
    /// <summary>
    /// Use the resource key without a grammatical suffix.
    /// </summary>
    Default,

    /// <summary>
    /// Use the zero form.
    /// </summary>
    Zero,

    /// <summary>
    /// Use the singular form.
    /// </summary>
    Singular,

    /// <summary>
    /// Use the dual form.
    /// </summary>
    Dual,

    /// <summary>
    /// Use the paucal form.
    /// </summary>
    Paucal,

    /// <summary>
    /// Use the plural form.
    /// </summary>
    Plural,

    /// <summary>
    /// Use the many form.
    /// </summary>
    Many
}

/// <summary>
/// Describes how a profile can transform data-unit fallbacks when no exact resource exists.
/// </summary>
enum FormatterDataUnitFallbackTransform
{
    /// <summary>
    /// Leave the fallback string unchanged.
    /// </summary>
    None,

    /// <summary>
    /// Remove a trailing <c>s</c> from the fallback string.
    /// </summary>
    TrimTrailingS,

    /// <summary>
    /// Apply the Latvian singular/plural fallback adjustment.
    /// </summary>
    Latvian
}

/// <summary>
/// Describes whether a profile inserts a locale-specific preposition placeholder.
/// </summary>
enum FormatterPrepositionMode
{
    /// <summary>
    /// Do not inject a preposition placeholder.
    /// </summary>
    None,

    /// <summary>
    /// Insert the Romanian <c>de</c> preposition when required.
    /// </summary>
    RomanianDe
}

/// <summary>
/// Describes whether a profile uses a locale-specific secondary placeholder.
/// </summary>
enum FormatterSecondaryPlaceholderMode
{
    /// <summary>
    /// Do not use a secondary placeholder.
    /// </summary>
    None,

    /// <summary>
    /// Use the Luxembourgish Eifeler-rule placeholder.
    /// </summary>
    LuxembourgishEifelerN,

    /// <summary>
    /// Link a number in words to the noun after it: -ng after a vowel, -g after n, and na after any other consonant.
    /// </summary>
    FilipinoLinker
}

[Flags]
enum FormatterTimeUnitMask
{
    None = 0,
    Millisecond = 1 << 0,
    Second = 1 << 1,
    Minute = 1 << 2,
    Hour = 1 << 3,
    Day = 1 << 4,
    Week = 1 << 5,
    Month = 1 << 6,
    Year = 1 << 7,
    All = Millisecond | Second | Minute | Hour | Day | Week | Month | Year
}

[Flags]
enum FormatterTenseMask
{
    None = 0,
    Past = 1 << 0,
    Future = 1 << 1,
    Both = Past | Future
}

/// <summary>
/// DefaultFormatter variant that applies declarative locale profile data.
/// </summary>
// Shared formatter kernel used whenever a locale can be expressed as declarative resource-key,
// suffix, preposition, and gender-selection rules. The generator builds FormatterProfile
// instances from locale-owned YAML so runtime formatting stays branch-light and parse-free.
sealed class ProfiledFormatter(CultureInfo culture, FormatterProfile profile) : DefaultFormatter(culture), IFractionalTimeSpanFormatter
{
    const char LuxembourgishEifelerSuffix = 'n';
    readonly FormatterProfile profile = profile;

    /// <summary>
    /// Converts numbers using a gender-aware rule when the profile provides one.
    /// </summary>
    protected override string NumberToWords(TimeUnit unit, int number, CultureInfo culture) =>
        // Czech and Slovak counts above four take a genitive plural noun and an invariant number word.
        GetTimeUnitGender(unit) is { } gender &&
        (number <= 4 || profile.PhraseDetector != FormatterNumberDetectorKind.Between2And4Paucal)
            ? profile.UnitWordForm == WordForm.Normal
                ? number.ToWords(gender, culture)
                : number.ToWords(profile.UnitWordForm, gender, culture)
            : base.NumberToWords(unit, number, culture);

    internal override GrammaticalGender? GetTimeUnitGender(TimeUnit unit) =>
        profile.UnitGenders.TryGetValue(unit, out var gender) ? gender : null;

    internal override FormatterNumberForm GetDatePhraseForm(TimeUnit unit, Tense tense, int number)
        => TryGetExactDateForm(unit, tense, number, out var form)
            ? form
            : DetectNumberForm(number, profile.PhraseDetector);

    internal override FormatterNumberForm GetTimeSpanPhraseForm(TimeUnit unit, int number, bool toWords)
        => TryGetExactTimeSpanForm(unit, number, out var form)
            ? form
            : DetectNumberForm(number, profile.PhraseDetector);

    internal override FormatterNumberForm GetFractionalTimeSpanPhraseForm(
        decimal seconds,
        CardinalPluralCategory category) =>
        profile.PhraseDetector switch
        {
            FormatterNumberDetectorKind.SingularPlural =>
                category == CardinalPluralCategory.One
                    ? FormatterNumberForm.Singular
                    : FormatterNumberForm.Plural,
            FormatterNumberDetectorKind.ArabicLike => category switch
            {
                CardinalPluralCategory.Two => FormatterNumberForm.Dual,
                CardinalPluralCategory.Few => FormatterNumberForm.Plural,
                CardinalPluralCategory.Many when seconds is >= 3 and <= 10 => FormatterNumberForm.Plural,
                _ => FormatterNumberForm.Default
            },
            FormatterNumberDetectorKind.ArabicCardinal => category switch
            {
                CardinalPluralCategory.Two => FormatterNumberForm.Dual,
                CardinalPluralCategory.Few => FormatterNumberForm.Plural,
                CardinalPluralCategory.Many => FormatterNumberForm.Many,
                _ => FormatterNumberForm.Default
            },
            FormatterNumberDetectorKind.Maltese or FormatterNumberDetectorKind.Irish => category switch
            {
                CardinalPluralCategory.One => FormatterNumberForm.Singular,
                CardinalPluralCategory.Two => FormatterNumberForm.Dual,
                CardinalPluralCategory.Few => FormatterNumberForm.Plural,
                CardinalPluralCategory.Many => FormatterNumberForm.Many,
                _ => FormatterNumberForm.Default
            },
            FormatterNumberDetectorKind.Between2And4Paucal => category switch
            {
                CardinalPluralCategory.One => FormatterNumberForm.Singular,
                CardinalPluralCategory.Few => FormatterNumberForm.Paucal,
                CardinalPluralCategory.Many => FormatterNumberForm.Plural,
                _ => FormatterNumberForm.Default
            },
            // These languages use Other only for fractions, which take the same form of "second" as Few.
            FormatterNumberDetectorKind.Polish or FormatterNumberDetectorKind.Russian => category switch
            {
                CardinalPluralCategory.One => FormatterNumberForm.Singular,
                CardinalPluralCategory.Few or CardinalPluralCategory.Other => FormatterNumberForm.Paucal,
                _ => FormatterNumberForm.Default
            },
            FormatterNumberDetectorKind.SouthSlavic => category switch
            {
                CardinalPluralCategory.One => FormatterNumberForm.Singular,
                CardinalPluralCategory.Few => FormatterNumberForm.Paucal,
                _ => FormatterNumberForm.Default
            },
            FormatterNumberDetectorKind.Slovenian => category switch
            {
                CardinalPluralCategory.One => FormatterNumberForm.Singular,
                CardinalPluralCategory.Two => FormatterNumberForm.Dual,
                CardinalPluralCategory.Few => FormatterNumberForm.Paucal,
                _ => FormatterNumberForm.Default
            },
            FormatterNumberDetectorKind.Lithuanian => category switch
            {
                CardinalPluralCategory.One => FormatterNumberForm.Singular,
                CardinalPluralCategory.Few or CardinalPluralCategory.Many => FormatterNumberForm.Default,
                _ => FormatterNumberForm.Plural
            },
            _ => base.GetFractionalTimeSpanPhraseForm(seconds, category)
        };

    internal override FormatterNumberForm GetCaseAwareTimeSpanPhraseForm(TimeUnit unit, int number)
        => TryGetExactTimeSpanForm(unit, number, out var form)
            ? form
            : DetectNumberForm(
                number,
                profile.CaseTimeSpanDetector == FormatterNumberDetectorKind.None
                    ? profile.PhraseDetector
                    : profile.CaseTimeSpanDetector);

    internal override FormatterNumberForm GetDataUnitPhraseForm(DataUnit dataUnit, double count) =>
        profile.DataUnitDetector == FormatterNumberDetectorKind.None &&
        dataUnit is >= DataUnit.DecimalKilobyte and <= DataUnit.BinaryPebibyte
            ? base.GetDataUnitPhraseForm(dataUnit, count)
            : NeedsPluralCategory(count) &&
              LocalizedInflectionCatalog.TrySelectCategory(Culture, count, out var category)
                ? GetDataUnitPhraseForm(dataUnit, (decimal)count, category)
                : DetectDataUnitForm(count, profile.DataUnitDetector, profile.DataUnitNonIntegralForm);

    // The number detectors give one form for every fraction and count 0 as a plural, which is wrong in some languages.
    bool NeedsPluralCategory(double count) =>
        (count is 0 || count % 1 is not 0) &&
        profile.DataUnitDetector != FormatterNumberDetectorKind.None &&
        profile.DataUnitNonIntegralForm == FormatterNumberForm.Default;

    internal override FormatterNumberForm GetDataUnitPhraseForm(
        DataUnit dataUnit,
        decimal count,
        CardinalPluralCategory category) =>
        profile.DataUnitNonIntegralForm != FormatterNumberForm.Default && decimal.Truncate(count) != count
            ? profile.DataUnitNonIntegralForm
            : profile.DataUnitDetector switch
            {
                FormatterNumberDetectorKind.None or FormatterNumberDetectorKind.SingularEndingInOne =>
                    category == CardinalPluralCategory.One ? FormatterNumberForm.Singular : FormatterNumberForm.Default,
                FormatterNumberDetectorKind.SingularPlural =>
                    category == CardinalPluralCategory.One ? FormatterNumberForm.Singular : FormatterNumberForm.Plural,
                FormatterNumberDetectorKind.ArabicLike => category switch
                {
                    CardinalPluralCategory.One when count == 1 => FormatterNumberForm.Singular,
                    CardinalPluralCategory.Two => FormatterNumberForm.Dual,
                    CardinalPluralCategory.Few => FormatterNumberForm.Plural,
                    CardinalPluralCategory.Many when count is >= 3 and <= 10 => FormatterNumberForm.Plural,
                    _ => FormatterNumberForm.Default
                },
                FormatterNumberDetectorKind.Maltese or FormatterNumberDetectorKind.Irish => category switch
                {
                    CardinalPluralCategory.One => FormatterNumberForm.Singular,
                    CardinalPluralCategory.Two => FormatterNumberForm.Dual,
                    CardinalPluralCategory.Few => FormatterNumberForm.Plural,
                    CardinalPluralCategory.Many => FormatterNumberForm.Many,
                    _ => FormatterNumberForm.Default
                },
                FormatterNumberDetectorKind.Between2And4Paucal => category switch
                {
                    CardinalPluralCategory.One => FormatterNumberForm.Singular,
                    CardinalPluralCategory.Few => FormatterNumberForm.Paucal,
                    CardinalPluralCategory.Many => FormatterNumberForm.Plural,
                    _ => FormatterNumberForm.Default
                },
                FormatterNumberDetectorKind.Polish => category switch
                {
                    CardinalPluralCategory.One => FormatterNumberForm.Singular,
                    CardinalPluralCategory.Few => FormatterNumberForm.Paucal,
                    _ => FormatterNumberForm.Default
                },
                FormatterNumberDetectorKind.SouthSlavic or FormatterNumberDetectorKind.Russian => category switch
                {
                    CardinalPluralCategory.One => FormatterNumberForm.Singular,
                    CardinalPluralCategory.Few => FormatterNumberForm.Paucal,
                    _ => FormatterNumberForm.Default
                },
                FormatterNumberDetectorKind.Slovenian => category switch
                {
                    CardinalPluralCategory.One => FormatterNumberForm.Singular,
                    CardinalPluralCategory.Two => FormatterNumberForm.Dual,
                    CardinalPluralCategory.Few => FormatterNumberForm.Paucal,
                    _ => FormatterNumberForm.Default
                },
                FormatterNumberDetectorKind.Lithuanian => category switch
                {
                    CardinalPluralCategory.One => FormatterNumberForm.Singular,
                    CardinalPluralCategory.Few => FormatterNumberForm.Default,
                    _ => FormatterNumberForm.Plural
                },
                _ => throw new UnreachableException()
            };

    internal override string GetDataUnitPhrasePrefix(double count) =>
        profile.PrepositionMode == FormatterPrepositionMode.RomanianDe &&
        count % 1 is 0 &&
        Math.Abs(count) < long.MaxValue &&
        ShouldUseRomanianPreposition((long)count)
            ? "de "
            : string.Empty;

    internal override string GetDataUnitPhrasePrefix(
        DataUnit dataUnit,
        decimal count,
        CardinalPluralCategory category) =>
        profile.PrepositionMode == FormatterPrepositionMode.RomanianDe &&
        (dataUnit is DataUnit.Bit or DataUnit.Byte ||
         dataUnit is >= DataUnit.DecimalKilobyte and <= DataUnit.BinaryPebibyte) &&
        ShouldUseRomanianPreposition(count)
            ? "de "
            : string.Empty;

    internal override string ResolveDatePhraseForms(LocalizedPhraseForms forms, FormatterNumberForm form) =>
        ResolveProfiledPhraseForms(forms, form, profile.PhraseDetector);

    internal override string ResolveTimeSpanPhraseForms(LocalizedPhraseForms forms, FormatterNumberForm form) =>
        ResolveProfiledPhraseForms(forms, form, profile.PhraseDetector);

    internal override string ResolveCaseAwareTimeSpanPhraseForms(LocalizedPhraseForms forms, FormatterNumberForm form) =>
        ResolveProfiledPhraseForms(
            forms,
            form,
            profile.CaseTimeSpanDetector == FormatterNumberDetectorKind.None
                ? profile.PhraseDetector
                : profile.CaseTimeSpanDetector);

    internal override string ResolveDataUnitPhraseForms(LocalizedPhraseForms forms, FormatterNumberForm form) =>
        ResolveProfiledPhraseForms(forms, form, profile.DataUnitDetector);

    internal override bool ShouldUseDatePhraseTable(TimeUnit unit, Tense tense, int count, LocalizedDatePhrase phrase) =>
        true;

    internal override bool ShouldUseTimeSpanPhraseTable(TimeUnit unit, int count, bool toWords, LocalizedTimeSpanPhrase phrase) =>
        true;

    internal override bool ShouldUseDatePhraseTemplate(TimeUnit unit, Tense tense, int count, LocalizedDatePhrase phrase)
        => count == 2 &&
            phrase.Template is { Name: "two" } &&
            HasExactDateTwoForm(unit, tense, count);

    internal override bool ShouldAppendImplicitDataUnitPluralSuffix(DataUnit dataUnit, double count, FormatterNumberForm form, LocalizedPhraseForms forms, PhraseTemplate? template) =>
        profile.DataUnitDetector == FormatterNumberDetectorKind.None &&
        base.ShouldAppendImplicitDataUnitPluralSuffix(dataUnit, count, form, forms, template);

    internal override bool ShouldAppendImplicitDataUnitPluralSuffixExact(
        FormatterNumberForm form,
        LocalizedPhraseForms forms) =>
        profile.DataUnitDetector == FormatterNumberDetectorKind.None &&
        base.ShouldAppendImplicitDataUnitPluralSuffixExact(form, forms);

    internal override string TransformDataUnitResult(DataUnit dataUnit, double count, FormatterNumberForm form, string result, LocalizedPhraseForms forms, PhraseTemplate? template) =>
        profile.DataUnitFallbackTransform == FormatterDataUnitFallbackTransform.None ||
        profile.DataUnitDetector != FormatterNumberDetectorKind.None
            ? result
            : ApplyFallbackTransform(result, count, profile.DataUnitFallbackTransform);

    internal override string GetDatePhraseSecondaryPlaceholder(TimeUnit unit, Tense tense, int count) =>
        GetSecondaryPlaceholder(unit, count);

    internal override string GetTimeSpanPhraseSecondaryPlaceholder(TimeUnit unit, decimal count, bool toWords) =>
        profile.SecondaryPlaceholderMode == FormatterSecondaryPlaceholderMode.FilipinoLinker && toWords
            ? GetFilipinoLinker(NumberToWords(unit, decimal.ToInt32(count), Culture))
            : GetSecondaryPlaceholder(unit, count);

    /// <summary>
    /// Detects the grammatical form for data-unit counts.
    /// </summary>
    static FormatterNumberForm DetectDataUnitForm(double count, FormatterNumberDetectorKind detector, FormatterNumberForm nonIntegralForm)
    {
        var absoluteCount = Math.Abs(count);
        // Fractional counts often need a dedicated form, so we check the non-integral branch before folding
        // into the integer detector logic.
        if (absoluteCount % 1 != 0)
        {
            return nonIntegralForm;
        }

        var normalizedCount = absoluteCount <= int.MaxValue
            ? (int)absoluteCount
            : 100 + (int)(absoluteCount % 100);

        return DetectNumberForm(normalizedCount, detector);
    }

    /// <summary>
    /// Detects the grammatical form for integer counts.
    /// </summary>
    internal static FormatterNumberForm DetectNumberForm(int number, FormatterNumberDetectorKind detector)
    {
        var absoluteNumber = number == int.MinValue
            ? 100 + (int)Math.Abs((long)number % 100)
            : Math.Abs(number);

        return detector switch
        {
            FormatterNumberDetectorKind.None => FormatterNumberForm.Default,
            FormatterNumberDetectorKind.SingularPlural => absoluteNumber == 1 ? FormatterNumberForm.Singular : FormatterNumberForm.Plural,
            FormatterNumberDetectorKind.SingularEndingInOne =>
                absoluteNumber % 10 == 1 && absoluteNumber % 100 != 11 ? FormatterNumberForm.Singular : FormatterNumberForm.Default,
            FormatterNumberDetectorKind.ArabicLike => absoluteNumber switch
            {
                1 => FormatterNumberForm.Singular,
                2 => FormatterNumberForm.Dual,
                >= 3 and <= 10 => FormatterNumberForm.Plural,
                _ => FormatterNumberForm.Default
            },
            FormatterNumberDetectorKind.ArabicCardinal => absoluteNumber switch
            {
                0 => FormatterNumberForm.Zero,
                1 => FormatterNumberForm.Singular,
                2 => FormatterNumberForm.Dual,
                _ when absoluteNumber % 100 is >= 3 and <= 10 => FormatterNumberForm.Plural,
                _ when absoluteNumber % 100 is >= 11 and <= 99 => FormatterNumberForm.Many,
                _ => FormatterNumberForm.Default
            },
            FormatterNumberDetectorKind.Maltese => absoluteNumber switch
            {
                0 => FormatterNumberForm.Plural,
                1 => FormatterNumberForm.Singular,
                2 => FormatterNumberForm.Dual,
                _ when absoluteNumber % 100 is >= 3 and <= 10 => FormatterNumberForm.Plural,
                _ when absoluteNumber % 100 is >= 11 and <= 19 => FormatterNumberForm.Many,
                _ => FormatterNumberForm.Default
            },
            FormatterNumberDetectorKind.Irish => absoluteNumber switch
            {
                1 => FormatterNumberForm.Singular,
                2 => FormatterNumberForm.Dual,
                >= 3 and <= 6 => FormatterNumberForm.Plural,
                >= 7 and <= 10 => FormatterNumberForm.Many,
                _ => FormatterNumberForm.Default
            },
            FormatterNumberDetectorKind.Between2And4Paucal => absoluteNumber switch
            {
                1 => FormatterNumberForm.Singular,
                > 1 and < 5 => FormatterNumberForm.Paucal,
                _ => FormatterNumberForm.Default
            },
            FormatterNumberDetectorKind.Polish => DetectPolishForm(absoluteNumber),
            FormatterNumberDetectorKind.SouthSlavic => DetectSouthSlavicForm(absoluteNumber),
            FormatterNumberDetectorKind.Slovenian => (absoluteNumber % 100) switch
            {
                1 => FormatterNumberForm.Singular,
                2 => FormatterNumberForm.Dual,
                3 or 4 => FormatterNumberForm.Paucal,
                _ => FormatterNumberForm.Default
            },
            FormatterNumberDetectorKind.Russian => RussianGrammaticalNumberDetector.Detect(absoluteNumber) switch
            {
                RussianGrammaticalNumber.Singular => FormatterNumberForm.Singular,
                RussianGrammaticalNumber.Paucal => FormatterNumberForm.Paucal,
                _ => FormatterNumberForm.Default
            },
            FormatterNumberDetectorKind.Lithuanian => LithuanianNumberFormDetector.Detect(absoluteNumber) switch
            {
                LithuanianNumberForm.Singular => FormatterNumberForm.Singular,
                LithuanianNumberForm.GenitivePlural => FormatterNumberForm.Plural,
                _ => FormatterNumberForm.Default
            },
            _ => throw new UnreachableException()
        };
    }

    internal static string ResolveProfiledPhraseForms(LocalizedPhraseForms forms, FormatterNumberForm form, FormatterNumberDetectorKind detector) =>
        detector switch
        {
            FormatterNumberDetectorKind.Between2And4Paucal or FormatterNumberDetectorKind.SouthSlavic => form switch
            {
                FormatterNumberForm.Paucal => forms.Paucal ?? forms.Default,
                FormatterNumberForm.Dual => forms.Dual ?? forms.Singular ?? forms.Paucal ?? forms.Default,
                _ => forms.Resolve(form)
            },
            FormatterNumberDetectorKind.Slovenian => form switch
            {
                FormatterNumberForm.Dual => forms.Dual ?? forms.Singular ?? forms.Default,
                FormatterNumberForm.Paucal => forms.Paucal ?? forms.Default,
                _ => forms.Resolve(form)
            },
            FormatterNumberDetectorKind.Russian => form switch
            {
                FormatterNumberForm.Paucal => forms.Paucal ?? forms.Dual ?? forms.Default,
                _ => forms.Resolve(form)
            },
            _ => forms.Resolve(form)
        };

    static FormatterNumberForm DetectPolishForm(int absoluteNumber) =>
        absoluteNumber % 10 is > 1 and < 5 && absoluteNumber % 100 is not 12 and not 13 and not 14
            ? FormatterNumberForm.Paucal
            : absoluteNumber == 1
                ? FormatterNumberForm.Singular
                : FormatterNumberForm.Default;

    /// <summary>
    /// Detects the South Slavic singular and paucal forms.
    /// </summary>
    static FormatterNumberForm DetectSouthSlavicForm(int absoluteNumber)
    {
        var mod10 = absoluteNumber % 10;
        var mod100 = absoluteNumber % 100;

        // Values ending in 11-14 use the default form even when the last digit looks singular or paucal.
        if (mod10 == 1 && mod100 != 11)
        {
            return FormatterNumberForm.Singular;
        }

        return mod10 is > 1 and < 5 && mod100 is not 12 and not 13 and not 14
            ? FormatterNumberForm.Paucal
            : FormatterNumberForm.Default;
    }

    /// <summary>
    /// Applies a lightweight fallback transformation when the locale does not provide an exact resource.
    /// </summary>
    static string ApplyFallbackTransform(string resourceValue, double count, FormatterDataUnitFallbackTransform transform) =>
        transform switch
        {
            FormatterDataUnitFallbackTransform.None => resourceValue,
            FormatterDataUnitFallbackTransform.TrimTrailingS => resourceValue.TrimEnd('s'),
            FormatterDataUnitFallbackTransform.Latvian => count == 1
                ? resourceValue.TrimEnd('i') + 's'
                : resourceValue.TrimEnd('s'),
            _ => throw new UnreachableException()
        };

    bool TryGetExactDateForm(TimeUnit unit, Tense tense, int number, out FormatterNumberForm form)
    {
        foreach (var rule in profile.ExactDateForms)
        {
            if (rule.AppliesTo(unit, tense, number))
            {
                form = rule.Form;
                return true;
            }
        }

        form = default;
        return false;
    }

    bool TryGetExactTimeSpanForm(TimeUnit unit, int number, out FormatterNumberForm form)
    {
        foreach (var rule in profile.ExactTimeSpanForms)
        {
            if (rule.AppliesTo(unit, number))
            {
                form = rule.Form;
                return true;
            }
        }

        form = default;
        return false;
    }

    /// <summary>
    /// Determines whether Romanian needs the <c>de</c> preposition for the current value. Zero and decimal fractions never take it.
    /// </summary>
    static bool ShouldUseRomanianPreposition(decimal number)
    {
        var numeral = Math.Abs(number % 100);
        return number != 0 && decimal.Truncate(number) == number && numeral is < 1 or > 19;
    }

    string GetSecondaryPlaceholder(TimeUnit unit, decimal number) =>
        (profile.PrepositionMode, profile.SecondaryPlaceholderMode) switch
        {
            (FormatterPrepositionMode.None, FormatterSecondaryPlaceholderMode.None or FormatterSecondaryPlaceholderMode.FilipinoLinker) =>
                string.Empty,
            (FormatterPrepositionMode.RomanianDe, FormatterSecondaryPlaceholderMode.None) =>
                ShouldUseRomanianPreposition(number) ? " de" : string.Empty,
            (FormatterPrepositionMode.None, FormatterSecondaryPlaceholderMode.LuxembourgishEifelerN) =>
                EifelerRule.DoesApply(
                    NumberToWords(
                        unit,
                        number >= int.MaxValue
                            ? int.MaxValue
                            : decimal.ToInt32(decimal.Truncate(number)),
                        Culture).AsSpan())
                    ? string.Empty
                    : LuxembourgishEifelerSuffix.ToString(),
            _ => throw new UnreachableException()
        };

    static string GetFilipinoLinker(string words) =>
        words[^1] switch
        {
            'a' or 'e' or 'i' or 'o' or 'u' => "ng",
            'n' => "g",
            _ => " na"
        };

    bool HasExactDateTwoForm(TimeUnit unit, Tense tense, int number)
    {
        foreach (var rule in profile.ExactDateForms)
        {
            if (rule.AppliesTo(unit, tense, number))
            {
                return true;
            }
        }

        return false;
    }
}

/// <summary>
/// Describes the declarative rules used by <see cref="ProfiledFormatter"/> for one locale.
/// </summary>
// Compact generated rule object for ProfiledFormatter. Each field corresponds to one structural
// formatting concern rather than to a locale name so new locales usually stay data-only.
sealed record FormatterProfile
{
    /// <summary>
    /// Initializes a profile with the generated rule tables for one locale.
    /// </summary>
    /// <param name="phraseDetector">The detector used for date and time-span grammatical forms.</param>
    /// <param name="exactDateForms">Exact-number date form rules that take precedence over the generic detector.</param>
    /// <param name="exactTimeSpanForms">Exact-number time-span form rules that take precedence over the generic detector.</param>
    /// <param name="dataUnitDetector">The detector used for data-unit word forms.</param>
    /// <param name="dataUnitNonIntegralForm">The form to use for non-integral data-unit counts.</param>
    /// <param name="dataUnitFallbackTransform">The fallback transform applied when an exact data-unit resource is missing.</param>
    /// <param name="prepositionMode">The mode that controls locale-specific preposition placeholders.</param>
    /// <param name="secondaryPlaceholderMode">The mode that controls locale-specific secondary placeholders.</param>
    /// <param name="unitGenders">Optional grammatical genders used when converting units to words.</param>
    /// <param name="caseTimeSpanDetector">The detector used only for grammatical-case duration phrases.</param>
    /// <param name="unitWordForm">The word form requested for numbers before a unit that has a gender.</param>
    public FormatterProfile(
        FormatterNumberDetectorKind phraseDetector,
        FormatterDateFormRule[] exactDateForms,
        FormatterTimeSpanFormRule[] exactTimeSpanForms,
        FormatterNumberDetectorKind dataUnitDetector,
        FormatterNumberForm dataUnitNonIntegralForm,
        FormatterDataUnitFallbackTransform dataUnitFallbackTransform,
        FormatterPrepositionMode prepositionMode,
        FormatterSecondaryPlaceholderMode secondaryPlaceholderMode,
        FrozenDictionary<TimeUnit, GrammaticalGender>? unitGenders = null,
        FormatterNumberDetectorKind caseTimeSpanDetector = FormatterNumberDetectorKind.None,
        WordForm unitWordForm = WordForm.Normal)
    {
        PhraseDetector = phraseDetector;
        ExactDateForms = exactDateForms;
        ExactTimeSpanForms = exactTimeSpanForms;
        DataUnitDetector = dataUnitDetector;
        DataUnitNonIntegralForm = dataUnitNonIntegralForm;
        DataUnitFallbackTransform = dataUnitFallbackTransform;
        PrepositionMode = prepositionMode;
        SecondaryPlaceholderMode = secondaryPlaceholderMode;
        UnitGenders = unitGenders ?? FrozenDictionary<TimeUnit, GrammaticalGender>.Empty;
        CaseTimeSpanDetector = caseTimeSpanDetector;
        UnitWordForm = unitWordForm;
    }

    /// <summary>
    /// Gets the detector used for date and time-span grammatical forms.
    /// </summary>
    public FormatterNumberDetectorKind PhraseDetector { get; }

    /// <summary>
    /// Gets the exact-number date overrides that take precedence over the generic detector.
    /// </summary>
    public FormatterDateFormRule[] ExactDateForms { get; }

    /// <summary>
    /// Gets the exact-number time-span overrides that take precedence over the generic detector.
    /// </summary>
    public FormatterTimeSpanFormRule[] ExactTimeSpanForms { get; }

    /// <summary>
    /// Gets the detector used for data-unit word forms.
    /// </summary>
    public FormatterNumberDetectorKind DataUnitDetector { get; }

    /// <summary>
    /// Gets the form to use for non-integral data-unit counts.
    /// </summary>
    public FormatterNumberForm DataUnitNonIntegralForm { get; }

    /// <summary>
    /// Gets the fallback transform applied when a locale does not define an exact data-unit resource.
    /// </summary>
    public FormatterDataUnitFallbackTransform DataUnitFallbackTransform { get; }

    /// <summary>
    /// Gets the mode that controls whether a locale injects a preposition placeholder.
    /// </summary>
    public FormatterPrepositionMode PrepositionMode { get; }

    /// <summary>
    /// Gets the mode that controls whether a locale injects a secondary placeholder.
    /// </summary>
    public FormatterSecondaryPlaceholderMode SecondaryPlaceholderMode { get; }

    /// <summary>
    /// Gets the optional grammatical genders used when converting units to words.
    /// </summary>
    public FrozenDictionary<TimeUnit, GrammaticalGender> UnitGenders { get; }

    /// <summary>
    /// Gets the word form requested for numbers before a unit that has a gender.
    /// </summary>
    public WordForm UnitWordForm { get; }

    /// <summary>
    /// Gets the detector used only for grammatical-case duration phrases.
    /// </summary>
    public FormatterNumberDetectorKind CaseTimeSpanDetector { get; }
}

/// <summary>
/// Describes an exact-number date form rule for a generated formatter profile.
/// </summary>
readonly record struct FormatterDateFormRule
{
    /// <summary>
    /// Initializes an exact-number date form rule.
    /// </summary>
    /// <param name="number">The number that triggers the rule.</param>
    /// <param name="units">The units covered by the rule.</param>
    /// <param name="tenses">The tenses covered by the rule.</param>
    /// <param name="form">The form selected when the rule matches.</param>
    public FormatterDateFormRule(int number, FormatterTimeUnitMask units, FormatterTenseMask tenses, FormatterNumberForm form)
    {
        Number = number;
        Units = units;
        Tenses = tenses;
        Form = form;
    }

    /// <summary>
    /// Gets the number that triggers the rule.
    /// </summary>
    public int Number { get; }

    /// <summary>
    /// Gets the units covered by the rule.
    /// </summary>
    public FormatterTimeUnitMask Units { get; }

    /// <summary>
    /// Gets the tenses covered by the rule.
    /// </summary>
    public FormatterTenseMask Tenses { get; }

    /// <summary>
    /// Gets the form selected when the rule matches.
    /// </summary>
    public FormatterNumberForm Form { get; }

    /// <summary>
    /// Determines whether the rule applies to the given date phrase.
    /// </summary>
    /// <param name="unit">The time unit being formatted.</param>
    /// <param name="tense">The tense being formatted.</param>
    /// <param name="number">The count being formatted.</param>
    /// <returns><c>true</c> when the rule applies; otherwise, <c>false</c>.</returns>
    public bool AppliesTo(TimeUnit unit, Tense tense, int number) =>
        number == Number &&
        (Units & GetTimeUnitMask(unit)) != 0 &&
        (Tenses & GetTenseMask(tense)) != 0;

    /// <summary>
    /// Maps runtime time units onto the generated rule mask.
    /// </summary>
    internal static FormatterTimeUnitMask GetTimeUnitMask(TimeUnit unit) =>
        unit switch
        {
            TimeUnit.Millisecond => FormatterTimeUnitMask.Millisecond,
            TimeUnit.Second => FormatterTimeUnitMask.Second,
            TimeUnit.Minute => FormatterTimeUnitMask.Minute,
            TimeUnit.Hour => FormatterTimeUnitMask.Hour,
            TimeUnit.Day => FormatterTimeUnitMask.Day,
            TimeUnit.Week => FormatterTimeUnitMask.Week,
            TimeUnit.Month => FormatterTimeUnitMask.Month,
            TimeUnit.Year => FormatterTimeUnitMask.Year,
            _ => FormatterTimeUnitMask.None
        };

    static FormatterTenseMask GetTenseMask(Tense tense) =>
        tense == Tense.Future
            ? FormatterTenseMask.Future
            : FormatterTenseMask.Past;
}

/// <summary>
/// Describes an exact-number time-span form rule for a generated formatter profile.
/// </summary>
readonly record struct FormatterTimeSpanFormRule
{
    /// <summary>
    /// Initializes an exact-number time-span form rule.
    /// </summary>
    /// <param name="number">The number that triggers the rule.</param>
    /// <param name="units">The units covered by the rule.</param>
    /// <param name="form">The form selected when the rule matches.</param>
    public FormatterTimeSpanFormRule(int number, FormatterTimeUnitMask units, FormatterNumberForm form)
    {
        Number = number;
        Units = units;
        Form = form;
    }

    /// <summary>
    /// Gets the number that triggers the rule.
    /// </summary>
    public int Number { get; }

    /// <summary>
    /// Gets the units covered by the rule.
    /// </summary>
    public FormatterTimeUnitMask Units { get; }

    /// <summary>
    /// Gets the form selected when the rule matches.
    /// </summary>
    public FormatterNumberForm Form { get; }

    /// <summary>
    /// Determines whether the rule applies to the given key and number.
    /// </summary>
    /// <param name="unit">The time unit being formatted.</param>
    /// <param name="number">The numeric value being formatted.</param>
    /// <returns><c>true</c> when the rule applies; otherwise, <c>false</c>.</returns>
    public bool AppliesTo(TimeUnit unit, int number) =>
        number == Number &&
        (Units & FormatterDateFormRule.GetTimeUnitMask(unit)) != 0;
}