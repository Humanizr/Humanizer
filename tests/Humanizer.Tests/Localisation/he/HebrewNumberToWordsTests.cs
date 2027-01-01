namespace Humanizer.Tests.Localisation.he;

[UseCulture("he")]
public class HebrewNumberToWordsTests
{
    [Theory]
    [InlineData(11000, GrammaticalGender.Feminine, "אחד עשר אלף")]
    [InlineData(11000, GrammaticalGender.Masculine, "אחד עשר אלף")]
    [InlineData(12000, GrammaticalGender.Feminine, "שנים עשר אלף")]
    [InlineData(12000, GrammaticalGender.Masculine, "שנים עשר אלף")]
    [InlineData(15000, GrammaticalGender.Feminine, "חמישה עשר אלף")]
    [InlineData(15000, GrammaticalGender.Masculine, "חמישה עשר אלף")]
    [InlineData(17500, GrammaticalGender.Feminine, "שבעה עשר אלף חמש מאות")]
    [InlineData(17500, GrammaticalGender.Masculine, "שבעה עשר אלף חמש מאות")]
    [InlineData(21000, GrammaticalGender.Feminine, "עשרים ואחד אלף")]
    [InlineData(21000, GrammaticalGender.Masculine, "עשרים ואחד אלף")]
    [InlineData(103003, GrammaticalGender.Feminine, "מאה ושלושה אלף ושלוש")]
    [InlineData(103003, GrammaticalGender.Masculine, "מאה ושלושה אלף ושלושה")]
    public void ToWords_ThousandsAboveTen_CountIsMasculine(int number, GrammaticalGender gender, string expected) =>
        Assert.Equal(expected, number.ToWords(gender));
}