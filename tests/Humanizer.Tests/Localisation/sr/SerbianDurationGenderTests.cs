namespace Humanizer.Tests.Localisation.sr;

[UseCulture("sr")]
public class SerbianDurationGenderTests
{
    [Theory]
    [InlineData(TimeUnit.Second, 2, "две секунде")]
    [InlineData(TimeUnit.Minute, 2, "два минута")]
    [InlineData(TimeUnit.Minute, 21, "двадесет један минут")]
    [InlineData(TimeUnit.Hour, 2, "два сата")]
    [InlineData(TimeUnit.Day, 2, "два дана")]
    [InlineData(TimeUnit.Week, 2, "две недеље")]
    [InlineData(TimeUnit.Month, 2, "два месеца")]
    [InlineData(TimeUnit.Year, 2, "две године")]
    [InlineData(TimeUnit.Year, 21, "двадесет једна година")]
    public void DurationWordsAgreeWithTheUnit(TimeUnit unit, int count, string expected) =>
        Assert.Equal(expected, Configurator.GetFormatter(new("sr")).TimeSpanHumanize(unit, count, toWords: true));
}