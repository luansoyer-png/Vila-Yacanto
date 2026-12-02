using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Web.Script.Serialization;
using VilaYacanto.Admin;
using VilaYacanto.Animals;
using VilaYacanto.Crafting;
using VilaYacanto.Economy;
using VilaYacanto.Farming;
using VilaYacanto.Fishing;
using VilaYacanto.Hunting;
using VilaYacanto.Inventory;
using VilaYacanto.Mining;
using VilaYacanto.NPCs;
using VilaYacanto.Player;
using VilaYacanto.Quests;
using VilaYacanto.Resources;
using VilaYacanto.Skills;
using VilaYacanto.Story;
using VilaYacanto.Time;

namespace VilaYacanto.SaveSystem
{
    [Serializable]
    public class GameSettings
    {
        public int MasterVolume { get; set; }
        public int MusicVolume { get; set; }
        public int SfxVolume { get; set; }
        public int AnimalVolume { get; set; }
        public int NatureVolume { get; set; }
        public int AmbienceVolume { get; set; }
        public int ResolutionIndex { get; set; } // 0=1120x740, 1=1280x760, 2=1366x768
        public bool Fullscreen { get; set; }
        public float GameSpeed { get; set; }
        public bool HasWatchedIntroOnce { get; set; }
        // Camera Zoom Settings
        public bool ScrollZoomEnabled { get; set; }
        public float ZoomSensitivity { get; set; }
        public float MinZoom { get; set; }
        public float MaxZoom { get; set; }
        public float ZoomSmoothSpeed { get; set; }
        public bool ShowZoomIndicator { get; set; }
        public bool AutoAttackEnabled { get; set; }
        public bool HideHudPanel { get; set; }
        public int TextSizeLevel { get; set; } // 0=Pequeno(0.85x), 1=Normal(1.00x), 2=Grande(1.20x), 3=Muito grande(1.40x)

        public GameSettings()
        {
            MasterVolume = 80;
            MusicVolume = 70;
            SfxVolume = 85;
            AnimalVolume = 85;
            NatureVolume = 80;
            AmbienceVolume = 75;
            ResolutionIndex = 0;
            Fullscreen = true; // Inicia automaticamente em tela cheia (com opção de alternar nas Configurações)!
            GameSpeed = 1.0f;
            ScrollZoomEnabled = true;
            ZoomSensitivity = 0.15f;
            MinZoom = 0.5f;
            MaxZoom = 2.5f;
            ZoomSmoothSpeed = 10.0f;
            ShowZoomIndicator = true;
            TextSizeLevel = 1; // Normal (1,00x)
        }

        public string GetResolutionLabel()
        {
            if (ResolutionIndex == 1) return "1280 x 760";
            if (ResolutionIndex == 2) return "1366 x 768";
            return "1120 x 740";
        }
    }

    public class SaveSlotSummary
    {
        public string SlotId { get; set; }
        public string DisplayName { get; set; }
        public int Day { get; set; }
        public string SeasonName { get; set; }
        public int Year { get; set; }
        public int Gold { get; set; }
        public string FormattedPlayTime { get; set; }
    }

    [Serializable]
    public class GameSaveData
    {
        public string SlotName { get; set; }
        public float PlayTimeSeconds { get; set; }
        public string SelectedCharacterId { get; set; }
        public string PlayerName { get; set; }
        public float PlayerX { get; set; }
        public float PlayerY { get; set; }
        public int PlayerEnergy { get; set; }
        public int PlayerHealth { get; set; }
        public int PlayerHunger { get; set; }
        public int PlayerThirst { get; set; }
        public int PlayerGold { get; set; }
        public int PlayerLevel { get; set; }
        public int PlayerXP { get; set; }
        public string CurrentBiome { get; set; }
        public int Day { get; set; }
        public int Season { get; set; }
        public int Year { get; set; }
        public int Hour { get; set; }
        public int Minute { get; set; }
        public int Weather { get; set; }
        public int WateringCanWater { get; set; }
        public int CanteenWater { get; set; }
        public int DeepestMineFloor { get; set; }
        public List<InventorySlot> InventorySlots { get; set; }
        public List<FarmTileData> FarmTiles { get; set; }
        public List<IrrigationDitchTile> IrrigationDitches { get; set; }
        public List<ResourceNode> SurfaceNodes { get; set; }
        public List<NPCSaveRecord> NpcRecords { get; set; }
        public List<AnimalData> Animals { get; set; }
        public List<FishCatalogEntry> FishCatalogEntries { get; set; }
        public int FishingLevel { get; set; }
        public int FishingXP { get; set; }
        public List<InventorySlot> WarehouseStorage { get; set; }
        public CharacterAppearance PlayerAppearance { get; set; }
        public StoryProgressData StoryProgress { get; set; }
        public QuestCampaignData QuestCampaign { get; set; }
        public List<string> UnlockedRecipes { get; set; }
        public List<PlacedObject> PlacedObjects { get; set; }
        public List<ModularPiece> ModularPieces { get; set; }
        public HouseConstructionData HouseConstruction { get; set; }
        public List<SkillRecord> SkillsData { get; set; }
        public bool MasterUnlockActivated { get; set; }
        public List<GroundedArrow> GroundedArrows { get; set; }
        public List<DroppedHuntingItem> DroppedHuntingLoot { get; set; }
        public List<InventorySlot> ShippingBinSlots { get; set; }
        public List<DailyAccountingReport> SalesHistory { get; set; }
        public string LastProcessedShippingDayKey { get; set; }
        public List<WorldGroundItem> GroundItems { get; set; }
        public JaguarEventState JaguarEvent { get; set; }
        public bool IsAdminSave { get; set; }
        public List<InventorySlot> AdminVaultSlots { get; set; }
        public List<PreservedNpcResidence> AdminPreservedNpcResidences { get; set; }
        public List<AdminRecipeOverride> AdminRecipeOverrides { get; set; }
        public GameSettings Settings { get; set; }
    }

    public static class SaveManager
    {
        public static string GetSaveFilePath(string baseDir, string slotId = "savegame")
        {
            string safe = string.IsNullOrEmpty(slotId) ? "savegame" : slotId;
            return Path.Combine(baseDir, "Assets", "Data", safe + ".json");
        }

        public static string GetSettingsPath(string baseDir)
        {
            return Path.Combine(baseDir, "Assets", "Data", "settings.json");
        }

        public static bool HasSaveFile(string baseDir, string slotId = "savegame")
        {
            return File.Exists(GetSaveFilePath(baseDir, slotId));
        }

        public static void SaveSettings(string baseDir, GameSettings settings)
        {
            try
            {
                JavaScriptSerializer s = new JavaScriptSerializer();
                string p = GetSettingsPath(baseDir);
                Directory.CreateDirectory(Path.GetDirectoryName(p));
                File.WriteAllText(p, s.Serialize(settings), Encoding.UTF8);
            }
            catch { }
        }

        public static GameSettings LoadSettings(string baseDir)
        {
            try
            {
                string p = GetSettingsPath(baseDir);
                if (File.Exists(p))
                {
                    JavaScriptSerializer s = new JavaScriptSerializer();
                    GameSettings gs = s.Deserialize<GameSettings>(File.ReadAllText(p, Encoding.UTF8));
                    if (gs != null) return gs;
                }
            }
            catch { }
            return new GameSettings();
        }

        public static List<SaveSlotSummary> ListSaveSlots(string baseDir)
        {
            List<SaveSlotSummary> result = new List<SaveSlotSummary>();
            try
            {
                string dir = Path.Combine(baseDir, "Assets", "Data");
                if (!Directory.Exists(dir)) return result;

                JavaScriptSerializer ser = new JavaScriptSerializer { MaxJsonLength = int.MaxValue };
                string[] seasonNames = { "Primavera", "Verão", "Outono", "Inverno" };

                foreach (string file in Directory.GetFiles(dir, "*.json"))
                {
                    string fname = Path.GetFileNameWithoutExtension(file);
                    if (string.Equals(fname, "settings", StringComparison.OrdinalIgnoreCase)
                        || string.Equals(fname, "update_state", StringComparison.OrdinalIgnoreCase)
                        || string.Equals(fname, "save_admin", StringComparison.OrdinalIgnoreCase)) continue;
                    try
                    {
                        GameSaveData d = ser.Deserialize<GameSaveData>(File.ReadAllText(file, Encoding.UTF8));
                        if (d == null || d.Day <= 0 || d.IsAdminSave) continue;
                        int mins = (int)(d.PlayTimeSeconds / 60f);
                        int secs = (int)(d.PlayTimeSeconds % 60f);
                        result.Add(new SaveSlotSummary
                        {
                            SlotId = fname,
                            DisplayName = string.IsNullOrEmpty(d.SlotName) ? ("Fazenda de " + (d.PlayerName ?? "Luan") + " (" + fname + ")") : d.SlotName,
                            Day = d.Day,
                            SeasonName = seasonNames[Math.Max(0, Math.Min(3, d.Season))],
                            Year = Math.Max(1, d.Year),
                            Gold = d.PlayerGold,
                            FormattedPlayTime = string.Format("{0:00}m {1:00}s", mins, secs)
                        });
                    }
                    catch { }
                }
            }
            catch { }
            return result;
        }

        public static bool SaveGame(
            string baseDir,
            PlayerController player,
            string currentBiome,
            TimeSystem time,
            InventorySystem inv,
            FarmingSystem farm,
            MiningSystem mine,
            ResourceSystem resources = null,
            NPCSystem npcs = null,
            AnimalManager animals = null,
            FishCatalog fishCatalog = null,
            GameSettings settings = null,
            float playTimeSeconds = 0f,
            string slotId = "savegame",
            StoryManager story = null,
            CraftingSystem crafting = null,
            MasonryAndPlacementSystem placed = null,
            HouseConstructionSystem house = null,
            ModularBuildingSystem modular = null,
            SkillSystem skills = null,
            BowAndArrowSystem bow = null,
            ShippingBinSystem shipping = null,
            WorldGroundItemSystem groundItems = null,
            AdminModeSystem admin = null,
            QuestManager quests = null,
            AmazonianWildlifeSystem wildlife = null)
        {
            try
            {
                GameSaveData data = new GameSaveData
                {
                    SlotName = (admin != null && admin.IsActive ? "[ADMIN] " : "") + "Fazenda de " + player.Name,
                    PlayTimeSeconds = playTimeSeconds,
                    SelectedCharacterId = string.IsNullOrEmpty(player.SelectedCharacterId) ? "char_lanita" : player.SelectedCharacterId,
                    PlayerName = player.Name,
                    PlayerX = player.X,
                    PlayerY = player.Y,
                    PlayerEnergy = player.Energy,
                    PlayerHealth = player.Health,
                    PlayerHunger = player.Hunger,
                    PlayerThirst = player.Thirst,
                    PlayerGold = player.Gold,
                    PlayerLevel = Math.Max(1, player.PlayerLevel),
                    PlayerXP = Math.Max(0, player.PlayerXP),
                    CurrentBiome = currentBiome,
                    Day = time.Day,
                    Season = (int)time.CurrentSeason,
                    Year = time.Year,
                    Hour = time.Hour,
                    Minute = time.Minute,
                    Weather = (int)time.Weather,
                    WateringCanWater = inv.WateringCanWater,
                    CanteenWater = player.CanteenWater,
                    DeepestMineFloor = mine.DeepestFloorReached,
                    InventorySlots = new List<InventorySlot>(inv.Slots),
                    FarmTiles = new List<FarmTileData>(farm.Tiles.Values),
                    IrrigationDitches = (farm.Irrigation != null) ? new List<IrrigationDitchTile>(farm.Irrigation.Ditches.Values) : null,
                    SurfaceNodes = resources != null ? new List<ResourceNode>(resources.Nodes) : null,
                    NpcRecords = npcs != null ? npcs.ExportSaveRecords() : null,
                    Animals = animals != null ? new List<AnimalData>(animals.Animals) : null,
                    FishCatalogEntries = fishCatalog != null ? fishCatalog.ExportEntries() : null,
                    FishingLevel = fishCatalog != null ? fishCatalog.FishingLevel : 1,
                    FishingXP = fishCatalog != null ? fishCatalog.FishingXP : 0,
                    PlayerAppearance = player.Appearance != null ? player.Appearance.Clone() : CharacterAppearance.CreateDefault(),
                    StoryProgress = story != null ? story.Progress : new StoryProgressData { IntroCompleted = true, AntonioMet = true },
                    QuestCampaign = quests != null ? quests.ExportData() : null,
                    UnlockedRecipes = crafting != null ? new List<string>(crafting.UnlockedRecipeIds) : null,
                    PlacedObjects = placed != null ? new List<PlacedObject>(placed.PlacedObjects) : null,
                    ModularPieces = modular != null ? new List<ModularPiece>(modular.Pieces) : null,
                    HouseConstruction = house != null ? house.Data : null,
                    SkillsData = skills != null ? new List<SkillRecord>(skills.Skills) : null,
                    MasterUnlockActivated = skills != null && skills.MasterUnlockActivated,
                    GroundedArrows = bow != null ? new List<GroundedArrow>(bow.GroundedArrows) : null,
                    DroppedHuntingLoot = bow != null ? new List<DroppedHuntingItem>(bow.DroppedLoot) : null,
                    ShippingBinSlots = shipping != null ? new List<InventorySlot>(shipping.Slots) : null,
                    SalesHistory = shipping != null ? new List<DailyAccountingReport>(shipping.SalesHistory) : null,
                    LastProcessedShippingDayKey = shipping != null ? shipping.LastProcessedDayKey : "",
                    GroundItems = groundItems != null ? new List<WorldGroundItem>(groundItems.Items) : null,
                    JaguarEvent = wildlife != null ? wildlife.Jaguar : null,
                    IsAdminSave = admin != null && admin.IsActive,
                    AdminVaultSlots = (admin != null && admin.IsActive) ? new List<InventorySlot>(admin.AdminVault) : null,
                    AdminRecipeOverrides = (admin != null && admin.IsActive) ? new List<AdminRecipeOverride>(admin.RecipeOverrides) : null,
                    AdminPreservedNpcResidences = (admin != null && admin.IsActive) ? new List<PreservedNpcResidence>(admin.PreservedNpcResidences) : null,
                    Settings = settings
                };

                JavaScriptSerializer serializer = new JavaScriptSerializer { MaxJsonLength = int.MaxValue };
                string json = serializer.Serialize(data);
                string path = GetSaveFilePath(baseDir, slotId);
                Directory.CreateDirectory(Path.GetDirectoryName(path));
                // Atomic safe write (.tmp -> replace) to prevent save corruption on mobile/desktop interruption!
                string tmpPath = path + ".tmp";
                File.WriteAllText(tmpPath, json, Encoding.UTF8);
                File.Copy(tmpPath, path, true);
                try { File.Delete(tmpPath); } catch { }
                if (settings != null) SaveSettings(baseDir, settings);
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro ao salvar: " + ex.Message);
                return false;
            }
        }

        public static bool LoadGame(
            string baseDir,
            PlayerController player,
            out string loadedBiome,
            out float loadedPlayTimeSeconds,
            TimeSystem time,
            InventorySystem inv,
            FarmingSystem farm,
            MiningSystem mine,
            ResourceSystem resources = null,
            NPCSystem npcs = null,
            AnimalManager animals = null,
            FishCatalog fishCatalog = null,
            string slotId = "savegame",
            StoryManager story = null,
            CraftingSystem crafting = null,
            MasonryAndPlacementSystem placed = null,
            HouseConstructionSystem house = null,
            ModularBuildingSystem modular = null,
            SkillSystem skills = null,
            BowAndArrowSystem bow = null,
            ShippingBinSystem shipping = null,
            WorldGroundItemSystem groundItems = null,
            AdminModeSystem admin = null,
            QuestManager quests = null,
            AmazonianWildlifeSystem wildlife = null)
        {
            loadedBiome = "Fazenda";
            loadedPlayTimeSeconds = 0f;
            try
            {
                string path = GetSaveFilePath(baseDir, slotId);
                if (!File.Exists(path)) return false;

                string json = File.ReadAllText(path, Encoding.UTF8);
                JavaScriptSerializer serializer = new JavaScriptSerializer { MaxJsonLength = int.MaxValue };
                GameSaveData data = serializer.Deserialize<GameSaveData>(json);
                if (data == null) return false;

                loadedPlayTimeSeconds = data.PlayTimeSeconds;
                PlayableCharacterDef charDef = !string.IsNullOrEmpty(data.SelectedCharacterId)
                    ? PlayableCharacterCatalog.GetById(data.SelectedCharacterId)
                    : PlayableCharacterCatalog.GetDefaultForLegacySave(data.PlayerName);
                player.SelectedCharacterId = charDef.Id;
                player.Name = string.IsNullOrEmpty(data.PlayerName) ? charDef.Name : data.PlayerName;
                player.Appearance = data.PlayerAppearance != null ? data.PlayerAppearance : CharacterAppearance.CreateDefault();
                player.Appearance.BuildSpriteSetId();
                player.X = data.PlayerX;
                player.Y = data.PlayerY;
                player.Energy = data.PlayerEnergy;
                player.Health = data.PlayerHealth > 0 ? data.PlayerHealth : 100;
                player.Hunger = data.PlayerHunger > 0 ? data.PlayerHunger : 100;
                player.Thirst = data.PlayerThirst > 0 ? data.PlayerThirst : 100;
                player.Gold = data.PlayerGold;
                player.PlayerLevel = data.PlayerLevel > 0 ? Math.Min(PlayerController.MaxPlayerLevel, data.PlayerLevel) : 1;
                player.PlayerXP = Math.Max(0, data.PlayerXP);
                loadedBiome = string.IsNullOrEmpty(data.CurrentBiome) ? "Fazenda" : data.CurrentBiome;

                time.Day = data.Day;
                time.CurrentSeason = (Season)data.Season;
                time.Year = data.Year;
                time.Hour = data.Hour;
                time.Minute = data.Minute;
                time.SyncFromHourMinute();
                time.Weather = (WeatherType)data.Weather;

                inv.ClearAllSlots();
                inv.WateringCanWater = data.WateringCanWater;
                player.CanteenWater = Math.Max(0, Math.Min(PlayerController.MaxCanteenWater, data.CanteenWater));
                mine.DeepestFloorReached = Math.Max(1, data.DeepestMineFloor);

                List<InventorySlot> overflowLegacySlots = new List<InventorySlot>();
                if (data.InventorySlots != null)
                {
                    for (int i = 0; i < data.InventorySlots.Count; i++)
                    {
                        InventorySlot savedSlot = data.InventorySlots[i];
                        if (i < InventorySystem.TotalSlots)
                        {
                            inv.Slots[i] = savedSlot ?? new InventorySlot();
                        }
                        else if (savedSlot != null && !savedSlot.IsEmpty())
                        {
                            // Safe migration for legacy saves with >10 slots: try packing into 0..9 first, else migrate to overflow chest!
                            if (!inv.AddItem(savedSlot.ItemId, savedSlot.Quantity))
                                overflowLegacySlots.Add(savedSlot.Clone());
                        }
                    }
                }

                if (data.FarmTiles != null)
                {
                    farm.Tiles.Clear();
                    foreach (FarmTileData td in data.FarmTiles)
                        farm.Tiles[td.X + "," + td.Y] = td;
                }

                if (farm.Irrigation != null)
                {
                    farm.Irrigation.Reset();
                    if (data.IrrigationDitches != null)
                    {
                        foreach (IrrigationDitchTile dt in data.IrrigationDitches)
                            farm.Irrigation.Ditches[IrrigationSystem.Key(dt.X, dt.Y)] = dt;
                    }
                }

                if (resources != null && data.SurfaceNodes != null && data.SurfaceNodes.Count > 0)
                {
                    resources.Nodes = data.SurfaceNodes;
                    resources.RebuildGridIndex();
                }

                if (npcs != null)
                {
                    npcs.SyncUnselectedPlayableCharactersAsVillagers(player.SelectedCharacterId);
                    npcs.ImportSaveRecords(data.NpcRecords, time);
                }

                if (animals != null && data.Animals != null && data.Animals.Count > 0)
                {
                    animals.Animals = data.Animals;
                    animals.NormalizeAllAnimalSprites();
                    animals.AlignAllAnimalsToGrid(null, resources);
                }

                if (fishCatalog != null)
                    fishCatalog.ImportEntries(data.FishCatalogEntries, data.FishingLevel, data.FishingXP);

                if (story != null)
                {
                    story.Progress = data.StoryProgress != null
                        ? data.StoryProgress
                        : new StoryProgressData { IntroCompleted = true, introducao_destrocos_concluida = true, AntonioMet = true, StarterToolsDelivered = true, TutorialStep = 7 };
                    story.EnsureListsInitialized();
                    // Migração segura para saves antigos sem reiniciar a introdução
                    if (story.Progress.IntroCompleted && !story.Progress.introducao_destrocos_concluida)
                        story.Progress.introducao_destrocos_concluida = true;
                    if (story.Progress.RememberedOwnName && !story.Progress.nome_recuperado_na_vila)
                        story.Progress.nome_recuperado_na_vila = true;
                    // Legacy save migration: if the player already had all 4 tools in an old save, mark StarterToolsDelivered so NPCs don't re-deliver them.
                    if (story.Progress.DeliveredNpcToolIds.Count == 0 && inv.GetItemCount("tool_picareta") > 0 && inv.GetItemCount("tool_machado") > 0)
                        story.Progress.StarterToolsDelivered = true;
                }
                if (quests != null)
                {
                    if (data.QuestCampaign != null)
                        quests.ImportData(data.QuestCampaign);
                    else
                        quests.ResetForNewGame();
                }
                if (crafting != null && data.UnlockedRecipes != null)
                {
                    foreach (string rid in data.UnlockedRecipes)
                        crafting.UnlockedRecipeIds.Add(rid);
                }
                if (placed != null)
                {
                    placed.PlacedObjects = data.PlacedObjects ?? new List<PlacedObject>();
                    foreach (PlacedObject po in placed.PlacedObjects)
                        if (po.IsContainer) po.EnsureContainerSlots();

                    // If legacy save had >10 slots that overflowed, safely store them in a Migration Chest on the farm without deleting anything!
                    if (overflowLegacySlots.Count > 0)
                    {
                        PlacedObject migChest = new PlacedObject
                        {
                            Id = "mig_chest_" + Guid.NewGuid().ToString("N").Substring(0, 6),
                            ItemId = "item_bau",
                            Name = "Baú de Migração (Itens Excedentes)",
                            SpriteKey = "Casa_Player/bau_vendas.png",
                            Biome = "Fazenda",
                            TileX = 15,
                            TileY = 9,
                            BlocksMovement = true,
                            IsContainer = true
                        };
                        migChest.EnsureContainerSlots();
                        for (int m = 0; m < overflowLegacySlots.Count && m < migChest.ContainerSlots.Count; m++)
                            migChest.ContainerSlots[m] = overflowLegacySlots[m];
                        placed.PlacedObjects.Add(migChest);
                    }
                }
                if (house != null)
                {
                    house.Data = data.HouseConstruction ?? new HouseConstructionData();
                    house.IsInPlacementMode = false;
                }
                if (modular != null && data.ModularPieces != null && data.ModularPieces.Count > 0)
                {
                    modular.Pieces = data.ModularPieces;
                    modular.RebuildIndex();
                }
                if (skills != null)
                {
                    skills.MasterUnlockActivated = data.MasterUnlockActivated;
                    if (data.SkillsData != null && data.SkillsData.Count > 0)
                        skills.Skills = data.SkillsData;
                }
                if (bow != null)
                {
                    bow.CancelBowDraw();
                    bow.ActiveProjectiles.Clear();
                    bow.GroundedArrows.Clear();
                    if (data.GroundedArrows != null) bow.GroundedArrows.AddRange(data.GroundedArrows);
                    bow.DroppedLoot.Clear();
                    if (data.DroppedHuntingLoot != null) bow.DroppedLoot.AddRange(data.DroppedHuntingLoot);
                }
                if (shipping != null)
                {
                    shipping.ClearAll();
                    shipping.LastProcessedDayKey = data.LastProcessedShippingDayKey ?? "";
                    if (data.ShippingBinSlots != null)
                    {
                        for (int si = 0; si < ShippingBinSystem.BinSlotCount && si < data.ShippingBinSlots.Count; si++)
                            shipping.Slots[si] = data.ShippingBinSlots[si] ?? new InventorySlot();
                    }
                    if (data.SalesHistory != null)
                        shipping.SalesHistory.AddRange(data.SalesHistory);
                }
                if (groundItems != null)
                {
                    groundItems.Items.Clear();
                    if (data.GroundItems != null)
                        groundItems.Items.AddRange(data.GroundItems);
                }
                if (wildlife != null)
                {
                    if (data.JaguarEvent != null) wildlife.Jaguar = data.JaguarEvent;
                    else wildlife.Jaguar = new JaguarEventState();
                }
                if (admin != null)
                {
                    admin.ResetForNormalSave();
                    if (crafting != null)
                        crafting.LoadRecipes(baseDir);
                }
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro ao carregar save: " + ex.Message);
                return false;
            }
        }
    }
}
