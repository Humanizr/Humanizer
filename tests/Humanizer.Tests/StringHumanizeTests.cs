public class StringHumanizeTests
{
    [Theory, UseCulture("en-US")]
    [InlineData("PascalCaseInputStringIsTurnedIntoSentence", "Pascal case input string is turned into sentence")]
    [InlineData("WhenIUseAnInputAHere", "When I use an input a here")]
    [InlineData("10IsInTheBegining", "10 is in the begining")]
    [InlineData("NumberIsFollowedByLowerCase5th", "Number is followed by lower case 5th")]
    [InlineData("NumberIsAtTheEnd100", "Number is at the end 100")]
    [InlineData("Version1.2.3IsReleased", "Version 1.2.3 is released")]
    [InlineData("ip 10.0.0.1", "Ip 10.0.0.1")]
    [InlineData("Upgrade to 1.2.3.", "Upgrade to 1.2.3")]
    [InlineData("XIsFirstWordInTheSentence", "X is first word in the sentence")]
    [InlineData("XIsFirstWordInTheSentence ThenThereIsASpace", "X is first word in the sentence then there is a space")]
    [InlineData("ContainsSpecial?)@Characters", "Contains special characters")]
    [InlineData("a", "A")]
    [InlineData("A", "A")]
    [InlineData("?)@", "")]
    [InlineData("?", "")]
    [InlineData("", "")]
    [InlineData("JeNeParlePasFrançais", "Je ne parle pas français")]
    public void CanHumanizeStringInPascalCase(string input, string expectedResult) =>
        Assert.Equal(expectedResult, input.Humanize());

    [Theory, UseCulture("tr-TR")]
    [InlineData("istanbul", "İstanbul")]
    [InlineData("diyarbakır", "Diyarbakır")]
    public void CanHumanizeStringInPascalCaseInTurkish(string input, string expectedResult) =>
        Assert.Equal(expectedResult, input.Humanize());

    [Theory, UseCulture("tr-TR")]
    [InlineData("istanbulInputString", "İstanbul Input String")]
    public void CanHumanizeStringIntoTitleCaseInTurkish(string input, string expectedResult) =>
        Assert.Equal(expectedResult, input.Humanize(LetterCasing.Title));

    [Theory, UseCulture("ar")]
    [InlineData("جمهورية ألمانيا الاتحادية", "جمهورية ألمانيا الاتحادية")]
    public void CanHumanizeOtherUnicodeLetter(string input, string expectedResult) =>
        Assert.Equal(expectedResult, input.Humanize());

    [Theory]
    [InlineData("สวัสดีครับ", "สวัสดีครับ")]
    [InlineData("हिन्दी भाषा", "हिन्दी भाषा")]
    [InlineData("தமிழ்", "தமிழ்")]
    [InlineData("עִבְרִית", "עִבְרִית")]
    [InlineData("re\u0301sume\u0301", "Re\u0301sume\u0301")]
    [InlineData("Cafe\u0301Bar", "Cafe\u0301 bar")]
    [InlineData("E\u0301coleNormale", "E\u0301cole normale")]
    [InlineData("RE\u0301SUME\u0301", "RE\u0301SUME\u0301")]
    [InlineData("A\u20DD", "A\u20DD")]
    [InlineData("fooA\u20DD", "Foo a\u20DD")]
    [InlineData("A\u20DD\u05D0", "A\u20DD \u05D0")]
    [InlineData("A\u20DD\u02B0", "A\u20DD\u02B0")]
    [InlineData("AB\u02B0", "AB\u02B0")]
    [InlineData("A\u05D0", "A \u05D0")]
    [InlineData("AB\u05D0", "AB \u05D0")]
    [InlineData("fooE\u0301Bar", "Foo e\u0301 bar")]
    [InlineData("foo\u00C9Bar", "Foo \u00E9 bar")]
    public void HumanizeKeepsCombiningMarks(string input, string expectedResult) =>
        Assert.Equal(expectedResult, input.Humanize());

    [Theory]
    [InlineData("データ", "データ")]
    [InlineData("サーバー_エラー", "サーバー エラー")]
    [InlineData("人々", "人々")]
    [InlineData("二〇二四年", "二〇二四年")]
    [InlineData("ต่างๆ", "ต่างๆ")]
    [InlineData("O\u02BBzbek", "O\u02BBzbek")]
    [InlineData("\U00020BB7野家", "\U00020BB7野家")]
    [InlineData("葛\U000E0100城", "葛\U000E0100城")]
    [InlineData("صفحة٣", "صفحة ٣")]
    [InlineData("page１２", "Page １２")]
    [InlineData("\u02BB\u014Clelo", "\u02BB\u014Clelo")]
    [InlineData("\u02BBolelo", "\u02BBOlelo")]
    [InlineData("done🎉now", "Done now")]
    [InlineData("Foo\U0001D11EBar", "Foo bar")]
    [InlineData("Foo\U00010100Bar", "Foo bar")]
    [InlineData("Foo\U0001D6C1Bar", "Foo bar")]
    [InlineData("Foo\U0001091FBar", "Foo bar")]
    [InlineData("AB\U000E0100", "AB\U000E0100")]
    [InlineData("page\U0001D7D9.\U0001D7DA", "Page \U0001D7D9.\U0001D7DA")]
    [InlineData("\U00010428\U00010429", "\U00010400\U00010429")]
    [InlineData("\U00010400\U00010429\U00010401\U00010429", "\U00010400\U00010429 \U00010429\U00010429")]
    [InlineData("&\U00010428", "& \U00010400")]
    public void HumanizeKeepsLettersAndDigitsOfEveryScript(string input, string expectedResult) =>
        Assert.Equal(expectedResult, input.Humanize());

    [Theory]
    [InlineData("Underscored_input_string_is_turned_into_sentence", "Underscored input string is turned into sentence")]
    [InlineData("Underscored_input_String_is_turned_INTO_sentence", "Underscored input String is turned INTO sentence")]
    [InlineData("TEST 1 - THIS IS A TEST", "TEST 1 THIS IS A TEST")]
    [InlineData("TEST 1 -THIS IS A TEST", "TEST 1 THIS IS A TEST")]
    [InlineData("TEST 1- THIS IS A TEST", "TEST 1 THIS IS A TEST")]
    [InlineData("TEST 1_ THIS IS A TEST", "TEST 1 THIS IS A TEST")]
    [InlineData("TEST 1 _THIS IS A TEST", "TEST 1 THIS IS A TEST")]
    [InlineData("TEST 1 _ THIS IS A TEST", "TEST 1 THIS IS A TEST")]
    [InlineData("TEST 1 - THIS_IS_A_TEST", "TEST 1 THIS IS A TEST")]
    [InlineData("TEST 1 - THIS is A Test", "TEST 1 THIS is A test")]
    public void CanHumanizeStringWithUnderscoresAndDashes(string input, string expectedResult) =>
        Assert.Equal(expectedResult, input.Humanize());

    [Theory]
    [InlineData("HTML", "HTML")]
    [InlineData("TheHTMLLanguage", "The HTML language")]
    [InlineData("HTMLIsTheLanguage", "HTML is the language")]
    [InlineData("TheLanguage IsHTML", "The language is HTML")]
    [InlineData("TheLanguageIsHTML", "The language is HTML")]
    [InlineData("HTML5", "HTML 5")]
    [InlineData("1HTML", "1 HTML")]
    public void CanHumanizeStringWithAcronyms(string input, string expectedValue) =>
        Assert.Equal(expectedValue, input.Humanize());

    [Fact, UseCulture("tr-TR")]
    public void CanHumanizeStringsWithCustomAcronyms()
    {
        Vocabularies.Default.RemoveAcronym("HS");
        Vocabularies.Default.RemoveAcronym("iOS");
        Vocabularies.Default.RemoveAcronym("API");
        try
        {
            Assert.Equal("Hs access", "HsAccess".Humanize());

            Vocabularies.Default.AddAcronym("HS");
            Vocabularies.Default.AddAcronym("hs");

            Assert.Equal("HS access", "hsAccess".Humanize());
            Assert.Equal("HS access", "HsAccess".Humanize());
            Assert.Equal("Uses HS", "UsesHs".Humanize());
            Assert.Equal("The HTML language", "TheHTMLLanguage".Humanize());

            Vocabularies.Default.AddAcronym("iOS");
            Vocabularies.Default.AddAcronym("API");
            Assert.Equal("iOS", "IOS".Humanize());
            Assert.Equal("iOS", "iOS".Humanize());
            Assert.Equal("iOS settings", "iOSSettings".Humanize());
            Assert.Equal("iOS API settings", "iOSAPISettings".Humanize());
            Assert.Equal("iOS 5", "iOS5".Humanize());
            Assert.Equal("iOS Settings", "iOS_Settings".Humanize());
            Assert.Equal("iOS API Settings", "iOSAPI_Settings".Humanize());
            Assert.Equal("BIOS settings", "BIOSSettings".Humanize());
        }
        finally
        {
            Vocabularies.Default.RemoveAcronym("HS");
            Vocabularies.Default.RemoveAcronym("iOS");
            Vocabularies.Default.RemoveAcronym("API");
        }

        Assert.Equal("Hs access", "HsAccess".Humanize());
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("HS2")]
    public void CannotAddInvalidAcronym(string? acronym) =>
        Assert.ThrowsAny<ArgumentException>(() => Vocabularies.Default.AddAcronym(acronym!));

    [Fact]
    public void CanRegisterCustomAcronymsWhileMatching()
    {
        var vocabulary = new Vocabulary();
        vocabulary.AddAcronym("AA");

        Parallel.Invoke(
            () =>
            {
                foreach (var letter in Enumerable.Range('B', 25))
                {
                    vocabulary.AddAcronym($"A{(char)letter}");
                }
            },
            () =>
            {
                for (var i = 0; i < 1000; i++)
                {
                    _ = vocabulary.ApplyAcronyms("Uses aa");
                }
            });

        Assert.Equal("Uses AA", vocabulary.ApplyAcronyms("Uses aa"));
    }

    [Theory]
    [InlineData("Enable & Disable", "Enable & disable")]
    [InlineData("&EnableDisable", "& Enable disable")]
    [InlineData("&&EnableDisable", "& & Enable disable")]
    [InlineData("EnableDisable&", "Enable disable &")]
    [InlineData("Enable&Disable", "Enable & disable")]
    [InlineData("HTML&CSS", "Html & css")]
    [InlineData("TheHTML&CSS", "The HTML & CSS")]
    public void CanHumanizeStringWithAmpersands(string input, string expectedValue) =>
        Assert.Equal(expectedValue, input.Humanize());

    [Theory]
    [InlineData("Enable + Disable", "Enable disable")]
    [InlineData("Enable / Disable", "Enable disable")]
    public void OtherPunctuationIsStillRemoved(string input, string expectedValue) =>
        Assert.Equal(expectedValue, input.Humanize());

    [Theory]
    [InlineData("CanReturnTitleCase", "Can Return Title Case")]
    [InlineData("Can_return_title_Case", "Can Return Title Case")]
    [InlineData("In titles use lower case for prepositions an article or conjunctions", "In Titles Use Lower Case for Prepositions an Article or Conjunctions")]
    [InlineData("Title_humanization_Honors_ALLCAPS", "Title Humanization Honors ALLCAPS")]
    [InlineData("MühldorferStraße23", "Mühldorfer Straße 23")]
    [InlineData("mühldorfer_STRAẞE_23", "Mühldorfer STRAẞE 23")]
    [InlineData("CAN RETURN TITLE CASE", "Can Return Title Case")]
    [InlineData("Enable & Disable", "Enable & Disable")]
    [InlineData("\u02BBolelo", "\u02BBOlelo")]
    [InlineData("\U00010400\U00010429\U00010401\U00010429", "\U00010400\U00010429 \U00010401\U00010429")]
    public void CanHumanizeIntoTitleCase(string input, string expectedResult) =>
        Assert.Equal(expectedResult, input.Humanize(LetterCasing.Title));

    [Theory]
    [InlineData("CanReturnLowerCase", "can return lower case")]
    [InlineData("LOWERCASE", "lowercase")]
    [InlineData("STRAẞE", "straße")]
    public void CanHumanizeIntoLowerCase(string input, string expectedResult) =>
        Assert.Equal(expectedResult, input.Humanize(LetterCasing.LowerCase));

    [Theory]
    [InlineData("CanReturnSentenceCase", "Can return sentence case")]
    [InlineData("", "")]
    [InlineData("égoïste", "Égoïste")]
    [InlineData("Normal; Normal and PascalCase", "Normal; normal and pascal case")]
    [InlineData("I,and No One else", "I, and no one else")]
    [InlineData("first. second", "First second")]
    [InlineData("&EnableDisable", "& Enable disable")]
    public void CanHumanizeIntoSentenceCase(string input, string expectedResult) =>
        Assert.Equal(expectedResult, input.Humanize(LetterCasing.Sentence));

    [Theory]
    [InlineData("CanHumanizeIntoUpperCase", "CAN HUMANIZE INTO UPPER CASE")]
    [InlineData("Can_Humanize_into_Upper_case", "CAN HUMANIZE INTO UPPER CASE")]
    [InlineData("coûts_privés", "COÛTS PRIVÉS")]
    public void CanHumanizeIntoUpperCase(string input, string expectedResult) =>
        Assert.Equal(expectedResult, input.Humanize(LetterCasing.AllCaps));
}