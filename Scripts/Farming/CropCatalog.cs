using System;
using System.Collections.Generic;
using VilaYacanto.Time;

namespace VilaYacanto.Farming
{
    public class CropDefinition
    {
        public string CropId { get; set; }
        public string SeedId { get { return "semente_" + CropId; } }
        public string Name { get; set; }
        public string SeedName { get { return "Semente de " + Name; } }
        public Season PrimarySeason { get; set; }
        public Season[] CompatibleSeasons { get; set; }
        public int DaysToGrow { get; set; }
        public int WaterRequiredPerDay { get; set; }
        public bool Regrows { get; set; }
        public int RegrowDays { get; set; }
        public int MaxHarvests { get; set; } // 0 = permanente/ilimitado (Café, Cacau), 1 = colheita única, >1 = múltiplas
        public int SeedBuyPrice { get; set; }
        public int HarvestSellPrice { get; set; }
        public int YieldMin { get; set; }
        public int YieldMax { get; set; }
        public int EnergyRestore { get; set; }
        public string RequiredHarvestTool { get; set; } // null = mão/qualquer, "tool_facao" = Cana, "tool_enxada" = Mandioca
        public bool IsPermanent { get; set; }
        public bool IsSubterranean { get; set; }
        public bool IsTuft { get; set; }
        public string Description { get; set; }

        public string SeedSpriteKey { get { return "Crops/" + CropId + "_seed.png"; } }
        public string ItemSpriteKey { get { return "Crops/" + CropId + "_item.png"; } }
        public string GetStageSpriteKey(int stage)
        {
            int s = Math.Max(1, Math.Min(4, stage));
            return "Crops/" + CropId + "_stage" + s + ".png";
        }

        public bool IsCompatibleWithSeason(Season season)
        {
            if (CompatibleSeasons == null || CompatibleSeasons.Length == 0)
                return season == PrimarySeason;
            for (int i = 0; i < CompatibleSeasons.Length; i++)
                if (CompatibleSeasons[i] == season) return true;
            return false;
        }

        public string GetSeasonsDisplay()
        {
            if (CompatibleSeasons == null || CompatibleSeasons.Length == 0)
                return SeasonName(PrimarySeason);
            string[] names = new string[CompatibleSeasons.Length];
            for (int i = 0; i < CompatibleSeasons.Length; i++)
                names[i] = SeasonName(CompatibleSeasons[i]);
            return string.Join(", ", names);
        }

        public static string SeasonName(Season s)
        {
            switch (s)
            {
                case Season.Primavera: return "Primavera";
                case Season.Verao: return "Verão";
                case Season.Outono: return "Outono";
                case Season.Inverno: return "Inverno";
                default: return s.ToString();
            }
        }
    }

    /// <summary>
    /// Catálogo oficial das 60 culturas brasileiras de Vila Yacanto (15 por estação),
    /// com compatibilidade climática realista e mecânicas especiais para culturas permanentes e raízes.
    /// </summary>
    public static class CropCatalog
    {
        public static readonly List<CropDefinition> All = new List<CropDefinition>();
        private static readonly Dictionary<string, CropDefinition> _byCropId = new Dictionary<string, CropDefinition>(StringComparer.OrdinalIgnoreCase);
        private static readonly Dictionary<string, CropDefinition> _bySeedId = new Dictionary<string, CropDefinition>(StringComparer.OrdinalIgnoreCase);

        static CropCatalog()
        {
            // =================================================================
            // 1. PRIMAVERA — 15 CULTURAS
            // =================================================================
            Add("tomate", "Tomate", Season.Primavera, new[] { Season.Primavera, Season.Verao }, 4, 1, true, 2, 4, 25, 55, 1, 2, 18, null, false, false, false, "Cresce em 4 dias. Produz frutos vermelhos em múltiplas colheitas.");
            Add("milho", "Milho", Season.Primavera, new[] { Season.Primavera, Season.Verao }, 5, 1, true, 3, 3, 30, 70, 1, 2, 22, null, false, false, false, "Cresce em 5 dias. Produz espigas douradas em múltiplas colheitas.");
            Add("feijao", "Feijão", Season.Primavera, new[] { Season.Primavera, Season.Outono }, 4, 1, false, 0, 1, 18, 48, 2, 3, 20, null, false, false, false, "Base da culinária brasileira. Rápido e produtivo em vagens.");
            Add("abobora", "Abóbora", Season.Primavera, new[] { Season.Primavera, Season.Verao, Season.Outono }, 6, 1, false, 0, 1, 45, 145, 1, 1, 30, null, false, false, false, "Cresce em 6 dias. Fruto grande com alto valor de mercado.");
            Add("pepino", "Pepino", Season.Primavera, new[] { Season.Primavera, Season.Verao }, 4, 1, true, 2, 3, 20, 42, 1, 2, 16, null, false, false, false, "Trepadeira refrescante com colheitas sucessivas.");
            Add("melancia", "Melancia", Season.Primavera, new[] { Season.Primavera, Season.Verao }, 7, 2, false, 0, 1, 50, 165, 1, 1, 34, null, false, false, false, "Fruto doce e suculento; exige boa irrigação.");
            Add("melao", "Melão", Season.Primavera, new[] { Season.Primavera, Season.Verao }, 6, 1, false, 0, 1, 42, 130, 1, 1, 28, null, false, false, false, "Fruto aromático muito valorizado no comércio local.");
            Add("pimentao", "Pimentão", Season.Primavera, new[] { Season.Primavera, Season.Verao }, 5, 1, true, 2, 3, 26, 62, 1, 2, 18, null, false, false, false, "Arbusto produtivo de frutos coloridos e aromáticos.");
            Add("quiabo", "Quiabo", Season.Primavera, new[] { Season.Primavera, Season.Verao }, 4, 1, true, 2, 4, 22, 46, 2, 3, 16, null, false, false, false, "Clássico brasileiro que rebrota rapidamente após colheita.");
            Add("abobrinha", "Abobrinha", Season.Primavera, new[] { Season.Primavera, Season.Verao }, 4, 1, true, 2, 3, 24, 54, 1, 2, 18, null, false, false, false, "Planta vigorosa de ciclo curto e ótimo rendimento.");
            Add("girassol", "Girassol", Season.Primavera, new[] { Season.Primavera, Season.Verao, Season.Outono }, 5, 1, false, 0, 1, 35, 105, 1, 2, 14, null, false, false, false, "Flor solar exuberante que rende sementes e óleo.");
            Add("amendoim", "Amendoim", Season.Primavera, new[] { Season.Primavera, Season.Verao }, 5, 1, false, 0, 1, 22, 68, 2, 3, 22, null, false, true, false, "Leguminosa de vagens subterrâneas rica em energia.");
            Add("batata_doce", "Batata-doce", Season.Primavera, new[] { Season.Primavera, Season.Verao, Season.Outono }, 5, 1, false, 0, 1, 24, 74, 2, 3, 26, null, false, true, false, "Raiz rústica, nutritiva e excelente para o comércio.");
            Add("alface", "Alface", Season.Primavera, new[] { Season.Primavera, Season.Outono, Season.Inverno }, 3, 1, false, 0, 1, 14, 38, 1, 2, 14, null, false, false, false, "Hortaliça de colheita muito rápida (3 dias).");
            Add("morango", "Morango", Season.Primavera, new[] { Season.Primavera, Season.Inverno }, 6, 1, true, 2, 5, 48, 95, 2, 3, 24, null, false, false, false, "Fruto doce de alto valor; produz várias colheitas.");

            // =================================================================
            // 2. VERÃO — 15 CULTURAS
            // =================================================================
            Add("soja", "Soja", Season.Verao, new[] { Season.Primavera, Season.Verao }, 6, 1, false, 0, 1, 32, 118, 2, 4, 18, null, false, false, false, "Planta de ciclo agrícola com produção abundante de vagens em etapa única.");
            Add("arroz", "Arroz", Season.Verao, new[] { Season.Primavera, Season.Verao }, 5, 2, false, 0, 1, 24, 82, 2, 4, 20, null, false, false, false, "Cereal fundamental; beneficia-se muito de valas de irrigação.");
            Add("mandioca", "Mandioca", Season.Verao, new[] { Season.Primavera, Season.Verao, Season.Outono }, 7, 1, false, 0, 1, 28, 115, 2, 4, 28, "tool_enxada", false, true, false, "Raiz subterrânea brasileira. Colha utilizando a Enxada para extrair as raízes.");
            Add("cana_acucar", "Cana-de-açúcar", Season.Verao, new[] { Season.Primavera, Season.Verao, Season.Outono }, 7, 1, true, 3, 5, 40, 98, 2, 3, 20, "tool_facao", false, false, true, "Cresce em touceiras altas. Colha com o Facão; rebrota automaticamente!");
            Add("abacaxi", "Abacaxi", Season.Verao, new[] { Season.Verao, Season.Primavera }, 8, 1, false, 0, 1, 55, 195, 1, 1, 34, null, false, false, false, "Fruto tropical nobre com excelente preço de venda.");
            Add("berinjela", "Berinjela", Season.Verao, new[] { Season.Verao, Season.Primavera }, 5, 1, true, 2, 3, 28, 66, 1, 2, 20, null, false, false, false, "Arbusto de frutos roxos brilhantes com múltiplas colheitas.");
            Add("jilo", "Jiló", Season.Verao, new[] { Season.Verao, Season.Primavera }, 5, 1, true, 2, 4, 20, 48, 2, 3, 16, null, false, false, false, "Tradicional na roça; produz generosamente no calor.");
            Add("maxixe", "Maxixe", Season.Verao, new[] { Season.Verao }, 4, 1, true, 2, 3, 18, 45, 2, 3, 16, null, false, false, false, "Trepadeira rústica típica do Brasil quente.");
            Add("chuchu", "Chuchu", Season.Verao, new[] { Season.Verao, Season.Outono }, 5, 1, true, 2, 4, 22, 50, 2, 3, 18, null, false, false, false, "Produz grande volume de frutos verdes durante toda a estação.");
            Add("mamao", "Mamão", Season.Verao, new[] { Season.Verao, Season.Primavera }, 9, 1, true, 3, 0, 75, 120, 1, 2, 32, null, true, false, false, "Mamoeiro permanente que produz frutos doces periodicamente.");
            Add("maracuja", "Maracujá", Season.Verao, new[] { Season.Verao, Season.Primavera }, 7, 1, true, 3, 4, 46, 108, 1, 2, 26, null, false, false, false, "Trepadeira aromática muito apreciada na vila.");
            Add("gergelim", "Gergelim", Season.Verao, new[] { Season.Verao, Season.Outono }, 5, 1, false, 0, 1, 26, 86, 2, 3, 15, null, false, false, false, "Grão oleaginoso resistente ao sol forte.");
            Add("inhame", "Inhame", Season.Verao, new[] { Season.Verao, Season.Outono }, 6, 1, false, 0, 1, 30, 98, 2, 3, 28, null, false, true, false, "Tubérculo nutritivo de excelente conservação.");
            Add("pimenta", "Pimenta", Season.Verao, new[] { Season.Verao, Season.Primavera }, 5, 1, true, 2, 4, 25, 64, 2, 3, 14, null, false, false, false, "Arbusto de pimentas ardidas com colheita contínua.");
            Add("batata_baroa", "Batata-baroa", Season.Verao, new[] { Season.Verao, Season.Outono }, 6, 1, false, 0, 1, 32, 104, 2, 3, 26, null, false, true, false, "Raiz amarela saborosa muito procurada para caldos.");

            // =================================================================
            // 3. OUTONO — 15 CULTURAS
            // =================================================================
            Add("cafe", "Café", Season.Outono, new[] { Season.Outono, Season.Primavera, Season.Verao }, 10, 1, true, 3, 0, 95, 145, 2, 3, 24, null, true, false, false, "Cafeeiro permanente! Crescimento demorado, mas produz frutos de café várias vezes.");
            Add("cacau", "Cacau", Season.Outono, new[] { Season.Outono, Season.Verao }, 12, 1, true, 4, 0, 110, 185, 1, 2, 28, null, true, false, false, "Árvore de cacau permanente! Frutos surgem no tronco com colheita periódica.");
            Add("cenoura", "Cenoura", Season.Outono, new[] { Season.Outono, Season.Inverno, Season.Primavera }, 4, 1, false, 0, 1, 18, 52, 1, 2, 20, null, false, true, false, "Raiz alaranjada doce de crescimento rápido.");
            Add("beterraba", "Beterraba", Season.Outono, new[] { Season.Outono, Season.Inverno }, 5, 1, false, 0, 1, 22, 68, 1, 2, 22, null, false, true, false, "Raiz roxa intensa, ótima para culinária e comércio.");
            Add("cebola", "Cebola", Season.Outono, new[] { Season.Outono, Season.Inverno }, 5, 1, false, 0, 1, 20, 62, 1, 2, 16, null, false, true, false, "Bulbo indispensável na cozinha da vila.");
            Add("alho", "Alho", Season.Outono, new[] { Season.Outono, Season.Inverno }, 5, 1, false, 0, 1, 26, 84, 1, 2, 14, null, false, true, false, "Tempero nobre com ótimo valor de revenda.");
            Add("repolho", "Repolho", Season.Outono, new[] { Season.Outono, Season.Inverno }, 5, 1, false, 0, 1, 24, 76, 1, 1, 22, null, false, false, false, "Cabeça compacta e pesada de clima ameno.");
            Add("couve", "Couve", Season.Outono, new[] { Season.Outono, Season.Inverno, Season.Primavera }, 4, 1, true, 2, 4, 18, 42, 2, 3, 18, null, false, false, false, "Folhosa brasileira que permite várias colheitas.");
            Add("brocolis", "Brócolis", Season.Outono, new[] { Season.Outono, Season.Inverno }, 5, 1, false, 0, 1, 28, 88, 1, 2, 22, null, false, false, false, "Inflorescência nutritiva de alto valor no outono.");
            Add("couve_flor", "Couve-flor", Season.Outono, new[] { Season.Outono, Season.Inverno }, 6, 1, false, 0, 1, 32, 102, 1, 1, 24, null, false, false, false, "Hortaliça delicada muito valorizada na cidade.");
            Add("ervilha", "Ervilha", Season.Outono, new[] { Season.Outono, Season.Inverno }, 4, 1, true, 2, 3, 20, 48, 2, 3, 18, null, false, false, false, "Vagens verdes doces com rebrota rápida.");
            Add("rabanete", "Rabanete", Season.Outono, new[] { Season.Outono, Season.Primavera }, 3, 1, false, 0, 1, 14, 42, 1, 2, 15, null, false, true, false, "Raiz picante de colheita relâmpago (3 dias).");
            Add("espinafre", "Espinafre", Season.Outono, new[] { Season.Outono, Season.Inverno }, 4, 1, true, 2, 3, 18, 46, 1, 2, 20, null, false, false, false, "Folhas ricas em ferro que revigoram energia.");
            Add("mandioquinha", "Mandioquinha", Season.Outono, new[] { Season.Outono, Season.Inverno }, 6, 1, false, 0, 1, 30, 98, 2, 3, 26, null, false, true, false, "Raiz aromática adaptada ao clima ameno das serras.");
            Add("nabo", "Nabo", Season.Outono, new[] { Season.Primavera, Season.Outono, Season.Inverno }, 3, 1, false, 0, 1, 15, 45, 1, 1, 16, null, false, true, false, "Cresce em 3 dias. Lucro rápido e confiável em várias estações.");

            // =================================================================
            // 4. INVERNO — 15 CULTURAS
            // =================================================================
            Add("trigo", "Trigo", Season.Inverno, new[] { Season.Inverno, Season.Outono }, 5, 1, false, 0, 1, 22, 74, 2, 3, 16, null, false, false, false, "Cereal de inverno essencial para pães e farinha.");
            Add("aveia", "Aveia", Season.Inverno, new[] { Season.Inverno, Season.Outono }, 4, 1, false, 0, 1, 18, 58, 2, 3, 18, null, false, false, false, "Grão resistente ao frio com colheita rápida.");
            Add("cevada", "Cevada", Season.Inverno, new[] { Season.Inverno, Season.Outono }, 5, 1, false, 0, 1, 24, 78, 2, 3, 16, null, false, false, false, "Cereal nobre muito usado em fermentação e cozinha.");
            Add("centeio", "Centeio", Season.Inverno, new[] { Season.Inverno }, 5, 1, false, 0, 1, 20, 68, 2, 3, 16, null, false, false, false, "Cereal rústico que prospera no frio seco.");
            Add("lentilha", "Lentilha", Season.Inverno, new[] { Season.Inverno, Season.Outono }, 5, 1, false, 0, 1, 26, 86, 2, 3, 22, null, false, false, false, "Leguminosa nutritiva muito procurada no inverno.");
            Add("grao_de_bico", "Grão-de-bico", Season.Inverno, new[] { Season.Inverno, Season.Outono }, 6, 1, false, 0, 1, 30, 102, 2, 3, 24, null, false, false, false, "Vagens ricas em proteína e ótimo preço de mercado.");
            Add("fava", "Fava", Season.Inverno, new[] { Season.Inverno, Season.Outono }, 5, 1, true, 2, 3, 24, 62, 2, 3, 22, null, false, false, false, "Vagens robustas que rendem múltiplas colheitas.");
            Add("chicoria", "Chicória", Season.Inverno, new[] { Season.Inverno, Season.Outono }, 3, 1, false, 0, 1, 14, 40, 1, 2, 15, null, false, false, false, "Folhosa rápida adaptada às noites frias.");
            Add("acelga", "Acelga", Season.Inverno, new[] { Season.Inverno, Season.Outono }, 4, 1, true, 2, 3, 18, 46, 1, 2, 18, null, false, false, false, "Talos crocantes e folhas nutritivas com rebrota.");
            Add("mostarda", "Mostarda", Season.Inverno, new[] { Season.Inverno, Season.Outono }, 4, 1, false, 0, 1, 16, 50, 1, 2, 16, null, false, false, false, "Folhas aromáticas e picantes do inverno rural.");
            Add("almeirao", "Almeirão", Season.Inverno, new[] { Season.Inverno, Season.Outono, Season.Primavera }, 3, 1, true, 2, 3, 15, 38, 1, 2, 15, null, false, false, false, "Folhosa resistente que rebrota facilmente.");
            Add("salsa", "Salsa", Season.Inverno, new[] { Season.Inverno, Season.Outono, Season.Primavera }, 3, 1, true, 2, 4, 14, 34, 2, 3, 10, null, false, false, false, "Erva aromática de crescimento rápido e corte contínuo.");
            Add("coentro", "Coentro", Season.Inverno, new[] { Season.Inverno, Season.Primavera, Season.Outono }, 3, 1, true, 2, 4, 14, 36, 2, 3, 10, null, false, false, false, "Tempero essencial da cozinha brasileira.");
            Add("cebolinha", "Cebolinha", Season.Inverno, new[] { Season.Inverno, Season.Outono, Season.Primavera, Season.Verao }, 3, 1, true, 2, 5, 16, 38, 2, 3, 12, null, false, false, false, "Cresce em qualquer estação e rebrota rapidamente.");
            Add("escarola", "Escarola", Season.Inverno, new[] { Season.Inverno, Season.Outono }, 4, 1, false, 0, 1, 18, 54, 1, 2, 16, null, false, false, false, "Folhosa tenra muito apreciada nas serras.");
        }

        private static void Add(string id, string name, Season primary, Season[] seasons,
            int days, int water, bool regrows, int regrowDays, int maxHarvests,
            int seedPrice, int sellPrice, int yMin, int yMax, int energy,
            string reqTool, bool isPerm, bool isSub, bool isTuft, string desc)
        {
            CropDefinition def = new CropDefinition
            {
                CropId = id,
                Name = name,
                PrimarySeason = primary,
                CompatibleSeasons = seasons,
                DaysToGrow = days,
                WaterRequiredPerDay = water,
                Regrows = regrows,
                RegrowDays = regrowDays,
                MaxHarvests = maxHarvests,
                SeedBuyPrice = seedPrice,
                HarvestSellPrice = sellPrice,
                YieldMin = yMin,
                YieldMax = yMax,
                EnergyRestore = energy,
                RequiredHarvestTool = reqTool,
                IsPermanent = isPerm,
                IsSubterranean = isSub,
                IsTuft = isTuft,
                Description = desc
            };
            All.Add(def);
            _byCropId[def.CropId] = def;
            _bySeedId[def.SeedId] = def;
        }

        public static CropDefinition GetByCropId(string cropId)
        {
            if (string.IsNullOrEmpty(cropId)) return null;
            CropDefinition d;
            return _byCropId.TryGetValue(cropId, out d) ? d : null;
        }

        public static CropDefinition GetBySeedId(string seedId)
        {
            if (string.IsNullOrEmpty(seedId)) return null;
            CropDefinition d;
            return _bySeedId.TryGetValue(seedId, out d) ? d : null;
        }

        public static List<CropDefinition> GetByPrimarySeason(Season season)
        {
            List<CropDefinition> list = new List<CropDefinition>();
            for (int i = 0; i < All.Count; i++)
                if (All[i].PrimarySeason == season) list.Add(All[i]);
            return list;
        }
    }
}
