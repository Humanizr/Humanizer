namespace Humanizer.Tests.Localisation.zh_Hans;

#if NET6_0_OR_GREATER
[UseCulture("zh-Hans")]
public class SimplifiedChineseClockNotationTests
{
    [Theory]
    [InlineData(0, "晚上十二点")]
    [InlineData(1, "凌晨一点")]
    [InlineData(5, "凌晨五点")]
    [InlineData(6, "上午六点")]
    [InlineData(11, "上午十一点")]
    [InlineData(12, "下午十二点")]
    [InlineData(20, "下午八点")]
    [InlineData(21, "晚上九点")]
    public void ToClockNotation_UsesDayPeriodBoundaries(int hour, string expected) =>
        Assert.Equal(expected, new TimeOnly(hour, 0).ToClockNotation());
}
#endif