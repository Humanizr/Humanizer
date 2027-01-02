namespace Humanizer.Tests.Localisation.mt;

[UseCulture("mt")]
public class MalteseWordsToNumberTests
{
    [Theory]
    [InlineData("sitta u tmenin", 86)]
    [InlineData("ħdax-il elf", 11_000)]
    [InlineData("mitt elf", 100_000)]
    [InlineData("mitejn elf", 200_000)]
    [InlineData("mitejn elef", 200_000)]
    [InlineData("tliet mitt elf", 300_000)]
    [InlineData("tliet mija elef", 300_000)]
    [InlineData("mija u elf", 101_000)]
    [InlineData("tliet mija", 300)]
    [InlineData("tlett mija", 300)]
    [InlineData("erba' mija u wieħed", 401)]
    [InlineData("erbgħa mija u wieħed", 401)]
    [InlineData("seba' mija", 700)]
    [InlineData("sebgħa mija", 700)]
    [InlineData("disa' mija", 900)]
    [InlineData("disgħa mija", 900)]
    [InlineData("mija u elfejn", 102_000)]
    [InlineData("mija u elfejn u tmenin", 102_080)]
    [InlineData("miljun u elf", 1_001_000)]
    [InlineData("mija u miljun", 101_000_000)]
    [InlineData("mija u miljun u mija u elf inqas minn żero", -101_101_000)]
    public void ToNumber(string words, long expected) =>
        Assert.Equal(expected, words.ToNumber(CultureInfo.CurrentCulture));

    [Theory]
    [InlineData("il")]
    public void ToNumberRejectsALinkerWithoutANumber(string words) =>
        Assert.False(words.TryToNumber(out _, CultureInfo.CurrentCulture));

    [Fact]
    public void ToNumberReadsWhatToWordsWrites()
    {
        for (var number = 0; number < 10_000; number++)
        {
            Assert.Equal(number, number.ToWords().ToNumber(CultureInfo.CurrentCulture));
        }

        for (var count = 1L; count < 1000; count++)
        {
            for (var scale = 1000L; scale <= 1_000_000_000_000_000; scale *= 1000)
            {
                var number = count * scale;
                Assert.Equal(number, number.ToWords().ToNumber(CultureInfo.CurrentCulture));
            }
        }
    }
}