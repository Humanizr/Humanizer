namespace Humanizer.Tests.Localisation.ga;

[UseCulture("ga")]
public class IrishCountedNounTests
{
    [Theory]
    [InlineData(TimeUnit.Millisecond, "2 mhilleasoicind", "3 mhilleasoicind", "6 mhilleasoicind", "7 milleasoicind", "10 milleasoicind", "11 milleasoicind")]
    [InlineData(TimeUnit.Second, "2 shoicind", "3 shoicind", "6 shoicind", "7 soicind", "10 soicind", "11 soicind")]
    [InlineData(TimeUnit.Minute, "2 nóiméad", "3 nóiméad", "6 nóiméad", "7 nóiméad", "10 nóiméad", "11 nóiméad")]
    [InlineData(TimeUnit.Hour, "2 uair an chloig", "3 uair an chloig", "6 uair an chloig", "7 n-uair an chloig", "10 n-uair an chloig", "11 uair an chloig")]
    [InlineData(TimeUnit.Day, "2 lá", "3 lá", "6 lá", "7 lá", "10 lá", "11 lá")]
    [InlineData(TimeUnit.Week, "2 sheachtain", "3 seachtaine", "6 seachtaine", "7 seachtaine", "10 seachtaine", "11 seachtain")]
    [InlineData(TimeUnit.Month, "2 mhí", "3 mhí", "6 mhí", "7 mí", "10 mí", "11 mí")]
    [InlineData(TimeUnit.Year, "2 bhliain", "3 bliana", "6 bliana", "7 mbliana", "10 mbliana", "11 bliain")]
    public void EveryUnitUsesTheNounFormOfTheNumber(TimeUnit unit, string two, string three, string six, string seven, string ten, string eleven)
    {
        var formatter = Configurator.GetFormatter(CultureInfo.CurrentCulture);
        var cases = (IGrammaticalCaseTimeSpanFormatter)formatter;

        foreach (var (count, expected) in new[] { (2, two), (3, three), (6, six), (7, seven), (10, ten), (11, eleven) })
        {
            Assert.Equal(expected, formatter.TimeSpanHumanize(unit, count));
            Assert.Equal(expected, cases.TimeSpanHumanize(unit, count, GrammaticalCase.Nominative));
            Assert.Equal(expected, cases.TimeSpanHumanize(unit, count, GrammaticalCase.Genitive));
            Assert.Equal($"{expected} ó shin", formatter.DateHumanize(unit, Tense.Past, count));
            Assert.Equal($"i gceann {expected}", formatter.DateHumanize(unit, Tense.Future, count));
        }
    }

    [Theory]
    [InlineData(-7, "7 n-uair an chloig")]
    [InlineData(20, "20 uair an chloig")]
    [InlineData(100, "100 uair an chloig")]
    public void HoursUseTheNounFormOfTheAbsoluteNumber(int hours, string expected) =>
        Assert.Equal(expected, TimeSpan.FromHours(hours).Humanize(maxUnit: TimeUnit.Hour));

    [Theory]
    [InlineData(5, "5 bliana d'aois")]
    [InlineData(8, "8 mbliana d'aois")]
    public void AgeUsesTheNounFormOfTheNumber(int years, string expected) =>
        Assert.Equal(expected, TimeSpan.FromDays(years * 365.2425 + 2).ToAge());
}