namespace Humanizer.Tests.Localisation.mk;

[UseCulture("mk")]
public class MacedonianDataUnitTests
{
    [Theory]
    [InlineData(2.5, "2,5 мегабајти")]
    [InlineData(1.1, "1,1 мегабајт")]
    [InlineData(1.2, "1,2 мегабајти")]
    [InlineData(1.11, "1,11 мегабајти")]
    [InlineData(-2.1, "-2,1 мегабајт")]
    public void FractionsUseTheFormOfTheirLastDigits(double megabytes, string expected) =>
        Assert.Equal(expected, ByteSize.FromMegabytes(megabytes).ToFullWords());
}