public class PrepositionTests
{
    [Fact]
    public void AtMidnight()
    {
        var now = DateTime.Now;
        var midnight = now.AtMidnight();
        Assert.Equal(new(now.Year, now.Month, now.Day), midnight);
    }

    [Fact]
    public void AtNoon()
    {
        var now = DateTime.Now;
        var noon = now.AtNoon();
        Assert.Equal(new(now.Year, now.Month, now.Day, 12, 0, 0), noon);
    }

    [Theory]
    [InlineData(DateTimeKind.Utc)]
    [InlineData(DateTimeKind.Local)]
    [InlineData(DateTimeKind.Unspecified)]
    public void SettingTimePreservesKind(DateTimeKind kind)
    {
        var date = new DateTime(2024, 5, 6, 7, 8, 9, kind).AddTicks(1234);
        var result = date.At(10, 11, 12, 345);

        Assert.Equal(new DateTime(2024, 5, 6, 10, 11, 12, 345), result);
        Assert.Equal(kind, result.Kind);
        Assert.Equal(kind, date.AtMidnight().Kind);
        Assert.Equal(kind, date.AtNoon().Kind);
    }

    [Theory]
    [InlineData(DateTimeKind.Utc)]
    [InlineData(DateTimeKind.Local)]
    [InlineData(DateTimeKind.Unspecified)]
    public void InYear(DateTimeKind kind)
    {
        var date = new DateTime(2024, 5, 6, 7, 8, 9, 123, kind).AddTicks(4567);
        var result = date.In(2012);

        Assert.Equal(kind, result.Kind);
        Assert.Equal(new DateTime(2012, 5, 6).Add(date.TimeOfDay), result);
    }

    [Fact]
    public void InYearRejectsInvalidLeapDay() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new DateTime(2024, 2, 29).In(2023));
}