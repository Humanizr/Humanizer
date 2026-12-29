namespace Humanizer.Tests.Localisation.fil;

[UseCulture("fil")]
public class FilipinoNumberToWordsTests
{
    [Theory]
    [InlineData(11_000, "labing-isang libo")]
    [InlineData(12_000, "labing-dalawang libo")]
    [InlineData(13_000, "labing-tatlong libo")]
    [InlineData(14_000, "labing-apat na libo")]
    [InlineData(15_000, "labing-limang libo")]
    [InlineData(16_000, "labing-anim na libo")]
    [InlineData(17_000, "labing-pitong libo")]
    [InlineData(18_000, "labing-walong libo")]
    [InlineData(19_000, "labing-siyam na libo")]
    [InlineData(21_000, "dalawampu't isang libo")]
    [InlineData(114_000, "isang daan at labing-apat na libo")]
    [InlineData(12_000_000, "labing-dalawang milyon")]
    [InlineData(-14_000, "minus labing-apat na libo")]
    [InlineData(4_014, "apat na libo labing-apat")]
    public void ToWordsLinksTheCountToTheScale(int number, string expected) =>
        Assert.Equal(expected, number.ToWords());
}