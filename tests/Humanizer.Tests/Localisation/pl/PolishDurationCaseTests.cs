namespace pl;

[UseCulture("pl-PL")]
public class PolishDurationCaseTests
{
    [Theory]
    [InlineData(GrammaticalCase.Genitive, 1, "1 dnia")]
    [InlineData(GrammaticalCase.Genitive, 2, "2 dni")]
    [InlineData(GrammaticalCase.Genitive, 5, "5 dni")]
    [InlineData(GrammaticalCase.Vocative, 1, "1 dniu")]
    [InlineData(GrammaticalCase.Vocative, 2, "2 dni")]
    [InlineData(GrammaticalCase.Vocative, 5, "5 dni")]
    public void DaysUseTheRequestedCase(GrammaticalCase grammaticalCase, int days, string expected) =>
        Assert.Equal(expected, TimeSpan.FromDays(days).HumanizeWithCase(grammaticalCase));

    [Theory]
    [InlineData(367, "1 roku")]
    [InlineData(732, "2 lata")]
    [InlineData(1828, "5 lat")]
    public void VocativeYearsMatchTheCount(int days, string expected) =>
        Assert.Equal(expected, TimeSpan.FromDays(days).HumanizeWithCase(GrammaticalCase.Vocative, maxUnit: TimeUnit.Year));
}