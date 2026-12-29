namespace hu;

[UseCulture("hu-HU")]
public class HungarianTimeUnitSymbolTests
{
    [Fact]
    public void DurationSymbolsKeepSecondsAndMinutesApart() =>
        Assert.Equal("1ó, 2p, 3mp", new TimeSpan(1, 2, 3).HumanizeToSymbols(precision: 3));

    [Theory]
    [InlineData(TimeUnit.Second, "5 MB/mp")]
    [InlineData(TimeUnit.Minute, "300 MB/p")]
    public void ByteRateUsesTheSymbolOfTheRequestedUnit(TimeUnit timeUnit, string expected) =>
        Assert.Equal(expected, ByteSize.FromMegabytes(5).Per(TimeSpan.FromSeconds(1)).Humanize(timeUnit));
}