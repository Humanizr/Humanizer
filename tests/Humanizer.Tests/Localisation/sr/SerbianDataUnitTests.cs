namespace Humanizer.Tests.Localisation.sr;

[UseCulture("sr")]
public class SerbianDataUnitTests
{
    [Theory]
    [InlineData(2.5, "2,5 мегабајтова")]
    [InlineData(1.1, "1,1 мегабајт")]
    [InlineData(1.2, "1,2 мегабајта")]
    [InlineData(1.4, "1,4 мегабајта")]
    [InlineData(1.5, "1,5 мегабајтова")]
    [InlineData(1.11, "1,11 мегабајтова")]
    [InlineData(1.21, "1,21 мегабајт")]
    [InlineData(-2.1, "-2,1 мегабајт")]
    public void FractionsUseTheFormOfTheirLastDigits(double megabytes, string expected) =>
        Assert.Equal(expected, ByteSize.FromMegabytes(megabytes).ToFullWords());
}