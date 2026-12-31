namespace Humanizer.Tests.Localisation.es;

[UseCulture("es")]
public class SpanishCollectionTests
{
    [Theory]
    [InlineData("Pedro", "Ignacio", "Pedro e Ignacio")]
    [InlineData("padres", "hijos", "padres e hijos")]
    [InlineData("francés", "íbero", "francés e íbero")]
    [InlineData("aes", "íes", "aes e íes")]
    [InlineData("Dell", "IBM", "Dell e IBM")]
    [InlineData("a", "i", "a e i")]
    public void UsesEBeforeAnISound(string first, string second, string expected) =>
        Assert.Equal(expected, new[] { first, second }.Humanize());

    [Theory]
    [InlineData("Ana", "Pedro", "Ana y Pedro")]
    [InlineData("agua", "hielo", "agua y hielo")]
    [InlineData("átomo", "ion", "átomo y ion")]
    [InlineData("Mac", "iPhone", "Mac y iPhone")]
    [InlineData("a", "h", "a y h")]
    public void KeepsYBeforeOtherSounds(string first, string second, string expected) =>
        Assert.Equal(expected, new[] { first, second }.Humanize());

    [Theory]
    [InlineData("Ana Inés Isabel", "Ana, Inés e Isabel")]
    [InlineData("Isabel Inés Ana", "Isabel, Inés y Ana")]
    public void ChecksOnlyTheLastItem(string names, string expected) =>
        Assert.Equal(expected, names.Split(' ').Humanize());

    [Theory]
    [InlineData("o", "Pedro o Ignacio")]
    [InlineData("y", "Pedro y Ignacio")]
    public void KeepsAnExplicitSeparator(string separator, string expected) =>
        Assert.Equal(expected, "Pedro Ignacio".Split(' ').Humanize(separator));
}