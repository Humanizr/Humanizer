namespace Humanizer;

/// <summary>
/// Ordinalizer that applies locale-provided prefixes, suffixes, and exact replacements.
/// </summary>
class TemplateOrdinalizer(TemplateOrdinalizer.Options options) : DefaultOrdinalizer
{
    readonly Options options = options;

    /// <summary>
    /// Ordinalizes the number using the default masculine form.
    /// </summary>
    public override string Convert(long number, string numberString) =>
        Convert(number, numberString, GrammaticalGender.Masculine, WordForm.Normal);

    /// <summary>
    /// Ordinalizes the number using the default word form for the requested gender.
    /// </summary>
    public override string Convert(long number, string numberString, GrammaticalGender gender) =>
        Convert(number, numberString, gender, WordForm.Normal);

    /// <summary>
    /// Ordinalizes the number using the template data for the requested gender and word form.
    /// </summary>
    public override string Convert(long number, string numberString, GrammaticalGender gender, WordForm wordForm)
    {
        if (options.ZeroAsPlainNumber && number == 0)
        {
            return "0";
        }

        if (options.MinValueAsPlainNumber && number == int.MinValue)
        {
            return "0";
        }

        if (number < 0 && options.NegativeMode == NegativeNumberMode.AbsoluteInvariant)
        {
            var positiveNumber = GetAbsoluteValue(number);
            return positiveNumber <= long.MaxValue
                ? Convert((long)positiveNumber, positiveNumber.ToString(CultureInfo.InvariantCulture), gender, wordForm)
                : Format(positiveNumber, positiveNumber.ToString(CultureInfo.InvariantCulture), gender);
        }

        var pattern = GetPattern(gender);
        if (TryGetInt32Value(number, out var exactValue) &&
            pattern.ExactReplacements.TryGetValue(exactValue, out var exactReplacement))
        {
            return exactReplacement;
        }

        if (TryGetInt32Value(number, out exactValue) &&
            pattern.ExactSuffixes.TryGetValue(exactValue, out var exactSuffix))
        {
            return pattern.Prefix + numberString + exactSuffix;
        }

        return Format(GetAbsoluteValue(number), numberString, gender);
    }

    string Format(ulong number, string numberString, GrammaticalGender gender)
    {
        var pattern = GetPattern(gender);
        return pattern.Prefix + numberString +
               (pattern.LastTwoDigitSuffixes?.TryGetValue((int)(number % 100), out var suffix) == true ||
                pattern.LastDigitSuffixes.TryGetValue((int)(number % 10), out suffix)
                   ? suffix
                   : pattern.DefaultSuffix);
    }

    Pattern GetPattern(GrammaticalGender gender) =>
        gender switch
        {
            GrammaticalGender.Feminine => options.Feminine,
            GrammaticalGender.Neuter => options.Neuter,
            _ => options.Masculine
        };

    /// <summary>
    /// Describes the prefix and suffix rules for one grammatical gender.
    /// </summary>
    /// <param name="Prefix">The text to prepend before the ordinal number.</param>
    /// <param name="DefaultSuffix">The fallback suffix when no special rule matches.</param>
    /// <param name="ExactReplacements">Exact-number replacements that bypass the input text.</param>
    /// <param name="ExactSuffixes">Exact-number suffixes that append after the input text.</param>
    /// <param name="LastDigitSuffixes">Suffixes keyed by the absolute last digit.</param>
    /// <param name="LastTwoDigitSuffixes">Suffixes keyed by the absolute last two digits, checked before <paramref name="LastDigitSuffixes"/>.</param>
    public readonly record struct Pattern(
        string Prefix,
        string DefaultSuffix,
        FrozenDictionary<int, string> ExactReplacements,
        FrozenDictionary<int, string> ExactSuffixes,
        FrozenDictionary<int, string> LastDigitSuffixes,
        FrozenDictionary<int, string>? LastTwoDigitSuffixes = null)
    {
        public string Prefix { get; } = Prefix;
        public string DefaultSuffix { get; } = DefaultSuffix;
        public FrozenDictionary<int, string> ExactReplacements { get; } = ExactReplacements;
        public FrozenDictionary<int, string> ExactSuffixes { get; } = ExactSuffixes;
        public FrozenDictionary<int, string> LastDigitSuffixes { get; } = LastDigitSuffixes;
        public FrozenDictionary<int, string>? LastTwoDigitSuffixes { get; } = LastTwoDigitSuffixes;
    }

    /// <summary>
    /// Describes the template patterns for the three grammatical genders.
    /// </summary>
    /// <param name="Masculine">The masculine pattern.</param>
    /// <param name="Feminine">The feminine pattern.</param>
    /// <param name="Neuter">The neuter pattern.</param>
    /// <param name="ZeroAsPlainNumber">Whether zero should be returned as plain <c>0</c>.</param>
    /// <param name="MinValueAsPlainNumber">Whether <see cref="int.MinValue"/> should be returned as plain <c>0</c>.</param>
    /// <param name="NegativeMode">How negative numbers should be normalized before formatting.</param>
    public readonly record struct Options(
        Pattern Masculine,
        Pattern Feminine,
        Pattern Neuter,
        bool ZeroAsPlainNumber = false,
        bool MinValueAsPlainNumber = false,
        NegativeNumberMode NegativeMode = NegativeNumberMode.None)
    {
        public Pattern Masculine { get; } = Masculine;
        public Pattern Feminine { get; } = Feminine;
        public Pattern Neuter { get; } = Neuter;
        public bool ZeroAsPlainNumber { get; } = ZeroAsPlainNumber;
        public bool MinValueAsPlainNumber { get; } = MinValueAsPlainNumber;
        public NegativeNumberMode NegativeMode { get; } = NegativeMode;
    }

    /// <summary>
    /// Controls how negative values are normalized before ordinal formatting.
    /// </summary>
    public enum NegativeNumberMode
    {
        /// <summary>
        /// Leave the negative value unchanged.
        /// </summary>
        None,

        /// <summary>
        /// Reformat the absolute value using invariant culture.
        /// </summary>
        AbsoluteInvariant
    }
}