namespace Humanizer.Tests.Localisation.ar;

[UseCulture("ar")]
public class ArabicDurationGenderTests
{
    [Theory]
    [InlineData(TimeUnit.Second, 3, "ثلاث ثوان")]
    [InlineData(TimeUnit.Second, 23, "ثلاث و عشرون ثانية")]
    [InlineData(TimeUnit.Second, 23000, "ثلاثة و عشرون ألف ثانية")]
    [InlineData(TimeUnit.Minute, 3, "ثلاث دقائق")]
    [InlineData(TimeUnit.Hour, 3, "ثلاث ساعات")]
    [InlineData(TimeUnit.Day, 3, "ثلاثة أيام")]
    [InlineData(TimeUnit.Week, 3, "ثلاثة أسابيع")]
    [InlineData(TimeUnit.Month, 3, "ثلاثة أشهر")]
    [InlineData(TimeUnit.Year, 3, "ثلاث سنوات")]
    public void DurationWordsAgreeWithTheUnit(TimeUnit unit, int count, string expected) =>
        Assert.Equal(expected, Configurator.GetFormatter(new("ar")).TimeSpanHumanize(unit, count, toWords: true));
}