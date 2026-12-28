namespace Humanizer.Tests.Localisation.be;

[UseCulture("be")]
public class BelarusianDataUnitFractionTests
{
    [Theory]
    [InlineData(1, "1 кілабайт")]
    [InlineData(1.5, "1,5 кілабайта")]
    [InlineData(2, "2 кілабайты")]
    [InlineData(2.5, "2,5 кілабайта")]
    [InlineData(5, "5 кілабайтаў")]
    [InlineData(1536, "1,5 мегабайта")]
    public void ToFullWords_UsesTheFractionForm(double kilobytes, string expected) =>
        Assert.Equal(expected, ByteSize.FromKilobytes(kilobytes).ToFullWords());
}