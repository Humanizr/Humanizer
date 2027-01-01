namespace Humanizer.Tests.Localisation.pl;

[UseCulture("pl")]
public class PolishDataUnitFractionTests
{
    [Theory]
    [InlineData(1, "1 kilobajt")]
    [InlineData(1.5, "1,5 kilobajta")]
    [InlineData(2, "2 kilobajty")]
    [InlineData(2.5, "2,5 kilobajta")]
    [InlineData(5, "5 kilobajtów")]
    [InlineData(1536, "1,5 megabajta")]
    public void ToFullWords_UsesTheFractionForm(double kilobytes, string expected) =>
        Assert.Equal(expected, ByteSize.FromKilobytes(kilobytes).ToFullWords());
}