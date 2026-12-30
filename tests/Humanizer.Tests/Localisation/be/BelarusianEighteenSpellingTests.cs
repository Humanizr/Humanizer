namespace Humanizer.Tests.Localisation.be;

[UseCulture("be")]
public class BelarusianEighteenSpellingTests
{
    [Theory]
    [InlineData(17, "сямнаццаць")]
    [InlineData(18, "васямнаццаць")]
    [InlineData(19, "дзевятнаццаць")]
    [InlineData(118, "сто васямнаццаць")]
    [InlineData(18_000, "васямнаццаць тысяч")]
    [InlineData(18_018, "васямнаццаць тысяч васямнаццаць")]
    public void ToWordsRoundTrips(int number, string expected)
    {
        Assert.Equal(expected, number.ToWords());
        Assert.Equal(number, expected.ToNumber(CultureInfo.CurrentCulture));
    }

    [Theory]
    [InlineData(18, GrammaticalGender.Masculine, "васямнаццаты")]
    [InlineData(18, GrammaticalGender.Feminine, "васямнаццатая")]
    [InlineData(18, GrammaticalGender.Neuter, "васямнаццатае")]
    [InlineData(118, GrammaticalGender.Masculine, "сто васямнаццаты")]
    [InlineData(818, GrammaticalGender.Feminine, "восемсот васямнаццатая")]
    public void ToOrdinalWordsRoundTrips(int number, GrammaticalGender gender, string expected)
    {
        Assert.Equal(expected, number.ToOrdinalWords(gender));
        Assert.Equal(number, expected.ToNumber(CultureInfo.CurrentCulture));
    }

    [Fact]
    public void ToOrdinalWordsUsesTheSameSpellingInThousands() =>
        Assert.Equal("васямнаццацітысячны", 18_000.ToOrdinalWords());

    [Theory]
    [InlineData("васемнаццаць", 18)]
    [InlineData("сто васемнаццаць", 118)]
    [InlineData("васемнаццаць тысяч", 18_000)]
    [InlineData("васемнаццаты", 18)]
    [InlineData("сто васемнаццатая", 118)]
    public void ToNumberStillReadsTheOldSpelling(string words, long expected) =>
        Assert.Equal(expected, words.ToNumber(CultureInfo.CurrentCulture));
}