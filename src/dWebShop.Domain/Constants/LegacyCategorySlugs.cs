namespace dWebShop.Domain.Constants;

/// <summary>
/// The old shop imported categories that share a name (e.g. "Temeljni premazi"
/// under several STO floor-coating systems) with growing digit suffixes:
/// temeljni-premazi0, temeljni-premazi01, ... Google treated those pages as
/// duplicates. Each one now gets a slug prefixed with its parent category.
/// Used by the migration that renames them and by the 301 redirects that keep
/// the old URLs working.
/// </summary>
public static class LegacyCategorySlugs
{
    public static readonly IReadOnlyDictionary<string, string> OldToNew = new Dictionary<string, string>
    {
        ["komponente-sustava0"] = "sustavi-ovjesene-ventilirane-fasade-komponente-sustava",
        ["pribor0"] = "sustavi-ovjesene-ventilirane-fasade-pribor",
        ["pribor01"] = "fasadne-obloge-pribor",
        ["komponente-sustava01"] = "sustavi-unutarnje-i-stropne-izolacije-komponente-sustava",
        ["pribor012"] = "sustavi-unutarnje-i-stropne-izolacije-pribor",
        ["temeljni-premazi0"] = "unutarnji-premazi-temeljni-premazi",
        ["mase-za-ispunjavanje0"] = "unutarnji-premazi-mase-za-ispunjavanje",
        ["efektni-materijali0"] = "unutarnji-premazi-efektni-materijali",
        ["komponente-sustava012"] = "akustika-komponente-sustava",
        ["pribor0123"] = "akustika-pribor",
        ["temeljni-premazi01"] = "lakovi-i-lazure-temeljni-premazi",
        ["mase-za-ispunjavanje01"] = "lakovi-i-lazure-mase-za-ispunjavanje",
        ["razrjedivaci0"] = "lakovi-i-lazure-razrjedivaci",
        ["temeljni-premazi012"] = "industrijski-premaz-temeljni-premazi",
        ["temeljni-premazi0123"] = "premaz-za-prometne-povrsine-temeljni-premazi",
        ["premazi0"] = "premaz-za-prometne-povrsine-premazi",
        ["zastitni-slojevi0"] = "premaz-za-prometne-povrsine-zastitni-slojevi",
        ["kvarcni-pijesak0"] = "premaz-za-prometne-povrsine-kvarcni-pijesak",
        ["temeljni-premazi01234"] = "elektricno-vodljiv-premaz-temeljni-premazi",
        ["vodljivi-slojevi0"] = "elektricno-vodljiv-premaz-vodljivi-slojevi",
        ["premazi01"] = "elektricno-vodljiv-premaz-premazi",
        ["zastitni-slojevi01"] = "elektricno-vodljiv-premaz-zastitni-slojevi",
        ["kvarcni-pijesak01"] = "elektricno-vodljiv-premaz-kvarcni-pijesak",
        ["temeljni-premazi012345"] = "premaz-za-ciste-prostorije-temeljni-premazi",
        ["vodljivi-slojevi01"] = "premaz-za-ciste-prostorije-vodljivi-slojevi",
        ["premazi012"] = "premaz-za-ciste-prostorije-premazi",
        ["zastitni-slojevi012"] = "premaz-za-ciste-prostorije-zastitni-slojevi",
        ["kvarcni-pijesak012"] = "premaz-za-ciste-prostorije-kvarcni-pijesak",
        ["temeljni-premazi0123456"] = "premaz-za-prehrambenu-industriju-temeljni-premazi",
        ["premazi0123"] = "premaz-za-prehrambenu-industriju-premazi",
        ["zastitni-slojevi0123"] = "premaz-za-prehrambenu-industriju-zastitni-slojevi",
        ["kvarcni-pijesak0123"] = "premaz-za-prehrambenu-industriju-kvarcni-pijesak",
        ["temeljni-premazi01234567"] = "funkcionalni-premaz-temeljni-premazi",
        ["premazi01234"] = "funkcionalni-premaz-premazi",
        ["zastitni-slojevi01234"] = "funkcionalni-premaz-zastitni-slojevi",
        ["dopunski-proizvodi0"] = "funkcionalni-premaz-dopunski-proizvodi",
        ["temeljni-premazi012345678"] = "premaz-za-balkone-temeljni-premazi",
        ["premazi012345"] = "premaz-za-balkone-premazi",
        ["zastitni-slojevi012345"] = "premaz-za-balkone-zastitni-slojevi",
        ["mjesavine-punila0"] = "premaz-za-balkone-mjesavine-punila",
        ["katalizatori0"] = "premaz-za-balkone-katalizatori",
        ["cipsevi0"] = "premaz-za-balkone-cipsevi",
        ["kvarcni-pijesak01234"] = "premaz-za-balkone-kvarcni-pijesak",
        ["dopunski-proizvodi01"] = "premaz-za-balkone-dopunski-proizvodi",
        ["dopunski-proizvodi012"] = "podni-premaz-dopunski-proizvodi",
        ["kvarcni-pijesak012345"] = "dopunski-proizvodi-kvarcni-pijesak",
        ["dopunski-proizvodi0123"] = "mortovi-dopunski-proizvodi",
        ["temeljni-premazi0123456789"] = "povrsinska-zastita-temeljni-premazi",
        ["fina-masa-za-izjednacavanje0"] = "povrsinska-zastita-fina-masa-za-izjednacavanje",
        ["premazi0123456"] = "povrsinska-zastita-premazi",
        ["mortovi-za-sanaciju0"] = "ojacanje-nosive-konstrukcije-mortovi-za-sanaciju",
        ["sredstva-za-ciscenje0"] = "ojacanje-nosive-konstrukcije-sredstva-za-ciscenje",
        ["brtvljenje0"] = "sanacija-betona-i-zastita-betona-brtvljenje",
        ["temeljni-premazi012345678910"] = "brtvljenje-temeljni-premazi",
        ["brtvljenje01"] = "brtvljenje-brtvljenje",
        ["dopunski-proizvodi01234"] = "brtvljenje-dopunski-proizvodi",
        ["ljepilo0"] = "injektiranje-pukotina-ljepilo",
        ["sredstva-za-ciscenje01"] = "injektiranje-pukotina-sredstva-za-ciscenje",
        ["temeljni-premazi01234567891011"] = "sanacija-spojnica-temeljni-premazi",
        ["ljepilo01"] = "sanacija-spojnica-ljepilo",
        ["temeljni-premazi0123456789101112"] = "tunel-temeljni-premazi",
        ["fina-masa-za-izjednacavanje01"] = "tunel-fina-masa-za-izjednacavanje",
        ["premazi01234567"] = "tunel-premazi",
        ["zastitni-slojevi0123456"] = "tunel-zastitni-slojevi",
    };
}
