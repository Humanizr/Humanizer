namespace Humanizer.Tests.Localisation.sq;

[UseCulture("sq")]
public class AlbanianDurationGenderTests
{
    [Theory]
    [InlineData(TimeUnit.Second, 3, "tri sekonda")]
    [InlineData(TimeUnit.Hour, 3, "tri orë")]
    [InlineData(TimeUnit.Day, 3, "tri ditë")]
    [InlineData(TimeUnit.Week, 3, "tri javë")]
    [InlineData(TimeUnit.Month, 3, "tre muaj")]
    [InlineData(TimeUnit.Year, 3, "tre vjet")]
    public void DurationWordsAgreeWithTheUnit(TimeUnit unit, int count, string expected) =>
        Assert.Equal(expected, Configurator.GetFormatter(new("sq")).TimeSpanHumanize(unit, count, toWords: true));
}