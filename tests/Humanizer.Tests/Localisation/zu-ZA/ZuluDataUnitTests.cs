namespace Humanizer.Tests.Localisation.zuZA;

[UseCulture("zu-ZA")]
public class ZuluDataUnitTests
{
    [Theory]
    [InlineData(0, "0 i-megabyte")]
    [InlineData(0.5, "0.5 i-megabyte")]
    [InlineData(1, "1 i-megabyte")]
    [InlineData(1.5, "1.5 ama-megabytes")]
    [InlineData(2, "2 ama-megabytes")]
    public void ToFullWords_UsesTheFormOfThePluralCategory(double megabytes, string expected) =>
        Assert.Equal(expected, ByteSize.FromMegabytes(megabytes).ToFullWords("0.## MB"));
}