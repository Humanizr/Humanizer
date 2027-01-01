namespace Humanizer.Tests.Localisation.ky;

[UseCulture("ky")]
public class KyrgyzAgeTests
{
    [Theory]
    [InlineData(31, "1 ай")]
    [InlineData(366, "1 жыл")]
    [InlineData(731, "2 жыл")]
    public void ToAge_DoesNotRepeatTheUnit(int days, string expected) =>
        Assert.Equal(expected, TimeSpan.FromDays(days).ToAge());
}