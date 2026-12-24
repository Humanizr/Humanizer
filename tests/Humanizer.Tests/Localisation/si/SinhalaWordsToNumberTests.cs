namespace Humanizer.Tests.Localisation.si;

[UseCulture("si")]
public class SinhalaWordsToNumberTests
{
    [Theory]
    [InlineData("එක්ලක්ෂ දාහ", 101_000)]
    [InlineData("දසලක්ෂ දාහ", 1_001_000)]
    [InlineData("දසලක්ෂ දෙදාහ", 1_002_000)]
    [InlineData("සියය දාහ", 100_000)]
    public void ToNumber(string words, long expected) =>
        Assert.Equal(expected, words.ToNumber(CultureInfo.CurrentCulture));

    [Theory]
    [InlineData(10_001_000)]
    [InlineData(1_000_001_000)]
    [InlineData(100_000_000_000_000)]
    [InlineData(-101_000)]
    [InlineData(long.MaxValue)]
    public void ToNumberReadsWhatToWordsWrites(long number) =>
        Assert.Equal(number, number.ToWords().ToNumber(CultureInfo.CurrentCulture));

    [Fact]
    public void ToNumberReadsABareThousandAfterEveryLakhCount()
    {
        for (var count = 1L; count < 100; count++)
        {
            var number = count * 100_000 + 1000;
            Assert.Equal(number, number.ToWords().ToNumber(CultureInfo.CurrentCulture));
        }
    }
}