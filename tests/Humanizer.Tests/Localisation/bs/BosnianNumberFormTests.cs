namespace Humanizer.Tests.Localisation.bs;

[UseCulture("bs")]
public class BosnianNumberFormTests
{
    [Theory]
    [InlineData(21, TimeUnit.Millisecond, "21 milisekunda")]
    [InlineData(21, TimeUnit.Second, "21 sekunda")]
    [InlineData(21, TimeUnit.Minute, "21 minuta")]
    [InlineData(21, TimeUnit.Hour, "21 sat")]
    [InlineData(21, TimeUnit.Day, "21 dan")]
    [InlineData(21, TimeUnit.Week, "21 sedmica")]
    [InlineData(21, TimeUnit.Month, "21 mjesec")]
    [InlineData(21, TimeUnit.Year, "21 godina")]
    [InlineData(2, TimeUnit.Day, "2 dana")]
    [InlineData(11, TimeUnit.Minute, "11 minuta")]
    [InlineData(22, TimeUnit.Minute, "22 minute")]
    [InlineData(101, TimeUnit.Year, "101 godina")]
    [InlineData(111, TimeUnit.Year, "111 godina")]
    public void TimeSpanUsesTheFormThatMatchesTheNumber(int count, TimeUnit unit, string expected) =>
        Assert.Equal(expected, Configurator.Formatters.ResolveForCulture(new("bs")).TimeSpanHumanize(unit, count));

    [Theory]
    [InlineData(21, TimeUnit.Millisecond, Tense.Future, "za 21 milisekundu")]
    [InlineData(21, TimeUnit.Second, Tense.Future, "za 21 sekundu")]
    [InlineData(21, TimeUnit.Minute, Tense.Future, "za 21 minutu")]
    [InlineData(21, TimeUnit.Hour, Tense.Future, "za 21 sat")]
    [InlineData(21, TimeUnit.Day, Tense.Future, "za 21 dan")]
    [InlineData(21, TimeUnit.Week, Tense.Future, "za 21 sedmicu")]
    [InlineData(21, TimeUnit.Month, Tense.Future, "za 21 mjesec")]
    [InlineData(21, TimeUnit.Year, Tense.Future, "za 21 godinu")]
    [InlineData(21, TimeUnit.Millisecond, Tense.Past, "prije 21 milisekundu")]
    [InlineData(21, TimeUnit.Second, Tense.Past, "prije 21 sekundu")]
    [InlineData(21, TimeUnit.Minute, Tense.Past, "prije 21 minutu")]
    [InlineData(21, TimeUnit.Hour, Tense.Past, "prije 21 sat")]
    [InlineData(21, TimeUnit.Day, Tense.Past, "prije 21 dan")]
    [InlineData(21, TimeUnit.Week, Tense.Past, "prije 21 sedmicu")]
    [InlineData(21, TimeUnit.Month, Tense.Past, "prije 21 mjesec")]
    [InlineData(21, TimeUnit.Year, Tense.Past, "prije 21 godinu")]
    [InlineData(3, TimeUnit.Day, Tense.Future, "za 3 dana")]
    [InlineData(3, TimeUnit.Day, Tense.Past, "prije 3 dana")]
    [InlineData(2, TimeUnit.Week, Tense.Past, "prije 2 sedmice")]
    public void DateUsesTheFormThatMatchesTheNumber(int count, TimeUnit unit, Tense tense, string expected) =>
        Assert.Equal(expected, Configurator.Formatters.ResolveForCulture(new("bs")).DateHumanize(unit, tense, count));
}