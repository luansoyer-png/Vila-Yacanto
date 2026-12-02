using System;
using System.Collections.Generic;
using VilaYacanto.Crafting;
using VilaYacanto.Fishing;
using VilaYacanto.Inventory;
using VilaYacanto.Mining;
using VilaYacanto.Player;
using VilaYacanto.Skills;
using VilaYacanto.Story;

namespace VilaYacanto.Quests
{
    public enum QuestStatus
    {
        Locked = 0,
        Available = 1,
        InProgress = 2,
        RewardPending = 3,
        Completed = 4
    }

    public class QuestObjectiveDef
    {
        public string Id { get; set; }
        public string Label { get; set; }
        public int RequiredCount { get; set; }
        public Func<QuestEvalContext, int> ComputeProgress { get; set; }
    }

    public class QuestRewardItem
    {
        public string ItemId { get; set; }
        public int Quantity { get; set; }
    }

    public class QuestDefinition
    {
        public string Id { get; set; }
        public int Stage { get; set; }
        public string StageName { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string GiverNpc { get; set; }
        public string RelatedSkillName { get; set; }
        public SkillType? RelatedSkill { get; set; }
        public string UnlockRequirementText { get; set; }
        public List<string> PrerequisiteQuestIds { get; set; }
        public bool RequiresIaraMet { get; set; }
        public bool RequiresIaraTempleIntro { get; set; }
        public int MinPlayerLevel { get; set; }
        public string NextQuestId { get; set; }
        public int PlayerXpReward { get; set; }
        public int SkillXpReward { get; set; }
        public int GoldReward { get; set; }
        public List<QuestRewardItem> RewardItems { get; set; }
        public List<QuestObjectiveDef> Objectives { get; set; }

        public QuestDefinition()
        {
            PrerequisiteQuestIds = new List<string>();
            RewardItems = new List<QuestRewardItem>();
            Objectives = new List<QuestObjectiveDef>();
            MinPlayerLevel = 1;
        }
    }

    [Serializable]
    public class QuestRecordData
    {
        public string QuestId { get; set; }
        public int Status { get; set; } // QuestStatus
        public bool RewardClaimed { get; set; }
        public string CompletedDateLabel { get; set; }
    }

    [Serializable]
    public class QuestCounterEntry
    {
        public string Key { get; set; }
        public int Value { get; set; }
    }

    [Serializable]
    public class QuestSetEntry
    {
        public string Key { get; set; }
        public List<string> Values { get; set; }
    }

    [Serializable]
    public class QuestCampaignData
    {
        public List<QuestRecordData> Records { get; set; }
        public List<QuestCounterEntry> Counters { get; set; }
        public List<QuestSetEntry> UniqueSets { get; set; }
        public List<string> CompletedOrder { get; set; }

        public QuestCampaignData()
        {
            Records = new List<QuestRecordData>();
            Counters = new List<QuestCounterEntry>();
            UniqueSets = new List<QuestSetEntry>();
            CompletedOrder = new List<string>();
        }
    }

    public class QuestEvalContext
    {
        public QuestManager Quests;
        public PlayerController Player;
        public InventorySystem Inventory;
        public SkillSystem Skills;
        public StoryManager Story;
        public FishCatalog FishCatalog;
        public MiningSystem Mining;
        public ModularBuildingSystem Modular;
        public MasonryAndPlacementSystem Placed;
    }

    public class QuestManager
    {
        public List<QuestDefinition> Catalog { get; private set; }
        public QuestCampaignData Data { get; set; }

        private readonly Dictionary<string, int> _counterMap = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<string, HashSet<string>> _setMap = new Dictionary<string, HashSet<string>>(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<string, QuestRecordData> _recordMap = new Dictionary<string, QuestRecordData>(StringComparer.OrdinalIgnoreCase);

        public QuestManager()
        {
            Data = new QuestCampaignData();
            Catalog = new List<QuestDefinition>();
            BuildCampaignCatalog();
            ResetForNewGame();
        }

        public void ResetForNewGame()
        {
            Data = new QuestCampaignData();
            _counterMap.Clear();
            _setMap.Clear();
            _recordMap.Clear();
            AddToSet("regions_visited", "Fazenda");
            EnsureAllRecords();
        }

        public void ImportData(QuestCampaignData saved)
        {
            Data = saved ?? new QuestCampaignData();
            _counterMap.Clear();
            _setMap.Clear();
            _recordMap.Clear();

            if (Data.Counters != null)
            {
                for (int i = 0; i < Data.Counters.Count; i++)
                    if (!string.IsNullOrEmpty(Data.Counters[i].Key))
                        _counterMap[Data.Counters[i].Key] = Data.Counters[i].Value;
            }
            if (Data.UniqueSets != null)
            {
                for (int i = 0; i < Data.UniqueSets.Count; i++)
                {
                    if (!string.IsNullOrEmpty(Data.UniqueSets[i].Key))
                    {
                        HashSet<string> hs = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                        if (Data.UniqueSets[i].Values != null)
                            foreach (string v in Data.UniqueSets[i].Values)
                                if (!string.IsNullOrEmpty(v)) hs.Add(v);
                        _setMap[Data.UniqueSets[i].Key] = hs;
                    }
                }
            }
            if (Data.Records != null)
            {
                for (int i = 0; i < Data.Records.Count; i++)
                    if (!string.IsNullOrEmpty(Data.Records[i].QuestId))
                        _recordMap[Data.Records[i].QuestId] = Data.Records[i];
            }
            if (Data.CompletedOrder == null) Data.CompletedOrder = new List<string>();
            AddToSet("regions_visited", "Fazenda");
            EnsureAllRecords();
        }

        public QuestCampaignData ExportData()
        {
            QuestCampaignData outData = new QuestCampaignData();
            outData.CompletedOrder = Data != null && Data.CompletedOrder != null ? new List<string>(Data.CompletedOrder) : new List<string>();
            foreach (KeyValuePair<string, int> kv in _counterMap)
                outData.Counters.Add(new QuestCounterEntry { Key = kv.Key, Value = kv.Value });
            foreach (KeyValuePair<string, HashSet<string>> kv in _setMap)
                outData.UniqueSets.Add(new QuestSetEntry { Key = kv.Key, Values = new List<string>(kv.Value) });
            foreach (KeyValuePair<string, QuestRecordData> kv in _recordMap)
                outData.Records.Add(kv.Value);
            return outData;
        }

        private void EnsureAllRecords()
        {
            for (int i = 0; i < Catalog.Count; i++)
            {
                string id = Catalog[i].Id;
                if (!_recordMap.ContainsKey(id))
                {
                    _recordMap[id] = new QuestRecordData
                    {
                        QuestId = id,
                        Status = (int)(Catalog[i].PrerequisiteQuestIds.Count == 0 && !Catalog[i].RequiresIaraMet && !Catalog[i].RequiresIaraTempleIntro && Catalog[i].MinPlayerLevel <= 1 ? QuestStatus.Available : QuestStatus.Locked),
                        RewardClaimed = false,
                        CompletedDateLabel = ""
                    };
                }
            }
        }

        public QuestRecordData GetRecord(string questId)
        {
            QuestRecordData r;
            if (_recordMap.TryGetValue(questId, out r)) return r;
            r = new QuestRecordData { QuestId = questId, Status = (int)QuestStatus.Locked };
            _recordMap[questId] = r;
            return r;
        }

        public QuestStatus GetStatus(string questId)
        {
            return (QuestStatus)GetRecord(questId).Status;
        }

        public QuestDefinition GetDef(string questId)
        {
            for (int i = 0; i < Catalog.Count; i++)
                if (string.Equals(Catalog[i].Id, questId, StringComparison.OrdinalIgnoreCase))
                    return Catalog[i];
            return null;
        }

        public int GetCounter(string key)
        {
            int v;
            return _counterMap.TryGetValue(key, out v) ? v : 0;
        }

        public void IncrementCounter(string key, int delta = 1)
        {
            if (string.IsNullOrEmpty(key) || delta <= 0) return;
            _counterMap[key] = GetCounter(key) + delta;
        }

        public bool AddToSet(string setKey, string value)
        {
            if (string.IsNullOrEmpty(setKey) || string.IsNullOrEmpty(value)) return false;
            HashSet<string> hs;
            if (!_setMap.TryGetValue(setKey, out hs))
            {
                hs = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                _setMap[setKey] = hs;
            }
            return hs.Add(value);
        }

        public bool HasInSet(string setKey, string value)
        {
            HashSet<string> hs;
            return _setMap.TryGetValue(setKey, out hs) && hs.Contains(value);
        }

        public int GetSetCount(string setKey)
        {
            HashSet<string> hs;
            return _setMap.TryGetValue(setKey, out hs) ? hs.Count : 0;
        }

        // =====================================================================
        // REAL GAMEPLAY EVENT RECORDERS (no menu-open shortcuts, anti-duplicate!)
        // =====================================================================
        public void RecordNpcTalked(string npcId)
        {
            if (string.IsNullOrEmpty(npcId)) return;
            AddToSet("npcs_talked", npcId);
        }

        public bool RecordRegionVisited(string biome, out string regionTitle, out string regionDescription)
        {
            regionTitle = "";
            regionDescription = "";
            if (string.IsNullOrEmpty(biome)) return false;
            string root = biome.StartsWith("Casa_", StringComparison.OrdinalIgnoreCase) ? "Vila" : (biome == "Casa" ? "Fazenda" : biome);
            bool newlyDiscovered = AddToSet("regions_visited", root);
            if (newlyDiscovered)
            {
                GetRegionInfo(root, out regionTitle, out regionDescription);
            }
            return newlyDiscovered;
        }

        public static void GetRegionInfo(string rootBiome, out string title, out string desc)
        {
            switch (rootBiome)
            {
                case "Fazenda":
                    title = "Fazenda Recanto do Vale";
                    desc = "Terras férteis cercadas por ipês, córrego cristalino e os destroços do avião P-32.";
                    break;
                case "Vila":
                    title = "Cidade de Vila Yacanto";
                    desc = "Coração da comunidade: praça central, armazém, forja e as casas modulares dos moradores.";
                    break;
                case "Floresta":
                    title = "Floresta Amazônica Densa";
                    desc = "Mata fechada rica em madeiras nobres, cipós, fibras naturais e fauna silvestre.";
                    break;
                case "Montanha":
                    title = "Serras de Yacanto";
                    desc = "Trilhas rochosas nas alturas com córrego serrano, minérios expostos e acesso à Mina.";
                    break;
                case "Praia":
                    title = "Praia & Píer de Yacanto";
                    desc = "Orla costeira de areias douradas, coqueiros, conchas e peixes de água salgada.";
                    break;
                case "Mina":
                    title = "Mina Subterrânea de Yacanto";
                    desc = "Galerias subterrâneas com veios de Cobre, Ferro e Ouro em andares cada vez mais profundos.";
                    break;
                default:
                    title = rootBiome;
                    desc = "Nova região descoberta nos arredores de Vila Yacanto.";
                    break;
            }
        }

        public void RecordClueFound(string clueId)
        {
            if (!string.IsNullOrEmpty(clueId)) AddToSet("clues_found", clueId);
        }

        public void RecordItemCrafted(string itemId, int qty = 1)
        {
            if (string.IsNullOrEmpty(itemId) || qty <= 0) return;
            IncrementCounter("craft_total", qty);
            IncrementCounter("craft_" + itemId, qty);
            AddToSet("crafted_unique", itemId);

            if (itemId == "item_caixa" || itemId == "item_barril" || itemId == "item_cesto")
                IncrementCounter("craft_storage_props", qty);
            if (itemId == "item_cerca" || itemId == "mod_cerca_madeira" || itemId == "item_portao")
                IncrementCounter("craft_fences", qty);
            if (itemId == "item_bau" || itemId == "item_bau_madeira")
                IncrementCounter("craft_chests", qty);
            if (itemId == "station_carpintaria" || itemId == "item_bancada_crafting" || itemId == "item_bancada_trabalho" || itemId == "item_bancada_artesanato")
                IncrementCounter("craft_workbenches", qty);
            if (itemId == "item_flecha" || itemId == "bolsa_couro" || itemId == "tool_arco_reforcado")
                IncrementCounter("craft_hunting_items", qty);
            if (itemId == "assado_amazonico" || itemId == "omelete_caipira" || itemId == "carne_assada")
                IncrementCounter("craft_cooked_food", qty);
            if (itemId.StartsWith("mod_", StringComparison.OrdinalIgnoreCase))
                IncrementCounter("craft_modular_pieces", qty);
            if (itemId == "item_cama" || itemId == "item_cama_rural" || itemId == "item_mesa" || itemId == "item_mesa_madeira"
                || itemId == "item_cadeira" || itemId == "item_cadeira_madeira" || itemId == "item_banco" || itemId == "item_banco_madeira"
                || itemId == "item_armario_madeira" || itemId == "item_estante_livros" || itemId == "item_sofa_couro")
                IncrementCounter("craft_furniture", qty);
            if (itemId == "item_galinheiro" || itemId == "item_abrigo_animais")
                IncrementCounter("craft_animal_shelter", qty);
        }

        public void RecordObjectPlaced(string itemId)
        {
            if (string.IsNullOrEmpty(itemId)) return;
            IncrementCounter("placed_total", 1);
            IncrementCounter("placed_" + itemId, 1);

            if (itemId == "item_fogueira") IncrementCounter("placed_campfire", 1);
            if (itemId == "item_bau" || itemId == "item_bau_madeira") IncrementCounter("placed_chest", 1);
            if (itemId == "item_caixa" || itemId == "item_barril") IncrementCounter("placed_storage_props", 1);
            if (itemId == "item_cerca" || itemId == "mod_cerca_madeira" || itemId == "item_portao") IncrementCounter("placed_fences", 1);
            if (itemId == "item_cama" || itemId == "item_cama_rural") IncrementCounter("placed_bed", 1);
            if (itemId == "item_mesa" || itemId == "item_mesa_madeira" || itemId == "item_mesa_pequena") IncrementCounter("placed_table", 1);
            if (itemId == "item_tocha" || itemId == "item_luminaria" || itemId == "item_poste") IncrementCounter("placed_light", 1);
            if (itemId == "item_galinheiro" || itemId == "item_abrigo_animais") IncrementCounter("placed_animal_shelter", 1);
            if (itemId.StartsWith("station_", StringComparison.OrdinalIgnoreCase) || itemId.StartsWith("item_bancada", StringComparison.OrdinalIgnoreCase))
                IncrementCounter("placed_stations", 1);
        }

        public void RecordModularPiecePlaced(string pieceId)
        {
            if (string.IsNullOrEmpty(pieceId)) return;
            IncrementCounter("modular_placed_total", 1);
            string low = pieceId.ToLowerInvariant();
            if (low.Contains("piso") || low.Contains("fundacao")) IncrementCounter("modular_placed_floor", 1);
            else if (low.Contains("porta")) IncrementCounter("modular_placed_door", 1);
            else if (low.Contains("janela")) IncrementCounter("modular_placed_window", 1);
            else if (low.Contains("parede")) IncrementCounter("modular_placed_wall", 1);
            else if (low.Contains("telhado")) IncrementCounter("modular_placed_roof", 1);
        }

        public void RecordCampfireAction(string action)
        {
            if (action == "lit") IncrementCounter("campfire_lit", 1);
            else if (action == "cooked") IncrementCounter("campfire_cooked", 1);
            else if (action == "collected") IncrementCounter("campfire_collected", 1);
        }

        public void RecordFoodConsumed(string itemId)
        {
            IncrementCounter("food_consumed_total", 1);
            if (!string.IsNullOrEmpty(itemId)) IncrementCounter("food_consumed_" + itemId, 1);
        }

        public void RecordCanteenAction(string action)
        {
            if (action == "water_found") IncrementCounter("canteen_water_found", 1);
            else if (action == "filled") { IncrementCounter("canteen_water_found", 1); IncrementCounter("canteen_filled", 1); }
            else if (action == "drunk") IncrementCounter("canteen_drunk", 1);
        }

        public void RecordContainerAction(string action)
        {
            if (action == "opened") IncrementCounter("chest_opened", 1);
            else if (action == "deposited") IncrementCounter("chest_deposited", 1);
            else if (action == "withdrawn") IncrementCounter("chest_withdrawn", 1);
        }

        public void RecordAnimalHunted(string species, bool killed)
        {
            if (killed)
            {
                IncrementCounter("animals_hunted", 1);
                if (!string.IsNullOrEmpty(species)) AddToSet("hunted_species", species);
            }
        }

        public void RecordHuntingLootCollected(string itemId, int qty = 1)
        {
            if (string.IsNullOrEmpty(itemId) || qty <= 0) return;
            IncrementCounter("hunting_loot_total", qty);
            if (itemId == "carne") IncrementCounter("collected_meat", qty);
            if (itemId == "pena" || itemId == "osso" || itemId == "pele") IncrementCounter("collected_hunt_materials", qty);
        }

        public void RecordFishCaught(string fishId, string biome)
        {
            IncrementCounter("fish_caught_total", 1);
            if (!string.IsNullOrEmpty(fishId)) AddToSet("fish_species_caught", fishId);
            if (!string.IsNullOrEmpty(biome))
            {
                if (string.Equals(biome, "Praia", StringComparison.OrdinalIgnoreCase))
                    AddToSet("fish_habitats", "AguaSalgada");
                else
                    AddToSet("fish_habitats", "AguaDoce");
            }
        }

        public void RecordFarmingAction(string action, string itemId = "")
        {
            if (action == "tilled") IncrementCounter("farm_tilled", 1);
            else if (action == "planted") IncrementCounter("farm_planted", 1);
            else if (action == "watered") IncrementCounter("farm_watered", 1);
            else if (action == "harvested")
            {
                IncrementCounter("farm_harvested", 1);
                if (!string.IsNullOrEmpty(itemId)) AddToSet("crops_harvested_unique", itemId);
            }
            else if (action == "fruit")
            {
                IncrementCounter("fruits_harvested", 1);
                if (!string.IsNullOrEmpty(itemId)) AddToSet("fruits_unique", itemId);
            }
        }

        public void RecordAnimalCareAction(string action, string species = "")
        {
            if (action == "cared")
            {
                IncrementCounter("animals_cared", 1);
                if (!string.IsNullOrEmpty(species)) AddToSet("animal_species_cared", species);
            }
            else if (action == "egg")
            {
                IncrementCounter("eggs_collected", 1);
            }
        }

        public void RecordResourceCollected(string itemId, int qty = 1)
        {
            if (string.IsNullOrEmpty(itemId) || qty <= 0) return;
            IncrementCounter("resources_collected_total", qty);
            IncrementCounter("collected_" + itemId, qty);
            if (itemId == "argila" || itemId == "barro" || itemId == "areia" || itemId == "pedra")
                IncrementCounter("collected_masonry_raw", qty);
            if (itemId == "minerio_cobre" || itemId == "minerio_ferro" || itemId == "minerio_ouro")
                IncrementCounter("collected_ores", qty);
            if (itemId.StartsWith("madeira_", StringComparison.OrdinalIgnoreCase))
                AddToSet("tree_species_chopped", itemId);
            if (itemId == "fibra" || itemId == "cipo" || itemId == "palha" || itemId == "concha" || itemId == "manga" || itemId == "jabuticaba" || itemId == "coco")
                IncrementCounter("foraging_collected", qty);
        }

        public void RecordMineFloor(int floor)
        {
            if (floor > GetCounter("mine_max_floor"))
                _counterMap["mine_max_floor"] = floor;
        }

        public void RecordForgeUpgrade()
        {
            IncrementCounter("forge_upgrades", 1);
        }

        // =====================================================================
        // EVALUATION ENGINE (Auto-updates status, unlocks next, awards XP/Items)
        // =====================================================================
        public List<string> EvaluateAll(QuestEvalContext ctx, string currentDateLabel)
        {
            List<string> notifications = new List<string>();
            if (ctx == null) return notifications;
            ctx.Quests = this;

            // Sync persistent facts from existing systems so loaded saves reflect true progress
            if (ctx.Story != null && ctx.Story.Progress != null)
            {
                if (ctx.Story.Progress.TalkedNpcIds != null)
                    foreach (string nid in ctx.Story.Progress.TalkedNpcIds) AddToSet("npcs_talked", nid);
                if (ctx.Story.Progress.DiscoveredBiomes != null)
                    foreach (string b in ctx.Story.Progress.DiscoveredBiomes) AddToSet("regions_visited", b);
                if (ctx.Story.Progress.CluesFound != null)
                    foreach (string cl in ctx.Story.Progress.CluesFound) AddToSet("clues_found", cl);
            }

            // Run up to 2 passes so newly unlocked quests immediately reflect current progress
            for (int pass = 0; pass < 2; pass++)
            {
                for (int i = 0; i < Catalog.Count; i++)
                {
                    QuestDefinition q = Catalog[i];
                    QuestRecordData rec = GetRecord(q.Id);
                    QuestStatus st = (QuestStatus)rec.Status;

                    if (st == QuestStatus.Completed) continue;

                    // Check prerequisites for Locked quests
                    if (st == QuestStatus.Locked)
                    {
                        bool prereqsOk = true;
                        for (int p = 0; p < q.PrerequisiteQuestIds.Count; p++)
                        {
                            QuestStatus ps = GetStatus(q.PrerequisiteQuestIds[p]);
                            if (ps != QuestStatus.Completed && ps != QuestStatus.RewardPending)
                            {
                                prereqsOk = false;
                                break;
                            }
                        }
                        if (q.RequiresIaraMet && (ctx.Story == null || ctx.Story.Progress == null || !ctx.Story.Progress.IaraMet))
                            prereqsOk = false;
                        if (q.RequiresIaraTempleIntro && (ctx.Story == null || ctx.Story.Progress == null || !ctx.Story.Progress.IaraTempleIntroCompleted))
                            prereqsOk = false;
                        int pLvl = ctx.Player != null ? Math.Max(1, ctx.Player.PlayerLevel) : 1;
                        if (prereqsOk && pLvl >= q.MinPlayerLevel)
                        {
                            rec.Status = (int)QuestStatus.Available;
                            st = QuestStatus.Available;
                        }
                        else
                        {
                            continue;
                        }
                    }

                    // If already RewardPending, try auto-claiming if space opened, otherwise keep RewardPending
                    if (st == QuestStatus.RewardPending)
                        continue;

                    // Evaluate all objectives
                    bool anyProgress = false;
                    bool allDone = true;
                    for (int o = 0; o < q.Objectives.Count; o++)
                    {
                        int cur = Math.Min(q.Objectives[o].RequiredCount, Math.Max(0, q.Objectives[o].ComputeProgress(ctx)));
                        if (cur > 0) anyProgress = true;
                        if (cur < q.Objectives[o].RequiredCount) allDone = false;
                    }

                    if (allDone)
                    {
                        rec.CompletedDateLabel = currentDateLabel ?? "";
                        string rewardNote;
                        bool itemsAllDelivered = TryDeliverQuestRewards(q, ctx, out rewardNote);
                        if (itemsAllDelivered)
                        {
                            rec.Status = (int)QuestStatus.Completed;
                            rec.RewardClaimed = true;
                            if (!Data.CompletedOrder.Contains(q.Id)) Data.CompletedOrder.Add(q.Id);
                            notifications.Add(string.Format("MISSÃO CONCLUÍDA: {0}! ({1})", q.Title, rewardNote));
                        }
                        else
                        {
                            rec.Status = (int)QuestStatus.RewardPending;
                            rec.RewardClaimed = false;
                            notifications.Add(string.Format("MISSÃO CONCLUÍDA (Recompensa Pendente): {0}! Libere espaço na mochila e resgate na aba Missões.", q.Title));
                        }
                    }
                    else if (anyProgress && st == QuestStatus.Available)
                    {
                        rec.Status = (int)QuestStatus.InProgress;
                    }
                }
            }
            return notifications;
        }

        private bool TryDeliverQuestRewards(QuestDefinition q, QuestEvalContext ctx, out string rewardSummary)
        {
            List<string> parts = new List<string>();

            // 1. Always deliver XP & Gold immediately (never blocked by full backpack)
            if (q.PlayerXpReward > 0 && ctx.Player != null)
            {
                int newLvl; string lvlBanner;
                ctx.Player.GainPlayerXP(q.PlayerXpReward, out newLvl, out lvlBanner);
                parts.Add("+" + q.PlayerXpReward + " XP Jogador");
            }
            if (q.SkillXpReward > 0 && q.RelatedSkill.HasValue && ctx.Skills != null)
            {
                int nl;
                ctx.Skills.GainXP(q.RelatedSkill.Value, q.SkillXpReward, "Missão: " + q.Title, out nl, 0);
                parts.Add("+" + q.SkillXpReward + " XP " + SkillSystem.GetDisplayName(q.RelatedSkill.Value));
            }
            if (q.GoldReward > 0 && ctx.Player != null)
            {
                ctx.Player.Gold += q.GoldReward;
                parts.Add("+" + q.GoldReward + " Ouro");
            }

            // 2. Check if all reward items fit in backpack
            bool allItemsFit = true;
            if (q.RewardItems != null && q.RewardItems.Count > 0 && ctx.Inventory != null)
            {
                for (int i = 0; i < q.RewardItems.Count; i++)
                {
                    if (!ctx.Inventory.CanFitItem(q.RewardItems[i].ItemId, q.RewardItems[i].Quantity))
                    {
                        allItemsFit = false;
                        break;
                    }
                }
                if (allItemsFit)
                {
                    for (int i = 0; i < q.RewardItems.Count; i++)
                    {
                        QuestRewardItem ri = q.RewardItems[i];
                        ctx.Inventory.AddItem(ri.ItemId, ri.Quantity);
                        if (ctx.Story != null) ctx.Story.RecordItemDiscovery(ri.ItemId);
                        ItemDefinition def = ctx.Inventory.GetItemDef(ri.ItemId);
                        parts.Add(string.Format("{0}x {1}", ri.Quantity, def != null ? def.Name : ri.ItemId));
                    }
                }
            }

            rewardSummary = parts.Count > 0 ? string.Join(" • ", parts.ToArray()) : "Progresso da Campanha";
            return allItemsFit;
        }

        public bool ClaimPendingQuestReward(string questId, InventorySystem inv, StoryManager story, out string message)
        {
            message = "";
            QuestDefinition q = GetDef(questId);
            if (q == null || inv == null) return false;
            QuestRecordData rec = GetRecord(questId);
            if ((QuestStatus)rec.Status != QuestStatus.RewardPending) return false;

            for (int i = 0; i < q.RewardItems.Count; i++)
            {
                if (!inv.CanFitItem(q.RewardItems[i].ItemId, q.RewardItems[i].Quantity))
                {
                    message = "Mochila cheia (20/20 espaços)! Libere espaço para resgatar os itens da missão.";
                    return false;
                }
            }

            List<string> itemNames = new List<string>();
            for (int i = 0; i < q.RewardItems.Count; i++)
            {
                QuestRewardItem ri = q.RewardItems[i];
                inv.AddItem(ri.ItemId, ri.Quantity);
                if (story != null) story.RecordItemDiscovery(ri.ItemId);
                ItemDefinition def = inv.GetItemDef(ri.ItemId);
                itemNames.Add(string.Format("{0}x {1}", ri.Quantity, def != null ? def.Name : ri.ItemId));
            }
            rec.Status = (int)QuestStatus.Completed;
            rec.RewardClaimed = true;
            if (!Data.CompletedOrder.Contains(q.Id)) Data.CompletedOrder.Add(q.Id);
            message = "Recompensa resgatada: " + string.Join(", ", itemNames.ToArray()) + "!";
            return true;
        }

        public static string GetStatusLabel(QuestStatus st)
        {
            switch (st)
            {
                case QuestStatus.Locked: return "BLOQUEADA";
                case QuestStatus.Available: return "DISPONÍVEL";
                case QuestStatus.InProgress: return "EM ANDAMENTO";
                case QuestStatus.RewardPending: return "RECOMPENSA PENDENTE";
                case QuestStatus.Completed: return "CONCLUÍDA";
                default: return "DISPONÍVEL";
            }
        }

        public float ComputeQuestProgress01(QuestDefinition q, QuestEvalContext ctx)
        {
            if (q == null || q.Objectives.Count == 0) return 0f;
            QuestStatus st = GetStatus(q.Id);
            if (st == QuestStatus.Completed || st == QuestStatus.RewardPending) return 1f;
            float sum = 0f;
            for (int i = 0; i < q.Objectives.Count; i++)
            {
                int req = Math.Max(1, q.Objectives[i].RequiredCount);
                int cur = Math.Min(req, Math.Max(0, q.Objectives[i].ComputeProgress(ctx)));
                sum += cur / (float)req;
            }
            return sum / q.Objectives.Count;
        }

        // =====================================================================
        // FULL 31-MISSION CAMPAIGN CATALOG (6 STAGES -> MAX LEVEL 30)
        // =====================================================================
        private void BuildCampaignCatalog()
        {
            Catalog.Clear();

            // -----------------------------------------------------------------
            // ETAPA 1 — INTRODUÇÃO & COMUNIDADE
            // -----------------------------------------------------------------
            Catalog.Add(new QuestDefinition
            {
                Id = "Q01_Moradores",
                Stage = 1,
                StageName = "Etapa 1 — Comunidade",
                Title = "1. Conhecendo os Moradores",
                Description = "Após o acidente do voo P-32, apresente-se aos 11 habitantes de Vila Yacanto. Cada morador tem uma história única e os especialistas da vila entregarão seus primeiros equipamentos!",
                GiverNpc = "Antônio & Dom Ramiro",
                RelatedSkillName = "Comunidade",
                UnlockRequirementText = "Disponível ao iniciar nova partida",
                NextQuestId = "Q02_Regioes",
                PlayerXpReward = 220,
                GoldReward = 150,
                RewardItems = new List<QuestRewardItem> { new QuestRewardItem { ItemId = "semente_nabo", Quantity = 5 } },
                Objectives = new List<QuestObjectiveDef>
                {
                    Obj("talk_antonio", "Conversar com Antônio (Guia & Caça — entrega Arco + 20 Flechas)", 1, c => c.Quests.HasInSet("npcs_talked", "NPC_11_Antonio") ? 1 : 0),
                    Obj("talk_ferreiro", "Conversar com o Ferreiro Bastião (entrega Picareta)", 1, c => c.Quests.HasInSet("npcs_talked", "NPC_01_Ferreiro") ? 1 : 0),
                    Obj("talk_agricultora", "Conversar com a Agricultora Clara (entrega Enxada e Regador)", 1, c => c.Quests.HasInSet("npcs_talked", "NPC_06_Agricultora") ? 1 : 0),
                    Obj("talk_carpinteiro", "Conversar com o Carpinteiro Seu Bento (entrega Machado)", 1, c => c.Quests.HasInSet("npcs_talked", "NPC_07_Carpinteiro") ? 1 : 0),
                    Obj("talk_pescador", "Conversar com o Pescador Velho Mateus (entrega Vara de Pesca)", 1, c => c.Quests.HasInSet("npcs_talked", "NPC_04_Pescador") ? 1 : 0),
                    Obj("talk_prefeito", "Conversar com o Prefeito Dom Ramiro", 1, c => c.Quests.HasInSet("npcs_talked", "NPC_02_Prefeito") ? 1 : 0),
                    Obj("talk_others", "Conversar com os demais 5 habitantes (Helena, Gael, Dona Rosa, Tiago, Zé Viajante)", 5, c =>
                    {
                        string[] others = { "NPC_03_Vendedora", "NPC_05_Mineiro", "NPC_08_Cozinheira", "NPC_09_Artesao", "NPC_10_Comerciante" };
                        int cnt = 0;
                        for (int i = 0; i < others.Length; i++) if (c.Quests.HasInSet("npcs_talked", others[i])) cnt++;
                        return cnt;
                    })
                }
            });

            Catalog.Add(new QuestDefinition
            {
                Id = "Q02_Regioes",
                Stage = 1,
                StageName = "Etapa 1 — Comunidade",
                Title = "2. Conhecendo a Região",
                Description = "Explore fisicamente todas as regiões ao redor de Vila Yacanto: Fazenda, Vila, Floresta, Montanha, Praia e a Mina Subterrânea. Abrir o mapa não conta — caminhe por cada ambiente!",
                GiverNpc = "Zé Viajante & Dom Ramiro",
                RelatedSkillName = "Coleta",
                RelatedSkill = SkillType.Coleta,
                UnlockRequirementText = "Disponível desde o início",
                NextQuestId = "Q03_Fogueira",
                PlayerXpReward = 260,
                SkillXpReward = 80,
                GoldReward = 200,
                Objectives = new List<QuestObjectiveDef>
                {
                    Obj("reg_fazenda", "Visitar a Fazenda Recanto do Vale", 1, c => c.Quests.HasInSet("regions_visited", "Fazenda") ? 1 : 0),
                    Obj("reg_vila", "Visitar a Cidade de Vila Yacanto", 1, c => c.Quests.HasInSet("regions_visited", "Vila") ? 1 : 0),
                    Obj("reg_floresta", "Explorar a Floresta Amazônica Densa", 1, c => c.Quests.HasInSet("regions_visited", "Floresta") ? 1 : 0),
                    Obj("reg_montanha", "Subir às Serras de Yacanto (Montanha)", 1, c => c.Quests.HasInSet("regions_visited", "Montanha") ? 1 : 0),
                    Obj("reg_praia", "Visitar a Praia & Píer de Yacanto", 1, c => c.Quests.HasInSet("regions_visited", "Praia") ? 1 : 0),
                    Obj("reg_mina", "Entrar na Mina Subterrânea de Yacanto", 1, c => c.Quests.HasInSet("regions_visited", "Mina") ? 1 : 0)
                }
            });

            Catalog.Add(new QuestDefinition
            {
                Id = "Q02B_Destrocos",
                Stage = 1,
                StageName = "Etapa 1 — Comunidade",
                Title = "2B. O Mistério do Avião P-32",
                Description = "Investigue os destroços do avião P-32 no noroeste da Fazenda (fuselagem, asa quebrada e mala queimada) apertando [E] para buscar pistas sobre sua chegada ao vale.",
                GiverNpc = "Antônio",
                RelatedSkillName = "História",
                UnlockRequirementText = "Disponível desde o início",
                NextQuestId = "Q03_Fogueira",
                PlayerXpReward = 200,
                GoldReward = 150,
                Objectives = new List<QuestObjectiveDef>
                {
                    Obj("clues_3", "Investigar as 3 pistas nos destroços do avião P-32", 3, c => c.Quests.GetSetCount("clues_found"))
                }
            });

            // -----------------------------------------------------------------
            // ETAPA 2 — APRENDENDO A SOBREVIVER
            // -----------------------------------------------------------------
            Catalog.Add(new QuestDefinition
            {
                Id = "Q03_Fogueira",
                Stage = 2,
                StageName = "Etapa 2 — Sobrevivência",
                Title = "3. Um Lugar para Passar a Noite",
                Description = "A noite amazônica é escura e fria. Fabrique uma Fogueira de Acampamento, posicione-a no chão e interaja com ela para verificar sua luz e calor.",
                GiverNpc = "Antônio",
                RelatedSkillName = "Artesanato",
                RelatedSkill = SkillType.Artesanato,
                UnlockRequirementText = "Conversar com Antônio e iniciar a jornada",
                NextQuestId = "Q04_Alimento",
                PlayerXpReward = 180,
                SkillXpReward = 60,
                GoldReward = 80,
                RewardItems = new List<QuestRewardItem> { new QuestRewardItem { ItemId = "madeira", Quantity = 10 } },
                Objectives = new List<QuestObjectiveDef>
                {
                    Obj("craft_campfire", "Fabricar uma Fogueira de Acampamento", 1, c => c.Quests.GetCounter("craft_item_fogueira")),
                    Obj("place_campfire", "Colocar a fogueira no mundo", 1, c => c.Quests.GetCounter("placed_campfire")),
                    Obj("use_campfire", "Acender / verificar o funcionamento da fogueira ([E])", 1, c => c.Quests.GetCounter("campfire_lit") + c.Quests.GetCounter("campfire_cooked"))
                }
            });

            Catalog.Add(new QuestDefinition
            {
                Id = "Q04_Alimento",
                Stage = 2,
                StageName = "Etapa 2 — Sobrevivência",
                Title = "4. Conseguindo Alimento",
                Description = "Use o Arco Simples entregue por Antônio para caçar um animal silvestre, recolha os recursos deixados no chão e guarde a Carne de Caça na mochila.",
                GiverNpc = "Antônio",
                RelatedSkillName = "Caça",
                RelatedSkill = SkillType.Caca,
                UnlockRequirementText = "Concluir Missão 3 — Um Lugar para Passar a Noite",
                PrerequisiteQuestIds = new List<string> { "Q03_Fogueira" },
                NextQuestId = "Q05_Rio",
                PlayerXpReward = 200,
                SkillXpReward = 80,
                GoldReward = 100,
                RewardItems = new List<QuestRewardItem> { new QuestRewardItem { ItemId = "item_flecha", Quantity = 10 } },
                Objectives = new List<QuestObjectiveDef>
                {
                    Obj("hunt_1", "Caçar 1 animal utilizando o arco", 1, c => c.Quests.GetCounter("animals_hunted")),
                    Obj("loot_hunt", "Recuperar recursos deixados pelo animal", 1, c => c.Quests.GetCounter("hunting_loot_total")),
                    Obj("have_meat", "Armazenar Carne de Caça na mochila", 1, c => Math.Max(c.Quests.GetCounter("collected_meat"), c.Inventory != null ? c.Inventory.GetItemCount("carne") : 0))
                }
            });

            Catalog.Add(new QuestDefinition
            {
                Id = "Q05_Rio",
                Stage = 2,
                StageName = "Etapa 2 — Sobrevivência",
                Title = "5. Os Frutos do Rio",
                Description = "Com a Vara de Pesca do Velho Mateus, aproxime-se do córrego da fazenda, do rio da vila ou da praia, pesque ao menos um peixe e guarde-o na mochila.",
                GiverNpc = "Velho Mateus",
                RelatedSkillName = "Pesca",
                RelatedSkill = SkillType.Pesca,
                UnlockRequirementText = "Concluir Missão 3 — Um Lugar para Passar a Noite",
                PrerequisiteQuestIds = new List<string> { "Q03_Fogueira" },
                NextQuestId = "Q06_Refeicao",
                PlayerXpReward = 200,
                SkillXpReward = 80,
                GoldReward = 100,
                RewardItems = new List<QuestRewardItem> { new QuestRewardItem { ItemId = "isca_natural", Quantity = 5 } },
                Objectives = new List<QuestObjectiveDef>
                {
                    Obj("catch_fish_1", "Pescar pelo menos 1 peixe usando a Vara de Pesca", 1, c => Math.Max(c.Quests.GetCounter("fish_caught_total"), c.FishCatalog != null ? c.FishCatalog.GetDiscoveredCount() : 0))
                }
            });

            Catalog.Add(new QuestDefinition
            {
                Id = "Q06_Refeicao",
                Stage = 2,
                StageName = "Etapa 2 — Sobrevivência",
                Title = "6. Preparando a Primeira Refeição",
                Description = "Aproxime-se de uma fogueira com carne ou peixe, coloque para assar, aguarde ficar pronto, retire o alimento assado e consuma para restaurar fome e energia.",
                GiverNpc = "Dona Rosa",
                RelatedSkillName = "Artesanato",
                RelatedSkill = SkillType.Artesanato,
                UnlockRequirementText = "Concluir Missão 4 ou Missão 5",
                PrerequisiteQuestIds = new List<string> { "Q04_Alimento" },
                NextQuestId = "Q07_Agua",
                PlayerXpReward = 220,
                SkillXpReward = 70,
                GoldReward = 120,
                Objectives = new List<QuestObjectiveDef>
                {
                    Obj("cook_food", "Colocar carne ou peixe para assar na fogueira", 1, c => c.Quests.GetCounter("campfire_cooked")),
                    Obj("collect_cooked", "Retirar o alimento assado da fogueira", 1, c => c.Quests.GetCounter("campfire_collected")),
                    Obj("eat_food", "Consumir alimento para recuperar fome/energia", 1, c => c.Quests.GetCounter("food_consumed_total"))
                }
            });

            Catalog.Add(new QuestDefinition
            {
                Id = "Q07_Agua",
                Stage = 2,
                StageName = "Etapa 2 — Sobrevivência",
                Title = "7. Água para Continuar",
                Description = "A hidratação é vital na floresta! Fabrique um Cantil de Couro, aproxime-se de um rio ou córrego para enchê-lo e beba água para recuperar sua sede.",
                GiverNpc = "Antônio",
                RelatedSkillName = "Coleta",
                RelatedSkill = SkillType.Coleta,
                UnlockRequirementText = "Concluir Missão 3 — Um Lugar para Passar a Noite",
                PrerequisiteQuestIds = new List<string> { "Q03_Fogueira" },
                NextQuestId = "Q08_Organizacao",
                PlayerXpReward = 220,
                SkillXpReward = 70,
                GoldReward = 120,
                Objectives = new List<QuestObjectiveDef>
                {
                    Obj("craft_canteen", "Fabricar um Cantil de Couro", 1, c => Math.Max(c.Quests.GetCounter("craft_item_cantil_couro"), c.Inventory != null ? c.Inventory.GetItemCount("item_cantil_couro") : 0)),
                    Obj("fill_canteen", "Encontrar água doce e encher o Cantil de Couro", 1, c => c.Quests.GetCounter("canteen_filled")),
                    Obj("drink_canteen", "Beber água do cantil para recuperar a sede", 1, c => c.Quests.GetCounter("canteen_drunk"))
                }
            });

            Catalog.Add(new QuestDefinition
            {
                Id = "Q08_Organizacao",
                Stage = 2,
                StageName = "Etapa 2 — Sobrevivência",
                Title = "8. Organizando os Recursos",
                Description = "Mesmo com uma mochila de 20 espaços, você precisará de armazenamento! Fabrique um Baú, coloque-o no mundo, abra-o, guarde um item e retire um item.",
                GiverNpc = "Seu Bento",
                RelatedSkillName = "Carpintaria",
                RelatedSkill = SkillType.Carpintaria,
                UnlockRequirementText = "Concluir Missão 3 — Um Lugar para Passar a Noite",
                PrerequisiteQuestIds = new List<string> { "Q03_Fogueira" },
                NextQuestId = "Q09_ArmazenamentoCercas",
                PlayerXpReward = 240,
                SkillXpReward = 80,
                GoldReward = 150,
                Objectives = new List<QuestObjectiveDef>
                {
                    Obj("craft_chest", "Fabricar um Baú de Madeira", 1, c => c.Quests.GetCounter("craft_chests")),
                    Obj("place_chest", "Colocar o baú no mundo", 1, c => c.Quests.GetCounter("placed_chest")),
                    Obj("open_chest", "Abrir o baú ([E])", 1, c => c.Quests.GetCounter("chest_opened")),
                    Obj("store_chest", "Guardar ao menos 1 item no baú", 1, c => c.Quests.GetCounter("chest_deposited")),
                    Obj("withdraw_chest", "Retirar ao menos 1 item do baú", 1, c => c.Quests.GetCounter("chest_withdrawn"))
                }
            });

            // -----------------------------------------------------------------
            // ETAPA 3 — CONSTRUÇÃO, ALVENARIA E PRODUÇÃO
            // -----------------------------------------------------------------
            Catalog.Add(new QuestDefinition
            {
                Id = "Q09_ArmazenamentoCercas",
                Stage = 3,
                StageName = "Etapa 3 — Construção",
                Title = "9. Organizando o Terreno",
                Description = "Prepare sua propriedade fabricando caixas ou barris de armazenamento e cercas para delimitar seu espaço, e posicione-os no mundo.",
                GiverNpc = "Seu Bento",
                RelatedSkillName = "Carpintaria",
                RelatedSkill = SkillType.Carpintaria,
                UnlockRequirementText = "Concluir Missão 8 — Organizando os Recursos",
                PrerequisiteQuestIds = new List<string> { "Q08_Organizacao" },
                NextQuestId = "Q10_Madeireira",
                PlayerXpReward = 260,
                SkillXpReward = 100,
                GoldReward = 180,
                Objectives = new List<QuestObjectiveDef>
                {
                    Obj("craft_crates", "Fabricar 2 Caixas ou Barris de armazenamento", 2, c => c.Quests.GetCounter("craft_storage_props")),
                    Obj("craft_fences", "Fabricar 4 Cercas de Madeira", 4, c => c.Quests.GetCounter("craft_fences")),
                    Obj("place_fences", "Posicionar 2 Cercas ou Caixas no mundo", 2, c => c.Quests.GetCounter("placed_fences") + c.Quests.GetCounter("placed_storage_props"))
                }
            });

            Catalog.Add(new QuestDefinition
            {
                Id = "Q10_Madeireira",
                Stage = 3,
                StageName = "Etapa 3 — Construção",
                Title = "10. Oficina de Carpintaria",
                Description = "Evolua sua produção de madeira! Fabrique uma Bancada de Crafting ou Carpintaria, posicione-a e produza Tábuas e Vigas Estruturais.",
                GiverNpc = "Seu Bento",
                RelatedSkillName = "Carpintaria",
                RelatedSkill = SkillType.Carpintaria,
                UnlockRequirementText = "Concluir Missão 9 — Organizando o Terreno",
                PrerequisiteQuestIds = new List<string> { "Q09_ArmazenamentoCercas" },
                NextQuestId = "Q11_Alvenaria",
                PlayerXpReward = 300,
                SkillXpReward = 130,
                GoldReward = 220,
                Objectives = new List<QuestObjectiveDef>
                {
                    Obj("craft_bench", "Fabricar uma Bancada de Crafting ou Carpintaria", 1, c => c.Quests.GetCounter("craft_workbenches")),
                    Obj("craft_planks", "Produzir 6 Tábuas de Madeira", 6, c => c.Quests.GetCounter("craft_tabua")),
                    Obj("craft_beams", "Produzir 3 Vigas Estruturais", 3, c => c.Quests.GetCounter("craft_viga"))
                }
            });

            Catalog.Add(new QuestDefinition
            {
                Id = "Q11_Alvenaria",
                Stage = 3,
                StageName = "Etapa 3 — Construção",
                Title = "11. Do Barro ao Tijolo",
                Description = "Domine a alvenaria amazônica: colete argila, areia e pedra, fabrique Tijolos Crus, construa o Forno de Queima e produza Tijolos Queimados.",
                GiverNpc = "Tiago & Bastião",
                RelatedSkillName = "Artesanato",
                RelatedSkill = SkillType.Artesanato,
                UnlockRequirementText = "Concluir Missão 10 — Oficina de Carpintaria",
                PrerequisiteQuestIds = new List<string> { "Q10_Madeireira" },
                NextQuestId = "Q12_EstruturaModular",
                PlayerXpReward = 340,
                SkillXpReward = 140,
                GoldReward = 260,
                Objectives = new List<QuestObjectiveDef>
                {
                    Obj("collect_masonry", "Coletar 8 unidades de Argila, Areia ou Pedra", 8, c => c.Quests.GetCounter("collected_masonry_raw")),
                    Obj("craft_raw_brick", "Fabricar 4 Tijolos de Barro Cru", 4, c => c.Quests.GetCounter("craft_tijolo_cru")),
                    Obj("craft_kiln", "Fabricar um Forno de Queima", 1, c => c.Quests.GetCounter("craft_station_forno")),
                    Obj("craft_fired_brick", "Produzir 4 Tijolos Queimados", 4, c => c.Quests.GetCounter("craft_tijolo_queimado"))
                }
            });

            Catalog.Add(new QuestDefinition
            {
                Id = "Q12_EstruturaModular",
                Stage = 3,
                StageName = "Etapa 3 — Construção",
                Title = "12. Erguendo a Primeira Estrutura",
                Description = "Utilize o Modo Construção [B] para fabricar e posicionar uma pequena estrutura modular com pisos, paredes, porta e janela na sua propriedade.",
                GiverNpc = "Seu Bento",
                RelatedSkillName = "Carpintaria",
                RelatedSkill = SkillType.Carpintaria,
                UnlockRequirementText = "Concluir Missão 10 — Oficina de Carpintaria",
                PrerequisiteQuestIds = new List<string> { "Q10_Madeireira" },
                NextQuestId = "Q13_CasaFuncional",
                PlayerXpReward = 380,
                SkillXpReward = 160,
                GoldReward = 320,
                Objectives = new List<QuestObjectiveDef>
                {
                    Obj("mod_floors", "Posicionar 4 Pisos ou Fundações modulares", 4, c => c.Quests.GetCounter("modular_placed_floor")),
                    Obj("mod_walls", "Posicionar 6 Paredes modulares", 6, c => c.Quests.GetCounter("modular_placed_wall")),
                    Obj("mod_door", "Instalar 1 Porta modular", 1, c => c.Quests.GetCounter("modular_placed_door")),
                    Obj("mod_window", "Instalar 1 Janela modular", 1, c => c.Quests.GetCounter("modular_placed_window"))
                }
            });

            Catalog.Add(new QuestDefinition
            {
                Id = "Q13_CasaFuncional",
                Stage = 3,
                StageName = "Etapa 3 — Construção",
                Title = "13. Lar Doce Lar em Yacanto",
                Description = "Transforme sua construção em uma casa funcional! Fabrique e posicione Cama, Baú, Mesa e Iluminação (Tocha, Luminária ou Poste).",
                GiverNpc = "Dom Ramiro & Seu Bento",
                RelatedSkillName = "Artesanato",
                RelatedSkill = SkillType.Artesanato,
                UnlockRequirementText = "Concluir Missão 12 — Erguendo a Primeira Estrutura",
                PrerequisiteQuestIds = new List<string> { "Q12_EstruturaModular" },
                NextQuestId = "Q14_Agricultura",
                PlayerXpReward = 450,
                SkillXpReward = 180,
                GoldReward = 400,
                Objectives = new List<QuestObjectiveDef>
                {
                    Obj("home_bed", "Posicionar uma Cama", 1, c => c.Quests.GetCounter("placed_bed")),
                    Obj("home_chest", "Posicionar um Baú", 1, c => c.Quests.GetCounter("placed_chest")),
                    Obj("home_table", "Posicionar uma Mesa", 1, c => c.Quests.GetCounter("placed_table")),
                    Obj("home_light", "Posicionar Iluminação (Tocha, Luminária ou Poste)", 1, c => c.Quests.GetCounter("placed_light"))
                }
            });

            // -----------------------------------------------------------------
            // ETAPA 4 — AGRICULTURA, PECUÁRIA, PESCA E CAÇA
            // -----------------------------------------------------------------
            Catalog.Add(new QuestDefinition
            {
                Id = "Q14_Agricultura",
                Stage = 4,
                StageName = "Etapa 4 — Produção",
                Title = "14. Mãos na Terra",
                Description = "Aprenda o ciclo completo da agricultura com Clara: prepare o solo com a Enxada, plante sementes, regue todos os dias com o Regador e realize suas primeiras colheitas.",
                GiverNpc = "Clara",
                RelatedSkillName = "Agricultura",
                RelatedSkill = SkillType.Agricultura,
                UnlockRequirementText = "Concluir Missão 1 — Conhecendo os Moradores",
                PrerequisiteQuestIds = new List<string> { "Q01_Moradores" },
                NextQuestId = "Q15_FrutasAlimentos",
                PlayerXpReward = 320,
                SkillXpReward = 140,
                GoldReward = 220,
                RewardItems = new List<QuestRewardItem> { new QuestRewardItem { ItemId = "semente_tomate", Quantity = 4 } },
                Objectives = new List<QuestObjectiveDef>
                {
                    Obj("farm_till", "Preparar 4 canteiros com a Enxada", 4, c => c.Quests.GetCounter("farm_tilled")),
                    Obj("farm_plant", "Plantar 4 sementes na fazenda", 4, c => c.Quests.GetCounter("farm_planted")),
                    Obj("farm_water", "Regar 4 plantações com o Regador", 4, c => c.Quests.GetCounter("farm_watered")),
                    Obj("farm_harvest", "Colher 2 culturas maduras", 2, c => c.Quests.GetCounter("farm_harvested"))
                }
            });

            Catalog.Add(new QuestDefinition
            {
                Id = "Q15_FrutasAlimentos",
                Stage = 4,
                StageName = "Etapa 4 — Produção",
                Title = "15. Pomar e Mesa Farta",
                Description = "Explore os frutos tropicais do vale (Manga, Jabuticaba e Coco) e prepare alimentos nutritivos para abastecer suas expedições.",
                GiverNpc = "Dona Rosa & Clara",
                RelatedSkillName = "Agricultura",
                RelatedSkill = SkillType.Agricultura,
                UnlockRequirementText = "Concluir Missão 14 — Mãos na Terra",
                PrerequisiteQuestIds = new List<string> { "Q14_Agricultura" },
                NextQuestId = "Q19_Prof_Agricultura",
                PlayerXpReward = 340,
                SkillXpReward = 140,
                GoldReward = 240,
                Objectives = new List<QuestObjectiveDef>
                {
                    Obj("harvest_fruits", "Colher 4 frutas tropicais (Manga, Jabuticaba ou Coco)", 4, c => c.Quests.GetCounter("fruits_harvested")),
                    Obj("unique_crops", "Colher 2 tipos diferentes de plantações", 2, c => c.Quests.GetSetCount("crops_harvested_unique")),
                    Obj("cook_meals", "Preparar 2 alimentos cozidos ou assados", 2, c => c.Quests.GetCounter("campfire_collected") + c.Quests.GetCounter("craft_cooked_food"))
                }
            });

            Catalog.Add(new QuestDefinition
            {
                Id = "Q16_Pecuaria",
                Stage = 4,
                StageName = "Etapa 4 — Produção",
                Title = "16. Vida no Pasto",
                Description = "Cuide da fauna da fazenda: construa um Galinheiro ou Abrigo para Animais, alimente/cuide dos animais da região e recolha ovos de galinhas e patos.",
                GiverNpc = "Clara & Antônio",
                RelatedSkillName = "Pecuária",
                RelatedSkill = SkillType.Pecuaria,
                UnlockRequirementText = "Concluir Missão 8 — Organizando os Recursos",
                PrerequisiteQuestIds = new List<string> { "Q08_Organizacao" },
                NextQuestId = "Q22_Prof_Pecuaria",
                PlayerXpReward = 340,
                SkillXpReward = 150,
                GoldReward = 260,
                Objectives = new List<QuestObjectiveDef>
                {
                    Obj("animal_shelter", "Fabricar e posicionar um Galinheiro ou Abrigo para Animais", 1, c => c.Quests.GetCounter("placed_animal_shelter")),
                    Obj("care_animals", "Cuidar/interagir com animais 4 vezes", 4, c => c.Quests.GetCounter("animals_cared")),
                    Obj("collect_eggs", "Recolher 3 ovos de galinhas ou patos", 3, c => c.Quests.GetCounter("eggs_collected"))
                }
            });

            Catalog.Add(new QuestDefinition
            {
                Id = "Q17_PescaHabitats",
                Stage = 4,
                StageName = "Etapa 4 — Produção",
                Title = "17. Águas Doces e Salgadas",
                Description = "Expanda seus horizontes na pesca: pesque tanto em água doce (Fazenda/Vila) quanto em água salgada (Praia) e catalogue 4 espécies diferentes.",
                GiverNpc = "Velho Mateus",
                RelatedSkillName = "Pesca",
                RelatedSkill = SkillType.Pesca,
                UnlockRequirementText = "Concluir Missão 5 — Os Frutos do Rio",
                PrerequisiteQuestIds = new List<string> { "Q05_Rio" },
                NextQuestId = "Q21_Prof_Pesca",
                PlayerXpReward = 350,
                SkillXpReward = 160,
                GoldReward = 280,
                RewardItems = new List<QuestRewardItem> { new QuestRewardItem { ItemId = "isca_especial", Quantity = 3 } },
                Objectives = new List<QuestObjectiveDef>
                {
                    Obj("fish_4_species", "Catalogar 4 espécies diferentes de peixes", 4, c => Math.Max(c.Quests.GetSetCount("fish_species_caught"), c.FishCatalog != null ? c.FishCatalog.GetDiscoveredCount() : 0)),
                    Obj("fish_2_habitats", "Pescar em água doce e na Praia (2 habitats)", 2, c => c.Quests.GetSetCount("fish_habitats"))
                }
            });

            Catalog.Add(new QuestDefinition
            {
                Id = "Q18_CacaRecursos",
                Stage = 4,
                StageName = "Etapa 4 — Produção",
                Title = "18. Trilhas da Mata",
                Description = "Aprofunde suas habilidades de caça e aproveitamento: cace 3 animais, colete penas, ossos ou peles e fabrique equipamentos de caça.",
                GiverNpc = "Antônio",
                RelatedSkillName = "Caça",
                RelatedSkill = SkillType.Caca,
                UnlockRequirementText = "Concluir Missão 4 — Conseguindo Alimento",
                PrerequisiteQuestIds = new List<string> { "Q04_Alimento" },
                NextQuestId = "Q27_Prof_Caca",
                PlayerXpReward = 360,
                SkillXpReward = 160,
                GoldReward = 280,
                Objectives = new List<QuestObjectiveDef>
                {
                    Obj("hunt_3", "Caçar 3 animais silvestres", 3, c => c.Quests.GetCounter("animals_hunted")),
                    Obj("hunt_mats", "Coletar 4 unidades de Penas, Ossos ou Peles", 4, c => c.Quests.GetCounter("collected_hunt_materials")),
                    Obj("hunt_craft", "Fabricar Flechas, Bolsa de Couro ou Arco Reforçado", 1, c => c.Quests.GetCounter("craft_hunting_items"))
                }
            });

            // -----------------------------------------------------------------
            // ETAPA 5 — ESPECIALIZAÇÃO NAS 9 PROFISSÕES
            // -----------------------------------------------------------------
            Catalog.Add(new QuestDefinition
            {
                Id = "Q19_Prof_Agricultura",
                Stage = 5,
                StageName = "Etapa 5 — Profissões",
                Title = "19. [Agricultura] Mestre da Lavoura",
                Description = "Domine a Agricultura de Vila Yacanto colhendo múltiplas safras e alcançando o Nível 5 na profissão Agricultura.",
                GiverNpc = "Clara",
                RelatedSkillName = "Agricultura",
                RelatedSkill = SkillType.Agricultura,
                UnlockRequirementText = "Concluir Missão 14 — Mãos na Terra",
                PrerequisiteQuestIds = new List<string> { "Q14_Agricultura" },
                NextQuestId = "Q29_MestreProfissoes",
                PlayerXpReward = 500,
                SkillXpReward = 250,
                GoldReward = 450,
                Objectives = new List<QuestObjectiveDef>
                {
                    Obj("prof_agr_harv", "Colher 12 plantações na fazenda", 12, c => c.Quests.GetCounter("farm_harvested")),
                    Obj("prof_agr_lvl", "Alcançar Nível 5 em Agricultura", 5, c => c.Skills != null ? c.Skills.GetLevel(SkillType.Agricultura) : 1)
                }
            });

            Catalog.Add(new QuestDefinition
            {
                Id = "Q20_Prof_Carpintaria",
                Stage = 5,
                StageName = "Etapa 5 — Profissões",
                Title = "20. [Carpintaria] Mestre Carpinteiro",
                Description = "Trabalhe com madeiras brasileiras regionais, fabrique móveis artesanais e alcance o Nível 5 em Carpintaria.",
                GiverNpc = "Seu Bento",
                RelatedSkillName = "Carpintaria",
                RelatedSkill = SkillType.Carpintaria,
                UnlockRequirementText = "Concluir Missão 12 — Erguendo a Primeira Estrutura",
                PrerequisiteQuestIds = new List<string> { "Q12_EstruturaModular" },
                NextQuestId = "Q28_ArquiteturaAvancada",
                PlayerXpReward = 500,
                SkillXpReward = 250,
                GoldReward = 450,
                Objectives = new List<QuestObjectiveDef>
                {
                    Obj("prof_carp_trees", "Obter madeira de 3 espécies brasileiras diferentes", 3, c => c.Quests.GetSetCount("tree_species_chopped")),
                    Obj("prof_carp_furn", "Fabricar 5 móveis ou peças de madeira", 5, c => c.Quests.GetCounter("craft_furniture") + c.Quests.GetCounter("craft_modular_pieces")),
                    Obj("prof_carp_lvl", "Alcançar Nível 5 em Carpintaria", 5, c => c.Skills != null ? c.Skills.GetLevel(SkillType.Carpintaria) : 1)
                }
            });

            Catalog.Add(new QuestDefinition
            {
                Id = "Q21_Prof_Pesca",
                Stage = 5,
                StageName = "Etapa 5 — Profissões",
                Title = "21. [Pesca] Lenda das Águas",
                Description = "Preencha seu catálogo ictiológico capturando 8 espécies diferentes de peixes brasileiros e alcançando o Nível 5 em Pesca.",
                GiverNpc = "Velho Mateus",
                RelatedSkillName = "Pesca",
                RelatedSkill = SkillType.Pesca,
                UnlockRequirementText = "Concluir Missão 17 — Águas Doces e Salgadas",
                PrerequisiteQuestIds = new List<string> { "Q17_PescaHabitats" },
                NextQuestId = "Q29_MestreProfissoes",
                PlayerXpReward = 500,
                SkillXpReward = 250,
                GoldReward = 480,
                Objectives = new List<QuestObjectiveDef>
                {
                    Obj("prof_fish_8", "Catalogar 8 espécies diferentes de peixes", 8, c => Math.Max(c.Quests.GetSetCount("fish_species_caught"), c.FishCatalog != null ? c.FishCatalog.GetDiscoveredCount() : 0)),
                    Obj("prof_fish_lvl", "Alcançar Nível 5 em Pesca", 5, c => c.Skills != null ? c.Skills.GetLevel(SkillType.Pesca) : 1)
                }
            });

            Catalog.Add(new QuestDefinition
            {
                Id = "Q22_Prof_Pecuaria",
                Stage = 5,
                StageName = "Etapa 5 — Profissões",
                Title = "22. [Pecuária] Guardião dos Rebanhos",
                Description = "Dedique-se ao cuidado diário dos animais, colha ovos frescos e alcance o Nível 5 em Pecuária.",
                GiverNpc = "Clara",
                RelatedSkillName = "Pecuária",
                RelatedSkill = SkillType.Pecuaria,
                UnlockRequirementText = "Concluir Missão 16 — Vida no Pasto",
                PrerequisiteQuestIds = new List<string> { "Q16_Pecuaria" },
                NextQuestId = "Q29_MestreProfissoes",
                PlayerXpReward = 500,
                SkillXpReward = 250,
                GoldReward = 450,
                Objectives = new List<QuestObjectiveDef>
                {
                    Obj("prof_pec_care", "Cuidar de animais 10 vezes", 10, c => c.Quests.GetCounter("animals_cared")),
                    Obj("prof_pec_eggs", "Coletar 6 ovos de galinhas ou patos", 6, c => c.Quests.GetCounter("eggs_collected")),
                    Obj("prof_pec_lvl", "Alcançar Nível 5 em Pecuária", 5, c => c.Skills != null ? c.Skills.GetLevel(SkillType.Pecuaria) : 1)
                }
            });

            Catalog.Add(new QuestDefinition
            {
                Id = "Q23_Prof_Artesanato",
                Stage = 5,
                StageName = "Etapa 5 — Profissões",
                Title = "23. [Artesanato] Mãos de Ouro",
                Description = "Produza uma grande variedade de itens artesanais, utilize bancadas e alcance o Nível 5 em Artesanato.",
                GiverNpc = "Tiago",
                RelatedSkillName = "Artesanato",
                RelatedSkill = SkillType.Artesanato,
                UnlockRequirementText = "Concluir Missão 11 — Do Barro ao Tijolo",
                PrerequisiteQuestIds = new List<string> { "Q11_Alvenaria" },
                NextQuestId = "Q29_MestreProfissoes",
                PlayerXpReward = 500,
                SkillXpReward = 250,
                GoldReward = 450,
                Objectives = new List<QuestObjectiveDef>
                {
                    Obj("prof_art_craft", "Fabricar 15 objetos no sistema de crafting", 15, c => c.Quests.GetCounter("craft_total")),
                    Obj("prof_art_lvl", "Alcançar Nível 5 em Artesanato", 5, c => c.Skills != null ? c.Skills.GetLevel(SkillType.Artesanato) : 1)
                }
            });

            Catalog.Add(new QuestDefinition
            {
                Id = "Q24_Prof_Forja",
                Stage = 5,
                StageName = "Etapa 5 — Profissões",
                Title = "24. [Forja] Fogo da Bigorna",
                Description = "Reúna minérios de Cobre, Ferro ou Ouro e visite a Forja do Ferreiro Bastião para aprimorar suas ferramentas e evoluir em Forja.",
                GiverNpc = "Bastião",
                RelatedSkillName = "Forja",
                RelatedSkill = SkillType.Forja,
                UnlockRequirementText = "Concluir Missão 2 — Conhecendo a Região",
                PrerequisiteQuestIds = new List<string> { "Q02_Regioes" },
                NextQuestId = "Q29_MestreProfissoes",
                PlayerXpReward = 520,
                SkillXpReward = 260,
                GoldReward = 500,
                Objectives = new List<QuestObjectiveDef>
                {
                    Obj("prof_forja_ores", "Extrair 10 minérios (Cobre, Ferro ou Ouro)", 10, c => c.Quests.GetCounter("collected_ores")),
                    Obj("prof_forja_upg", "Aprimorar 1 ferramenta na Forja do Bastião", 1, c => c.Quests.GetCounter("forge_upgrades")),
                    Obj("prof_forja_lvl", "Alcançar Nível 4 em Forja", 4, c => c.Skills != null ? c.Skills.GetLevel(SkillType.Forja) : 1)
                }
            });

            Catalog.Add(new QuestDefinition
            {
                Id = "Q25_Prof_Coleta",
                Stage = 5,
                StageName = "Etapa 5 — Profissões",
                Title = "25. [Coleta] Filho da Floresta",
                Description = "Percorra matas, margens e praias coletando fibras, cipós, frutas e conchas até alcançar o Nível 5 em Coleta.",
                GiverNpc = "Zé Viajante",
                RelatedSkillName = "Coleta",
                RelatedSkill = SkillType.Coleta,
                UnlockRequirementText = "Concluir Missão 2 — Conhecendo a Região",
                PrerequisiteQuestIds = new List<string> { "Q02_Regioes" },
                NextQuestId = "Q29_MestreProfissoes",
                PlayerXpReward = 480,
                SkillXpReward = 240,
                GoldReward = 420,
                Objectives = new List<QuestObjectiveDef>
                {
                    Obj("prof_col_20", "Coletar 20 recursos naturais silvestres", 20, c => c.Quests.GetCounter("foraging_collected")),
                    Obj("prof_col_lvl", "Alcançar Nível 5 em Coleta", 5, c => c.Skills != null ? c.Skills.GetLevel(SkillType.Coleta) : 1)
                }
            });

            Catalog.Add(new QuestDefinition
            {
                Id = "Q26_Prof_Mineracao",
                Stage = 5,
                StageName = "Etapa 5 — Profissões",
                Title = "26. [Mineração] Profundezas da Serra",
                Description = "Aventure-se pelos andares da Mina Subterrânea com Gael, alcance o 5º andar ou mais profundo, extraia minérios raros e atinja Nível 5 em Mineração.",
                GiverNpc = "Gael",
                RelatedSkillName = "Mineração",
                RelatedSkill = SkillType.Mineracao,
                UnlockRequirementText = "Concluir Missão 2 — Conhecendo a Região",
                PrerequisiteQuestIds = new List<string> { "Q02_Regioes" },
                NextQuestId = "Q29_MestreProfissoes",
                PlayerXpReward = 540,
                SkillXpReward = 260,
                GoldReward = 520,
                Objectives = new List<QuestObjectiveDef>
                {
                    Obj("prof_min_floor", "Alcançar o Andar 5 da Mina Subterrânea", 5, c => Math.Max(c.Quests.GetCounter("mine_max_floor"), c.Mining != null ? c.Mining.DeepestFloorReached : 1)),
                    Obj("prof_min_ores", "Extrair 15 minérios na Mina ou Montanha", 15, c => c.Quests.GetCounter("collected_ores")),
                    Obj("prof_min_lvl", "Alcançar Nível 5 em Mineração", 5, c => c.Skills != null ? c.Skills.GetLevel(SkillType.Mineracao) : 1)
                }
            });

            Catalog.Add(new QuestDefinition
            {
                Id = "Q27_Prof_Caca",
                Stage = 5,
                StageName = "Etapa 5 — Profissões",
                Title = "27. [Caça] Rastreador de Yacanto",
                Description = "Torne-se um caçador experiente: cace 8 animais, fabrique um Arco Reforçado e alcance o Nível 5 em Caça.",
                GiverNpc = "Antônio",
                RelatedSkillName = "Caça",
                RelatedSkill = SkillType.Caca,
                UnlockRequirementText = "Concluir Missão 18 — Trilhas da Mata",
                PrerequisiteQuestIds = new List<string> { "Q18_CacaRecursos" },
                NextQuestId = "Q29_MestreProfissoes",
                PlayerXpReward = 520,
                SkillXpReward = 260,
                GoldReward = 500,
                Objectives = new List<QuestObjectiveDef>
                {
                    Obj("prof_caca_8", "Caçar 8 animais silvestres", 8, c => c.Quests.GetCounter("animals_hunted")),
                    Obj("prof_caca_bow", "Fabricar um Arco Reforçado", 1, c => Math.Max(c.Quests.GetCounter("craft_tool_arco_reforcado"), c.Inventory != null ? c.Inventory.GetItemCount("tool_arco_reforcado") : 0)),
                    Obj("prof_caca_lvl", "Alcançar Nível 5 em Caça", 5, c => c.Skills != null ? c.Skills.GetLevel(SkillType.Caca) : 1)
                }
            });

            // -----------------------------------------------------------------
            // ETAPA 6 — DESAFIOS AVANÇADOS & NÍVEL MÁXIMO (NÍVEL 30)
            // -----------------------------------------------------------------
            Catalog.Add(new QuestDefinition
            {
                Id = "Q28_ArquiteturaAvancada",
                Stage = 6,
                StageName = "Etapa 6 — Lenda do Vale",
                Title = "28. Arquiteto de Vila Yacanto",
                Description = "Expanda sua residência e oficina em grande estilo: posicione 25 peças modulares, instale 3 estações de produção e alcance o Nível 15 de Personagem.",
                GiverNpc = "Dom Ramiro & Seu Bento",
                RelatedSkillName = "Carpintaria",
                RelatedSkill = SkillType.Carpintaria,
                UnlockRequirementText = "Concluir Missão 13 — Lar Doce Lar em Yacanto",
                PrerequisiteQuestIds = new List<string> { "Q13_CasaFuncional" },
                NextQuestId = "Q29_MestreProfissoes",
                PlayerXpReward = 900,
                SkillXpReward = 350,
                GoldReward = 1000,
                Objectives = new List<QuestObjectiveDef>
                {
                    Obj("arch_25", "Posicionar 25 peças modulares no mundo", 25, c =>
                    {
                        int placedCount = c.Quests.GetCounter("modular_placed_total");
                        if (c.Modular != null)
                        {
                            int worldCnt = 0;
                            for (int i = 0; i < c.Modular.Pieces.Count; i++)
                                if (c.Modular.Pieces[i].PlayerPlaced) worldCnt++;
                            if (worldCnt > placedCount) placedCount = worldCnt;
                        }
                        return placedCount;
                    }),
                    Obj("arch_stations", "Posicionar 3 estações de produção/bancadas", 3, c => c.Quests.GetCounter("placed_stations")),
                    Obj("arch_plvl", "Alcançar Nível 15 de Personagem", 15, c => c.Player != null ? c.Player.PlayerLevel : 1)
                }
            });

            Catalog.Add(new QuestDefinition
            {
                Id = "Q29_MestreProfissoes",
                Stage = 6,
                StageName = "Etapa 6 — Lenda do Vale",
                Title = "29. Domínio das Artes do Vale",
                Description = "Prove seu domínio sobre os ofícios da comunidade levando pelo menos 5 profissões ao Nível 8 e 2 profissões ao Nível 10 (Máximo), além de alcançar Nível 22 de Personagem.",
                GiverNpc = "Conselho de Vila Yacanto",
                RelatedSkillName = "Todas as Profissões",
                UnlockRequirementText = "Concluir Missão 28 — Arquiteto de Vila Yacanto",
                PrerequisiteQuestIds = new List<string> { "Q28_ArquiteturaAvancada" },
                NextQuestId = "Q30_LendaYacanto",
                PlayerXpReward = 1600,
                GoldReward = 2000,
                Objectives = new List<QuestObjectiveDef>
                {
                    Obj("master_5_lv8", "Atingir Nível 8 em pelo menos 5 profissões", 5, c => CountSkillsAtLeast(c.Skills, 8)),
                    Obj("master_2_lv10", "Atingir Nível 10 (Máximo) em pelo menos 2 profissões", 2, c => CountSkillsAtLeast(c.Skills, 10)),
                    Obj("master_plvl22", "Alcançar Nível 22 de Personagem", 22, c => c.Player != null ? c.Player.PlayerLevel : 1)
                }
            });

            Catalog.Add(new QuestDefinition
            {
                Id = "Q30_LendaYacanto",
                Stage = 6,
                StageName = "Etapa 6 — Lenda do Vale",
                Title = "30. Lenda de Vila Yacanto (Nível Máximo)",
                Description = "A jornada definitiva: domine todos os pilares de Vila Yacanto — chegue ao Nível Máximo 30 de Personagem, leve pelo menos 5 profissões ao Nível 10, catalogue 12 espécies de peixes e conclua os mistérios do P-32!",
                GiverNpc = "Todos os Moradores de Vila Yacanto",
                RelatedSkillName = "Maestria Total",
                UnlockRequirementText = "Concluir Missão 29 — Domínio das Artes do Vale",
                PrerequisiteQuestIds = new List<string> { "Q29_MestreProfissoes" },
                NextQuestId = "",
                PlayerXpReward = 2500,
                GoldReward = 5000,
                Objectives = new List<QuestObjectiveDef>
                {
                    Obj("legend_plvl30", "Alcançar o Nível Máximo de Personagem (Nível 30)", 30, c => c.Player != null ? c.Player.PlayerLevel : 1),
                    Obj("legend_5_max", "Alcançar Nível 10 em pelo menos 5 profissões", 5, c => CountSkillsAtLeast(c.Skills, 10)),
                    Obj("legend_fish12", "Catalogar 12 espécies de peixes brasileiros", 12, c => Math.Max(c.Quests.GetSetCount("fish_species_caught"), c.FishCatalog != null ? c.FishCatalog.GetDiscoveredCount() : 0)),
                    Obj("legend_p32", "Investigar todas as 3 pistas do avião P-32", 3, c => c.Quests.GetSetCount("clues_found"))
                }
            });

            // -----------------------------------------------------------------
            // ETAPA 7 — O EQUILÍBRIO DA FLORESTA (MAGIA, IARA E TUPÃ)
            // -----------------------------------------------------------------
            Catalog.Add(new QuestDefinition
            {
                Id = "Q31_DespertarVendaval",
                Stage = 7,
                StageName = "Etapa 7 — O Equilíbrio da Floresta",
                Title = "31. O Sopro da Floresta (Vendaval)",
                Description = "Iara revelou que a floresta possui magia própria e que Tupã foi corrompido pelo desmatamento e pela poluição. Aprenda o poder Vendaval e pratique sua conjuração em área segura, longe dos moradores.",
                GiverNpc = "Iara — Espírito da Floresta",
                RelatedSkillName = "Magia da Floresta",
                UnlockRequirementText = "Encontrar o espírito de Iara em uma floresta durante a noite",
                RequiresIaraMet = true,
                NextQuestId = "Q32_SinaisDeTupa",
                PlayerXpReward = 260,
                GoldReward = 0,
                Objectives = new List<QuestObjectiveDef>
                {
                    Obj("magic_learn_vendaval", "Aprender o poder Vendaval com Iara", 1, c =>
                        (c.Story != null && c.Story.Progress != null && c.Story.Progress.UnlockedMagicPowers != null
                         && c.Story.Progress.UnlockedMagicPowers.Contains("magic_vendaval")) ? 1 : 0),
                    Obj("magic_cast_vendaval_3", "Conjurar Vendaval em área segura longe de moradores (3x)", 3, c =>
                        (c.Story != null && c.Story.Progress != null) ? c.Story.Progress.VendavalCastCount : 0)
                }
            });

            Catalog.Add(new QuestDefinition
            {
                Id = "Q32_SinaisDeTupa",
                Stage = 7,
                StageName = "Etapa 7 — O Equilíbrio da Floresta",
                Title = "32. Sinais da Corrupção de Tupã",
                Description = "A corrupção de Tupã está agitando criaturas noturnas pelas matas. Explore ao menos duas florestas diferentes e use o poder Vendaval para repelir criaturas hostis.",
                GiverNpc = "Iara — Espírito da Floresta",
                RelatedSkillName = "Magia da Floresta",
                UnlockRequirementText = "Concluir Missão 31 — O Sopro da Floresta",
                RequiresIaraMet = true,
                PrerequisiteQuestIds = new List<string> { "Q31_DespertarVendaval" },
                NextQuestId = "Q33_RaizesDaCorrupcao",
                PlayerXpReward = 420,
                GoldReward = 0,
                Objectives = new List<QuestObjectiveDef>
                {
                    Obj("magic_hit_creatures_2", "Atingir criaturas hostis com o poder Vendaval (2x)", 2, c =>
                        (c.Story != null && c.Story.Progress != null) ? c.Story.Progress.VendavalCreaturesHit : 0),
                    Obj("magic_visit_forests_2", "Explorar pelo menos 2 florestas de Vila Yacanto", 2, c =>
                    {
                        if (c.Story == null || c.Story.Progress == null || c.Story.Progress.DiscoveredBiomes == null) return 0;
                        int cnt = 0;
                        for (int b = 0; b < c.Story.Progress.DiscoveredBiomes.Count; b++)
                            if (c.Story.Progress.DiscoveredBiomes[b].StartsWith("Floresta", StringComparison.OrdinalIgnoreCase)) cnt++;
                        return cnt;
                    })
                }
            });

            Catalog.Add(new QuestDefinition
            {
                Id = "Q33_RaizesDaCorrupcao",
                Stage = 7,
                StageName = "Etapa 7 — O Equilíbrio da Floresta",
                Title = "33. As Raízes do Desequilíbrio",
                Description = "Continue aperfeiçoando seu domínio sobre o Vendaval e investigue os sinais do desequilíbrio deixados pela poluição e pelo desmatamento. Outros espíritos da mata aguardam para serem encontrados.",
                GiverNpc = "Iara — Espírito da Floresta",
                RelatedSkillName = "Magia da Floresta",
                UnlockRequirementText = "Concluir Missão 32 — Sinais da Corrupção de Tupã",
                RequiresIaraMet = true,
                PrerequisiteQuestIds = new List<string> { "Q32_SinaisDeTupa" },
                NextQuestId = "",
                PlayerXpReward = 650,
                GoldReward = 0,
                Objectives = new List<QuestObjectiveDef>
                {
                    Obj("magic_cast_vendaval_8", "Dominar a conjuração do Vendaval (8x)", 8, c =>
                        (c.Story != null && c.Story.Progress != null) ? c.Story.Progress.VendavalCastCount : 0),
                    Obj("magic_hit_creatures_5", "Repelir criaturas corrompidas com Vendaval (5x)", 5, c =>
                        (c.Story != null && c.Story.Progress != null) ? c.Story.Progress.VendavalCreaturesHit : 0)
                }
            });

            // -----------------------------------------------------------------
            // ETAPA 8 — O TEMPLO DOS DEZ ALTARES (CAIPORA, BARCO & AVIÃO P-32)
            // -----------------------------------------------------------------
            Catalog.Add(new QuestDefinition
            {
                Id = "Q34_TemploDezAltares",
                Stage = 8,
                StageName = "O Templo dos Dez Altares",
                Title = "34. O Templo dos Dez Altares",
                Description = "Atravesse a Floresta Amazônica a Oeste para descobrir a Floresta Antiga e o Templo Asteca. Restaure os altares com oferendas das quatro estações para reconquistar a confiança da Caipora.",
                GiverNpc = "Caipora — Guardiã da Floresta",
                RelatedSkillName = "Exploração & Restauração",
                UnlockRequirementText = "Explorar a Floresta do Templo a Oeste da Fazenda",
                NextQuestId = "Q35_BarcoRestaurado",
                PlayerXpReward = 600,
                GoldReward = 0,
                Objectives = new List<QuestObjectiveDef>
                {
                    Obj("temple_visit", "Descobrir o Templo Asteca dos Dez Altares", 1, c =>
                        (c.Story != null && c.Story.Progress != null && c.Story.Progress.DiscoveredBiomes != null
                         && c.Story.Progress.DiscoveredBiomes.Contains("Templo_Asteca")) ? 1 : 0),
                    Obj("temple_altars_9", "Restaurar os 9 primeiros altares do templo", 9, c =>
                    {
                        if (c.Story == null || c.Story.Progress == null || c.Story.Progress.AltarRecords == null) return 0;
                        int cnt = 0;
                        for (int i = 0; i < c.Story.Progress.AltarRecords.Count; i++)
                            if (c.Story.Progress.AltarRecords[i].AltarNumber <= 9 && c.Story.Progress.AltarRecords[i].Completed) cnt++;
                        return cnt;
                    })
                }
            });

            Catalog.Add(new QuestDefinition
            {
                Id = "Q35_BarcoRestaurado",
                Stage = 8,
                StageName = "O Templo dos Dez Altares",
                Title = "35. As Águas e a Ilha Ancestral",
                Description = "Complete o Altar 2 (Oferenda das Águas) com peixes sazonais de sol, chuva e noite para que a Caipora restaure o barco da praia e permita navegar até a Ilha Ancestral.",
                GiverNpc = "Caipora — Guardiã da Floresta",
                RelatedSkillName = "Pesca & Navegação",
                UnlockRequirementText = "Restaurar o Altar 2 — A Oferenda das Águas",
                NextQuestId = "Q36_PartirDeYacanto",
                PlayerXpReward = 500,
                GoldReward = 0,
                Objectives = new List<QuestObjectiveDef>
                {
                    Obj("temple_boat", "Restaurar o barco da praia (Altar 2)", 1, c =>
                        (c.Story != null && c.Story.Progress != null && c.Story.Progress.BoatRestored) ? 1 : 0),
                    Obj("temple_island", "Navegar até a Ilha Ancestral", 1, c =>
                        (c.Story != null && c.Story.Progress != null && c.Story.Progress.DiscoveredBiomes != null
                         && c.Story.Progress.DiscoveredBiomes.Contains("Ilha_Ancestral")) ? 1 : 0)
                }
            });

            Catalog.Add(new QuestDefinition
            {
                Id = "Q36_PartirDeYacanto",
                Stage = 8,
                StageName = "O Templo dos Dez Altares",
                Title = "36. O Voo do Avião P-32 (Escolha do Destino)",
                Description = "Após concluir todos os dez altares ao final do primeiro ano, a Caipora restaurou o avião P-32. Você está livre para continuar vivendo em Vila Yacanto ou visitar o P-32 restaurado quando decidir partir.",
                GiverNpc = "Caipora — Guardiã da Floresta",
                RelatedSkillName = "História Principal",
                UnlockRequirementText = "Concluir o Altar 10 — A Oferenda da Restauração",
                PrerequisiteQuestIds = new List<string> { "Q34_TemploDezAltares" },
                NextQuestId = "",
                PlayerXpReward = 1500,
                GoldReward = 0,
                Objectives = new List<QuestObjectiveDef>
                {
                    Obj("temple_p32_restored", "Restaurar o Avião P-32 no Altar 10 (Fim do Ano 1)", 1, c =>
                        (c.Story != null && c.Story.Progress != null && c.Story.Progress.PlaneP32Restored) ? 1 : 0)
                }
            });

            Catalog.Add(new QuestDefinition
            {
                Id = "Q37_SegredoDezAltares",
                Stage = 8,
                StageName = "O Templo dos Dez Altares",
                Title = "37. O Segredo dos Dez Altares",
                Description = "Iara revelou que o templo antigo guarda o poder capaz de acalmar espíritos corrompidos como Tupã e restaurar o equilíbrio do vale. Examine os dez altares e entregue as oferendas ao longo do ciclo das quatro estações.",
                GiverNpc = "Iara — Espírito Guardião da Floresta",
                RelatedSkillName = "História Principal",
                UnlockRequirementText = "Encontrar Iara na entrada do Templo dos Dez Altares",
                RequiresIaraTempleIntro = true,
                NextQuestId = "",
                PlayerXpReward = 800,
                GoldReward = 0,
                Objectives = new List<QuestObjectiveDef>
                {
                    Obj("segredo_descobrir_altares", "Examinar pelo menos 3 altares no interior do Templo", 3, c =>
                    {
                        if (c.Story == null || c.Story.Progress == null || c.Story.Progress.AltarRecords == null) return 0;
                        int d = 0;
                        for (int i = 0; i < c.Story.Progress.AltarRecords.Count; i++)
                            if (c.Story.Progress.AltarRecords[i].Discovered) d++;
                        return d;
                    }),
                    Obj("segredo_concluir_10", "Concluir todos os 10 altares após o ciclo do 1º ano", 10, c =>
                    {
                        if (c.Story == null || c.Story.Progress == null || c.Story.Progress.AltarRecords == null) return 0;
                        int done = 0;
                        for (int i = 0; i < c.Story.Progress.AltarRecords.Count; i++)
                            if (c.Story.Progress.AltarRecords[i].Completed) done++;
                        return done;
                    })
                }
            });
        }

        private static int CountSkillsAtLeast(SkillSystem skills, int minLevel)
        {
            if (skills == null) return 0;
            int count = 0;
            foreach (SkillType st in Enum.GetValues(typeof(SkillType)))
            {
                if (skills.GetLevel(st) >= minLevel) count++;
            }
            return count;
        }

        private static QuestObjectiveDef Obj(string id, string label, int req, Func<QuestEvalContext, int> fn)
        {
            return new QuestObjectiveDef { Id = id, Label = label, RequiredCount = req, ComputeProgress = fn };
        }
    }
}
