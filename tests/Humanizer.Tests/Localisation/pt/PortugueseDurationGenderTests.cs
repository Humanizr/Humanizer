namespace Humanizer.Tests.Localisation.pt;

[UseCulture("pt")]
public class PortugueseDurationGenderTests
{
    [Theory]
    [InlineData(TimeUnit.Second, 2, "dois segundos")]
    [InlineData(TimeUnit.Minute, 2, "dois minutos")]
    [InlineData(TimeUnit.Hour, 2, "duas horas")]
    [InlineData(TimeUnit.Hour, 21, "vinte e uma horas")]
    [InlineData(TimeUnit.Day, 2, "dois dias")]
    [InlineData(TimeUnit.Week, 2, "duas semanas")]
    [InlineData(TimeUnit.Month, 2, "dois meses")]
    [InlineData(TimeUnit.Year, 2, "dois anos")]
    public void DurationWordsAgreeWithTheUnit(TimeUnit unit, int count, string expected) =>
        Assert.Equal(expected, Configurator.GetFormatter(new("pt")).TimeSpanHumanize(unit, count, toWords: true));
}