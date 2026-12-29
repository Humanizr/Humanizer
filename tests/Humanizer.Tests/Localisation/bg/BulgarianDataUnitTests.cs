namespace Humanizer.Tests.Localisation.bg;

[UseCulture("bg")]
public class BulgarianDataUnitTests
{
    [Theory]
    [InlineData(0, "0 байта")]
    [InlineData(1, "1 байт")]
    [InlineData(1.5, "1,5 байта")]
    [InlineData(2, "2 байта")]
    public void BytesUseThePluralAfterEveryNumberExceptOne(double bytes, string expected) =>
        Assert.Equal(expected, ByteSize.FromBytes(bytes).ToFullWords("0.## B"));
}