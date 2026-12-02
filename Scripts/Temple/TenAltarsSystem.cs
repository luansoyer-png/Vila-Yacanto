using System;
using System.Collections.Generic;
using VilaYacanto.Fishing;
using VilaYacanto.Inventory;
using VilaYacanto.Story;
using VilaYacanto.Time;

namespace VilaYacanto.Temple
{
    public enum OfferingMatchKind
    {
        ExactItemId = 0,
        AnyOfIds = 1,
        UniqueItemsFromPool = 2
    }

    public class AltarOfferingDef
    {
        public string Key { get; set; }
        public string DisplayName { get; set; }
        public OfferingMatchKind MatchKind { get; set; }
        public string[] AcceptedItemIds { get; set; }
        public int RequiredCount { get; set; }
    }

    public class AltarDefinition
    {
        public int Number { get; set; } // 1..10
        public string Id { get; set; }
        public string Name { get; set; }
        public string Lore { get; set; }
        public string RewardTitle { get; set; }
        public string RewardDescription { get; set; }
        public string RelicRewardItemId { get; set; } // reliquia_altar_1..9 (Altar 10 não precisa)
        public int TileX { get; set; }
        public int TileY { get; set; }
        public List<AltarOfferingDef> Offerings { get; set; }

        public AltarDefinition()
        {
            Offerings = new List<AltarOfferingDef>();
        }
    }

    [Serializable]
    public class AltarOfferingProgress
    {
        public string OfferingKey { get; set; }
        public int DepositedCount { get; set; }
        public List<string> UniqueItemsDeposited { get; set; }

        public AltarOfferingProgress()
        {
            UniqueItemsDeposited = new List<string>();
        }
    }

    [Serializable]
    public class AltarSaveRecord
    {
        public int AltarNumber { get; set; }
        public bool Discovered { get; set; }
        public bool Completed { get; set; }
        public bool RewardGranted { get; set; }
        public List<AltarOfferingProgress> Offerings { get; set; }

        public AltarSaveRecord()
        {
            Offerings = new List<AltarOfferingProgress>();
        }
    }

    public class AltarDepositResult
    {
        public bool Success { get; set; }
        public int DepositedAmount { get; set; }
        public bool AltarJustCompleted { get; set; }
        public bool BlockedByYearCycle { get; set; }
        public bool BlockedByPreviousAltars { get; set; }
        public string Message { get; set; }
    }

    /// <summary>
    /// Sistema completo do Templo Asteca dos Dez Altares.
    /// - 10 altares individuais (1..10) com oferendas das 4 estações, pesca climática, cultivo, mineração, forja, caça, culinária e magia.
    /// - Bloqueio narrativo do 1º ano no Altar 10: só pode ser concluído no último dia do Ano 1 (Inverno Dia 28) ou a partir do Ano 2.
    /// - Anti-duplicação rigorosa: consome exatamente a quantidade faltante do inventário e persiste permanentemente.
    /// </summary>
    public class TenAltarsSystem
    {
        public const string YearCycleWaitMessage =
            "Os antigos espíritos aguardam o ciclo completo da natureza. Quando as quatro estações tiverem passado, a última oferenda poderá ser realizada.";

        public List<AltarDefinition> Altars { get; private set; }

        public TenAltarsSystem()
        {
            Altars = new List<AltarDefinition>();
            BuildAltars();
        }

        private void BuildAltars()
        {
            Altars.Clear();

            // ALTAR 1 — A OFERENDA DA FARTURA
            Altars.Add(new AltarDefinition
            {
                Number = 1, Id = "altar_01", Name = "Altar 1 — A Oferenda da Fartura",
                Lore = "Consagrado à terra fértil do vale. Pede os frutos mais preciosos cultivados sob o sol amazônico.",
                RewardTitle = "Solo Especial Fértil na Fazenda",
                RewardDescription = "Desbloqueia nova área cultivável com solo fértil especial na fazenda e concede a Relíquia do Altar 1.",
                RelicRewardItemId = "reliquia_altar_1",
                TileX = 17, TileY = 28,
                Offerings = new List<AltarOfferingDef>
                {
                    AnyOf("a1_cafe", "Café", new[] { "cafe", "crop_cafe" }, 10),
                    AnyOf("a1_cacau", "Cacau", new[] { "cacau", "crop_cacau" }, 20),
                    AnyOf("a1_mandioca", "Mandioca", new[] { "mandioca", "crop_mandioca" }, 20),
                    AnyOf("a1_abacaxi", "Abacaxi", new[] { "abacaxi", "crop_abacaxi" }, 10)
                }
            });

            // ALTAR 2 — A OFERENDA DAS ÁGUAS
            Altars.Add(new AltarDefinition
            {
                Number = 2, Id = "altar_02", Name = "Altar 2 — A Oferenda das Águas",
                Lore = "Dedicado aos rios, chuvas e marés. Exige peixes raros capturados nas quatro estações, sob sol, chuva e noite.",
                RewardTitle = "Restauração do Barco da Praia (Navegação)",
                RewardDescription = "A Caipora restaura o barco abandonado na praia, desbloqueando a navegação para a Ilha Ancestral!",
                RelicRewardItemId = "reliquia_altar_2",
                TileX = 38, TileY = 28,
                Offerings = new List<AltarOfferingDef>
                {
                    Exact("a2_pri_sol",   "Aruanã-Dourado (Primavera • Dia • Sol)",   "peixe_arowana", 1),
                    Exact("a2_ver_chuva", "Surubim-da-Cheia (Verão • Noite • Chuva)", "peixe_surubim_chuva", 1),
                    Exact("a2_out_chuva", "Apapá-Dourado (Outono • Dia • Chuva)",     "peixe_apapa", 1),
                    Exact("a2_inv_noite", "Mandi-da-Lua (Inverno • Noite • Sem Chuva)","peixe_mandi_lua", 1)
                }
            });

            // ALTAR 3 — A OFERENDA DA FLORESTA
            Altars.Add(new AltarDefinition
            {
                Number = 3, Id = "altar_03", Name = "Altar 3 — A Oferenda da Floresta",
                Lore = "Homenageia as grandes árvores ancestrais que sustentam o pulmão verde de Vila Yacanto.",
                RewardTitle = "Abertura de Caminhos da Floresta Antiga",
                RewardDescription = "Desbloqueia trilhas antigas e árvores especiais com Madeira Ancestral.",
                RelicRewardItemId = "reliquia_altar_3",
                TileX = 17, TileY = 23,
                Offerings = new List<AltarOfferingDef>
                {
                    AnyOf("a3_mad_comum", "Madeira Comum", new[] { "madeira", "madeira_cedro", "madeira_eucalipto" }, 100),
                    AnyOf("a3_mad_res",   "Madeira Resistente (Ipê/Jatobá/Araucária)", new[] { "madeira_ipe_amarelo", "madeira_jatoba", "madeira_araucaria", "madeira_mogno" }, 50),
                    AnyOf("a3_mad_rara",  "Madeira Rara (Pau-Brasil/Ancestral)", new[] { "madeira_pau_brasil", "madeira_ancestral" }, 30),
                    Exact("a3_cipo",      "Cipó", "cipo", 20),
                    Exact("a3_fibra",     "Fibra Vegetal", "fibra", 20)
                }
            });

            // ALTAR 4 — A OFERENDA DA PEDRA
            Altars.Add(new AltarDefinition
            {
                Number = 4, Id = "altar_04", Name = "Altar 4 — A Oferenda da Pedra",
                Lore = "Honra as montanhas e as veias minerais escondidas sob a serra.",
                RewardTitle = "Passagem Mineral Profunda",
                RewardDescription = "Desbloqueia acesso à passagem mineral e depósitos de Minério Celeste na mina.",
                RelicRewardItemId = "reliquia_altar_4",
                TileX = 38, TileY = 23,
                Offerings = new List<AltarOfferingDef>
                {
                    Exact("a4_pedra",     "Pedra", "pedra", 100),
                    Exact("a4_ferro",     "Minério de Ferro", "minerio_ferro", 30),
                    Exact("a4_carvao_m",  "Carvão Mineral", "carvao_mineral", 20),
                    Exact("a4_silex",     "Sílex", "silex", 10),
                    Exact("a4_obsidiana", "Obsidiana", "obsidiana", 5)
                }
            });

            // ALTAR 5 — A OFERENDA DO FOGO
            Altars.Add(new AltarDefinition
            {
                Number = 5, Id = "altar_05", Name = "Altar 5 — A Oferenda do Fogo",
                Lore = "Celebra a chama que protege a vila durante a noite e forja as ferramentas do sobrevivente.",
                RewardTitle = "Forja Ancestral Desbloqueada",
                RewardDescription = "Desbloqueia a Forja Ancestral e receitas de equipamentos reforçados.",
                RelicRewardItemId = "reliquia_altar_5",
                TileX = 17, TileY = 18,
                Offerings = new List<AltarOfferingDef>
                {
                    Exact("a5_carvao_v", "Carvão Vegetal", "carvao_vegetal", 30),
                    Exact("a5_carvao_m", "Carvão Mineral", "carvao_mineral", 20),
                    Exact("a5_fogueira", "Fogueira", "item_fogueira", 10),
                    Exact("a5_madeira",  "Madeira", "madeira", 20)
                }
            });

            // ALTAR 6 — A OFERENDA DA CAÇA
            Altars.Add(new AltarDefinition
            {
                Number = 6, Id = "altar_06", Name = "Altar 6 — A Oferenda da Caça",
                Lore = "Pede respeito ao ciclo da fauna e das criaturas noturnas que rondam o vale.",
                RewardTitle = "Proteção Permanente da Fazenda",
                RewardDescription = "A Caipora expulsa permanentemente todas as criaturas hostis da Fazenda, mantendo a fauna pacífica!",
                RelicRewardItemId = "reliquia_altar_6",
                TileX = 38, TileY = 18,
                Offerings = new List<AltarOfferingDef>
                {
                    AnyOf("a6_carne", "Carnes (Caça/Pesca)", new[] { "carne", "carne_assada", "assado_amazonico" }, 10),
                    Exact("a6_pele",  "Peles", "pele", 10),
                    Exact("a6_osso",  "Ossos", "osso", 10),
                    AnyOf("a6_criat", "Materiais de Criaturas / Penas", new[] { "pena", "essencia_espiritual", "obsidiana" }, 10)
                }
            });

            // ALTAR 7 — A OFERENDA DA SABEDORIA
            Altars.Add(new AltarDefinition
            {
                Number = 7, Id = "altar_07", Name = "Altar 7 — A Oferenda da Sabedoria",
                Lore = "Reverencia o conhecimento culinário, botânico e cultural dos povos da floresta.",
                RewardTitle = "Biblioteca Antiga de Vila Yacanto",
                RewardDescription = "Desbloqueia a Biblioteca Antiga na vila, expandindo a enciclopédia, o manual e receitas com NPCs.",
                RelicRewardItemId = "reliquia_altar_7",
                TileX = 17, TileY = 13,
                Offerings = new List<AltarOfferingDef>
                {
                    AnyOf("a7_pratos", "Pratos Preparados", new[] { "caldo_mandioca", "moqueca_amazonica", "bolo_milho_lanita", "suco_maracuja_especial", "assado_amazonico", "omelete_caipira", "carne_assada", "pamonha_junina", "canjica_junina" }, 10),
                    AnyOf("a7_frutas", "Frutas", new[] { "abacaxi", "melancia", "morango", "manga", "jabuticaba", "coco", "maracuja", "mamao", "goiaba", "melao", "amora" }, 10),
                    AnyOf("a7_veg",    "Vegetais / Raízes", new[] { "tomate", "mandioca", "milho", "abobora", "cenoura", "batata_doce", "feijao", "pepino", "quiabo", "inhame", "beterraba", "alface" }, 10),
                    AnyOf("a7_ervas",  "Ervas & Plantas Especiais", new[] { "coentro", "salsinha", "manjericao", "hortela", "erva_doce", "camomila", "alecrim", "gengibre", "flor_lua_noturna" }, 10)
                }
            });

            // ALTAR 8 — A OFERENDA DA LUA
            Altars.Add(new AltarDefinition
            {
                Number = 8, Id = "altar_08", Name = "Altar 8 — A Oferenda da Lua",
                Lore = "Brilha apenas sob o manto noturno, unindo os espíritos da mata às flores bioluminescentes.",
                RewardTitle = "Área Sobrenatural & Magia da Natureza",
                RewardDescription = "Fortalece a conexão espiritual e desperta novas manifestações mágicas da natureza.",
                RelicRewardItemId = "reliquia_altar_8",
                TileX = 38, TileY = 13,
                Offerings = new List<AltarOfferingDef>
                {
                    Exact("a8_flor_lua", "Flor-da-Lua Noturna", "flor_lua_noturna", 10),
                    Exact("a8_essencia", "Essência Espiritual", "essencia_espiritual", 5),
                    AnyOf("a8_noturno",  "Materiais Noturnos (Obsidiana/Peixes Noturnos)", new[] { "obsidiana", "peixe_mandi_lua", "peixe_surubim_chuva", "peixe_piraiba", "peixe_jau" }, 5)
                }
            });

            // ALTAR 9 — A OFERENDA DAS ESTAÇÕES (gerado dinamicamente das 60 culturas oficiais do CropCatalog!)
            Altars.Add(new AltarDefinition
            {
                Number = 9, Id = "altar_09", Name = "Altar 9 — A Oferenda das Estações",
                Lore = "Exige o tributo das quatro estações completas: Primavera, Verão, Outono e Inverno.",
                RewardTitle = "Santuário das Quatro Estações",
                RewardDescription = "Libera sementes raras e acesso ao equilíbrio agrícola das quatro estações.",
                RelicRewardItemId = "reliquia_altar_9",
                TileX = 27, TileY = 13,
                Offerings = new List<AltarOfferingDef>
                {
                    UniquePool("a9_primavera", "Produtos Diferentes da Primavera", GetCropIdsForSeason(Season.Primavera), 15),
                    UniquePool("a9_verao",     "Produtos Diferentes do Verão",     GetCropIdsForSeason(Season.Verao), 15),
                    UniquePool("a9_outono",    "Produtos Diferentes do Outono",    GetCropIdsForSeason(Season.Outono), 15),
                    UniquePool("a9_inverno",   "Produtos Diferentes do Inverno",   GetCropIdsForSeason(Season.Inverno), 15)
                }
            });

            // ALTAR 10 — A OFERENDA DA RESTAURAÇÃO (ALTAR FINAL)
            Altars.Add(new AltarDefinition
            {
                Number = 10, Id = "altar_10", Name = "Altar 10 — A Oferenda da Restauração",
                Lore = "O altar supremo do Templo Asteca. Só pode ser ativado quando os 9 altares anteriores estiverem concluídos e o ciclo completo do 1º ano tiver passado.",
                RewardTitle = "Restauração Final do Avião P-32 pela Caipora",
                RewardDescription = "A Caipora acompanha o protagonista até os destroços e restaura completamente o avião P-32!",
                RelicRewardItemId = "",
                TileX = 27, TileY = 7,
                Offerings = new List<AltarOfferingDef>
                {
                    UniquePool("a10_reliquias", "9 Relíquias dos Altares 1 a 9", new[] { "reliquia_altar_1", "reliquia_altar_2", "reliquia_altar_3", "reliquia_altar_4", "reliquia_altar_5", "reliquia_altar_6", "reliquia_altar_7", "reliquia_altar_8", "reliquia_altar_9" }, 9),
                    AnyOf("a10_pratos",   "Pratos Especiais", new[] { "caldo_mandioca", "moqueca_amazonica", "bolo_milho_lanita", "suco_maracuja_especial", "assado_amazonico", "omelete_caipira" }, 10),
                    AnyOf("a10_peixes",   "Peixes Raros", new[] { "peixe_pirarucu", "peixe_piraiba", "peixe_garoupa", "peixe_jau", "peixe_surubim_chuva", "peixe_arowana", "peixe_dourado", "peixe_apapa", "peixe_mandi_lua", "peixe_pirarara" }, 10),
                    AnyOf("a10_madeira",  "Madeiras Especiais", new[] { "madeira_ancestral", "madeira_pau_brasil", "madeira_ipe_amarelo", "madeira_mogno" }, 10),
                    AnyOf("a10_minerio",  "Minérios Raros", new[] { "minerio_celeste", "minerio_ouro", "obsidiana" }, 10),
                    Exact("a10_caipora",  "Selo da Caipora", "selo_caipora", 1)
                }
            });
        }

        private static string[] GetCropIdsForSeason(Season season)
        {
            List<string> ids = new List<string>();
            for (int i = 0; i < VilaYacanto.Farming.CropCatalog.All.Count; i++)
                if (VilaYacanto.Farming.CropCatalog.All[i].PrimarySeason == season)
                    ids.Add(VilaYacanto.Farming.CropCatalog.All[i].CropId);
            return ids.ToArray();
        }

        private static AltarOfferingDef Exact(string key, string name, string itemId, int qty)
        {
            return new AltarOfferingDef { Key = key, DisplayName = name, MatchKind = OfferingMatchKind.ExactItemId, AcceptedItemIds = new[] { itemId }, RequiredCount = qty };
        }

        private static AltarOfferingDef AnyOf(string key, string name, string[] ids, int qty)
        {
            return new AltarOfferingDef { Key = key, DisplayName = name, MatchKind = OfferingMatchKind.AnyOfIds, AcceptedItemIds = ids, RequiredCount = qty };
        }

        private static AltarOfferingDef UniquePool(string key, string name, string[] ids, int qty)
        {
            return new AltarOfferingDef { Key = key, DisplayName = name, MatchKind = OfferingMatchKind.UniqueItemsFromPool, AcceptedItemIds = ids, RequiredCount = qty };
        }

        public AltarDefinition GetAltar(int number)
        {
            for (int i = 0; i < Altars.Count; i++)
                if (Altars[i].Number == number) return Altars[i];
            return null;
        }

        public AltarDefinition GetAltarNear(string biome, float px, float py, float maxDist = 2.3f)
        {
            if (!string.Equals(biome, "Templo_Asteca", StringComparison.OrdinalIgnoreCase)) return null;
            float r2 = maxDist * maxDist;
            AltarDefinition best = null;
            float bestD2 = r2;
            for (int i = 0; i < Altars.Count; i++)
            {
                AltarDefinition a = Altars[i];
                float dx = a.TileX - px, dy = a.TileY - py;
                float d2 = dx * dx + dy * dy;
                if (d2 <= bestD2) { bestD2 = d2; best = a; }
            }
            return best;
        }

        public static AltarSaveRecord GetOrCreateRecord(StoryManager story, int altarNumber)
        {
            if (story == null || story.Progress == null) return new AltarSaveRecord { AltarNumber = altarNumber };
            if (story.Progress.AltarRecords == null) story.Progress.AltarRecords = new List<AltarSaveRecord>();
            for (int i = 0; i < story.Progress.AltarRecords.Count; i++)
                if (story.Progress.AltarRecords[i].AltarNumber == altarNumber)
                    return story.Progress.AltarRecords[i];
            AltarSaveRecord rec = new AltarSaveRecord { AltarNumber = altarNumber };
            story.Progress.AltarRecords.Add(rec);
            return rec;
        }

        public static AltarOfferingProgress GetOrCreateOfferingProgress(AltarSaveRecord rec, string key)
        {
            if (rec.Offerings == null) rec.Offerings = new List<AltarOfferingProgress>();
            for (int i = 0; i < rec.Offerings.Count; i++)
                if (rec.Offerings[i].OfferingKey == key) return rec.Offerings[i];
            AltarOfferingProgress op = new AltarOfferingProgress { OfferingKey = key, DepositedCount = 0 };
            rec.Offerings.Add(op);
            return op;
        }

        public static bool IsFirstYearCycleComplete(TimeSystem time)
        {
            if (time == null) return false;
            if (time.Year >= 2) return true;
            return time.Year == 1 && time.CurrentSeason == Season.Inverno && time.Day >= 28;
        }

        public int GetCompletedCount(StoryManager story)
        {
            int c = 0;
            for (int i = 1; i <= 10; i++)
                if (GetOrCreateRecord(story, i).Completed) c++;
            return c;
        }

        public bool AreFirstNineCompleted(StoryManager story)
        {
            for (int i = 1; i <= 9; i++)
                if (!GetOrCreateRecord(story, i).Completed) return false;
            return true;
        }

        public bool IsAltarOfferingsFilled(AltarDefinition altar, StoryManager story)
        {
            if (altar == null) return false;
            AltarSaveRecord rec = GetOrCreateRecord(story, altar.Number);
            for (int i = 0; i < altar.Offerings.Count; i++)
            {
                AltarOfferingProgress op = GetOrCreateOfferingProgress(rec, altar.Offerings[i].Key);
                if (op.DepositedCount < altar.Offerings[i].RequiredCount) return false;
            }
            return true;
        }

        /// <summary>
        /// Deposita 1 unidade ou todas as unidades compatíveis do inventário em um requisito (ou no altar inteiro).
        /// Anti-duplicação rigorosa: nunca consome além do necessário e só grava se RemoveItem confirmar.
        /// </summary>
        public AltarDepositResult DepositFromInventory(
            int altarNumber,
            int specificOfferingIndex, // -1 = depositar tudo que o jogador tiver para este altar
            bool singleUnitOnly,
            InventorySystem inv,
            StoryManager story,
            TimeSystem time)
        {
            AltarDefinition altar = GetAltar(altarNumber);
            if (altar == null || inv == null || story == null || story.Progress == null)
                return new AltarDepositResult { Success = false, Message = "Altar inválido." };

            AltarSaveRecord rec = GetOrCreateRecord(story, altarNumber);
            rec.Discovered = true;

            if (rec.Completed)
                return new AltarDepositResult { Success = false, Message = "Este altar já foi completamente restaurado!" };

            // Altar 10 exige os 9 primeiros concluídos antes de ativar
            if (altarNumber == 10 && !AreFirstNineCompleted(story))
            {
                return new AltarDepositResult
                {
                    Success = false,
                    BlockedByPreviousAltars = true,
                    Message = "O Altar 10 só pode ser ativado após a conclusão dos nove altares anteriores."
                };
            }

            int totalDeposited = 0;
            int startIdx = specificOfferingIndex >= 0 ? specificOfferingIndex : 0;
            int endIdx = specificOfferingIndex >= 0 ? Math.Min(altar.Offerings.Count - 1, specificOfferingIndex) : altar.Offerings.Count - 1;

            for (int oi = startIdx; oi <= endIdx; oi++)
            {
                AltarOfferingDef req = altar.Offerings[oi];
                AltarOfferingProgress op = GetOrCreateOfferingProgress(rec, req.Key);
                int remaining = req.RequiredCount - op.DepositedCount;
                if (remaining <= 0) continue;

                if (req.MatchKind == OfferingMatchKind.UniqueItemsFromPool)
                {
                    for (int k = 0; k < req.AcceptedItemIds.Length && remaining > 0; k++)
                    {
                        string candidateId = req.AcceptedItemIds[k];
                        if (op.UniqueItemsDeposited.Contains(candidateId)) continue;
                        if (inv.GetItemCount(candidateId) > 0 && inv.RemoveItem(candidateId, 1))
                        {
                            op.UniqueItemsDeposited.Add(candidateId);
                            op.DepositedCount++;
                            remaining--;
                            totalDeposited++;
                            if (singleUnitOnly) break;
                        }
                    }
                }
                else
                {
                    for (int k = 0; k < req.AcceptedItemIds.Length && remaining > 0; k++)
                    {
                        string candidateId = req.AcceptedItemIds[k];
                        int avail = inv.GetItemCount(candidateId);
                        if (avail <= 0) continue;
                        int take = singleUnitOnly ? 1 : Math.Min(avail, remaining);
                        if (take > 0 && inv.RemoveItem(candidateId, take))
                        {
                            op.DepositedCount += take;
                            remaining -= take;
                            totalDeposited += take;
                            if (singleUnitOnly) break;
                        }
                    }
                }

                if (singleUnitOnly && totalDeposited > 0) break;
            }

            // Verifica se todas as oferendas deste altar foram preenchidas
            bool filled = IsAltarOfferingsFilled(altar, story);
            if (filled)
            {
                // Regra obrigatória do 1º ano para o Altar 10!
                if (altarNumber == 10 && !IsFirstYearCycleComplete(time))
                {
                    return new AltarDepositResult
                    {
                        Success = totalDeposited > 0,
                        DepositedAmount = totalDeposited,
                        AltarJustCompleted = false,
                        BlockedByYearCycle = true,
                        Message = YearCycleWaitMessage
                    };
                }

                rec.Completed = true;
                rec.RewardGranted = true;
                ApplyAltarReward(altar, inv, story);

                return new AltarDepositResult
                {
                    Success = true,
                    DepositedAmount = totalDeposited,
                    AltarJustCompleted = true,
                    Message = string.Format("ALTAR {0} RESTAURADO! Recompensa: {1}", altar.Number, altar.RewardTitle)
                };
            }

            if (totalDeposited > 0)
            {
                return new AltarDepositResult
                {
                    Success = true,
                    DepositedAmount = totalDeposited,
                    Message = string.Format("Oferenda entregue (+{0}) no {1}!", totalDeposited, altar.Name)
                };
            }

            return new AltarDepositResult
            {
                Success = false,
                Message = "Você não possui os itens exigidos para esta oferenda no inventário."
            };
        }

        private static void ApplyAltarReward(AltarDefinition altar, InventorySystem inv, StoryManager story)
        {
            StoryProgressData p = story.Progress;
            if (!string.IsNullOrEmpty(altar.RelicRewardItemId))
                inv.AddItem(altar.RelicRewardItemId, 1);

            switch (altar.Number)
            {
                case 1: p.Altar1FertileAreaUnlocked = true; break;
                case 2: p.BoatRestored = true; break;
                case 3: p.Altar3AncientForestUnlocked = true; break;
                case 4: p.MineEntranceUnblocked = true; p.Altar4DeepMineUnlocked = true; break;
                case 5: p.Altar5AncientForgeUnlocked = true; break;
                case 6: p.FarmProtectedByCaipora = true; break;
                case 7: p.Altar7LibraryUnlocked = true; break;
                case 8: p.Altar8MoonRealmUnlocked = true; break;
                case 9:
                    p.Altar9FourSeasonsUnlocked = true;
                    // Concede o Selo da Caipora quando o ciclo dos 9 altares se completa!
                    if (!p.CaiporaSealGranted)
                    {
                        p.CaiporaSealGranted = true;
                        inv.AddItem("selo_caipora", 1);
                    }
                    break;
                case 10:
                    p.PlaneP32Restored = true;
                    break;
            }
        }
    }
}
