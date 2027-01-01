namespace Humanizer.Tests.Localisation.es;

[UseCulture("es")]
public class SpanishTupleTests
{
    [Theory]
    [InlineData(8, "óctuple")]
    [InlineData(9, "nónuplo")]
    [InlineData(10, "décuplo")]
    public void ToTuple(int number, string expected) =>
        Assert.Equal(expected, number.ToTuple());
}