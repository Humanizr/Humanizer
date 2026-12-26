namespace Humanizer.Tests.Localisation.sr;

[UseCulture("sr")]
public class SerbianNumberFormTests
{
    [Theory]
    [InlineData(21, TimeUnit.Millisecond, "21 милисекунда")]
    [InlineData(21, TimeUnit.Second, "21 секунда")]
    [InlineData(21, TimeUnit.Minute, "21 минут")]
    [InlineData(21, TimeUnit.Hour, "21 сат")]
    [InlineData(21, TimeUnit.Day, "21 дан")]
    [InlineData(21, TimeUnit.Week, "21 недеља")]
    [InlineData(21, TimeUnit.Month, "21 месец")]
    [InlineData(21, TimeUnit.Year, "21 година")]
    [InlineData(2, TimeUnit.Day, "2 дана")]
    [InlineData(11, TimeUnit.Minute, "11 минута")]
    [InlineData(22, TimeUnit.Minute, "22 минута")]
    [InlineData(101, TimeUnit.Year, "101 година")]
    [InlineData(111, TimeUnit.Year, "111 година")]
    public void TimeSpanUsesTheFormThatMatchesTheNumber(int count, TimeUnit unit, string expected) =>
        Assert.Equal(expected, Configurator.Formatters.ResolveForCulture(new("sr")).TimeSpanHumanize(unit, count));

    [Theory]
    [InlineData(21, TimeUnit.Millisecond, Tense.Future, "за 21 милисекунду")]
    [InlineData(21, TimeUnit.Second, Tense.Future, "за 21 секунду")]
    [InlineData(21, TimeUnit.Minute, Tense.Future, "за 21 минут")]
    [InlineData(21, TimeUnit.Hour, Tense.Future, "за 21 сат")]
    [InlineData(21, TimeUnit.Day, Tense.Future, "за 21 дан")]
    [InlineData(21, TimeUnit.Week, Tense.Future, "за 21 недељу")]
    [InlineData(21, TimeUnit.Month, Tense.Future, "за 21 месец")]
    [InlineData(21, TimeUnit.Year, Tense.Future, "за 21 годину")]
    [InlineData(21, TimeUnit.Millisecond, Tense.Past, "пре 21 милисекунде")]
    [InlineData(21, TimeUnit.Second, Tense.Past, "пре 21 секунде")]
    [InlineData(21, TimeUnit.Minute, Tense.Past, "пре 21 минута")]
    [InlineData(21, TimeUnit.Hour, Tense.Past, "пре 21 сата")]
    [InlineData(21, TimeUnit.Day, Tense.Past, "пре 21 дана")]
    [InlineData(21, TimeUnit.Week, Tense.Past, "пре 21 недеље")]
    [InlineData(21, TimeUnit.Month, Tense.Past, "пре 21 месеца")]
    [InlineData(21, TimeUnit.Year, Tense.Past, "пре 21 године")]
    [InlineData(3, TimeUnit.Day, Tense.Future, "за 3 дана")]
    [InlineData(3, TimeUnit.Minute, Tense.Future, "за 3 минута")]
    [InlineData(2, TimeUnit.Week, Tense.Future, "за 2 недеље")]
    [InlineData(5, TimeUnit.Week, Tense.Future, "за 5 недеља")]
    [InlineData(2, TimeUnit.Week, Tense.Past, "пре 2 недеље")]
    public void DateUsesTheFormThatMatchesTheNumber(int count, TimeUnit unit, Tense tense, string expected) =>
        Assert.Equal(expected, Configurator.Formatters.ResolveForCulture(new("sr")).DateHumanize(unit, tense, count));
}