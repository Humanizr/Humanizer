namespace Humanizer.Tests.Localisation.lt;

[UseCulture("lt")]
public class LithuanianNumberFormTests
{
    [Theory]
    [InlineData(10, TimeUnit.Millisecond, Tense.Future, "po 10 milisekundžių")]
    [InlineData(10, TimeUnit.Second, Tense.Future, "po 10 sekundžių")]
    [InlineData(10, TimeUnit.Minute, Tense.Future, "po 10 minučių")]
    [InlineData(10, TimeUnit.Hour, Tense.Future, "po 10 valandų")]
    [InlineData(10, TimeUnit.Day, Tense.Future, "po 10 dienų")]
    [InlineData(10, TimeUnit.Week, Tense.Future, "po 10 savaičių")]
    [InlineData(10, TimeUnit.Month, Tense.Future, "po 10 mėnesių")]
    [InlineData(10, TimeUnit.Year, Tense.Future, "po 10 metų")]
    [InlineData(21, TimeUnit.Millisecond, Tense.Future, "po 21 milisekundės")]
    [InlineData(21, TimeUnit.Second, Tense.Future, "po 21 sekundės")]
    [InlineData(21, TimeUnit.Minute, Tense.Future, "po 21 minutės")]
    [InlineData(21, TimeUnit.Hour, Tense.Future, "po 21 valandos")]
    [InlineData(21, TimeUnit.Day, Tense.Future, "po 21 dienos")]
    [InlineData(21, TimeUnit.Week, Tense.Future, "po 21 savaitės")]
    [InlineData(21, TimeUnit.Month, Tense.Future, "po 21 mėnesio")]
    [InlineData(21, TimeUnit.Year, Tense.Future, "po 21 metų")]
    [InlineData(2, TimeUnit.Minute, Tense.Future, "po 2 minučių")]
    [InlineData(11, TimeUnit.Minute, Tense.Future, "po 11 minučių")]
    [InlineData(30, TimeUnit.Minute, Tense.Future, "po 30 minučių")]
    [InlineData(111, TimeUnit.Minute, Tense.Future, "po 111 minučių")]
    [InlineData(11, TimeUnit.Week, Tense.Past, "prieš 11 savaičių")]
    [InlineData(21, TimeUnit.Week, Tense.Past, "prieš 21 savaitę")]
    [InlineData(2, TimeUnit.Week, Tense.Past, "prieš 2 savaites")]
    [InlineData(11, TimeUnit.Millisecond, Tense.Past, "prieš 11 milisekundžių")]
    [InlineData(21, TimeUnit.Millisecond, Tense.Past, "prieš 21 milisekundę")]
    public void DateUsesTheFormThatMatchesTheNumber(int count, TimeUnit unit, Tense tense, string expected) =>
        Assert.Equal(expected, Configurator.Formatters.ResolveForCulture(new("lt")).DateHumanize(unit, tense, count));
}