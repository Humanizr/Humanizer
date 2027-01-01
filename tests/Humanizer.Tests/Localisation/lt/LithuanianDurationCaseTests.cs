namespace lt;

[UseCulture("lt-LT")]
public class LithuanianDurationCaseTests
{
    [Theory]
    [InlineData(GrammaticalCase.Genitive, 1, "1 valandos")]
    [InlineData(GrammaticalCase.Genitive, 2, "2 valandų")]
    [InlineData(GrammaticalCase.Genitive, 11, "11 valandų")]
    [InlineData(GrammaticalCase.Genitive, 20, "20 valandų")]
    [InlineData(GrammaticalCase.Genitive, 21, "21 valandos")]
    [InlineData(GrammaticalCase.Dative, 11, "11 valandų")]
    [InlineData(GrammaticalCase.Accusative, 11, "11 valandų")]
    [InlineData(GrammaticalCase.Instrumental, 11, "11 valandų")]
    [InlineData(GrammaticalCase.Locative, 11, "11 valandų")]
    public void HoursUseTheRequestedCase(GrammaticalCase grammaticalCase, int hours, string expected) =>
        Assert.Equal(expected, TimeSpan.FromHours(hours).HumanizeWithCase(grammaticalCase));
}