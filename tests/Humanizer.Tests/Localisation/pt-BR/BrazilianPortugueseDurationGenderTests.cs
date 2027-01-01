namespace Humanizer.Tests.Localisation.pt_BR;

[UseCulture("pt-BR")]
public class BrazilianPortugueseDurationGenderTests
{
    [Theory]
    [InlineData(TimeUnit.Minute, 2, "dois minutos")]
    [InlineData(TimeUnit.Hour, 2, "duas horas")]
    [InlineData(TimeUnit.Hour, 21, "vinte e uma horas")]
    [InlineData(TimeUnit.Week, 2, "duas semanas")]
    public void DurationWordsAgreeWithTheUnit(TimeUnit unit, int count, string expected) =>
        Assert.Equal(expected, Configurator.GetFormatter(new("pt-BR")).TimeSpanHumanize(unit, count, toWords: true));
}