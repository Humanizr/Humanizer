namespace Humanizer.Tests.Localisation.bs;

[UseCulture("bs")]
public class BosnianDurationGenderTests
{
    [Theory]
    [InlineData(TimeUnit.Second, 2, "dvije sekunde")]
    [InlineData(TimeUnit.Minute, 2, "dvije minute")]
    [InlineData(TimeUnit.Minute, 21, "dvadeset jedna minuta")]
    [InlineData(TimeUnit.Hour, 2, "dva sata")]
    [InlineData(TimeUnit.Day, 2, "dva dana")]
    [InlineData(TimeUnit.Week, 2, "dvije sedmice")]
    [InlineData(TimeUnit.Month, 2, "dva mjeseca")]
    [InlineData(TimeUnit.Year, 2, "dvije godine")]
    [InlineData(TimeUnit.Year, 21, "dvadeset jedna godina")]
    public void DurationWordsAgreeWithTheUnit(TimeUnit unit, int count, string expected) =>
        Assert.Equal(expected, Configurator.GetFormatter(new("bs")).TimeSpanHumanize(unit, count, toWords: true));
}