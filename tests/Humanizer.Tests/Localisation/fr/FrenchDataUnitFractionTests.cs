namespace Humanizer.Tests.Localisation.fr;

[UseCulture("fr")]
public class FrenchDataUnitFractionTests
{
    [Theory]
    [InlineData(1, "1 kilooctet")]
    [InlineData(1.5, "1,5 kilooctet")]
    [InlineData(2, "2 kilooctets")]
    [InlineData(2.5, "2,5 kilooctets")]
    [InlineData(1536, "1,5 mégaoctet")]
    public void ToFullWords_UsesTheSingularBelowTwo(double kilobytes, string expected) =>
        Assert.Equal(expected, ByteSize.FromKilobytes(kilobytes).ToFullWords());
}