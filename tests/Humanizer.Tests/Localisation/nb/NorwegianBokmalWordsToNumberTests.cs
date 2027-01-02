namespace Humanizer.Tests.Localisation.nb;

[UseCulture("nb")]
public class NorwegianBokmalWordsToNumberTests
{
    [Theory]
    [InlineData("en billion", 1_000_000_000_000)]
    [InlineData("totusen billioner", 2_000_000_000_000_000)]
    [InlineData("fem millioner billioner", 5_000_000_000_000_000_000)]
    [InlineData("tre tusen milliarder", 3_000_000_000_000)]
    [InlineData("tretusenmilliarder", 3_000_000_000_000)]
    [InlineData("to hundre billioner", 200_000_000_000_000)]
    [InlineData("null billioner", 0)]
    [InlineData("tusen tobillioner", 1_002_000_000_000_000)]
    [InlineData("tusen billionertre", 1_000_000_000_000_003)]
    [InlineData("to hundreogen", 201)]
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

    [Theory]
    [InlineData("ett", 1)]
    [InlineData("minus ett", -1)]
    [InlineData("tjueett", 21)]
    [InlineData("etthundre", 100)]
    [InlineData("ett hundre", 100)]
    [InlineData("hundreogett", 101)]
    [InlineData("hundre og ett", 101)]
    [InlineData("ettusen", 1_000)]
    [InlineData("ett tusen", 1_000)]
    [InlineData("ettusenetthundre", 1_100)]
    [InlineData("ett tusen ett hundre og ett", 1_101)]
    [InlineData("et", 1)]
    [InlineData("ettusenethundre", 1_100)]
    public void ToNumberReadsTheNeuterOne(string words, long expected) =>
        Assert.Equal(expected, words.ToNumber(CultureInfo.CurrentCulture));

    [Theory]
    [InlineData(1)]
    [InlineData(1_100)]
    [InlineData(1_101)]
    [InlineData(21_100)]
    [InlineData(1_000_110)]
    [InlineData(1_101_100)]
    public void ToNumberReadsTheNeuterWordsOfToWords(long number)
    {
        Assert.Equal(number, number.ToWords(GrammaticalGender.Neuter).ToNumber(CultureInfo.CurrentCulture));
        Assert.Equal(-number, (-number).ToWords(GrammaticalGender.Neuter).ToNumber(CultureInfo.CurrentCulture));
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