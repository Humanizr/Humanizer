namespace Humanizer.Tests.Localisation.mt;

[UseCulture("mt")]
public class MalteseNumberToWordsTests
{
    [Theory]
    [InlineData(100_000, "mitt elf")]
    [InlineData(400, "erba' mija")]
    [InlineData(500, "ħames mija")]
    [InlineData(600, "sitt mija")]
    [InlineData(700, "seba' mija")]
    [InlineData(800, "tminn mija")]
    [InlineData(900, "disa' mija")]
    [InlineData(101_000, "mija u elf")]
    [InlineData(4_000_000, "erba' miljuni")]
    [InlineData(102_000, "mija u elfejn")]
    [InlineData(103_000, "mija u tlett elef")]
    [InlineData(200_000, "mitejn elef")]
    [InlineData(201_000, "mitejn u elf")]
    [InlineData(202_000, "mitejn u elfejn")]
    [InlineData(202_005, "mitejn u elfejn u ħamsa")]
    [InlineData(301_000, "tliet mija u elf")]
    [InlineData(902_000, "disa' mija u elfejn")]
    [InlineData(101_000_000, "mija u miljun")]
    [InlineData(102_000_000, "mija u żewġ miljuni")]
    [InlineData(301_000_000, "tliet mija u miljun")]
    public void ToWordsKeepsATrailingOneOrTwoBeforeAScale(long number, string expected) =>
        Assert.Equal(expected, number.ToWords());

    [Fact]
    public void ToWordsWritesEveryScaleCountDifferently()
    {
        var words = Enumerable.Range(1, 999).Select(count => (count * 1000L).ToWords()).ToList();

        Assert.Equal(words.Count, words.Distinct().Count());
        Assert.DoesNotContain(words, text => text.Contains("  "));
    }
}