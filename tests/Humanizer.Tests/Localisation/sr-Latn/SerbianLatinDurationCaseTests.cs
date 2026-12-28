namespace Humanizer.Tests.Localisation.sr_Latn;

[UseCulture("sr-Latn")]
public class SerbianLatinDurationCaseTests
{
    [Theory]
    [InlineData(1, "1 sata")]
    [InlineData(2, "2 sata")]
    [InlineData(5, "5 sati")]
    [InlineData(11, "11 sati")]
    public void GenitiveHoursMatchTheCount(int hours, string expected) =>
        Assert.Equal(expected, TimeSpan.FromHours(hours).HumanizeWithCase(GrammaticalCase.Genitive));
}