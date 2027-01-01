[UseCulture("en-US")]
public class ToQuantityTests
{
    [Theory]
    [InlineData("bonus", 1, "1 bonus")]
    [InlineData("bonus", 2, "2 bonuses")]
    [InlineData("gases", 1, "1 gas")]
    [InlineData("taxis", 1, "1 taxi")]
    [InlineData("taxis", 2, "2 taxis")]
    [InlineData("phobias", 1, "1 phobia")]
    [InlineData("phobias", 2, "2 phobias")]
    public void ToQuantityKeepsTheFinalSOfSingularNouns(string word, int quantity, string expected) =>
        Assert.Equal(expected, word.ToQuantity(quantity));

    [Theory]
    [InlineData("case", 0, "0 cases")]
    [InlineData("case", 1, "1 case")]
    [InlineData("case", -1, "-1 case")]
    [InlineData("case", 5, "5 cases")]
    [InlineData("case", -5, "-5 cases")]
    [InlineData("man", 0, "0 men")]
    [InlineData("man", 1, "1 man")]
    [InlineData("man", -1, "-1 man")]
    [InlineData("man", 2, "2 men")]
    [InlineData("man", -2, "-2 men")]
    [InlineData("men", 2, "2 men")]
    [InlineData("men", -2, "-2 men")]
    [InlineData("process", 2, "2 processes")]
    [InlineData("process", -2, "-2 processes")]
    [InlineData("process", 1, "1 process")]
    [InlineData("process", -1, "-1 process")]
    [InlineData("processes", 2, "2 processes")]
    [InlineData("processes", -2, "-2 processes")]
    [InlineData("processes", 1, "1 process")]
    [InlineData("processes", -1, "-1 process")]
    [InlineData("slice", 1, "1 slice")]
    [InlineData("slice", -1, "-1 slice")]
    [InlineData("slice", 2, "2 slices")]
    [InlineData("slice", -2, "-2 slices")]
    [InlineData("slices", 1, "1 slice")]
    [InlineData("slices", -1, "-1 slice")]
    [InlineData("slices", 2, "2 slices")]
    [InlineData("slices", -2, "-2 slices")]
    [InlineData("meter per second", 2, "2 meters per second")]
    [InlineData("meters per second", 1, "1 meter per second")]
    public void ToQuantity(string word, int quantity, string expected) =>
        Assert.Equal(expected, word.ToQuantity(quantity));

    [Theory]
    [InlineData("case", 0, "cases")]
    [InlineData("case", 1, "case")]
    [InlineData("case", -1, "case")]
    [InlineData("case", 5, "cases")]
    [InlineData("case", -5, "cases")]
    [InlineData("man", 0, "men")]
    [InlineData("man", 1, "man")]
    [InlineData("man", -1, "man")]
    [InlineData("man", 2, "men")]
    [InlineData("man", -2, "men")]
    [InlineData("men", 2, "men")]
    [InlineData("men", -2, "men")]
    [InlineData("process", 2, "processes")]
    [InlineData("process", -2, "processes")]
    [InlineData("process", 1, "process")]
    [InlineData("process", -1, "process")]
    [InlineData("processes", 2, "processes")]
    [InlineData("processes", -2, "processes")]
    [InlineData("processes", 1, "process")]
    [InlineData("processes", -1, "process")]
    public void ToQuantityWithNoQuantity(string word, int quantity, string expected) =>
        Assert.Equal(expected, word.ToQuantity(quantity, ShowQuantityAs.None));

    [Theory]
    [InlineData("case", 0, "0 cases")]
    [InlineData("case", 1, "1 case")]
    [InlineData("case", -1, "-1 case")]
    [InlineData("case", 5, "5 cases")]
    [InlineData("case", -5, "-5 cases")]
    [InlineData("man", 0, "0 men")]
    [InlineData("man", 1, "1 man")]
    [InlineData("man", -1, "-1 man")]
    [InlineData("man", 2, "2 men")]
    [InlineData("man", -2, "-2 men")]
    [InlineData("men", 2, "2 men")]
    [InlineData("men", -2, "-2 men")]
    [InlineData("process", 2, "2 processes")]
    [InlineData("process", -2, "-2 processes")]
    [InlineData("process", 1, "1 process")]
    [InlineData("process", -1, "-1 process")]
    [InlineData("processes", 2, "2 processes")]
    [InlineData("processes", -2, "-2 processes")]
    [InlineData("processes", 1, "1 process")]
    [InlineData("processes", -1, "-1 process")]
    public void ToQuantityNumeric(string word, int quantity, string expected) =>
        Assert.Equal(expected, word.ToQuantity(quantity));

    [Fact]
    public void ToQuantityPublicApiIncludesIntOverloads()
    {
        var hasCountOverload = false;
        var hasFormatOverload = false;

        foreach (var method in typeof(ToQuantityExtensions).GetMethods(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static))
        {
            if (method.Name != "ToQuantity")
            {
                continue;
            }

            var parameters = method.GetParameters();

            if (parameters.Length == 3 &&
                parameters[0].ParameterType == typeof(string) &&
                parameters[1].ParameterType == typeof(int) &&
                parameters[2].ParameterType == typeof(ShowQuantityAs))
            {
                hasCountOverload = true;
            }

            if (parameters.Length == 4 &&
                parameters[0].ParameterType == typeof(string) &&
                parameters[1].ParameterType == typeof(int) &&
                parameters[2].ParameterType == typeof(string) &&
                parameters[3].ParameterType == typeof(IFormatProvider))
            {
                hasFormatOverload = true;
            }
        }

        Assert.True(hasCountOverload);
        Assert.True(hasFormatOverload);
    }

    [Theory]
    [InlineData("hour", -1, "-1 hour")]
    [InlineData("hour", -0.5, "-0.5 hours")]
    [InlineData("hour", -22.4, "-22.4 hours")]
    [InlineData("hour", 1, "1 hour")]
    [InlineData("hour", 0.5, "0.5 hours")]
    [InlineData("hour", 22.4, "22.4 hours")]
    [InlineData("meter per second", 2.5, "2.5 meters per second")]
    [InlineData("hour", double.NaN, "NaN hours")]
    public void ToDoubleQuantityNumeric(string word, double quantity, string expected) =>
        // ReSharper disable once RedundantArgumentDefaultValue
        Assert.Equal(expected, word.ToQuantity(quantity));

    [Theory]
    [InlineData(1.2, "0", "1 case")]
    [InlineData(0.96, "F0", "1 case")]
    [InlineData(-1.2, "0", "-1 case")]
    [InlineData(1.004, "0.00", "1.00 case")]
    [InlineData(1.0, "0.00", "1.00 case")]
    [InlineData(1.2, "0.0", "1.2 cases")]
    [InlineData(0.4, "0", "0 cases")]
    [InlineData(1.6, "0", "2 cases")]
    [InlineData(0.01, "P0", "1 % cases")]
    [InlineData(0.0, "0,", "0 cases")]
    [InlineData(1.2, "0,", "0 cases")]
    public void ToDoubleQuantityAgreesWithTheDisplayedNumber(double quantity, string format, string expected) =>
        Assert.Equal(expected, "case".ToQuantity(quantity, format, CultureInfo.InvariantCulture));

    [Fact]
    public void ToDoubleQuantityKeepsADisplayedNegativeZeroPlural() =>
        Assert.EndsWith("0 cases", "case".ToQuantity(-1.2, "0,", CultureInfo.InvariantCulture));

    [Theory]
    [InlineData("case", 0, "zero cases")]
    [InlineData("case", 1, "one case")]
    [InlineData("case", -1, "minus one case")]
    [InlineData("case", 5, "five cases")]
    [InlineData("case", -5, "minus five cases")]
    [InlineData("man", 0, "zero men")]
    [InlineData("man", 1, "one man")]
    [InlineData("man", -1, "minus one man")]
    [InlineData("man", 2, "two men")]
    [InlineData("man", -2, "minus two men")]
    [InlineData("men", 2, "two men")]
    [InlineData("men", -2, "minus two men")]
    [InlineData("process", 2, "two processes")]
    [InlineData("process", -2, "minus two processes")]
    [InlineData("process", 1, "one process")]
    [InlineData("process", -1, "minus one process")]
    [InlineData("processes", 2, "two processes")]
    [InlineData("processes", -2, "minus two processes")]
    [InlineData("processes", 1200, "one thousand two hundred processes")]
    [InlineData("processes", -1200, "minus one thousand two hundred processes")]
    [InlineData("processes", 1, "one process")]
    [InlineData("processes", -1, "minus one process")]
    public void ToQuantityWords(string word, int quantity, string expected) =>
        Assert.Equal(expected, word.ToQuantity(quantity, ShowQuantityAs.Words));

    [Theory]
    [InlineData("case", 0, null, "0 cases")]
    [InlineData("case", 1, null, "1 case")]
    [InlineData("case", -1, null, "-1 case")]
    [InlineData("case", 2, null, "2 cases")]
    [InlineData("case", -2, null, "-2 cases")]
    [InlineData("case", 1, "N0", "1 case")]
    [InlineData("case", -1, "N0", "-1 case")]
    [InlineData("case", 2, "N0", "2 cases")]
    [InlineData("case", -2, "N0", "-2 cases")]
    [InlineData("case", 123456, "N0", "123,456 cases")]
    [InlineData("case", -123456, "N0", "-123,456 cases")]
    [InlineData("case", 123456, "N2", "123,456.00 cases")]
    [InlineData("case", -123456, "N2", "-123,456.00 cases")]
    [InlineData("dollar", 0, "C0", "$0 dollars")]
    [InlineData("dollar", 1, "C0", "$1 dollar")]
    [InlineData("dollar", 2, "C0", "$2 dollars")]
    [InlineData("dollar", 2, "C2", "$2.00 dollars")]
    public void ToQuantityWordsWithCurrentCultureFormatting(string word, int quantity, string? format, string expected) =>
        Assert.Equal(expected, word.ToQuantity(quantity, format));

    [Theory]
    [InlineData("case", 0, "N0", "it-IT", "0 cases")]
    [InlineData("case", 1, "N0", "it-IT", "1 case")]
    [InlineData("case", -1, "N0", "it-IT", "-1 case")]
    [InlineData("case", 2, "N0", "it-IT", "2 cases")]
    [InlineData("case", -2, "N0", "it-IT", "-2 cases")]
    [InlineData("case", 1234567, "N0", "it-IT", "1.234.567 cases")]
    [InlineData("case", -1234567, "N0", "it-IT", "-1.234.567 cases")]
    [InlineData("case", 1234567, "N2", "it-IT", "1.234.567,00 cases")]
    [InlineData("case", -1234567, "N2", "it-IT", "-1.234.567,00 cases")]
    [InlineData("euro", 0, "C0", "es-ES", "0 € euros")]
    [InlineData("euro", 1, "C0", "es-ES", "1 € euro")]
    [InlineData("euro", -1, "C0", "es-ES", "-1 € euro")]
    [InlineData("euro", 2, "C0", "es-ES", "2 € euros")]
    [InlineData("euro", -2, "C0", "es-ES", "-2 € euros")]
    [InlineData("euro", 2, "C2", "es-ES", "2,00 € euros")]
    [InlineData("euro", -2, "C2", "es-ES", "-2,00 € euros")]
    public void ToQuantityWordsWithCustomCultureFormatting(string word, int quantity, string format, string cultureCode, string expected)
    {
        var culture = new CultureInfo(cultureCode);

        Assert.Equal(expected, word.ToQuantity(quantity, format, culture), GetStringComparer(culture));
    }

    internal static StringComparer GetStringComparer(CultureInfo culture) =>
        StringComparer.Create(culture, false);

    [Theory]
    [InlineData("quota", 1, "1 quota")]
    [InlineData("quota", 2, "2 quotas")]
    [InlineData("quotas", 1, "1 quota")]
    public void ToQuantityKeepsSingularNounsEndingInA(string word, int quantity, string expected) =>
        Assert.Equal(expected, word.ToQuantity(quantity));
}