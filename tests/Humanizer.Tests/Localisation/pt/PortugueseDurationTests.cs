namespace Humanizer.Tests.Localisation.pt;

[UseCulture("pt")]
public class PortugueseDurationTests
{
    static readonly CultureInfo EuropeanPortuguese = new("pt");

    [Fact]
    public void ZeroToWords_UsesZeroSegundos()
    {
        Assert.Equal("zero segundos", TimeSpan.Zero.Humanize(toWords: true, culture: EuropeanPortuguese));
    }

    [Fact]
    public void ZeroNumeric_RemainsZeroMilliseconds()
    {
        Assert.Equal("0 milissegundos", TimeSpan.Zero.Humanize(culture: EuropeanPortuguese));
    }
}
