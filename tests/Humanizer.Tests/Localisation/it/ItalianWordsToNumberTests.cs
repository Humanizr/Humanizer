namespace Humanizer.Tests.Localisation.it;

[UseCulture("it")]
public class ItalianWordsToNumberTests
{
    [Theory]
    [InlineData("un bilione", 1_000_000_000_000)]
    [InlineData("due biliardi", 2_000_000_000_000_000)]
    [InlineData("cinque trilioni", 5_000_000_000_000_000_000)]
    public void ToNumber(string words, long expected) =>
        Assert.Equal(expected, words.ToNumber(CultureInfo.CurrentCulture));

    [Theory]
    [InlineData(1_000_000_000_001)]
    [InlineData(21_000_000_000_000)]
    [InlineData(2_005_000_000_000_000)]
    [InlineData(5_021_003_002_001_011)]
    [InlineData(2_003_005_000_000_000_000)]
    [InlineData(5_004_003_002_001_021)]
    public void ToNumberReadsWhatToWordsWrites(long number)
    {
        Assert.Equal(number, number.ToWords().ToNumber(CultureInfo.CurrentCulture));
        Assert.Equal(-number, (-number).ToWords().ToNumber(CultureInfo.CurrentCulture));
    }

    [Fact]
    public void TryToNumberRejectsValuesAboveLongMaxValue() =>
        Assert.False("dieci trilioni".TryToNumber(out _, CultureInfo.CurrentCulture));
}