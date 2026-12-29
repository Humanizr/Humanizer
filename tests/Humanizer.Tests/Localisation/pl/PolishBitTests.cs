namespace Humanizer.Tests.Localisation.pl;

[UseCulture("pl")]
public class PolishBitTests
{
    [Theory]
    [InlineData(0, "0 bitów")]
    [InlineData(1, "1 bit")]
    [InlineData(2, "2 bity")]
    [InlineData(4, "4 bity")]
    [InlineData(5, "5 bitów")]
    [InlineData(12, "12 bitów")]
    [InlineData(22, "22 bity")]
    public void ToFullWords_UsesTheCountedFormOfBit(long bits, string expected) =>
        Assert.Equal(expected, ByteSize.FromBits(bits).ToFullWords("0 b"));
}