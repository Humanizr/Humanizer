namespace Humanizer.Tests.Localisation.sl;

[UseCulture("sl")]
public class SlovenianGenderedNumberToWordsTests
{
    [Theory]
    [InlineData(1, GrammaticalGender.Neuter, "eno")]
    [InlineData(2, GrammaticalGender.Neuter, "dve")]
    [InlineData(2, GrammaticalGender.Feminine, "dve")]
    [InlineData(2, GrammaticalGender.Masculine, "dva")]
    [InlineData(21, GrammaticalGender.Neuter, "enaindvajset")]
    [InlineData(101, GrammaticalGender.Neuter, "sto eno")]
    [InlineData(102, GrammaticalGender.Neuter, "sto dve")]
    public void ToWordsUsesTheGender(long number, GrammaticalGender gender, string expected)
    {
        Assert.Equal(expected, number.ToWords(gender));
        Assert.Equal(number, expected.ToNumber(CultureInfo.CurrentCulture));
    }
}