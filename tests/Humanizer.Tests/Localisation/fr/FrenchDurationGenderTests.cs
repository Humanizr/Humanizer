namespace Humanizer.Tests.Localisation.fr;

[UseCulture("fr")]
public class FrenchDurationGenderTests
{
    [Theory]
    [InlineData(TimeUnit.Second, 21, "vingt et une secondes")]
    [InlineData(TimeUnit.Minute, 21, "vingt et une minutes")]
    [InlineData(TimeUnit.Hour, 21, "vingt et une heures")]
    [InlineData(TimeUnit.Hour, 2, "deux heures")]
    [InlineData(TimeUnit.Day, 21, "vingt et un jours")]
    [InlineData(TimeUnit.Week, 21, "vingt et une semaines")]
    [InlineData(TimeUnit.Month, 21, "vingt et un mois")]
    [InlineData(TimeUnit.Year, 21, "vingt et un ans")]
    public void DurationWordsAgreeWithTheUnit(TimeUnit unit, int count, string expected) =>
        Assert.Equal(expected, Configurator.GetFormatter(new("fr")).TimeSpanHumanize(unit, count, toWords: true));
}