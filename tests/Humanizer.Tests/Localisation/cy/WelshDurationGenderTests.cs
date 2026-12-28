namespace Humanizer.Tests.Localisation.cy;

[UseCulture("cy")]
public class WelshDurationGenderTests
{
    [Theory]
    [InlineData(TimeUnit.Minute, 2, "dau funud")]
    [InlineData(TimeUnit.Hour, 2, "dwy awr")]
    [InlineData(TimeUnit.Hour, 3, "tair awr")]
    [InlineData(TimeUnit.Hour, 4, "pedair awr")]
    [InlineData(TimeUnit.Day, 2, "dau ddiwrnod")]
    [InlineData(TimeUnit.Week, 2, "dwy wythnos")]
    [InlineData(TimeUnit.Month, 2, "dau fis")]
    [InlineData(TimeUnit.Year, 2, "dwy flynedd")]
    [InlineData(TimeUnit.Year, 3, "tair blynedd")]
    public void DurationWordsAgreeWithTheUnit(TimeUnit unit, int count, string expected) =>
        Assert.Equal(expected, Configurator.GetFormatter(new("cy")).TimeSpanHumanize(unit, count, toWords: true));
}