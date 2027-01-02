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

    [Theory]
    [InlineData(GrammaticalCase.Nominative, 101, "101 ura")]
    [InlineData(GrammaticalCase.Nominative, 102, "102 uri")]
    [InlineData(GrammaticalCase.Nominative, 103, "103 ure")]
    [InlineData(GrammaticalCase.Nominative, 105, "105 ur")]
    [InlineData(GrammaticalCase.Genitive, 101, "101 ure")]
    [InlineData(GrammaticalCase.Genitive, 102, "102 ur")]
    [InlineData(GrammaticalCase.Dative, 101, "101 uri")]
    public void HoursAboveOneHundredUseTheLastTwoDigits(GrammaticalCase grammaticalCase, int hours, string expected) =>
        Assert.Equal(expected, TimeSpan.FromHours(hours).HumanizeWithCase(grammaticalCase, maxUnit: TimeUnit.Hour));

    [Theory]
    [InlineData(GrammaticalCase.Nominative, 101, "101 dan")]
    [InlineData(GrammaticalCase.Nominative, 102, "102 dneva")]
    [InlineData(GrammaticalCase.Accusative, 101, "101 dan")]
    public void DaysAboveOneHundredUseTheLastTwoDigits(GrammaticalCase grammaticalCase, int days, string expected) =>
        Assert.Equal(expected, TimeSpan.FromDays(days).HumanizeWithCase(grammaticalCase, maxUnit: TimeUnit.Day));

    [Theory]
    [InlineData(GrammaticalCase.Nominative, 14, "2 tedna")]
    [InlineData(GrammaticalCase.Nominative, 21, "3 tedni")]
    [InlineData(GrammaticalCase.Nominative, -21, "3 tedni")]
    [InlineData(GrammaticalCase.Nominative, 28, "4 tedni")]
    [InlineData(GrammaticalCase.Nominative, 35, "5 tednov")]
    [InlineData(GrammaticalCase.Nominative, 721, "103 tedni")]
    [InlineData(GrammaticalCase.Accusative, 21, "3 tedne")]
    [InlineData(GrammaticalCase.Accusative, 28, "4 tedne")]
    public void WeeksDistinguishTheNominativeFromTheAccusative(GrammaticalCase grammaticalCase, int days, string expected) =>
        Assert.Equal(expected, TimeSpan.FromDays(days).HumanizeWithCase(grammaticalCase));

    [Theory]
    [InlineData(GrammaticalCase.Nominative, 61, "2 meseca")]
    [InlineData(GrammaticalCase.Nominative, 92, "3 meseci")]
    [InlineData(GrammaticalCase.Nominative, 122, "4 meseci")]
    [InlineData(GrammaticalCase.Nominative, 153, "5 mesecev")]
    [InlineData(GrammaticalCase.Accusative, 92, "3 mesece")]
    [InlineData(GrammaticalCase.Accusative, 122, "4 mesece")]
    public void MonthsDistinguishTheNominativeFromTheAccusative(GrammaticalCase grammaticalCase, int days, string expected) =>
        Assert.Equal(expected, TimeSpan.FromDays(days).HumanizeWithCase(grammaticalCase, maxUnit: TimeUnit.Month));
}