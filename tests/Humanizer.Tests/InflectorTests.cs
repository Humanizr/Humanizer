//The Inflector class was cloned from Inflector (https://github.com/srkirkland/Inflector)

//The MIT License (MIT)

//Copyright (c) 2013 Scott Kirkland

//Permission is hereby granted, free of charge, to any person obtaining a copy of
//this software and associated documentation files (the "Software"), to deal in
//the Software without restriction, including without limitation the rights to
//use, copy, modify, merge, publish, distribute, sublicense, and/or sell copies of
//the Software, and to permit persons to whom the Software is furnished to do so,
//subject to the following conditions:

//The above copyright notice and this permission notice shall be included in all
//copies or substantial portions of the Software.

//THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
//IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY, FITNESS
//FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE AUTHORS OR
//COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER LIABILITY, WHETHER
//IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM, OUT OF OR IN
//CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE SOFTWARE.

using System.Collections;

public class InflectorTests
{
    public readonly IList<object[]> PluralTestData = [];

    [Theory]
    [ClassData(typeof(PluralTestSource))]
    public void Pluralize(string singular, string plural) =>
        Assert.Equal(plural, singular.Pluralize());

    [Theory]
    [InlineData("SINGULAR TYPE NAME", "SINGULAR TYPE NAMES")]
    [InlineData("BUS", "BUSES")]
    [InlineData("PERSON", "PEOPLE")]
    public void InflectionsPreserveAllCaps(string singular, string plural)
    {
        Assert.Equal(plural, singular.Pluralize());
        Assert.Equal(singular, plural.Singularize());
        Assert.Equal(plural, singular.Pluralize(inputIsKnownToBeSingular: false));
        Assert.Equal(plural, plural.Pluralize(inputIsKnownToBeSingular: false));
        Assert.Equal(singular, singular.Singularize(inputIsKnownToBePlural: false));
        Assert.Equal(singular, plural.Singularize(inputIsKnownToBePlural: false));
    }

    [Theory]
    [InlineData("meter per second", "meters per second")]
    [InlineData("nautical mile per hour", "nautical miles per hour")]
    [InlineData("foot per second", "feet per second")]
    [InlineData("Foot per Second", "Feet per Second")]
    [InlineData("FOOT PER SECOND", "FEET PER SECOND")]
    [InlineData("fish per hour", "fish per hour")]
    [InlineData("(meter per second).", "(meters per second).")]
    [InlineData("joule  PER\tmole per kelvin", "joules  PER\tmole per kelvin")]
    [InlineData("meter\u00A0per\u00A0second", "meters\u00A0per\u00A0second")]
    [InlineData("foot\u2009per\u2009second", "feet\u2009per\u2009second")]
    [InlineData("request per customer", "requests per customer")]
    [InlineData("meter per curves", "meters per curves")]
    public void InflectsCompoundRates(string singular, string plural)
    {
        Assert.Equal(plural, singular.Pluralize());
        Assert.Equal(singular, plural.Singularize());
        Assert.Equal(plural, singular.Pluralize(inputIsKnownToBeSingular: false));
        Assert.Equal(plural, plural.Pluralize(inputIsKnownToBeSingular: false));
        Assert.Equal(singular, singular.Singularize(inputIsKnownToBePlural: false));
        Assert.Equal(singular, plural.Singularize(inputIsKnownToBePlural: false));
    }

    [Theory]
    [InlineData("as per request", "as per requests")]
    [InlineData("meter/per/second", "meter/per/seconds")]
    [InlineData("meter\nper\nsecond", "meter\nper\nseconds")]
    public void DoesNotTreatUnstructuredPhrasesAsCompoundRates(string singular, string plural)
    {
        Assert.Equal(plural, singular.Pluralize());
        Assert.Equal(singular, plural.Singularize());
    }

    [Fact]
    public void SingularizingParenthesizedAsPerPhraseIsUnchanged() =>
        Assert.Equal("(as per requests)", "(as per requests)".Singularize());

    [Fact]
    public void ExplicitPhraseRulesOverrideCompoundRateInflection()
    {
        var vocabulary = new Vocabulary();
        vocabulary.AddPlural("meter per second", "meter rate units");
        vocabulary.AddSingular("meters per second", "meters rate unit");

        Assert.Equal("meter rate units", vocabulary.Pluralize("meter per second"));
        Assert.Equal("meters rate unit", vocabulary.Singularize("meters per second"));
    }

    [Fact]
    public void ExplicitUncountableCompoundRateIsPreserved()
    {
        var vocabulary = new Vocabulary();
        vocabulary.AddUncountable("meter per second");

        Assert.Equal("meter per second", vocabulary.Pluralize("meter per second"));
        Assert.Equal("meter per second", vocabulary.Singularize("meter per second"));
    }

    [Fact, UseCulture("tr-TR")]
    public void AllCapsInflectionsUseInvariantCasing() =>
        Assert.Equal("CACTI", "CACTUS".Pluralize());

    [Fact, UseCulture("tr-TR")]
    public void CustomRulesKeepTheRegistrationCulture()
    {
        var vocabulary = Vocabularies.BuildDefault();
        vocabulary.AddPlural("^kit$", "custom");

        Assert.Equal("custom", vocabulary.Pluralize("kİt"));
    }

    [Fact, UseCulture("tr-TR")]
    public void EnglishRulesMatchAsciiIWhenBuiltInTurkish()
    {
        var vocabulary = Vocabularies.BuildDefault();

        Assert.Equal("PSEUDOPODIA", vocabulary.Pluralize("PSEUDOPODIUM"));
        Assert.Equal("OCTOPI", vocabulary.Pluralize("OCTOPI", false));
        Assert.Equal("SPANDEX", vocabulary.Singularize("SPANDICES"));
    }

    [Fact, UseCulture("tr-TR")]
    public void BuiltInUncountablesMatchAsciiIWhenBuiltInTurkish()
    {
        var vocabulary = Vocabularies.BuildDefault();

        Assert.Equal("POLICE", vocabulary.Pluralize("POLICE"));
        Assert.Equal("FISH", vocabulary.Pluralize("FISH"));
        Assert.Equal("SERIES", vocabulary.Singularize("SERIES"));
    }

    [Fact, UseCulture("tr-TR")]
    public void CustomUncountablesKeepTheRegistrationCulture()
    {
        var vocabulary = Vocabularies.BuildDefault();
        vocabulary.AddUncountable("kit");

        Assert.Equal("kİt", vocabulary.Pluralize("kİt"));
    }

    [Theory]
    [ClassData(typeof(PluralTestSource))]
    public void PluralizeWordsWithUnknownPlurality(string singular, string plural)
    {
        Assert.Equal(plural, plural.Pluralize(false));
        Assert.Equal(plural, singular.Pluralize(false));
    }

    [Theory]
    [ClassData(typeof(PluralTestSource))]
    public void Singularize(string singular, string plural) =>
        Assert.Equal(singular, plural.Singularize());

    [Theory]
    [ClassData(typeof(PluralTestSource))]
    public void SingularizeWordsWithUnknownSingularity(string singular, string plural)
    {
        Assert.Equal(singular, singular.Singularize(false));
        Assert.Equal(singular, plural.Singularize(false));
    }

    [Theory]
    [InlineData("bonus", "bonuses")]
    [InlineData("Bonus", "Bonuses")]
    [InlineData("BONUS", "BONUSES")]
    [InlineData("gas", "gases")]
    [InlineData("natural gas", "natural gases")]
    [InlineData("canvas", "canvases")]
    [InlineData("atlas", "atlases")]
    [InlineData("census", "censuses")]
    [InlineData("circus", "circuses")]
    [InlineData("genius", "geniuses")]
    [InlineData("surplus", "surpluses")]
    [InlineData("minibus", "minibuses")]
    [InlineData("thesaurus", "thesauruses")]
    [InlineData("pelvis", "pelvises")]
    [InlineData("rhinoceros", "rhinoceroses")]
    public void InflectsRegularNounsEndingInS(string singular, string plural)
    {
        Assert.Equal(plural, singular.Pluralize());
        Assert.Equal(singular, plural.Singularize());
        Assert.Equal(plural, singular.Pluralize(inputIsKnownToBeSingular: false));
        Assert.Equal(plural, plural.Pluralize(inputIsKnownToBeSingular: false));
        Assert.Equal(singular, singular.Singularize(inputIsKnownToBePlural: false));
        Assert.Equal(singular, plural.Singularize(inputIsKnownToBePlural: false));
    }

    [Theory]
    [InlineData("taxi", "taxis")]
    [InlineData("Taxi", "Taxis")]
    [InlineData("TAXI", "TAXIS")]
    [InlineData("water taxi", "water taxis")]
    [InlineData("AirportTaxi", "AirportTaxis")]
    [InlineData("maxi", "maxis")]
    [InlineData("phobia", "phobias")]
    [InlineData("PHOBIA", "PHOBIAS")]
    [InlineData("cumbia", "cumbias")]
    [InlineData("tibia", "tibias")]
    [InlineData("daiquiri", "daiquiris")]
    public void PluralizeKeepsPluralsThatResembleSingularNounsEndingInS(string singular, string plural)
    {
        Assert.Equal(plural, singular.Pluralize());
        Assert.Equal(plural, plural.Pluralize(inputIsKnownToBeSingular: false));
        Assert.Equal(singular, plural.Singularize());
    }

    [Theory]
    [InlineData("axis", "axes")]
    [InlineData("xaxis", "xaxes")]
    [InlineData("RightAxis", "RightAxes")]
    [InlineData("TAxis", "TAxes")]
    [InlineData("mAxis", "mAxes")]
    [InlineData("BottomAxis", "BottomAxes")]
    [InlineData("testis", "testes")]
    [InlineData("bias", "biases")]
    [InlineData("selection bias", "selection biases")]
    [InlineData("SelectionBias", "SelectionBiases")]
    [InlineData("DCBias", "DCBiases")]
    [InlineData("iris", "irises")]
    public void PluralizeStillInflectsSingularNounsEndingInS(string singular, string plural)
    {
        Assert.Equal(plural, singular.Pluralize());
        Assert.Equal(plural, singular.Pluralize(inputIsKnownToBeSingular: false));
        Assert.Equal(plural, plural.Pluralize(inputIsKnownToBeSingular: false));
    }

    [Theory]
    [InlineData("RightAxes", "RightAxis")]
    [InlineData("TAxes", "TAxis")]
    [InlineData("biases", "bias")]
    [InlineData("SelectionBiases", "SelectionBias")]
    [InlineData("DCBiases", "DCBias")]
    [InlineData("irises", "iris")]
    [InlineData("QuIrises", "QuIris")]
    public void SingularizeKeepsTheSOfNounsEndingInIsAndAs(string plural, string singular)
    {
        Assert.Equal(singular, plural.Singularize());
        Assert.Equal(singular, singular.Singularize(inputIsKnownToBePlural: false));
    }

    [Theory]
    [InlineData("cactuses", "cactus")]
    [InlineData("focuses", "focus")]
    [InlineData("stimuluses", "stimulus")]
    [InlineData("menus", "menu")]
    [InlineData("gurus", "guru")]
    [InlineData("yogas", "yoga")]
    [InlineData("pizzas", "pizza")]
    [InlineData("taxis", "taxi")]
    public void SingularizeWordsEndingInVowelAndS(string plural, string singular) =>
        Assert.Equal(singular, plural.Singularize());

    [Theory]
    [InlineData("tires", "tires")]
    [InlineData("body", "bodies")]
    [InlineData("traxxas", "traxxas")]
    public void SingularizeSkipSimpleWords(string singular, string plural) =>
        Assert.Equal(singular, plural.Singularize(skipSimpleWords: true));

    [Theory]
    [InlineData("German", "Germans")]
    [InlineData("GERMAN", "GERMANS")]
    [InlineData("Roman", "Romans")]
    [InlineData("Norman", "Normans")]
    [InlineData("Ottoman", "Ottomans")]
    [InlineData("shaman", "shamans")]
    [InlineData("talisman", "talismans")]
    [InlineData("caiman", "caimans")]
    public void InflectsNounsEndingInManThatAreNotCompounds(string singular, string plural)
    {
        Assert.Equal(plural, singular.Pluralize());
        Assert.Equal(singular, plural.Singularize());
        Assert.Equal(plural, singular.Pluralize(inputIsKnownToBeSingular: false));
        Assert.Equal(plural, plural.Pluralize(inputIsKnownToBeSingular: false));
        Assert.Equal(singular, singular.Singularize(inputIsKnownToBePlural: false));
        Assert.Equal(singular, plural.Singularize(inputIsKnownToBePlural: false));
    }

    [Theory]
    [InlineData("doorman", "doormen")]
    [InlineData("foreman", "foremen")]
    [InlineData("yeoman", "yeomen")]
    [InlineData("ironman", "ironmen")]
    [InlineData("triggerman", "triggermen")]
    [InlineData("tenorman", "tenormen")]
    public void PluralizeCompoundsOfMan(string singular, string plural) =>
        Assert.Equal(plural, singular.Pluralize());

    [Theory]
    [InlineData("abdomen")]
    [InlineData("acumen")]
    [InlineData("dolmen")]
    [InlineData("hymen")]
    [InlineData("lumen")]
    [InlineData("omen")]
    [InlineData("ramen")]
    [InlineData("specimen")]
    [InlineData("Specimen")]
    [InlineData("Pacmen")]
    public void SingularizeDoesNotRewriteUnrelatedWordsEndingInMen(string word)
    {
        Assert.Equal(word, word.Singularize());
        Assert.Equal(word, word.Singularize(inputIsKnownToBePlural: false));
    }

    [Theory]
    [InlineData("calorie", "calories")]
    [InlineData("Calorie", "Calories")]
    [InlineData("CALORIE", "CALORIES")]
    [InlineData("kilocalorie", "kilocalories")]
    [InlineData("pie", "pies")]
    [InlineData("magpie", "magpies")]
    [InlineData("lie", "lies")]
    [InlineData("necktie", "neckties")]
    [InlineData("selfie", "selfies")]
    [InlineData("hoodie", "hoodies")]
    [InlineData("brownie", "brownies")]
    [InlineData("birdie", "birdies")]
    [InlineData("genie", "genies")]
    [InlineData("prairie", "prairies")]
    [InlineData("ache", "aches")]
    [InlineData("headache", "headaches")]
    [InlineData("niche", "niches")]
    [InlineData("moustache", "moustaches")]
    [InlineData("avalanche", "avalanches")]
    [InlineData("canoe", "canoes")]
    [InlineData("oboe", "oboes")]
    [InlineData("tiptoe", "tiptoes")]
    public void InflectsNounsEndingInIeCheAndOe(string singular, string plural)
    {
        Assert.Equal(plural, singular.Pluralize());
        Assert.Equal(singular, plural.Singularize());
        Assert.Equal(plural, singular.Pluralize(inputIsKnownToBeSingular: false));
        Assert.Equal(plural, plural.Pluralize(inputIsKnownToBeSingular: false));
        Assert.Equal(singular, singular.Singularize(inputIsKnownToBePlural: false));
        Assert.Equal(singular, plural.Singularize(inputIsKnownToBePlural: false));
    }

    [Theory]
    [InlineData("flies", "fly")]
    [InlineData("families", "family")]
    [InlineData("copies", "copy")]
    [InlineData("chippies", "chippy")]
    [InlineData("bodies", "body")]
    [InlineData("progenies", "progeny")]
    [InlineData("navies", "navy")]
    [InlineData("beaches", "beach")]
    [InlineData("coaches", "coach")]
    [InlineData("spinaches", "spinach")]
    [InlineData("volcanoes", "volcano")]
    [InlineData("hoboes", "hobo")]
    public void SingularizeKeepsRegularIesChesAndOesWords(string plural, string singular) =>
        Assert.Equal(singular, plural.Singularize());

    [Theory]
    [InlineData("arrives", "arrive")]
    [InlineData("drives", "drive")]
    [InlineData("curves", "curve")]
    [InlineData("behaves", "behave")]
    [InlineData("survives", "survive")]
    [InlineData("derives", "derive")]
    [InlineData("knives", "knife")]
    [InlineData("wives", "wife")]
    [InlineData("leaves", "leaf")]
    [InlineData("lives", "life")]
    [InlineData("scarves", "scarf")]
    [InlineData("hooves", "hoof")]
    [InlineData("thieves", "thief")]
    [InlineData("serves", "serve")]
    [InlineData("solves", "solve")]
    public void SingularizeVesEdgeCases(string plural, string expected) =>
        Assert.Equal(expected, plural.Singularize());

    [Theory]
    [InlineData("helices", "helix")]
    [InlineData("apices", "apex")]
    [InlineData("matrices", "matrix")]
    [InlineData("vertices", "vertex")]
    public void SingularizeIcesEdgeCases(string plural, string expected) =>
        Assert.Equal(expected, plural.Singularize());

    [Theory]
    [InlineData("stomach", "stomachs")]
    [InlineData("monarch", "monarchs")]
    [InlineData("Patriarch", "Patriarchs")]
    [InlineData("EPOCH", "EPOCHS")]
    [InlineData("eunuch", "eunuchs")]
    [InlineData("loch", "lochs")]
    [InlineData("tech", "techs")]
    [InlineData("biotech", "biotechs")]
    [InlineData("mongoose", "mongooses")]
    [InlineData("arch", "arches")]
    [InlineData("march", "marches")]
    [InlineData("branch", "branches")]
    public void InflectsNounsWithRegularPlurals(string singular, string plural)
    {
        Assert.Equal(plural, singular.Pluralize());
        Assert.Equal(singular, plural.Singularize());
        Assert.Equal(plural, singular.Pluralize(inputIsKnownToBeSingular: false));
        Assert.Equal(plural, plural.Pluralize(inputIsKnownToBeSingular: false));
        Assert.Equal(singular, singular.Singularize(inputIsKnownToBePlural: false));
        Assert.Equal(singular, plural.Singularize(inputIsKnownToBePlural: false));
    }

    [Theory]
    [InlineData("octopuses", "octopus")]
    [InlineData("octopi", "octopus")]
    [InlineData("octopodes", "octopus")]
    [InlineData("hippopotamuses", "hippopotamus")]
    [InlineData("hippopotami", "hippopotamus")]
    [InlineData("premiums", "premium")]
    [InlineData("premia", "premium")]
    [InlineData("stadiums", "stadium")]
    [InlineData("stadia", "stadium")]
    [InlineData("podiums", "podium")]
    [InlineData("podia", "podium")]
    [InlineData("ultimatums", "ultimatum")]
    [InlineData("ultimata", "ultimatum")]
    [InlineData("condominiums", "condominium")]
    [InlineData("condominia", "condominium")]
    [InlineData("euphoniums", "euphonium")]
    [InlineData("euphonia", "euphonium")]
    [InlineData("harmoniums", "harmonium")]
    [InlineData("harmonia", "harmonium")]
    [InlineData("criteriums", "criterium")]
    [InlineData("spandexes", "spandex")]
    [InlineData("spandices", "spandex")]
    [InlineData("cortices", "cortex")]
    [InlineData("vortices", "vortex")]
    [InlineData("himselves", "himself")]
    [InlineData("herselves", "herself")]
    [InlineData("itselves", "itself")]
    [InlineData("myselves", "myself")]
    [InlineData("oneselves", "oneself")]
    [InlineData("yourselves", "yourself")]
    [InlineData("aquariums", "aquarium")]
    [InlineData("auditoriums", "auditorium")]
    [InlineData("consortiums", "consortium")]
    [InlineData("symposiums", "symposium")]
    public void SingularizeRecognizesAlternatePlurals(string plural, string singular)
    {
        Assert.Equal(singular, plural.Singularize());
        Assert.Equal(singular, plural.Singularize(inputIsKnownToBePlural: false));
    }

    [Theory]
    [UseCulture("en-US")]
    [InlineData("octopi")]
    [InlineData("hippopotami")]
    [InlineData("premia")]
    [InlineData("stadia")]
    [InlineData("podia")]
    [InlineData("ultimata")]
    [InlineData("condominia")]
    [InlineData("euphonia")]
    [InlineData("harmonia")]
    [InlineData("Octopi")]
    [InlineData("OCTOPI")]
    [InlineData("octopi per tank")]
    public void PluralizePreservesAlternatePluralsWhenPluralityIsUnknown(string plural)
    {
        Assert.Equal(plural, plural.Pluralize(inputIsKnownToBeSingular: false));
        Assert.Equal($"2 {plural}", plural.ToQuantity(2));
    }

    [Theory]
    [InlineData("podium", "podiums")]
    [InlineData("Podium", "Podiums")]
    [InlineData("PODIUM", "PODIUMS")]
    [InlineData("blue podium", "blue podiums")]
    [InlineData("Blue Podium", "Blue Podiums")]
    [InlineData("BluePodium", "BluePodiums")]
    [InlineData("HTTPPodium", "HTTPPodiums")]
    [InlineData("blue-podium", "blue-podiums")]
    [InlineData("blue_podium", "blue_podiums")]
    [InlineData("BLUE PODIUM", "BLUE PODIUMS")]
    [InlineData("pseudopodium", "pseudopodia")]
    [InlineData("Pseudopodium", "Pseudopodia")]
    [InlineData("PSEUDOPODIUM", "PSEUDOPODIA")]
    [InlineData("sympodium", "sympodia")]
    public void InflectionsPreservePodiumWordBoundaries(string singular, string plural)
    {
        Assert.Equal(plural, singular.Pluralize());
        Assert.Equal(plural, singular.Pluralize(inputIsKnownToBeSingular: false));
        Assert.Equal(plural, plural.Pluralize(inputIsKnownToBeSingular: false));
        Assert.Equal(singular, plural.Singularize());
        Assert.Equal(singular, plural.Singularize(inputIsKnownToBePlural: false));
    }

    [Theory]
    [InlineData("quota", "quotas")]
    [InlineData("Quota", "Quotas")]
    [InlineData("QUOTA", "QUOTAS")]
    [InlineData("panda", "pandas")]
    [InlineData("red panda", "red pandas")]
    [InlineData("agenda", "agendas")]
    [InlineData("pasta", "pastas")]
    [InlineData("soda", "sodas")]
    [InlineData("beta", "betas")]
    [InlineData("delta", "deltas")]
    [InlineData("encyclopedia", "encyclopedias")]
    [InlineData("encyclopaedia", "encyclopaedias")]
    [InlineData("cafeteria", "cafeterias")]
    [InlineData("militia", "militias")]
    [InlineData("lambda", "lambdas")]
    [InlineData("Lambda", "Lambdas")]
    [InlineData("LAMBDA", "LAMBDAS")]
    [InlineData("AzureLambda", "AzureLambdas")]
    [InlineData("barista", "baristas")]
    [InlineData("fajita", "fajitas")]
    [InlineData("enchilada", "enchiladas")]
    [InlineData("piñata", "piñatas")]
    [InlineData("propaganda", "propagandas")]
    [InlineData("hernia", "hernias")]
    [InlineData("begonia", "begonias")]
    [InlineData("academia", "academias")]
    [InlineData("patria", "patrias")]
    [InlineData("Patria", "Patrias")]
    [InlineData("magenta", "magentas")]
    [InlineData("nostalgia", "nostalgias")]
    public void InflectsSingularNounsEndingInDaTaAndIa(string singular, string plural)
    {
        Assert.Equal(plural, singular.Pluralize());
        Assert.Equal(singular, plural.Singularize());
        Assert.Equal(plural, singular.Pluralize(inputIsKnownToBeSingular: false));
        Assert.Equal(plural, plural.Pluralize(inputIsKnownToBeSingular: false));
        Assert.Equal(singular, singular.Singularize(inputIsKnownToBePlural: false));
        Assert.Equal(singular, plural.Singularize(inputIsKnownToBePlural: false));
    }

    [Theory]
    [InlineData("data", "datum")]
    [InlineData("media", "medium")]
    [InlineData("addenda", "addendum")]
    [InlineData("bacteria", "bacterium")]
    [InlineData("strata", "stratum")]
    [InlineData("errata", "erratum")]
    [InlineData("substrata", "substratum")]
    [InlineData("memoranda", "memorandum")]
    [InlineData("referenda", "referendum")]
    [InlineData("quanta", "quantum")]
    [InlineData("dicta", "dictum")]
    [InlineData("LeftAtria", "LeftAtrium")]
    [InlineData("CellCilia", "CellCilium")]
    [InlineData("LegalDicta", "LegalDictum")]
    [InlineData("ostia", "ostium")]
    [InlineData("paramecia", "paramecium")]
    [InlineData("arboreta", "arboretum")]
    [InlineData("momenta", "momentum")]
    [InlineData("aquaria", "aquarium")]
    [InlineData("atria", "atrium")]
    [InlineData("auditoria", "auditorium")]
    [InlineData("compendia", "compendium")]
    [InlineData("consortia", "consortium")]
    [InlineData("crania", "cranium")]
    [InlineData("epithelia", "epithelium")]
    [InlineData("gymnasia", "gymnasium")]
    [InlineData("millennia", "millennium")]
    [InlineData("moratoria", "moratorium")]
    [InlineData("pseudopodia", "pseudopodium")]
    [InlineData("symposia", "symposium")]
    [InlineData("SocialMedia", "SocialMedium")]
    public void SingularizeKeepsLatinPlurals(string plural, string singular)
    {
        Assert.Equal(singular, plural.Singularize());
        Assert.Equal(singular, plural.Singularize(inputIsKnownToBePlural: false));
    }

    [Theory]
    [InlineData("quartz", "quartzes")]
    [InlineData("Quartz", "Quartzes")]
    [InlineData("klutz", "klutzes")]
    [InlineData("blintz", "blintzes")]
    [InlineData("waltz", "waltzes")]
    [InlineData("buzz", "buzzes")]
    [InlineData("topaz", "topazes")]
    [InlineData("kameez", "kameezes")]
    [InlineData("kolkhoz", "kolkhozes")]
    [InlineData("schmalz", "schmalzes")]
    [InlineData("Lopez", "Lopezes")]
    [InlineData("Cruz", "Cruzes")]
    [InlineData("Diaz", "Diazes")]
    [InlineData("Ruiz", "Ruizes")]
    [InlineData("Ortiz", "Ortizes")]
    [InlineData("Muñoz", "Muñozes")]
    [InlineData("Schwarz", "Schwarzes")]
    [InlineData("Franz", "Franzes")]
    [InlineData("Heinz", "Heinzes")]
    [InlineData("Prinz", "Prinzes")]
    [InlineData("Mickiewicz", "Mickiewiczes")]
    [InlineData("Kalisz", "Kaliszes")]
    [InlineData("Rydz", "Rydzes")]
    [InlineData("Liz", "Lizes")]
    [InlineData("adze", "adzes")]
    [InlineData("HandAdze", "HandAdzes")]
    [InlineData("furze", "furzes")]
    [InlineData("winze", "winzes")]
    [InlineData("gaze", "gazes")]
    [InlineData("prize", "prizes")]
    [InlineData("Benz", "Benzes")]
    [InlineData("trapeze", "trapezes")]
    [InlineData("breeze", "breezes")]
    [InlineData("doze", "dozes")]
    [InlineData("mezze", "mezzes")]
    [InlineData("jazz", "jazzes")]
    [InlineData("quiz", "quizzes")]
    [InlineData("whiz", "whizzes")]
    [InlineData("fez", "fezzes")]
    [InlineData("BlueFez", "BlueFezzes")]
    [InlineData("frieze", "friezes")]
    [InlineData("size", "sizes")]
    [InlineData("bronze", "bronzes")]
    [InlineData("megahertz", "megahertz")]
    [InlineData("AZ", "AZS")]
    [InlineData("Boaz", "Boazs")]
    [InlineData("Radz", "Radzs")]
    [InlineData("CustomerOrtiz", "CustomerOrtizs")]
    public void InflectsNounsEndingInZ(string singular, string plural)
    {
        Assert.Equal(plural, singular.Pluralize());
        Assert.Equal(singular, plural.Singularize());
        Assert.Equal(plural, singular.Pluralize(inputIsKnownToBeSingular: false));
        Assert.Equal(plural, plural.Pluralize(inputIsKnownToBeSingular: false));
        Assert.Equal(singular, singular.Singularize(inputIsKnownToBePlural: false));
        Assert.Equal(singular, plural.Singularize(inputIsKnownToBePlural: false));
    }

    [Theory]
    [InlineData("codex", "codices")]
    public void InflectsLatinNounsEndingInEx(string singular, string plural)
    {
        Assert.Equal(plural, singular.Pluralize());
        Assert.Equal(singular, plural.Singularize());
        Assert.Equal(plural, singular.Pluralize(inputIsKnownToBeSingular: false));
        Assert.Equal(plural, plural.Pluralize(inputIsKnownToBeSingular: false));
        Assert.Equal(singular, singular.Singularize(inputIsKnownToBePlural: false));
        Assert.Equal(singular, plural.Singularize(inputIsKnownToBePlural: false));
    }

    [Theory]
    [InlineData("caucus", "caucuses")]
    [InlineData("colossus", "colossuses")]
    [InlineData("exodus", "exoduses")]
    [InlineData("isthmus", "isthmuses")]
    [InlineData("mantis", "mantises")]
    [InlineData("metropolis", "metropolises")]
    [InlineData("nimbus", "nimbuses")]
    [InlineData("opus", "opuses")]
    [InlineData("plus", "pluses")]
    [InlineData("ruckus", "ruckuses")]
    [InlineData("terminus", "terminuses")]
    [InlineData("corpus", "corpora")]
    [InlineData("genus", "genera")]
    [InlineData("chaos", "chaos")]
    [InlineData("cosmos", "cosmos")]
    [InlineData("rendezvous", "rendezvous")]
    [InlineData("tennis", "tennis")]
    [InlineData("Genus", "Genera")]
    [InlineData("octopus", "octopuses")]
    [InlineData("MagnumOpus", "MagnumOpuses")]
    [InlineData("surplus", "surpluses")]
    [InlineData("calculus", "calculuses")]
    [InlineData("callus", "calluses")]
    [InlineData("chrysalis", "chrysalises")]
    [InlineData("epidermis", "epidermises")]
    [InlineData("esophagus", "esophaguses")]
    [InlineData("eucalyptus", "eucalyptuses")]
    [InlineData("foetus", "foetuses")]
    [InlineData("ibis", "ibises")]
    [InlineData("ignoramus", "ignoramuses")]
    [InlineData("impetus", "impetuses")]
    [InlineData("marquis", "marquises")]
    [InlineData("minus", "minuses")]
    [InlineData("MathMinus", "MathMinuses")]
    [InlineData("narcissus", "narcissuses")]
    [InlineData("onus", "onuses")]
    [InlineData("papyrus", "papyruses")]
    [InlineData("acropolis", "acropolises")]
    [InlineData("plexus", "plexuses")]
    [InlineData("portcullis", "portcullises")]
    [InlineData("proboscis", "proboscises")]
    [InlineData("rhombus", "rhombuses")]
    [InlineData("sarcophagus", "sarcophaguses")]
    [InlineData("tyrannosaurus", "tyrannosauruses")]
    [InlineData("thesaurus", "thesauruses")]
    [InlineData("thermos", "thermoses")]
    [InlineData("asbestos", "asbestos")]
    [InlineData("asparagus", "asparagus")]
    [InlineData("cannabis", "cannabis")]
    [InlineData("diabetes", "diabetes")]
    [InlineData("economics", "economics")]
    [InlineData("mathematics", "mathematics")]
    [InlineData("measles", "measles")]
    [InlineData("physics", "physics")]
    [InlineData("Physics", "Physics")]
    [InlineData("politics", "politics")]
    [InlineData("rabies", "rabies")]
    public void InflectsSingularNounsEndingInS(string singular, string plural)
    {
        Assert.Equal(plural, singular.Pluralize());
        Assert.Equal(singular, plural.Singularize());
        Assert.Equal(plural, singular.Pluralize(inputIsKnownToBeSingular: false));
        Assert.Equal(plural, plural.Pluralize(inputIsKnownToBeSingular: false));
        Assert.Equal(singular, singular.Singularize(inputIsKnownToBePlural: false));
        Assert.Equal(singular, plural.Singularize(inputIsKnownToBePlural: false));
    }

    [Theory]
    [InlineData("genesis", "geneses")]
    [InlineData("BookOfGenesis", "BookOfGeneses")]
    [InlineData("pathogenesis", "pathogeneses")]
    [InlineData("hypnosis", "hypnoses")]
    [InlineData("psychosis", "psychoses")]
    [InlineData("tuberculosis", "tuberculoses")]
    [InlineData("osmosis", "osmoses")]
    [InlineData("metamorphosis", "metamorphoses")]
    [InlineData("dialysis", "dialyses")]
    [InlineData("hydrolysis", "hydrolyses")]
    [InlineData("homeostasis", "homeostases")]
    [InlineData("metastasis", "metastases")]
    [InlineData("psoriasis", "psoriases")]
    [InlineData("nemesis", "nemeses")]
    [InlineData("catharsis", "catharses")]
    [InlineData("sepsis", "sepses")]
    [InlineData("epiphysis", "epiphyses")]
    [InlineData("stenosis", "stenoses")]
    [InlineData("apoptosis", "apoptoses")]
    [InlineData("anastomosis", "anastomoses")]
    [InlineData("narcosis", "narcoses")]
    [InlineData("phagocytosis", "phagocytoses")]
    [InlineData("electrophoresis", "electrophoreses")]
    [InlineData("hysteresis", "hystereses")]
    [InlineData("amniocentesis", "amniocenteses")]
    [InlineData("costbasis", "costbases")]
    [InlineData("totalcostbasis", "totalcostbases")]
    [InlineData("eigenbasis", "eigenbases")]
    [InlineData("CostBasis", "CostBases")]
    [InlineData("codebase", "codebases")]
    [InlineData("wheelbase", "wheelbases")]
    [InlineData("dose", "doses")]
    [InlineData("glucose", "glucoses")]
    [InlineData("diocese", "dioceses")]
    [InlineData("elastase", "elastases")]
    [InlineData("synapse", "synapses")]
    [InlineData("alias", "aliases")]
    public void InflectsNounsWithAPluralInSes(string singular, string plural)
    {
        Assert.Equal(plural, singular.Pluralize());
        Assert.Equal(singular, plural.Singularize());
        Assert.Equal(singular, singular.Singularize(inputIsKnownToBePlural: false));
        Assert.Equal(singular, plural.Singularize(inputIsKnownToBePlural: false));
    }

    [Theory]
    [InlineData("spandices", "spandex")]
    [InlineData("Spandices", "Spandex")]
    [InlineData("SPANDICES", "SPANDEX")]
    [InlineData("BlueSpandices", "BlueSpandex")]
    [InlineData("Blue Spandices", "Blue Spandex")]
    [InlineData("BLUE SPANDICES", "BLUE SPANDEX")]
    public void SingularizeSpandicesPreservesMatchedCapitalization(string plural, string singular)
    {
        Assert.Equal(singular, plural.Singularize());
        Assert.Equal(singular, plural.Singularize(inputIsKnownToBePlural: false));
    }

    [Fact]
    public void TelluriumIsUncountable()
    {
        Assert.Equal("tellurium", "tellurium".Pluralize());
        Assert.Equal("tellurium", "tellurium".Singularize());
        Assert.Equal("tellurium", "tellurium".Pluralize(inputIsKnownToBeSingular: false));
        Assert.Equal("tellurium", "tellurium".Singularize(inputIsKnownToBePlural: false));
    }

    [Fact]
    public void ChemicalElementNamesEndingInIumAreUncountable()
    {
        foreach (var element in Vocabularies.UncountableChemicalElementNames)
        {
            Assert.Equal(element, element.Pluralize());
            Assert.Equal(element, element.Singularize());
            Assert.Equal(element, element.Pluralize(inputIsKnownToBeSingular: false));
            Assert.Equal(element, element.Singularize(inputIsKnownToBePlural: false));
        }
    }

    [Theory]
    [InlineData("a")]
    [InlineData("A")]
    [InlineData("s")]
    [InlineData("S")]
    [InlineData("z")]
    [InlineData("Z")]
    [InlineData("1")]
    public void SingularizeSingleLetter(string input) =>
        Assert.Equal(input, input.Singularize());

    //Uppercases individual words and removes some characters
    [Theory]
    [InlineData("some title", "Some Title")]
    [InlineData("some-title", "Some Title")]
    [InlineData("sometitle", "Sometitle")]
    [InlineData("some-title: The beginning", "Some Title: The Beginning")]
    [InlineData("some_title:_the_beginning", "Some Title: the Beginning")]
    [InlineData("some title: The_beginning", "Some Title: The Beginning")]
    [InlineData("\u02BBolelo hawai\u02BBi", "\u02BBOlelo Hawai\u02BBi")]
    [InlineData("\U00010400\U00010429\U00010401\U00010429", "\U00010400\U00010429 \U00010401\U00010429")]
    [InlineData("thisIs3.5mmLong", "This Is 3.5mm Long")]
    [InlineData("version 1.2.3", "Version 1.2.3")]
    public void Titleize(string input, string expectedOutput) =>
        Assert.Equal(expectedOutput, input.Titleize());

    // Issue #385: Titleize should preserve input with no recognized letters
    [Theory]
    [InlineData("Майк", "Майк")]
    [InlineData("@@", "@@")]
    [InlineData("?", "?")]
    [InlineData("123", "123")]
    public void TitleizeShouldPreserveUnrecognizedCharacters(string input, string expected) =>
        Assert.Equal(expected, input.Titleize());

    [InlineData("some_title", "some-title")]
    [InlineData("some-title", "some-title")]
    [InlineData("some_title_goes_here", "some-title-goes-here")]
    [InlineData("some_title and_another", "some-title and-another")]
    [Theory]
    public void Dasherize(string input, string expectedOutput) =>
        Assert.Equal(input.Dasherize(), expectedOutput);

    [InlineData("some_title", "some-title")]
    [InlineData("some-title", "some-title")]
    [InlineData("some_title_goes_here", "some-title-goes-here")]
    [InlineData("some_title and_another", "some-title and-another")]
    [Theory]
    public void Hyphenate(string input, string expectedOutput) =>
        Assert.Equal(input.Hyphenate(), expectedOutput);

    [Theory]
    [InlineData("customer", "Customer")]
    [InlineData("CUSTOMER", "CUSTOMER")]
    [InlineData("CUStomer", "CUStomer")]
    [InlineData("customer_name", "CustomerName")]
    [InlineData("customer_first_name", "CustomerFirstName")]
    [InlineData("customer_first_name goes here", "CustomerFirstNameGoesHere")]
    [InlineData("customer name", "CustomerName")]
    [InlineData("customer name 1", "CustomerName1")]
    [InlineData("customer name $", "CustomerName$")]
    [InlineData("customer   name", "CustomerName")]
    [InlineData("customer-first-name", "CustomerFirstName")]
    [InlineData("some-text-here", "SomeTextHere")]
    [InlineData("some.text.here", "SomeTextHere")]
    [InlineData("élan.über.", "ÉlanÜber")]
    [InlineData("customer.name$", "CustomerName$")]
    [InlineData("_customer-first-name", "CustomerFirstName")]
    [InlineData(" customer__first--name", "CustomerFirstName")]
    public void Pascalize(string input, string expectedOutput) =>
        Assert.Equal(expectedOutput, input.Pascalize());

    [Theory]
    [InlineData("SMS parameter provider", "SmsParameterProvider")]
    [InlineData("HTTP IO module", "HttpIoModule")]
    [InlineData("HTTP.IO.module", "HttpIoModule")]
    [InlineData("XMLHttpRequest", "XmlHttpRequest")]
    [InlineData("CustomerName", "CustomerName")]
    public void PascalizeNormalizesUppercaseSequences(string input, string expectedOutput) =>
        Assert.Equal(expectedOutput, input.Pascalize(preserveUppercase: false));

    [Fact]
    public void PascalizePreservesUppercaseSequencesWhenRequested() =>
        Assert.Equal("SMSParameterProvider", "SMS parameter provider".Pascalize(preserveUppercase: true));

    // Same as pascalize, except first char is lowercase
    [Theory]
    [InlineData("customer", "customer")]
    [InlineData("CUSTOMER", "cUSTOMER")]
    [InlineData("CUStomer", "cUStomer")]
    [InlineData("customer_name", "customerName")]
    [InlineData("customer_first_name", "customerFirstName")]
    [InlineData("customer_first_name goes here", "customerFirstNameGoesHere")]
    [InlineData("customer name", "customerName")]
    [InlineData("customer name 1", "customerName1")]
    [InlineData("customer name $", "customerName$")]
    [InlineData("customer   name", "customerName")]
    [InlineData("some-text-here", "someTextHere")]
    [InlineData("some.text.here", "someTextHere")]
    [InlineData("élan.über.", "élanÜber")]
    [InlineData("", "")]
    [InlineData("_Name", "_name")]
    [InlineData("__customer_name", "__customerName")]
    [InlineData("__élan.über_name", "__élanÜberName")]
    [InlineData("_", "_")]
    [InlineData("___", "___")]
    [InlineData("_Ägypten_name", "_ägyptenName")]
    [InlineData("_\nÄ", "_\nÄ")]
    public void Camelize(string input, string expectedOutput) =>
        Assert.Equal(expectedOutput, input.Camelize());

    [Theory]
    [InlineData("IOModule", "ioModule")]
    [InlineData("XMLHttpRequest", "xmlHttpRequest")]
    [InlineData("HTTP IO module", "httpIoModule")]
    [InlineData("__HTTP.IO.module", "__httpIoModule")]
    [InlineData("CustomerName", "customerName")]
    [InlineData("_IOModule", "_ioModule")]
    [InlineData("__IOModule", "__ioModule")]
    [InlineData("-foo", "foo")]
    [InlineData(" foo", "foo")]
    [InlineData("__-IOModule", "__ioModule")]
    [InlineData("_", "_")]
    [InlineData("___", "___")]
    public void ToCamelCaseNormalizesUppercaseSequences(string input, string expectedOutput) =>
        Assert.Equal(expectedOutput, input.ToCamelCase());

    //Makes an underscored lowercase string
    [Theory]
    [InlineData("SomeTitle", "some_title")]
    [InlineData("someTitle", "some_title")]
    [InlineData("some title", "some_title")]
    [InlineData("some title that will be underscored", "some_title_that_will_be_underscored")]
    [InlineData("SomeTitleThatWillBeUnderscored", "some_title_that_will_be_underscored")]
    [InlineData("SomeForeignWordsLikeÄgyptenÑu", "some_foreign_words_like_ägypten_ñu")]
    [InlineData("Some wordsTo be Underscored", "some_words_to_be_underscored")]
    [InlineData("HTMLParserName", "html_parser_name")]
    public void Underscore(string input, string expectedOutput) =>
        Assert.Equal(expectedOutput, input.Underscore());

    [Theory]
    [InlineData("SomeTitle", "Some_Title")]
    [InlineData("HTMLParserName", "HTML_Parser_Name")]
    [InlineData("SomeForeignWordsLikeÄgyptenÑu", "Some_Foreign_Words_Like_Ägypten_Ñu")]
    [InlineData("Some title", "Some_title")]
    [InlineData("Some-Title", "Some_Title")]
    [InlineData("Some_Title", "Some_Title")]
    public void UnderscorePreservesCaseWhenRequested(string input, string expectedOutput) =>
        Assert.Equal(expectedOutput, input.Underscore(preserveCase: true));

    [Theory]
    [InlineData("CaféNoir", "café_noir")]
    [InlineData("CAFÉNoir", "café_noir")]
    [InlineData("HTMLÉcole", "html_école")]
    [InlineData("XMLᾈδης", "xml_ᾀδης")]
    [InlineData("aᾈδης", "a_ᾀδης")]
    [InlineData("SomeForeignWordsLikeÄgyptenÑu", "some_foreign_words_like_ägypten_ñu")]
    public void UnderscoreSeparatesWordsInComposedAndDecomposedText(string input, string expectedOutput)
    {
        var decomposed = input.Normalize(System.Text.NormalizationForm.FormD);

        Assert.Equal(expectedOutput, input.Underscore());
        Assert.Equal(expectedOutput, decomposed.Underscore().Normalize(System.Text.NormalizationForm.FormC));
        Assert.Equal(expectedOutput.Replace('_', '-'), decomposed.Kebaberize().Normalize(System.Text.NormalizationForm.FormC));
    }

    // transform words into lowercase and separate with a -
    [Theory]
    [InlineData("SomeWords", "some-words")]
    [InlineData("SOME words TOGETHER", "some-words-together")]
    [InlineData("A spanish word EL niño", "a-spanish-word-el-niño")]
    [InlineData("SomeForeignWords ÆgÑuÄgypten", "some-foreign-words-æg-ñu-ägypten")]
    [InlineData("A VeryShortSENTENCE", "a-very-short-sentence")]
    public void Kebaberize(string input, string expectedOutput) =>
        Assert.Equal(expectedOutput, input.Kebaberize());

    [Theory]
    [InlineData("cat", "cat's")]
    [InlineData("boss", "boss's")]
    [InlineData("James", "James's")]
    [InlineData("CHRIS", "CHRIS's")]
    [InlineData("fox", "fox's")]
    [InlineData("O'Brien", "O'Brien's")]
    [InlineData("Mary-Jane", "Mary-Jane's")]
    [InlineData("", "")]
    [InlineData("  ", "  ")]
    public void ToPossessiveConvertsSingularNouns(string input, string expected) =>
        Assert.Equal(expected, input.ToPossessive());

    [Theory]
    [InlineData("dogs", "dogs'")]
    [InlineData("JONESES", "JONESES'")]
    [InlineData("children", "children's")]
    [InlineData("PEOPLE", "PEOPLE's")]
    public void ToPossessiveConvertsPluralNouns(string input, string expected) =>
        Assert.Equal(expected, input.ToPossessive(inputIsPlural: true));

    [Theory]
    [InlineData("James", "James'")]
    [InlineData("CHRIS", "CHRIS'")]
    public void ToPossessiveSupportsApostropheOnlyStyleForSingularNounsEndingInS(string input, string expected) =>
        Assert.Equal(expected, input.ToPossessive(useApostropheOnlyForSingularWordsEndingInS: true));

    [Fact]
    public void ToPossessivePreservesNull()
    {
        string? input = null;

        Assert.Null(input.ToPossessive());
    }

    [Fact, UseCulture("tr-TR")]
    public void IdentifierTransformationsUseInvariantCasingInTurkish() =>
        VerifyIdentifierTransformationsUseInvariantCasing();

    [Fact, UseCulture("az-Latn-AZ")]
    public void IdentifierTransformationsUseInvariantCasingInAzeri() =>
        VerifyIdentifierTransformationsUseInvariantCasing();

    static void VerifyIdentifierTransformationsUseInvariantCasing()
    {
        Assert.Equal("IWillBreakStuff", "i.will_break-stuff".Pascalize());
        Assert.Equal("IoModule", "IO module".Pascalize(preserveUppercase: false));
        Assert.Equal("iWillBreakStuff", "I.will_break-stuff".Camelize());
        Assert.Equal("ioModule", "IO.module".ToCamelCase());
        Assert.Equal("istanbul_input", "IstanbulInput".Underscore());
        Assert.Equal("istanbul-input", "IstanbulInput".Kebaberize());

        Assert.Equal("ÉlanInput", "élan_input".Pascalize());
        Assert.Equal("élanInput", "Élan_input".Camelize());
        Assert.Equal("élan_input", "ÉlanInput".Underscore());
        Assert.Equal("élan-input", "ÉlanInput".Kebaberize());

        Assert.Equal("İstanbulInput", "İstanbul_input".Pascalize());
        Assert.Equal("İstanbulInput", "İstanbul_input".Camelize());
        Assert.Equal("İstanbul_input", "İstanbulInput".Underscore());
        Assert.Equal("İstanbul-input", "İstanbulInput".Kebaberize());

        Assert.Equal("ıstanbulInput", "ıstanbul_input".Pascalize());
        Assert.Equal("ıstanbulInput", "ıstanbul_input".Camelize());
        Assert.Equal("ıstanbul_input", "ıstanbulInput".Underscore());
        Assert.Equal("ıstanbul-input", "ıstanbulInput".Kebaberize());
    }
}

class PluralTestSource : IEnumerable<object[]>
{
    public IEnumerator<object[]> GetEnumerator()
    {
        yield return ["search", "searches"];
        yield return ["switch", "switches"];
        yield return ["fix", "fixes"];
        yield return ["box", "boxes"];
        yield return ["process", "processes"];
        yield return ["address", "addresses"];
        yield return ["case", "cases"];
        yield return ["stack", "stacks"];
        yield return ["wish", "wishes"];
        yield return ["fish", "fish"];

        yield return ["category", "categories"];
        yield return ["query", "queries"];
        yield return ["ability", "abilities"];
        yield return ["agency", "agencies"];
        yield return ["movie", "movies"];

        yield return ["archive", "archives"];

        yield return ["index", "indices"];

        yield return ["wife", "wives"];
        yield return ["knife", "knives"];
        yield return ["life", "lives"];
        yield return ["safe", "safes"];
        yield return ["cafe", "cafes"];
        yield return ["olive", "olives"];
        yield return ["half", "halves"];
        yield return ["golf", "golfs"];
        yield return ["turf", "turves"];

        yield return ["glove", "gloves"];
        yield return ["move", "moves"];

        yield return ["salesperson", "salespeople"];
        yield return ["person", "people"];

        yield return ["spokesman", "spokesmen"];
        yield return ["policeman", "policemen"];
        yield return ["businessman", "businessmen"];
        yield return ["seaman", "seamen"];
        yield return ["man", "men"];
        yield return ["woman", "women"];
        yield return ["freshman", "freshmen"];
        yield return ["chairman", "chairmen"];
        yield return ["human", "humans"];
        yield return ["personnel", "personnel"];
        yield return ["staff", "staff"];
        yield return ["training", "training"];
        yield return ["software", "software"];

        yield return ["basis", "bases"];
        yield return ["diagnosis", "diagnoses"];

        yield return ["datum", "data"];
        yield return ["medium", "media"];
        yield return ["analysis", "analyses"];

        yield return ["node_child", "node_children"];
        yield return ["child", "children"];

        yield return ["experience", "experiences"];
        yield return ["day", "days"];

        yield return ["comment", "comments"];
        yield return ["foobar", "foobars"];
        yield return ["newsletter", "newsletters"];

        yield return ["old_news", "old_news"];
        yield return ["news", "news"];

        yield return ["series", "series"];
        yield return ["species", "species"];

        yield return ["quiz", "quizzes"];

        yield return ["perspective", "perspectives"];

        yield return ["ox", "oxen"];
        yield return ["photo", "photos"];
        yield return ["buffalo", "buffaloes"];
        yield return ["tomato", "tomatoes"];
        yield return ["dwarf", "dwarves"];
        yield return ["elf", "elves"];
        yield return ["information", "information"];
        yield return ["equipment", "equipment"];
        yield return ["bus", "buses"];
        yield return ["status", "statuses"];
        yield return ["status_code", "status_codes"];
        yield return ["mouse", "mice"];

        yield return ["louse", "lice"];
        yield return ["house", "houses"];
        yield return ["octopus", "octopuses"];
        yield return ["alias", "aliases"];
        yield return ["portfolio", "portfolios"];
        yield return ["criterion", "criteria"];

        yield return ["vertex", "vertices"];
        yield return ["matrix", "matrices"];

        yield return ["axis", "axes"];
        yield return ["coordinate_axis", "coordinate_axes"];
        yield return ["CoordinateAxis", "CoordinateAxes"];
        yield return ["XMLAxis", "XMLAxes"];
        yield return ["tax", "taxes"];
        yield return ["fax", "faxes"];
        yield return ["surtax", "surtaxes"];
        yield return ["syntax", "syntaxes"];
        yield return ["testis", "testes"];
        yield return ["crisis", "crises"];

        yield return ["corn", "corn"];
        yield return ["milk", "milk"];
        yield return ["rice", "rice"];
        yield return ["shoe", "shoes"];

        yield return ["horse", "horses"];
        yield return ["prize", "prizes"];
        yield return ["edge", "edges"];

        /* Tests added by Bas Jansen */
        yield return ["goose", "geese"];
        yield return ["deer", "deer"];
        yield return ["sheep", "sheep"];
        yield return ["wolf", "wolves"];
        yield return ["volcano", "volcanoes"];
        yield return ["aircraft", "aircraft"];
        yield return ["spacecraft", "spacecraft"];
        yield return ["hardware", "hardware"];
        yield return ["headquarters", "headquarters"];
        yield return ["police", "police"];
        yield return ["dormouse", "dormice"];
        yield return ["alumna", "alumnae"];
        yield return ["alumnus", "alumni"];
        yield return ["fungus", "fungi"];

        yield return ["water", "water"];
        yield return ["waters", "waters"];
        yield return ["semen", "semen"];
        yield return ["sperm", "sperm"];

        yield return ["wave", "waves"];

        yield return ["campus", "campuses"];

        yield return ["is", "are"];

        yield return ["addendum", "addenda"];
        yield return ["alga", "algae"];
        yield return ["appendix", "appendices"];
        yield return ["bias", "biases"];
        yield return ["bison", "bison"];
        yield return ["blitz", "blitzes"];
        yield return ["buzz", "buzzes"];
        yield return ["cactus", "cacti"];
        yield return ["corps", "corps"];
        yield return ["curriculum", "curricula"];
        yield return ["die", "dice"];
        yield return ["echo", "echoes"];
        yield return ["ellipsis", "ellipses"];
        yield return ["elk", "elk"];
        yield return ["emphasis", "emphases"];
        yield return ["embargo", "embargoes"];
        yield return ["focus", "foci"];
        yield return ["foot", "feet"];
        yield return ["fuse", "fuses"];
        yield return ["grass", "grass"];
        yield return ["hair", "hair"];
        yield return ["hero", "heroes"];
        yield return ["hippopotamus", "hippopotamuses"];
        yield return ["hoof", "hooves"];
        yield return ["iris", "irises"];
        yield return ["larva", "larvae"];
        yield return ["leaf", "leaves"];
        yield return ["loaf", "loaves"];
        yield return ["luggage", "luggage"];
        yield return ["means", "means"];
        yield return ["mail", "mail"];
        yield return ["millennium", "millennia"];
        yield return ["moose", "moose"];
        yield return ["mosquito", "mosquitoes"];
        yield return ["mud", "mud"];
        yield return ["nucleus", "nuclei"];
        yield return ["neurosis", "neuroses"];
        yield return ["oasis", "oases"];
        yield return ["offspring", "offspring"];
        yield return ["paralysis", "paralyses"];
        yield return ["phenomenon", "phenomena"];
        yield return ["potato", "potatoes"];
        yield return ["radius", "radii"];
        yield return ["salmon", "salmon"];
        yield return ["scissors", "scissors"];
        yield return ["shrimp", "shrimp"];
        yield return ["someone", "someone"];
        yield return ["stimulus", "stimuli"];
        yield return ["swine", "swine"];
        yield return ["syllabus", "syllabi"];
        yield return ["that", "those"];
        yield return ["thief", "thieves"];
        yield return ["this", "these"];
        yield return ["tie", "ties"];
        yield return ["tooth", "teeth"];
        yield return ["torpedo", "torpedoes"];
        yield return ["trellis", "trellises"];
        yield return ["trout", "trout"];
        yield return ["tuna", "tuna"];
        yield return ["vertebra", "vertebrae"];
        yield return ["veto", "vetoes"];
        yield return ["virus", "viruses"];
        yield return ["walrus", "walruses"];
        yield return ["waltz", "waltzes"];
        yield return ["zombie", "zombies"];

        yield return ["cookie", "cookies"];
        yield return ["bookie", "bookies"];
        yield return ["rookie", "rookies"];
        yield return ["roomie", "roomies"];
        yield return ["smoothie", "smoothies"];

        //Issue #789
        yield return ["cache", "caches"];

        //Issue #975, added by Alex Boutin
        yield return ["ex", "exes"];
        yield return ["", ""];

        //Issue #1100
        yield return ["doe", "does"];
        yield return ["hoe", "hoes"];
        yield return ["toe", "toes"];
        yield return ["woe", "woes"];

        //Issue #1132
        yield return ["metadata", "metadata"];

        //Issue #1154
        yield return ["a", "as"];
        yield return ["A", "As"];
        yield return ["s", "ss"];
        yield return ["S", "Ss"];
        yield return ["z", "zs"];
        yield return ["Z", "Zs"];
        yield return ["1", "1s"];

        //Issue #1252
        yield return ["pliers", "pliers"];
        yield return ["sheers", "sheers"];
        yield return ["valve", "valves"];
        yield return ["clothes", "clothes"];
        yield return ["lens", "lenses"];
        yield return ["apparatus", "apparatus"];
        yield return ["clove", "cloves"];
        yield return ["chassis", "chassis"];
        yield return ["explosive", "explosives"];
        yield return ["debris", "debris"];

        //Issue #1042
        yield return ["database", "databases"];

        //Issue #1962
        yield return ["premium", "premiums"];
        yield return ["stadium", "stadiums"];
        yield return ["podium", "podiums"];
        yield return ["ultimatum", "ultimatums"];
        yield return ["condominium", "condominiums"];
        yield return ["euphonium", "euphoniums"];
        yield return ["harmonium", "harmoniums"];
        yield return ["criterium", "criteriums"];
        yield return ["spandex", "spandexes"];
        yield return ["himself", "himself"];
        yield return ["herself", "herself"];
        yield return ["itself", "itself"];
        yield return ["myself", "myself"];
        yield return ["oneself", "oneself"];
        yield return ["yourself", "yourselves"];
        yield return ["self", "selves"];
        yield return ["aquarium", "aquaria"];
        yield return ["auditorium", "auditoria"];
        yield return ["consortium", "consortia"];
        yield return ["symposium", "symposia"];
    }

    IEnumerator IEnumerable.GetEnumerator() =>
        GetEnumerator();
}