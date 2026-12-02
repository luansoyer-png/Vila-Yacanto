using System;
using System.Collections.Generic;
using VilaYacanto.Cheats;
using VilaYacanto.Festivals;
using VilaYacanto.Inventory;
using VilaYacanto.Social;
using VilaYacanto.Temple;

namespace VilaYacanto.Story
{
    [Serializable]
    public class PendingRewardEntry
    {
        public string ItemId { get; set; }
        public int Quantity { get; set; }
        public string SourceLabel { get; set; }
    }

    [Serializable]
    public class StoryProgressData
    {
        public bool IntroCompleted { get; set; }
        public bool introducao_destrocos_concluida { get; set; }
        public bool nome_recuperado_na_vila { get; set; }
        public bool AntonioMet { get; set; }
        public bool AntonioTentUnlocked { get; set; }
        public bool MineEntranceUnblocked { get; set; }
        public bool MountainEntranceUnblocked { get; set; }
        public bool RememberedOwnName { get; set; }
        public bool StarterToolsDelivered { get; set; }
        public int TutorialStep { get; set; } // 0=Andar, 1=Falar com Antônio, 2=Abrir Mochila [I], 3=Coletar Recurso, 4=Usar Ferramenta, 5=Plantar/Regar, 6=Construir Abrigo, 7=Concluído
        public bool ShelterBuilt { get; set; }
        public List<string> CluesFound { get; set; }
        public List<string> DiscoveredBiomes { get; set; }
        public List<string> DiscoveredItems { get; set; }
        public List<string> DiscoveredCreatures { get; set; }
        public List<string> TalkedNpcIds { get; set; }
        public List<string> DeliveredNpcToolIds { get; set; }
        public List<PendingRewardEntry> PendingRewards { get; set; }
        public int PauBrasilCollectedToday { get; set; }

        // Memória e progressão dos NPCs de Vila Yacanto (v2.2.0)
        public bool AntonioActiveEncounterCompleted { get; set; }
        public List<string> NpcMemoryFlags { get; set; }
        public List<string> TaughtCulinaryRecipes { get; set; }
        public int YtaloSeaDreamStage { get; set; }
        public List<string> UnlockedTattoos { get; set; }
        public string AppliedTattooId { get; set; }
        public List<string> WagnerFieldNotes { get; set; }
        public int DaniloTrainingStage { get; set; }
        public List<string> UnlockedCombatTechniques { get; set; }
        public int LuanStoriesHeard { get; set; }

        // Sistema de Magia da Floresta, Encontro com Iara e História de Tupã (v2.3.0)
        public bool IaraMet { get; set; }
        public bool MagicUnlocked { get; set; }
        public List<string> UnlockedMagicPowers { get; set; }
        public string SelectedMagicPowerId { get; set; }
        public int SavedMagicEnergy { get; set; }
        public int MaxMagicEnergy { get; set; }
        public int ForestBalanceQuestStage { get; set; }
        public int VendavalCastCount { get; set; }
        public int VendavalCreaturesHit { get; set; }
        public int TupaSignsInvestigated { get; set; }

        // Templo Asteca dos Dez Altares, Caipora, Barco e Restauração do P-32 (v3.0.0)
        public List<AltarSaveRecord> AltarRecords { get; set; }
        public List<string> CompletedCaiporaEvents { get; set; }
        public bool Altar1FertileAreaUnlocked { get; set; }
        public bool BoatRestored { get; set; }
        public bool Altar3AncientForestUnlocked { get; set; }
        public bool Altar4DeepMineUnlocked { get; set; }
        public bool Altar5AncientForgeUnlocked { get; set; }
        public bool FarmProtectedByCaipora { get; set; }
        public bool Altar7LibraryUnlocked { get; set; }
        public bool Altar8MoonRealmUnlocked { get; set; }
        public bool Altar9FourSeasonsUnlocked { get; set; }
        public bool CaiporaSealGranted { get; set; }
        public bool PlaneP32Restored { get; set; }
        public string SavedBoatBiome { get; set; }
        public float SavedBoatX { get; set; }
        public float SavedBoatY { get; set; }

        // Adendo — Encontro com Iara na Entrada do Templo dos Dez Altares (v3.0.1)
        public bool IaraTempleIntroCompleted { get; set; }
        public bool TempleDiscovered { get; set; }
        public bool TempleMapMarked { get; set; }
        public int LastCompletedAltarNumber { get; set; }

        // Sistema Social Inteligente Universal (Memória, Presentes e Preferências Descobertas — v3.1.0)
        public List<NPCMemoryRecord> NpcMemories { get; set; }

        // Sistema de 8 Festividades Brasileiras (v3.2.0)
        public FestivalSaveData Festivals { get; set; }

        // Sistema de Cheats e Comandos Secretos (v4.0.0)
        public CheatStateData Cheats { get; set; }

        public StoryProgressData()
        {
            IntroCompleted = false;
            introducao_destrocos_concluida = false;
            nome_recuperado_na_vila = false;
            AntonioMet = false;
            RememberedOwnName = false;
            StarterToolsDelivered = false;
            TutorialStep = 0;
            ShelterBuilt = false;
            CluesFound = new List<string>();
            DiscoveredBiomes = new List<string> { "Fazenda" };
            DiscoveredItems = new List<string>();
            DiscoveredCreatures = new List<string>();
            TalkedNpcIds = new List<string>();
            DeliveredNpcToolIds = new List<string>();
            PendingRewards = new List<PendingRewardEntry>();
            PauBrasilCollectedToday = 0;
            AntonioActiveEncounterCompleted = false;
            NpcMemoryFlags = new List<string>();
            TaughtCulinaryRecipes = new List<string>();
            YtaloSeaDreamStage = 0;
            UnlockedTattoos = new List<string>();
            AppliedTattooId = "";
            WagnerFieldNotes = new List<string>();
            DaniloTrainingStage = 0;
            UnlockedCombatTechniques = new List<string>();
            LuanStoriesHeard = 0;
            IaraMet = false;
            MagicUnlocked = false;
            UnlockedMagicPowers = new List<string>();
            SelectedMagicPowerId = "magic_vendaval";
            SavedMagicEnergy = 100;
            MaxMagicEnergy = 100;
            ForestBalanceQuestStage = 0;
            VendavalCastCount = 0;
            VendavalCreaturesHit = 0;
            TupaSignsInvestigated = 0;
            AltarRecords = new List<AltarSaveRecord>();
            CompletedCaiporaEvents = new List<string>();
            SavedBoatBiome = "Praia";
            SavedBoatX = 16.0f;
            SavedBoatY = 23.0f;
            NpcMemories = new List<NPCMemoryRecord>();
            Festivals = new FestivalSaveData();
        }
    }

    public class StoryManager
    {
        public const int MaxPauBrasilPerDay = 2;
        public StoryProgressData Progress { get; set; }

        public StoryManager()
        {
            Progress = new StoryProgressData();
        }

        public void ResetForNewGame()
        {
            Progress = new StoryProgressData();
        }

        public void ResetDailyPauBrasilLimit()
        {
            if (Progress != null)
                Progress.PauBrasilCollectedToday = 0;
        }

        public void RecordCreatureDiscovered(string creatureId)
        {
            if (Progress == null || string.IsNullOrEmpty(creatureId)) return;
            if (Progress.DiscoveredCreatures == null) Progress.DiscoveredCreatures = new List<string>();
            if (!Progress.DiscoveredCreatures.Contains(creatureId))
                Progress.DiscoveredCreatures.Add(creatureId);
        }

        public bool IsCreatureDiscovered(string creatureId)
        {
            if (Progress == null || Progress.DiscoveredCreatures == null) return false;
            return Progress.DiscoveredCreatures.Contains(creatureId);
        }

        public int GetRemainingPauBrasilToday()
        {
            if (Progress == null) return MaxPauBrasilPerDay;
            return Math.Max(0, MaxPauBrasilPerDay - Math.Max(0, Progress.PauBrasilCollectedToday));
        }

        /// <summary>
        /// Enforces the global daily limit of 2 units of Pau-Brasil wood per in-game day across all trees in the world.
        /// Counts ONLY wood effectively obtained into the player's inventory!
        /// </summary>
        public bool TryCollectPauBrasilWood(InventorySystem inv, int requestedAmount, out int collectedNow, out string message)
        {
            collectedNow = 0;
            message = "";
            if (inv == null || requestedAmount <= 0)
                return false;

            int remaining = GetRemainingPauBrasilToday();
            if (remaining <= 0)
            {
                message = "Limite diário atingido (2/2 unidades hoje)! O Pau-Brasil é protegido: nenhuma árvore de Pau-Brasil fornecerá mais madeira até o próximo dia.";
                return false;
            }

            int canAttempt = Math.Min(requestedAmount, remaining);
            for (int i = 0; i < canAttempt; i++)
            {
                if (inv.CanFitItem("madeira_pau_brasil", 1) && inv.AddItem("madeira_pau_brasil", 1))
                {
                    collectedNow++;
                    Progress.PauBrasilCollectedToday++;
                }
                else
                {
                    break;
                }
            }

            if (collectedNow <= 0)
            {
                message = inv.LastFullBackpackMessage ?? "Mochila cheia (20/20 espaços)! Libere espaço antes de recolher madeira de Pau-Brasil.";
                return false;
            }

            RecordItemDiscovery("madeira_pau_brasil");
            message = string.Format("+{0} Madeira de Pau-Brasil recolhida! (Limite diário global: {1}/{2} hoje)",
                collectedNow, Progress.PauBrasilCollectedToday, MaxPauBrasilPerDay);
            return true;
        }

        /// <summary>
        /// Delivers the starter equipment once per new game:
        /// 4 basic farm tools (Picareta, Machado, Enxada, Regador) + 1 Arco Simples + 20 Flechas empilhadas!
        /// Never delivers again on LoadGame!
        /// </summary>
        public bool DeliverStarterTools(InventorySystem inv, out string notification)
        {
            notification = "";
            if (inv == null || Progress.StarterToolsDelivered)
                return false;

            if (inv.GetItemCount("tool_picareta") == 0) inv.AddItem("tool_picareta", 1);
            if (inv.GetItemCount("tool_machado") == 0) inv.AddItem("tool_machado", 1);
            if (inv.GetItemCount("tool_enxada") == 0) inv.AddItem("tool_enxada", 1);
            if (inv.GetItemCount("tool_regador") == 0) inv.AddItem("tool_regador", 1);
            if (inv.GetItemCount("tool_vara_pesca") == 0) inv.AddItem("tool_vara_pesca", 1);
            if (inv.GetItemCount("tool_arco_simples") == 0) inv.AddItem("tool_arco_simples", 1);
            if (inv.GetItemCount("item_flecha") == 0) inv.AddItem("item_flecha", 20);

            Progress.StarterToolsDelivered = true;
            RecordItemDiscovery("tool_picareta");
            RecordItemDiscovery("tool_machado");
            RecordItemDiscovery("tool_enxada");
            RecordItemDiscovery("tool_regador");
            RecordItemDiscovery("tool_vara_pesca");
            RecordItemDiscovery("tool_arco_simples");
            RecordItemDiscovery("item_flecha");
            notification = "Equipamentos iniciais recebidos: Picareta, Machado, Enxada, Regador, Vara de Pesca, 1x Arco Simples e 20x Flechas!";
            return true;
        }

        public void EnsureListsInitialized()
        {
            if (Progress.CluesFound == null) Progress.CluesFound = new List<string>();
            if (Progress.DiscoveredBiomes == null) Progress.DiscoveredBiomes = new List<string> { "Fazenda" };
            if (!Progress.DiscoveredBiomes.Contains("Fazenda")) Progress.DiscoveredBiomes.Add("Fazenda");
            if (Progress.DiscoveredItems == null) Progress.DiscoveredItems = new List<string>();
            if (Progress.TalkedNpcIds == null) Progress.TalkedNpcIds = new List<string>();
            if (Progress.DeliveredNpcToolIds == null) Progress.DeliveredNpcToolIds = new List<string>();
            if (Progress.PendingRewards == null) Progress.PendingRewards = new List<PendingRewardEntry>();
        }

        public static readonly string[] CoreVillagerIds =
        {
            "NPC_01_Ferreiro",
            "NPC_02_Prefeito",
            "NPC_03_Vendedora",
            "NPC_04_Pescador",
            "NPC_05_Mineiro",
            "NPC_06_Agricultora",
            "NPC_07_Carpinteiro",
            "NPC_08_Cozinheira",
            "NPC_09_Artesao",
            "NPC_10_Comerciante",
            "NPC_11_Antonio"
        };

        /// <summary>
        /// Returns a unique introductory dialogue for each Vila Yacanto villager on first meeting,
        /// and delivers profession-specific starter equipment once per new game (or queues in PendingRewards if backpack is full).
        /// </summary>
        public bool TryProcessFirstMeetingAndEquipment(
            string npcId,
            InventorySystem inv,
            out string introDialogue,
            out List<string> deliveredItemIds,
            out List<string> pendingItemIds)
        {
            EnsureListsInitialized();
            introDialogue = "";
            deliveredItemIds = new List<string>();
            pendingItemIds = new List<string>();
            if (string.IsNullOrEmpty(npcId)) return false;

            bool firstTalk = !Progress.TalkedNpcIds.Contains(npcId);
            bool alreadyDelivered = Progress.DeliveredNpcToolIds.Contains(npcId) || Progress.StarterToolsDelivered;

            // Reação individual de cada morador à queda do avião P-32 + apresentação + entrega única de ferramentas
            switch (npcId)
            {
                case "NPC_01_Ferreiro":
                    introDialogue = "Céus! Você é quem estava naquele avião P-32 que caiu perto da mata?! Eu ouvi o estrondo da minha forja! Você está ferido? Não lembra de onde veio? ...Sou Bastião, o Ferreiro de Vila Yacanto. Tome esta Picareta Básica para se virar por aqui — e cuidado: quando o sol desaparece, a mata deixa de ser um lugar seguro.";
                    break;
                case "NPC_06_Agricultora":
                    introDialogue = "Meu Deus, você sobreviveu à queda daquele avião?! Eu vi a fumaça subindo atrás das árvores e corri para rezar por quem estivesse lá dentro! Como você está? Não se lembra de nada mesmo? Eu sou a Clara, agricultora do vale. Fique com esta Enxada Básica e este Regador Básico — recomeçar pela terra vai te ajudar a acalmar a mente.";
                    break;
                case "NPC_07_Carpinteiro":
                    introDialogue = "Ei, devagar aí! Então foi você quem caiu com aquele P-32... O barulho sacudiu até as vigas da minha oficina! Quem é você e de onde veio? Memória apagada, é? ...Bem, sou Seu Bento, carpinteiro da vila. Vou confiar em você: leve este Machado Básico para cortar madeira e erguer um abrigo seguro antes do anoitecer.";
                    break;
                case "NPC_04_Pescador":
                    introDialogue = "Eita! Você saiu inteiro daquele avião que despencou sobre a mata?! Eu estava na beira do rio quando vi a aeronave passar soltando fumaça! Está machucado? Não lembra nem de onde vinha? Sou o Velho Mateus, pescador destas águas. Pegue esta Vara de Pesca para garantir seu sustento — e escute: não se aventure pela floresta durante a noite. Existem coisas antigas vivendo por lá.";
                    break;
                case "NPC_11_Antonio":
                    Progress.AntonioMet = true;
                    Progress.AntonioTentUnlocked = true;
                    introDialogue = "Rapaz! Ainda bem que encontrei você! Eu estava acampando ali perto do local onde aquele avião caiu. Quando ouvi o barulho da queda, tomei um susto danado e saí correndo! Depois que a poeira baixou, resolvi procurar por sobreviventes e encontrei você. Pode ficar tranquilo: tenho uma barraca montada na fazenda — você pode dormir nela enquanto não encontra outro lugar! Ah, e mais uma coisa: a terra perto de onde o avião caiu é extremamente nutritiva! Se preparar aquela área, terá uma plantação muito produtiva. Leve este Arco Simples e 20 Flechas para se proteger!";
                    break;
                case "NPC_02_Prefeito":
                    introDialogue = "Inacreditável... Toda a vila ouviu o estrondo do avião caindo! Você está bem? De onde veio? ...Entendo, a queda apagou suas lembranças. Sou Dom Ramiro, prefeito de Vila Yacanto. Enquanto recupera sua memória, nossa comunidade vai te acolher. Converse com os outros moradores para receber suas ferramentas e lembre-se: à noite, mantenha sua fazenda iluminada!";
                    break;
                case "NPC_03_Vendedora":
                    introDialogue = "Nossa! Foi você quem caiu naquele avião?! Eu levei o maior susto aqui no armazém! Você não se machucou? Nem lembra para onde estava indo? Que mistério... Eu sou a Helena, cuido do Armazém e das Sementes da praça. Sempre que precisar de sementes ou vender sua produção, passe aqui!";
                    break;
                case "NPC_05_Mineiro":
                    introDialogue = "Ei, forasteiro... Você é o sobrevivente do avião, certo? Eu estava saindo da serra quando vi a queda. Estranho ninguém saber quem você é ou por que voava sobre Yacanto... Sou Gael, mineiro da vila. Fique atento: há criaturas que vagam por essas terras desde muito antes da existência da nossa vila.";
                    break;
                case "NPC_08_Cozinheira":
                    introDialogue = "Ai, meu filho, que susto você nos deu! Ouvi aquele avião cair e achei que ninguém tivesse escapado! Está com dor? Não lembra de casa? Coitadinho... Eu sou Dona Rosa, a cozinheira da vila. Assim que conseguir acender uma fogueira, prepare comida quente — e nunca fique na floresta depois que escurecer!";
                    break;
                case "NPC_09_Artesao":
                    introDialogue = "Uau, então a história é verdade — alguém sobreviveu à queda do P-32! Você está inteiro? De onde você veio, afinal? Amnésia completa... fascinante e assustador. Sou Tiago, artesão de Vila Yacanto. Quando juntar madeira, argila e cipós, venha aprender artesanato e fazer tochas e fogueiras!";
                    break;
                case "NPC_10_Comerciante":
                    introDialogue = "Ora, ora... Um sobrevivente caído dos céus! Eu ouvi o estrondo lá da estrada e vim correndo ver o que houve. Sem ferimentos graves e sem memória? Em todas as minhas viagens nunca vi nada assim... Sou Zé Viajante, comerciante ambulante. Fique de olhos abertos quando o sol se pôr!";
                    break;
            }

            if (firstTalk)
                RecordTalkedToNpc(npcId);

            if (!alreadyDelivered && inv != null)
            {
                List<KeyValuePair<string, int>> gifts = new List<KeyValuePair<string, int>>();
                string giverName = npcId;
                switch (npcId)
                {
                    case "NPC_01_Ferreiro":
                        giverName = "Ferreiro Bastião";
                        gifts.Add(new KeyValuePair<string, int>("tool_picareta", 1));
                        break;
                    case "NPC_06_Agricultora":
                        giverName = "Agricultora Clara";
                        gifts.Add(new KeyValuePair<string, int>("tool_enxada", 1));
                        gifts.Add(new KeyValuePair<string, int>("tool_regador", 1));
                        break;
                    case "NPC_07_Carpinteiro":
                        giverName = "Carpinteiro Seu Bento";
                        gifts.Add(new KeyValuePair<string, int>("tool_machado", 1));
                        break;
                    case "NPC_04_Pescador":
                        giverName = "Pescador Velho Mateus";
                        gifts.Add(new KeyValuePair<string, int>("tool_vara_pesca", 1));
                        break;
                    case "NPC_11_Antonio":
                        giverName = "Antônio (Guia & Caça)";
                        gifts.Add(new KeyValuePair<string, int>("tool_arco_simples", 1));
                        gifts.Add(new KeyValuePair<string, int>("item_flecha", 20));
                        break;
                }

                if (gifts.Count > 0)
                {
                    Progress.DeliveredNpcToolIds.Add(npcId);
                    for (int i = 0; i < gifts.Count; i++)
                    {
                        string itemId = gifts[i].Key;
                        int qty = gifts[i].Value;
                        if (inv.CanFitItem(itemId, qty) && inv.AddItem(itemId, qty))
                        {
                            deliveredItemIds.Add(itemId);
                            RecordItemDiscovery(itemId);
                        }
                        else
                        {
                            Progress.PendingRewards.Add(new PendingRewardEntry
                            {
                                ItemId = itemId,
                                Quantity = qty,
                                SourceLabel = giverName
                            });
                            pendingItemIds.Add(itemId);
                        }
                    }

                    // Check if all 5 tool-givers delivered
                    if (Progress.DeliveredNpcToolIds.Contains("NPC_01_Ferreiro")
                        && Progress.DeliveredNpcToolIds.Contains("NPC_06_Agricultora")
                        && Progress.DeliveredNpcToolIds.Contains("NPC_07_Carpinteiro")
                        && Progress.DeliveredNpcToolIds.Contains("NPC_04_Pescador")
                        && Progress.DeliveredNpcToolIds.Contains("NPC_11_Antonio"))
                    {
                        Progress.StarterToolsDelivered = true;
                    }
                }
            }

            return firstTalk || deliveredItemIds.Count > 0 || pendingItemIds.Count > 0;
        }

        public int ClaimPendingRewards(InventorySystem inv, out string message)
        {
            EnsureListsInitialized();
            message = "";
            if (inv == null || Progress.PendingRewards.Count == 0) return 0;

            int claimed = 0;
            List<string> names = new List<string>();
            for (int i = Progress.PendingRewards.Count - 1; i >= 0; i--)
            {
                PendingRewardEntry p = Progress.PendingRewards[i];
                if (inv.CanFitItem(p.ItemId, p.Quantity) && inv.AddItem(p.ItemId, p.Quantity))
                {
                    RecordItemDiscovery(p.ItemId);
                    ItemDefinition def = inv.GetItemDef(p.ItemId);
                    names.Add((p.Quantity > 1 ? p.Quantity + "x " : "") + (def != null ? def.Name : p.ItemId));
                    Progress.PendingRewards.RemoveAt(i);
                    claimed++;
                }
            }

            if (claimed > 0)
                message = "Recompensas pendentes resgatadas: " + string.Join(", ", names.ToArray()) + "!";
            else
                message = "Mochila cheia (20/20 espaços)! Libere espaço para resgatar as recompensas pendentes.";
            return claimed;
        }

        public void RecordBiomeVisited(string biome)
        {
            if (string.IsNullOrEmpty(biome)) return;
            EnsureListsInitialized();
            string rootBiome = biome.StartsWith("Casa_", StringComparison.OrdinalIgnoreCase) ? "Vila" : (biome == "Casa" ? "Fazenda" : biome);
            if (!Progress.DiscoveredBiomes.Contains(rootBiome))
                Progress.DiscoveredBiomes.Add(rootBiome);
        }

        public void RecordItemDiscovery(string itemId)
        {
            if (string.IsNullOrEmpty(itemId)) return;
            EnsureListsInitialized();
            if (!Progress.DiscoveredItems.Contains(itemId))
                Progress.DiscoveredItems.Add(itemId);
        }

        public void RecordTalkedToNpc(string npcId)
        {
            if (string.IsNullOrEmpty(npcId)) return;
            EnsureListsInitialized();
            if (!Progress.TalkedNpcIds.Contains(npcId))
                Progress.TalkedNpcIds.Add(npcId);
        }

        public void SyncDiscoveriesFromInventory(InventorySystem inv)
        {
            if (inv == null) return;
            EnsureListsInitialized();
            for (int i = 0; i < InventorySystem.TotalSlots; i++)
            {
                if (!inv.Slots[i].IsEmpty())
                    RecordItemDiscovery(inv.Slots[i].ItemId);
            }
        }

        public bool DiscoverClue(string clueId, out string clueTitle, out string clueDesc)
        {
            clueTitle = "";
            clueDesc = "";
            if (Progress.CluesFound == null) Progress.CluesFound = new List<string>();

            switch (clueId)
            {
                case "clue_registro_p32":
                    clueTitle = "Registro Parcial da Aeronave P-32";
                    clueDesc = "Prefixo parcialmente carbonizado: 'P-32 — Voo fretado noturno'. A origem e o destino estão ilegíveis...";
                    break;
                case "clue_documentos":
                    clueTitle = "Documentos Queimados";
                    clueDesc = "Folhas rasgadas citam uma entrega urgente perto das Serras de Yacanto. Quem mais estava a bordo?";
                    break;
                case "clue_objeto_pessoal":
                    clueTitle = "Objeto Pessoal Misterioso";
                    clueDesc = "Um pequeno pingente metálico encontrado na mala queimada. Você sente uma familiaridade estranha, mas nenhuma lembrança volta.";
                    break;
                default:
                    return false;
            }

            if (Progress.CluesFound.Contains(clueId))
                return false;

            Progress.CluesFound.Add(clueId);
            return true;
        }

        public void NotifyMoved() { if (Progress.TutorialStep == 0) Progress.TutorialStep = 1; }
        public void NotifyTalkedToAntonio() { if (Progress.TutorialStep == 1) Progress.TutorialStep = 2; }
        public void NotifyOpenedInventory() { if (Progress.TutorialStep == 2) Progress.TutorialStep = 3; }
        public void NotifyCollectedResource() { if (Progress.TutorialStep == 3) Progress.TutorialStep = 4; }
        public void NotifyUsedTool() { if (Progress.TutorialStep == 4) Progress.TutorialStep = 5; }
        public void NotifyPlantedOrWatered() { if (Progress.TutorialStep == 5) Progress.TutorialStep = 6; }

        public bool TryBuildShelter(InventorySystem inv)
        {
            if (Progress.ShelterBuilt) return false;
            if (inv.GetItemCount("madeira") >= 15 && inv.GetItemCount("pedra") >= 8)
            {
                inv.RemoveItem("madeira", 15);
                inv.RemoveItem("pedra", 8);
                Progress.ShelterBuilt = true;
                if (Progress.TutorialStep < 7) Progress.TutorialStep = 7;
                return true;
            }
            return false;
        }

        public string GetCurrentObjectiveText(InventorySystem inv)
        {
            if (!Progress.IntroCompleted) return "Prólogo: Um Estranho Começo";
            switch (Progress.TutorialStep)
            {
                case 0: return "Tutorial (1/6): Use [WASD] para caminhar e testar seus movimentos.";
                case 1: return "Tutorial (2/6): Aproxime-se de Antônio e aperte [E] para conversar.";
                case 2: return "Tutorial (3/6): Pressione [I] para abrir seu Inventário.";
                case 3: return "Tutorial (4/6): Colete Madeira ou Pedra usando Machado [3] ou Picareta [4].";
                case 4: return "Tutorial (5/6): Equipe a Enxada [1] e are um pedaço de terra da fazenda.";
                case 5: return "Tutorial (6/6): Plante uma semente [6] e regue com o Regador [2].";
                case 6:
                    int w = inv != null ? inv.GetItemCount("madeira") : 0;
                    int s = inv != null ? inv.GetItemCount("pedra") : 0;
                    return string.Format("Missão: Construir Abrigo ({0}/15 Madeira, {1}/8 Pedra) • Pistas P-32: {2}/3",
                        w, s, Progress.CluesFound != null ? Progress.CluesFound.Count : 0);
                default:
                    return string.Format("Mistério do P-32: {0}/3 pistas investigadas nos destroços",
                        Progress.CluesFound != null ? Progress.CluesFound.Count : 0);
            }
        }
    }
}
