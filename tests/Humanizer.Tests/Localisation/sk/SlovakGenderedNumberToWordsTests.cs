namespace Humanizer.Tests.Localisation.sk;

[UseCulture("sk")]
public class SlovakGenderedNumberToWordsTests
{
    [Theory]
    [InlineData(2, GrammaticalGender.Neuter, "dve")]
    [InlineData(2, GrammaticalGender.Masculine, "dva")]
    [InlineData(2, GrammaticalGender.Feminine, "dve")]
    [InlineData(22, GrammaticalGender.Neuter, "dvadsať dve")]
    [InlineData(102, GrammaticalGender.Neuter, "sto dve")]
    [InlineData(2_002, GrammaticalGender.Neuter, "dva tisíce dve")]
    public void ToWordsUsesTheGender(long number, GrammaticalGender gender, string expected)
    {
        Assert.Equal(expected, number.ToWords(gender));
        Assert.Equal(number, expected.ToNumber(CultureInfo.CurrentCulture));
    }
}