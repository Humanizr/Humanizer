namespace Humanizer.Tests.Localisation.sk;

[UseCulture("sk")]
public class SlovakDurationGenderTests
{
    [Theory]
    [InlineData(TimeUnit.Second, 2, "dve sekundy")]
    [InlineData(TimeUnit.Minute, 2, "dve minúty")]
    [InlineData(TimeUnit.Hour, 2, "dve hodiny")]
    [InlineData(TimeUnit.Hour, 5, "päť hodín")]
    [InlineData(TimeUnit.Hour, 22, "dvadsať dva hodín")]
    [InlineData(TimeUnit.Day, 2, "dva dni")]
    [InlineData(TimeUnit.Week, 2, "dva týždne")]
    [InlineData(TimeUnit.Month, 2, "dva mesiace")]
    [InlineData(TimeUnit.Year, 2, "dva roky")]
    public void DurationWordsAgreeWithTheUnit(TimeUnit unit, int count, string expected) =>
        Assert.Equal(expected, Configurator.GetFormatter(new("sk")).TimeSpanHumanize(unit, count, toWords: true));
}