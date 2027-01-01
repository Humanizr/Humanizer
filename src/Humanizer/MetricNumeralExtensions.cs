// Wrote by Alois de Gouvello https://github.com/aloisdg

// The MIT License (MIT)

// Copyright (c) 2015 Alois de Gouvello

// Permission is hereby granted, free of charge, to any person obtaining a copy of
// this software and associated documentation files (the "Software"), to deal in
// the Software without restriction, including without limitation the rights to
// use, copy, modify, merge, publish, distribute, sublicense, and/or sell copies of
// the Software, and to permit persons to whom the Software is furnished to do so,
// subject to the following conditions:

// The above copyright notice and this permission notice shall be included in all
// copies or substantial portions of the Software.

// THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
// IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY, FITNESS
// FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE AUTHORS OR
// COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER LIABILITY, WHETHER
// IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM, OUT OF OR IN
// CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE SOFTWARE.

namespace Humanizer;

/// <summary>
/// Contains extension methods for changing a number to Metric representation (ToMetric)
/// and from Metric representation back to the number (FromMetric)
/// </summary>
public static class MetricNumeralExtensions
{
    const int Limit = 27;

    static readonly double BigLimit = Math.Pow(10, Limit);
    static readonly double SmallLimit = Math.Pow(10, -Limit);

    static bool ShouldKeepTrailingZeros(MetricNumeralFormats? formats, int? decimals)
    {
        if (!decimals.HasValue || !formats.HasValue || !formats.Value.HasFlag(MetricNumeralFormats.KeepTrailingZeros))
            return false;

        if (decimals is < 0 or > 15)
            throw new ArgumentOutOfRangeException(nameof(decimals), decimals, "Fixed metric precision must be between 0 and 15.");

        return true;
    }

    static string FormatLongWithTrailingZeros(long input, int decimals, NumberFormatInfo nfi) =>
        decimals > 0
            ? input.ToString(nfi) + nfi.NumberDecimalSeparator + new string('0', decimals)
            : input.ToString(nfi);

    /// <summary>
    /// Symbols is a list of every symbols for the Metric system.
    /// </summary>
    static readonly List<char>[] Symbols =
    [
        ['k', 'M', 'G', 'T', 'P', 'E', 'Z', 'Y'],
        ['m', 'μ', 'n', 'p', 'f', 'a', 'z', 'y']
    ];

    /// <summary>
    /// UnitPrefixes link a Metric symbol (as key) to its prefix (as value).
    /// </summary>
    /// <remarks>
    /// We dont support :
    /// {'h', "hecto"},
    /// {'da', "deca" }, // !string
    /// {'d', "deci" },
    /// {'c', "centi"},
    /// </remarks>
    static readonly FrozenDictionary<char, UnitPrefix> UnitPrefixes = new Dictionary<char, UnitPrefix>
    {
        {
            'Y', new("yotta", "septillion", "quadrillion")
        },
        {
            'Z', new("zetta", "sextillion", "trilliard")
        },
        {
            'E', new("exa", "quintillion", "trillion")
        },
        {
            'P', new("peta", "quadrillion", "billiard")
        },
        {
            'T', new("tera", "trillion", "billion")
        },
        {
            'G', new("giga", "billion", "milliard")
        },
        {
            'M', new("mega", "million")
        },
        {
            'k', new("kilo", "thousand")
        },

        {
            'm', new("milli", "thousandth")
        },
        {
            'μ', new("micro", "millionth")
        },
        {
            'n', new("nano", "billionth", "milliardth")
        },
        {
            'p', new("pico", "trillionth", "billionth")
        },
        {
            'f', new("femto", "quadrillionth", "billiardth")
        },
        {
            'a', new("atto", "quintillionth", "trillionth")
        },
        {
            'z', new("zepto", "sextillionth", "trilliardth")
        },
        {
            'y', new("yocto", "septillionth", "quadrillionth")
        }
    }.ToFrozenDictionary();

    /// <summary>
    /// Converts a Metric representation into a number.
    /// </summary>
    /// <remarks>
    /// We don't support input in the format {number}{name} nor {number} {name}.
    /// We only provide a solution for {number}{symbol} and {number} {symbol}.
    /// </remarks>
    /// <param name="input">Metric representation to convert to a number</param>
    /// <example>
    /// <code>
    /// "1k".FromMetric() => 1000d
    /// "123".FromMetric() => 123d
    /// "100m".FromMetric() => 1E-1
    /// </code>
    /// </example>
    /// <returns>A number after a conversion from a Metric representation.</returns>
    public static double FromMetric(this string input)
    {
        input = CleanRepresentation(input);
        return BuildNumber(input, input[^1]);
    }

    /// <summary>
    /// Converts a number into a valid and Human-readable Metric representation.
    /// </summary>
    /// <remarks>
    /// Inspired by a snippet from Thom Smith.
    /// See <a href="http://stackoverflow.com/questions/12181024/formatting-a-number-with-a-metric-prefix">this link</a> for more.
    /// </remarks>
    /// <param name="input">Number to convert to a Metric representation.</param>
    /// <param name="formats">A bitwise combination of <see cref="MetricNumeralFormats"/> enumeration values that format the metric representation.</param>
    /// <param name="decimals">The maximum number of fractional digits to include. When <see cref="MetricNumeralFormats.KeepTrailingZeros"/> is used, exactly this many fractional digits from 0 through 15 are included. If null, all available precision is preserved and the flag has no effect.</param>
    /// <example>
    /// <code>
    /// 1000.ToMetric() => "1k"
    /// 123.ToMetric() => "123"
    /// 1E-1.ToMetric() => "100m"
    /// </code>
    /// </example>
    /// <returns>A valid Metric representation</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="decimals"/> is outside the range 0 through 15 when <see cref="MetricNumeralFormats.KeepTrailingZeros"/> is used.</exception>
    public static string ToMetric(this int input, MetricNumeralFormats? formats = null, int? decimals = null)
    {
        if (!formats.HasValue && !decimals.HasValue)
        {
            return BuildDefaultRepresentation(input);
        }

        return ((double)input).ToMetric(formats, decimals);
    }

    static string BuildDefaultRepresentation(int input)
    {
        if (input == 0)
        {
            return input.ToString();
        }

        var absolute = Math.Abs((long)input);
        var nfi = LocaleNumberFormattingOverrides.GetFormattingNumberFormat(CultureInfo.CurrentCulture);

        if (absolute < 1_000)
        {
            return input.ToString(nfi);
        }

        if (absolute < 1_000_000)
        {
            return (input / 1_000d).ToString("G15", nfi) + "k";
        }

        if (absolute < 1_000_000_000)
        {
            return (input / 1_000_000d).ToString("G15", nfi) + "M";
        }

        return (input / 1_000_000_000d).ToString("G15", nfi) + "G";
    }

    /// <summary>
    /// Converts a number into a valid and Human-readable Metric representation.
    /// </summary>
    /// <remarks>
    /// Inspired by a snippet from Thom Smith.
    /// See <a href="http://stackoverflow.com/questions/12181024/formatting-a-number-with-a-metric-prefix">this link</a> for more.
    /// </remarks>
    /// <param name="input">Number to convert to a Metric representation.</param>
    /// <param name="formats">A bitwise combination of <see cref="MetricNumeralFormats"/> enumeration values that format the metric representation.</param>
    /// <param name="decimals">The maximum number of fractional digits to include. When <see cref="MetricNumeralFormats.KeepTrailingZeros"/> is used, exactly this many fractional digits from 0 through 15 are included. If null, all available precision is preserved and the flag has no effect.</param>
    /// <example>
    /// <code>
    /// 1000.ToMetric() => "1k"
    /// 123.ToMetric() => "123"
    /// 1E-1.ToMetric() => "100m"
    /// </code>
    /// </example>
    /// <returns>A valid Metric representation</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="decimals"/> is outside the range 0 through 15 when <see cref="MetricNumeralFormats.KeepTrailingZeros"/> is used.</exception>
    public static string ToMetric(this long input, MetricNumeralFormats? formats = null, int? decimals = null)
    {
        if (input.Equals(0))
        {
            if (ShouldKeepTrailingZeros(formats, decimals))
            {
                var nfi = LocaleNumberFormattingOverrides.GetFormattingNumberFormat(CultureInfo.CurrentCulture);
                var space = formats.GetValueOrDefault().HasFlag(MetricNumeralFormats.WithSpace) ? " " : string.Empty;
                return FormatLongWithTrailingZeros(input, decimals.GetValueOrDefault(), nfi) + space;
            }

            return input.ToString();
        }

        return BuildRepresentation(input, formats, decimals);
    }

    /// <summary>
    /// Converts a number into a valid and Human-readable Metric representation.
    /// </summary>
    /// <remarks>
    /// Inspired by a snippet from Thom Smith.
    /// See <a href="http://stackoverflow.com/questions/12181024/formatting-a-number-with-a-metric-prefix">this link</a> for more.
    /// </remarks>
    /// <param name="input">Number to convert to a Metric representation.</param>
    /// <param name="formats">A bitwise combination of <see cref="MetricNumeralFormats"/> enumeration values that format the metric representation.</param>
    /// <param name="decimals">The maximum number of fractional digits to include. When <see cref="MetricNumeralFormats.KeepTrailingZeros"/> is used, exactly this many fractional digits from 0 through 15 are included. If null, all available precision is preserved and the flag has no effect.</param>
    /// <example>
    /// <code>
    /// 1000d.ToMetric() => "1k"
    /// 123d.ToMetric() => "123"
    /// 1E-1.ToMetric() => "100m"
    /// </code>
    /// </example>
    /// <returns>A valid Metric representation</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="decimals"/> is outside the range 0 through 15 when <see cref="MetricNumeralFormats.KeepTrailingZeros"/> is used.</exception>
    public static string ToMetric(this double input, MetricNumeralFormats? formats = null, int? decimals = null)
    {
        if (input.Equals(0))
        {
            if (ShouldKeepTrailingZeros(formats, decimals))
            {
                var nfi = LocaleNumberFormattingOverrides.GetFormattingNumberFormat(CultureInfo.CurrentCulture);
                var space = formats.GetValueOrDefault().HasFlag(MetricNumeralFormats.WithSpace) ? " " : string.Empty;
                return input.ToString($"F{decimals.GetValueOrDefault()}", nfi) + space;
            }

            return input.ToString();
        }

        if (input.IsOutOfRange())
        {
            throw new ArgumentOutOfRangeException(nameof(input));
        }

        return BuildRepresentation(input, formats, decimals);
    }

    /// <summary>
    /// Clean or handle any wrong input
    /// </summary>
    /// <param name="input">Metric representation to clean</param>
    /// <returns>A cleaned representation</returns>
    static string CleanRepresentation(string input)
    {
        ArgumentNullException.ThrowIfNull(input);

        input = ReplaceNameBySymbol(input.Trim());

        // The micro prefix is often typed as the micro sign (U+00B5) instead of the Greek letter mu (U+03BC).
        if (input.Length > 0 && input[^1] == '\u00B5')
        {
            input = input[..^1] + '\u03BC';
        }

        if (input.Length == 0 || input.IsInvalidMetricNumeral())
        {
            throw new ArgumentException("Empty or invalid Metric string.", nameof(input));
        }

        return input.Replace(" ", string.Empty);
    }

    /// <summary>
    /// Build a number from a metric representation or from a number
    /// </summary>
    /// <param name="input">A Metric representation to parse to a number</param>
    /// <param name="last">The last character of input</param>
    /// <returns>A number build from a Metric representation</returns>
    static double BuildNumber(string input, char last) =>
        char.IsLetter(last)
            ? BuildMetricNumber(input, last)
            : double.Parse(input, LocaleNumberFormattingOverrides.GetFormattingNumberFormat(CultureInfo.CurrentCulture));

    /// <summary>
    /// Build a number from a metric representation
    /// </summary>
    /// <param name="input">A Metric representation to parse to a number</param>
    /// <param name="last">The last character of input</param>
    /// <returns>A number build from a Metric representation</returns>
    static double BuildMetricNumber(string input, char last)
    {
        var number = double.Parse(input[..^1], LocaleNumberFormattingOverrides.GetFormattingNumberFormat(CultureInfo.CurrentCulture));
        var indexInPositive = Symbols[0].IndexOf(last);
        if (indexInPositive >= 0)
        {
            var exponent = (indexInPositive + 1) * 3.0;
            return number * Math.Pow(10, exponent);
        }
        else
        {
            var indexInNegative = Symbols[1].IndexOf(last);
            var exponent = (indexInNegative + 1) * 3.0;
            return number * Math.Pow(10, -exponent);
        }
    }

    /// <summary>
    /// Replace every symbol's name by its symbol representation.
    /// </summary>
    /// <param name="input">Metric representation with a name or a symbol</param>
    /// <returns>A metric representation with a symbol</returns>
    static string ReplaceNameBySymbol(string input) =>
        UnitPrefixes.Aggregate(input, (current, unitPrefix) =>
            current.Replace(unitPrefix.Value.Name, unitPrefix.Key.ToString()));

    /// <summary>
    /// Build a Metric representation of the number.
    /// </summary>
    /// <param name="input">Number to convert to a Metric representation.</param>
    /// <param name="formats">A bitwise combination of <see cref="MetricNumeralFormats"/> enumeration values that format the metric representation.</param>
    /// <param name="decimals">If not null it is the numbers of decimals to round the number to</param>
    /// <returns>A number in a Metric representation</returns>
    static string BuildRepresentation(long input, MetricNumeralFormats? formats, int? decimals)
    {
        var number = Math.Abs(input / 10);
        var exponent = 0;

        while (number > 0)
        {
            exponent++;
            number /= 10;
        }

        var scale = exponent / 3;

        if (!scale.Equals(0))
        {
            return BuildMetricRepresentation(input, scale, formats, decimals);
        }

        var nfi = LocaleNumberFormattingOverrides.GetFormattingNumberFormat(CultureInfo.CurrentCulture);
        var representation = ShouldKeepTrailingZeros(formats, decimals)
            ? FormatLongWithTrailingZeros(input, decimals.GetValueOrDefault(), nfi)
            : input.ToString(nfi);
        var space = (formats & MetricNumeralFormats.WithSpace) == MetricNumeralFormats.WithSpace ? " " : string.Empty;
        return representation + space;
    }

    /// <summary>
    /// Build a Metric representation of the number.
    /// </summary>
    /// <param name="input">Number to convert to a Metric representation.</param>
    /// <param name="scale">Number of times number should be divided by 1000.</param>
    /// <param name="formats">A bitwise combination of <see cref="MetricNumeralFormats"/> enumeration values that format the metric representation.</param>
    /// <param name="decimals">If not null it is the numbers of decimals to round the number to</param>
    /// <returns>A number in a Metric representation</returns>
    static string BuildMetricRepresentation(long input, int scale, MetricNumeralFormats? formats, int? decimals)
    {
        // Convert back to actual exponent (number of 10s places)
        var exponent = scale * 3;

        var divisor = 1L;

        for (var i = 0; i < scale; i++)
        {
            divisor *= 1000;
        }

        var number = input / divisor;
        var fractionalPart = Math.Abs(input % divisor); // input could be negative

        if (Math.Abs(number) >= 1000 && exponent < Symbols[0].Count * 3)
        {
            exponent += 3;
            scale++;
            divisor *= 1000;

            number = input / divisor;
            fractionalPart = Math.Abs(input % divisor);
        }

        var requestedDecimals = decimals;
        var keepTrailingZeros = ShouldKeepTrailingZeros(formats, decimals);

        if (!decimals.HasValue)
            decimals = exponent;

        var fractionalPartCharacters = Array.Empty<char>();

        if (decimals > 0)
        {
            fractionalPartCharacters = fractionalPart.ToString().PadLeft(exponent, '0').ToCharArray();

            if (!decimals.HasValue || (decimals >= fractionalPartCharacters.Length))
                decimals = fractionalPartCharacters.Length;
            else if (fractionalPartCharacters[decimals.Value] >= '5')
            {
                var isExactlyAtMidpoint =
                    (fractionalPartCharacters[decimals.Value] == '5') &&
                    (fractionalPartCharacters.AsSpan().Slice(decimals.Value + 1).IndexOfAnyExcept('0') < 0);

                bool shouldRoundUp;

                if (!isExactlyAtMidpoint)
                    shouldRoundUp = true;
                else
                {
                    var precedingDigit = fractionalPartCharacters[decimals.Value - 1] - '0';

                    var precedingDigitIsOdd = (precedingDigit & 1) != 0;

                    // Banker's rounding: 3.5 => 4, 4.5 => 4
                    shouldRoundUp = precedingDigitIsOdd;
                }

                if (shouldRoundUp)
                {
                    // Apply rounding. Find a digit we can increment, carrying as needed.
                    for (var i = decimals.Value - 1; i >= 0; i--)
                    {
                        if (fractionalPartCharacters[i] < '9')
                        {
                            fractionalPartCharacters[i]++;
                            break;
                        }

                        fractionalPartCharacters[i] = '0'; // loop to carry
                    }
                }
            }

            while ((decimals > 0) && (fractionalPartCharacters[decimals.Value - 1] == '0'))
                decimals--;
        }

        var nfi = LocaleNumberFormattingOverrides.GetFormattingNumberFormat(CultureInfo.CurrentCulture);

        if (decimals == 0)
        {
            var roundingPoint = divisor / 2;

            if (divisor > 1)
            {
                if (fractionalPart > roundingPoint)
                    number += Math.Sign(number);
                else if (fractionalPart == roundingPoint)
                {
                    // Use banker's rounding for consistency with Math.Round used elsewhere on floats.
                    number += Math.Sign(number % 2);
                }

                if (Math.Abs(number) == 1000)
                {
                    number /= 1000;
                    scale++;
                }
            }

            var space = formats.HasValue && formats.Value.HasFlag(MetricNumeralFormats.WithSpace) ? " " : string.Empty;
            var representation = keepTrailingZeros
                ? FormatLongWithTrailingZeros(number, requestedDecimals.GetValueOrDefault(), nfi)
                : number.ToString(nfi);
            var displayedNumber = decimal.TryParse(representation, NumberStyles.Float, nfi, out var parsedNumber)
                ? parsedNumber
                : number;
            var unitText = GetUnitText(scale, formats, displayedNumber);
            return representation + space + unitText;
        }
        else
        {
            var space = formats.HasValue && formats.Value.HasFlag(MetricNumeralFormats.WithSpace) ? " " : string.Empty;
            var representation = number.ToString(nfi)
                                 + nfi.NumberDecimalSeparator
                                 + new string(fractionalPartCharacters, 0, decimals.Value)
                                 + (keepTrailingZeros && requestedDecimals > decimals ? new string('0', requestedDecimals.Value - decimals.Value) : string.Empty);
            var displayedNumber = decimal.TryParse(representation, NumberStyles.Float, nfi, out var parsedNumber)
                ? parsedNumber
                : number;
            var unitText = GetUnitText(scale, formats, displayedNumber);
            return representation + space + unitText;
        }
    }

    /// <summary>
    /// Build a Metric representation of the number.
    /// </summary>
    /// <param name="input">Number to convert to a Metric representation.</param>
    /// <param name="formats">A bitwise combination of <see cref="MetricNumeralFormats"/> enumeration values that format the metric representation.</param>
    /// <param name="decimals">If not null it is the numbers of decimals to round the number to</param>
    /// <returns>A number in a Metric representation</returns>
    static string BuildRepresentation(double input, MetricNumeralFormats? formats, int? decimals)
    {
        var exponent = (int)Math.Floor(Math.Log10(Math.Abs(input)) / 3);

        if (!exponent.Equals(0))
        {
            return BuildMetricRepresentation(input, exponent, formats, decimals);
        }

        if (decimals.HasValue)
        {
            input = Math.Round(input, decimals.Value);

            if (Math.Abs(input) >= 1000)
                return BuildMetricRepresentation(input, 1, formats, decimals);
        }

        var nfi = LocaleNumberFormattingOverrides.GetFormattingNumberFormat(CultureInfo.CurrentCulture);
        var representation = ShouldKeepTrailingZeros(formats, decimals)
            ? input.ToString($"F{decimals.GetValueOrDefault()}", nfi)
            : input.ToString(nfi);
        var space = (formats & MetricNumeralFormats.WithSpace) == MetricNumeralFormats.WithSpace ? " " : string.Empty;
        return representation + space;
    }

    /// <summary>
    /// Build a Metric representation of the number.
    /// </summary>
    /// <param name="input">Number to convert to a Metric representation.</param>
    /// <param name="exponent">Exponent of the number in a scientific notation</param>
    /// <param name="formats">A bitwise combination of <see cref="MetricNumeralFormats"/> enumeration values that format the metric representation.</param>
    /// <param name="decimals">If not null it is the numbers of decimals to round the number to</param>
    /// <returns>A number in a Metric representation</returns>
    static string BuildMetricRepresentation(double input, int exponent, MetricNumeralFormats? formats, int? decimals)
    {
        exponent = Math.Max(exponent, -Symbols[1].Count);
        var number = input * Math.Pow(1000, -exponent);
        if (decimals.HasValue)
        {
            number = Math.Round(number, decimals.Value);
        }

        if (Math.Abs(number) >= 1000 && exponent < Symbols[0].Count)
        {
            number /= 1000;
            exponent += 1;
        }

        var nfi = LocaleNumberFormattingOverrides.GetFormattingNumberFormat(CultureInfo.CurrentCulture);
        var representation = ShouldKeepTrailingZeros(formats, decimals)
            ? number.ToString($"F{decimals.GetValueOrDefault()}", nfi)
            : number.ToString("G15", nfi);
        var displayedNumber = decimal.TryParse(representation, NumberStyles.Float, nfi, out var parsedNumber)
            ? parsedNumber
            : (decimal)number;
        var unitText = GetUnitText(exponent, formats, displayedNumber);
        var space = formats.HasValue && formats.Value.HasFlag(MetricNumeralFormats.WithSpace) ? " " : string.Empty;
        return representation + space + unitText;
    }

    /// <summary>
    /// Get the unit for a power-of-1000 scale.
    /// </summary>
    static string GetUnitText(int scale, MetricNumeralFormats? formats, decimal displayedNumber) =>
        Math.Sign(scale) switch
        {
            +1 => GetUnitText(Symbols[0][scale - 1], formats, displayedNumber),
            -1 => GetUnitText(Symbols[1][-scale - 1], formats, displayedNumber),
            _ => string.Empty
        };

    /// <summary>
    /// Get the unit from a symbol of from the symbol's name.
    /// </summary>
    /// <param name="symbol">The symbol linked to the unit</param>
    /// <param name="formats">A bitwise combination of <see cref="MetricNumeralFormats"/> enumeration values that format the metric representation.</param>
    /// <returns>A symbol, a symbol's name, a symbol's short scale word or a symbol's long scale word</returns>
    static string GetUnitText(char symbol, MetricNumeralFormats? formats, decimal displayedNumber)
    {
        if (formats.HasValue)
        {
            var formatValue = formats.Value;
            if (formatValue.HasFlag(MetricNumeralFormats.UseName))
            {
                return UnitPrefixes[symbol].Name;
            }

            if (formatValue.HasFlag(MetricNumeralFormats.UseShortScaleWord))
            {
                return UnitPrefixes[symbol].ShortScaleWord;
            }

            if (formatValue.HasFlag(MetricNumeralFormats.UseLongScaleWord))
            {
                return UnitPrefixes[symbol].LongScaleWord;
            }

            if (formatValue.HasFlag(MetricNumeralFormats.UseScaleWord))
            {
                return LocalizedMetricScaleWordCatalog.TryResolve(CultureInfo.CurrentUICulture, symbol, displayedNumber, out var scaleWord)
                    ? scaleWord
                    : symbol.ToString();
            }
        }

        return symbol.ToString();
    }

    /// <summary>
    /// Check if a Metric representation is out of the valid range.
    /// </summary>
    /// <param name="input">A Metric representation that may be out of the valid range.</param>
    /// <returns>True if input is out of the valid range.</returns>
    static bool IsOutOfRange(this double input)
    {
        bool outside(double min, double max) => !(max > input && input > min);

        return (Math.Sign(input) == 1 && outside(SmallLimit, BigLimit))
               || (Math.Sign(input) == -1 && outside(-BigLimit, -SmallLimit));
    }

    /// <summary>
    /// Check if a string is not a valid Metric representation.
    /// A valid representation is in the format "{0}{1}" or "{0} {1}"
    /// where {0} is a number and {1} is an allowed symbol.
    /// </summary>
    /// <remarks>
    /// ToDo: Performance: Use (string input, out number) to escape the double use of Parse()
    /// </remarks>
    /// <param name="input">>A string that may contain an invalid Metric representation.</param>
    /// <returns>True if input is not a valid Metric representation.</returns>
    static bool IsInvalidMetricNumeral(this string input)
    {
        var index = input.Length - 1;
        var last = input[index];
        var isSymbol = UnitPrefixes.ContainsKey(last);
        return !double.TryParse(
            isSymbol ? input[..index] : input,
            NumberStyles.Float | NumberStyles.AllowThousands,
            LocaleNumberFormattingOverrides.GetFormattingNumberFormat(CultureInfo.CurrentCulture),
            out _);
    }

    struct UnitPrefix(string name, string shortScaleWord, string? longScaleWord = null)
    {
        public string Name { get; } = name;
        public string ShortScaleWord { get; } = shortScaleWord;
        public readonly string LongScaleWord => longScaleWord ?? ShortScaleWord;
    }
}