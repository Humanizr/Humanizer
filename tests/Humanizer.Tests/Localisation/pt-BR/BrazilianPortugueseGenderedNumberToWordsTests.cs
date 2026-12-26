namespace Humanizer.Tests.Localisation.pt_BR;

[UseCulture("pt-BR")]
public class BrazilianPortugueseGenderedNumberToWordsTests
{
    [Theory]
    [InlineData(2_000, GrammaticalGender.Feminine, "duas mil")]
    [InlineData(2_000, GrammaticalGender.Masculine, "dois mil")]
    [InlineData(1_000, GrammaticalGender.Feminine, "mil")]
    [InlineData(21_000, GrammaticalGender.Feminine, "vinte e uma mil")]
    [InlineData(200_000, GrammaticalGender.Feminine, "duzentas mil")]
    [InlineData(202_002, GrammaticalGender.Feminine, "duzentas e duas mil e duas")]
    [InlineData(2_000_000, GrammaticalGender.Feminine, "dois milhões")]
    [InlineData(-2_000, GrammaticalGender.Feminine, "menos duas mil")]
    public void ToWordsUsesTheGender(long number, GrammaticalGender gender, string expected)
    {
        Assert.Equal(expected, number.ToWords(gender));
        Assert.Equal(number, expected.ToNumber(CultureInfo.CurrentCulture));
    }
}