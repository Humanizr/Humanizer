namespace Humanizer;

/// <summary>
/// Caches one value for each pair of current culture and current UI culture.
/// </summary>
sealed class CultureCache<TValue>(Func<TValue> create)
{
    readonly ConcurrentDictionary<(string Culture, string UICulture), Entry> entries = new();

    // The cultures rarely change between calls, so the last entry avoids most dictionary lookups.
    Entry? lastEntry;

    public TValue Value
    {
        get
        {
            var culture = CultureInfo.CurrentCulture.Name;
            var uiCulture = CultureInfo.CurrentUICulture.Name;
            var entry = lastEntry;
            if (entry is null || entry.Culture != culture || entry.UICulture != uiCulture)
            {
                entry = entries.GetOrAdd((culture, uiCulture), key => new(key.Culture, key.UICulture, create()));
                lastEntry = entry;
            }

            return entry.Value;
        }
    }

    sealed record Entry(string Culture, string UICulture, TValue Value);
}