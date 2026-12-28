namespace Humanizer.Tests.Localisation.pl;

[UseCulture("pl")]
public class PolishDurationGenderTests
{
    [Theory]
    [InlineData(TimeUnit.Second, 2, "dwie sekundy")]
    [InlineData(TimeUnit.Minute, 2, "dwie minuty")]
    [InlineData(TimeUnit.Hour, 2, "dwie godziny")]
    [InlineData(TimeUnit.Hour, 5, "pięć godzin")]
    [InlineData(TimeUnit.Hour, 22, "dwadzieścia dwie godziny")]
    [InlineData(TimeUnit.Day, 2, "dwa dni")]
    [InlineData(TimeUnit.Week, 2, "dwa tygodnie")]
    [InlineData(TimeUnit.Month, 2, "dwa miesiące")]
    [InlineData(TimeUnit.Year, 2, "dwa lata")]
    public void DurationWordsAgreeWithTheUnit(TimeUnit unit, int count, string expected) =>
        Assert.Equal(expected, Configurator.GetFormatter(new("pl")).TimeSpanHumanize(unit, count, toWords: true));
}