namespace Humanizer.Tests.Localisation.cy;

[UseCulture("cy")]
public class WelshNumberFormTests
{
    [Theory]
    [InlineData(2, TimeUnit.Year, Tense.Past, "2 flynedd yn ôl")]
    [InlineData(3, TimeUnit.Year, Tense.Past, "3 blynedd yn ôl")]
    [InlineData(5, TimeUnit.Year, Tense.Past, "5 mlynedd yn ôl")]
    [InlineData(6, TimeUnit.Year, Tense.Future, "mewn 6 blynedd")]
    [InlineData(2, TimeUnit.Minute, Tense.Past, "2 funud yn ôl")]
    [InlineData(2, TimeUnit.Day, Tense.Past, "2 ddiwrnod yn ôl")]
    [InlineData(2, TimeUnit.Month, Tense.Future, "mewn 2 fis")]
    [InlineData(3, TimeUnit.Month, Tense.Future, "mewn 3 mis")]
    public void DateUsesTheFormThatMatchesTheNumber(int count, TimeUnit unit, Tense tense, string expected) =>
        Assert.Equal(expected, Configurator.Formatters.ResolveForCulture(new("cy")).DateHumanize(unit, tense, count));

    [Theory]
    [InlineData(1, TimeUnit.Year, "1 flwyddyn")]
    [InlineData(2, TimeUnit.Year, "2 flynedd")]
    [InlineData(3, TimeUnit.Year, "3 blynedd")]
    [InlineData(4, TimeUnit.Year, "4 blynedd")]
    [InlineData(5, TimeUnit.Year, "5 mlynedd")]
    [InlineData(6, TimeUnit.Year, "6 blynedd")]
    [InlineData(7, TimeUnit.Year, "7 mlynedd")]
    [InlineData(22, TimeUnit.Year, "22 mlynedd")]
    [InlineData(2, TimeUnit.Minute, "2 funud")]
    [InlineData(2, TimeUnit.Day, "2 ddiwrnod")]
    [InlineData(3, TimeUnit.Day, "3 diwrnod")]
    [InlineData(2, TimeUnit.Month, "2 fis")]
    [InlineData(2, TimeUnit.Millisecond, "2 filieiliad")]
    public void DurationUsesTheFormThatMatchesTheNumber(int count, TimeUnit unit, string expected) =>
        Assert.Equal(expected, Configurator.Formatters.ResolveForCulture(new("cy")).TimeSpanHumanize(unit, count));
}