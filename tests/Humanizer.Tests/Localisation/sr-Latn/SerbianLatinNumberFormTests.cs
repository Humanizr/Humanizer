namespace Humanizer.Tests.Localisation.srLatn;

[UseCulture("sr-Latn")]
public class SerbianLatinNumberFormTests
{
    [Theory]
    [InlineData(21, TimeUnit.Millisecond, "21 milisekunda")]
    [InlineData(21, TimeUnit.Second, "21 sekunda")]
    [InlineData(21, TimeUnit.Minute, "21 minut")]
    [InlineData(21, TimeUnit.Hour, "21 sat")]
    [InlineData(21, TimeUnit.Day, "21 dan")]
    [InlineData(21, TimeUnit.Week, "21 nedelja")]
    [InlineData(21, TimeUnit.Month, "21 mesec")]
    [InlineData(21, TimeUnit.Year, "21 godina")]
    [InlineData(2, TimeUnit.Day, "2 dana")]
    [InlineData(11, TimeUnit.Minute, "11 minuta")]
    [InlineData(22, TimeUnit.Minute, "22 minuta")]
    [InlineData(101, TimeUnit.Year, "101 godina")]
    [InlineData(111, TimeUnit.Year, "111 godina")]
    public void TimeSpanUsesTheFormThatMatchesTheNumber(int count, TimeUnit unit, string expected) =>
        Assert.Equal(expected, Configurator.Formatters.ResolveForCulture(new("sr-Latn")).TimeSpanHumanize(unit, count));

    [Theory]
    [InlineData(21, TimeUnit.Millisecond, Tense.Future, "za 21 milisekundu")]
    [InlineData(21, TimeUnit.Second, Tense.Future, "za 21 sekundu")]
    [InlineData(21, TimeUnit.Minute, Tense.Future, "za 21 minut")]
    [InlineData(21, TimeUnit.Hour, Tense.Future, "za 21 sat")]
    [InlineData(21, TimeUnit.Day, Tense.Future, "za 21 dan")]
    [InlineData(21, TimeUnit.Week, Tense.Future, "za 21 nedelju")]
    [InlineData(21, TimeUnit.Month, Tense.Future, "za 21 mesec")]
    [InlineData(21, TimeUnit.Year, Tense.Future, "za 21 godinu")]
    [InlineData(21, TimeUnit.Millisecond, Tense.Past, "pre 21 milisekunde")]
    [InlineData(21, TimeUnit.Second, Tense.Past, "pre 21 sekunde")]
    [InlineData(21, TimeUnit.Minute, Tense.Past, "pre 21 minuta")]
    [InlineData(21, TimeUnit.Hour, Tense.Past, "pre 21 sata")]
    [InlineData(21, TimeUnit.Day, Tense.Past, "pre 21 dana")]
    [InlineData(21, TimeUnit.Week, Tense.Past, "pre 21 nedelje")]
    [InlineData(21, TimeUnit.Month, Tense.Past, "pre 21 meseca")]
    [InlineData(21, TimeUnit.Year, Tense.Past, "pre 21 godine")]
    [InlineData(3, TimeUnit.Day, Tense.Future, "za 3 dana")]
    [InlineData(3, TimeUnit.Minute, Tense.Future, "za 3 minuta")]
    [InlineData(2, TimeUnit.Week, Tense.Future, "za 2 nedelje")]
    [InlineData(5, TimeUnit.Week, Tense.Future, "za 5 nedelja")]
    [InlineData(2, TimeUnit.Week, Tense.Past, "pre 2 nedelje")]
    public void DateUsesTheFormThatMatchesTheNumber(int count, TimeUnit unit, Tense tense, string expected) =>
        Assert.Equal(expected, Configurator.Formatters.ResolveForCulture(new("sr-Latn")).DateHumanize(unit, tense, count));
}