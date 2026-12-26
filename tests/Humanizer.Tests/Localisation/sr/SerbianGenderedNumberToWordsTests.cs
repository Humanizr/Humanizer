namespace Humanizer.Tests.Localisation.sr;

[UseCulture("sr")]
public class SerbianGenderedNumberToWordsTests
{
    [Theory]
    [InlineData(1, GrammaticalGender.Neuter, "једно")]
    [InlineData(2, GrammaticalGender.Neuter, "два")]
    [InlineData(21, GrammaticalGender.Neuter, "двадесет једно")]
    [InlineData(101, GrammaticalGender.Neuter, "сто једно")]
    public void ToWordsUsesTheGender(long number, GrammaticalGender gender, string expected)
    {
        Assert.Equal(expected, number.ToWords(gender));
        Assert.Equal(number, expected.ToNumber(CultureInfo.CurrentCulture));
    }
}