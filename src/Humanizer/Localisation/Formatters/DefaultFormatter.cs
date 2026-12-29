namespace Humanizer;

/// <summary>
/// Provides the standard formatter implementation for Humanizer locales.
/// </summary>
public class DefaultFormatter : IGrammaticalCaseTimeSpanFormatter
{
    static readonly DefaultFormatter EnglishFallback = new(CultureInfo.GetCultureInfo("en"));
    readonly LocalePhraseTable phraseTable;
    private protected LocalePhraseTable PhraseTable => phraseTable;

    /// <summary>
    /// Gets the culture used to resolve resources and localized number words.
    /// </summary>
    protected CultureInfo Culture { get; }

    /// <summary>
    /// Initializes a new formatter for the specified culture.
    /// </summary>
    /// <param name="culture">The culture used to resolve resources and localized number words.</param>
    public DefaultFormatter(CultureInfo culture)
    {
        Culture = culture;
        phraseTable = LocalePhraseTableCatalog.Resolve(culture)
            ?? throw new InvalidOperationException("The generated locale phrase tables are missing the required English fallback.");
    }

    /// <summary>
    /// Initializes a new formatter for the specified locale code.
    /// </summary>
    /// <param name="localeCode">The locale code used to construct the formatter culture.</param>
    public DefaultFormatter(string localeCode)
        : this(new CultureInfo(localeCode))
    {
    }

    /// <inheritdoc/>
    public virtual string DateHumanize_Now() =>
        phraseTable.DateNow ?? "now";

    internal string DateHumanize_Today(string now) =>
        now == (phraseTable.DateNow ?? "now")
            ? phraseTable.DateToday ?? now
            : now;

    /// <inheritdoc/>
    public virtual string DateHumanize_Never() =>
        phraseTable.DateNever ?? "never";

    /// <inheritdoc/>
    public virtual string DateHumanize(TimeUnit timeUnit, Tense timeUnitTense, int unit) =>
        TryFormatDateFromPhraseTable(timeUnit, timeUnitTense, unit, out var result)
            ? result
            : throw new InvalidOperationException($"Missing generated relative-date phrase for '{Culture.Name}' and unit '{timeUnit}'.");

    /// <inheritdoc/>
    public virtual string TimeSpanHumanize_Zero() =>
        phraseTable.TimeSpanZero ?? "no time";

    /// <inheritdoc/>
    public virtual string TimeSpanHumanize(TimeUnit timeUnit, int unit, bool toWords = false) =>
        TryFormatTimeSpanFromPhraseTable(timeUnit, unit, toWords, out var result)
            ? result
            : throw new InvalidOperationException($"Missing generated time-span phrase for '{Culture.Name}' and unit '{timeUnit}'.");

    /// <summary>
    /// Returns the localized representation of a non-negative seconds value.
    /// </summary>
    /// <param name="seconds">The non-negative seconds value to format.</param>
    /// <param name="toSymbols">Whether the seconds unit is rendered as a symbol.</param>
    /// <returns>The localized seconds value.</returns>
    public virtual string TimeSpanHumanizeWithFractionalSeconds(decimal seconds, bool toSymbols)
    {
#if NET8_0_OR_GREATER
        ArgumentOutOfRangeException.ThrowIfNegative(seconds);
#else
        if (seconds < 0)
            throw new ArgumentOutOfRangeException(nameof(seconds));
#endif

        var visibleSeconds = decimal.Parse(
            seconds.ToString("0.#######", CultureInfo.InvariantCulture),
            CultureInfo.InvariantCulture);
        var countValue = visibleSeconds.ToString(
            "0.#######",
            LocaleNumberFormattingOverrides.GetFormattingNumberFormat(Culture));

        var category = ValidateFractionalSecondGrammar(visibleSeconds, toSymbols);

        if (toSymbols)
        {
            return string.Concat(countValue, TimeUnitHumanize(TimeUnit.Second));
        }

        if (!phraseTable.TryGetTimeSpanPhrase(TimeUnit.Second, out var phrase) ||
            phrase.Multiple is not { } multiple)
        {
            throw new InvalidOperationException($"Missing generated fractional-second phrase for '{Culture.Name}'.");
        }

        if (visibleSeconds == 1 && phrase.Single is { } single)
        {
            return single;
        }

        var form = GetFractionalTimeSpanPhraseForm(visibleSeconds, category);
        return RenderCountedPhrase(
            multiple,
            ResolveTimeSpanPhraseForms(multiple.Forms, form),
            countValue,
            GetTimeSpanPhraseSecondaryPlaceholder(TimeUnit.Second, visibleSeconds, false));
    }

    internal CardinalPluralCategory ValidateFractionalSecondGrammar(decimal seconds, bool toSymbols)
    {
        if (!LocalizedInflectionCatalog.TrySelectCategory(Culture, seconds, out var category))
        {
            throw new InvalidOperationException($"Missing generated fractional-second grammar for '{Culture.Name}'.");
        }

        if (!toSymbols &&
            (!phraseTable.TryGetTimeSpanPhrase(TimeUnit.Second, out var phrase) ||
             phrase.Multiple is null))
        {
            throw new InvalidOperationException($"Missing generated fractional-second phrase for '{Culture.Name}'.");
        }

        return category;
    }

    string IGrammaticalCaseTimeSpanFormatter.TimeSpanHumanize(
        TimeUnit timeUnit,
        int unit,
        GrammaticalCase grammaticalCase)
    {
        if (GetType().Assembly != typeof(DefaultFormatter).Assembly)
        {
            throw new NotSupportedException(
                $"Custom formatter type '{GetType().FullName}' must explicitly implement {nameof(IGrammaticalCaseTimeSpanFormatter)} to support grammatical-case-aware durations.");
        }

        if ((uint)grammaticalCase > (uint)GrammaticalCase.Causal)
        {
            throw new ArgumentOutOfRangeException(nameof(grammaticalCase), grammaticalCase, "Unsupported grammatical case.");
        }

        if ((uint)timeUnit > (uint)TimeUnit.Year)
        {
            throw new ArgumentOutOfRangeException(nameof(timeUnit), timeUnit, "Unsupported time unit.");
        }

        var table = LocaleDurationCaseTableCatalog.Resolve(Culture)
            ?? throw new NotSupportedException(
                $"Culture '{Culture.Name}' has no grammatical-case classification for duration phrases.");

        if (table.Classification == LocaleDurationCaseClassification.Unsupported)
        {
            throw new NotSupportedException(
                $"Culture '{Culture.Name}' has an applicable grammatical case system, but verified duration forms are unavailable.");
        }

        if (table.Classification == LocaleDurationCaseClassification.NotApplicable)
        {
            throw new NotSupportedException(
                $"Culture '{Culture.Name}' does not support grammatical-case duration phrases.");
        }

        if (!table.TryGetCase(grammaticalCase, out var caseOverlay))
        {
            throw new NotSupportedException(
                $"Culture '{Culture.Name}' does not support grammatical case '{grammaticalCase}' for duration phrases.");
        }

        var unitOverlay = caseOverlay.Units[(int)timeUnit];
        return unitOverlay.Kind switch
        {
            LocalizedDurationCaseUnitKind.SameAsNominative => FormatCaseAwareNominative(timeUnit, unit),
            LocalizedDurationCaseUnitKind.NotApplicable => throw new NotSupportedException(
                $"Culture '{Culture.Name}' does not apply grammatical case '{grammaticalCase}' to duration unit '{timeUnit}'."),
            LocalizedDurationCaseUnitKind.Unsupported => throw new NotSupportedException(
                $"Culture '{Culture.Name}' does not support grammatical case '{grammaticalCase}' for duration unit '{timeUnit}'."),
            _ => FormatCaseAwareTimeSpanPhrase(
                timeUnit,
                unit,
                unitOverlay.Phrase!.Value)
        };
    }

    /// <inheritdoc/>
    public virtual string TimeSpanHumanize_Age()
    {
        return phraseTable.TimeSpanAge ?? "{0}";
    }

    /// <inheritdoc/>
    public virtual string DataUnitHumanize(DataUnit dataUnit, double count, bool toSymbol = true)
    {
        if (TryFormatDataUnitFromPhraseTable(dataUnit, count, toSymbol, out var generated))
        {
            return generated;
        }

        if (!toSymbol &&
            GetUnitSystemEquivalent(dataUnit) is { } equivalent &&
            phraseTable.TryGetDataUnitPhrase(equivalent, out var phrase) &&
            phrase.Forms is not null)
        {
            return Math.Abs(count) < (double)decimal.MaxValue
                ? DataUnitHumanizeExact(equivalent, ToExactDecimal(count), toSymbol: false)
                : DataUnitHumanize(equivalent, count, toSymbol: false);
        }

        if (dataUnit is DataUnit.Petabyte or DataUnit.Exabyte or DataUnit.Pebibyte or
            DataUnit.Kibibyte or DataUnit.Mebibyte or DataUnit.Gibibyte or DataUnit.Tebibyte &&
            !Culture.Name.Equals("en", StringComparison.OrdinalIgnoreCase))
        {
            return EnglishFallback.DataUnitHumanize(dataUnit, count, toSymbol);
        }

        throw new InvalidOperationException($"Missing generated data-unit phrase for '{Culture.Name}' and unit '{dataUnit}'.");
    }

    // Most locales name these units only for the unit-system API.
    static DataUnit? GetUnitSystemEquivalent(DataUnit dataUnit) =>
        dataUnit switch
        {
            DataUnit.Petabyte => DataUnit.DecimalPetabyte,
            DataUnit.Exabyte => DataUnit.DecimalExabyte,
            DataUnit.Kibibyte => DataUnit.BinaryKibibyte,
            DataUnit.Mebibyte => DataUnit.BinaryMebibyte,
            DataUnit.Gibibyte => DataUnit.BinaryGibibyte,
            DataUnit.Tebibyte => DataUnit.BinaryTebibyte,
            DataUnit.Pebibyte => DataUnit.BinaryPebibyte,
            _ => null
        };

    /// <inheritdoc/>
    public virtual string TimeUnitHumanize(TimeUnit timeUnit)
    {
        if (phraseTable.TryGetTimeUnitPhrase(timeUnit, out var generatedPhrase) &&
            generatedPhrase.Symbol is { } generatedSymbol)
        {
            return generatedSymbol;
        }

        throw new InvalidOperationException($"Missing generated time-unit phrase for '{Culture.Name}' and unit '{timeUnit}'.");
    }

    /// <summary>
    /// Converts a number to words for the current culture.
    /// </summary>
    /// <param name="unit">The unit being formatted.</param>
    /// <param name="number">The numeric value to convert.</param>
    /// <param name="culture">The culture to use when generating the words.</param>
    /// <returns>The number rendered as words for the configured culture.</returns>
    protected virtual string NumberToWords(TimeUnit unit, int number, CultureInfo culture) =>
        number.ToWords(culture);

    internal virtual GrammaticalGender? GetTimeUnitGender(TimeUnit unit) =>
        null;

    internal virtual FormatterNumberForm GetDatePhraseForm(TimeUnit unit, Tense tense, int number) =>
        Math.Abs(number) == 1 ? FormatterNumberForm.Singular : FormatterNumberForm.Default;

    internal virtual FormatterNumberForm GetTimeSpanPhraseForm(TimeUnit unit, int number, bool toWords) =>
        Math.Abs(number) == 1 ? FormatterNumberForm.Singular : FormatterNumberForm.Default;

    internal virtual FormatterNumberForm GetFractionalTimeSpanPhraseForm(
        decimal seconds,
        CardinalPluralCategory category) =>
        category == CardinalPluralCategory.One
            ? FormatterNumberForm.Singular
            : FormatterNumberForm.Default;

    internal virtual FormatterNumberForm GetCaseAwareTimeSpanPhraseForm(TimeUnit unit, int number) =>
        LocaleDurationCaseTableCatalog.Resolve(Culture) is { } table &&
        table.NumberDetector != FormatterNumberDetectorKind.None
            ? ProfiledFormatter.DetectNumberForm(number, table.NumberDetector)
            : GetTimeSpanPhraseForm(unit, number, false);

    internal virtual FormatterNumberForm GetDataUnitPhraseForm(DataUnit dataUnit, double count) =>
        Math.Abs(count) == 1d ? FormatterNumberForm.Singular : FormatterNumberForm.Default;

    internal virtual FormatterNumberForm GetDataUnitPhraseForm(
        DataUnit dataUnit,
        decimal count,
        CardinalPluralCategory category) =>
        category == CardinalPluralCategory.One ? FormatterNumberForm.Singular : FormatterNumberForm.Default;

    internal virtual string GetDataUnitPhrasePrefix(double count) =>
        string.Empty;

    internal virtual string GetDataUnitPhrasePrefix(
        DataUnit dataUnit,
        decimal count,
        CardinalPluralCategory category) =>
        string.Empty;

    internal virtual string ResolveDatePhraseForms(LocalizedPhraseForms forms, FormatterNumberForm form) =>
        forms.Resolve(form);

    internal virtual string ResolveTimeSpanPhraseForms(LocalizedPhraseForms forms, FormatterNumberForm form) =>
        forms.Resolve(form);

    internal virtual string ResolveCaseAwareTimeSpanPhraseForms(LocalizedPhraseForms forms, FormatterNumberForm form) =>
        LocaleDurationCaseTableCatalog.Resolve(Culture) is { } table &&
        table.NumberDetector != FormatterNumberDetectorKind.None
            ? ProfiledFormatter.ResolveProfiledPhraseForms(forms, form, table.NumberDetector)
            : ResolveTimeSpanPhraseForms(forms, form);

    internal virtual string ResolveDataUnitPhraseForms(LocalizedPhraseForms forms, FormatterNumberForm form) =>
        forms.Resolve(form);

    internal virtual bool ShouldUseDatePhraseTable(TimeUnit unit, Tense tense, int count, LocalizedDatePhrase phrase) =>
        true;

    internal virtual bool ShouldUseTimeSpanPhraseTable(TimeUnit unit, int count, bool toWords, LocalizedTimeSpanPhrase phrase) =>
        true;

    internal virtual bool ShouldUseDatePhraseTemplate(TimeUnit unit, Tense tense, int count, LocalizedDatePhrase phrase) =>
        false;

    internal virtual bool ShouldAppendImplicitDataUnitPluralSuffix(DataUnit dataUnit, double count, FormatterNumberForm form, LocalizedPhraseForms forms, PhraseTemplate? template) =>
        count > 1 &&
        form == FormatterNumberForm.Default &&
        forms.Singular is null &&
        template is null &&
        !IsSingularFraction(count);

    // Some languages use the singular after a fraction above one: French "1,5 kilooctet".
    bool IsSingularFraction(double count) =>
        count > Math.Floor(count) &&
        LocalizedInflectionCatalog.TrySelectCategory(Culture, count, out var category) &&
        category == CardinalPluralCategory.One;

    internal virtual bool ShouldAppendImplicitDataUnitPluralSuffixExact(
        FormatterNumberForm form,
        LocalizedPhraseForms forms) =>
        form == FormatterNumberForm.Default &&
        forms is { Singular: null, Dual: null, Paucal: null, Plural: null };

    internal virtual string TransformDataUnitResult(DataUnit dataUnit, double count, FormatterNumberForm form, string result, LocalizedPhraseForms forms, PhraseTemplate? template) =>
        result;

    internal virtual string GetDatePhraseSecondaryPlaceholder(TimeUnit unit, Tense tense, int count) =>
        string.Empty;

    internal virtual string GetTimeSpanPhraseSecondaryPlaceholder(TimeUnit unit, decimal count, bool toWords) =>
        string.Empty;

    private protected bool TryFormatDataUnitFromPhraseTable(DataUnit dataUnit, double count, bool toSymbol, out string result)
    {
        if (toSymbol)
        {
            return TryFormatDataUnitFromPhraseTable(dataUnit, count, default, toSymbol: true, exactCategory: null, out result);
        }

        var form = GetDataUnitPhraseForm(dataUnit, count);
        if (!TryFormatDataUnitFromPhraseTable(dataUnit, count, form, toSymbol: false, exactCategory: null, out result))
        {
            return false;
        }

        result = GetDataUnitPhrasePrefix(count) + result;
        return true;
    }

    internal string DataUnitHumanizeExact(DataUnit dataUnit, decimal count, bool toSymbol)
    {
        var magnitude = NormalizeDecimal(Math.Abs(count));
        if (!LocalizedInflectionCatalog.TrySelectCategory(Culture, magnitude, out var category))
        {
            return DataUnitHumanize(dataUnit, (double)magnitude, toSymbol);
        }

        var form = GetDataUnitPhraseForm(dataUnit, magnitude, category);
        var result = TryFormatDataUnitFromPhraseTable(dataUnit, (double)magnitude, form, toSymbol, category, out var phrase)
            ? phrase
            : DataUnitHumanize(dataUnit, (double)magnitude, toSymbol);
        return GetDataUnitPhrasePrefix(dataUnit, magnitude, category) + result;
    }

    bool TryFormatDataUnitFromPhraseTable(
        DataUnit dataUnit,
        double count,
        FormatterNumberForm form,
        bool toSymbol,
        CardinalPluralCategory? exactCategory,
        out string result)
    {
        result = null!;
        if (!phraseTable.TryGetDataUnitPhrase(dataUnit, out var phrase))
        {
            return false;
        }

        if (toSymbol)
        {
            if (phrase.Symbol is null)
            {
                return false;
            }

            result = phrase.Symbol;
            return true;
        }

        if (phrase.Forms is not { } forms)
        {
            return false;
        }

        result = ResolveDataUnitPhraseForms(forms, form);
        if (phrase.Template is { } template)
        {
            result = RenderTemplate(template, FormatCountValue(count), result, string.Empty);
        }
        else if (exactCategory is not null
                     ? ShouldAppendImplicitDataUnitPluralSuffixExact(form, forms)
                     : ShouldAppendImplicitDataUnitPluralSuffix(dataUnit, count, form, forms, phrase.Template))
        {
            result += "s";
        }

        result = TransformDataUnitResult(dataUnit, count, form, result, forms, phrase.Template);

        return true;
    }

    // A cast keeps only 15 significant digits.
    static decimal ToExactDecimal(double value) =>
        decimal.Parse(
            value.ToString("R", CultureInfo.InvariantCulture),
            NumberStyles.Float,
            CultureInfo.InvariantCulture);

    static decimal NormalizeDecimal(decimal value) =>
        decimal.Parse(
            value.ToString("G29", CultureInfo.InvariantCulture),
            NumberStyles.Float,
            CultureInfo.InvariantCulture);

    bool TryFormatDateFromPhraseTable(TimeUnit unit, Tense tense, int count, out string result)
    {
        result = null!;
        if (count == 0 && phraseTable.DateNow is { } now)
        {
            result = now;
            return true;
        }

        if (!phraseTable.TryGetDatePhrase(unit, tense, out var phrase))
        {
            return false;
        }

        if (!ShouldUseDatePhraseTable(unit, tense, count, phrase))
        {
            return false;
        }

        if (count == 1 && phrase.Single is { } single)
        {
            result = single;
            return true;
        }

        if (count == 2 &&
            phrase.Template is { Name: "two", Template: { } exactTwo } &&
            ShouldUseDatePhraseTemplate(unit, tense, count, phrase))
        {
            result = exactTwo;
            return true;
        }

        if (phrase.Multiple is not { } multiple)
        {
            return false;
        }

        var form = GetDatePhraseForm(unit, tense, count);
        result = RenderCountedPhrase(
            multiple,
            ResolveDatePhraseForms(multiple.Forms, form),
            count.ToString(CultureInfo.CurrentCulture),
            GetDatePhraseSecondaryPlaceholder(unit, tense, count));
        return true;
    }

    bool TryFormatTimeSpanFromPhraseTable(TimeUnit unit, int count, bool toWords, out string result)
    {
        result = null!;
        if (count == 0 && toWords && phraseTable.TimeSpanZero is { } zero)
        {
            result = zero;
            return true;
        }

        if (!phraseTable.TryGetTimeSpanPhrase(unit, out var phrase))
        {
            return false;
        }

        if (!ShouldUseTimeSpanPhraseTable(unit, count, toWords, phrase))
        {
            return false;
        }

        result = FormatTimeSpanPhrase(
            unit,
            count,
            toWords,
            phrase);
        return true;
    }

    string FormatCaseAwareNominative(TimeUnit unit, int count)
    {
        if (!phraseTable.TryGetTimeSpanPhrase(unit, out var phrase) ||
            !ShouldUseTimeSpanPhraseTable(unit, count, false, phrase))
        {
            throw new InvalidOperationException(
                $"Missing generated time-span phrase for '{Culture.Name}' and unit '{unit}'.");
        }

        return FormatCaseAwareTimeSpanPhrase(unit, count, phrase);
    }

    string FormatCaseAwareTimeSpanPhrase(TimeUnit unit, int count, LocalizedTimeSpanPhrase phrase)
    {
        if (count == 1 && (phrase.SingleWordsVariant ?? phrase.Single) is { } single)
        {
            return single;
        }

        if (phrase.Multiple is not { } multiple)
        {
            throw new InvalidOperationException(
                $"Missing generated time-span phrase for '{Culture.Name}' and unit '{unit}'.");
        }

        var form = GetCaseAwareTimeSpanPhraseForm(unit, count);
        return RenderCountedPhrase(
            multiple,
            ResolveCaseAwareTimeSpanPhraseForms(multiple.Forms, form),
            count.ToString(Culture),
            GetTimeSpanPhraseSecondaryPlaceholder(unit, count, false));
    }

    string FormatTimeSpanPhrase(
        TimeUnit unit,
        int count,
        bool toWords,
        LocalizedTimeSpanPhrase phrase)
    {
        if (count == 1)
        {
            var single = toWords
                ? phrase.SingleWordsVariant ??
                  phrase.Single
                : phrase.Single;
            if (single is not null)
            {
                return single;
            }
        }

        var multiple = toWords ? phrase.MultipleWordsVariant ?? phrase.Multiple : phrase.Multiple;
        if (multiple is not { } countedPhrase)
        {
            throw new InvalidOperationException(
                $"Missing generated time-span phrase for '{Culture.Name}' and unit '{unit}'.");
        }

        var form = GetTimeSpanPhraseForm(unit, count, toWords);
        return RenderCountedPhrase(
            countedPhrase,
            ResolveTimeSpanPhraseForms(countedPhrase.Forms, form),
            FormatCountValue(unit, count, toWords),
            GetTimeSpanPhraseSecondaryPlaceholder(unit, count, toWords));
    }

    string FormatCountValue(TimeUnit unit, int number, bool toWords) =>
        toWords
            ? NumberToWords(unit, number, Culture)
            : number.ToString(CultureInfo.CurrentCulture);

    static string FormatCountValue(double number) =>
        number.ToString(CultureInfo.CurrentCulture);

    static string RenderCountedPhrase(LocalizedCountedPhrase phrase, string unitText, string countValue, string secondaryPlaceholder)
    {
        if (phrase.CountPlacement == PhraseCountPlacement.None)
        {
            return RenderPattern(unitText, countValue, secondaryPlaceholder);
        }

        if (phrase.Template is { } template)
        {
            return RenderTemplate(template, countValue, unitText, secondaryPlaceholder);
        }

        var beforeCount = RenderPattern(phrase.BeforeCountText, countValue, secondaryPlaceholder);
        var renderedUnit = RenderPattern(unitText, countValue, secondaryPlaceholder);
        var afterCount = RenderPattern(phrase.AfterCountText, countValue, secondaryPlaceholder);

        return phrase.CountPlacement switch
        {
            PhraseCountPlacement.BeforeForm => JoinPhraseParts(beforeCount, countValue, renderedUnit, afterCount),
            PhraseCountPlacement.AfterForm => JoinPhraseParts(beforeCount, renderedUnit, countValue, afterCount),
            _ => RenderPattern(renderedUnit, countValue, secondaryPlaceholder)
        };
    }

    static string RenderTemplate(PhraseTemplate template, string countValue, string unitText, string secondaryPlaceholder) =>
        template.Template
            .Replace("{count}", countValue)
            .Replace("{unit}", unitText)
            .Replace("{prep}", secondaryPlaceholder)
            .Replace("{value}", unitText)
            .Replace("{0}", countValue);

    static string RenderPattern(string? pattern, string countValue, string secondaryPlaceholder)
    {
        if (string.IsNullOrEmpty(pattern))
        {
            return pattern ?? string.Empty;
        }

        var resolvedPattern = pattern!;
        return resolvedPattern
            .Replace("{count}", countValue)
            .Replace("{prep}", secondaryPlaceholder)
            .Replace("{0}", countValue)
            .Replace("{1}", secondaryPlaceholder)
            .Trim();
    }

    static string JoinPhraseParts(string? first, string? second, string? third, string? fourth)
    {
        var partCount = 0;
        var totalLength = 0;
        MeasurePhrasePart(first, ref partCount, ref totalLength);
        MeasurePhrasePart(second, ref partCount, ref totalLength);
        MeasurePhrasePart(third, ref partCount, ref totalLength);
        MeasurePhrasePart(fourth, ref partCount, ref totalLength);

        if (partCount == 0)
        {
            return string.Empty;
        }

        if (partCount == 1)
        {
            return FirstPhrasePart(first, second, third, fourth);
        }

        var builder = new StringBuilder(totalLength + partCount - 1);
        AppendPhrasePart(builder, first);
        AppendPhrasePart(builder, second);
        AppendPhrasePart(builder, third);
        AppendPhrasePart(builder, fourth);
        return builder.ToString();
    }

    static void MeasurePhrasePart(string? part, ref int partCount, ref int totalLength)
    {
        if (string.IsNullOrWhiteSpace(part))
        {
            return;
        }

        partCount++;
        totalLength += part!.Length;
    }

    static string FirstPhrasePart(string? first, string? second, string? third, string? fourth)
    {
        if (!string.IsNullOrWhiteSpace(first))
        {
            return first!;
        }

        if (!string.IsNullOrWhiteSpace(second))
        {
            return second!;
        }

        return !string.IsNullOrWhiteSpace(third) ? third! : fourth!;
    }

    static void AppendPhrasePart(StringBuilder builder, string? part)
    {
        if (string.IsNullOrWhiteSpace(part))
        {
            return;
        }

        if (builder.Length > 0)
        {
            builder.Append(' ');
        }

        builder.Append(part);
    }
}