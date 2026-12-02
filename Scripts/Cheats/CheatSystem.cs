using System;
using System.Collections.Generic;
using VilaYacanto.Crafting;
using VilaYacanto.Fishing;
using VilaYacanto.Inventory;
using VilaYacanto.Magic;
using VilaYacanto.Player;
using VilaYacanto.Skills;
using VilaYacanto.Story;

namespace VilaYacanto.Cheats
{
    /// <summary>
    /// Estado persistente dos cheats de Vila Yacanto (salvo dentro de StoryProgressData -> savegame.json).
    /// </summary>
    [Serializable]
    public class CheatStateData
    {
        public bool CreativeMode { get; set; }
        public bool InvincibleMode { get; set; }
        public bool InfiniteMode { get; set; }
        public bool PlantKingUnlocked { get; set; }
        public bool MasterAnglerUnlocked { get; set; }
        public bool MasterSkillsUnlocked { get; set; }
        public int RicoUsesCount { get; set; }
    }

    public class CheatCommandResult
    {
        public bool Success { get; set; }
        public string CommandKey { get; set; }
        public string Message { get; set; }
        public bool ToggledGodInventory { get; set; }
        public bool ExecutedEndOfDay { get; set; }
    }

    public class CheatExecutionContext
    {
        public PlayerController Player;
        public InventorySystem Inventory;
        public CraftingSystem Crafting;
        public SkillSystem Skills;
        public FishCatalog FishCatalog;
        public ForestMagicSystem Magic;
        public StoryManager Story;
        public Action EndDayAndSaveCallback;
    }

    /// <summary>
    /// Gerenciador central dos 9 comandos secretos de Vila Yacanto (PC e Android):
    /// rico, criativo, invencivel, mestre, reidasplantas, pescador, ateamanha, infinito, deus.
    /// </summary>
    public class CheatManager
    {
        public static Action<Action<string>> AndroidCheatPromptLauncher;

        public bool IsConsoleOpen { get; set; }
        public string ConsoleInput { get; set; }
        public string LastFeedback { get; set; }
        public bool LastFeedbackIsError { get; set; }

        // Estado da interface especial do Inventário Secreto (comando DEUS)
        public bool IsGodInventoryOpen { get; set; }
        public string GodSearchText { get; set; }
        public int GodCategoryFilter { get; set; } // 0=Todos, 1=Ferramentas, 2=Armas, 3=Sementes, 4=Alimentos, 5=Peixes, 6=Materiais, 7=Construção/Decoração
        public int GodPage { get; set; }
        public int GodQuantityIndex { get; set; } // 0->1, 1->5, 2->10, 3->25, 4->99
        public string GodSelectedItemId { get; set; }
        public string GodStatusMessage { get; set; }

        public static readonly int[] GodQuantities = { 1, 5, 10, 25, 99 };
        public static readonly string[] GodCategoryNames =
        {
            "Todos", "Ferramentas", "Armas", "Sementes", "Alimentos", "Peixes", "Materiais", "Construção"
        };

        public CheatManager()
        {
            ConsoleInput = "";
            LastFeedback = "";
            GodSearchText = "";
            GodStatusMessage = "";
            GodSelectedItemId = "";
            GodQuantityIndex = 0;
        }

        public static CheatStateData GetState(StoryManager story)
        {
            if (story == null || story.Progress == null)
                return new CheatStateData();
            if (story.Progress.Cheats == null)
                story.Progress.Cheats = new CheatStateData();
            return story.Progress.Cheats;
        }

        public bool IsCreativeActive(StoryManager story) { return GetState(story).CreativeMode; }
        public bool IsInvincibleActive(StoryManager story) { return GetState(story).InvincibleMode; }
        public bool IsInfiniteActive(StoryManager story) { return GetState(story).InfiniteMode; }
        public bool IsPlantKingUnlocked(StoryManager story) { return GetState(story).PlantKingUnlocked; }
        public bool IsMasterAnglerUnlocked(StoryManager story) { return GetState(story).MasterAnglerUnlocked; }

        public int CurrentGodQuantity
        {
            get { return GodQuantities[Math.Max(0, Math.Min(GodQuantities.Length - 1, GodQuantityIndex))]; }
        }

        public void OpenConsole()
        {
            IsConsoleOpen = true;
            ConsoleInput = "";
        }

        public void CloseConsole()
        {
            IsConsoleOpen = false;
            ConsoleInput = "";
        }

        public void AppendConsoleChar(char ch)
        {
            if (!IsConsoleOpen) return;
            if (ch == '\b')
            {
                if (ConsoleInput.Length > 0)
                    ConsoleInput = ConsoleInput.Substring(0, ConsoleInput.Length - 1);
                return;
            }
            if (!char.IsControl(ch) && ConsoleInput.Length < 36)
                ConsoleInput += ch;
        }

        public void AppendGodSearchChar(char ch)
        {
            if (!IsGodInventoryOpen) return;
            if (ch == '\b')
            {
                if (GodSearchText.Length > 0)
                {
                    GodSearchText = GodSearchText.Substring(0, GodSearchText.Length - 1);
                    GodPage = 0;
                }
                return;
            }
            if (!char.IsControl(ch) && GodSearchText.Length < 28)
            {
                GodSearchText += ch;
                GodPage = 0;
            }
        }

        /// <summary>
        /// Aplica os efeitos contínuos de INVENCIVEL e INFINITO a cada frame sem alterar permanentemente os valores-base.
        /// </summary>
        public void ApplyContinuousEffects(PlayerController player, ForestMagicSystem magic, StoryManager story)
        {
            if (player == null || story == null) return;
            CheatStateData st = GetState(story);
            player.CheatInvincibleActive = st.InvincibleMode;
            player.CheatInfiniteActive = st.InfiniteMode;
            InventorySlot.InfiniteDurabilityActive = st.InfiniteMode;
            FishingController.CheatMasterAnglerUnlocked = st.MasterAnglerUnlocked;
            if (st.InvincibleMode || st.InfiniteMode)
            {
                player.Health = player.MaxHealth;
            }
            if (st.InfiniteMode)
            {
                player.Energy = player.MaxEnergy;
                player.Hunger = player.MaxHunger;
                player.Thirst = player.MaxThirst;
                if (magic != null) magic.RestoreFullMagicEnergy();
            }
        }

        /// <summary>
        /// Executa qualquer um dos 9 comandos secretos sem diferenciar maiúsculas e minúsculas.
        /// </summary>
        public CheatCommandResult ExecuteCommand(string rawInput, CheatExecutionContext ctx)
        {
            string cmd = (rawInput ?? "").Trim().ToLowerInvariant();
            if (cmd.StartsWith("/")) cmd = cmd.Substring(1).Trim();

            CheatStateData st = GetState(ctx != null ? ctx.Story : null);
            CheatCommandResult res = new CheatCommandResult { CommandKey = cmd };

            switch (cmd)
            {
                case "rico":
                    if (ctx != null && ctx.Player != null)
                        ctx.Player.Gold += 50000;
                    st.RicoUsesCount++;
                    res.Success = true;
                    res.Message = "50.000 moedas adicionadas!";
                    break;

                case "criativo":
                    st.CreativeMode = !st.CreativeMode;
                    res.Success = true;
                    res.Message = st.CreativeMode ? "Modo criativo ativado!" : "Modo criativo desativado!";
                    break;

                case "invencivel":
                    st.InvincibleMode = !st.InvincibleMode;
                    if (ctx != null && ctx.Player != null)
                    {
                        ctx.Player.CheatInvincibleActive = st.InvincibleMode;
                        if (st.InvincibleMode) ctx.Player.Health = ctx.Player.MaxHealth;
                    }
                    res.Success = true;
                    res.Message = st.InvincibleMode ? "Você agora é imortal!" : "Modo invencível desativado!";
                    break;

                case "mestre":
                    st.MasterSkillsUnlocked = true;
                    if (ctx != null && ctx.Skills != null)
                    {
                        ctx.Skills.MasterUnlockActivated = true;
                        int maxXp = SkillSystem.LevelThresholds[SkillSystem.MaxLevel - 1];
                        foreach (SkillType skillType in Enum.GetValues(typeof(SkillType)))
                        {
                            SkillRecord rec = ctx.Skills.GetRecord(skillType);
                            rec.Level = SkillSystem.MaxLevel;
                            if (rec.TotalXP < maxXp) rec.TotalXP = maxXp;
                        }
                    }
                    if (ctx != null && ctx.Crafting != null && ctx.Crafting.Recipes != null)
                    {
                        for (int i = 0; i < ctx.Crafting.Recipes.Count; i++)
                            ctx.Crafting.UnlockedRecipeIds.Add(ctx.Crafting.Recipes[i].Id);
                    }
                    res.Success = true;
                    res.Message = "Todas as habilidades foram maximizadas!";
                    break;

                case "reidasplantas":
                    st.PlantKingUnlocked = true;
                    res.Success = true;
                    res.Message = "Todos os produtos agrícolas foram liberados!";
                    break;

                case "pescador":
                    st.MasterAnglerUnlocked = true;
                    FishingController.CheatMasterAnglerUnlocked = true;
                    if (ctx != null && ctx.FishCatalog != null)
                    {
                        for (int i = 0; i < FishDatabase.AllSpecies.Count; i++)
                        {
                            FishSpeciesDef f = FishDatabase.AllSpecies[i];
                            bool isNew;
                            ctx.FishCatalog.RecordCatch(f.Id, f.MaxWeightKg, out isNew);
                        }
                    }
                    res.Success = true;
                    res.Message = "Todos os peixes foram desbloqueados!";
                    break;

                case "ateamanha":
                    if (ctx != null && ctx.EndDayAndSaveCallback != null)
                        ctx.EndDayAndSaveCallback();
                    res.Success = true;
                    res.ExecutedEndOfDay = true;
                    res.Message = "Dia encerrado e progresso salvo!";
                    break;

                case "infinito":
                    st.InfiniteMode = !st.InfiniteMode;
                    if (ctx != null)
                        ApplyContinuousEffects(ctx.Player, ctx.Magic, ctx.Story);
                    res.Success = true;
                    res.Message = st.InfiniteMode ? "Recursos ilimitados ativados!" : "Recursos ilimitados desativados!";
                    break;

                case "deus":
                    IsGodInventoryOpen = !IsGodInventoryOpen;
                    if (IsGodInventoryOpen)
                    {
                        GodPage = 0;
                        GodStatusMessage = "Selecione um item e clique em ADICIONAR AO INVENTÁRIO.";
                    }
                    res.Success = true;
                    res.ToggledGodInventory = true;
                    res.Message = IsGodInventoryOpen ? "Inventário secreto desbloqueado!" : "Inventário secreto fechado.";
                    break;

                default:
                    res.Success = false;
                    res.Message = string.IsNullOrEmpty(cmd)
                        ? "Digite um comando (ex.: rico, criativo, invencivel, mestre, reidasplantas, pescador, ateamanha, infinito, deus)."
                        : string.Format("Comando desconhecido: \"{0}\".", rawInput);
                    break;
            }

            LastFeedback = res.Message;
            LastFeedbackIsError = !res.Success;
            return res;
        }

        /// <summary>
        /// Filtra os itens reais do catálogo oficial do jogo para o Inventário Secreto (DEUS).
        /// </summary>
        public List<ItemDefinition> GetFilteredCatalogItems(InventorySystem inv)
        {
            List<ItemDefinition> result = new List<ItemDefinition>();
            if (inv == null || inv.Catalog == null) return result;

            string q = (GodSearchText ?? "").Trim().ToLowerInvariant();
            foreach (var kv in inv.Catalog)
            {
                ItemDefinition def = kv.Value;
                if (def == null) continue;
                if (!MatchesGodCategory(def, GodCategoryFilter)) continue;
                if (!string.IsNullOrEmpty(q))
                {
                    bool hitName = !string.IsNullOrEmpty(def.Name) && def.Name.ToLowerInvariant().Contains(q);
                    bool hitId = !string.IsNullOrEmpty(def.Id) && def.Id.ToLowerInvariant().Contains(q);
                    if (!hitName && !hitId) continue;
                }
                result.Add(def);
            }
            result.Sort((a, b) => string.Compare(a.Name ?? a.Id, b.Name ?? b.Id, StringComparison.OrdinalIgnoreCase));
            return result;
        }

        private static bool MatchesGodCategory(ItemDefinition def, int filter)
        {
            if (filter <= 0) return true; // Todos
            string id = (def.Id ?? "").ToLowerInvariant();
            switch (filter)
            {
                case 1: // Ferramentas
                    return def.Category == ItemCategory.Tool && !IsWeaponId(id);
                case 2: // Armas
                    return IsWeaponId(id);
                case 3: // Sementes
                    return def.Category == ItemCategory.Seed || id.StartsWith("seed_");
                case 4: // Alimentos / Colheitas / Bebidas
                    return def.Category == ItemCategory.Crop || def.EnergyRestore > 0;
                case 5: // Peixes
                    return def.Category == ItemCategory.Fish || id.StartsWith("peixe_");
                case 6: // Materiais / Recursos
                    return def.Category == ItemCategory.Resource;
                case 7: // Construção / Decoração / Placeable
                    return def.Category == ItemCategory.Placeable
                        || id.StartsWith("mod_") || id.StartsWith("bau_") || id.StartsWith("item_");
                default:
                    return true;
            }
        }

        private static bool IsWeaponId(string lowId)
        {
            return lowId.Contains("facao") || lowId.Contains("espada") || lowId.Contains("lanca")
                || lowId.Contains("arco") || lowId.Contains("flecha") || lowId.Contains("arma");
        }

        /// <summary>
        /// Adiciona o item selecionado do Inventário Secreto (DEUS) ao inventário normal do jogador.
        /// </summary>
        public bool GiveSelectedGodItem(InventorySystem inv, StoryManager story, string itemId, int quantity, out string feedback)
        {
            feedback = "";
            if (inv == null || string.IsNullOrEmpty(itemId))
            {
                feedback = "Selecione um item primeiro.";
                GodStatusMessage = feedback;
                return false;
            }
            ItemDefinition def = inv.GetItemDef(itemId);
            if (def == null)
            {
                feedback = "Item não encontrado no catálogo.";
                GodStatusMessage = feedback;
                return false;
            }
            int qty = def.Stackable ? Math.Max(1, Math.Min(99, quantity)) : 1;
            if (!inv.CanFitItem(def.Id, qty))
            {
                feedback = "Mochila cheia! Libere espaço antes de retirar " + def.Name + ".";
                GodStatusMessage = feedback;
                return false;
            }
            inv.AddItem(def.Id, qty);
            feedback = string.Format("Adicionado à mochila: {0}x {1}!", qty, def.Name);
            GodStatusMessage = feedback;
            return true;
        }
    }
}
