namespace Humanizer.Tests.Localisation.es;

[UseCulture("es")]
public class SpanishCollectionTests
{
    [Theory]
    [InlineData("Pedro", "Ignacio", "Pedro e Ignacio")]
    [InlineData("padres", "hijos", "padres e hijos")]
    [InlineData("francés", "íbero", "francés e íbero")]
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

    [Fact]
    public void KeepsAnExplicitSeparator() =>
        Assert.Equal("Pedro o Ignacio", "Pedro Ignacio".Split(' ').Humanize("o"));
}