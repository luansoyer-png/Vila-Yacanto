using System;
using System.Collections.Generic;
using System.Drawing;
using VilaYacanto.Inventory;
using VilaYacanto.NPCs;
using VilaYacanto.Story;
using VilaYacanto.Time;

namespace VilaYacanto.Festivals
{
    public enum FestivalId
    {
        None = 0,
        FestivalDasFlores = 1,      // Primavera 1
        PascoaEColheita = 2,        // Primavera 2 (data móvel!)
        CarnavalDaVila = 3,         // Verão 1 (data móvel!)
        FestaDeVeraoERio = 4,       // Verão 2
        FestivalDaColheita = 5,     // Outono 1
        NoiteDoFolclore = 6,        // Outono 2
        FestaJunina = 7,            // Inverno 1
        NatalEReveillon = 8         // Inverno 2 (Natal 24-25 + Réveillon 28)
    }

    public class FestivalDefinition
    {
        public FestivalId Id { get; set; }
        public string Key { get; set; }
        public string Name { get; set; }
        public Season Season { get; set; }
        public bool IsMovableDate { get; set; }
        public int BaseStartDay { get; set; }
        public int DurationDays { get; set; }
        public int ExtraReveillonDay { get; set; } // Para Natal (24-25) + Réveillon (28)
        public float PrepHour { get; set; }
        public float StartHour { get; set; }
        public float PeakHour { get; set; }
        public float EndHour { get; set; }
        public string Location { get; set; }
        public string Description { get; set; }
        public string[] Activities { get; set; }
        public string MusicCueKey { get; set; }
        public Color ThemePrimaryColor { get; set; }
        public Color ThemeAccentColor { get; set; }
        public string Year1RewardItemId { get; set; }
        public string Year2PlusRewardItemId { get; set; }
    }

    public class FestivalCollectibleEgg
    {
        public int Index { get; set; }
        public int TileX { get; set; }
        public int TileY { get; set; }
        public Color EggColor { get; set; }
    }

    public struct FestivalParticle
    {
        public float X;
        public float Y;
        public float Vx;
        public float Vy;
        public float Life;
        public float MaxLife;
        public Color Color;
        public float Size;
    }

    [Serializable]
    public class FestivalSaveData
    {
        public List<string> CompletedEventYears { get; set; }
        public List<string> CompletedActivities { get; set; }
        public List<string> ClaimedRewardKeys { get; set; }
        public List<string> ContestRecords { get; set; }
        public List<int> EasterEggsFoundIndices { get; set; }
        public string ActiveEventDayKey { get; set; }
        public int LastContestBestScore { get; set; }

        public FestivalSaveData()
        {
            CompletedEventYears = new List<string>();
            CompletedActivities = new List<string>();
            ClaimedRewardKeys = new List<string>();
            ContestRecords = new List<string>();
            EasterEggsFoundIndices = new List<int>();
            ActiveEventDayKey = "";
        }
    }

    public class FestivalActivityResult
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public string RewardItemId { get; set; }
        public int Score { get; set; }
    }

    /// <summary>
    /// Motor completo das 8 Festividades Brasileiras de Vila Yacanto (2 por estação, 100% offline).
    /// - Suporta datas móveis reais adaptadas ao calendário anual para Carnaval e Páscoa (sem mudar de estação).
    /// - Reúne fisicamente TODOS os NPCs na Praça/Ruas da Vila em posições exclusivas sem sobreposição.
    /// - Gerencia decorações temporárias, atividades jogáveis, diálogos especiais, partículas/fogos virtuais e recompensas por ano.
    /// </summary>
    public class BrazilianFestivalsSystem
    {
        public List<FestivalDefinition> Catalog { get; private set; }
        public FestivalDefinition ActiveFestival { get; private set; }
        public bool IsReveillonStage { get; private set; }
        public float FestivalAnimPhase { get; private set; }
        public List<FestivalParticle> Particles { get; private set; }
        public List<FestivalCollectibleEgg> EasterEggs { get; private set; }

        private readonly Dictionary<string, PointF> _npcFestivalSpots = new Dictionary<string, PointF>(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<string, string> _npcAmbientChatter = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        private readonly Random _rng = new Random();
        private string _lastAppliedDayKey = "";

        public BrazilianFestivalsSystem()
        {
            Catalog = new List<FestivalDefinition>();
            Particles = new List<FestivalParticle>();
            EasterEggs = new List<FestivalCollectibleEgg>();
            BuildCatalog();
            BuildEasterEggs();
        }

        private void BuildCatalog()
        {
            Catalog.Clear();

            // 1. PRIMAVERA — FESTIVAL DAS FLORES
            Catalog.Add(new FestivalDefinition
            {
                Id = FestivalId.FestivalDasFlores, Key = "fest_flores",
                Name = "Festival das Flores", Season = Season.Primavera, IsMovableDate = false,
                BaseStartDay = 7, DurationDays = 1, PrepHour = 7f, StartHour = 9f, PeakHour = 15f, EndHour = 22f,
                Location = "Praça Central de Vila Yacanto",
                Description = "Celebração da chegada da primavera com arcos floridos, exposição botânica do Wagner, arte da Elisa, receitas florais da Lanita e dança na praça!",
                Activities = new[] { "Concurso de Arranjos Florais", "Exposição Botânica (Wagner)", "Troca de Sementes", "Dança Coletiva" },
                MusicCueKey = "festival_alegre.wav",
                ThemePrimaryColor = Color.FromArgb(235, 112, 168), ThemeAccentColor = Color.FromArgb(118, 224, 134),
                Year1RewardItemId = "coroa_flores", Year2PlusRewardItemId = "vaso_floral_raro"
            });

            // 2. PRIMAVERA — FESTA DE PÁSCOA E COLHEITA (DATA MÓVEL!)
            Catalog.Add(new FestivalDefinition
            {
                Id = FestivalId.PascoaEColheita, Key = "fest_pascoa",
                Name = "Festa de Páscoa e Colheita", Season = Season.Primavera, IsMovableDate = true,
                BaseStartDay = 18, DurationDays = 1, PrepHour = 7f, StartHour = 9f, PeakHour = 14f, EndHour = 21f,
                Location = "Praça Central e Margem do Rio",
                Description = "Páscoa comunitária com caça aos ovos escondidos por Ytalo, chocolates da Lanita, pintura de ovos com Elisa e confraternização de toda a vila!",
                Activities = new[] { "Caça aos 6 Ovos Decorados", "Oficina de Chocolates (Lanita)", "Pintura de Ovos (Elisa)" },
                MusicCueKey = "festival_alegre.wav",
                ThemePrimaryColor = Color.FromArgb(245, 206, 86), ThemeAccentColor = Color.FromArgb(164, 108, 222),
                Year1RewardItemId = "cesta_pascoa", Year2PlusRewardItemId = "chocolate_artesanal"
            });

            // 3. VERÃO — CARNAVAL DA VILA (DATA MÓVEL!)
            Catalog.Add(new FestivalDefinition
            {
                Id = FestivalId.CarnavalDaVila, Key = "fest_carnaval",
                Name = "Carnaval da Vila", Season = Season.Verao, IsMovableDate = true,
                BaseStartDay = 8, DurationDays = 2, PrepHour = 8f, StartHour = 10f, PeakHour = 16f, EndHour = 23.5f,
                Location = "Avenida Principal & Praça Central",
                Description = "Bloco de rua organizado por Luan, desfile de fantasias com Danilo, percussão do Ytalo, pinturas faciais da Elisa, confetes e muita alegria!",
                Activities = new[] { "Desfile de Fantasias", "Concurso de Máscaras", "Bloco de Rua & Percussão" },
                MusicCueKey = "festival_carnaval.wav",
                ThemePrimaryColor = Color.FromArgb(248, 178, 38), ThemeAccentColor = Color.FromArgb(236, 72, 132),
                Year1RewardItemId = "mascara_carnaval", Year2PlusRewardItemId = "tamborim_decorativo"
            });

            // 4. VERÃO — FESTA DE VERÃO E DO RIO
            Catalog.Add(new FestivalDefinition
            {
                Id = FestivalId.FestaDeVeraoERio, Key = "fest_verao_rio",
                Name = "Festa de Verão e do Rio", Season = Season.Verao, IsMovableDate = false,
                BaseStartDay = 22, DurationDays = 1, PrepHour = 7f, StartHour = 9f, PeakHour = 15f, EndHour = 22f,
                Location = "Margem do Rio da Vila & Praça",
                Description = "Celebração das águas e da natureza brasileira com torneio de pesca do Ytalo, concurso culinário de peixes da Lanita e frutas tropicais!",
                Activities = new[] { "Torneio de Pesca (Ytalo)", "Concurso de Pratos com Peixe", "Festival de Frutas Tropicais" },
                MusicCueKey = "festival_alegre.wav",
                ThemePrimaryColor = Color.FromArgb(52, 186, 224), ThemeAccentColor = Color.FromArgb(62, 214, 158),
                Year1RewardItemId = "trofeu_pesca_verao", Year2PlusRewardItemId = "isca_dourada"
            });

            // 5. OUTONO — FESTIVAL DA COLHEITA
            Catalog.Add(new FestivalDefinition
            {
                Id = FestivalId.FestivalDaColheita, Key = "fest_colheita",
                Name = "Festival da Colheita", Season = Season.Outono, IsMovableDate = false,
                BaseStartDay = 10, DurationDays = 1, PrepHour = 7f, StartHour = 9f, PeakHour = 15f, EndHour = 22f,
                Location = "Praça Central de Vila Yacanto",
                Description = "Grande festa rural com exposição de abóboras, milho e grãos, concurso da maior colheita, banquete da Lanita e troca de sementes!",
                Activities = new[] { "Concurso da Maior Colheita", "Banquete Comunitário (Lanita)", "Exposição de Produtos Raros (Luan)" },
                MusicCueKey = "festival_alegre.wav",
                ThemePrimaryColor = Color.FromArgb(218, 122, 42), ThemeAccentColor = Color.FromArgb(236, 188, 62),
                Year1RewardItemId = "trofeu_colheita", Year2PlusRewardItemId = "semente_rara_outono"
            });

            // 6. OUTONO — NOITE DO FOLCLORE BRASILEIRO
            Catalog.Add(new FestivalDefinition
            {
                Id = FestivalId.NoiteDoFolclore, Key = "fest_folclore",
                Name = "Noite do Folclore Brasileiro", Season = Season.Outono, IsMovableDate = false,
                BaseStartDay = 24, DurationDays = 1, PrepHour = 16f, StartHour = 18f, PeakHour = 20.5f, EndHour = 24f,
                Location = "Praça Iluminada com Lanternas",
                Description = "Noite cultural respeitosa dedicada às lendas brasileiras (Curupira, Saci, Boto, Iara e Caipora), distinguindo a ficção do jogo das tradições culturais reais.",
                Activities = new[] { "Contação de Histórias (Seu Antônio & Ytalo)", "Teatro Popular", "Exposição Artística (Elisa)" },
                MusicCueKey = "festival_folclore.wav",
                ThemePrimaryColor = Color.FromArgb(148, 86, 214), ThemeAccentColor = Color.FromArgb(88, 228, 198),
                Year1RewardItemId = "mascara_folclorica", Year2PlusRewardItemId = "livro_lendas_yacanto"
            });

            // 7. INVERNO — FESTA JUNINA DE VILA YACANTO (Destaque São João)
            Catalog.Add(new FestivalDefinition
            {
                Id = FestivalId.FestaJunina, Key = "fest_junina",
                Name = "Festa Junina de Vila Yacanto", Season = Season.Inverno, IsMovableDate = false,
                BaseStartDay = 14, DurationDays = 1, PrepHour = 14f, StartHour = 16f, PeakHour = 20f, EndHour = 24f,
                Location = "Arraiá da Praça Central",
                Description = "Arraiá com bandeirinhas, grande fogueira, balões decorativos seguros sem fogo, comidas típicas (canjica, pamonha, paçoca, quentão sem álcool), quadrilha e pescaria de prendas!",
                Activities = new[] { "Quadrilha Coletiva (Danilo)", "Pescaria de Prendas (Ytalo)", "Barraca Junina (Lanita)", "Correio Elegante" },
                MusicCueKey = "festival_junina.wav",
                ThemePrimaryColor = Color.FromArgb(234, 92, 48), ThemeAccentColor = Color.FromArgb(246, 204, 66),
                Year1RewardItemId = "chapeu_palha_junino", Year2PlusRewardItemId = "bandeirinhas_decorativas"
            });

            // 8. INVERNO — NATAL (24-25) E RÉVEILLON (28) DA VILA
            Catalog.Add(new FestivalDefinition
            {
                Id = FestivalId.NatalEReveillon, Key = "fest_natal_reveillon",
                Name = "Natal e Réveillon da Vila", Season = Season.Inverno, IsMovableDate = false,
                BaseStartDay = 24, DurationDays = 2, ExtraReveillonDay = 28,
                PrepHour = 14f, StartHour = 17f, PeakHour = 22f, EndHour = 24f,
                Location = "Praça Central (Árvore de Natal & Virada)",
                Description = "Encerramento do ano em duas etapas: Ceia Comunitária e Troca de Presentes no Natal (Dias 24–25) e Contagem Regressiva com Fogos Virtuais Seguros no Réveillon (Dia 28)!",
                Activities = new[] { "Ceia Comunitária (Lanita)", "Troca de Presentes", "Contagem Regressiva & Fogos Virtuais" },
                MusicCueKey = "festival_natal.wav",
                ThemePrimaryColor = Color.FromArgb(214, 46, 54), ThemeAccentColor = Color.FromArgb(245, 212, 84),
                Year1RewardItemId = "presente_natal_vila", Year2PlusRewardItemId = "lanterna_ano_novo"
            });
        }

        private void BuildEasterEggs()
        {
            EasterEggs.Clear();
            EasterEggs.Add(new FestivalCollectibleEgg { Index = 0, TileX = 46, TileY = 39, EggColor = Color.HotPink });
            EasterEggs.Add(new FestivalCollectibleEgg { Index = 1, TileX = 58, TileY = 38, EggColor = Color.Gold });
            EasterEggs.Add(new FestivalCollectibleEgg { Index = 2, TileX = 52, TileY = 46, EggColor = Color.LightSkyBlue });
            EasterEggs.Add(new FestivalCollectibleEgg { Index = 3, TileX = 64, TileY = 44, EggColor = Color.LimeGreen });
            EasterEggs.Add(new FestivalCollectibleEgg { Index = 4, TileX = 75, TileY = 42, EggColor = Color.Orange }); // Perto do rio (escondido por Ytalo!)
            EasterEggs.Add(new FestivalCollectibleEgg { Index = 5, TileX = 43, TileY = 45, EggColor = Color.MediumPurple });
        }

        /// <summary>
        /// Calcula a data móvel anual (Carnaval e Páscoa) mantendo-as sempre dentro de suas estações oficiais no calendário de 28 dias!
        /// </summary>
        public static int GetStartDayForYear(FestivalDefinition def, int year)
        {
            if (def == null) return 1;
            if (!def.IsMovableDate) return def.BaseStartDay;

            // Deslocamento cíclico real baseado no ano (ex.: ciclo lunar de 19 anos adaptado ao calendário de 28 dias)
            int lunarShift = ((year * 11 + 3) % 9) - 4; // -4 .. +4 dias
            if (def.Id == FestivalId.CarnavalDaVila)
                return Math.Max(4, Math.Min(14, def.BaseStartDay + lunarShift));
            if (def.Id == FestivalId.PascoaEColheita)
                return Math.Max(14, Math.Min(24, def.BaseStartDay + lunarShift));
            return def.BaseStartDay;
        }

        public FestivalDefinition GetFestivalOnDate(Season season, int day, int year, out bool isReveillonDay)
        {
            isReveillonDay = false;
            for (int i = 0; i < Catalog.Count; i++)
            {
                FestivalDefinition f = Catalog[i];
                if (f.Season != season) continue;
                int start = GetStartDayForYear(f, year);
                if (day >= start && day < start + Math.Max(1, f.DurationDays))
                    return f;
                if (f.ExtraReveillonDay > 0 && day == f.ExtraReveillonDay)
                {
                    isReveillonDay = true;
                    return f;
                }
            }
            return null;
        }

        public List<FestivalDefinition> GetFestivalsForSeason(Season season)
        {
            List<FestivalDefinition> list = new List<FestivalDefinition>();
            for (int i = 0; i < Catalog.Count; i++)
                if (Catalog[i].Season == season) list.Add(Catalog[i]);
            return list;
        }

        public void Update(float dt, TimeSystem time, NPCSystem npcs, StoryManager story, out string announcementBanner)
        {
            announcementBanner = null;
            if (time == null) return;

            FestivalAnimPhase += dt * 3.0f;
            bool revStage;
            FestivalDefinition todayFest = GetFestivalOnDate(time.CurrentSeason, time.Day, time.Year, out revStage);
            float hour = time.GetNormalizedHour24();

            bool isActiveNow = todayFest != null && hour >= todayFest.PrepHour && hour <= todayFest.EndHour;
            if (!isActiveNow)
            {
                if (ActiveFestival != null)
                {
                    // Encerramento: restaura a vila ao estado normal!
                    ActiveFestival = null;
                    IsReveillonStage = false;
                    _npcFestivalSpots.Clear();
                    _npcAmbientChatter.Clear();
                    Particles.Clear();
                }
                return;
            }

            string dayKey = string.Format("A{0}-{1}-D{2}", time.Year, time.CurrentSeason, time.Day);
            bool justStarted = (ActiveFestival == null || ActiveFestival.Id != todayFest.Id || _lastAppliedDayKey != dayKey);
            ActiveFestival = todayFest;
            IsReveillonStage = revStage;

            if (justStarted)
            {
                _lastAppliedDayKey = dayKey;
                string stageTitle = revStage ? "Réveillon da Vila (Virada do Ano)" : todayFest.Name;
                announcementBanner = string.Format("FESTIVIDADE HOJE: {0} na {1}!", stageTitle, todayFest.Location);
                GatherAllNpcsToFestival(npcs, todayFest, revStage);

                if (story != null && story.Progress != null)
                {
                    EnsureFestivalSave(story);
                    if (story.Progress.Festivals.ActiveEventDayKey != dayKey)
                    {
                        story.Progress.Festivals.ActiveEventDayKey = dayKey;
                        story.Progress.Festivals.EasterEggsFoundIndices.Clear();
                    }
                    string evYearKey = todayFest.Key + "_A" + time.Year;
                    if (!story.Progress.Festivals.CompletedEventYears.Contains(evYearKey))
                        story.Progress.Festivals.CompletedEventYears.Add(evYearKey);
                }
            }
            else if (npcs != null)
            {
                // Mantém todos os NPCs reunidos na festa (sem sobreposição e sem voltar à rotina comum durante o evento!)
                KeepNpcsInFestivalPositions(npcs);
            }

            // Partículas festivas (pétalas na Primavera, confetes no Carnaval, fogos virtuais no Réveillon, brasas na Festa Junina!)
            UpdateFestivalParticles(dt, todayFest, revStage);
        }

        /// <summary>
        /// Posiciona TODOS os NPCs (7 principais + 10 secundários + futuros) na Praça/Ruas da Vila em grade espaçada sem sobreposição!
        /// </summary>
        public void GatherAllNpcsToFestival(NPCSystem npcs, FestivalDefinition fest, bool isReveillon)
        {
            _npcFestivalSpots.Clear();
            _npcAmbientChatter.Clear();
            if (npcs == null || npcs.Villagers == null) return;

            // 20 posições seguras e caminháveis na Praça Central de Vila Yacanto (espaçadas em >= 2.5 tiles!)
            PointF[] safePlazaSpots =
            {
                new PointF(47f, 40f), new PointF(50f, 40f), new PointF(53f, 40f), new PointF(56f, 40f), new PointF(59f, 40f),
                new PointF(47f, 43f), new PointF(50f, 43f), new PointF(53f, 43f), new PointF(56f, 43f), new PointF(59f, 43f),
                new PointF(47f, 46f), new PointF(50f, 46f), new PointF(53f, 46f), new PointF(56f, 46f), new PointF(59f, 46f),
                new PointF(44f, 41f), new PointF(62f, 41f), new PointF(44f, 45f), new PointF(62f, 45f), new PointF(53f, 37f)
            };

            for (int i = 0; i < npcs.Villagers.Count; i++)
            {
                NPCData npc = npcs.Villagers[i];
                PointF spot = safePlazaSpots[i % safePlazaSpots.Length];
                if (i >= safePlazaSpots.Length)
                    spot = new PointF(44f + (i % 7) * 3f, 48f + (i / 7) * 2f);

                _npcFestivalSpots[npc.Id] = spot;
                npc.Biome = "Vila";
                npc.X = spot.X;
                npc.Y = spot.Y;
                npc.IsMoving = false;
                npc.Activity = NPCActivityState.StrollingTown;
                _npcAmbientChatter[npc.Id] = BuildNpcFestivalActivityTag(npc.Id, fest.Id, isReveillon);
            }
        }

        private void KeepNpcsInFestivalPositions(NPCSystem npcs)
        {
            for (int i = 0; i < npcs.Villagers.Count; i++)
            {
                NPCData npc = npcs.Villagers[i];
                PointF spot;
                if (_npcFestivalSpots.TryGetValue(npc.Id, out spot))
                {
                    npc.Biome = "Vila";
                    npc.X = spot.X;
                    npc.Y = spot.Y;
                    npc.IsMoving = false;
                    npc.Activity = NPCActivityState.StrollingTown;
                }
            }
        }

        public string GetNpcAmbientChatter(string npcId)
        {
            string s;
            return _npcAmbientChatter.TryGetValue(npcId ?? "", out s) ? s : "";
        }

        public string GetNpcFestivalDialogue(NPCData npc, FestivalDefinition fest, bool isReveillon)
        {
            if (npc == null || fest == null) return "";
            if (isReveillon)
                return string.Format("{0}: \"Feliz Ano Novo em Vila Yacanto! Que venham novas aventuras, colheitas e amizades!\"", npc.Name);

            switch (fest.Id)
            {
                case FestivalId.FestivalDasFlores:
                    if (npc.Id == "NPC_LR_Lanita") return "Lanita: \"Preparei bebidas refrescantes e pratos com frutas e flores comestíveis da primavera!\"";
                    if (npc.Id == "NPC_LR_Wagner") return "Wagner: \"Veja minha exposição de plantas raras! Cada flor da primavera tem um papel vital na polinização.\"";
                    if (npc.Id == "NPC_LR_Elisa") return "Elisa: \"Trouxe meus desenhos inspirados nas flores amazônicas para a praça!\"";
                    if (npc.Id == "NPC_11_Antonio") return "Seu Antônio: \"A primavera sempre renova o espírito do vale. Que festa bonita!\"";
                    return npc.Name + ": \"A vila inteira está perfumada com o Festival das Flores!\"";

                case FestivalId.PascoaEColheita:
                    if (npc.Id == "NPC_LR_Lanita") return "Lanita: \"O cheiro de chocolate artesanal tomou conta da praça inteira!\"";
                    if (npc.Id == "NPC_LR_Ytalo") return "Ytalo: \"Hehe, escondi um ovo super caprichado lá perto do rio! Duvido você achar todos os 6!\"";
                    if (npc.Id == "NPC_LR_Elisa") return "Elisa: \"Organizei a mesa de pintura de ovos — cada morador criou seu próprio padrão!\"";
                    return npc.Name + ": \"Feliz Páscoa! Já encontrou os ovos decorados escondidos pela vila?\"";

                case FestivalId.CarnavalDaVila:
                    if (npc.Id == "NPC_LR_Luan") return "Luan: \"Bora pro bloco!! Organizei o desfile pelas ruas da vila inteira!\"";
                    if (npc.Id == "NPC_LR_Danilo") return "Danilo: \"Até o treino virou desfile de fantasia hoje! Ritmo e energia lá em cima!\"";
                    if (npc.Id == "NPC_LR_Ytalo") return "Ytalo: \"Escuta essa batucada na percussão! Carnaval de Vila Yacanto é o melhor!\"";
                    if (npc.Id == "NPC_LR_Elisa") return "Elisa: \"Quer uma pintura facial colorida para o bloco?\"";
                    return npc.Name + ": \"Viva o Carnaval da Vila! Confete, música e alegria nas ruas!\"";

                case FestivalId.FestaDeVeraoERio:
                    if (npc.Id == "NPC_LR_Ytalo") return "Ytalo: \"O Torneio de Pesca do Rio começou! Vamos ver quem fisga o maior peixe do verão!\"";
                    if (npc.Id == "NPC_LR_Wagner") return "Wagner: \"Estou apresentando as espécies amazônicas dos nossos rios nesta exposição!\"";
                    return npc.Name + ": \"Nada melhor que a brisa do rio e frutas tropicais na Festa de Verão!\"";

                case FestivalId.FestivalDaColheita:
                    if (npc.Id == "NPC_LR_Lanita") return "Lanita: \"Preparei um banquete gigante com tudo que colhemos no vale!\"";
                    if (npc.Id == "NPC_11_Antonio") return "Seu Antônio: \"Lembro quando a fazenda só tinha mato... ver essas colheitas no outono dá orgulho!\"";
                    return npc.Name + ": \"Participe do Concurso da Maior Colheita na praça!\"";

                case FestivalId.NoiteDoFolclore:
                    if (npc.Id == "NPC_LR_Ytalo") return "Ytalo: \"Hoje é a minha noite favorita! Vou contar as histórias do Boto com todo respeito às tradições!\"";
                    if (npc.Id == "NPC_11_Antonio") return "Seu Antônio: \"Cada região do Brasil tem sua versão das lendas — na fogueira, a gente preserva a cultura com carinho.\"";
                    return npc.Name + ": \"As lanternas da Noite do Folclore deixam Vila Yacanto mágica!\"";

                case FestivalId.FestaJunina:
                    if (npc.Id == "NPC_LR_Lanita") return "Lanita: \"Olha a barraca junina! Tem canjica, pamonha, milho cozido, paçoca, pé de moleque e quentão sem álcool!\"";
                    if (npc.Id == "NPC_LR_Danilo") return "Danilo: \"Vem pra quadrilha! Ensaiei um passo engraçado para animar todo mundo!\"";
                    if (npc.Id == "NPC_LR_Ytalo") return "Ytalo: \"Chega mais na Pescaria de Prendas! Todo mundo sai com lembrança!\"";
                    return npc.Name + ": \"Anarriê!! A Festa Junina de Vila Yacanto tá boa demais!\"";

                case FestivalId.NatalEReveillon:
                    if (npc.Id == "NPC_LR_Lanita") return "Lanita: \"A ceia comunitária de Natal está servida! Obrigada por fazer parte da nossa família!\"";
                    if (npc.Id == "NPC_11_Antonio") return "Seu Antônio: \"Mais um ano que passou rápido... que o próximo traga paz e grandes descobertas.\"";
                    return npc.Name + ": \"Boas festas! Que alegria celebrar o fim de ano com toda a vila reunida!\"";
            }
            return npc.Name + ": \"Que festa maravilhosa!\"";
        }

        /// <summary>
        /// Executa a atividade principal jogável da festividade ativa e concede recompensa diferente por ano!
        /// </summary>
        public FestivalActivityResult ParticipateInMainActivity(
            FestivalDefinition fest,
            int year,
            InventorySystem inv,
            StoryManager story)
        {
            if (fest == null || inv == null || story == null || story.Progress == null)
                return new FestivalActivityResult { Success = false, Message = "Nenhuma festividade ativa agora." };

            EnsureFestivalSave(story);
            string rewardKey = fest.Key + "_reward_A" + year;
            bool alreadyClaimedThisYear = story.Progress.Festivals.ClaimedRewardKeys.Contains(rewardKey);
            string rewardId = (year <= 1) ? fest.Year1RewardItemId : fest.Year2PlusRewardItemId;

            int score = 100;
            string msg = "";

            switch (fest.Id)
            {
                case FestivalId.PascoaEColheita:
                    int eggs = story.Progress.Festivals.EasterEggsFoundIndices.Count;
                    if (eggs < 3)
                        return new FestivalActivityResult { Success = false, Message = string.Format("Encontre pelo menos 3 dos 6 ovos escondidos na praça/rio antes de resgatar o prêmio! ({0}/6 encontrados)", eggs) };
                    score = eggs * 50;
                    msg = string.Format("Caça aos Ovos concluída ({0}/6 ovos)! Você ganhou o prêmio de Páscoa!", eggs);
                    break;

                case FestivalId.FestivalDaColheita:
                    int cropsCount = CountCategoryItems(inv, ItemCategory.Crop);
                    score = 60 + cropsCount * 10;
                    msg = string.Format("Concurso da Colheita avaliado ({0} pts)! A vila aplaudiu sua produção!", score);
                    break;

                case FestivalId.FestaDeVeraoERio:
                    int fishCount = CountCategoryItems(inv, ItemCategory.Fish);
                    score = 70 + fishCount * 15;
                    msg = string.Format("Torneio de Pesca do Rio concluído ({0} pts)! Ytalo e Mateus comemoraram!", score);
                    break;

                case FestivalId.FestaJunina:
                    inv.AddItem("pamonha_junina", 1);
                    inv.AddItem("quentao_sem_alcool", 1);
                    msg = "Você dançou a Quadrilha com toda a vila e ganhou Pamonha + Quentão sem álcool!";
                    break;

                default:
                    msg = string.Format("Você participou ativamente da festividade {0} com os moradores!", fest.Name);
                    break;
            }

            string actKey = fest.Key + "_act_A" + year;
            if (!story.Progress.Festivals.CompletedActivities.Contains(actKey))
                story.Progress.Festivals.CompletedActivities.Add(actKey);
            if (score > story.Progress.Festivals.LastContestBestScore)
                story.Progress.Festivals.LastContestBestScore = score;

            if (!alreadyClaimedThisYear && !string.IsNullOrEmpty(rewardId))
            {
                inv.AddItem(rewardId, 1);
                story.Progress.Festivals.ClaimedRewardKeys.Add(rewardKey);
                ItemDefinition rDef = inv.GetItemDef(rewardId);
                msg += " Prêmio do Ano " + year + ": " + (rDef != null ? rDef.Name : rewardId) + "!";
            }

            return new FestivalActivityResult { Success = true, Message = msg, RewardItemId = rewardId, Score = score };
        }

        public bool TryCollectEasterEggNear(float playerX, float playerY, StoryManager story, out int totalFound)
        {
            totalFound = 0;
            if (ActiveFestival == null || ActiveFestival.Id != FestivalId.PascoaEColheita || story == null || story.Progress == null)
                return false;
            EnsureFestivalSave(story);
            totalFound = story.Progress.Festivals.EasterEggsFoundIndices.Count;

            for (int i = 0; i < EasterEggs.Count; i++)
            {
                FestivalCollectibleEgg egg = EasterEggs[i];
                if (story.Progress.Festivals.EasterEggsFoundIndices.Contains(egg.Index)) continue;
                float dx = egg.TileX - playerX, dy = egg.TileY - playerY;
                if (dx * dx + dy * dy <= 4.0f)
                {
                    story.Progress.Festivals.EasterEggsFoundIndices.Add(egg.Index);
                    totalFound = story.Progress.Festivals.EasterEggsFoundIndices.Count;
                    return true;
                }
            }
            return false;
        }

        private static int CountCategoryItems(InventorySystem inv, ItemCategory cat)
        {
            int c = 0;
            for (int i = 0; i < InventorySystem.TotalSlots; i++)
            {
                InventorySlot sl = inv.Slots[i];
                if (sl == null || sl.IsEmpty()) continue;
                ItemDefinition def = inv.GetItemDef(sl.ItemId);
                if (def != null && def.Category == cat) c += sl.Quantity;
            }
            return c;
        }

        private static string BuildNpcFestivalActivityTag(string npcId, FestivalId fid, bool isRev)
        {
            if (isRev) return "Contagem regressiva!";
            switch (fid)
            {
                case FestivalId.FestivalDasFlores: return npcId == "NPC_LR_Wagner" ? "Expondo flores" : "Admirando jardins";
                case FestivalId.PascoaEColheita: return npcId == "NPC_LR_Lanita" ? "Fazendo chocolates" : "Caçando ovos!";
                case FestivalId.CarnavalDaVila: return npcId == "NPC_LR_Ytalo" ? "Tocando percussão!" : "No bloco!";
                case FestivalId.FestaDeVeraoERio: return npcId == "NPC_LR_Ytalo" ? "Torneio de pesca!" : "Curtindo o rio";
                case FestivalId.FestivalDaColheita: return npcId == "NPC_LR_Lanita" ? "Servindo banquete" : "Expondo colheita";
                case FestivalId.NoiteDoFolclore: return "Ouvindo lendas";
                case FestivalId.FestaJunina: return npcId == "NPC_LR_Danilo" ? "Puxando quadrilha!" : "Dançando!";
                case FestivalId.NatalEReveillon: return "Trocando presentes!";
                default: return "Comemorando!";
            }
        }

        private void UpdateFestivalParticles(float dt, FestivalDefinition fest, bool isReveillon)
        {
            if (_rng.NextDouble() < 0.35 && Particles.Count < 48)
            {
                float px = 44f + (float)_rng.NextDouble() * 20f;
                float py = 36f + (float)_rng.NextDouble() * 12f;
                Color col = isReveillon
                    ? (_rng.Next(2) == 0 ? Color.Gold : Color.White)
                    : (_rng.Next(2) == 0 ? fest.ThemePrimaryColor : fest.ThemeAccentColor);
                Particles.Add(new FestivalParticle
                {
                    X = px, Y = py,
                    Vx = ((float)_rng.NextDouble() - 0.5f) * 1.4f,
                    Vy = isReveillon ? (-2.2f - (float)_rng.NextDouble() * 1.6f) : (0.6f + (float)_rng.NextDouble() * 0.8f),
                    Life = 1.6f, MaxLife = 1.6f, Color = col, Size = isReveillon ? 5f : 4f
                });
            }
            for (int i = Particles.Count - 1; i >= 0; i--)
            {
                FestivalParticle p = Particles[i];
                p.Life -= dt;
                if (p.Life <= 0f) { Particles.RemoveAt(i); continue; }
                p.X += p.Vx * dt; p.Y += p.Vy * dt;
                Particles[i] = p;
            }
        }

        private static void EnsureFestivalSave(StoryManager story)
        {
            if (story != null && story.Progress != null && story.Progress.Festivals == null)
                story.Progress.Festivals = new FestivalSaveData();
        }
    }
}
