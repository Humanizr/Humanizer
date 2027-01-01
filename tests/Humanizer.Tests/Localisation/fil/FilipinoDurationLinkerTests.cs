namespace Humanizer.Tests.Localisation.fil;

[UseCulture("fil")]
public class FilipinoDurationLinkerTests
{
    [Theory]
    [InlineData(1, "isang minuto")]
    [InlineData(2, "dalawang minuto")]
    [InlineData(3, "tatlong minuto")]
    [InlineData(4, "apat na minuto")]
    [InlineData(6, "anim na minuto")]
    [InlineData(9, "siyam na minuto")]
    [InlineData(10, "sampung minuto")]
    [InlineData(14, "labing-apat na minuto")]
    [InlineData(20, "dalawampung minuto")]
    [InlineData(100, "isang daang minuto")]
    [InlineData(1000, "isang libong minuto")]
    public void WordsAreLinkedToTheUnit(int minutes, string expected) =>
        Assert.Equal(expected, TimeSpan.FromMinutes(minutes).Humanize(minUnit: TimeUnit.Minute, maxUnit: TimeUnit.Minute, toWords: true));

    [Theory]
    [InlineData(TimeUnit.Millisecond, "dalawang milisegundo", "apat na milisegundo")]
    [InlineData(TimeUnit.Second, "dalawang segundo", "apat na segundo")]
    [InlineData(TimeUnit.Hour, "dalawang oras", "apat na oras")]
    [InlineData(TimeUnit.Day, "dalawang araw", "apat na araw")]
    [InlineData(TimeUnit.Week, "dalawang linggo", "apat na linggo")]
    [InlineData(TimeUnit.Month, "dalawang buwan", "apat na buwan")]
    [InlineData(TimeUnit.Year, "dalawang taon", "apat na taon")]
    public void EveryUnitIsLinked(TimeUnit unit, string two, string four)
    {
        var formatter = Configurator.GetFormatter(CultureInfo.CurrentCulture);

        Assert.Equal(two, formatter.TimeSpanHumanize(unit, 2, toWords: true));
        Assert.Equal(four, formatter.TimeSpanHumanize(unit, 4, toWords: true));
    }

    [Theory]
    [InlineData(1, "1 minuto")]
    [InlineData(2, "2 minuto")]
    [InlineData(4, "4 minuto")]
    public void DigitsTakeNoLinker(int minutes, string expected) =>
        Assert.Equal(expected, TimeSpan.FromMinutes(minutes).Humanize());

    [Fact]
    public void AgeInWordsIsLinked() =>
        Assert.Equal("dalawang taon na gulang", TimeSpan.FromDays(750).ToAge(toWords: true));
}