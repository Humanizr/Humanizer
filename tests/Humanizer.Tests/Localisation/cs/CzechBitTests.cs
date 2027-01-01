namespace Humanizer.Tests.Localisation.cs;

[UseCulture("cs")]
public class CzechBitTests
{
    [Theory]
    [InlineData(0, "0 bitů")]
    [InlineData(1, "1 bit")]
    [InlineData(2, "2 bity")]
    [InlineData(4, "4 bity")]
    [InlineData(5, "5 bitů")]
    [InlineData(22, "22 bitů")]
    public void ToFullWords_UsesTheCountedFormOfBit(long bits, string expected) =>
        Assert.Equal(expected, ByteSize.FromBits(bits).ToFullWords("0 b"));
}