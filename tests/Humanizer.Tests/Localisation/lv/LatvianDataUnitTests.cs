namespace Humanizer.Tests.Localisation.lv;

[UseCulture("lv")]
public class LatvianDataUnitTests
{
    [Theory]
    [InlineData(2.5, "2,5 megabaiti")]
    [InlineData(1.1, "1,1 megabaits")]
    [InlineData(1.2, "1,2 megabaiti")]
    [InlineData(1.11, "1,11 megabaiti")]
    [InlineData(-2.1, "-2,1 megabaits")]
    public void FractionsUseTheFormOfTheirLastDigits(double megabytes, string expected) =>
        Assert.Equal(expected, ByteSize.FromMegabytes(megabytes).ToFullWords());
}