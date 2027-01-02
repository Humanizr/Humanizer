namespace Humanizer;

/// <summary>
/// Container for registered vocabularies. At present, only a single vocabulary is supported: Default.
/// </summary>
public static class Vocabularies
{
    static readonly Lazy<Vocabulary> Instance = new(BuildDefault, LazyThreadSafetyMode.PublicationOnly);

    /// <summary>
    /// The default vocabulary used for singular/plural irregularities and custom acronym casing.
    /// Rules and acronyms added to this vocabulary are used by Singularize(), Pluralize(), and Humanize().
    /// At this time, multiple vocabularies and removing existing rules are not supported.
    /// </summary>
    public static Vocabulary Default => Instance.Value;

    internal static string ApplyAcronyms(string input) =>
        Instance.IsValueCreated ? Instance.Value.ApplyAcronyms(input) : input;

    internal static string NormalizeAcronyms(string input) =>
        Instance.IsValueCreated ? Instance.Value.NormalizeAcronyms(input) : input;

    /// <summary>
    /// Element names ending in -ium (and aluminum) are most often uncountable
    /// </summary>
    internal static readonly string[] UncountableChemicalElementNames =
    [
        "actinium",
        "aluminium",
        "aluminum",
        "americium",
        "barium",
        "berkelium",
        "beryllium",
        "bohrium",
        "cadmium",
        "caesium",
        "californium",
        "calcium",
        "cerium",
        "cesium",
        "chromium",
        "copernicium",
        "curium",
        "darmstadtium",
        "dubnium",
        "dysprosium",
        "einsteinium",
        "erbium",
        "europium",
        "fermium",
        "flerovium",
        "francium",
        "gadolinium",
        "gallium",
        "germanium",
        "hafnium",
        "hassium",
        "helium",
        "holmium",
        "indium",
        "iridium",
        "lawrencium",
        "lithium",
        "livermorium",
        "lutetium",
        "magnesium",
        "meitnerium",
        "mendelevium",
        "moscovium",
        "neodymium",
        "neptunium",
        "nihonium",
        "niobium",
        "nobelium",
        "osmium",
        "palladium",
        "plutonium",
        "polonium",
        "potassium",
        "praseodymium",
        "promethium",
        "protactinium",
        "radium",
        "rhenium",
        "rhodium",
        "roentgenium",
        "rubidium",
        "ruthenium",
        "rutherfordium",
        "samarium",
        "scandium",
        "seaborgium",
        "selenium",
        "sodium",
        "strontium",
        "technetium",
        "tellurium",
        "terbium",
        "thallium",
        "thorium",
        "thulium",
        "titanium",
        "uranium",
        "vanadium",
        "ytterbium",
        "yttrium",
        "zirconium",
    ];

    const string NounsTakingEs =
        "abacus|airbus|alias|apparatus|atlas|(?:(?<![a-z])|(?-i:(?<=[A-Za-z])(?=Bias)))bias|bonus|calculus|callus|campus|canvas|caucus|census|chorus|chrysalis|circus|citrus|clitoris|colossus|consensus|crocus|(?<![a-z])dais|dermis|discus|esophagus|eucalyptus|exodus|fo?etus|(?<![a-z])gas|" +
        "genius|hiatus|hibiscus|hippopotamus|(?<![a-z])ibis|ignoramus|impetus|(?:(?<!qu)|(?-i:(?=Iris)))iris|isthmus|lotus|mantis|marquis|minibus|minus|narcissus|nautilus|nexus|nimbus|octopus|omnibus|(?<![a-z])onus|pancreas|papyrus|pelvis|penis|platypus|plexus|polis|(?:(?<![a-z])|(?-i:(?<=[A-Za-z])(?=Opus|Plus)))(?:opus|plus)|" +
        "portcullis|proboscis|prospectus|rhinoceros|rhombus|ruckus|sarcophagus|saurus|sinus|status|stylus|surplus|terminus|thalamus|thermos|trellis|trolleybus|uterus|virus|walrus";

    // Stems of the -ium nouns whose -ia plural is used in English. Most other nouns ending in -ia are singular.
    const string LatinNounsEndingInIum =
        "aquari|(?:(?<![a-z])|(?-i:(?<=[A-Za-z])(?=Atri|Cili|Osti)))(?:atri|cili|osti)|auditori|bacteri|collegi|colloqui|compendi|condomini|consorti|crani|crematori|deliri|effluvi|empori|" +
        "endotheli|epitheli|equilibri|euphoni|gymnasi|harmoni|herbari|honorari|imperi|labi|medi|millenni|moratori|myceli|parameci|pericardi|planetari|podi|premi|presidi|" +
        "principi|sanatori|scriptori|solari|sporangi|stadi|symposi|terrari|trapezi|vivari";

    // Stems of the nouns whose -ses plural goes back to -sis. Most other nouns ending in -ses have a singular in -se.
    const string NounsEndingInSis =
        "(?-i:(?<![A-Za-z])|(?=[A-Z][a-z]))(?:ana|cata|kata|para)?ba|(?:cost|eigen)ba|amanuen|cathar|cente|diagno|diere|ellip|empha|exege|gene|(?:hemo|homeo|meta)sta|hystere|(?<![bps])ia|(?<!pe)kine|ly|mime|neme|oa|periphra|peristal|phore|phy|poie|progno|sep|synop|the|" +
        "(?:acid|anastom|apothe|asbest|brucell|cirrh|cyan|cyt|endometri|fibr|halit|hypn|kerat|mei|metamorph|mit|mononucle|myc|narc|necr|nephr|neur|(?<!c)osm|osteopor|psych|(?<!he)pt|scler|scoli|silic|sten|symbi|thromb|tubercul)o";

    // Used for both directions, so that a plural in -zes always goes back to the same noun.
    const string NounsEndingInZ =
        "(?<!me)zz|[clst]z|(?<!a)dz|[ae]nz|(?<!w)inz|warz|" +
        "topaz|kameez|khoz|showbiz|soyuz|cruz|iaz|ruiz|(?<![a-z])(?:ort|l)iz|[nñ]oz|(?<!trap|fri|e)ez";

    internal static Vocabulary BuildDefault()
    {
        var _default = new Vocabulary(buildingDefault: true);

        _default.AddPlural("$", "s");
        _default.AddPlural("s$", "s");
        _default.AddPlural("((?<!(?<![a-z])[mt]|(?-i:(?<=[a-z])[MT]))ax|(?-i:Ax)|test)is$", "$1es");
        _default.AddPlural("(vir|alumn|fung|cact|foc|radi|stimul|syllab|nucle)us$", "$1i");
        _default.AddPlural($"({NounsTakingEs})$", "$1es");
        _default.AddPlural("(buffal|tomat|volcan|ech|embarg|her|mosquit|potat|torped|vet)o$", "$1oes");
        _default.AddPlural("([dti])um$", "$1a");
        _default.AddPlural("sis$", "ses");
        _default.AddPlural("(cal|dwar|el|hal|hoo|lea|loa|scar|sel|shel|thie|tur|whar|wol)f$", "$1ves");
        _default.AddPlural("(kni|li|wi)fe$", "$1ves");
        _default.AddPlural("(hive)$", "$1s");
        _default.AddPlural("([^aeiouy]|qu)y$", "$1ies");
        _default.AddPlural("(x|ch|ss|sh)$", "$1es");
        _default.AddPlural("(czech|epoch|eunuch|(?<![a-z])loch|(hier|matri|mon|olig|patri|tetr)arch|stomach|tech)$", "$1s");
        _default.AddPlural("(matr|vert|ind|d)(ix|ex)$", "$1ices");
        _default.AddPlural("(^[m|l])ouse$", "$1ice");
        _default.AddPlural("^(ox)$", "$1en");
        _default.AddPlural($@"({NounsEndingInZ})(?<=\p{{L}}{{2}}z)$", "$1es");
        _default.AddPlural("(quiz|whiz|(?:(?<![a-z])|(?-i:(?<=[A-Za-z])(?=Fez)))fez)$", "$1zes");
        _default.AddPlural("(hertz)$", "$1");
        _default.AddPlural("(alumn|alg|larv|vertebr)a$", "$1ae");
        _default.AddPlural("(criteri|phenomen)on$", "$1a");

        _default.AddSingular("s$", "");
        _default.AddSingular("(n)ews$", "$1ews");
        _default.AddSingular("(addend|arboret|corrigend|dat|(?:(?<![a-z])|(?-i:(?<=[A-Za-z])(?=Dict)))dict|desiderat|errat|explanand|memorand|moment|quant|referend|sput|strat|ultimat)a$", "$1um");
        _default.AddSingular($"({LatinNounsEndingInIum})a$", "$1um");
        _default.AddSingular($"({NounsEndingInSis})ses$", "$1sis");
        _default.AddSingular("(.+)ves$", "$1ve");
        _default.AddSingular("(him|her|it|my|one)selves$", "$1self");
        _default.AddSingular("(hive)s$", "$1");
        _default.AddSingular("(tive)s$", "$1");
        _default.AddSingular("(cal|dwar|el|hal|hoo|lea|loa|scar|sel|shel|thie|tur|whar|wol)ves$", "$1f");
        _default.AddSingular("(li|wi|kni)ves$", "$1fe");
        _default.AddSingular("(^zomb)?([^aeiouy]|qu)ies$", "$2y");
        _default.AddSingular("(s)eries$", "$1eries");
        _default.AddSingular("(m)ovies$", "$1ovie");
        _default.AddSingular("(x|ch|ss|sh)es$", "$1");
        _default.AddSingular("(^[m|l])ice$", "$1ouse");
        _default.AddSingular("(?<!^[a-z])(o)es$", "$1");
        _default.AddSingular("(shoe)s$", "$1");
        _default.AddSingular("((?<![a-z])ax|(?-i:(?<=[A-Za-z])Ax)|cris|test)es$", "$1is");
        _default.AddSingular("(octop|vir|alumn|fung|cact|foc|hippopotam|radi|stimul|syllab|nucle)i$", "$1us");
        _default.AddSingular("(octop)odes$", "$1us");
        _default.AddSingular("(alumn|cact|foc|fung|nucle|radi|stimul|syllab)uses$", "$1us");
        _default.AddSingular($"({NounsTakingEs})es$", "$1");
        _default.AddSingular("^(ox)en", "$1");
        _default.AddSingular("(hel|matr|d)ices$", "$1ix");
        _default.AddSingular("(ap|cod|cort|spand|vort)ices$", "$1ex");
        _default.AddSingular("(vert|ind)ices$", "$1ex");
        _default.AddSingular($"({NounsEndingInZ})es$", "$1");
        _default.AddSingular("(quiz|whiz|(?:(?<![a-z])|(?-i:(?<=[A-Za-z])(?=Fez)))fez)zes$", "$1");
        _default.AddSingular("(alumn|alg|larv|vertebr)ae$", "$1a");
        _default.AddSingular("(criteri|phenomen)a$", "$1on");
        _default.AddSingular("([b|r|c]ook|room|smooth|brown|calor|coter|hood|junk|magp|menager|neckt|newb|pix|prair|rever|self|sort|talk|vegg)ies$", "$1ie");
        _default.AddSingular("(?<![a-z])(aunt|bean|bird|bowt|budg|coll|cut|d|food|freeb|gen|goal|group|hipp|l|p|sweet|tech|v)ies$", "$1ie");
        _default.AddSingular("(?<![a-z])(ache|canoe|oboe)s$", "$1");
        _default.AddSingular("((back|belly|ear|head|heart|stomach|tooth)ache|avalanche|cliche|cr[eè]che|moustache|mustache|niche|psyche|quiche|tiptoe)s$", "$1");

        _default.AddIrregular("person", "people");
        _default.AddIrregular("man", "men");
        _default.AddSingular("(abdomen|acumen|agnomen|albumen|bitumen|catechumen|cerumen|cognomen|cyclamen|dolmen|duramen|energumen|examen|flamen|flehmen|foramen|germen|gravamen|hegumen|hymen|limen|lumen|nomen|numen|pacmen|praenomen|prenomen|putamen|ramen|regimen|rumen|specimen|stamen|tegmen|tegumen|velamen|yamen|^amen|^omen)$", "$1");
        _default.AddPlural("(?<![a-z])(brahman|caiman|cayman|german|norman|ottoman|roman|shaman|talisman)$", "$1s");
        _default.AddIrregular("human", "humans");
        _default.AddIrregular("child", "children");
        _default.AddIrregular("sex", "sexes");
        _default.AddIrregular("glove", "gloves");
        _default.AddIrregular("move", "moves");
        _default.AddIrregular("goose", "geese");
        _default.AddIrregular("mongoose", "mongooses");
        _default.AddIrregular("dormouse", "dormice");
        _default.AddIrregular("wave", "waves");
        _default.AddIrregular("foot", "feet");
        _default.AddIrregular("tooth", "teeth");
        _default.AddIrregular("curriculum", "curricula");
        _default.AddIrregular("premium", "premiums");
        _default.AddIrregular("stadium", "stadiums");
        _default.AddPlural("((?<![a-z])podium|(?-i:(?<=[A-Za-z])Podium))$", "$1s");
        _default.AddSingular("((?<![a-z])podium|(?-i:(?<=[A-Za-z])Podium))s$", "$1");
        _default.AddIrregular("ultimatum", "ultimatums");
        _default.AddIrregular("condominium", "condominiums");
        _default.AddIrregular("euphonium", "euphoniums");
        _default.AddIrregular("harmonium", "harmoniums");
        _default.AddIrregular("criterium", "criteriums"); // Note: not the same as criterion
        _default.AddIrregular("spandex", "spandexes");
        _default.AddPlural("(octopi|hippopotami|premia|stadia|podia|ultimata|condominia|euphonia|harmonia)$", "$1");
        _default.AddIrregular("corpus", "corpora");
        _default.AddIrregular("genus", "genera");
        _default.AddIrregular("database", "databases");
        _default.AddIrregular("zombie", "zombies");
        _default.AddIrregular("personnel", "personnel");
        _default.AddIrregular("cache", "caches");
        _default.AddIrregular("olive", "olives", matchEnding: false);
        _default.AddIrregular("ex", "exes", matchEnding: false);
        _default.AddIrregular("is", "are", matchEnding: false);
        _default.AddIrregular("was", "were", matchEnding: false);
        _default.AddIrregular("that", "those", matchEnding: false);
        _default.AddIrregular("this", "these", matchEnding: false);
        _default.AddIrregular("bus", "buses", matchEnding: false);
        _default.AddIrregular("die", "dice", matchEnding: false);
        _default.AddIrregular("tie", "ties", matchEnding: false);
        _default.AddIrregular("lens", "lenses");
        _default.AddIrregular("clove", "cloves");
        _default.AddIrregular("valve", "valves");
        _default.AddIrregular("explosive", "explosives");

        _default.AddUncountable("staff");
        _default.AddUncountable("training");
        _default.AddUncountable("software");
        _default.AddUncountable("hardware");
        _default.AddUncountable("equipment");
        _default.AddUncountable("information");
        _default.AddUncountable("corn");
        _default.AddUncountable("milk");
        _default.AddUncountable("rice");
        _default.AddUncountable("money");
        _default.AddUncountable("species");
        _default.AddUncountable("series");
        _default.AddUncountable("fish");
        _default.AddUncountable("sheep");
        _default.AddUncountable("deer");
        _default.AddUncountable("aircraft");
        _default.AddUncountable("spacecraft");
        _default.AddUncountable("oz");
        _default.AddUncountable("tsp");
        _default.AddUncountable("tbsp");
        _default.AddUncountable("ml");
        _default.AddUncountable("l");
        _default.AddUncountable("water");
        _default.AddUncountable("waters");
        _default.AddUncountable("semen");
        _default.AddUncountable("sperm");
        _default.AddUncountable("bison");
        _default.AddUncountable("grass");
        _default.AddUncountable("hair");
        _default.AddUncountable("mud");
        _default.AddUncountable("elk");
        _default.AddUncountable("luggage");
        _default.AddUncountable("moose");
        _default.AddUncountable("offspring");
        _default.AddUncountable("salmon");
        _default.AddUncountable("shrimp");
        _default.AddUncountable("someone");
        _default.AddUncountable("himself");
        _default.AddUncountable("herself");
        _default.AddUncountable("itself");
        _default.AddUncountable("myself");
        _default.AddUncountable("oneself");
        _default.AddUncountable("swine");
        _default.AddUncountable("trout");
        _default.AddUncountable("tuna");
        _default.AddUncountable("corps");
        _default.AddUncountable("headquarters");
        _default.AddUncountable("police");
        _default.AddUncountable("scissors");
        _default.AddUncountable("means");
        _default.AddUncountable("mail");
        _default.AddUncountable("pliers");
        _default.AddUncountable("sheers");
        _default.AddUncountable("clothes");
        _default.AddUncountable("apparatus");
        _default.AddUncountable("chassis");
        _default.AddUncountable("debris");
        _default.AddUncountable("chaos");
        _default.AddUncountable("cosmos");
        _default.AddUncountable("rendezvous");
        _default.AddUncountable("tennis");
        _default.AddUncountable("asbestos");
        _default.AddUncountable("asparagus");
        _default.AddUncountable("cannabis");
        _default.AddUncountable("diabetes");
        _default.AddUncountable("economics");
        _default.AddUncountable("herpes");
        _default.AddUncountable("mathematics");
        _default.AddUncountable("measles");
        _default.AddUncountable("molasses");
        _default.AddUncountable("physics");
        _default.AddUncountable("politics");
        _default.AddUncountable("rabies");

        //Fix 1132
        _default.AddUncountable("metadata");

        Array.ForEach(UncountableChemicalElementNames, _default.AddUncountable);

        _default.MarkRulesAsBuiltIn();
        return _default;
    }
}