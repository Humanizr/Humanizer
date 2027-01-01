using System.ComponentModel.DataAnnotations;

namespace Humanizer;

static class EnumCache<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicFields)] T>
    where T : struct, Enum
{
    [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicFields)]
    static readonly Type TypeOfT = typeof(T);
    static readonly T Zero = (T)Convert.ChangeType(Enum.ToObject(TypeOfT, 0), TypeOfT);
    static readonly T[] Values = Enum.GetValues<T>().Distinct().ToArray();
    static readonly bool IsBitFieldEnum = TypeOfT.IsDefined(typeof(FlagsAttribute), false);

    // Metadata can be localized and the casing of member names depends on the culture.
    static readonly CultureCache<(
        FrozenDictionary<T, (string Text, bool IsMetadata)> Humanized,
        FrozenDictionary<string, T> Dehumanized)> DefaultText = new(CreateDefaultText);

    static readonly CultureCache<FrozenDictionary<T, (string EnumName, DisplayAttribute? Display)>> ExplicitSources = new(CreateExplicitSources);

    static (FrozenDictionary<T, (string Text, bool IsMetadata)> Humanized, FrozenDictionary<string, T> Dehumanized) CreateDefaultText()
    {
        var valuesArray = Enum.GetValues<T>();
        var namesArray = Enum.GetNames<T>();
        var count = valuesArray.Length;
        var humanized = new Dictionary<T, (string Text, bool IsMetadata)>(count);
        var dehumanized = new Dictionary<string, T>(count * 6, StringComparer.OrdinalIgnoreCase);
        for (var i = 0; i < namesArray.Length; i++)
        {
            AddAliases(dehumanized, namesArray[i], valuesArray[i]);
        }

        foreach (var value in valuesArray)
        {
            var description = GetDescription(value);
            humanized[value] = description;
            dehumanized[description.Text] = value;
        }

        return (humanized.ToFrozenDictionary(), dehumanized.ToFrozenDictionary(StringComparer.OrdinalIgnoreCase));
    }

    static FrozenDictionary<T, (string EnumName, DisplayAttribute? Display)> CreateExplicitSources() =>
        Values.ToFrozenDictionary(value => value, GetSources);

    static void AddAliases(Dictionary<string, T> dehumanized, string caseName, T value)
    {
        var member = TypeOfT.GetField(caseName)!;
        dehumanized[caseName] = value;
        dehumanized[caseName.Humanize()] = value;

        var displayAttribute = member.GetCustomAttribute<DisplayAttribute>();
        if (displayAttribute != null)
        {
            AddAlias(displayAttribute.GetName());
            AddAlias(displayAttribute.GetDescription());
            AddAlias(displayAttribute.GetShortName());
        }

        void AddAlias(string? alias)
        {
            if (alias != null)
            {
                dehumanized[alias] = value;
            }
        }
    }

    public static (T Zero, T[] Values) GetInfo() =>
        (Zero, Values);

    public static (string Text, bool IsMetadata) GetHumanized(T input, EnumHumanizeSource source)
    {
        if (source == EnumHumanizeSource.Default)
        {
            return DefaultText.Value.Humanized.TryGetValue(input, out var text) ? text : (input.ToString(), false);
        }

        if (!ExplicitSources.Value.TryGetValue(input, out var sources))
        {
            return (input.ToString(), false);
        }

        var (enumName, display) = sources;
        var metadata = source switch
        {
            EnumHumanizeSource.EnumName => null,
            EnumHumanizeSource.DisplayName => display?.GetName(),
            EnumHumanizeSource.DisplayDescription => display?.GetDescription(),
            EnumHumanizeSource.DisplayShortName => display?.GetShortName(),
            _ => throw new ArgumentOutOfRangeException(nameof(source))
        };

        return metadata is null ? (enumName, false) : (metadata, true);
    }

    public static FrozenDictionary<string, T> GetDehumanized() =>
        DefaultText.Value.Dehumanized;

    public static bool TreatAsFlags(T input) =>
        IsBitFieldEnum && !Enum.IsDefined(input);

    static (string Text, bool IsMetadata) GetDescription(T input)
    {
        var caseName = Enum.GetName(input)!;
        var member = TypeOfT.GetField(caseName)!;

        if (TryGetDescription(member, out var description))
        {
            return (description, true);
        }

        return (caseName.Humanize(), false);
    }

    static (string EnumName, DisplayAttribute? Display) GetSources(T input)
    {
        var caseName = Enum.GetName(input)!;
        var member = TypeOfT.GetField(caseName)!;
        return (caseName.Humanize(), member.GetCustomAttribute<DisplayAttribute>());
    }

    [UnconditionalSuppressMessage("Trimming", "IL2072", Justification = "Reflection over attribute properties is intentional and documented.")]
    static bool TryGetDescription(MemberInfo member, [NotNullWhen(true)] out string? description)
    {
        var displayAttribute = member.GetCustomAttribute<DisplayAttribute>();
        if (displayAttribute != null)
        {
            description = displayAttribute.GetDescription() ?? displayAttribute.GetName();

            return description != null;
        }

        foreach (var attr in member.GetCustomAttributes())
        {
#pragma warning disable IL2072 // Target parameter argument does not satisfy 'DynamicallyAccessedMembersAttribute' in call to target method. The return value of the source method does not have matching annotations.
            var attrType = attr.GetType();
            foreach (var property in attrType.GetRuntimeProperties())
#pragma warning restore IL2072
            {
                if (property.PropertyType == typeof(string) &&
                    Configurator.EnumDescriptionPropertyLocator(property))
                {
                    description = (string)property.GetValue(attr, null)!;
                    return true;
                }
            }
        }

        description = null;
        return false;
    }
}