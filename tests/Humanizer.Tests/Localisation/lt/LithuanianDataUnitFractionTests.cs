namespace Humanizer.Tests.Localisation.lt;

[UseCulture("lt")]
public class LithuanianDataUnitFractionTests
{
    [Theory]
    [InlineData(1, "1 kilobaitas")]
    [InlineData(1.5, "1,5 kilobaito")]
    [InlineData(2, "2 kilobaitai")]
    [InlineData(2.5, "2,5 kilobaito")]
    [InlineData(5, "5 kilobaitai")]
    [InlineData(1536, "1,5 megabaito")]
    public void ToFullWords_UsesTheFractionForm(double kilobytes, string expected) =>
        Assert.Equal(expected, ByteSize.FromKilobytes(kilobytes).ToFullWords());
}