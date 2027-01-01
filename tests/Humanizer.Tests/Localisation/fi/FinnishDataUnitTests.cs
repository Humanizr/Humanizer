namespace Humanizer.Tests.Localisation.fi;

[UseCulture("fi")]
public class FinnishDataUnitTests
{
    [Theory]
    [InlineData("0 b", 1, "1 bitti")]
    [InlineData("0 b", 2, "2 bittiä")]
    [InlineData("0 KB", 8192, "1 kilotavu")]
    [InlineData("0 KB", 16384, "2 kilotavua")]
    [InlineData("0.0 KB", 12288, "1,5 kilotavua")]
    [InlineData("0 MB", 8388608, "1 megatavu")]
    [InlineData("0 MB", 16777216, "2 megatavua")]
    [InlineData("0 TB", 8796093022208, "1 teratavu")]
    [InlineData("0 TB", 17592186044416, "2 teratavua")]
    public void ToFullWords_UsesTheNominativeAfterOne(string format, long bits, string expected) =>
        Assert.Equal(expected, ByteSize.FromBits(bits).ToFullWords(format));
}