namespace Humanizer;

/// <summary>
/// Parses localized number words using a configurable token map and ordinal rules.
/// </summary>
/// <remarks>
/// The parser works in phases: normalize the input, strip sign and ordinal affixes, then try the
/// locale's ordinal grammar before falling back to a left-to-right cardinal reducer with
/// lookahead. That ordering is what lets the same locale data handle exact ordinals, glued
/// compounds, and scale words without one branch shadowing the others.
/// </remarks>
internal class TokenMapWordsToNumberConverter(TokenMapWordsToNumberRules rules) : GenderlessWordsToNumberConverter
{
    const int MaxCompactGluedScaleCountLength = 96;
    const int MaxCompactGluedScaleTokenCount = 16;
    const int MaxCompactGluedScaleStatesPerPosition = 128;
    const int MaxGluedScaleDepth = 8;

    readonly TokenMapWordsToNumberRules rules = rules;
    readonly FrozenDictionary<string, long>? exactOrdinalMap = rules.ExactOrdinalMap;
    readonly FrozenDictionary<string, long>? ordinalScaleMap = rules.OrdinalScaleMap;
    readonly FrozenDictionary<string, long>? gluedOrdinalScaleSuffixes = rules.GluedOrdinalScaleSuffixes;
    readonly FrozenDictionary<string, long>? gluedScaleSuffixes = rules.GluedScaleSuffixes;
    readonly bool hasTwoWordCardinals = rules.CardinalMap.Any(entry => entry.Value < rules.ScaleThreshold && entry.Key.Contains(' '));
    Dictionary<char, List<CompactGluedScaleToken>>? compactGluedScaleTokensByFirstCharacter;

    /// <inheritdoc />
    public override long Convert(string words)
    {
        if (!TryConvert(words, out var parsedValue, out var unrecognizedWord))
        {
            throw new ArgumentException($"Unrecognized number word: {unrecognizedWord}");
        }

        return parsedValue;
    }

    /// <inheritdoc />
    public override bool TryConvert(string words, out long parsedValue) =>
        TryConvert(words, out parsedValue, out _);

    /// <inheritdoc />
    public override bool TryConvert(string words, out long parsedValue, out string? unrecognizedWord)
    {
        if (string.IsNullOrWhiteSpace(words))
        {
            throw new ArgumentException("Input words cannot be empty.");
        }

        if (rules.AllowInvariantIntegerInput &&
            long.TryParse(words.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out parsedValue))
        {
            unrecognizedWord = null;
            return true;
        }

        var normalizedSource = words.Trim();
        var negative = TokenMapWordsToNumberNormalizer.TryRemoveMinusSign(ref normalizedSource);

        foreach (var negativePrefix in rules.NegativePrefixes)
        {
            if (!normalizedSource.StartsWith(negativePrefix, StringComparison.Ordinal))
            {
                continue;
            }

            negative = true;
            normalizedSource = normalizedSource[negativePrefix.Length..].Trim();
            break;
        }

        var normalized = TokenMapWordsToNumberNormalizer.Normalize(normalizedSource, rules.NormalizationProfile);

        if (!negative)
        {
            foreach (var negativePrefix in rules.NegativePrefixes)
            {
                if (!normalized.StartsWith(negativePrefix, StringComparison.Ordinal))
                {
                    continue;
                }

                negative = true;
                normalized = normalized[negativePrefix.Length..].Trim();
                break;
            }
        }

        foreach (var ordinalPrefix in rules.OrdinalPrefixes)
        {
            if (!normalized.StartsWith(ordinalPrefix, StringComparison.Ordinal))
            {
                continue;
            }

            normalized = normalized[ordinalPrefix.Length..].Trim();
            break;
        }

        if (!negative)
        {
            foreach (var negativeSuffix in rules.NegativeSuffixes)
            {
                if (!normalized.EndsWith(negativeSuffix, StringComparison.Ordinal))
                {
                    continue;
                }

                negative = true;
                normalized = normalized[..^negativeSuffix.Length].Trim();
                break;
            }
        }

        if (normalized.Length == 0)
        {
            parsedValue = default;
            unrecognizedWord = words.Trim();
            return false;
        }

        if (TryParseOrdinal(normalized, out var value) ||
            TryParseCardinal(normalized, negative, out value, out unrecognizedWord))
        {
            parsedValue = value;
            if (negative && parsedValue != long.MinValue)
            {
                parsedValue = -parsedValue;
            }

            unrecognizedWord = null;
            return true;
        }

        parsedValue = default;
        return false;
    }

    /// <summary>
    /// Parses an ordinal phrase using abbreviation handling, exact ordinal lookup, and ordinal
    /// scale rules.
    /// </summary>
    /// <param name="words">A normalized ordinal phrase.</param>
    /// <param name="value">When this method returns, the parsed numeric value.</param>
    /// <returns><c>true</c> if the phrase was parsed as an ordinal; otherwise, <c>false</c>.</returns>
    bool TryParseOrdinal(string words, out long value)
    {
        if (TryParseOrdinalAbbreviation(words, out value))
        {
            return true;
        }

        return ordinalScaleMap is null
            ? TryParseExactOrdinal(words, out value)
            : TryParseExtendedOrdinal(words, ordinalScaleMap, out value);
    }

    /// <summary>
    /// Parses an exact ordinal string or a glued ordinal-scale suffix.
    /// </summary>
    /// <param name="words">The normalized ordinal phrase.</param>
    /// <param name="value">When this method returns, the parsed numeric value.</param>
    /// <returns><c>true</c> if the phrase was recognized; otherwise, <c>false</c>.</returns>
    bool TryParseExactOrdinal(string words, out long value)
    {
        if (exactOrdinalMap?.TryGetValue(words, out value) == true)
        {
            return true;
        }

        return TryParseGluedOrdinalScale(words, out value);
    }

    /// <summary>
    /// Parses an exact ordinal string, an ordinal scale value, or a glued ordinal-scale suffix.
    /// </summary>
    /// <param name="words">The normalized ordinal phrase.</param>
    /// <param name="ordinalScaleLookup">The ordinal scale lookup table.</param>
    /// <param name="value">When this method returns, the parsed numeric value.</param>
    /// <returns><c>true</c> if the phrase was recognized; otherwise, <c>false</c>.</returns>
    bool TryParseExtendedOrdinal(string words, FrozenDictionary<string, long> ordinalScaleLookup, out long value)
    {
        if (exactOrdinalMap?.TryGetValue(words, out value) == true)
        {
            return true;
        }

        if (ordinalScaleLookup.TryGetValue(words, out var scaleValue))
        {
            value = scaleValue;
            return true;
        }

        return TryParseGluedOrdinalScale(words, out value);
    }

    /// <summary>
    /// Parses ordinal abbreviations such as <c>21st</c> when the locale supports them.
    /// </summary>
    /// <param name="words">The normalized ordinal phrase.</param>
    /// <param name="value">When this method returns, the parsed numeric value.</param>
    /// <returns><c>true</c> if the text is a supported ordinal abbreviation; otherwise, <c>false</c>.</returns>
    bool TryParseOrdinalAbbreviation(string words, out long value)
    {
        if (rules.OrdinalAbbreviationSuffixes.Length == 0)
        {
            value = default;
            return false;
        }

        var span = words.AsSpan();
        var digitLength = 0;

        while (digitLength < span.Length && span[digitLength] is >= '0' and <= '9')
        {
            digitLength++;
        }

        if (digitLength == 0 || digitLength == span.Length)
        {
            value = default;
            return false;
        }

        var suffix = span[digitLength..];
        foreach (var candidate in rules.OrdinalAbbreviationSuffixes)
        {
            if (suffix.Equals(candidate, StringComparison.Ordinal) &&
                long.TryParse(span[..digitLength], NumberStyles.None, CultureInfo.InvariantCulture, out value))
            {
                return true;
            }
        }

        value = default;
        return false;
    }

    /// <summary>
    /// Parses a cardinal phrase using token values, scale rules, ordinal terminals, and lookahead
    /// compounds.
    /// </summary>
    /// <param name="words">A normalized cardinal phrase.</param>
    /// <param name="value">When this method returns, the parsed numeric value.</param>
    /// <param name="unrecognizedWord">When parsing fails, the token that was not recognized.</param>
    /// <returns><c>true</c> if the phrase was parsed successfully; otherwise, <c>false</c>.</returns>
    bool TryParseCardinal(string words, bool allowLongMinMagnitude, out long value, out string? unrecognizedWord)
        => TryParseCardinal(words, allowLongMinMagnitude, 0, out value, out unrecognizedWord);

    bool TryParseCardinal(string words, bool allowLongMinMagnitude, int gluedScaleDepth, out long value, out string? unrecognizedWord)
    {
        if (words.Length == 0)
        {
            value = default;
            unrecognizedWord = string.Empty;
            return false;
        }

        var maxMagnitude = allowLongMinMagnitude
            ? (ulong)long.MaxValue + 1UL
            : (ulong)long.MaxValue;

        try
        {
            // Exact phrase matches win before tokenization so locale data can preserve irregular or
            // ambiguous spellings that would otherwise be decomposed into the wrong grammar branch.
            if (rules.CardinalMap.TryGetValue(words, out var directValue))
            {
                value = directValue;
                unrecognizedWord = null;
                return true;
            }

            if (TryParseGluedScale(words, gluedScaleDepth, out var gluedScaleValue))
            {
                value = gluedScaleValue;
                unrecognizedWord = null;
                return true;
            }

            ulong total = 0;
            ulong gluedTotal = 0;
            ulong current = 0;
            unrecognizedWord = null;
            var tokenizer = WordsToNumberTokenizer.Enumerate(words).GetEnumerator();
            string? pendingToken = null;

            // TokenMap locales are intentionally resolved in a strict order:
            // 1. terminal ordinals, which must only win when they finish the phrase
            // 2. composite scale pairs, which combine adjacent tokens before cardinal lookup
            // 3. direct token values, including suffix-stripped variants
            // 4. lookahead compounds such as "two" + "hundred" or "two" + "teen"
            // 5. large scales and multiplier tokens
            //
            // This order keeps ambiguous inputs from being consumed by the wrong grammar branch.
            while (TryReadNextToken(ref tokenizer, ref pendingToken, out var token))
            {
                if (total <= long.MaxValue && current <= long.MaxValue &&
                    TryParseTerminalOrdinal(token, ref tokenizer, ref pendingToken, (long)total, (long)current, out value, out unrecognizedWord))
                {
                    return true;
                }

                if (TryGetCompositeScaleValue(token, ref tokenizer, ref pendingToken, out var compositeScaleValue))
                {
                    // Only an ignored token joined to a scale contains a space here.
                    if (compositeScaleValue < 0 ||
                        !(token.Contains(' ')
                            ? TryAddScaleWithOwnCount(total, current, (ulong)compositeScaleValue, maxMagnitude, out total)
                            : TryApplyCompositeScaledGroup(total, current, (ulong)compositeScaleValue, maxMagnitude, out total)))
                    {
                        value = default;
                        unrecognizedWord = words;
                        return false;
                    }

                    current = 0;
                    continue;
                }

                if (TryGetTwoWordCardinalValue(token, ref tokenizer, ref pendingToken, out var twoWordValue))
                {
                    if (!TryAddMagnitude(current, (ulong)twoWordValue, maxMagnitude, out current))
                    {
                        value = default;
                        unrecognizedWord = words;
                        return false;
                    }

                    continue;
                }

                if (TryParseGluedScaleParts(token, gluedScaleDepth, out var gluedScaleCount, out var gluedScaleTokenValue))
                {
                    if (gluedScaleTokenValue < rules.ScaleThreshold)
                    {
                        if (!TryAddScaledMagnitude(current, (ulong)gluedScaleCount, (ulong)gluedScaleTokenValue, maxMagnitude, out current))
                        {
                            value = default;
                            unrecognizedWord = words;
                            return false;
                        }

                        continue;
                    }

                    if (!TryAddGluedScaledGroup(total, gluedTotal, current, (ulong)gluedScaleCount, (ulong)gluedScaleTokenValue, maxMagnitude, out total))
                    {
                        value = default;
                        unrecognizedWord = words;
                        return false;
                    }

                    gluedTotal = total;
                    current = 0;
                    continue;
                }

                if (!TryGetTokenValue(token, out var tokenValue) || tokenValue < 0)
                {
                    value = default;
                    unrecognizedWord = token;
                    return false;
                }

                if (TryApplyLookaheadCompound(tokenValue, ref tokenizer, ref pendingToken, out var compoundValue))
                {
                    if (compoundValue < 0 || !TryAddMagnitude(current, (ulong)compoundValue, maxMagnitude, out current))
                    {
                        value = default;
                        unrecognizedWord = words;
                        return false;
                    }

                    continue;
                }

                if (tokenValue >= rules.ScaleThreshold)
                {
                    // Large scales close the current group so "two hundred thousand" becomes
                    // (2 * 100) * 1000 rather than 2 * (100 * 1000) or any other accidental nesting.
                    if (!TryAddScaledGroup(total, current, (ulong)tokenValue, maxMagnitude, out total))
                    {
                        value = default;
                        unrecognizedWord = words;
                        return false;
                    }

                    current = 0;
                    continue;
                }

                if (ShouldMultiplyToken(token, tokenValue))
                {
                    // Some locales encode multiplication with an explicit token rather than a scale
                    // word, so the current group is rewritten in place instead of flushed.
                    if (current > long.MaxValue)
                    {
                        value = default;
                        unrecognizedWord = words;
                        return false;
                    }

                    var multiplied = ApplyMultiplierToken((long)current, tokenValue);
                    if (multiplied < 0 || (ulong)multiplied > maxMagnitude)
                    {
                        value = default;
                        unrecognizedWord = words;
                        return false;
                    }

                    current = (ulong)multiplied;
                    continue;
                }

                // Anything left is additive by default. This is the final fallback so that odd token
                // shapes do not silently bypass the scale and multiplier rules above.
                if (!TryAddMagnitude(current, (ulong)tokenValue, maxMagnitude, out current))
                {
                    value = default;
                    unrecognizedWord = words;
                    return false;
                }
            }

            if (!TryAddMagnitude(total, current, maxMagnitude, out var magnitude) ||
                !TryCoerceMagnitude(magnitude, allowLongMinMagnitude, out value))
            {
                value = default;
                unrecognizedWord = words;
                return false;
            }

            return true;
        }
        catch (OverflowException)
        {
            value = default;
            unrecognizedWord = words;
            return false;
        }
    }

    static bool TryAddGluedScaledGroup(ulong total, ulong gluedTotal, ulong current, ulong count, ulong scaleValue, ulong maxMagnitude, out ulong value)
    {
        // Smaller values since the last glued scale are part of the count: Burmese writes 1234 * 10^7 as
        // "one thousand", "two hundred" and "thirty-four" glued to the scale.
        if (current < scaleValue)
        {
            var lower = total < scaleValue ? total : total - gluedTotal;
            if (lower >= scaleValue)
            {
                lower = 0;
            }

            if (TryAddMagnitude(lower + current, count, maxMagnitude, out var combinedCount))
            {
                return TryAddScaledMagnitude(total - lower, combinedCount, scaleValue, maxMagnitude, out value);
            }
        }
        else if (TryAddMagnitude(total, current, maxMagnitude, out var withCurrent))
        {
            return TryAddScaledMagnitude(withCurrent, count, scaleValue, maxMagnitude, out value);
        }

        value = default;
        return false;
    }

    static bool TryApplyCompositeScaledGroup(ulong total, ulong current, ulong scaleValue, ulong maxMagnitude, out ulong value)
    {
        if (total > 0 && total < scaleValue)
        {
            // A lower accumulated group before a larger composite scale is the scale count, not a final additive prefix.
            if (!TryAddMagnitude(total, current, maxMagnitude, out var compositeCount))
            {
                value = default;
                return false;
            }

            return TryAddScaledMagnitude(0, compositeCount, scaleValue, maxMagnitude, out value);
        }

        return TryAddScaledGroup(total, current, scaleValue, maxMagnitude, out value);
    }

    static bool TryAddScaleWithOwnCount(ulong total, ulong current, ulong scaleValue, ulong maxMagnitude, out ulong value)
    {
        // A dual such as 2000 counts two of the 1000 scale, so the open group counts thousands too.
        var unit = 1UL;
        while (scaleValue / unit >= 10)
        {
            unit *= 10;
        }

        return TryAddScaledMagnitude(total, current, unit, maxMagnitude, out value) &&
            TryAddMagnitude(value, scaleValue, maxMagnitude, out value);
    }

    static bool TryAddScaledGroup(ulong total, ulong current, ulong scaleValue, ulong maxMagnitude, out ulong value)
    {
        // The part of the total below a power-of-ten scale is part of its count, so "mil millones" is
        // 1000 * 10^6 rather than 1000 + 10^6. Larger scales already in the total are multiples of this one and
        // stay additive. Tokens that already carry their count, such as Burmese 400000, are added as they are.
        var lower = IsPowerOfTen(scaleValue) ? total % scaleValue : 0;
        if (lower == 0)
        {
            var count = current == 0 ? 1UL : current;
            return TryAddScaledMagnitude(total, count, scaleValue, maxMagnitude, out value);
        }

        if (!TryAddMagnitude(lower, current, maxMagnitude, out var lowerCount))
        {
            value = default;
            return false;
        }

        return TryAddScaledMagnitude(total - lower, lowerCount, scaleValue, maxMagnitude, out value);
    }

    static bool IsPowerOfTen(ulong value)
    {
        while (value >= 10 && value % 10 == 0)
        {
            value /= 10;
        }

        return value == 1;
    }

    static bool TryAddScaledMagnitude(ulong total, ulong count, ulong scaleValue, ulong maxMagnitude, out ulong value)
    {
        try
        {
            var scaled = checked(count * scaleValue);
            return TryAddMagnitude(total, scaled, maxMagnitude, out value);
        }
        catch (OverflowException)
        {
            value = default;
            return false;
        }
    }

    static bool TryAddMagnitude(ulong left, ulong right, ulong maxMagnitude, out ulong value)
    {
        try
        {
            value = checked(left + right);
            return value <= maxMagnitude;
        }
        catch (OverflowException)
        {
            value = default;
            return false;
        }
    }

    static bool TryCoerceMagnitude(ulong magnitude, bool allowLongMinMagnitude, out long value)
    {
        if (magnitude <= long.MaxValue)
        {
            value = (long)magnitude;
            return true;
        }

        if (allowLongMinMagnitude && magnitude == (ulong)long.MaxValue + 1UL)
        {
            value = long.MinValue;
            return true;
        }

        value = default;
        return false;
    }

    /// <summary>
    /// Attempts to parse an ordinal token only when it appears at the end of the phrase.
    /// </summary>
    /// <param name="token">The current token.</param>
    /// <param name="tokenizer">The active tokenizer.</param>
    /// <param name="pendingToken">A token that should be returned before reading from <paramref name="tokenizer"/>.</param>
    /// <param name="total">The accumulated large-scale value.</param>
    /// <param name="current">The accumulated local group value.</param>
    /// <param name="value">When this method returns, the parsed numeric value.</param>
    /// <param name="unrecognizedWord">When parsing fails, the token that was not recognized.</param>
    /// <returns><c>true</c> if the current token completed an ordinal parse; otherwise, <c>false</c>.</returns>
    bool TryParseTerminalOrdinal(
        string token,
        ref WordsToNumberTokenizer.Enumerator tokenizer,
        ref string? pendingToken,
        long total,
        long current,
        out long value,
        out string? unrecognizedWord)
    {
        if (!rules.AllowTerminalOrdinalToken)
        {
            value = default;
            unrecognizedWord = null;
            return false;
        }

        // Terminal ordinals are only valid when nothing follows them. If a trailing token remains,
        // the same lexeme should be treated as a cardinal token so the parser can continue.
        return ordinalScaleMap is null
            ? TryParseTerminalExactOrdinal(token, exactOrdinalMap, ref tokenizer, ref pendingToken, total, current, out value, out unrecognizedWord)
            : TryParseTerminalExtendedOrdinal(token, exactOrdinalMap, ordinalScaleMap, ref tokenizer, ref pendingToken, total, current, out value, out unrecognizedWord);
    }

    /// <summary>
    /// Parses a terminal exact ordinal.
    /// </summary>
    /// <param name="token">The current token.</param>
    /// <param name="exactOrdinalLookup">The exact ordinal lookup table.</param>
    /// <param name="tokenizer">The active tokenizer.</param>
    /// <param name="pendingToken">A token that should be returned before reading from <paramref name="tokenizer"/>.</param>
    /// <param name="total">The accumulated large-scale value.</param>
    /// <param name="current">The accumulated local group value.</param>
    /// <param name="value">When this method returns, the parsed numeric value.</param>
    /// <param name="unrecognizedWord">When parsing fails, the token that was not recognized.</param>
    /// <returns><c>true</c> if the current token completed an exact ordinal parse; otherwise, <c>false</c>.</returns>
    bool TryParseTerminalExactOrdinal(
        string token,
        FrozenDictionary<string, long>? exactOrdinalLookup,
        ref WordsToNumberTokenizer.Enumerator tokenizer,
        ref string? pendingToken,
        long total,
        long current,
        out long value,
        out string? unrecognizedWord)
    {
        if (exactOrdinalLookup?.TryGetValue(token, out var exactOrdinalValue) != true)
        {
            value = default;
            unrecognizedWord = null;
            return false;
        }

        // Reject a trailing exact ordinal if there is any remaining token; otherwise inputs like
        // "third million" would be misclassified before the scale parser sees the full phrase.
        if (TryReadNextToken(ref tokenizer, ref pendingToken, out var trailingToken))
        {
            pendingToken = trailingToken;
            value = default;
            unrecognizedWord = null;
            return false;
        }

        try
        {
            value = checked(total + current + exactOrdinalValue);
            unrecognizedWord = null;
            return true;
        }
        catch (OverflowException)
        {
            value = default;
            unrecognizedWord = token;
            return false;
        }
    }

    /// <summary>
    /// Parses a terminal exact ordinal or ordinal-scale token when extended ordinal rules are available.
    /// </summary>
    /// <param name="token">The current token.</param>
    /// <param name="exactOrdinalLookup">The exact ordinal lookup table.</param>
    /// <param name="ordinalScaleLookup">The ordinal scale lookup table.</param>
    /// <param name="tokenizer">The active tokenizer.</param>
    /// <param name="pendingToken">A token that should be returned before reading from <paramref name="tokenizer"/>.</param>
    /// <param name="total">The accumulated large-scale value.</param>
    /// <param name="current">The accumulated local group value.</param>
    /// <param name="value">When this method returns, the parsed numeric value.</param>
    /// <param name="unrecognizedWord">When parsing fails, the token that was not recognized.</param>
    /// <returns><c>true</c> if the current token completed an ordinal parse; otherwise, <c>false</c>.</returns>
    bool TryParseTerminalExtendedOrdinal(
        string token,
        FrozenDictionary<string, long>? exactOrdinalLookup,
        FrozenDictionary<string, long> ordinalScaleLookup,
        ref WordsToNumberTokenizer.Enumerator tokenizer,
        ref string? pendingToken,
        long total,
        long current,
        out long value,
        out string? unrecognizedWord)
    {
        var ordinalValue = default(long);
        var ordinalScaleValue = default(long);
        var isExactOrdinal = exactOrdinalLookup?.TryGetValue(token, out ordinalValue) == true;
        var isOrdinalScale = ordinalScaleLookup.TryGetValue(token, out ordinalScaleValue);
        if (!isExactOrdinal && !isOrdinalScale)
        {
            value = default;
            unrecognizedWord = null;
            return false;
        }

        // The extended ordinal path still requires phrase termination; otherwise the current token
        // is just a candidate and the cardinal parser must keep consuming.
        if (TryReadNextToken(ref tokenizer, ref pendingToken, out var trailingToken))
        {
            pendingToken = trailingToken;
            value = default;
            unrecognizedWord = null;
            return false;
        }

        try
        {
            if (isOrdinalScale && total < ordinalScaleValue)
            {
                // A lower group before a larger scale is part of its count: "one thousand millionth" is 1000 * 10^6.
                current = checked(total + current);
                total = 0;
            }

            value = isOrdinalScale
                ? checked(total + checked((current == 0 ? 1 : current) * ordinalScaleValue))
                : checked(total + current + ordinalValue);

            unrecognizedWord = null;
            return true;
        }
        catch (OverflowException)
        {
            value = default;
            unrecognizedWord = token;
            return false;
        }
    }

    /// <summary>
    /// Parses a glued ordinal scale such as a cardinal stem followed by a scale suffix.
    /// </summary>
    /// <param name="words">The normalized ordinal phrase.</param>
    /// <param name="value">When this method returns, the parsed numeric value.</param>
    /// <returns><c>true</c> if the phrase matched a glued ordinal scale; otherwise, <c>false</c>.</returns>
    bool TryParseGluedOrdinalScale(string words, out long value)
    {
        if (gluedOrdinalScaleSuffixes is null || gluedOrdinalScaleSuffixes.Count == 0)
        {
            value = default;
            return false;
        }

        foreach (var suffix in gluedOrdinalScaleSuffixes)
        {
            if (!words.EndsWith(suffix.Key, StringComparison.Ordinal) || words.Length == suffix.Key.Length)
            {
                continue;
            }

            if (!TryParseCardinal(words[..^suffix.Key.Length], false, out value, out _))
            {
                continue;
            }

            try
            {
                value = checked(value * suffix.Value);
                return true;
            }
            catch (OverflowException)
            {
                value = default;
                return false;
            }
        }

        value = default;
        return false;
    }

    /// <summary>
    /// Parses a glued cardinal scale such as a cardinal count followed by a scale suffix.
    /// </summary>
    /// <param name="words">The normalized cardinal phrase or token.</param>
    /// <param name="value">When this method returns, the parsed numeric value.</param>
    /// <returns><c>true</c> if the phrase matched a glued cardinal scale; otherwise, <c>false</c>.</returns>
    bool TryParseGluedScale(string words, int gluedScaleDepth, out long value)
    {
        if (!TryParseGluedScaleParts(words, gluedScaleDepth, out var count, out var scaleValue))
        {
            value = default;
            return false;
        }

        try
        {
            value = checked(count * scaleValue);
            return true;
        }
        catch (OverflowException)
        {
            value = default;
            return false;
        }
    }

    /// <summary>
    /// Splits a glued cardinal scale into the parsed count and scale value.
    /// </summary>
    /// <param name="words">The normalized cardinal phrase or token.</param>
    /// <param name="count">When this method returns, the parsed scale count.</param>
    /// <param name="scaleValue">When this method returns, the parsed scale value.</param>
    /// <returns><c>true</c> if the phrase matched a glued cardinal scale; otherwise, <c>false</c>.</returns>
    bool TryParseGluedScaleParts(string words, int gluedScaleDepth, out long count, out long scaleValue)
    {
        if (gluedScaleDepth >= MaxGluedScaleDepth || gluedScaleSuffixes is null || gluedScaleSuffixes.Count == 0)
        {
            count = default;
            scaleValue = default;
            return false;
        }

        foreach (var suffix in gluedScaleSuffixes)
        {
            if (!words.EndsWith(suffix.Key, StringComparison.Ordinal) || words.Length == suffix.Key.Length)
            {
                continue;
            }

            if (!TryParseGluedScaleCount(words[..^suffix.Key.Length], gluedScaleDepth + 1, out count) ||
                count <= 0 ||
                count >= suffix.Value)
            {
                continue;
            }

            scaleValue = suffix.Value;
            return true;
        }

        count = default;
        scaleValue = default;
        return false;
    }

    bool TryParseGluedScaleCount(string words, int gluedScaleDepth, out long count)
    {
        if (gluedScaleDepth >= MaxGluedScaleDepth)
        {
            count = default;
            return false;
        }

        if (TryParseCardinal(words, false, gluedScaleDepth, out count, out _))
        {
            return true;
        }

        return TryParseCompactGluedScaleCount(words, out count);
    }

    bool TryParseCompactGluedScaleCount(string words, out long value)
    {
        if (words.Length == 0 || words.Length > MaxCompactGluedScaleCountLength)
        {
            value = default;
            return false;
        }

        var tokensByFirstCharacter = compactGluedScaleTokensByFirstCharacter ??= BuildCompactGluedScaleTokenMap();
        var statesByPosition = new HashSet<CompactGluedScaleState>?[words.Length + 1];
        statesByPosition[0] = [new(0, 0, 0)];

        for (var position = 0; position < words.Length; position++)
        {
            var states = statesByPosition[position];
            if (states is null || !tokensByFirstCharacter.TryGetValue(words[position], out var tokens))
            {
                continue;
            }

            foreach (var state in states)
            {
                if (state.TokenCount >= MaxCompactGluedScaleTokenCount)
                {
                    continue;
                }

                foreach (var token in tokens)
                {
                    var nextPosition = position + token.Text.Length;
                    if (nextPosition > words.Length ||
                        string.CompareOrdinal(words, position, token.Text, 0, token.Text.Length) != 0 ||
                        !TryApplyCompactGluedScaleToken(state, token, out var nextState))
                    {
                        continue;
                    }

                    var nextStates = statesByPosition[nextPosition] ??= [];
                    if (nextStates.Count >= MaxCompactGluedScaleStatesPerPosition && !nextStates.Contains(nextState))
                    {
                        value = default;
                        return false;
                    }

                    nextStates.Add(nextState);
                }
            }
        }

        var finalStates = statesByPosition[words.Length];
        if (finalStates is null)
        {
            value = default;
            return false;
        }

        var foundValue = false;
        var bestValue = default(long);
        foreach (var state in finalStates)
        {
            try
            {
                var candidate = checked(state.Total + state.Current);
                if (!foundValue || candidate > bestValue)
                {
                    bestValue = candidate;
                    foundValue = true;
                }
            }
            catch (OverflowException)
            {
                value = default;
                return false;
            }
        }

        value = bestValue;
        return foundValue;
    }

    Dictionary<char, List<CompactGluedScaleToken>> BuildCompactGluedScaleTokenMap()
    {
        var tokensByFirstCharacter = new Dictionary<char, List<CompactGluedScaleToken>>();

        foreach (var token in rules.CardinalMap)
        {
            AddCompactGluedScaleToken(tokensByFirstCharacter, token.Key, token.Value);
        }

        if (gluedScaleSuffixes is not null)
        {
            foreach (var suffix in gluedScaleSuffixes)
            {
                AddCompactGluedScaleToken(tokensByFirstCharacter, suffix.Key, suffix.Value);
            }
        }

        return tokensByFirstCharacter;
    }

    static void AddCompactGluedScaleToken(Dictionary<char, List<CompactGluedScaleToken>> tokensByFirstCharacter, string token, long value)
    {
        if (token.Length == 0)
        {
            return;
        }

        if (!tokensByFirstCharacter.TryGetValue(token[0], out var tokens))
        {
            tokens = [];
            tokensByFirstCharacter.Add(token[0], tokens);
        }

        var compactToken = new CompactGluedScaleToken(token, value);
        if (!tokens.Contains(compactToken))
        {
            tokens.Add(compactToken);
        }
    }

    bool TryApplyCompactGluedScaleToken(CompactGluedScaleState state, CompactGluedScaleToken token, out CompactGluedScaleState nextState)
    {
        try
        {
            if (token.Value >= rules.ScaleThreshold)
            {
                if (state.Total > 0 && state.Total < token.Value)
                {
                    nextState = new(checked(checked(state.Total + state.Current) * token.Value), 0, state.TokenCount + 1);
                    return true;
                }

                nextState = new(checked(state.Total + checked((state.Current == 0 ? 1 : state.Current) * token.Value)), 0, state.TokenCount + 1);
                return true;
            }

            nextState = ShouldMultiplyToken(token.Text, token.Value)
                ? new(state.Total, ApplyMultiplierToken(state.Current, token.Value), state.TokenCount + 1)
                : new(state.Total, checked(state.Current + token.Value), state.TokenCount + 1);
            return true;
        }
        catch (OverflowException)
        {
            nextState = default;
            return false;
        }
    }

    /// <summary>
    /// Returns <c>true</c> when a token is configured to be ignored during parsing.
    /// </summary>
    /// <param name="token">The token to inspect.</param>
    /// <returns><c>true</c> if the token should be skipped; otherwise, <c>false</c>.</returns>
    bool ShouldIgnore(string token)
    {
        var ignoredTokens = rules.IgnoredTokens;
        for (var index = 0; index < ignoredTokens.Length; index++)
        {
            if (token == ignoredTokens[index])
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// Returns <c>true</c> when a token should multiply the current group rather than add to it.
    /// </summary>
    /// <param name="token">The token to inspect.</param>
    /// <param name="tokenValue">The numeric value associated with the token.</param>
    /// <returns><c>true</c> if the token should multiply the current group; otherwise, <c>false</c>.</returns>
    bool ShouldMultiplyToken(string token, long tokenValue)
    {
        if (rules.UseHundredMultiplier && tokenValue == 100)
        {
            return true;
        }

        var multiplierTokens = rules.MultiplierTokens;
        for (var index = 0; index < multiplierTokens.Length; index++)
        {
            if (token == multiplierTokens[index])
            {
                return true;
            }
        }

        return false;
    }

    long ApplyMultiplierToken(long current, long tokenValue)
    {
        if (current == 0)
        {
            return tokenValue;
        }

        if (tokenValue == 10 &&
            current >= 100 &&
            TryGetUnitTokenValue(current % 100, out var trailingUnit))
        {
            // Locales such as Vietnamese build "hundred + unit + tens-suffix" compounds where the
            // tens token only multiplies the trailing unit rather than the whole accumulated group.
            return checked(current - trailingUnit + trailingUnit * tokenValue);
        }

        return checked(current * tokenValue);
    }

    /// <summary>
    /// Tries to resolve a scale value from the current token, or from it and the next token.
    /// </summary>
    /// <param name="token">The current token.</param>
    /// <param name="tokenizer">The active tokenizer.</param>
    /// <param name="pendingToken">A token that should be returned before reading from <paramref name="tokenizer"/>.</param>
    /// <param name="tokenValue">When this method returns, the combined scale value.</param>
    /// <returns><c>true</c> if the token, or the token pair, forms a composite scale; otherwise, <c>false</c>.</returns>
    bool TryGetCompositeScaleValue(
        string token,
        ref WordsToNumberTokenizer.Enumerator tokenizer,
        ref string? pendingToken,
        out long tokenValue)
    {
        if (rules.CompositeScaleMap is null || rules.CompositeScaleMap.Count == 0)
        {
            tokenValue = default;
            return false;
        }

        // A single-word entry marks a scale whose count can itself contain smaller scales.
        if (rules.CompositeScaleMap.TryGetValue(token, out tokenValue))
        {
            return true;
        }

        // An ignored word between the two tokens separates them: Basque "milioi bat" is one million, but
        // "bi milioi eta bat" is two million and one.
        if (!WordsToNumberTokenizer.TryReadNext(ref tokenizer, ref pendingToken, out var nextToken))
        {
            tokenValue = default;
            return false;
        }

        // Composite scales are resolved before direct token lookup so phrases such as
        // "million billion" can collapse into a single grammar symbol instead of being parsed as
        // two unrelated magnitudes.
        if (rules.CompositeScaleMap.TryGetValue(token + " " + NormalizeToken(nextToken), out tokenValue))
        {
            return true;
        }

        pendingToken = nextToken;
        tokenValue = default;
        return false;
    }

    /// <summary>
    /// Tries to read a cardinal below the scale threshold that the locale writes as two words.
    /// </summary>
    /// <param name="token">The current token.</param>
    /// <param name="tokenizer">The active token stream.</param>
    /// <param name="pendingToken">Token pushed back by a previous lookahead step.</param>
    /// <param name="tokenValue">When this method returns, the value of the two-word cardinal.</param>
    /// <returns><c>true</c> if the current and next token form a two-word cardinal; otherwise, <c>false</c>.</returns>
    bool TryGetTwoWordCardinalValue(
        string token,
        ref WordsToNumberTokenizer.Enumerator tokenizer,
        ref string? pendingToken,
        out long tokenValue)
    {
        // A leading multiplier token applies to the open group, so it cannot start a pair.
        if (!hasTwoWordCardinals ||
            (rules.CardinalMap.TryGetValue(token, out var firstValue) && ShouldMultiplyToken(token, firstValue)) ||
            !TryReadNextToken(ref tokenizer, ref pendingToken, out var nextToken))
        {
            tokenValue = default;
            return false;
        }

        if (rules.CardinalMap.TryGetValue(token + " " + nextToken, out tokenValue) &&
            tokenValue >= 0 &&
            tokenValue < rules.ScaleThreshold)
        {
            return true;
        }

        pendingToken = nextToken;
        tokenValue = default;
        return false;
    }

    /// <summary>
    /// Uses lookahead to turn a unit token plus a suffix token into a compound value.
    /// </summary>
    /// <param name="tokenValue">The numeric value of the current token.</param>
    /// <param name="tokenizer">The active tokenizer.</param>
    /// <param name="pendingToken">A token that should be returned before reading from <paramref name="tokenizer"/>.</param>
    /// <param name="compoundValue">When this method returns, the combined compound value.</param>
    /// <returns><c>true</c> if the token pair formed a recognized compound; otherwise, <c>false</c>.</returns>
    bool TryApplyLookaheadCompound(long tokenValue, ref WordsToNumberTokenizer.Enumerator tokenizer, ref string? pendingToken, out long compoundValue)
    {
        if (!TryGetUnitTokenValue(tokenValue, out var unitValue) ||
            !TryReadNextToken(ref tokenizer, ref pendingToken, out var nextToken))
        {
            compoundValue = default;
            return false;
        }

        // A unit token only becomes a compound when the next token confirms the grammar.
        // Otherwise the lookahead token is pushed back so the normal cardinal flow can see it.
        if (IsMatch(rules.TeenSuffixTokens, nextToken))
        {
            compoundValue = rules.TeenBaseValue + unitValue;
            return true;
        }

        // The hundred-suffix range is sentinel-gated in the rule object. If the locale never
        // supplies a real min/max pair, this comparison intentionally fails and the parser falls
        // back to ordinary cardinal handling.
        if (unitValue >= rules.HundredSuffixMinValue &&
            unitValue <= rules.HundredSuffixMaxValue &&
            IsMatch(rules.HundredSuffixTokens, nextToken))
        {
            compoundValue = unitValue * rules.HundredSuffixValue;
            return true;
        }

        pendingToken = nextToken;
        compoundValue = default;
        return false;
    }

    /// <summary>
    /// Reads the next token while applying token-prefix trimming and ignore rules.
    /// </summary>
    /// <param name="tokenizer">The active tokenizer.</param>
    /// <param name="pendingToken">A token that should be returned before reading from <paramref name="tokenizer"/>.</param>
    /// <param name="token">When this method returns, the next meaningful token.</param>
    /// <returns><c>true</c> if a meaningful token was produced; otherwise, <c>false</c>.</returns>
    bool TryReadNextToken(ref WordsToNumberTokenizer.Enumerator tokenizer, ref string? pendingToken, out string token)
    {
        while (WordsToNumberTokenizer.TryReadNext(ref tokenizer, ref pendingToken, out var rawToken))
        {
            token = NormalizeToken(rawToken);
            if (token.Length == 0)
            {
                continue;
            }

            if (ShouldIgnore(token))
            {
                if (rules.CompositeScaleMap is not null &&
                    WordsToNumberTokenizer.TryReadNext(ref tokenizer, ref pendingToken, out var nextToken))
                {
                    var joined = token + " " + nextToken;
                    if (rules.CompositeScaleMap.ContainsKey(joined))
                    {
                        token = joined;
                        return true;
                    }

                    pendingToken = nextToken;
                }

                continue;
            }

            // Normalization and ignore filtering happen before any value lookup so the rest of the
            // parser can assume every token that reaches this point is potentially meaningful.
            return true;
        }

        token = string.Empty;
        return false;
    }

    /// <summary>
    /// Removes configured leading prefixes from a token before lookup.
    /// </summary>
    /// <param name="token">The raw token to normalize.</param>
    /// <returns>The trimmed token.</returns>
    string NormalizeToken(string token)
    {
        foreach (var prefix in rules.LeadingTokenPrefixesToTrim)
        {
            if (token.StartsWith(prefix, StringComparison.Ordinal))
            {
                // Some locales prefix tokens with a grammatical marker that should not participate
                // in lookup. Remove the first matching prefix and keep the rest of the token intact.
                return token[prefix.Length..];
            }
        }

        return token;
    }

    /// <summary>
    /// Returns <c>true</c> when a token value falls within the locale's unit-token range.
    /// </summary>
    /// <param name="tokenValue">The candidate token value.</param>
    /// <param name="unitValue">When this method returns, the unit token value.</param>
    /// <returns><c>true</c> if the value is a supported unit token; otherwise, <c>false</c>.</returns>
    bool TryGetUnitTokenValue(long tokenValue, out long unitValue)
    {
        if (tokenValue >= rules.UnitTokenMinValue && tokenValue <= rules.UnitTokenMaxValue)
        {
            unitValue = tokenValue;
            return true;
        }

        unitValue = default;
        return false;
    }

    /// <summary>
    /// Returns <c>true</c> when <paramref name="token"/> matches any candidate string.
    /// </summary>
    /// <param name="candidates">The candidate strings to compare.</param>
    /// <param name="token">The token to inspect.</param>
    /// <returns><c>true</c> if the token matches one of the candidates; otherwise, <c>false</c>.</returns>
    static bool IsMatch(string[] candidates, string token)
    {
        for (var index = 0; index < candidates.Length; index++)
        {
            if (token == candidates[index])
            {
                return true;
            }
        }

        return false;
    }

    readonly record struct CompactGluedScaleToken(string Text, long Value);

    readonly record struct CompactGluedScaleState(long Total, long Current, int TokenCount);

    /// <summary>
    /// Tries to resolve a token from the cardinal map, including suffix-stripped variants.
    /// </summary>
    /// <param name="token">The token to inspect.</param>
    /// <param name="tokenValue">When this method returns, the resolved numeric value.</param>
    /// <returns><c>true</c> if the token was recognized; otherwise, <c>false</c>.</returns>
    bool TryGetTokenValue(string token, out long tokenValue)
    {
        if (rules.CardinalMap.TryGetValue(token, out tokenValue))
        {
            return true;
        }

        // Suffix stripping is the last resort because it can turn a valid token into a false
        // positive if applied too early. Keep the exact match fast path first.
        foreach (var suffix in rules.TokenSuffixesToStrip)
        {
            if (!token.EndsWith(suffix, StringComparison.Ordinal) || token.Length == suffix.Length)
            {
                continue;
            }

            if (rules.CardinalMap.TryGetValue(token[..^suffix.Length], out tokenValue))
            {
                return true;
            }
        }

        tokenValue = default;
        return false;
    }
}
/// <summary>
/// Immutable rule set used by <see cref="TokenMapWordsToNumberConverter"/>.
/// </summary>
/// <remarks>
/// The fields are grouped by parser phase: token lookup maps, normalization strategy, sign and
/// ordinal affixes, lookahead and suffix rules, and scalar thresholds. The parser reads this type
/// as a recipe for how a locale should be normalized and reduced, not as a single monolithic
/// grammar table.
/// </remarks>
internal sealed class TokenMapWordsToNumberRules
{
    /// <summary>
    /// Gets the primary token-to-value map used for cardinal parsing.
    /// </summary>
    public required FrozenDictionary<string, long> CardinalMap { get; init; }
    /// <summary>
    /// Gets the exact ordinal lookup map.
    /// </summary>
    public FrozenDictionary<string, long>? ExactOrdinalMap { get; init; }
    /// <summary>
    /// Gets the ordinal-scale lookup map used by locales with ordinal scale words.
    /// </summary>
    public FrozenDictionary<string, long>? OrdinalScaleMap { get; init; }
    /// <summary>
    /// Gets the suffixes that may be glued onto a cardinal stem to form an ordinal scale.
    /// </summary>
    public FrozenDictionary<string, long>? GluedOrdinalScaleSuffixes { get; init; }
    /// <summary>
    /// Gets the suffixes that may be glued onto a cardinal count to form a cardinal scale.
    /// </summary>
    public FrozenDictionary<string, long>? GluedScaleSuffixes { get; init; }
    /// <summary>
    /// Gets composite scale tokens that are formed from adjacent words.
    /// </summary>
    public FrozenDictionary<string, long>? CompositeScaleMap { get; init; }
    /// <summary>
    /// Gets the normalization strategy used before parsing.
    /// </summary>
    public TokenMapNormalizationProfile NormalizationProfile { get; init; }
    /// <summary>
    /// Gets the prefixes that mark a negative number phrase.
    /// </summary>
    public string[] NegativePrefixes { get; init; } = [];
    /// <summary>
    /// Gets the suffixes that mark a negative number phrase.
    /// </summary>
    public string[] NegativeSuffixes { get; init; } = [];
    /// <summary>
    /// Gets the prefixes that should be removed before parsing ordinals.
    /// </summary>
    public string[] OrdinalPrefixes { get; init; } = [];
    /// <summary>
    /// Gets the tokens that should be ignored during parsing.
    /// </summary>
    public string[] IgnoredTokens { get; init; } = [];
    /// <summary>
    /// Gets the leading prefixes that should be trimmed from each token.
    /// </summary>
    public string[] LeadingTokenPrefixesToTrim { get; init; } = [];
    /// <summary>
    /// Gets the tokens that should multiply the current group.
    /// </summary>
    public string[] MultiplierTokens { get; init; } = [];
    /// <summary>
    /// Gets the suffixes that should be stripped from token candidates before lookup.
    /// </summary>
    public string[] TokenSuffixesToStrip { get; init; } = [];
    /// <summary>
    /// Gets the suffixes accepted by ordinal abbreviations.
    /// </summary>
    public string[] OrdinalAbbreviationSuffixes { get; init; } = [];
    /// <summary>
    /// Gets the suffix tokens that can form teen compounds with a leading unit token.
    /// </summary>
    public string[] TeenSuffixTokens { get; init; } = [];
    /// <summary>
    /// Gets the suffix tokens that can form hundred compounds with a leading unit token.
    /// </summary>
    public string[] HundredSuffixTokens { get; init; } = [];
    /// <summary>
    /// Gets a value indicating whether a terminal ordinal token may end the phrase.
    /// </summary>
    public bool AllowTerminalOrdinalToken { get; init; }
    /// <summary>
    /// Gets a value indicating whether the numeric value 100 should multiply the current group.
    /// </summary>
    public bool UseHundredMultiplier { get; init; }
    /// <summary>
    /// Gets a value indicating whether invariant integer input is accepted directly.
    /// </summary>
    public bool AllowInvariantIntegerInput { get; init; }
    /// <summary>
    /// Gets the base value used when a unit token forms a teen compound.
    /// </summary>
    public long TeenBaseValue { get; init; } = 10;
    /// <summary>
    /// Gets the multiplier used when a unit token forms a hundred compound.
    /// </summary>
    public long HundredSuffixValue { get; init; } = 100;
    /// <summary>
    /// Gets the minimum unit-token value accepted by lookahead compounds.
    /// </summary>
    public long UnitTokenMinValue { get; init; } = 1;
    /// <summary>
    /// Gets the maximum unit-token value accepted by lookahead compounds.
    /// </summary>
    public long UnitTokenMaxValue { get; init; } = 9;
    /// <summary>
    /// Gets the lower bound used when recognizing hundred suffix compounds.
    /// The default sentinel disables the hundred-suffix path until a locale explicitly configures
    /// both bounds to a real range.
    /// </summary>
    public long HundredSuffixMinValue { get; init; } = long.MaxValue;
    /// <summary>
    /// Gets the upper bound used when recognizing hundred suffix compounds.
    /// The default sentinel disables the hundred-suffix path until a locale explicitly configures
    /// both bounds to a real range.
    /// </summary>
    public long HundredSuffixMaxValue { get; init; } = long.MinValue;
    /// <summary>
    /// Gets the value at or above which tokens are treated as large scales.
    /// </summary>
    public long ScaleThreshold { get; init; } = 1000;
}

/// <summary>
/// Describes how a token-map locale should be normalized before parsing.
/// </summary>
internal enum TokenMapNormalizationProfile
{
    /// <summary>
    /// Collapses repeated whitespace without changing case or punctuation.
    /// </summary>
    CollapseWhitespace,
    /// <summary>
    /// Lowercases text and removes periods.
    /// </summary>
    LowercaseRemovePeriods,
    /// <summary>
    /// Lowercases text and turns periods into spaces.
    /// </summary>
    LowercaseReplacePeriodsWithSpaces,
    /// <summary>
    /// Lowercases text, removes periods, and strips diacritics.
    /// </summary>
    LowercaseRemovePeriodsAndDiacritics,
    /// <summary>
    /// Converts punctuation to spaces and strips diacritics.
    /// </summary>
    PunctuationToSpacesRemoveDiacritics,
    /// <summary>
    /// Applies Persian-specific normalization rules.
    /// </summary>
    Persian
}

/// <summary>
/// Normalizes token-map input before parsing.
/// </summary>
static class TokenMapWordsToNumberNormalizer
{
    const char ZeroWidthNonJoiner = (char)0x200C;

    /// <summary>
    /// Removes a minus sign written directly before a digit, which normalization would drop as a hyphen.
    /// </summary>
    /// <param name="words">The text to read; the minus sign is removed when present.</param>
    /// <returns><c>true</c> if a minus sign was removed; otherwise, <c>false</c>.</returns>
    public static bool TryRemoveMinusSign(ref string words)
    {
        var source = words.AsSpan().TrimStart();
        if (source.Length < 2 || source[0] != '-' || source[1] is < '0' or > '9')
        {
            return false;
        }

        words = source[1..].ToString();
        return true;
    }

    /// <summary>
    /// Normalizes a number phrase using the supplied profile.
    /// </summary>
    /// <param name="words">The text to normalize.</param>
    /// <param name="profile">The normalization profile to apply.</param>
    /// <returns>The normalized text.</returns>
    public static string Normalize(string words, TokenMapNormalizationProfile profile)
    {
        // Fast-path normalizers only allocate when the input actually needs rewriting. Profiles that
        // require broader punctuation or diacritic handling fall back to the character-by-character
        // builder below.
        return profile switch
        {
            TokenMapNormalizationProfile.CollapseWhitespace => NormalizeCollapseWhitespace(words),
            TokenMapNormalizationProfile.LowercaseRemovePeriods => NormalizeLowercaseRemovePeriods(words),
            TokenMapNormalizationProfile.LowercaseReplacePeriodsWithSpaces => NormalizeLowercaseReplacePeriodsWithSpaces(words),
            TokenMapNormalizationProfile.LowercaseRemovePeriodsAndDiacritics => NormalizeWithBuilder(RemoveDiacritics(words), profile),
            TokenMapNormalizationProfile.PunctuationToSpacesRemoveDiacritics => NormalizeWithBuilder(RemoveDiacritics(words), profile),
            TokenMapNormalizationProfile.Persian => NormalizeWithBuilder(NormalizePersian(words), profile),
            _ => throw new ArgumentOutOfRangeException(nameof(profile), profile, null)
        };
    }

    /// <summary>
    /// Collapses repeated whitespace without changing punctuation or case.
    /// </summary>
    static string NormalizeCollapseWhitespace(string words)
    {
        var source = words.AsSpan().Trim();
        if (source.IsEmpty)
        {
            return string.Empty;
        }

        // Scan first so already-normalized text can return a trimmed slice without building a new
        // string.
        var previousWasSpace = false;
        foreach (var current in source)
        {
            if (char.IsWhiteSpace(current))
            {
                if (previousWasSpace)
                {
                    return NormalizeWithBuilder(words, TokenMapNormalizationProfile.CollapseWhitespace);
                }

                previousWasSpace = true;
                continue;
            }

            previousWasSpace = false;
        }

        return source.Length == words.Length ? words : source.ToString();
    }

    /// <summary>
    /// Lowercases text while removing punctuation that should not affect token lookup.
    /// </summary>
    static string NormalizeLowercaseRemovePeriods(string words)
    {
        var source = words.AsSpan().Trim();
        if (source.IsEmpty)
        {
            return string.Empty;
        }

        // This profile stays allocation-free when the input is already lowercase and only trimmed
        // whitespace needs to be preserved.
        var needsNormalization = false;
        var sawHyphen = false;
        var needsBuilderNormalization = false;
        var previousWasSpace = false;

        foreach (var current in source)
        {
            if (current is ',' or '.')
            {
                needsNormalization = true;
                needsBuilderNormalization = true;
                break;
            }

            if (current == '-')
            {
                needsNormalization = true;
                sawHyphen = true;
                previousWasSpace = false;
                continue;
            }

            if (char.IsWhiteSpace(current))
            {
                if (current != ' ' || previousWasSpace)
                {
                    needsNormalization = true;
                    needsBuilderNormalization = true;
                    break;
                }

                previousWasSpace = true;
                continue;
            }

            if (char.IsUpper(current))
            {
                needsNormalization = true;
                needsBuilderNormalization = true;
                break;
            }

            previousWasSpace = false;
        }

        if (!needsNormalization)
        {
            return source.Length == words.Length ? words : source.ToString();
        }

        if (sawHyphen && !needsBuilderNormalization && CanReplaceHyphensWithSpaces(source))
        {
            return source.Length == words.Length
                ? words.Replace('-', ' ')
                : source.ToString().Replace('-', ' ');
        }

        return NormalizeWithBuilder(words, TokenMapNormalizationProfile.LowercaseRemovePeriods);
    }

    static bool CanReplaceHyphensWithSpaces(ReadOnlySpan<char> source)
    {
        for (var i = 0; i < source.Length; i++)
        {
            if (source[i] != '-')
            {
                continue;
            }

            if (i == 0 ||
                i == source.Length - 1 ||
                source[i - 1] == '-' ||
                source[i + 1] == '-' ||
                source[i - 1] == ' ' ||
                source[i + 1] == ' ')
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>
    /// Lowercases text while treating some punctuation as token separators.
    /// </summary>
    static string NormalizeLowercaseReplacePeriodsWithSpaces(string words)
    {
        var source = words.AsSpan().Trim();
        if (source.IsEmpty)
        {
            return string.Empty;
        }

        // Some locales treat periods and hyphens as explicit token separators, so the fast path is
        // intentionally narrower than the builder path below.
        var needsNormalization = false;
        var previousWasSpace = false;

        foreach (var current in source)
        {
            if (current == ',')
            {
                needsNormalization = true;
                break;
            }

            if (current is '.' or '-')
            {
                needsNormalization = true;
                break;
            }

            if (char.IsWhiteSpace(current))
            {
                if (current != ' ' || previousWasSpace)
                {
                    needsNormalization = true;
                    break;
                }

                previousWasSpace = true;
                continue;
            }

            if (char.IsUpper(current))
            {
                needsNormalization = true;
                break;
            }

            previousWasSpace = false;
        }

        if (!needsNormalization)
        {
            return source.Length == words.Length ? words : source.ToString();
        }

        return NormalizeWithBuilder(words, TokenMapNormalizationProfile.LowercaseReplacePeriodsWithSpaces);
    }

    /// <summary>
    /// Applies the selected normalization profile character by character.
    /// </summary>
    static string NormalizeWithBuilder(string words, TokenMapNormalizationProfile profile)
    {
        var source = words.AsSpan().Trim();
        if (source.IsEmpty)
        {
            return string.Empty;
        }

        // The builder path is the canonical normalizer for profiles that need punctuation folding,
        // diacritic stripping, or culture-specific replacements in one pass.
        var builder = new StringBuilder(source.Length);
        var previousWasSpace = false;

        foreach (var sourceChar in source)
        {
            var current = sourceChar;
            switch (profile)
            {
                case TokenMapNormalizationProfile.CollapseWhitespace:
                    break;
                case TokenMapNormalizationProfile.LowercaseRemovePeriods:
                    if (current == ',' || current == '.')
                    {
                        continue;
                    }

                    if (current == '-')
                    {
                        current = ' ';
                    }

                    current = char.ToLowerInvariant(current);
                    break;
                case TokenMapNormalizationProfile.LowercaseReplacePeriodsWithSpaces:
                    if (current == ',')
                    {
                        continue;
                    }

                    if (current is '.' or '-')
                    {
                        current = ' ';
                    }

                    current = char.ToLowerInvariant(current);
                    break;
                case TokenMapNormalizationProfile.LowercaseRemovePeriodsAndDiacritics:
                    if (current == ',' || current == '.')
                    {
                        continue;
                    }

                    if (current == '-')
                    {
                        current = ' ';
                    }

                    current = char.ToLowerInvariant(current);
                    break;
                case TokenMapNormalizationProfile.PunctuationToSpacesRemoveDiacritics:
                    switch (current)
                    {
                        case ',':
                        case '.':
                        case ':':
                        case ';':
                        case '"':
                        case '\'':
                        case '״':
                        case '׳':
                        case '-':
                        case '־':
                        case '/':
                        case '\\':
                        case '(':
                        case ')':
                        case '[':
                        case ']':
                        case '{':
                        case '}':
                            current = ' ';
                            break;
                    }
                    break;
                case TokenMapNormalizationProfile.Persian:
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(profile), profile, null);
            }

            if (char.IsWhiteSpace(current))
            {
                if (previousWasSpace || builder.Length == 0)
                {
                    continue;
                }

                builder.Append(' ');
                previousWasSpace = true;
                continue;
            }

            builder.Append(current);
            previousWasSpace = false;
        }

        if (previousWasSpace)
        {
            builder.Length--;
        }

        return builder.ToString();
    }

    /// <summary>
    /// Applies the Persian-specific normalization rules.
    /// </summary>
    static string NormalizePersian(string words) =>
        words.Replace(",", string.Empty)
             .Replace(".", string.Empty)
             .Replace("،", string.Empty)
             .Replace(ZeroWidthNonJoiner.ToString(), " ")
             .Replace('ي', 'ی')
             .Replace('ك', 'ک');

    /// <summary>
    /// Removes non-spacing marks from the supplied text.
    /// </summary>
    /// <param name="text">The text to normalize.</param>
    /// <returns>The input text without combining marks.</returns>
    internal static string RemoveDiacritics(string text)
    {
        var normalized = text.Normalize(NormalizationForm.FormD);
        var builder = new StringBuilder(text.Length);

        foreach (var character in normalized)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(character) != UnicodeCategory.NonSpacingMark)
            {
                builder.Append(character);
            }
        }

        return builder.ToString().Normalize(NormalizationForm.FormC);
    }
}