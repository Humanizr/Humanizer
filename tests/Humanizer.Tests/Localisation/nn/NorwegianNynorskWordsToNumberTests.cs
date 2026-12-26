namespace Humanizer.Tests.Localisation.nn;

[UseCulture("nn")]
public class NorwegianNynorskWordsToNumberTests
{
    [Theory]
    [InlineData("en billion", 1_000_000_000_000)]
    [InlineData("ein billion", 1_000_000_000_000)]
    [InlineData("tjueen", 21)]
    [InlineData("tjueein", 21)]
    [InlineData("eitt", 1)]
    [InlineData("eittusen", 1_000)]
    [InlineData("to millionar", 2_000_000)]
    [InlineData("totusen billioner", 2_000_000_000_000_000)]
    [InlineData("fem millioner billioner", 5_000_000_000_000_000_000)]
    [InlineData("tre tusen milliarder", 3_000_000_000_000)]
    [InlineData("tretusenmilliarder", 3_000_000_000_000)]
    [InlineData("to hundre billioner", 200_000_000_000_000)]
    [InlineData("null billioner", 0)]
    [InlineData("tusen tobillioner", 1_002_000_000_000_000)]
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
    public void ToNumberReadsLongMinValue() =>
        Assert.Equal(long.MinValue, long.MinValue.ToWords().ToNumber(CultureInfo.CurrentCulture));

    [Theory]
    [InlineData("ti millioner billioner")]
    [InlineData("minus ti millioner billioner")]
    [InlineData("tusen milliarder billioner")]
    public void TryToNumberRejectsValuesOutsideTheLongRange(string words) =>
        Assert.False(words.TryToNumber(out _, CultureInfo.CurrentCulture));
}