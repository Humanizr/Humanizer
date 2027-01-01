namespace Humanizer.Tests.Localisation.sl;

[UseCulture("sl")]
public class SlovenianDataUnitFractionTests
{
    [Theory]
    [InlineData(1, "1 kilobajt")]
    [InlineData(1.5, "1,5 kilobajti")]
    [InlineData(2, "2 kilobajta")]
    [InlineData(2.5, "2,5 kilobajti")]
    [InlineData(5, "5 kilobajtov")]
    [InlineData(1536, "1,5 megabajti")]
    public void ToFullWords_UsesTheFractionForm(double kilobytes, string expected) =>
        Assert.Equal(expected, ByteSize.FromKilobytes(kilobytes).ToFullWords());
}