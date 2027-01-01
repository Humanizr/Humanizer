namespace Humanizer.Tests.Localisation.@is;

[UseCulture("is")]
public class IcelandicNumberFormTests
{
    [Theory]
    [InlineData(21, TimeUnit.Day, Tense.Past, "fyrir 21 degi")]
    [InlineData(21, TimeUnit.Week, Tense.Future, "eftir 21 viku")]
    [InlineData(11, TimeUnit.Day, Tense.Past, "fyrir 11 dögum")]
    public void DateUsesTheFormThatMatchesTheNumber(int count, TimeUnit unit, Tense tense, string expected) =>
        Assert.Equal(expected, Configurator.Formatters.ResolveForCulture(new("is")).DateHumanize(unit, tense, count));

    [Theory]
    [InlineData(2, TimeUnit.Day, "2 dagar")]
    [InlineData(11, TimeUnit.Day, "11 dagar")]
    [InlineData(21, TimeUnit.Minute, "21 mínúta")]
    [InlineData(21, TimeUnit.Day, "21 dagur")]
    [InlineData(21, TimeUnit.Month, "21 mánuður")]
    [InlineData(21, TimeUnit.Year, "21 ár")]
    [InlineData(101, TimeUnit.Day, "101 dagur")]
    [InlineData(111, TimeUnit.Day, "111 dagar")]
    public void DurationUsesTheFormThatMatchesTheNumber(int count, TimeUnit unit, string expected) =>
        Assert.Equal(expected, Configurator.Formatters.ResolveForCulture(new("is")).TimeSpanHumanize(unit, count));
}