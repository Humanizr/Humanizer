namespace Humanizer.Tests.Localisation.he;

#if NET6_0_OR_GREATER
[UseCulture("he")]
public class HebrewClockNotationTests
{
    [Theory]
    [InlineData(0, 0, "שתים עשרה")]
    [InlineData(1, 0, "אחת")]
    [InlineData(2, 0, "שתיים")]
    [InlineData(2, 10, "שתיים עשר")]
    [InlineData(9, 5, "תשע וחמש")]
    [InlineData(10, 0, "עשר")]
    [InlineData(11, 0, "אחת עשרה")]
    [InlineData(12, 0, "שתים עשרה")]
    [InlineData(15, 23, "שלוש עשרים ושלוש")]
    public void ToClockNotation_UsesFeminineHours(int hour, int minute, string expected) =>
        Assert.Equal(expected, new TimeOnly(hour, minute).ToClockNotation());
}
#endif