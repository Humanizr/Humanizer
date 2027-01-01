namespace Humanizer.Tests.Localisation.el;

[UseCulture("el")]
public class GreekDurationGenderTests
{
    [Theory]
    [InlineData(TimeUnit.Second, 3, "τρία δευτερόλεπτα")]
    [InlineData(TimeUnit.Hour, 3, "τρεις ώρες")]
    [InlineData(TimeUnit.Hour, 21, "είκοσι μία ώρες")]
    [InlineData(TimeUnit.Day, 4, "τέσσερις μέρες")]
    [InlineData(TimeUnit.Week, 3, "τρεις βδομάδες")]
    [InlineData(TimeUnit.Month, 3, "τρεις μήνες")]
    [InlineData(TimeUnit.Year, 3, "τρία χρόνια")]
    public void DurationWordsAgreeWithTheUnit(TimeUnit unit, int count, string expected) =>
        Assert.Equal(expected, Configurator.GetFormatter(new("el")).TimeSpanHumanize(unit, count, toWords: true));
}