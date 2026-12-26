public class TransformersTests
{
    [Theory]
    [InlineData("lower case statement", "Lower Case Statement")]
    [InlineData("Sentence casing", "Sentence Casing")]
    [InlineData("honors UPPER case", "Honors UPPER Case")]
    [InlineData("INvalid caSEs arE corrected", "Invalid Cases Are Corrected")]
    [InlineData("Can deal w 1 letter words as i do", "Can Deal W 1 Letter Words as I Do")]
    [InlineData("  random spaces   are HONORED    too ", "  Random Spaces   Are HONORED    Too ")]
    [InlineData("Title Case", "Title Case")]
    [InlineData("a great movie", "A Great Movie")]
    [InlineData("apostrophe's aren't capitalized", "Apostrophe's Aren't Capitalized")]
    [InlineData("titles with, commas work too", "Titles With, Commas Work Too")]
    [InlineData("", "")]
    [InlineData("NASA and the fbi", "NASA and the Fbi")]
    [InlineData("NASA's mission", "NASA's Mission")]
    [InlineData("the USA's flag", "The USA's Flag")]
    [InlineData("PETE'S DRAGON", "PETE'S DRAGON")]
    [InlineData("mp3 and MP3 player", "Mp3 and MP3 Player")]
    [InlineData("H2O levels in 3D", "H2O Levels in 3D")]
    [InlineData("I'M here", "I'm Here")]
    [InlineData("O'BRIEN won", "O'brien Won")]
    [InlineData("the 1990's", "The 1990's")]
    [InlineData("the lord of the rings", "The Lord of the Rings")]
    [InlineData("rock-and-roll by night", "Rock-and-Roll by Night")]
    [InlineData("hello – world", "Hello – World")]
    public void TransformToTitleCase(string input, string expectedOutput) =>
        Assert.Equal(expectedOutput, input.Transform(To.TitleCase));

    [Theory]
    [InlineData("“hello world”", "“Hello World”")]
    [InlineData("“IBM” report", "“IBM” Report")]
    [InlineData("he read “the lord of the rings”", "He Read “the Lord of the Rings”")]
    [InlineData("‘single’ «double»", "‘Single’ «Double»")]
    [InlineData("¿qué pasa?", "¿Qué Pasa?")]
    [InlineData("…and more", "…And More")]
    [InlineData("before—after", "Before—After")]
    [InlineData("non\u00A0breaking", "Non\u00A0Breaking")]
    [InlineData("🎉party", "🎉Party")]
    public void TransformToTitleCaseIgnoresPunctuationAroundWords(string input, string expectedOutput) =>
        Assert.Equal(expectedOutput, input.Transform(To.TitleCase));

    [Theory]
    [InlineData("don’t stop", "Don’t Stop")]
    [InlineData("NASA’s mission", "NASA’s Mission")]
    [InlineData("MP3 – player", "MP3 – Player")]
    [InlineData("I’M here", "I’m Here")]
    [InlineData("rock’n’roll", "Rock’n’roll")]
    [InlineData("rock'n'roll", "Rock'n'roll")]
    [InlineData("we wouldn't've guessed", "We Wouldn't've Guessed")]
    [InlineData("café and rock'n'roll", "Café and Rock'n'roll")]
    [InlineData("wouldn’t've stopped", "Wouldn’t've Stopped")]
    [InlineData("'one''two'", "'One''Two'")]
    [InlineData("café 'one''two'", "Café 'One''Two'")]
    [InlineData("don'\u00ADt stop", "Don'\u00ADt Stop")]
    [InlineData("d'\u200Damour", "D'\u200Damour")]
    [InlineData("wouldn't'\u00ADve guessed", "Wouldn't'\u00ADve Guessed")]
    [InlineData("col·lecció", "Col·lecció")]
    [InlineData("ի՞նչ", "Ի՞նչ")]
    [InlineData("cafe\u0301 ole\u0301", "Cafe\u0301 Ole\u0301")]
    [InlineData("soft\u00ADhyphen", "Soft\u00ADhyphen")]
    [InlineData("élan’s end", "Élan’s End")]
    [InlineData("d'aujourd’hui", "D'aujourd’hui")]
    [InlineData("l'a\u093Ebc", "L'a\u093Ebc")]
    [InlineData("a\U00010428b", "A\U00010428b")]
    [InlineData("a\U000E0100b", "A\U000E0100b")]
    [InlineData("\U00020000a b", "\U00020000a B")]
    public void TransformToTitleCaseKeepsMarksInsideWords(string input, string expectedOutput) =>
        Assert.Equal(expectedOutput, input.Transform(To.TitleCase));

    [Theory, UseCulture("tr-TR")]
    [InlineData("istanbul is in turkey", "İstanbul İs in Turkey")]
    [InlineData("TITLE WITH I", "TITLE WITH I")]
    public void TransformToTitleCaseUsesTurkishCasing(string input, string expectedOutput) =>
        Assert.Equal(expectedOutput, input.Transform(To.TitleCase));

    [Fact]
    public void TransformToTitleCaseUsesCultureSensitiveLowercase()
    {
        var culture = new CultureInfo("el-GR");
        const string input = "οΣΟΣ";
        var expected = culture.TextInfo.ToUpper(input[0]) + culture.TextInfo.ToLower(input[1..]);

        Assert.Equal(expected, input.Transform(culture, To.TitleCase));
    }

    [Theory]
    [InlineData("lower case statement", "lower case statement")]
    [InlineData("Sentence casing", "sentence casing")]
    [InlineData("No honor for UPPER case", "no honor for upper case")]
    [InlineData("Title Case", "title case")]
    public void TransformToLowerCase(string input, string expectedOutput) =>
        Assert.Equal(expectedOutput, input.Transform(To.LowerCase));

    [Theory]
    [InlineData("", "")]
    [InlineData("lower case statement", "Lower case statement")]
    [InlineData("Sentence casing", "Sentence casing")]
    [InlineData("honors UPPER case", "Honors UPPER case")]
    [InlineData("hello. world? yes! no", "Hello. world? yes! no")]
    [InlineData("first.\nsecond!\n\nthird?", "First.\nsecond!\n\nthird?")]
    [InlineData("  hello", "  hello")]
    [InlineData("123 hello", "123 hello")]
    [InlineData("NASA and the FBI", "NASA and the FBI")]
    public void TransformToSentenceCase(string input, string expectedOutput) =>
        Assert.Equal(expectedOutput, input.Transform(To.SentenceCase));

    [Theory]
    [InlineData("tr-TR", "istanbul. izmir", "İstanbul. izmir")]
    [InlineData("fr-FR", "égoïste. déjà", "Égoïste. déjà")]
    public void TransformToSentenceCaseUsesSpecifiedCulture(string cultureName, string input, string expectedOutput) =>
        Assert.Equal(expectedOutput, input.Transform(new(cultureName), To.SentenceCase));

    [Theory]
    [InlineData("lower case statement", "LOWER CASE STATEMENT")]
    [InlineData("Sentence casing", "SENTENCE CASING")]
    [InlineData("Title Case", "TITLE CASE")]
    public void TransformToUpperCase(string input, string expectedOutput) =>
        Assert.Equal(expectedOutput, input.Transform(To.UpperCase));
}