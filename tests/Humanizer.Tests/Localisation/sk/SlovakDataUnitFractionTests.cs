namespace Humanizer.Tests.Localisation.sk;

[UseCulture("sk")]
public class SlovakDataUnitFractionTests
{
    [Theory]
    [InlineData(1, "1 kilobajt")]
    [InlineData(1.5, "1,5 kilobajtu")]
    [InlineData(2, "2 kilobajty")]
    [InlineData(2.5, "2,5 kilobajtu")]
    [InlineData(5, "5 kilobajtov")]
    [InlineData(1536, "1,5 megabajtu")]
    public void ToFullWords_UsesTheFractionForm(double kilobytes, string expected) =>
        Assert.Equal(expected, ByteSize.FromKilobytes(kilobytes).ToFullWords());
}