namespace Humanizer.Tests.Localisation.sr;

[UseCulture("sr")]
public class SerbianDurationCaseTests
{
    [Theory]
    [InlineData(1, "1 сата")]
    [InlineData(2, "2 сата")]
    [InlineData(5, "5 сати")]
    [InlineData(11, "11 сати")]
    public void GenitiveHoursMatchTheCount(int hours, string expected) =>
        Assert.Equal(expected, TimeSpan.FromHours(hours).HumanizeWithCase(GrammaticalCase.Genitive));
}