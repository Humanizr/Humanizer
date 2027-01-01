namespace Humanizer.Tests.Localisation.mk;

[UseCulture("mk")]
public class MacedonianNumberFormTests
{
    [Theory]
    [InlineData(21, TimeUnit.Minute, Tense.Past, "пред 21 минута")]
    [InlineData(21, TimeUnit.Day, Tense.Future, "за 21 ден")]
    [InlineData(11, TimeUnit.Day, Tense.Past, "пред 11 дена")]
    [InlineData(2, TimeUnit.Month, Tense.Past, "пред 2 месеци")]
    public void DateUsesTheFormThatMatchesTheNumber(int count, TimeUnit unit, Tense tense, string expected) =>
        Assert.Equal(expected, Configurator.Formatters.ResolveForCulture(new("mk")).DateHumanize(unit, tense, count));

    [Theory]
    [InlineData(1, TimeUnit.Day, "1 ден")]
    [InlineData(2, TimeUnit.Day, "2 дена")]
    [InlineData(11, TimeUnit.Day, "11 дена")]
    [InlineData(21, TimeUnit.Millisecond, "21 милисекунда")]
    [InlineData(21, TimeUnit.Second, "21 секунда")]
    [InlineData(21, TimeUnit.Minute, "21 минута")]
    [InlineData(21, TimeUnit.Hour, "21 час")]
    [InlineData(21, TimeUnit.Day, "21 ден")]
    [InlineData(21, TimeUnit.Week, "21 недела")]
    [InlineData(21, TimeUnit.Month, "21 месец")]
    [InlineData(21, TimeUnit.Year, "21 година")]
    [InlineData(101, TimeUnit.Day, "101 ден")]
    [InlineData(111, TimeUnit.Day, "111 дена")]
    public void DurationUsesTheFormThatMatchesTheNumber(int count, TimeUnit unit, string expected) =>
        Assert.Equal(expected, Configurator.Formatters.ResolveForCulture(new("mk")).TimeSpanHumanize(unit, count));

    [Theory]
    [InlineData(1, "1 мегабајт")]
    [InlineData(2, "2 мегабајти")]
    [InlineData(11, "11 мегабајти")]
    [InlineData(21, "21 мегабајт")]
    [InlineData(101, "101 мегабајт")]
    [InlineData(111, "111 мегабајти")]
    public void ByteSizeUsesTheFormThatMatchesTheNumber(int count, string expected) =>
        Assert.Equal(expected, ByteSize.FromMegabytes(count).ToFullWords("0 MB", new CultureInfo("mk")));
}