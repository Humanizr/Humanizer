namespace Humanizer.Tests.Localisation.mt;

[UseCulture("mt")]
public class MalteseGenderedNumberToWordsTests
{
    [Theory]
    [InlineData(21, GrammaticalGender.Feminine, "waħda u għoxrin")]
    [InlineData(21, GrammaticalGender.Masculine, "wieħed u għoxrin")]
    [InlineData(22, GrammaticalGender.Feminine, "tnejn u għoxrin")]
    [InlineData(91, GrammaticalGender.Feminine, "waħda u disgħin")]
    [InlineData(121, GrammaticalGender.Feminine, "mija u waħda u għoxrin")]
    [InlineData(21, GrammaticalGender.Neuter, "wieħed u għoxrin")]
    public void ToWordsUsesTheGender(long number, GrammaticalGender gender, string expected)
    {
        Assert.Equal(expected, number.ToWords(gender));
        Assert.Equal(number, expected.ToNumber(CultureInfo.CurrentCulture));
    }

    [Theory]
    [InlineData(21, "il-waħda u għoxrin")]
    [InlineData(101, "il-mija u waħda")]
    public void ToOrdinalWordsUsesTheGender(int number, string expected) =>
        Assert.Equal(expected, number.ToOrdinalWords(GrammaticalGender.Feminine));

    [Theory]
    [InlineData(21_000)]
    [InlineData(21_000_000)]
    public void ToWordsCountsScalesWithoutTheGender(long number) =>
        Assert.Equal(number.ToWords(GrammaticalGender.Masculine), number.ToWords(GrammaticalGender.Feminine));
}