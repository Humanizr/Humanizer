namespace Humanizer.Tests.Localisation.el;

[UseCulture("el")]
public class GreekNumberToWordsTests
{
    static readonly CultureInfo El = new("el");

    [Theory]
    [InlineData(900, GrammaticalGender.Masculine, "εννιακόσια")]
    [InlineData(900, GrammaticalGender.Feminine, "εννιακόσιες")]
    [InlineData(900, GrammaticalGender.Neuter, "εννιακόσια")]
    [InlineData(1900, GrammaticalGender.Feminine, "χίλια εννιακόσιες")]
    public void ToWords_UsesRequestedGender(int number, GrammaticalGender gender, string expected) =>
        Assert.Equal(expected, number.ToWords(gender, El));

    [Theory]
    [InlineData(3_000, "τρεις χιλιάδες")]
    [InlineData(13_000, "δεκατρείς χιλιάδες")]
    [InlineData(14_000, "δεκατέσσερις χιλιάδες")]
    [InlineData(23_000, "είκοσι τρεις χιλιάδες")]
    public void ToWords_AccentsThreeOnlyInsideThirteen(int number, string expected)
    {
        Assert.Equal(expected, number.ToWords(El));
        Assert.Equal(number, expected.ToNumber(El));
    }

    [Theory]
    [InlineData(400, "τετρακοσιοστός")]
    [InlineData(421, "τετρακοσιοστός εικοστός πρώτος")]
    public void ToOrdinalWords_WritesFourHundredth(int number, string expected) =>
        Assert.Equal(expected, number.ToOrdinalWords(El));

    [Theory]
    [InlineData(2, GrammaticalGender.Masculine, "δεύτερος")]
    [InlineData(2, GrammaticalGender.Feminine, "δεύτερη")]
    [InlineData(2, GrammaticalGender.Neuter, "δεύτερο")]
    [InlineData(20, GrammaticalGender.Feminine, "εικοστή")]
    [InlineData(20, GrammaticalGender.Neuter, "εικοστό")]
    [InlineData(1_121, GrammaticalGender.Feminine, "χιλιοστή εκατοστή εικοστή πρώτη")]
    public void ToOrdinalWords_UsesRequestedGender(int number, GrammaticalGender gender, string expected)
    {
        Assert.Equal(expected, number.ToOrdinalWords(gender, El));
        Assert.Equal(expected, number.ToOrdinalWords(gender, WordForm.Normal, El));
    }

    [Fact]
    public void ToOrdinalWords_IsMasculineByDefault() =>
        Assert.Equal("δεύτερος", 2.ToOrdinalWords(El));

    [Fact]
    public void ToWords_UsesDefaultGender() =>
        Assert.Equal("εννιακόσια", 900.ToWords(El));

    [Fact]
    public void ToWords_WithWordForm_UsesRequestedGender() =>
        Assert.Equal("εννιακόσιες", 900.ToWords(WordForm.Normal, GrammaticalGender.Feminine, El));
}