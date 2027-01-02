namespace Humanizer.Tests.Localisation.da;

[UseCulture("da")]
public class DanishNumberToWordsTests
{
    [Theory]
    [InlineData(0, "nulte")]
    [InlineData(1, "første")]
    [InlineData(2, "anden")]
    [InlineData(12, "tolvte")]
    [InlineData(21, "enogtyvende")]
    [InlineData(30, "tredivte")]
    [InlineData(50, "halvtredsindstyvende")]
    [InlineData(100, "hundrede")]
    [InlineData(101, "hundrede og første")]
    [InlineData(1_000, "tusinde")]
    [InlineData(1_000_000, "millionte")]
    public void ToOrdinalWords(int number, string expected) =>
        Assert.Equal(expected, number.ToOrdinalWords());

    [Fact]
    public void ToNumberReadsWhatToWordsAndToOrdinalWordsWrite()
    {
        for (var number = -2_000; number < 2_000; number++)
        {
            Assert.Equal(number, number.ToWords().ToNumber(CultureInfo.CurrentCulture));
            Assert.Equal(number, number.ToOrdinalWords().ToNumber(CultureInfo.CurrentCulture));
        }
    }
}