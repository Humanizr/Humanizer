namespace Humanizer.Tests.Localisation.@is;

[UseCulture("is")]
public class IcelandicWordsToNumberTests
{
    [Theory]
    [InlineData("ein billjón", 1_000_000_000_000)]
    [InlineData("tveir billjarðar", 2_000_000_000_000_000)]
    [InlineData("fimm trilljónir", 5_000_000_000_000_000_000)]
    [InlineData("þúsund milljarðar", 1_000_000_000_000)]
    [InlineData("núll billjónir", 0)]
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
    [InlineData("tíu trilljónir")]
    [InlineData("mínus tíu trilljónir")]
    public void TryToNumberRejectsValuesOutsideTheLongRange(string words) =>
        Assert.False(words.TryToNumber(out _, CultureInfo.CurrentCulture));
}