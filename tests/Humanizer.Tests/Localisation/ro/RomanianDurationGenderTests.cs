namespace Humanizer.Tests.Localisation.ro;

[UseCulture("ro")]
public class RomanianDurationGenderTests
{
    [Theory]
    [InlineData(TimeUnit.Second, 2, "două secunde")]
    [InlineData(TimeUnit.Minute, 2, "două minute")]
    [InlineData(TimeUnit.Minute, 21, "douăzeci și unu de minute")]
    [InlineData(TimeUnit.Hour, 2, "două ore")]
    [InlineData(TimeUnit.Hour, 21, "douăzeci și una de ore")]
    [InlineData(TimeUnit.Day, 2, "două zile")]
    [InlineData(TimeUnit.Week, 2, "două săptămâni")]
    [InlineData(TimeUnit.Month, 2, "două luni")]
    [InlineData(TimeUnit.Year, 2, "doi ani")]
    public void DurationWordsAgreeWithTheUnit(TimeUnit unit, int count, string expected) =>
        Assert.Equal(expected, Configurator.GetFormatter(new("ro")).TimeSpanHumanize(unit, count, toWords: true));
}