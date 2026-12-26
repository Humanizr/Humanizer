namespace Humanizer.Tests.Localisation.hr;

[UseCulture("hr")]
public class CroatianDataUnitTests
{
    [Theory]
    [InlineData(1, "1 bit")]
    [InlineData(2, "2 bita")]
    [InlineData(5, "5 bitova")]
    public void BitsUseTheFormThatMatchesTheNumber(long count, string expected) =>
        Assert.Equal(expected, ByteSize.FromBits(count).ToFullWords());
}