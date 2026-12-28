namespace sl;

[UseCulture("sl-SI")]
public class SlovenianDurationCaseTests
{
    [Theory]
    [InlineData(GrammaticalCase.Nominative, 2, "2 uri")]
    [InlineData(GrammaticalCase.Genitive, 1, "1 ure")]
    [InlineData(GrammaticalCase.Genitive, 2, "2 ur")]
    [InlineData(GrammaticalCase.Genitive, 5, "5 ur")]
    [InlineData(GrammaticalCase.Dative, 2, "2 urama")]
    [InlineData(GrammaticalCase.Locative, 1, "1 uri")]
    [InlineData(GrammaticalCase.Locative, 2, "2 urah")]
    [InlineData(GrammaticalCase.Locative, 5, "5 urah")]
    public void HoursUseTheRequestedCase(GrammaticalCase grammaticalCase, int hours, string expected) =>
        Assert.Equal(expected, TimeSpan.FromHours(hours).HumanizeWithCase(grammaticalCase));
}