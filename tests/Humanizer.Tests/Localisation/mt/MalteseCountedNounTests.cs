namespace Humanizer.Tests.Localisation.mt;

[UseCulture("mt")]
public class MalteseCountedNounTests
{
    [Theory]
    [InlineData(0, "0 minuti")]
    [InlineData(1, "minuta")]
    [InlineData(2, "2 minuti")]
    [InlineData(3, "3 minuti")]
    [InlineData(10, "10 minuti")]
    [InlineData(11, "11-il minuta")]
    [InlineData(19, "19-il minuta")]
    [InlineData(20, "20 minuta")]
    [InlineData(59, "59 minuta")]
    [InlineData(100, "100 minuta")]
    [InlineData(101, "101 minuta")]
    [InlineData(102, "102 minuta")]
    [InlineData(103, "103 minuti")]
    [InlineData(110, "110 minuti")]
    [InlineData(111, "111-il minuta")]
    [InlineData(120, "120 minuta")]
    public void DurationUsesTheNounFormOfTheNumber(int minutes, string expected) =>
        Assert.Equal(expected, TimeSpan.FromMinutes(minutes).Humanize(minUnit: TimeUnit.Minute, maxUnit: TimeUnit.Minute));

    [Theory]
    [InlineData(TimeUnit.Millisecond, "11-il millisekonda", "20 millisekonda")]
    [InlineData(TimeUnit.Second, "11-il sekonda", "20 sekonda")]
    [InlineData(TimeUnit.Hour, "11-il siegħa", "20 siegħa")]
    [InlineData(TimeUnit.Day, "11-il ġurnata", "20 ġurnata")]
    [InlineData(TimeUnit.Week, "11-il ġimgħa", "20 ġimgħa")]
    [InlineData(TimeUnit.Month, "11-il xahar", "20 xahar")]
    [InlineData(TimeUnit.Year, "11-il sena", "20 sena")]
    public void EveryDurationUnitUsesTheSingularAfterTen(TimeUnit unit, string eleven, string twenty)
    {
        var formatter = Configurator.GetFormatter(CultureInfo.CurrentCulture);

        Assert.Equal(eleven, formatter.TimeSpanHumanize(unit, 11));
        Assert.Equal(twenty, formatter.TimeSpanHumanize(unit, 20));
    }

    [Theory]
    [InlineData(TimeUnit.Second, 45, "45 sekonda ilu", "45 sekonda oħra")]
    [InlineData(TimeUnit.Minute, 12, "12-il minuta ilu", "12-il minuta oħra")]
    [InlineData(TimeUnit.Hour, 23, "23 siegħa ilu", "23 siegħa oħra")]
    [InlineData(TimeUnit.Day, 5, "5 jiem ilu", "5 jiem oħra")]
    [InlineData(TimeUnit.Day, 15, "15-il ġurnata ilu", "15-il ġurnata oħra")]
    [InlineData(TimeUnit.Week, 2, "ġimgħatejn ilu", "ġimgħatejn oħra")]
    [InlineData(TimeUnit.Month, 11, "11-il xahar ilu", "11-il xahar oħra")]
    [InlineData(TimeUnit.Year, 103, "103 snin ilu", "103 snin oħra")]
    [InlineData(TimeUnit.Year, 120, "120 sena ilu", "120 sena oħra")]
    public void RelativeDateUsesTheNounFormOfTheNumber(TimeUnit unit, int count, string past, string future)
    {
        var formatter = Configurator.GetFormatter(CultureInfo.CurrentCulture);

        Assert.Equal(past, formatter.DateHumanize(unit, Tense.Past, count));
        Assert.Equal(future, formatter.DateHumanize(unit, Tense.Future, count));
    }

    [Fact]
    public void WordsKeepTheLinkerOfTheTeens() =>
        Assert.Equal("ħdax-il minuta", TimeSpan.FromMinutes(11).Humanize(toWords: true));
}