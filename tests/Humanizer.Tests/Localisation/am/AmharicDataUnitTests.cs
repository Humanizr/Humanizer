namespace Humanizer.Tests.Localisation.am;

[UseCulture("am")]
public class AmharicDataUnitTests
{
    [Theory]
    [InlineData(0, "0 ሜጋባይት")]
    [InlineData(0.5, "0.5 ሜጋባይት")]
    [InlineData(1, "1 ሜጋባይት")]
    [InlineData(1.5, "1.5 ሜጋባይቶች")]
    [InlineData(2, "2 ሜጋባይቶች")]
    public void ToFullWords_UsesTheFormOfThePluralCategory(double megabytes, string expected) =>
        Assert.Equal(expected, ByteSize.FromMegabytes(megabytes).ToFullWords("0.## MB"));
}