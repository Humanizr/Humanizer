namespace Humanizer.Tests.Localisation.en_IN;

[UseCulture("en-IN")]
public class IndianWordsToNumberTests
{
    [Theory]
    [InlineData("(Negative) five", -5)]
    [InlineData("negative five", -5)]
    [InlineData("minus two lakh", -200_000)]
    [InlineData("two crore", 20_000_000)]
    public void ToNumber(string words, long expected) =>
        Assert.Equal(expected, words.ToNumber(CultureInfo.CurrentCulture));

    [Theory]
    [InlineData(-1)]
    [InlineData(-1_234_567)]
    [InlineData(long.MinValue)]
    public void ToNumberReadsWhatToWordsWrites(long number) =>
        Assert.Equal(number, number.ToWords().ToNumber(CultureInfo.CurrentCulture));
}