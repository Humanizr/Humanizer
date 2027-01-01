namespace Humanizer.Tests.Localisation.da;

[UseCulture("da")]
public class DanishDataUnitFractionTests
{
    [Theory]
    [InlineData(1, "1 kilobyte")]
    [InlineData(1.5, "1,5 kilobyte")]
    [InlineData(2, "2 kilobytes")]
    [InlineData(2.5, "2,5 kilobytes")]
    [InlineData(1536, "1,5 megabyte")]
    public void ToFullWords_UsesTheSingularBelowTwo(double kilobytes, string expected) =>
        Assert.Equal(expected, ByteSize.FromKilobytes(kilobytes).ToFullWords());
}