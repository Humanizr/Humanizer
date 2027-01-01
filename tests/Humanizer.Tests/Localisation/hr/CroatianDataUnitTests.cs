namespace Humanizer.Tests.Localisation.hr;

[UseCulture("hr")]
public class CroatianDataUnitTests
{
    [Theory]
    [InlineData(1, "1 bit")]
    [InlineData(2, "2 bita")]
    [InlineData(5, "5 bitova")]
    public void BitsUseTheFormThatMatchesTheNumber(long count, string expected) =>
        Assert.Equal(expected, ByteSize.FromBits(count).ToFullWords());

    [Theory]
    [InlineData(2.5, "2,5 megabajtova")]
    [InlineData(1.1, "1,1 megabajt")]
    [InlineData(1.2, "1,2 megabajta")]
    [InlineData(1.4, "1,4 megabajta")]
    [InlineData(1.5, "1,5 megabajtova")]
    [InlineData(1.11, "1,11 megabajtova")]
    [InlineData(1.21, "1,21 megabajt")]
    [InlineData(-2.1, "−2,1 megabajt")]
    public void FractionsUseTheFormOfTheirLastDigits(double megabytes, string expected) =>
        Assert.Equal(expected, ByteSize.FromMegabytes(megabytes).ToFullWords());
}