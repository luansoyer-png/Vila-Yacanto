using System;
using System.Collections.Generic;
using VilaYacanto.Time;

namespace VilaYacanto.Fishing
{
    public enum FishRarity
    {
        Comum = 0,
        Incomum = 1,
        Raro = 2,
        MuitoRaro = 3
    }

    public enum FishWaterType
    {
        AguaDoce = 0,
        AguaSalgada = 1,
        Estuarino = 2
    }

    public enum FishWeatherRule
    {
        Qualquer = 0,
        SomenteSol = 1,
        SomenteChuva = 2
    }

    public enum FishTimeRule
    {
        Qualquer = 0,
        SomenteDia = 1,
        SomenteNoite = 2
    }

    [Serializable]
    public class FishSpeciesDef
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string Habitat { get; set; }
        public FishWaterType WaterType { get; set; }
        public FishRarity Rarity { get; set; }
        public float MinWeightKg { get; set; }
        public float MaxWeightKg { get; set; }
        public int SellPrice { get; set; }
        public int EnergyRestore { get; set; }
        public int Difficulty { get; set; } // 1..10
        public string SpriteKey { get; set; }
        public bool PrefersNight { get; set; }
        public bool PrefersRain { get; set; }

        // Regras estritas de disponibilidade sazonal, climática e de horário (v3.0.0)
        public Season[] AvailableSeasons { get; set; }
        public FishWeatherRule WeatherRule { get; set; }
        public FishTimeRule TimeRule { get; set; }
        public string CulinaryUses { get; set; }
        public string FishingRequirementText { get; set; }

        public bool IsAvailableIn(Season season, bool isRain, bool isNight)
        {
            bool seasonOk = false;
            if (AvailableSeasons == null || AvailableSeasons.Length == 0)
            {
                seasonOk = true;
            }
            else
            {
                for (int i = 0; i < AvailableSeasons.Length; i++)
                    if (AvailableSeasons[i] == season) { seasonOk = true; break; }
            }
            if (!seasonOk) return false;

            if (WeatherRule == FishWeatherRule.SomenteSol && isRain) return false;
            if (WeatherRule == FishWeatherRule.SomenteChuva && !isRain) return false;
            if (TimeRule == FishTimeRule.SomenteDia && isNight) return false;
            if (TimeRule == FishTimeRule.SomenteNoite && !isNight) return false;
            return true;
        }

        public string GetRarityName()
        {
            switch (Rarity)
            {
                case FishRarity.Comum: return "Comum";
                case FishRarity.Incomum: return "Incomum";
                case FishRarity.Raro: return "Raro";
                case FishRarity.MuitoRaro: return "Muito Raro";
                default: return "Comum";
            }
        }

        public string GetSeasonsSummary()
        {
            if (AvailableSeasons == null || AvailableSeasons.Length == 0) return "Todas";
            if (AvailableSeasons.Length == 4) return "Todas as estações";
            string[] names = new string[AvailableSeasons.Length];
            for (int i = 0; i < AvailableSeasons.Length; i++) names[i] = AvailableSeasons[i].ToString();
            return string.Join(", ", names);
        }
    }

    public static class FishDatabase
    {
        public static readonly List<FishSpeciesDef> AllSpecies = new List<FishSpeciesDef>();
        private static readonly Dictionary<string, FishSpeciesDef> ById = new Dictionary<string, FishSpeciesDef>(StringComparer.OrdinalIgnoreCase);

        static FishDatabase()
        {
            Season[] S_PRI = { Season.Primavera };
            Season[] S_VER = { Season.Verao };
            Season[] S_OUT = { Season.Outono };
            Season[] S_INV = { Season.Inverno };
            Season[] S_PV  = { Season.Primavera, Season.Verao };
            Season[] S_OI  = { Season.Outono, Season.Inverno };
            Season[] S_PO  = { Season.Primavera, Season.Outono };
            Season[] S_VI  = { Season.Verao, Season.Inverno };
            Season[] S_ALL = { Season.Primavera, Season.Verao, Season.Outono, Season.Inverno };

            // =================================================================
            // 32 ESPÉCIES BRASILEIRAS / AMAZÔNICAS (Mínimo 8+ disponíveis por estação!)
            // =================================================================

            // === PRIMAVERA (espécies exclusivas e compartilhadas) ===
            Add("peixe_tilapia",       "Tilápia",            "Peixe resistente e saboroso comum em águas calmas.",                     "Lago / Córrego",  FishWaterType.AguaDoce,    FishRarity.Comum,     0.4f,  2.5f,  45,  25, 2, "Fish/tilapia.png",         false, false, S_ALL, FishWeatherRule.Qualquer,    FishTimeRule.Qualquer,     "Peixe Assado, Caldo",         "Qualquer clima/horário");
            Add("peixe_arowana",       "Aruanã-Dourado",     "Peixe amazônico elegante que salta sobre as águas floridas da primavera.","Rio / Floresta",  FishWaterType.AguaDoce,    FishRarity.Raro,      1.5f,  6.0f, 220,  60, 7, "Fish/arowana.png",         false, false, S_PRI, FishWeatherRule.SomenteSol,  FishTimeRule.SomenteDia,   "Moqueca Amazônica, Altar 2",  "Primavera • Dia • Sol");
            Add("peixe_tucunare_azul", "Tucunaré-Azul",      "Variedade vibrante de tucunaré típica da primavera ensolarada.",          "Rio da Vila",     FishWaterType.AguaDoce,    FishRarity.Raro,      1.8f,  8.5f, 205,  58, 7, "Fish/tucunare_azul.png",   false, false, S_PRI, FishWeatherRule.SomenteSol,  FishTimeRule.SomenteDia,   "Assado Amazônico",            "Primavera • Dia • Sol");
            Add("peixe_olho_de_cao",   "Olho-de-Cão",        "Peixe costeiro avermelhado que surge em noites chuvosas da primavera.",  "Praia / Costa",   FishWaterType.AguaSalgada, FishRarity.Raro,      0.8f,  3.6f, 190,  52, 6, "Fish/olho_de_cao.png",     true,  true,  S_PRI, FishWeatherRule.SomenteChuva,FishTimeRule.SomenteNoite, "Caldeirada Costeira, Altar 2","Primavera • Noite • Chuva");
            Add("peixe_lambari",       "Lambari",            "Pequeno peixe prateado muito comum nos córregos da fazenda.",             "Córrego",         FishWaterType.AguaDoce,    FishRarity.Comum,     0.05f, 0.25f, 25,  15, 1, "Fish/lambari.png",         false, false, S_ALL, FishWeatherRule.Qualquer,    FishTimeRule.SomenteDia,   "Petisco Frito",               "Durante o dia");
            Add("peixe_piau",          "Piau",               "Peixe ágil prateado encontrado em cardumes nos riachos.",                 "Córrego / Rio",   FishWaterType.AguaDoce,    FishRarity.Comum,     0.4f,  2.2f,  48,  25, 2, "Fish/piau.png",            false, false, S_PV,  FishWeatherRule.Qualquer,    FishTimeRule.SomenteDia,   "Peixe na Brasa",              "Primavera/Verão • Dia");
            Add("peixe_pacu",          "Pacu",               "Peixe forte de rio, muito apreciado na culinária rural.",                 "Rio / Córrego",   FishWaterType.AguaDoce,    FishRarity.Comum,     1.0f,  6.5f,  65,  35, 3, "Fish/pacu.png",            false, false, S_PO,  FishWeatherRule.Qualquer,    FishTimeRule.Qualquer,     "Pacu Assado",                 "Primavera/Outono");
            Add("peixe_piraputanga",   "Piraputanga",        "Peixe cristalino de nadadeiras alaranjadas das águas limpas.",            "Serra / Rio",     FishWaterType.AguaDoce,    FishRarity.Incomum,   0.6f,  2.8f,  90,  40, 5, "Fish/piraputanga.png",     false, false, S_PRI, FishWeatherRule.SomenteSol,  FishTimeRule.SomenteDia,   "Moqueca, Grelhado",           "Primavera • Dia • Sol");

            // === VERÃO ===
            Add("peixe_tambaqui",      "Tambaqui",           "Peixe arredondado brasileiro que aprecia frutos caídos na água.",         "Rio / Lago",      FishWaterType.AguaDoce,    FishRarity.Incomum,   2.0f, 14.0f,  95,  45, 5, "Fish/tambaqui.png",        false, false, S_PV,  FishWeatherRule.Qualquer,    FishTimeRule.Qualquer,     "Costela de Tambaqui",         "Primavera/Verão");
            Add("peixe_tucunare",      "Tucunaré",           "Predador esportivo colorido com ocelo característico na cauda.",          "Rio / Lago",      FishWaterType.AguaDoce,    FishRarity.Raro,      1.5f,  9.5f, 165,  55, 7, "Fish/tucunare.png",        false, false, S_VER, FishWeatherRule.SomenteSol,  FishTimeRule.SomenteDia,   "Moqueca Amazônica, Altar 2",  "Verão • Dia • Sol");
            Add("peixe_pirarara",      "Pirarara",           "Grande bagre de cauda alaranjada das águas quentes do verão.",            "Rio Profundo",    FishWaterType.AguaDoce,    FishRarity.Raro,      8.0f, 42.0f, 260,  75, 8, "Fish/pirarara.png",        false, false, S_VER, FishWeatherRule.SomenteSol,  FishTimeRule.SomenteDia,   "Ensopado Amazônico",          "Verão • Dia • Sol");
            Add("peixe_bicuda",        "Bicuda Amazônica",   "Caçadora veloz de corpo alongado que ataca sob o sol forte do verão.",    "Rio / Floresta",  FishWaterType.AguaDoce,    FishRarity.Incomum,   1.2f,  6.5f, 130,  46, 6, "Fish/bicuda.png",          false, false, S_VER, FishWeatherRule.SomenteSol,  FishTimeRule.SomenteDia,   "Filé Grelhado",               "Verão • Dia • Sol");
            Add("peixe_surubim_chuva", "Surubim-da-Cheia",   "Bagre listrado raro que desperta apenas em noites chuvosas de verão.",    "Rio / Floresta",  FishWaterType.AguaDoce,    FishRarity.MuitoRaro, 6.0f, 34.0f, 360,  85, 9, "Fish/surubim_chuva.png",   true,  true,  S_VER, FishWeatherRule.SomenteChuva,FishTimeRule.SomenteNoite, "Moqueca Real, Altar 2",       "Verão • Noite • Chuva");
            Add("peixe_pirarucu",      "Pirarucu",           "Gigante amazônico raríssimo de escamas avermelhadas.",                    "Rio Profundo",    FishWaterType.AguaDoce,    FishRarity.MuitoRaro,18.0f, 95.0f, 450, 100,10, "Fish/pirarucu.png",        false, true,  S_VER, FishWeatherRule.SomenteChuva,FishTimeRule.Qualquer,     "Pirarucu de Casaca, Altar 10","Verão • Chuva");
            Add("peixe_dourado",       "Dourado",            "O lendário rei dos rios sul-americanos, brilhante e veloz.",              "Rio da Vila",     FishWaterType.AguaDoce,    FishRarity.Raro,      2.5f, 15.0f, 210,  65, 8, "Fish/dourado.png",         false, false, S_PV,  FishWeatherRule.SomenteSol,  FishTimeRule.SomenteDia,   "Dourado Assado",              "Primavera/Verão • Dia • Sol");
            Add("peixe_pescada",       "Pescada-Amarela",    "Peixe dourado cobiçado das águas litorâneas no verão.",                   "Praia",           FishWaterType.AguaSalgada, FishRarity.Raro,      2.0f, 12.0f, 195,  60, 7, "Fish/pescada_amarela.png", false, false, S_VER, FishWeatherRule.SomenteSol,  FishTimeRule.SomenteDia,   "Pescada Grelhada",            "Verão • Dia • Sol • Praia");

            // === OUTONO ===
            Add("peixe_apapa",         "Apapá-Dourado",      "Peixe reluzente que sobe os rios em dias chuvosos de outono.",            "Rio / Floresta",  FishWaterType.AguaDoce,    FishRarity.Raro,      1.6f,  7.2f, 215,  58, 7, "Fish/apapa.png",           false, true,  S_OUT, FishWeatherRule.SomenteChuva,FishTimeRule.SomenteDia,   "Moqueca, Altar 2",            "Outono • Dia • Chuva");
            Add("peixe_cachorra",      "Peixe-Cachorra",     "Predador noturno de presas longas ativo nas noites de outono.",           "Rio / Floresta",  FishWaterType.AguaDoce,    FishRarity.Raro,      2.0f, 11.0f, 195,  55, 7, "Fish/cachorra.png",        true,  false, S_OUT, FishWeatherRule.Qualquer,    FishTimeRule.SomenteNoite, "Assado de Rio, Altar 2",      "Outono • Noite");
            Add("peixe_mapara",        "Mapará",             "Peixe amazônico de carne macia muito pescado no outono ensolarado.",      "Rio / Lago",      FishWaterType.AguaDoce,    FishRarity.Incomum,   0.9f,  4.0f, 105,  42, 4, "Fish/mapara.png",          false, false, S_OUT, FishWeatherRule.SomenteSol,  FishTimeRule.SomenteDia,   "Caldo de Mapará",             "Outono • Dia • Sol");
            Add("peixe_curimbata",     "Curimbatá",          "Peixe migratório de fundo muito típico dos rios brasileiros.",            "Rio / Córrego",   FishWaterType.AguaDoce,    FishRarity.Incomum,   0.8f,  4.5f,  75,  35, 4, "Fish/curimbata.png",       false, true,  S_PO,  FishWeatherRule.SomenteChuva,FishTimeRule.Qualquer,     "Peixe Ensopado",              "Primavera/Outono • Chuva");
            Add("peixe_traira",        "Traíra",             "Predador de emboscada que habita margens com vegetação.",                 "Córrego / Lago",  FishWaterType.AguaDoce,    FishRarity.Comum,     0.6f,  3.2f,  55,  30, 3, "Fish/traira.png",          true,  false, S_OI,  FishWeatherRule.Qualquer,    FishTimeRule.SomenteNoite, "Traíra Recheada",             "Outono/Inverno • Noite");
            Add("peixe_matrinxa",      "Matrinxã",           "Peixe esportivo veloz encontrado em corredeiras serranas.",               "Serra / Rio",     FishWaterType.AguaDoce,    FishRarity.Raro,      1.0f,  4.8f, 140,  50, 6, "Fish/matrinxa.png",        false, false, S_OUT, FishWeatherRule.Qualquer,    FishTimeRule.SomenteDia,   "Matrinxã na Brasa",           "Outono • Dia");
            Add("peixe_pintado",       "Pintado",            "Grande peixe de couro com manchas escuras marcantes.",                    "Rio Profundo",    FishWaterType.AguaDoce,    FishRarity.Raro,      4.0f, 22.0f, 185,  60, 7, "Fish/pintado.png",         true,  true,  S_OI,  FishWeatherRule.SomenteChuva,FishTimeRule.SomenteNoite, "Pintado na Telha, Altar 2",   "Outono/Inverno • Noite • Chuva");
            Add("peixe_corvina",       "Corvina",            "Peixe marinho perolado de carne macia da costa brasileira.",              "Praia",           FishWaterType.AguaSalgada, FishRarity.Comum,     0.9f,  5.0f,  75,  38, 3, "Fish/corvina.png",         false, true,  S_OUT, FishWeatherRule.Qualquer,    FishTimeRule.Qualquer,     "Corvina Assada",              "Outono • Praia");

            // === INVERNO ===
            Add("peixe_mandi_lua",     "Mandi-da-Lua",       "Bagre prateado sereno que só aparece em noites límpidas de inverno.",     "Rio / Templo",    FishWaterType.AguaDoce,    FishRarity.Raro,      0.6f,  2.9f, 230,  60, 7, "Fish/mandi_lua.png",       true,  false, S_INV, FishWeatherRule.SomenteSol,  FishTimeRule.SomenteNoite, "Caldo Lunar, Altar 2",        "Inverno • Noite • Sem Chuva");
            Add("peixe_piraiba",       "Piraíba",            "Gigante lendário das profundezas que emerge sob tempestades de inverno.", "Rio Profundo",    FishWaterType.AguaDoce,    FishRarity.MuitoRaro,25.0f,110.0f, 490, 105,10, "Fish/piraiba.png",         true,  true,  S_INV, FishWeatherRule.SomenteChuva,FishTimeRule.SomenteNoite, "Banquete Real, Altar 10",     "Inverno • Noite • Chuva");
            Add("peixe_jundia",        "Jundiá",             "Bagre noturno de água doce, mais ativo sob chuva e à noite.",             "Córrego / Serra", FishWaterType.AguaDoce,    FishRarity.Incomum,   0.7f,  3.8f,  80,  38, 4, "Fish/jundia.png",          true,  true,  S_OI,  FishWeatherRule.SomenteChuva,FishTimeRule.SomenteNoite, "Ensopado de Jundiá",          "Outono/Inverno • Noite • Chuva");
            Add("peixe_jau",           "Jaú",                "Colossal bagre de fundo de força impressionante.",                        "Rio / Serra",     FishWaterType.AguaDoce,    FishRarity.MuitoRaro,12.0f, 65.0f, 380,  90, 9, "Fish/jau.png",             true,  true,  S_INV, FishWeatherRule.Qualquer,    FishTimeRule.SomenteNoite, "Jaú Defumado, Altar 10",      "Inverno • Noite");
            Add("peixe_anchova",       "Anchova Costeira",   "Peixe prateado de águas frias muito ativo sob o sol de inverno na praia.","Praia / Costa",   FishWaterType.AguaSalgada, FishRarity.Incomum,   1.4f,  7.5f, 135,  48, 5, "Fish/anchova.png",         false, false, S_INV, FishWeatherRule.SomenteSol,  FishTimeRule.SomenteDia,   "Anchova na Brasa",            "Inverno • Dia • Sol • Praia");
            Add("robalo",              "Robalo",             "Peixe nobre costeiro, muito valorizado na gastronomia.",                  "Praia / Costa",   FishWaterType.Estuarino,   FishRarity.Incomum,   1.2f, 11.0f, 120,  50, 5, "Fish/robalo.png",          false, false, S_ALL, FishWeatherRule.Qualquer,    FishTimeRule.Qualquer,     "Robalo Assado",               "Todas as estações • Praia");
            Add("peixe_tainha",        "Tainha",             "Peixe costeiro prateado que viaja em grandes cardumes no frio.",          "Praia",           FishWaterType.AguaSalgada, FishRarity.Comum,     0.8f,  4.2f,  60,  32, 2, "Fish/tainha.png",          false, false, S_VI,  FishWeatherRule.Qualquer,    FishTimeRule.SomenteDia,   "Tainha Recheada",             "Verão/Inverno • Dia • Praia");
            Add("peixe_garoupa",       "Garoupa",            "Peixe de recife raríssimo e extremamente valioso.",                        "Praia / Ilha",    FishWaterType.AguaSalgada, FishRarity.MuitoRaro, 3.5f, 24.0f, 410,  95, 9, "Fish/garoupa.png",         false, false, S_INV, FishWeatherRule.SomenteSol,  FishTimeRule.SomenteDia,   "Moqueca Nobre, Altar 10",     "Inverno • Dia • Sol • Praia");
        }

        private static void Add(string id, string name, string desc, string habitat, FishWaterType waterType, FishRarity rarity,
            float minW, float maxW, int sell, int energy, int diff, string spriteKey, bool night, bool rain,
            Season[] seasons, FishWeatherRule weatherRule, FishTimeRule timeRule, string culinaryUses, string reqText)
        {
            FishSpeciesDef def = new FishSpeciesDef
            {
                Id = id, Name = name, Description = desc, Habitat = habitat,
                WaterType = waterType, Rarity = rarity, MinWeightKg = minW, MaxWeightKg = maxW,
                SellPrice = sell, EnergyRestore = energy, Difficulty = diff, SpriteKey = spriteKey,
                PrefersNight = night, PrefersRain = rain,
                AvailableSeasons = seasons, WeatherRule = weatherRule, TimeRule = timeRule,
                CulinaryUses = culinaryUses, FishingRequirementText = reqText
            };
            AllSpecies.Add(def);
            ById[id] = def;
        }

        public static FishSpeciesDef GetById(string id)
        {
            if (string.IsNullOrEmpty(id)) return null;
            FishSpeciesDef def;
            return ById.TryGetValue(id, out def) ? def : null;
        }

        public static List<FishSpeciesDef> GetBySeason(Season season)
        {
            List<FishSpeciesDef> list = new List<FishSpeciesDef>();
            for (int i = 0; i < AllSpecies.Count; i++)
            {
                FishSpeciesDef f = AllSpecies[i];
                if (f.AvailableSeasons == null) continue;
                for (int s = 0; s < f.AvailableSeasons.Length; s++)
                    if (f.AvailableSeasons[s] == season) { list.Add(f); break; }
            }
            return list;
        }
    }
}
