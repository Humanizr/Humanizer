namespace Humanizer.Tests.Localisation.uk;

[UseCulture("uk")]
public class UkrainianLargeNumberTests
{
    [Theory]
    [InlineData(1_000_000L, "один мільйон")]
    [InlineData(2_000_000L, "два мільйони")]
    [InlineData(5_000_000L, "п’ять мільйонів")]
    [InlineData(12_000_000L, "дванадцять мільйонів")]
    [InlineData(23_000_000L, "двадцять три мільйони")]
    [InlineData(3_000_000_000L, "три мільярди")]
    [InlineData(4_000_000_000_000L, "чотири трильйони")]
    [InlineData(2_000_000_000_000_000L, "два квадрильйони")]
    [InlineData(2_000_000_000_000_000_000L, "два квінтильйони")]
    public void UsesTheNominativePluralAfterTwoToFour(long number, string words)
    {
        Assert.Equal(words, number.ToWords());
        Assert.Equal(number, words.ToNumber(CultureInfo.CurrentCulture));
    }

    [Theory]
    [InlineData("два мільйона", 2_000_000L)]
    [InlineData("три мільярда", 3_000_000_000L)]
    [InlineData("чотири трильйона", 4_000_000_000_000L)]
    public void ToNumberStillReadsTheGenitiveSingular(string words, long expected) =>
        Assert.Equal(expected, words.ToNumber(CultureInfo.CurrentCulture));
}