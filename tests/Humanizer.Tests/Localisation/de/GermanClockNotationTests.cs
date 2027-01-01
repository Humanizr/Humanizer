namespace Humanizer.Tests.Localisation.de;

#if NET6_0_OR_GREATER
[UseCulture("de")]
public class GermanClockNotationTests
{
    [Theory]
    [InlineData(1, 0, "ein Uhr")]
    [InlineData(13, 0, "ein Uhr")]
    [InlineData(1, 1, "ein Uhr eins")]
    [InlineData(1, 5, "fünf nach eins")]
    [InlineData(0, 30, "halb eins")]
    [InlineData(0, 45, "viertel vor eins")]
    [InlineData(2, 0, "zwei Uhr")]
    [InlineData(2, 1, "zwei Uhr eins")]
    public void ToClockNotation_UsesEinOnlyBeforeUhr(int hour, int minute, string expected) =>
        Assert.Equal(expected, new TimeOnly(hour, minute).ToClockNotation());

    [Theory]
    [InlineData("de-CH")]
    [InlineData("de-LI")]
    public void ToClockNotation_VariantsInheritHourOne(string culture) =>
        Assert.Equal("ein Uhr", new TimeOnly(1, 0).ToClockNotation(ClockNotationRounding.None, new CultureInfo(culture)));
}
#endif