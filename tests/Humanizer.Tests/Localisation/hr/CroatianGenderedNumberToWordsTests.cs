namespace Humanizer.Tests.Localisation.hr;

[UseCulture("hr")]
public class CroatianGenderedNumberToWordsTests
{
    [Theory]
    [InlineData(1, GrammaticalGender.Neuter, "jedno")]
    [InlineData(2, GrammaticalGender.Neuter, "dva")]
    [InlineData(21, GrammaticalGender.Neuter, "dvadeset jedno")]
    [InlineData(101, GrammaticalGender.Neuter, "sto jedno")]
    [InlineData(2_001, GrammaticalGender.Neuter, "dvije tisuće jedno")]
    public void ToWordsUsesTheGender(long number, GrammaticalGender gender, string expected)
    {
        Assert.Equal(expected, number.ToWords(gender));
        Assert.Equal(number, expected.ToNumber(CultureInfo.CurrentCulture));
    }
}