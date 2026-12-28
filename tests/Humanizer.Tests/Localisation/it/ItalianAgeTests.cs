namespace Humanizer.Tests.Localisation.it;

[UseCulture("it")]
public class ItalianAgeTests
{
    [Theory]
    [InlineData(7, "1 settimana")]
    [InlineData(366, "1 anno")]
    [InlineData(731, "2 anni")]
    public void ToAge_DoesNotRepeatTheUnit(int days, string expected) =>
        Assert.Equal(expected, TimeSpan.FromDays(days).ToAge());
}