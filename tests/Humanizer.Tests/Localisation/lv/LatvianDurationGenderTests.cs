namespace Humanizer.Tests.Localisation.lv;

[UseCulture("lv")]
public class LatvianDurationGenderTests
{
    [Theory]
    [InlineData(TimeUnit.Second, 2, "divas sekundes")]
    [InlineData(TimeUnit.Minute, 4, "četras minūtes")]
    [InlineData(TimeUnit.Hour, 2, "divas stundas")]
    [InlineData(TimeUnit.Hour, 21, "divdesmit viena stunda")]
    [InlineData(TimeUnit.Day, 5, "piecas dienas")]
    [InlineData(TimeUnit.Week, 2, "divas nedēļas")]
    [InlineData(TimeUnit.Month, 2, "divi mēneši")]
    [InlineData(TimeUnit.Year, 2, "divi gadi")]
    public void DurationWordsAgreeWithTheUnit(TimeUnit unit, int count, string expected) =>
        Assert.Equal(expected, Configurator.GetFormatter(new("lv")).TimeSpanHumanize(unit, count, toWords: true));
}