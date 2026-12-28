namespace Humanizer.Tests.Localisation.lt;

[UseCulture("lt")]
public class LithuanianDurationGenderTests
{
    [Theory]
    [InlineData(TimeUnit.Second, 2, "dvi sekundės")]
    [InlineData(TimeUnit.Minute, 4, "keturios minutės")]
    [InlineData(TimeUnit.Hour, 2, "dvi valandos")]
    [InlineData(TimeUnit.Hour, 21, "dvidešimt viena valanda")]
    [InlineData(TimeUnit.Day, 5, "penkios dienos")]
    [InlineData(TimeUnit.Week, 2, "dvi savaitės")]
    [InlineData(TimeUnit.Month, 2, "du mėnesiai")]
    public void DurationWordsAgreeWithTheUnit(TimeUnit unit, int count, string expected) =>
        Assert.Equal(expected, Configurator.GetFormatter(new("lt")).TimeSpanHumanize(unit, count, toWords: true));
}