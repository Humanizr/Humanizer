namespace ru;

[UseCulture("ru-RU")]
public class RussianDurationCaseTests
{
    [Theory]
    [InlineData(GrammaticalCase.Nominative, 2, "2 часа")]
    [InlineData(GrammaticalCase.Genitive, 1, "1 часа")]
    [InlineData(GrammaticalCase.Genitive, 2, "2 часов")]
    [InlineData(GrammaticalCase.Genitive, 5, "5 часов")]
    [InlineData(GrammaticalCase.Genitive, 22, "22 часов")]
    [InlineData(GrammaticalCase.Dative, 2, "2 часам")]
    [InlineData(GrammaticalCase.Accusative, 2, "2 часа")]
    [InlineData(GrammaticalCase.Instrumental, 2, "2 часами")]
    [InlineData(GrammaticalCase.Prepositional, 2, "2 часах")]
    [InlineData(GrammaticalCase.Locative, 2, "2 часах")]
    public void HoursUseTheRequestedCase(GrammaticalCase grammaticalCase, int hours, string expected) =>
        Assert.Equal(expected, TimeSpan.FromHours(hours).HumanizeWithCase(grammaticalCase));

    [Theory]
    [InlineData(GrammaticalCase.Genitive, "3 дней")]
    [InlineData(GrammaticalCase.Dative, "3 дням")]
    [InlineData(GrammaticalCase.Instrumental, "3 днями")]
    [InlineData(GrammaticalCase.Prepositional, "3 днях")]
    public void DaysUseTheRequestedCase(GrammaticalCase grammaticalCase, string expected) =>
        Assert.Equal(expected, TimeSpan.FromDays(3).HumanizeWithCase(grammaticalCase));
}