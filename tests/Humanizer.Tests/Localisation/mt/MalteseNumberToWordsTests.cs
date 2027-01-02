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
    [InlineData(200_000, "mitejn elf")]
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

    [Theory]
    [InlineData(300_000, "tliet mitt elf")]
    [InlineData(400_000, "erba' mitt elf")]
    [InlineData(500_000, "ħames mitt elf")]
    [InlineData(600_000, "sitt mitt elf")]
    [InlineData(700_000, "seba' mitt elf")]
    [InlineData(800_000, "tminn mitt elf")]
    [InlineData(900_000, "disa' mitt elf")]
    [InlineData(300_500, "tliet mitt elf u ħames mija")]
    [InlineData(-200_000, "mitejn elf inqas minn żero")]
    [InlineData(1_300_000, "miljun u tliet mitt elf")]
    [InlineData(200_000_000, "mitejn miljun")]
    [InlineData(300_000_000, "tliet mitt miljun")]
    [InlineData(310_000, "tliet mija u għaxart elef")]
    [InlineData(311_000, "tliet mija u ħdax-il elf")]
    public void ToWordsUsesTheSingularScaleAfterExactHundreds(long number, string expected) =>
        Assert.Equal(expected, number.ToWords());

    [Fact]
    public void ToWordsWritesEveryScaleCountDifferently()
    {
        var words = Enumerable.Range(1, 999).Select(count => (count * 1000L).ToWords()).ToList();

        Assert.Equal(words.Count, words.Distinct().Count());
        Assert.DoesNotContain(words, text => text.Contains("  "));
    }
}