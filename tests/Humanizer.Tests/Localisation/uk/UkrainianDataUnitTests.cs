namespace Humanizer.Tests.Localisation.uk;

[UseCulture("uk")]
public class UkrainianDataUnitTests
{
    [Theory]
    [InlineData(1, "1 кілобайт")]
    [InlineData(2, "2 кілобайти")]
    [InlineData(5, "5 кілобайтів")]
    [InlineData(11, "11 кілобайтів")]
    [InlineData(21, "21 кілобайт")]
    public void KilobytesUseTheFormThatMatchesTheNumber(double count, string expected) =>
        Assert.Equal(expected, ByteSize.FromKilobytes(count).ToFullWords());

    [Theory]
    [InlineData(0, "0 бітів")]
    [InlineData(1, "1 біт")]
    [InlineData(3, "3 біти")]
    [InlineData(5, "5 бітів")]
    public void BitsUseTheFormThatMatchesTheNumber(long count, string expected) =>
        Assert.Equal(expected, ByteSize.FromBits(count).ToFullWords());
}