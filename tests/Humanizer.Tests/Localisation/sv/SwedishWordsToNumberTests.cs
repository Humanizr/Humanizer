namespace Humanizer.Tests.Localisation.sv;

[UseCulture("sv")]
public class SwedishWordsToNumberTests
{
    [Theory]
    [InlineData("en biljon", 1_000_000_000_000)]
    [InlineData("tusen miljarder", 1_000_000_000_000)]
    [InlineData("två tusen biljoner", 2_000_000_000_000_000)]
    [InlineData("fem miljoner biljoner", 5_000_000_000_000_000_000)]
    [InlineData("tretusenmiljarder", 3_000_000_000_000)]
    [InlineData("två hundra biljoner", 200_000_000_000_000)]
    [InlineData("tvåhundra biljoner", 200_000_000_000_000)]
    [InlineData("noll biljoner", 0)]
    [InlineData("tusen tvåbiljoner", 1_002_000_000_000_000)]
    [InlineData("tusen ettbiljoner", 1_001_000_000_000_000)]
    [InlineData("tusen biljonertre", 1_000_000_000_000_003)]
    [InlineData("två biljonertre", 2_000_000_000_003)]
    [InlineData("två hundraett", 201)]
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
    [InlineData("tio miljoner biljoner")]
    [InlineData("minus tio miljoner biljoner")]
    [InlineData("tusen miljarder biljoner")]
    [InlineData("tusenmiljarder biljoner")]
    public void TryToNumberRejectsValuesOutsideTheLongRange(string words) =>
        Assert.False(words.TryToNumber(out _, CultureInfo.CurrentCulture));
}