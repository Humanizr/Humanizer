namespace Humanizer.Tests.Localisation.id;

[UseCulture("id")]
public class IndonesianCollectionTests
{
    [Theory]
    [InlineData("", new string[] { })]
    [InlineData("buku", new[] { "buku" })]
    [InlineData("buku dan majalah", new[] { "buku", "majalah" })]
    [InlineData("buku, majalah, dan jurnal", new[] { "buku", "majalah", "jurnal" })]
    [InlineData("telepon, komputer, buku, dan majalah", new[] { "telepon", "komputer", "buku", "majalah" })]
    public void Humanize_WritesACommaBeforeDan(string expected, string[] items) =>
        Assert.Equal(expected, items.Humanize());

    [Theory]
    [InlineData("buku atau majalah", new[] { "buku", "majalah" })]
    [InlineData("buku, majalah, atau jurnal", new[] { "buku", "majalah", "jurnal" })]
    public void Humanize_WritesTheSameCommaBeforeAnotherConjunction(string expected, string[] items) =>
        Assert.Equal(expected, items.Humanize("atau"));
}