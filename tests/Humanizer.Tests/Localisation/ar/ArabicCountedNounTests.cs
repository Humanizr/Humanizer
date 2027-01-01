namespace Humanizer.Tests.Localisation.ar;

[UseCulture("ar")]
public class ArabicCountedNounTests
{
    [Theory]
    [InlineData(0, "0 يوم")]
    [InlineData(2, "يومين")]
    [InlineData(3, "3 أيام")]
    [InlineData(10, "10 أيام")]
    [InlineData(11, "11 يوما")]
    [InlineData(20, "20 يوما")]
    [InlineData(99, "99 يوما")]
    [InlineData(100, "100 يوم")]
    [InlineData(102, "102 يوم")]
    [InlineData(103, "103 أيام")]
    [InlineData(110, "110 أيام")]
    [InlineData(111, "111 يوما")]
    [InlineData(200, "200 يوم")]
    public void DurationUsesTheNounFormOfTheNumber(int days, string expected) =>
        Assert.Equal(expected, TimeSpan.FromDays(days).Humanize(minUnit: TimeUnit.Day, maxUnit: TimeUnit.Day));

    [Theory]
    [InlineData(TimeUnit.Second, "11 ثانية", "103 ثوان")]
    [InlineData(TimeUnit.Minute, "11 دقيقة", "103 دقائق")]
    [InlineData(TimeUnit.Hour, "11 ساعة", "103 ساعات")]
    [InlineData(TimeUnit.Week, "11 أسبوعا", "103 أسابيع")]
    [InlineData(TimeUnit.Month, "11 شهرا", "103 أشهر")]
    [InlineData(TimeUnit.Year, "11 سنة", "103 سنوات")]
    public void EveryDurationUnitUsesTheNounFormOfTheNumber(TimeUnit unit, string eleven, string hundredAndThree)
    {
        var formatter = Configurator.GetFormatter(CultureInfo.CurrentCulture);

        Assert.Equal(eleven, formatter.TimeSpanHumanize(unit, 11));
        Assert.Equal(hundredAndThree, formatter.TimeSpanHumanize(unit, 103));
    }

    [Theory]
    [InlineData(TimeUnit.Hour, 103, "منذ 103 ساعات", "في غضون 103 ساعات من الآن")]
    [InlineData(TimeUnit.Day, 15, "منذ 15 يوما", "في غضون 15 يوما من الآن")]
    [InlineData(TimeUnit.Week, 1, "منذ أسبوع واحد", "في غضون أسبوع واحد من الآن")]
    [InlineData(TimeUnit.Week, 2, "منذ أسبوعين", "في غضون أسبوعين من الآن")]
    [InlineData(TimeUnit.Week, 3, "منذ 3 أسابيع", "في غضون 3 أسابيع من الآن")]
    [InlineData(TimeUnit.Week, 11, "منذ 11 أسبوعا", "في غضون 11 أسبوعا من الآن")]
    [InlineData(TimeUnit.Month, 11, "منذ 11 شهرا", "في غضون 11 شهرا من الآن")]
    [InlineData(TimeUnit.Year, 11, "منذ 11 عاما", "في غضون 11 سنة من الآن")]
    [InlineData(TimeUnit.Year, 100, "منذ 100 عام", "في غضون 100 سنة من الآن")]
    [InlineData(TimeUnit.Year, 103, "منذ 103 أعوام", "في غضون 103 سنوات من الآن")]
    public void RelativeDateUsesTheNounFormOfTheNumber(TimeUnit unit, int count, string past, string future)
    {
        var formatter = Configurator.GetFormatter(CultureInfo.CurrentCulture);

        Assert.Equal(past, formatter.DateHumanize(unit, Tense.Past, count));
        Assert.Equal(future, formatter.DateHumanize(unit, Tense.Future, count));
    }

    [Theory]
    [InlineData(3)]
    [InlineData(11)]
    [InlineData(100)]
    [InlineData(103)]
    public void DurationAgreesWithTheCaseAwareAccusative(int days) =>
        Assert.Equal(
            TimeSpan.FromDays(days).HumanizeWithCase(GrammaticalCase.Accusative, maxUnit: TimeUnit.Day, minUnit: TimeUnit.Day),
            TimeSpan.FromDays(days).Humanize(maxUnit: TimeUnit.Day, minUnit: TimeUnit.Day));
}