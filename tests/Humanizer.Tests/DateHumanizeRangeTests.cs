namespace Humanizer.Tests;

[UseCulture("en-US")]
public class DateHumanizeRangeTests
{
    [Fact]
    public void DateTimeNearTheLimits()
    {
        var min = DateTime.MinValue;
        var max = DateTime.MaxValue;

        Assert.Equal("now", Humanize(min, min));
        Assert.Equal("now", Humanize(max, max));
        Assert.Equal("2 days from now", Humanize(max, max.AddDays(-2)));
        Assert.Equal("2 days ago", Humanize(min, min.AddDays(2)));
    }

    [Fact]
    public void DateTimeOffsetNearTheLimits()
    {
        var strategy = new DefaultDateTimeOffsetHumanizeStrategy();

        Assert.Equal("2 days from now", strategy.Humanize(DateTimeOffset.MaxValue, DateTimeOffset.MaxValue.AddDays(-2), null));
        Assert.Equal("2 days ago", strategy.Humanize(DateTimeOffset.MinValue, DateTimeOffset.MinValue.AddDays(2), null));
    }

#if NET6_0_OR_GREATER
    [Fact]
    public void DateOnlyNearTheLimits()
    {
        var strategy = new DefaultDateOnlyHumanizeStrategy();

        Assert.Equal("2 days from now", strategy.Humanize(DateOnly.MaxValue, DateOnly.MaxValue.AddDays(-2), null));
        Assert.Equal("2 days ago", strategy.Humanize(DateOnly.MinValue, DateOnly.MinValue.AddDays(2), null));
    }
#endif

    [Theory]
    [InlineData("2023-01-31", "2023-02-28", "one month from now")]
    [InlineData("2023-02-01", "2023-01-01", "one month ago")]
    [InlineData("2023-12-15", "2024-01-15", "one month from now")]
    [InlineData("2024-01-15", "2023-12-15", "one month ago")]
    public void OneCalendarMonth(string comparisonBase, string input, string expected) =>
        Assert.Equal(expected, Humanize(Parse(input), Parse(comparisonBase)));

    static string Humanize(DateTime input, DateTime comparisonBase) =>
        new DefaultDateTimeHumanizeStrategy().Humanize(input, comparisonBase, null);

    static DateTime Parse(string date) =>
        DateTime.ParseExact(date, "yyyy-MM-dd", CultureInfo.InvariantCulture);
}