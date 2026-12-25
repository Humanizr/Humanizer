namespace Humanizer.Tests;

[UseCulture("en-US")]
public class DateHumanizeRangeTests
{
    [Fact]
    public void DateTimeNearTheLimits()
    {
        var min = DateTime.SpecifyKind(DateTime.MinValue, DateTimeKind.Utc);
        var max = DateTime.SpecifyKind(DateTime.MaxValue, DateTimeKind.Utc);

        Assert.Equal("now", min.Humanize(true, min));
        Assert.Equal("now", max.Humanize(true, max));
        Assert.Equal("2 days from now", max.Humanize(true, max.AddDays(-2)));
        Assert.Equal("2 days ago", min.Humanize(true, min.AddDays(2)));
    }

    [Fact]
    public void DateTimeOffsetNearTheLimits()
    {
        Assert.Equal("2 days from now", DateTimeOffset.MaxValue.Humanize(DateTimeOffset.MaxValue.AddDays(-2)));
        Assert.Equal("2 days ago", DateTimeOffset.MinValue.Humanize(DateTimeOffset.MinValue.AddDays(2)));
    }

#if NET6_0_OR_GREATER
    [Fact]
    public void DateOnlyNearTheLimits()
    {
        Assert.Equal("2 days from now", DateOnly.MaxValue.Humanize(DateOnly.MaxValue.AddDays(-2)));
        Assert.Equal("2 days ago", DateOnly.MinValue.Humanize(DateOnly.MinValue.AddDays(2)));
    }
#endif

    [Theory]
    [InlineData("2023-01-31", "2023-02-28", "one month from now")]
    [InlineData("2023-02-01", "2023-01-01", "one month ago")]
    [InlineData("2023-12-15", "2024-01-15", "one month from now")]
    [InlineData("2024-01-15", "2023-12-15", "one month ago")]
    public void OneCalendarMonth(string comparisonBase, string input, string expected) =>
        Assert.Equal(expected, Parse(input).Humanize(true, Parse(comparisonBase)));

    static DateTime Parse(string date) =>
        DateTime.SpecifyKind(DateTime.ParseExact(date, "yyyy-MM-dd", CultureInfo.InvariantCulture), DateTimeKind.Utc);
}