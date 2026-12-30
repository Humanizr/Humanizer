namespace Humanizer.Tests.Localisation.ar;

[UseCulture("ar")]
public class ArabicNumberToWordsTests
{
    [Theory]
    [InlineData(1001000, GrammaticalGender.Masculine, "مليون و ألف")]
    [InlineData(1001000, GrammaticalGender.Feminine, "مليون و ألف")]
    [InlineData(-1001000, GrammaticalGender.Masculine, "سالب مليون و ألف")]
    [InlineData(3001000, GrammaticalGender.Masculine, "ثلاثة ملايين و ألف")]
    [InlineData(1001001001, GrammaticalGender.Feminine, "مليار و مليون و ألف و واحدة")]
    [InlineData(1001001001000, GrammaticalGender.Masculine, "تريليون و مليار و مليون و ألف")]
    public void ToWordsPutsOneSpaceBeforeASingleScaleWord(long number, GrammaticalGender gender, string expected) =>
        Assert.Equal(expected, number.ToWords(gender));

    [Theory]
    [InlineData(1001000, GrammaticalGender.Masculine, "المليون و ألف")]
    [InlineData(1001001, GrammaticalGender.Masculine, "الأول بعد المليون و ألف")]
    [InlineData(1001001, GrammaticalGender.Feminine, "الأولى بعد المليون و ألف")]
    public void ToOrdinalWordsPutsOneSpaceBeforeASingleScaleWord(int number, GrammaticalGender gender, string expected) =>
        Assert.Equal(expected, number.ToOrdinalWords(gender));
}