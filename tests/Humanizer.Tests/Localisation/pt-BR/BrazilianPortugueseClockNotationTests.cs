namespace Humanizer.Tests.Localisation.pt_BR;

#if NET6_0_OR_GREATER
[UseCulture("pt-BR")]
public class BrazilianPortugueseClockNotationTests
{
    [Theory]
    [InlineData(1, "uma em ponto")]
    [InlineData(2, "duas em ponto")]
    [InlineData(13, "uma em ponto")]
    public void ToClockNotation_UsesEmPontoForEveryFullHour(int hour, string expected) =>
        Assert.Equal(expected, new TimeOnly(hour, 0).ToClockNotation());
}
#endif