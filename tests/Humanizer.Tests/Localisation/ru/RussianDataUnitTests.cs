namespace Humanizer.Tests.Localisation.ru;

[UseCulture("ru")]
public class RussianDataUnitTests
{
    [Theory]
    [InlineData(1, "1 байт")]
    [InlineData(2, "2 байта")]
    [InlineData(4, "4 байта")]
    [InlineData(5, "5 байт")]
    [InlineData(11, "11 байт")]
    [InlineData(12, "12 байт")]
    [InlineData(21, "21 байт")]
    [InlineData(22, "22 байта")]
    [InlineData(101, "101 байт")]
    [InlineData(112, "112 байт")]
    [InlineData(1.5, "1,5 байта")]
    public void BytesUseTheFormThatMatchesTheNumber(double count, string expected) =>
        Assert.Equal(expected, ByteSize.FromBytes(count).ToFullWords());

    [Theory]
    [InlineData(1, "1 бит")]
    [InlineData(2, "2 бита")]
    [InlineData(5, "5 бит")]
    public void BitsUseTheFormThatMatchesTheNumber(long count, string expected) =>
        Assert.Equal(expected, ByteSize.FromBits(count).ToFullWords());

    [Theory]
    [InlineData(2, "2 гигабайта")]
    [InlineData(5, "5 гигабайт")]
    [InlineData(2.5, "2,5 гигабайта")]
    public void LargerUnitsUseTheFormThatMatchesTheNumber(double count, string expected) =>
        Assert.Equal(expected, ByteSize.FromGigabytes(count).ToFullWords());
}