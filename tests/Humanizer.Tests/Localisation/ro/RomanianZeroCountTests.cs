namespace Humanizer.Tests.Localisation.ro;

[UseCulture("ro")]
public class RomanianZeroCountTests
{
    [Theory]
    [InlineData(TimeUnit.Millisecond, "0 milisecunde")]
    [InlineData(TimeUnit.Second, "0 secunde")]
    [InlineData(TimeUnit.Minute, "0 minute")]
    [InlineData(TimeUnit.Hour, "0 ore")]
    [InlineData(TimeUnit.Day, "0 zile")]
    [InlineData(TimeUnit.Week, "0 săptămâni")]
    [InlineData(TimeUnit.Month, "0 luni")]
    [InlineData(TimeUnit.Year, "0 ani")]
    public void Humanize_LeavesOutThePrepositionAfterZero(TimeUnit unit, string expected) =>
        Assert.Equal(expected, TimeSpan.Zero.Humanize(minUnit: unit, maxUnit: unit));

    [Theory]
    [InlineData(19, "19 zile")]
    [InlineData(20, "20 de zile")]
    [InlineData(100, "100 de zile")]
    [InlineData(101, "101 zile")]
    [InlineData(200, "200 de zile")]
    public void Humanize_KeepsThePrepositionAfterRoundHundreds(int days, string expected) =>
        Assert.Equal(expected, TimeSpan.FromDays(days).Humanize(maxUnit: TimeUnit.Day));
}