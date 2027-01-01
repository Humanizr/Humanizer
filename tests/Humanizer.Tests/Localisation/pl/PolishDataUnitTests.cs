namespace Humanizer.Tests.Localisation.pl;

[UseCulture("pl")]
public class PolishDataUnitTests
{
    [Theory]
    [InlineData(21.999, "0 KB", "22 kilobajty")]
    [InlineData(1.001, null, "1 kilobajt")]
    [InlineData(4.999, null, "5 kilobajtów")]
    public void UnitAgreesWithTheDisplayedNumber(double kilobytes, string? format, string expected) =>
        Assert.Equal(expected, ByteSize.FromKilobytes(kilobytes).ToFullWords(format));
}