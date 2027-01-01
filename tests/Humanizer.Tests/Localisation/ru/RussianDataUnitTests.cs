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
    public void LargerUnitsUseTheFormThatMatchesTheNumber(double count, string expected) =>
        Assert.Equal(expected, ByteSize.FromGigabytes(count).ToFullWords());

    [Theory]
    [InlineData(0.5, "0,5 килобайта")]
    [InlineData(-1.5, "-1,5 килобайта")]
    [InlineData(1.5, "1,5 килобайта")]
    [InlineData(5.5, "5,5 килобайта")]
    [InlineData(21.5, "21,5 килобайта")]
    [InlineData(1.001, "1 килобайт")]
    [InlineData(4.999, "5 килобайт")]
    public void FractionsUseTheGenitiveSingular(double count, string expected) =>
        Assert.Equal(expected, ByteSize.FromKilobytes(count).ToFullWords("0.## KB"));

    [Theory]
    [InlineData(1500, "1,5 килобайта")]
    [InlineData(5000, "5 килобайт")]
    public void FractionsUseTheGenitiveSingularInDecimalUnits(double bytes, string expected) =>
        Assert.Equal(expected, ByteSize.FromBytes(bytes).FormatFullWords(ByteSizeUnitSystem.DecimalSi));
}