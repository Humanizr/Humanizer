namespace Humanizer.Tests.Localisation.it;

[UseCulture("it")]
public class ItalianWordsToNumberTests
{
    [Theory]
    [InlineData("un bilione", 1_000_000_000_000)]
    [InlineData("due biliardi", 2_000_000_000_000_000)]
    [InlineData("cinque trilioni", 5_000_000_000_000_000_000)]
    [InlineData("mille bilioni", 1_000_000_000_000_000)]
    [InlineData("un trilione mille bilioni", 1_001_000_000_000_000_000)]
    [InlineData("zero bilioni", 0)]
    [InlineData("meno zero trilioni", 0)]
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
    [InlineData("dieci trilioni")]
    [InlineData("meno dieci trilioni")]
    [InlineData("mille trilioni")]
    [InlineData("mille miliardi bilioni")]
    [InlineData("nove trilioni duecentoventitré biliardi trecentosettantadue bilioni trentasei miliardi ottocentocinquantaquattro milioni settecentosettantacinquemilaottocentootto")]
    public void TryToNumberRejectsValuesOutsideTheLongRange(string words) =>
        Assert.False(words.TryToNumber(out _, CultureInfo.CurrentCulture));
}