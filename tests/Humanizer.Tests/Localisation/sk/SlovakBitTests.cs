namespace Humanizer.Tests.Localisation.sk;

[UseCulture("sk")]
public class SlovakBitTests
{
    [Theory]
    [InlineData(0, "0 bitov")]
    [InlineData(1, "1 bit")]
    [InlineData(2, "2 bity")]
    [InlineData(4, "4 bity")]
    [InlineData(5, "5 bitov")]
    [InlineData(22, "22 bitov")]
    public void ToFullWords_UsesTheCountedFormOfBit(long bits, string expected) =>
        Assert.Equal(expected, ByteSize.FromBits(bits).ToFullWords("0 b"));
}