namespace Humanizer.Tests.Localisation.bn;

[UseCulture("bn")]
public class BengaliWordsToNumberTests
{
    [Theory]
    [InlineData("তেরো", 13)]
    [InlineData("উননব্বই", 89)]
    [InlineData("নিরানব্বই", 99)]
    [InlineData("একশ উননব্বই", 189)]
    [InlineData("নয়শ", 900)]
    public void ToNumber(string words, long expected) =>
        Assert.Equal(expected, words.ToNumber(CultureInfo.CurrentCulture));

    [Theory]
    [InlineData(100_000_000_000_000)]
    [InlineData(1_000_000_000_000_000_000)]
    [InlineData(1_300_000_000_000_000_000)]
    [InlineData(4_980_316_405_641_062_400)]
    [InlineData(long.MaxValue)]
    public void ToNumberReadsCountsThatContainASmallerScale(long number) =>
        Assert.Equal(number, number.ToWords().ToNumber(CultureInfo.CurrentCulture));

    [Fact]
    public void ToNumberReadsWhatToWordsWrites()
    {
        for (var number = 0; number < 10_000; number++)
        {
            Assert.Equal(number, number.ToWords().ToNumber(CultureInfo.CurrentCulture));
        }
    }

    [Fact]
    public void ToNumberReadsNormalizedWords()
    {
        for (var number = 0; number < 1_000; number++)
        {
            Assert.Equal(number, number.ToWords().Normalize().ToNumber(CultureInfo.CurrentCulture));
        }
    }

    [Theory]
    [InlineData(6)]
    [InlineData(9)]
    [InlineData(35)]
    [InlineData(600)]
    public void ToDecimalNumberReadsTheIntegerPart(int number) =>
        Assert.Equal(number + 0.5m, $"{number.ToWords()} দশমিক পাঁচ".ToDecimalNumber(CultureInfo.CurrentCulture));
}