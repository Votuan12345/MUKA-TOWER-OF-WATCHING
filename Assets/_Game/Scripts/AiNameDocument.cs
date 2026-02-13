using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class AiNameDocument
{
   public static readonly Dictionary<string, string> countryCodeByBotsName = new Dictionary<string, string>
{
    // Vietnamese names - VN
    {"7hkem10", "VN"}, {"convitdien", "VN"}, {"thanhhoabacdai", "VN"}, {"10 04 02 IUH", "VN"},
    {"Nhuyen20", "VN"}, {"LieuNhuYen", "VN"}, {"KiBaDat", "VN"}, {"anhBanhkheo", "VN"}, {"sangIT", "VN"},
    {"mazuong2k", "VN"}, {"vbnguyen", "VN"}, {"chiPhoNg", "VN"}, {"MinhHuster", "VN"}, {"DonhamTrung", "VN"},
    {"NguyenVan", "VN"}, {"TranThi", "VN"}, {"LeMinh", "VN"}, {"PhamHoang", "VN"},
    {"hoangminh99", "VN"}, {"thuyLinh", "VN"}, {"ducmanh2k", "VN"}, {"baolongHCM", "VN"}, {"anh.tuyet", "VN"},
    {"minhHUST", "VN"}, {"thuytran", "VN"}, {"ducAnh88", "VN"}, {"LinhSaigon", "VN"}, {"tuan-hanoi", "VN"},
        {"VyPTIT", "VN" }, { "giaicuubaozy", "VN" }, 

    // Korean gaming/esports names - KR
    {"Yasuo", "KR"}, {"Faker", "KR"}, {"T1 Chovy", "KR"}, {"Jugking", "KR"}, {"JeongJihoon", "KR"},
    {"hyunBin", "KR"}, {"KimJongUn", "KR"}, {"ParkJiSung", "KR"}, {"LeeMinHo", "KR"}, {"ChoiSeungHyun", "KR"},
    {"minJae94", "KR"}, {"sooYoung", "KR"}, {"jihoonPARK", "KR"}, {"seulGi22", "KR"}, {"taeMin.seoul", "KR"},
    {"jinWooKR", "KR"}, {"minji", "KR"}, {"sunghoon87", "KR"}, {"YunaSeoul", "KR"}, {"jimin-busan", "KR"},

    // Chinese names - CN
    {"XiaoWeiXiao", "CN"}, {"XiaoMei", "CN"}, {"XiaoHuaSheng", "CN"}, {"Xun", "CN"}, {"Bin", "CN"},
    {"Xiao_mei", "CN"}, {"WangLei", "CN"}, {"LiMing", "CN"}, {"ZhangWei", "CN"}, {"ChenHao", "CN"},
    {"liuXuan88", "CN"}, {"wangFeiBJ", "CN"}, {"zhaoLong", "CN"}, {"sunMing", "CN"}, {"zhou.yu", "CN"},
    {"chenWeiCN", "CN"}, {"xiaoli", "CN"}, {"yangming87", "CN"}, {"LiuBeijing", "CN"}, {"wang-shanghai", "CN"},

    // Japanese anime/manga names - JP
    {"RaidenShogun", "JP"}, {"Goku", "JP"}, {"Narutoo", "JP"}, {"UchihaItachi", "JP"},
    {"uyaaaa", "JP"}, {"atsu", "JP"}, {"kazuma", "JP"}, {"kirito", "JP"}, {"sharingan", "JP"},
    {"Mangekyou", "JP"}, {"miyuki_chan", "JP"}, {"momo_chan", "JP"}, {"Minamino", "JP"},
    {"TakeshiKitano", "JP"}, {"SatoTaro", "JP"}, {"YamadaHana", "JP"},
    {"sakuraTokyo", "JP"}, {"hiroshi99", "JP"}, {"yuki.chan", "JP"}, {"akiraSan", "JP"}, {"rena-kawaii", "JP"},
    {"takeshiJP", "JP"}, {"minami", "JP"}, {"ryuichi88", "JP"}, {"SakiOsaka", "JP"}, {"kenta-tokyo", "JP"},

    // German names - DE
    {"NIGHTMARE", "DE"}, {"666Ares666", "DE"}, {"Ev1ad3", "DE"}, {"ACE693", "DE"}, {"BadSanta", "DE"},
    {"Fairchild", "DE"}, {"Ghoostty", "DE"}, {"hitler666", "DE"}, {"3vi", "DE"}, {"GodThunderZeus", "DE"},
    {"gustav_malmo", "DE"}, {"MuellerHans", "DE"}, {"SchmidtAnna", "DE"}, {"WeberMax", "DE"},
    {"franzBerlin", "DE"}, {"gretchen87", "DE"}, {"wolfgangK", "DE"}, {"katrin_hh", "DE"}, {"juergen2k", "DE"},

    // Spanish/Latin American names - ES
    {"GUSTAVO-X", "ES"}, {"mariachi88", "ES"}, {"sergioGrande", "ES"}, {"carlos_santana", "ES"},
    {"paquito76", "ES"}, {"brunoMars", "ES"}, {"perez_vicente", "ES"}, {"GUTIERREZ", "ES"},
    {"joseMarquez", "ES"}, {"cesarChavez", "ES"}, {"pablo_escobar", "ES"}, {"fernando_alonso", "ES"},
    {"ricardo_malaga", "ES"}, {"carlos_v", "ES"}, {"sergioRAMOS", "ES"}, {"rafaelNadal", "ES"},
    {"GarciaLuis", "ES"}, {"LopezCarlos", "ES"},
    {"alejandro99", "ES"}, {"maria_valencia", "ES"}, {"diego_madrid", "ES"}, {"carmen_sev", "ES"}, {"antonio88", "ES"},

    // French names - FR
    {"ELLEN_ROSE", "FR"}, {"rosalia23", "FR"}, {"ELODIE", "FR"}, {"MELODIA", "FR"}, {"seraphine", "FR"},
    {"elodie_Paris", "FR"}, {"DuboisPierre", "FR"}, {"MartinMarie", "FR"}, {"BernardJean", "FR"},
    {"pierreLouis", "FR"}, {"amelie_lyon", "FR"}, {"julien92", "FR"}, {"chloe_nice", "FR"}, {"antoine_paris", "FR"},

    // Italian names - IT
    {"wolfheart", "IT"}, {"RAPHAEL", "IT"}, {"danteAlighieri", "IT"}, {"JULIETTA", "IT"},
    {"GIOVANNI", "IT"}, {"noctisLucis", "IT"}, {"SANDRO", "IT"}, {"RossiMarco", "IT"},
    {"FerrariLuca", "IT"}, {"BianchiFrancesca", "IT"},
    {"giuseppe_roma", "IT"}, {"maria_milano", "IT"}, {"francesco85", "IT"}, {"sofia_napoli", "IT"}, {"lorenzo99", "IT"},

    // Portuguese/Brazilian names - BR
    {"CR7", "BR"}, {"la_rivera", "BR"}, {"porao_do_mal", "BR"}, {"lu_cypher", "BR"},
    {"UNISSON", "BR"}, {"celinaD", "BR"}, {"ULISSES", "BR"}, {"karla_k", "BR"},
    {"mariaGuerreira", "BR"}, {"DAENERYS", "BR"}, {"catalina_v", "BR"}, {"valentina21", "BR"},
    {"SilvaJoao", "BR"}, {"SantosAna", "BR"}, {"OliveiraPedro", "BR"},
    {"bruno_rio", "BR"}, {"fernanda_sp", "BR"}, {"carlos87br", "BR"}, {"ana_brasilia", "BR"}, {"ricardo_mg", "BR"},

    // Russian/Slavic names - RU
    {"olg4_smirn", "RU"}, {"VanyaTheBrave", "RU"}, {"vladmir73", "RU"}, {"zhuangzi", "RU"},
    {"kurosawa", "RU"}, {"magdalena_2", "RU"}, {"CINNAMON", "RU"}, {"AURORA92", "RU"},
    {"taurusX", "RU"}, {"CAMERON_92", "RU"}, {"milaKunis", "RU"}, {"serjTankian", "RU"},
    {"IvanovAlexei", "RU"}, {"PetrovaNatasha", "RU"}, {"SidorovDmitri", "RU"},
    {"sergey_msk", "RU"}, {"anya_spb", "RU"}, {"dmitri99", "RU"}, {"katya_kiev", "RU"}, {"pavel_volga", "RU"},

    // Turkish names - TR
    {"nihal_turk", "TR"}, {"VATRA", "TR"}, {"VOLKAN", "TR"}, {"aliibn", "TR"},
    {"erzo_terra", "TR"}, {"ziya_sahin", "TR"}, {"YilmazAhmet", "TR"}, {"KayaFatma", "TR"}, {"Demir_Mehmet", "TR"},
    {"emre_ankara", "TR"}, {"ayse_istanbul", "TR"}, {"murat87", "TR"}, {"zeynep_izmir", "TR"}, {"burak_tr", "TR"},

    // Polish names - PL
    {"BRUNO_schulz", "PL"}, {"klaudia77", "PL"}, {"KowalskiJan", "PL"}, {"NowakAnna", "PL"}, {"WisniewskiPiotr", "PL"},
    {"kasia_krakow", "PL"}, {"tomek_warszawa", "PL"}, {"magda91", "PL"}, {"pawel_gdansk", "PL"}, {"ola_poznan", "PL"},

    // English/International names - GB
    {"nole", "GB"}, {"blackmen", "GB"}, {"USSgaga", "GB"}, {"RedZero", "GB"}, {"Shiraishi", "GB"},
    {"LISAMOON", "GB"}, {"noel_nino", "GB"}, {"finnMcCool", "GB"}, {"tH3SmuRt", "GB"}, {"oceanBreeze", "GB"},
    {"patrickStar", "GB"}, {"castor_star", "GB"}, {"ShineOnYou", "GB"}, {"eRiC-aUstin", "GB"},
    {"SmithJohn", "GB"}, {"JohnsonEmily", "GB"}, {"WilliamsJames", "GB"}, {"BrownSarah", "GB"},
    {"jamie_london", "GB"}, {"chloe_manchester", "GB"}, {"liam92", "GB"}, {"emma_glasgow", "GB"}, {"oliver_leeds", "GB"},
            { "RescueBaoZy", "US" }, { "HuuTuanWeUp", "US" },

    // American names - US
    {"hehe", "US"}, {"Cut3L0v3", "US"}, {"Mina", "US"}, {"xDisslike", "US"}, {"CPETEOD", "US"},
    {"TryToGet", "US"}, {"IShowSpeed", "US"}, {"PewDiePie", "US"}, {"AdamLevine", "US"}, {"Tesla", "US"},
    {"JohnnySin", "US"}, {"MAGA", "US"}, {"NoVaa", "US"}, {"AngelBaby75", "US"}, {"Squishy1969", "US"},
    {"1945", "US"}, {"iMaster", "US"}, {"1BUG", "US"}, {"BuyPremiumAds", "US"}, {"PleaseBuyPack", "US"},
    {"BeatMeNoob", "US"}, {"GlobalBan", "US"}, {"1852001", "US"}, {"shadow_strike23", "US"},
    {"JohnsonMike", "US"}, {"WilliamsSarah", "US"}, {"BrownDavid", "US"}, {"DavisJennifer", "US"},
    {"tyler_chicago", "US"}, {"madison_la", "US"}, {"hunter99", "US"}, {"brooklyn_nyc", "US"}, {"jackson_texas", "US"},

    // Arabic names - AE
    {"Aziz_AlFarsi", "AE"}, {"ghassan_s", "AE"}, {"AlAhmedMohammed", "AE"}, {"AlZahraSarah", "AE"}, {"AlMansouriFaisal", "AE"},
    {"omar_dubai", "AE"}, {"fatima_abu", "AE"}, {"ahmad88", "AE"}, {"layla_sharjah", "AE"}, {"khalid_uae", "AE"},

    // Scandinavian names - SE
    {"sofie_lund", "SE"}, {"larsUlrich", "SE"}, {"AnderssonLars", "SE"}, {"JohanssonAnna", "SE"}, {"KarlssonErik", "SE"},
    {"emma_stockholm", "SE"}, {"erik_goteborg", "SE"}, {"anna92", "SE"}, {"lars_malmo", "SE"}, {"maja_sweden", "SE"},

    // Indian names - IN
    {"raja_singh", "IN"}, {"SharmaRaj", "IN"}, {"GuptaPriya", "IN"}, {"SinghAmit", "IN"}, {"KumarSunita", "IN"},
    {"arjun_delhi", "IN"}, {"priya_mumbai", "IN"}, {"rajesh94", "IN"}, {"sneha_bangalore", "IN"}, {"vikram_chennai", "IN"},

    // Dutch names - NL
    {"XLavender", "NL"}, {"DeJongPeter", "NL"}, {"VanDijkMaria", "NL"}, {"JansenHans", "NL"},
    {"lars_amsterdam", "NL"}, {"eva_rotterdam", "NL"}, {"tim94", "NL"}, {"anna_utrecht", "NL"}, {"mark_hague", "NL"},

    // Canadian names - CA
    {"SmithCanada", "CA"}, {"MacDonaldJohn", "CA"}, {"TrudeauPierre", "CA"}, {"LeblancsarahQC", "CA"},
    {"lucas_toronto", "CA"}, {"chloe_vancouver", "CA"}, {"ethan92", "CA"}, {"sophie_montreal", "CA"}, {"noah_calgary", "CA"},

    // Australian names - AU
    {"SmithAussie", "AU"}, {"JohnsonMate", "AU"}, {"WilliamsOzzie", "AU"}, {"TaylorSydney", "AU"},
    {"jack_sydney", "AU"}, {"ruby_melbourne", "AU"}, {"cooper91", "AU"}, {"zoe_brisbane", "AU"}, {"liam_perth", "AU"},

    // Mexican names - MX
    {"GonzalezJuan", "MX"}, {"RodriguezMaria", "MX"}, {"HernandezCarlos", "MX"}, {"LopezAna", "MX"},
    {"diego_cdmx", "MX"}, {"sofia_guadalajara", "MX"}, {"carlos88", "MX"}, {"maria_monterrey", "MX"}, {"javier_mx", "MX"},

    // Nigerian names - NG
    {"OkaforChukwu", "NG"}, {"AdekunleYemi", "NG"}, {"NwosuChinwe", "NG"}, {"OlayinkaFemi", "NG"},
    {"chidi_lagos", "NG"}, {"amaka_abuja", "NG"}, {"emeka92", "NG"}, {"ngozi_kano", "NG"}, {"kemi_ibadan", "NG"},

    // South African names - ZA
    {"VanDerMerwe", "ZA"}, {"NelsonMandela", "ZA"}, {"PretoriusJan", "ZA"}, {"MthombeniSipho", "ZA"},
    {"thabo_joburg", "ZA"}, {"nomsa_capetown", "ZA"}, {"pieter89", "ZA"}, {"lerato_durban", "ZA"}, {"andre_za", "ZA"},

    // Egyptian names - EG
    {"AhmedMohammed", "EG"}, {"HassanFatma", "EG"}, {"MahmoudAhmed", "EG"}, {"AliZeinab", "EG"},
    {"omar_cairo", "EG"}, {"yasmin_alex", "EG"}, {"hassan91", "EG"}, {"nour_giza", "EG"}, {"ali_luxor", "EG"},

    // Thai names - TH
    {"SomchaiKrub", "TH"}, {"niranTH", "TH"}, {"ploy88", "TH"}, {"kamon.phuket", "TH"}, {"nimChiangmai", "TH"},
    {"siriporn", "TH"}, {"ananThai", "TH"}, {"malee92", "TH"}, {"chai-bangkok", "TH"}, {"nongPTY", "TH"},
    {"wannaKA", "TH"}, {"piriya2k", "TH"}, {"thanakit", "TH"}, {"ratana99", "TH"}, {"JasmineThailand", "TH"},

    // Indonesian names - ID
    {"budiJKT", "ID"}, {"sariBdg", "ID"}, {"adi89", "ID"}, {"rinasby", "ID"}, {"dediMDN", "ID"},
    {"mayaBALI", "ID"}, {"agusID", "ID"}, {"indira93", "ID"}, {"yogaJogja", "ID"}, {"tikaSolo", "ID"},
    {"BambangINA", "ID"}, {"sitinur", "ID"}, {"rahmat88", "ID"}, {"AyuCantik", "ID"}, {"hendriID", "ID"},

    // Malaysian names - MY
    {"ahmadKL", "MY"}, {"siti.penang", "MY"}, {"lee87", "MY"}, {"fatimahJB", "MY"}, {"rajIPOH", "MY"},
    {"nurulMY", "MY"}, {"kevinSabah", "MY"}, {"ain90", "MY"}, {"danielSWK", "MY"}, {"limMelaka", "MY"},
    {"WongAhBeng", "MY"}, {"ainulMalaysia", "MY"}, {"hafiz2k", "MY"}, {"LilyTan", "MY"}, {"azmanKL", "MY"},

    // Greek names - GR
    {"nikosATH", "GR"}, {"mariaTHESS", "GR"}, {"yiannis86", "GR"}, {"eleni.patras", "GR"}, {"kostasGR", "GR"},
    {"sofiaCrete", "GR"}, {"dimitris91", "GR"}, {"annaRhodes", "GR"}, {"petros-corfu", "GR"}, {"vasoMykonos", "GR"},
    {"StavrosGREECE", "GR"}, {"katarinaX", "GR"}, {"andreas88", "GR"}, {"HelenOfTroy", "GR"}, {"spyrosGR", "GR"},

    // Czech names - CZ
    {"pavelPHA", "CZ"}, {"janaBRNO", "CZ"}, {"tomas84", "CZ"}, {"eva.ostrava", "CZ"}, {"petrCZ", "CZ"},
    {"mariePLZEN", "CZ"}, {"jan90", "CZ"}, {"terezaLBC", "CZ"}, {"lukasOL", "CZ"}, {"katkaBUD", "CZ"},
    {"VaclavCZECH", "CZ"}, {"bozena", "CZ"}, {"martin88", "CZ"}, {"ZuzanaPrague", "CZ"}, {"milanCZ", "CZ"},

    // Hungarian names - HU
    {"laszloBP", "HU"}, {"katalinDEB", "HU"}, {"gabor85", "HU"}, {"zsuzsannaSZG", "HU"}, {"peterHU", "HU"},
    {"evaPECS", "HU"}, {"andras89", "HU"}, {"juditGYOR", "HU"}, {"istvanMSK", "HU"}, {"agnesKMT", "HU"},
    {"ZoltanHUNG", "HU"}, {"erzsebet", "HU"}, {"balazs87", "HU"}, {"IldikoBudapest", "HU"}, {"belaHU", "HU"},

    // Romanian names - RO
    {"adrianBUC", "RO"}, {"mariaCLUJ", "RO"}, {"ion83", "RO"}, {"ana.timisoara", "RO"}, {"mihaiRO", "RO"},
    {"elenaIASI", "RO"}, {"alexandru88", "RO"}, {"ioanaCTA", "RO"}, {"daniel-brasov", "RO"}, {"cristinaCRAIOVA", "RO"},
    {"VladROMANIA", "RO"}, {"codruta", "RO"}, {"stefan89", "RO"}, {"MonicaBucharest", "RO"}, {"florianRO", "RO"},

    // Finnish names - FI
    {"mikaHEL", "FI"}, {"annaTAMPERE", "FI"}, {"jukka82", "FI"}, {"laura.turku", "FI"}, {"villeFI", "FI"},
    {"sariOULU", "FI"}, {"henri87", "FI"}, {"mariaJYV", "FI"}, {"petri-lahti", "FI"}, {"ninaKUOPIO", "FI"},
    {"EinoFINLAND", "FI"}, {"aino", "FI"}, {"mikael88", "FI"}, {"SannaHelsinki", "FI"}, {"jussFI", "FI"},

    // Norwegian names - NO
    {"larsOSLO", "NO"}, {"ingridBGN", "NO"}, {"erik81", "NO"}, {"kari.trondheim", "NO"}, {"oleNO", "NO"},
    {"anneSTAV", "NO"}, {"magnus86", "NO"}, {"liseKRS", "NO"}, {"per-tromso", "NO"}, {"mariDRAMMEN", "NO"},
    {"OleNORWAY", "NO"}, {"astrid", "NO"}, {"harald89", "NO"}, {"SolveigOslo", "NO"}, {"bjornNO", "NO"},

    // Belgian names - BE
    {"janBRU", "BE"}, {"marieANTW", "BE"}, {"pieter80", "BE"}, {"ann.ghent", "BE"}, {"lucBE", "BE"},
    {"sofieBRUGES", "BE"}, {"thomas85", "BE"}, {"ineLEUVEN", "BE"}, {"koen-liege", "BE"}, {"lauraNAMUR", "BE"},
    {"FransVlaanderen", "BE"}, {"ingrid", "BE"}, {"luc88", "BE"}, {"NatalieBrussels", "BE"}, {"woutBE", "BE"},

    // Swiss names - CH
    {"hansZUR", "CH"}, {"petraGVA", "CH"}, {"marco79", "CH"}, {"anna.basel", "CH"}, {"rolfCH", "CH"},
    {"sandraBERN", "CH"}, {"lukas84", "CH"}, {"mayaLAUS", "CH"}, {"stefan-lucerne", "CH"}, {"ninaWINT", "CH"},
    {"FritzSWISS", "CH"}, {"ursula", "CH"}, {"bruno87", "CH"}, {"HeidiZurich", "CH"}, {"maxCH", "CH"},

    // Miscellaneous
    {"Interpol", "CH"}, {"DRAG0N", "GB"}, {"kleo_patra", "EG"}, {"ZED_987", "GB"},
    {"f1orella", "IT"}, {"katerinaX", "GR"}, {"leiaOrgana", "US"}, {"dalia_hadad", "IL"},
    {"yuuki_ash", "JP"}, {"aquarium", "JP"}, {"itsmederinQQ", "JP"}, {"papasaitemu", "JP"},
    {"barxau", "GB"}, {"CxMongx999", "GB"}
};

}
public static class ListExtensions
{
    private static System.Random rng = new System.Random();

    public static void Shuffle<T>(this IList<T> list)
    {
        int n = list.Count;
        while (n > 1)
        {
            n--;
            int k = rng.Next(n + 1);
            (list[k], list[n]) = (list[n], list[k]);
        }
    }
}
