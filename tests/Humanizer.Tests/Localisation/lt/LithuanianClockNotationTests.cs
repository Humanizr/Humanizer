namespace Humanizer.Tests.Localisation.lt;

#if NET6_0_OR_GREATER
[UseCulture("lt")]
public class LithuanianClockNotationTests
{
    [Theory]
    [InlineData(0, 0, "nulis valandų")]
    [InlineData(1, 1, "viena valanda viena minutė")]
    [InlineData(5, 9, "penkios valandos devynios minutės")]
    [InlineData(9, 10, "devynios valandos dešimt minučių")]
    [InlineData(10, 11, "dešimt valandų vienuolika minučių")]
    [InlineData(19, 20, "devyniolika valandų dvidešimt minučių")]
    [InlineData(21, 21, "dvidešimt viena valanda dvidešimt viena minutė")]
    [InlineData(23, 59, "dvidešimt trys valandos penkiasdešimt devynios minutės")]
    public void ToClockNotation_DeclinesHoursAndMinutes(int hours, int minutes, string expected) =>
        Assert.Equal(expected, new TimeOnly(hours, minutes).ToClockNotation());

    [Theory]
    [InlineData(2, 2, "dvi valandos dvi minutės")]
    [InlineData(22, 22, "dvidešimt dvi valandos dvidešimt dvi minutės")]
    public void ToClockNotation_UsesFeminineMinuteNumbers(int hours, int minutes, string expected)
    {
        Assert.Equal(expected, new TimeOnly(hours, minutes).ToClockNotation());
    }
}
#endif