namespace Humanizer.Tests.Localisation.en;

public class EnglishOrdinalWordsToNumberTests
{
    [Theory]
    [InlineData("hundredth", 100)]
    [InlineData("one hundredth", 100)]
    [InlineData("two hundredth", 200)]
    [InlineData("one thousand two hundredth", 1_200)]
    [InlineData("two thousandth", 2_000)]
    [InlineData("three hundred thousandth", 300_000)]
    [InlineData("one million two hundred thousandth", 1_200_000)]
    [InlineData("millionth", 1_000_000)]
    [InlineData("five millionth", 5_000_000)]
    [InlineData("two billionth", 2_000_000_000)]
    [InlineData("three trillionth", 3_000_000_000_000)]
    [InlineData("two quadrillionth", 2_000_000_000_000_000)]
    [InlineData("nine quintillionth", 9_000_000_000_000_000_000)]
    [InlineData("two hundred and first", 201)]
    [InlineData("minus two hundredth", -200)]
    public void ToNumberReadsOrdinalScales(string words, long expected)
    {
        foreach (var name in new[] { "en", "en-GB", "en-US" })
        {
            Assert.Equal(expected, words.ToNumber(new CultureInfo(name)));
        }
    }

    [Theory]
    [InlineData("ten quintillionth")]
    [InlineData("two hundredth thousand")]
    public void ToNumberRejectsInvalidOrdinalScales(string words) =>
        Assert.False(words.TryToNumber(out _, new CultureInfo("en")));

    [Theory]
    [InlineData("en")]
    [InlineData("en-GB")]
    [InlineData("en-US")]
    public void ToNumberReadsWhatToOrdinalWordsWrites(string cultureName)
    {
        var culture = new CultureInfo(cultureName);
        int[] scales = [1, 100, 1_000, 100_000, 1_000_000, 100_000_000];

        foreach (var scale in scales)
        {
            for (var count = 1; count <= 21; count++)
            {
                var number = count * scale;
                Assert.Equal(number, number.ToOrdinalWords(culture).ToNumber(culture));
            }
        }
    }
}