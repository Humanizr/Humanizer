namespace Humanizer.Tests.Localisation.pt_BR;

[UseCulture("pt-BR")]
public class BrazilianPortugueseDurationTests
{
    static readonly CultureInfo BrazilianPortuguese = new("pt-BR");

    [Fact]
    public void ZeroToWords_UsesZeroSegundos()
    {
        Assert.Equal("zero segundos", TimeSpan.Zero.Humanize(toWords: true, culture: BrazilianPortuguese));
    }

    [Fact]
    public void ZeroNumeric_RemainsZeroMilliseconds()
    {
        Assert.Equal("0 milissegundos", TimeSpan.Zero.Humanize(culture: BrazilianPortuguese));
    }
}
