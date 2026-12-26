namespace Humanizer;

/// <summary>
/// Truncate a string to a fixed length while preserving whole words.
/// If the truncation point falls in the middle of a word,
/// that word is dropped entirely and the delimiter is attached.
/// For left-truncation, if no complete word fits in the allowed space,
/// only the delimiter is returned.
/// </summary>
class DynamicLengthAndPreserveWordsTruncator : ITruncator
{
    [return: NotNullIfNotNull(nameof(value))]
    public string? Truncate(string? value, int length, string? truncationString, TruncateFrom truncateFrom = TruncateFrom.Right)
    {
        if (value == null)
        {
            return null;
        }

        if (value.Length == 0)
        {
            return value;
        }

        // For this scenario we expect a single-character delimiter.
        // If truncation string is null, treat it as empty.
        truncationString ??= string.Empty;

        // If the whole string fits, return it.
        if (value.Length <= length)
        {
            return value;
        }

        // If the delimiter itself is longer than the allowed length, fall back to a basic substring.
        if (truncationString.Length > length)
        {
            return truncateFrom == TruncateFrom.Right
                ? value[..length]
                : value[^length..];
        }

        return truncateFrom == TruncateFrom.Right
            ? TruncateFromRight(value, length, truncationString)
            : TruncateFromLeft(value, length, truncationString);
    }

    static string TruncateFromLeft(string value, int length, string truncationString)
    {
        // For left truncation, the final output is: delimiter + substring.
        // Determine how many characters (after the delimiter) are allowed.
        var allowedContentLength = length - truncationString.Length;
        if (allowedContentLength <= 0)
        {
            return truncationString;
        }

        // Start at the earliest suffix that fits and skip any partial word.
        var start = value.Length - allowedContentLength;
        while (start < value.Length && !char.IsWhiteSpace(value[start - 1]))
        {
            start++;
        }

        return StringHumanizeExtensions.Concat(truncationString.AsSpan(), value.AsSpan(start).TrimStart());
    }

    static string TruncateFromRight(string value, int length, string truncationString)
    {
        var effectiveLength = length - truncationString.Length;
        if (effectiveLength <= 0)
        {
            return truncationString;
        }
        // If the cutoff falls in the middle of a word, backtrack to the last word boundary.
        if (effectiveLength < value.Length && !char.IsWhiteSpace(value[effectiveLength]))
        {
            var lastSpace = LastIndexOfWhiteSpace(value, effectiveLength);
            if (lastSpace > 0)
            {
                effectiveLength = lastSpace;
            }
            else
            {
                return truncationString;
            }
        }
        var prefix = value[..effectiveLength].TrimEnd();
        if (prefix.Length == 0)
        {
            return truncationString;
        }

        return prefix + truncationString;
    }

    // Any whitespace is a word boundary, as in TruncateFromLeft.
    static int LastIndexOfWhiteSpace(string value, int startIndex)
    {
        for (var i = startIndex; i >= 0; i--)
        {
            if (char.IsWhiteSpace(value[i]))
            {
                return i;
            }
        }

        return -1;
    }
}