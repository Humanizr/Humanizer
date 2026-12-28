namespace Humanizer.Tests.Localisation.uk;

[UseCulture("uk")]
public class UkrainianDataUnitFractionTests
{
    [Theory]
    [InlineData(1, "1 кілобайт")]
    [InlineData(1.5, "1,5 кілобайта")]
    [InlineData(2, "2 кілобайти")]
    [InlineData(2.5, "2,5 кілобайта")]
    [InlineData(5, "5 кілобайтів")]
    [InlineData(1536, "1,5 мегабайта")]
    public void ToFullWords_UsesTheFractionForm(double kilobytes, string expected) =>
        Assert.Equal(expected, ByteSize.FromKilobytes(kilobytes).ToFullWords());
}