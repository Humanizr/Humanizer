namespace Humanizer.Tests.Localisation.fil;

#if NET6_0_OR_GREATER
[UseCulture("fil")]
public class FilipinoClockNotationTests
{
    [Theory]
    [InlineData(1, 0, "ala una ng umaga")]
    [InlineData(13, 5, "ala una singko ng hapon")]
    [InlineData(2, 0, "alas dos ng umaga")]
    [InlineData(12, 0, "alas dose ng hapon")]
    [InlineData(15, 23, "alas tres beinte-tres ng hapon")]
    public void ToClockNotation_UsesAlasAfterOne(int hour, int minute, string expected) =>
        Assert.Equal(expected, new TimeOnly(hour, minute).ToClockNotation());
}
#endif