namespace Humanizer.Tests.Localisation.he;

[UseCulture("he")]
public class HebrewDurationGenderTests
{
    [Theory]
    [InlineData(TimeUnit.Second, 3, "שלוש שניות")]
    [InlineData(TimeUnit.Hour, 3, "שלוש שעות")]
    [InlineData(TimeUnit.Day, 3, "שלושה ימים")]
    [InlineData(TimeUnit.Day, 10, "עשרה ימים")]
    [InlineData(TimeUnit.Week, 3, "שלושה שבועות")]
    [InlineData(TimeUnit.Month, 3, "שלושה חודשים")]
    [InlineData(TimeUnit.Year, 3, "שלוש שנים")]
    public void DurationWordsAgreeWithTheUnit(TimeUnit unit, int count, string expected) =>
        Assert.Equal(expected, Configurator.GetFormatter(new("he")).TimeSpanHumanize(unit, count, toWords: true));
}