namespace uk;

[UseCulture("uk-UA")]
public class UkrainianDurationCaseTests
{
    [Theory]
    [InlineData(GrammaticalCase.Genitive, 1, "1 години")]
    [InlineData(GrammaticalCase.Genitive, 2, "2 годин")]
    [InlineData(GrammaticalCase.Genitive, 5, "5 годин")]
    [InlineData(GrammaticalCase.Genitive, 11, "11 годин")]
    [InlineData(GrammaticalCase.Genitive, 21, "21 години")]
    [InlineData(GrammaticalCase.Dative, 5, "5 годинам")]
    [InlineData(GrammaticalCase.Accusative, 2, "2 години")]
    [InlineData(GrammaticalCase.Accusative, 5, "5 годин")]
    [InlineData(GrammaticalCase.Instrumental, 5, "5 годинами")]
    [InlineData(GrammaticalCase.Locative, 5, "5 годинах")]
    public void HoursUseTheRequestedCase(GrammaticalCase grammaticalCase, int hours, string expected) =>
        Assert.Equal(expected, TimeSpan.FromHours(hours).HumanizeWithCase(grammaticalCase));

    [Theory]
    [InlineData(GrammaticalCase.Genitive, "5 днів")]
    [InlineData(GrammaticalCase.Dative, "5 дням")]
    [InlineData(GrammaticalCase.Instrumental, "5 днями")]
    [InlineData(GrammaticalCase.Locative, "5 днях")]
    public void DaysUseTheRequestedCase(GrammaticalCase grammaticalCase, string expected) =>
        Assert.Equal(expected, TimeSpan.FromDays(5).HumanizeWithCase(grammaticalCase));
}