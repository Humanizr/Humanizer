namespace Humanizer.Tests.Localisation.lv;

[UseCulture("lv")]
public class LatvianWordsToNumberTests
{
    [Theory]
    [InlineData("nulle", 0)]
    [InlineData("miljards", 1_000_000_000)]
    [InlineData("divi miljardi", 2_000_000_000)]
    [InlineData("minus pieci", -5)]
    [InlineData("mīnus pieci", -5)]
    public void ToNumber(string words, long expected) =>
        Assert.Equal(expected, words.ToNumber(CultureInfo.CurrentCulture));

    [Theory]
    [InlineData(1_000_000_001)]
    [InlineData(21_000_000_000)]
    [InlineData(345_678_901_234)]
    [InlineData(2_003_004_005_006)]
    [InlineData(long.MaxValue)]
    public void ToNumberReadsWhatToWordsWrites(long number)
    {
        Assert.Equal(number, number.ToWords().ToNumber(CultureInfo.CurrentCulture));
        Assert.Equal(-number, (-number).ToWords().ToNumber(CultureInfo.CurrentCulture));
    }

    [Theory]
    [InlineData("viena", 1)]
    [InlineData("divas", 2)]
    [InlineData("cetras", 4)]
    [InlineData("divdesmit devinas", 29)]
    public void ToNumberReadsFeminineWords(string words, long expected) =>
        Assert.Equal(expected, words.ToNumber(CultureInfo.CurrentCulture));

    [Fact]
    public void ToNumberReadsTheFeminineWordsToWordsWrites()
    {
        for (var number = 0; number < 2_000; number++)
        {
            Assert.Equal(number, number.ToWords(GrammaticalGender.Feminine).ToNumber(CultureInfo.CurrentCulture));
        }
    }
}