namespace Humanizer.Tests.Localisation.srLatn;

[UseCulture("sr-Latn")]
public class SerbianLatinDataUnitTests
{
    [Theory]
    [InlineData(2.5, "2,5 megabajtova")]
    [InlineData(1.1, "1,1 megabajt")]
    [InlineData(1.2, "1,2 megabajta")]
    [InlineData(1.4, "1,4 megabajta")]
    [InlineData(1.5, "1,5 megabajtova")]
    [InlineData(1.11, "1,11 megabajtova")]
    [InlineData(1.21, "1,21 megabajt")]
    [InlineData(-2.1, "-2,1 megabajt")]
    public void FractionsUseTheFormOfTheirLastDigits(double megabytes, string expected) =>
        Assert.Equal(expected, ByteSize.FromMegabytes(megabytes).ToFullWords());
}