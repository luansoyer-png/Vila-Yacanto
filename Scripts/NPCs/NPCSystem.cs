using System;
using System.Collections.Generic;
using System.Drawing;
using VilaYacanto.Crafting;
using VilaYacanto.Player;
using VilaYacanto.Resources;
using VilaYacanto.Time;
using VilaYacanto.World;

namespace VilaYacanto.NPCs
{
    public enum NPCActivityState
    {
        Sleeping,
        WakingUp,
        ExitingHome,
        WalkingToWork,
        Working,
        LunchBreak,
        StrollingTown,
        WalkingHome,
        EnteringHome,
        WalkingToBed
    }

    [Serializable]
    public class NPCSaveRecord
    {
        public string Id { get; set; }
        public string Biome { get; set; }
        public float X { get; set; }
        public float Y { get; set; }
        public int ActivityState { get; set; }
        public int FriendshipPoints { get; set; }
        public int DialogueIndex { get; set; }
        public string HomeBiome { get; set; }
        public string PlayableCharacterFolder { get; set; }
    }

    public class ScheduleSlot
    {
        public float StartHour { get; set; }
        public string TargetBiome { get; set; }
        public int TargetX { get; set; }
        public int TargetY { get; set; }
        public NPCActivityState Activity { get; set; }
    }

    [Serializable]
    public class NPCData
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Title { get; set; }
        public string Personality { get; set; }
        public string Biome { get; set; }
        public float X { get; set; }
        public float Y { get; set; }
        public int TileX { get { return (int)Math.Round(X); } set { X = value; } }
        public int TileY { get { return (int)Math.Round(Y); } set { Y = value; } }
        public int Facing { get; set; } // 0=Down, 1=Up, 2=Left, 3=Right
        public float MoveSpeed { get; set; }
        public float WalkAnimPhase { get; set; }
        public bool IsMoving { get; set; }
        public bool IsInDialogueWithPlayer { get; set; }

        public void FaceToward(float targetX, float targetY)
        {
            float dx = targetX - X;
            float dy = targetY - Y;
            if (Math.Abs(dx) > Math.Abs(dy) * 1.15f)
                Facing = dx < 0f ? 2 : 3; // Left / Right
            else
                Facing = dy < -0.35f ? 1 : 0; // Up only if player is clearly behind/above, otherwise Front (0)
        }

        // Home & Routine
        public string HomeBiome { get; set; }
        public int HomeDoorX { get; set; }
        public int HomeDoorY { get; set; }
        public int BedX { get; set; }
        public int BedY { get; set; }
        public NPCActivityState Activity { get; set; }

        public int FriendshipPoints { get; set; }
        public string SpritePath { get; set; }
        public string PortraitPath { get; set; }
        public string PlayableCharacterFolder { get; set; }
        public string[] Dialogues { get; set; }
        public string MorningLine { get; set; }
        public string NightLine { get; set; }
        public string RainLine { get; set; }
        public int DialogueIndex { get; set; }
        public bool OpensShop { get; set; }
        public bool OpensBlacksmith { get; set; }
        public bool OpensFishingShop { get; set; }
        public bool IsLightingLamps { get; set; }
        [NonSerialized] public float LightingAnimTimer = 0f;
        [NonSerialized] public float InteractionAnimTimer = 0f;

        [NonSerialized] public List<ScheduleSlot> Schedule = new List<ScheduleSlot>();
        [NonSerialized] public Queue<Point> CurrentPath = new Queue<Point>();
        [NonSerialized] public Point LastPathGoal = new Point(-999, -999);
        [NonSerialized] public float RepathCooldown = 0f;
        [NonSerialized] public float StuckTimer = 0f;

        public int GetHearts()
        {
            return Math.Min(10, FriendshipPoints / 100);
        }

        public string GetActivityLabel()
        {
            switch (Activity)
            {
                case NPCActivityState.Sleeping: return "Dormindo (Zzz)";
                case NPCActivityState.WakingUp: return "Acordando";
                case NPCActivityState.ExitingHome: return "Saindo de casa";
                case NPCActivityState.WalkingToWork: return "Indo trabalhar";
                case NPCActivityState.Working: return "Trabalhando";
                case NPCActivityState.LunchBreak: return "Pausa para almoço";
                case NPCActivityState.StrollingTown: return "Passeando na vila";
                case NPCActivityState.WalkingHome: return "Voltando para casa";
                case NPCActivityState.EnteringHome: return "Entrando em casa";
                case NPCActivityState.WalkingToBed: return "Indo dormir";
                default: return "Na vila";
            }
        }

        public string GetDirectionName()
        {
            switch (Facing)
            {
                case 1: return "up";
                case 2: return "left";
                case 3: return "right";
                default: return "down";
            }
        }

        public string GetFolderPath()
        {
            if (!string.IsNullOrEmpty(PlayableCharacterFolder))
                return "PlayableCharacters/" + PlayableCharacterFolder;
            if (!string.IsNullOrEmpty(SpritePath))
            {
                int slash = SpritePath.IndexOf('/');
                if (slash > 0) return SpritePath.Substring(0, slash);
            }
            return Id ?? "NPC_11_Antonio";
        }

        public string GetDirectionalIdleSpriteKey(int facingDir)
        {
            string dir = facingDir == 1 ? "up" : (facingDir == 2 ? "left" : (facingDir == 3 ? "right" : "down"));
            return string.Format("{0}/idle_{1}.png", GetFolderPath(), dir);
        }

        public string GetDirectionalWalkSpriteKey(int facingDir, int frameIndex)
        {
            string dir = facingDir == 1 ? "up" : (facingDir == 2 ? "left" : (facingDir == 3 ? "right" : "down"));
            int f = ((frameIndex % 4) + 4) % 4;
            return string.Format("{0}/walk_{1}_{2}.png", GetFolderPath(), dir, f);
        }

        public string GetCurrentAnimationSpriteKey()
        {
            string folder = GetFolderPath();
            // Regra obrigatória: NPC parado (fora de diálogo) nunca fica de costas (Facing == 1)!
            int effFacing = (!IsMoving && !IsInDialogueWithPlayer && Facing == 1) ? 0 : Facing;
            string dir = effFacing == 1 ? "up" : (effFacing == 2 ? "left" : (effFacing == 3 ? "right" : "down"));

            if (Activity == NPCActivityState.Sleeping)
                return folder + "/sleep.png";

            if (IsMoving)
            {
                int frame = (((int)Math.Floor(WalkAnimPhase)) % 4 + 4) % 4;
                return string.Format("{0}/walk_{1}_{2}.png", folder, dir, frame);
            }

            if (Activity == NPCActivityState.LunchBreak)
                return folder + "/sit.png";

            return string.Format("{0}/idle_{1}.png", folder, dir);
        }
    }

    public class NPCSystem
    {
        public List<NPCData> Villagers { get; set; }

        public NPCSystem()
        {
            Villagers = new List<NPCData>();
            SeedVillagers();
        }

        private void SeedVillagers()
        {
            Villagers.Clear();

            // 1. Ferreiro — Bastião (atrás do balcão da Forja Estab_Forja em Vila (72, 7) das 08:00 às 18:00!)
            AddVillager("NPC_01_Ferreiro", "Bastião", "Ferreiro de Yacanto", "Trabalhador e leal",
                "Vila", 62, 11, 60, 7, 2.35f,
                "NPC_01_Ferreiro/ferreiro_idle.png", "NPC_01_Ferreiro/ferreiro_portrait.png", false, true,
                "Bom dia! O fogo da forja já está aceso — hoje temos muito ferro para moldar!",
                "Já está tarde e o braço pede descanso. Vou caminhar até minha casa do outro lado do rio.",
                "Com essa chuva lá fora, nada melhor que o calor da bigorna e um café forte!",
                new[] { "Firme na bigorna! Traga Cobre, Ferro ou Ouro para aprimorar suas ferramentas!", "A Forja de Yacanto nunca apaga enquanto houver trabalho." },
                BuildMerchantSchedule("Vila", 62, 11, 60, 7, "Vila", 72, 7, 38, 29, 20.0f));

            // 2. Prefeito — Dom Ramiro (atrás do balcão da Prefeitura em Vila (55, 6) das 08:00 às 17:30!)
            AddVillager("NPC_02_Prefeito", "Dom Ramiro", "Prefeito de Vila Yacanto", "Orgulhoso e gentil",
                "Vila", 9, 11, 7, 7, 2.15f,
                "NPC_02_Prefeito/prefeito_idle.png", "NPC_02_Prefeito/prefeito_portrait.png", false, false,
                "Bom dia, cidadão! Nossa comunidade amazônica amanheceu linda e movimentada hoje!",
                "A noite caiu sobre a praça. Hora de caminhar até minha residência.",
                "A chuva faz bem às árvores de ipê e às plantações de toda Vila Yacanto.",
                new[] { "Visite todas as 10 casas modulares da vila — basta caminhar pela porta!", "A Prefeitura está de portas abertas durante o horário comercial!" },
                BuildMerchantSchedule("Vila", 9, 11, 7, 7, "Vila", 55, 6, 36, 30, 20.5f));

            // 3. Vendedora — Helena (atrás do balcão do Armazém & Sementes em Vila (38, 7) das 08:00 às 18:00!)
            AddVillager("NPC_03_Vendedora", "Helena", "Armazém & Sementes", "Simpática e organizada",
                "Vila", 9, 23, 7, 19, 2.40f,
                "NPC_03_Vendedora/vendedora_idle.png", "NPC_03_Vendedora/vendedora_portrait.png", true, false,
                "Bom dia! Acabei de abrir o armazém com sementes fresquinhas para a sua fazenda!",
                "Já fechei o caixa por hoje. Vou descansar na minha casa de barro e madeira.",
                "Dia chuvoso é ótimo para organizar o estoque e tomar um chá quentinho!",
                new[] { "Temos sementes de Nabo, Tomate, Milho e Abóbora Imperial! Quer abrir o balcão?", "Adoro ver a praça cheia de vizinhos no fim da tarde." },
                BuildMerchantSchedule("Vila", 9, 23, 7, 19, "Vila", 38, 7, 31, 29, 19.8f));

            // 4. Pescador — Velho Mateus (atrás do balcão da Loja de Pesca na Praia (40, 10) das 08:00 às 18:00!)
            AddVillager("NPC_04_Pescador", "Velho Mateus", "Mestre Pescador", "Calmo e sábio",
                "Vila", 62, 23, 60, 19, 2.10f,
                "NPC_04_Pescador/pescador_idle.png", "NPC_04_Pescador/pescador_portrait.png", false, false,
                "Manhã cedinho é quando os peixes sobem o rio! Bom dia, amigo!",
                "O rio já escureceu e a neblina chegou. Vou guardar minhas redes na minha palafita.",
                "Peixe adora água de chuva, mas minhas costas preferem o aconchego de casa!",
                new[] { "Os melhores robalos mordem na ponte do rio ou no píer da Praia de Yacanto!", "Atendo na minha Loja de Pesca na Praia das 08:00 às 18:00!" },
                BuildMerchantSchedule("Vila", 62, 23, 60, 19, "Praia", 40, 10, 52, 40, 20.0f));
            Villagers[Villagers.Count - 1].OpensFishingShop = true;

            // 5. Mineiro — Gael (Casa_05 modular in Vila: 18,18..24,23, door 21,23, bed 19,19)
            AddVillager("NPC_05_Mineiro", "Gael", "Explorador da Mina", "Corajoso e prático",
                "Vila", 21, 23, 19, 19, 2.55f,
                "NPC_05_Mineiro/mineiro_idle.png", "NPC_05_Mineiro/mineiro_portrait.png", false, false,
                "Bom dia! Conferindo a picareta antes de subir para as serras da montanha!",
                "Dia puxado quebrando rocha. Hora de entrar em casa e tirar as botas.",
                "Lá na mina não chove, mas aqui na cidade esse tempo pede um bom descanso!",
                new[] { "Suba pela saída Norte da cidade para chegar à Montanha e à Mina Subterrânea!", "Nos andares fundos você encontra veios brilhantes de Ferro e Ouro!" },
                BuildStandardSchedule("Vila", 21, 23, 19, 19, 6.2f, 7.0f, 35, 5, 34, 29, 44, 14, 20.2f));

            // 6. Agricultora — Clara (Casa_06 modular in Vila: 6,32..12,37, door 9,37, bed 7,33)
            AddVillager("NPC_06_Agricultora", "Clara", "Agricultora do Vale", "Alegre e dedicada",
                "Vila", 9, 37, 7, 33, 2.45f,
                "NPC_06_Agricultora/agricultora_idle.png", "NPC_06_Agricultora/agricultora_portrait.png", false, false,
                "Bom dia! A terra da região está fértil hoje — já regou suas plantações?",
                "O sol já se pôs e amanhã acordo cedo de novo. Boa noite!",
                "Que bênção essa chuva! Economiza o regador e deixa as plantas verdinhas!",
                new[] { "Adoro cuidar dos canteiros de flores da praça e trocar dicas de plantio!", "Na fazenda, você pode arar quase todo o terreno com a enxada!" },
                BuildStandardSchedule("Vila", 9, 37, 7, 33, 5.8f, 6.6f, 29, 23, 39, 26, 14, 28, 19.5f));

            // 7. Carpinteiro — Seu Bento (Casa_07 modular in Vila: 18,32..24,37, door 21,37, bed 19,33)
            AddVillager("NPC_07_Carpinteiro", "Seu Bento", "Mestre Carpinteiro", "Sério e caprichoso",
                "Vila", 21, 37, 19, 33, 2.25f,
                "NPC_07_Carpinteiro/carpinteiro_idle.png", "NPC_07_Carpinteiro/carpinteiro_portrait.png", false, false,
                "Bom dia! Nada como o cheiro de madeira de Ipê e Pau-brasil logo cedo.",
                "Hora de guardar o serrote e entrar na minha oficina.",
                "Com chuva não dá pra envernizar madeira ao ar livre — dia de descansar!",
                new[] { "Todas as nossas casas foram erguidas peça por peça com fundações, paredes, vigas e telhados modulares!", "Aperte [B] para entrar no Modo Construção e montar sua própria casa diretamente no mapa!" },
                BuildStandardSchedule("Vila", 21, 37, 19, 33, 6.3f, 7.1f, 25, 39, 33, 31, 48, 28, 20.3f));

            // 8. Cozinheira — Dona Rosa (Casa_08 modular in Vila: 42,32..48,37, door 45,37, bed 43,33)
            AddVillager("NPC_08_Cozinheira", "Dona Rosa", "Cozinheira da Vila", "Carinhosa e animada",
                "Vila", 45, 37, 43, 33, 2.20f,
                "NPC_08_Cozinheira/cozinheira_idle.png", "NPC_08_Cozinheira/cozinheira_portrait.png", false, false,
                "Bom dia, meu querido! Já saiu fornada de pão de queijo e bolo de milho!",
                "A cozinha já está limpa e o fogão apagado. Vou deitar cedo hoje.",
                "Tempo chuvoso combina com sopa quentinha e bolo de fubá na mesa!",
                new[] { "Se trouxer mangas ou jabuticabas frescas da fazenda, faço uma geleia maravilhosa!", "Entre pela porta da minha casa quando quiser sentir o cheiro de bolo fresco!" },
                BuildStandardSchedule("Vila", 45, 37, 43, 33, 5.5f, 6.5f, 38, 32, 36, 24, 42, 27, 19.6f));

            // 9. Artesão — Tiago (Casa_09 modular in Vila: 59,32..65,37, door 62,37, bed 60,33)
            AddVillager("NPC_09_Artesao", "Tiago", "Artesão de Yacanto", "Criativo e sonhador",
                "Vila", 62, 37, 60, 33, 2.30f,
                "NPC_09_Artesao/artesao_idle.png", "NPC_09_Artesao/artesao_portrait.png", false, false,
                "Bom dia! A luz da manhã nos ipês amarelos e roxos é pura inspiração!",
                "A noite tem cores lindas sob os postes da praça, mas já vou recolher minhas tintas.",
                "O som da chuva no telhado de palha me ajuda a pintar dentro do ateliê!",
                new[] { "Estou pintando uma série de quadros sobre a vida rural de Vila Yacanto.", "Passe pela porta do meu ateliê na margem leste do rio quando quiser ver minhas obras!" },
                BuildStandardSchedule("Vila", 62, 37, 60, 33, 7.0f, 7.8f, 31, 25, 40, 29, 54, 40, 21.0f));

            // 10. Comerciante Ambulante — Zé Viajante (Casa_10 modular in Vila: 20,43..26,48, door 23,48, bed 21,44)
            AddVillager("NPC_10_Comerciante", "Zé Viajante", "Comerciante Ambulante", "Falante e aventureiro",
                "Vila", 23, 48, 21, 44, 2.65f,
                "NPC_10_Comerciante/comerciante_idle.png", "NPC_10_Comerciante/comerciante_portrait.png", false, false,
                "Bom dia, parceiro! Já rodei esse Brasil inteiro e não há vila mais acolhedora que Yacanto!",
                "Andei o dia todo pelas ruas da cidade. Hora de voltar pra pousada!",
                "Chuva na estrada atrasa a carroça, então hoje fico proseando com o pessoal!",
                new[] { "Trago novidades e histórias de todas as comunidades da Amazônia!", "À tarde sempre dou uma volta pela praça central para conversar com os moradores." },
                BuildStandardSchedule("Vila", 23, 48, 21, 44, 6.8f, 7.5f, 35, 29, 23, 14, 37, 23, 21.2f));

            // 11. Seu Antônio — O Acampador (estava acampando na mata perto da queda do P-32!)
            Villagers.Add(new NPCData
            {
                Id = "NPC_11_Antonio",
                Name = "Seu Antônio",
                Title = "O Acampador",
                Personality = "Experiente, prestativo, observador e cauteloso",
                Biome = "Fazenda",
                X = 18f,
                Y = 9f,
                Facing = 0,
                MoveSpeed = 2.9f,
                HomeBiome = "Fazenda",
                HomeDoorX = 18,
                HomeDoorY = 9,
                BedX = 18,
                BedY = 9,
                Activity = NPCActivityState.Working,
                FriendshipPoints = 0,
                SpritePath = "NPC_11_Antonio/antonio_idle.png",
                PortraitPath = "NPC_11_Antonio/antonio_portrait.png",
                MorningLine = "Bom dia! Já dei uma olhada nas trilhas perto da barraca. Aproveite o solo fértil perto dos destroços!",
                NightLine = "A noite chegou. Fique perto da fogueira ou descanse na minha barraca para recuperar suas energias.",
                RainLine = "Chuva boa na mata! Mantenha seu sílex seco e aproveite para se abrigar na barraca.",
                Dialogues = new[]
                {
                    "Estava acampando na mata quando ouvi o estrondo do P-32. Ainda bem que você sobreviveu!",
                    "A terra ao redor dos destroços é muito fértil — plante suas primeiras sementes ali!",
                    "Sempre que quiser dicas sobre acampamento, fogueiras e sobrevivência, venha conversar comigo."
                },
                Schedule = new List<ScheduleSlot>
                {
                    new ScheduleSlot { StartHour = 6f,  TargetBiome = "Fazenda", TargetX = 18, TargetY = 9,  Activity = NPCActivityState.Working },
                    new ScheduleSlot { StartHour = 10f, TargetBiome = "Fazenda", TargetX = 12, TargetY = 22, Activity = NPCActivityState.StrollingTown },
                    new ScheduleSlot { StartHour = 14f, TargetBiome = "Fazenda", TargetX = 34, TargetY = 14, Activity = NPCActivityState.Working },
                    new ScheduleSlot { StartHour = 18f, TargetBiome = "Fazenda", TargetX = 21, TargetY = 9,  Activity = NPCActivityState.LunchBreak }
                }
            });

            // By default, populate the 5 unselected Lanita Run characters assuming char_lanita is protagonist
            SyncUnselectedPlayableCharactersAsVillagers("char_lanita");
        }

        /// <summary>
        /// Incorporates the 5 unselected Lanita Run characters as active villagers in Vila Yacanto with their
        /// original Lanita Run sprites, unique personalities, dialogues, homes, and daily routines — never duplicating the chosen player!
        /// </summary>
        public void SyncUnselectedPlayableCharactersAsVillagers(string selectedCharacterId)
        {
            if (string.IsNullOrEmpty(selectedCharacterId)) selectedCharacterId = "char_lanita";
            Villagers.RemoveAll(v => v.Id != null && v.Id.StartsWith("NPC_LR_", StringComparison.OrdinalIgnoreCase));

            // 5 distinct residential homes/beds & daily routes in Vila for the 5 unselected Lanita Run inhabitants
            int[,] homesAndRoutes =
            {
                // doorX, doorY, bedX, bedY, workX, workY, lunchX, lunchY, eveningX, eveningY
                { 23, 48, 22, 44, 32, 26, 36, 24, 21, 14 },
                { 9,  37, 8,  33, 28, 24, 34, 28, 52, 27 },
                { 21, 37, 20, 33, 41, 14, 38, 26, 33, 31 },
                { 45, 37, 44, 33, 24, 14, 35, 30, 52, 39 },
                { 62, 37, 61, 33, 39, 24, 31, 28, 46, 27 }
            };

            int slotIdx = 0;
            for (int i = 0; i < PlayableCharacterCatalog.AllCharacters.Count; i++)
            {
                PlayableCharacterDef ch = PlayableCharacterCatalog.AllCharacters[i];
                if (string.Equals(ch.Id, selectedCharacterId, StringComparison.OrdinalIgnoreCase))
                    continue; // Never duplicate the chosen protagonist as an NPC!

                int hIdx = Math.Min(4, slotIdx);
                int doorX = homesAndRoutes[hIdx, 0], doorY = homesAndRoutes[hIdx, 1];
                int bedX  = homesAndRoutes[hIdx, 2], bedY  = homesAndRoutes[hIdx, 3];
                int workX = homesAndRoutes[hIdx, 4], workY = homesAndRoutes[hIdx, 5];
                int lunX  = homesAndRoutes[hIdx, 6], lunY  = homesAndRoutes[hIdx, 7];
                int eveX  = homesAndRoutes[hIdx, 8], eveY  = homesAndRoutes[hIdx, 9];

                // Rotinas coerentes com a profissão de cada morador (cozinha, rio, estúdio, natureza, treino, exploração!)
                switch (ch.Id.ToLowerInvariant())
                {
                    case "char_lanita": workX = 38; workY = 17; lunX = 67; lunY = 61; eveX = 54; eveY = 44; break; // Cozinha & Armazém
                    case "char_luan":   workX = 24; workY = 41; lunX = 77; lunY = 41; eveX = 54; eveY = 45; break; // Circulando vila & pontes
                    case "char_ytalo":  workX = 77; workY = 46; lunX = 77; lunY = 54; eveX = 62; eveY = 42; break; // Pescando na beira do rio
                    case "char_elisa":  workX = 91; workY = 61; lunX = 91; lunY = 60; eveX = 56; eveY = 44; break; // Espaço de tatuagem
                    case "char_wagner": workX = 25; workY = 12; lunX = 77; lunY = 28; eveX = 48; eveY = 38; break; // Natureza & margem do rio
                    case "char_danilo": workX = 44; workY = 54; lunX = 64; lunY = 28; eveX = 52; eveY = 45; break; // Área de treino de combate
                }

                string title, personality, morning, night, rain, d1, d2;
                GetLanitaCharacterLore(ch.Id, out title, out personality, out morning, out night, out rain, out d1, out d2);

                NPCData lrNpc = new NPCData
                {
                    Id = "NPC_LR_" + ch.FolderName,
                    Name = ch.Name,
                    Title = title,
                    Personality = personality,
                    Biome = "Vila",
                    X = workX,
                    Y = workY,
                    Facing = 0,
                    MoveSpeed = 2.40f,
                    HomeBiome = "Vila",
                    HomeDoorX = doorX,
                    HomeDoorY = doorY,
                    BedX = bedX,
                    BedY = bedY,
                    Activity = NPCActivityState.StrollingTown,
                    FriendshipPoints = 0,
                    SpritePath = ch.IdleSpriteKey,
                    PortraitPath = ch.IdleSpriteKey,
                    PlayableCharacterFolder = ch.FolderName,
                    MorningLine = morning,
                    NightLine = night,
                    RainLine = rain,
                    Dialogues = new[] { d1, d2 },
                    Schedule = BuildStandardSchedule("Vila", doorX, doorY, bedX, bedY,
                        6.2f + slotIdx * 0.2f, 7.0f + slotIdx * 0.2f,
                        workX, workY, lunX, lunY, eveX, eveY, 20.2f + slotIdx * 0.2f)
                };
                Villagers.Add(lrNpc);
                slotIdx++;
            }
        }

        private static void GetLanitaCharacterLore(string charId, out string title, out string personality,
            out string morning, out string night, out string rain, out string d1, out string d2)
        {
            switch (charId.ToLowerInvariant())
            {
                case "char_lanita":
                    title = "A Cozinheira"; personality = "Alegre, acolhedora e apaixonada por culinária";
                    morning = "Bom dia! Acordei cedo preparando temperos frescos e testando uma receita nova da Amazônia!";
                    night = "Fechei a cozinha por hoje — amanhã cedo tem mais receitas tradicionais para você aprender!";
                    rain = "Dia de chuva pede um caldo de mandioca bem quentinho saindo da panela!";
                    d1 = "Adoro experimentar receitas com frutas, raízes, peixes e ervas da região. Converse comigo para aprender novos pratos!";
                    d2 = "Se trouxer ingredientes interessantes da sua colheita, vou adorar criar novas receitas com você!";
                    break;
                case "char_elisa":
                    title = "A Tatuadora"; personality = "Artística, tranquila e ligada à cultura amazônica";
                    morning = "Bom dia! Meu espaço de tatuagem está aberto — estou estudando novos padrões gráficos inspirados na região.";
                    night = "Guardando os esboços por hoje. Tatuagem é memória e identidade; cada traço conta uma história.";
                    rain = "A luz suave da chuva deixa o estúdio perfeito para desenhar com calma.";
                    d1 = "Aprendi técnicas e padrões com artistas das comunidades locais, sempre respeitando suas origens e significados.";
                    d2 = "Conforme fortalecermos nossa amizade e você explorar o vale, posso desbloquear novos desenhos cosméticos para você!";
                    break;
                case "char_luan":
                    title = "O Mochileiro"; personality = "Curioso, aventureiro, independente e comunicativo";
                    morning = "Fala, viajante! Já conferiu as trilhas ao redor da vila? Dia perfeito para explorar!";
                    night = "Viajei por tantos lugares, mas ver Vila Yacanto iluminada à noite me faz lembrar por que decidi ficar.";
                    rain = "Chuva na estrada é rotina de mochileiro — só manter o cantil cheio e a mochila bem organizada!";
                    d1 = "Cheguei aqui de passagem durante minhas viagens, mas os moradores e a natureza me conquistaram.";
                    d2 = "Conheço vários truques de mochila, equipamentos de viagem e histórias de regiões distantes!";
                    break;
                case "char_danilo":
                    title = "O Lutador"; personality = "Disciplinado, determinado, competitivo e respeitoso";
                    morning = "Bom dia! Já comecei meu treino matinal — o ambiente amazônico exige resistência e agilidade.";
                    night = "Encerrando o treino de hoje. Sempre verifique a durabilidade do seu facão, lança e arco antes de sair à noite!";
                    rain = "Treinar sob chuva melhora a base e o equilíbrio em terreno escorregadio.";
                    d1 = "Vim para a região estudar técnicas de combate e defesa adaptadas à mata. Podemos treinar juntos!";
                    d2 = "Cada técnica — facão, lança, esquiva e defesa — exige disciplina e prática passo a passo.";
                    break;
                case "char_wagner":
                    title = "O Biólogo"; personality = "Inteligente, curioso, estudioso e apaixonado pela natureza";
                    morning = "Bom dia! Estou observando a flora e a fauna local para atualizar nossa enciclopédia do vale.";
                    night = "À noite surgem criaturas fascinantes e perigosas — se encontrar alguma, me conte para catalogarmos!";
                    rain = "A chuva desperta espécies raras na mata. Um verdadeiro laboratório natural!";
                    d1 = "Estudo os ecossistemas, plantas, árvores e animais de Vila Yacanto. Traga amostras e observações para mim!";
                    d2 = "O solo fértil próximo aos destroços do P-32 que o Seu Antônio descobriu é um fenômeno botânico incrível.";
                    break;
                default: // char_ytalo
                    title = "O Garoto Pescador"; personality = "Sonhador, brincalhão, curioso e apaixonado por pesca";
                    morning = "Bom dia! Já estou indo pra beira do rio pescar — um dia ainda vou conhecer o mar de verdade!";
                    night = "O rio fica cheio de mistérios à noite... dizem que é a hora em que o Boto aparece nas águas!";
                    rain = "Quando chove os peixes sobem rápido! Melhor momento para lançar a linha perto da ponte!";
                    d1 = "Adoro passar o dia pescando no rio! Brincam comigo, mas eu digo que sou filho do Boto — por isso entendo as águas!";
                    d2 = "Meu maior sonho é viajar até o litoral e ver o mar imenso. Se pescar algum peixe raro, vem me mostrar!";
                    break;
            }
        }

        private void AddVillager(string id, string name, string title, string personality,
            string homeBiome, int doorX, int doorY, int bedX, int bedY, float speed,
            string sprite, string portrait, bool opensShop, bool opensBlacksmith,
            string morningLine, string nightLine, string rainLine, string[] dialogues, List<ScheduleSlot> schedule)
        {
            Villagers.Add(new NPCData
            {
                Id = id, Name = name, Title = title, Personality = personality,
                Biome = homeBiome, X = bedX, Y = bedY, Facing = 0, MoveSpeed = speed,
                HomeBiome = homeBiome, HomeDoorX = doorX, HomeDoorY = doorY, BedX = bedX, BedY = bedY,
                Activity = NPCActivityState.Sleeping,
                FriendshipPoints = 0,
                SpritePath = sprite, PortraitPath = portrait,
                OpensShop = opensShop, OpensBlacksmith = opensBlacksmith,
                MorningLine = morningLine, NightLine = nightLine, RainLine = rainLine,
                Dialogues = dialogues,
                Schedule = schedule
            });
        }

        /// <summary>
        /// Rotina comercial diária: o comerciante permanece atrás do balcão da loja durante todo o horário comercial (08:00–18:00)
        /// e sai para passear/descansar em casa fora do expediente.
        /// </summary>
        private static List<ScheduleSlot> BuildMerchantSchedule(
            string homeBiome, int doorX, int doorY, int bedX, int bedY,
            string shopBiome, int behindCounterX, int behindCounterY,
            int eveningX, int eveningY, float returnHomeHour)
        {
            return new List<ScheduleSlot>
            {
                new ScheduleSlot { StartHour = 0.0f,           TargetBiome = homeBiome, TargetX = bedX,           TargetY = bedY,           Activity = NPCActivityState.Sleeping },
                new ScheduleSlot { StartHour = 6.5f,           TargetBiome = homeBiome, TargetX = doorX,          TargetY = doorY,          Activity = NPCActivityState.ExitingHome },
                new ScheduleSlot { StartHour = 7.5f,           TargetBiome = shopBiome, TargetX = behindCounterX, TargetY = behindCounterY, Activity = NPCActivityState.Working },
                new ScheduleSlot { StartHour = 18.0f,          TargetBiome = "Vila",    TargetX = eveningX,       TargetY = eveningY,       Activity = NPCActivityState.StrollingTown },
                new ScheduleSlot { StartHour = returnHomeHour, TargetBiome = homeBiome, TargetX = bedX,           TargetY = bedY,           Activity = NPCActivityState.Sleeping }
            };
        }

        public static bool IsBusinessHours(TimeSystem time)
        {
            if (time == null) return true;
            float h = time.GetNormalizedHour24();
            return h >= 7.5f && h < 18.0f;
        }

        public NPCData FindMerchantWorkingAtCounter(ProductionStationType counterType, string biome, int counterX, int counterY, TimeSystem time)
        {
            string expectedNpcId = null;
            if (counterType == ProductionStationType.GeneralShopCounter) expectedNpcId = "NPC_03_Vendedora";
            else if (counterType == ProductionStationType.ForgeCounter) expectedNpcId = "NPC_01_Ferreiro";
            else if (counterType == ProductionStationType.FishingShopCounter) expectedNpcId = "NPC_04_Pescador";
            else if (counterType == ProductionStationType.TownHallCounter) expectedNpcId = "NPC_02_Prefeito";
            if (string.IsNullOrEmpty(expectedNpcId)) return null;

            NPCData npc = Villagers.Find(v => v.Id == expectedNpcId);
            if (npc == null) return null;

            // Durante o horário comercial, garante que o comerciante está atendendo atrás do balcão
            if (IsBusinessHours(time))
            {
                if (string.Equals(npc.Biome, biome, StringComparison.OrdinalIgnoreCase))
                {
                    float dx = npc.X - counterX, dy = npc.Y - counterY;
                    if (dx * dx + dy * dy <= 4.5f * 4.5f)
                        return npc;
                }
            }
            return null;
        }

        private static List<ScheduleSlot> BuildStandardSchedule(string homeBiome, int doorX, int doorY, int bedX, int bedY,
            float wakeHour, float leaveHour, int workX, int workY, int lunchX, int lunchY, int eveningX, int eveningY, float returnHomeHour)
        {
            return new List<ScheduleSlot>
            {
                new ScheduleSlot { StartHour = 0.0f,           TargetBiome = "Vila", TargetX = bedX,      TargetY = bedY,      Activity = NPCActivityState.Sleeping },
                new ScheduleSlot { StartHour = wakeHour,       TargetBiome = "Vila", TargetX = doorX,     TargetY = doorY - 2, Activity = NPCActivityState.WakingUp },
                new ScheduleSlot { StartHour = leaveHour,      TargetBiome = "Vila", TargetX = workX,     TargetY = workY,     Activity = NPCActivityState.Working },
                new ScheduleSlot { StartHour = 12.0f,          TargetBiome = "Vila", TargetX = lunchX,    TargetY = lunchY,    Activity = NPCActivityState.LunchBreak },
                new ScheduleSlot { StartHour = 13.0f,          TargetBiome = "Vila", TargetX = workX,     TargetY = workY,     Activity = NPCActivityState.Working },
                new ScheduleSlot { StartHour = 17.5f,          TargetBiome = "Vila", TargetX = eveningX,  TargetY = eveningY,  Activity = NPCActivityState.StrollingTown },
                new ScheduleSlot { StartHour = returnHomeHour, TargetBiome = "Vila", TargetX = bedX,      TargetY = bedY,      Activity = NPCActivityState.Sleeping }
            };
        }

        public ScheduleSlot GetActiveScheduleSlot(NPCData npc, float hour24)
        {
            if (npc.Schedule == null || npc.Schedule.Count == 0) return null;
            ScheduleSlot active = npc.Schedule[0];
            for (int i = 0; i < npc.Schedule.Count; i++)
            {
                if (hour24 >= npc.Schedule[i].StartHour)
                    active = npc.Schedule[i];
            }
            return active;
        }

        /// <summary>
        /// Immediately snaps every NPC to the location/state matching the current global clock (used on LoadGame / startup).
        /// </summary>
        public void SyncAllToCurrentClock(TimeSystem time)
        {
            float h = time.GetNormalizedHour24();
            for (int i = 0; i < Villagers.Count; i++)
            {
                NPCData npc = Villagers[i];
                ScheduleSlot slot = GetActiveScheduleSlot(npc, h);
                if (slot == null) continue;
                npc.Biome = slot.TargetBiome;
                npc.X = slot.TargetX;
                npc.Y = slot.TargetY;
                npc.Activity = slot.Activity;
                npc.CurrentPath.Clear();
                npc.LastPathGoal = new Point(-999, -999);
                npc.IsMoving = false;
                npc.Facing = 0; // Regra obrigatória: NPC parado inicia de frente!
            }
        }

        /// <summary>
        /// Updates all 10 NPCs continuously (even when the player is in another biome!) using A* navigation and real house doors.
        /// </summary>
        public void UpdateAllNPCs(float dt, TimeSystem time, WorldManager world, ResourceSystem resources, ModularBuildingSystem modular = null, MasonryAndPlacementSystem placed = null)
        {
            float h = time.GetNormalizedHour24();
            for (int i = 0; i < Villagers.Count; i++)
            {
                if (Villagers[i].LightingAnimTimer > 0f)
                    Villagers[i].LightingAnimTimer = Math.Max(0f, Villagers[i].LightingAnimTimer - dt);
                UpdateSingleNPC(Villagers[i], dt, h, world, resources, modular);
            }
            UpdateLamplighterAndHouseTorches(dt, h, world, placed);
        }

        public NPCData GetById(string id)
        {
            if (string.IsNullOrEmpty(id)) return null;
            for (int i = 0; i < Villagers.Count; i++)
                if (string.Equals(Villagers[i].Id, id, StringComparison.OrdinalIgnoreCase)) return Villagers[i];
            return null;
        }

        /// <summary>
        /// Evento ativo de encontro inicial: após as primeiras falas do protagonista nos destroços,
        /// Seu Antônio sai de sua barraca (18, 9) e caminha até o protagonista para verificar se está ferido!
        /// </summary>
        public bool UpdateAntonioActiveEncounter(float dt, float playerX, float playerY, string currentBiome, VilaYacanto.Story.StoryManager story, out NPCData antonioNpc)
        {
            antonioNpc = null;
            if (story == null || story.Progress == null) return false;
            if (!story.Progress.introducao_destrocos_concluida || story.Progress.AntonioActiveEncounterCompleted)
                return false;
            if (!string.Equals(currentBiome, "Fazenda", StringComparison.OrdinalIgnoreCase))
                return false;

            NPCData ant = GetById("NPC_11_Antonio");
            if (ant == null) return false;
            ant.Biome = "Fazenda";

            float dx = playerX - ant.X;
            float dy = playerY - ant.Y;
            float dist = (float)Math.Sqrt(dx * dx + dy * dy);
            if (dist <= 2.1f)
            {
                ant.IsMoving = false;
                ant.FaceToward(playerX, playerY);
                antonioNpc = ant;
                return true;
            }

            float step = Math.Min(dist, 3.4f * dt);
            ant.X += (dx / dist) * step;
            ant.Y += (dy / dist) * step;
            ant.IsMoving = true;
            ant.WalkAnimPhase += dt * 6.5f;
            ant.FaceToward(playerX, playerY);
            return false;
        }

        public static string GetLamplighterContextualDialogue(NPCData npc)
        {
            if (npc != null && npc.IsLightingLamps)
                return "Estou acendendo os postes para iluminar a vila. Quando a noite chega, precisamos manter as ruas iluminadas. As criaturas da floresta ficam mais ousadas no escuro.";
            return null;
        }

        /// <summary>
        /// Rotina real de acendimento de postes na Vila (NPC_07_Carpinteiro Seu Bento ao anoitecer/amanhecer)
        /// e rotina noturna dos moradores acendendo as tochas internas de suas casas!
        /// </summary>
        public void UpdateLamplighterAndHouseTorches(float dt, float hour24, WorldManager world, MasonryAndPlacementSystem placed)
        {
            if (world == null) return;

            // 1. Acendedor de Postes da Vila (Seu Bento — NPC_07_Carpinteiro)
            NPCData lamplighter = GetById("NPC_07_Carpinteiro");
            if (lamplighter != null && placed != null)
            {
                bool duskWindow = (hour24 >= 17.5f && hour24 < 20.5f);
                bool nightWindow = (hour24 >= 20.5f || hour24 < 6.0f);
                bool dawnWindow = (hour24 >= 6.0f && hour24 < 7.5f);

                if (duskWindow)
                {
                    // Procura o poste de tocha mais próximo ainda apagado na Vila
                    PlacedObject nearestUnlit = null;
                    float bestD = float.MaxValue;
                    for (int i = 0; i < placed.PlacedObjects.Count; i++)
                    {
                        PlacedObject po = placed.PlacedObjects[i];
                        if (po.ItemId != "item_poste_tocha" || !string.Equals(po.Biome, "Vila", StringComparison.OrdinalIgnoreCase) || po.IsLit)
                            continue;
                        float dx = po.TileX - lamplighter.X, dy = po.TileY - lamplighter.Y;
                        float d = dx * dx + dy * dy;
                        if (d < bestD) { bestD = d; nearestUnlit = po; }
                    }

                    if (nearestUnlit != null)
                    {
                        lamplighter.IsLightingLamps = true;
                        lamplighter.Biome = "Vila";
                        if (!lamplighter.IsInDialogueWithPlayer)
                        {
                            float dx = nearestUnlit.TileX - lamplighter.X;
                            float dy = nearestUnlit.TileY - lamplighter.Y;
                            float dist = (float)Math.Sqrt(dx * dx + dy * dy);
                            if (dist <= 1.8f)
                            {
                                nearestUnlit.IsLit = true;
                                lamplighter.LightingAnimTimer = 0.55f;
                                lamplighter.InteractionAnimTimer = 0.55f;
                                lamplighter.FaceToward(nearestUnlit.TileX, nearestUnlit.TileY);
                            }
                            else
                            {
                                float step = Math.Min(dist, 5.2f * dt);
                                lamplighter.X += (dx / dist) * step;
                                lamplighter.Y += (dy / dist) * step;
                                lamplighter.IsMoving = true;
                                lamplighter.FaceToward(nearestUnlit.TileX, nearestUnlit.TileY);
                            }
                        }
                    }
                    else
                    {
                        lamplighter.IsLightingLamps = false;
                    }
                }
                else if (nightWindow)
                {
                    lamplighter.IsLightingLamps = false;
                    for (int i = 0; i < placed.PlacedObjects.Count; i++)
                    {
                        PlacedObject po = placed.PlacedObjects[i];
                        if (po.ItemId == "item_poste_tocha" && string.Equals(po.Biome, "Vila", StringComparison.OrdinalIgnoreCase))
                            po.IsLit = true;
                    }
                }
                else if (dawnWindow)
                {
                    lamplighter.IsLightingLamps = false;
                    for (int i = 0; i < placed.PlacedObjects.Count; i++)
                    {
                        PlacedObject po = placed.PlacedObjects[i];
                        if (po.ItemId == "item_poste_tocha" && string.Equals(po.Biome, "Vila", StringComparison.OrdinalIgnoreCase) && po.IsLit)
                        {
                            float dx = po.TileX - lamplighter.X, dy = po.TileY - lamplighter.Y;
                            if (dx * dx + dy * dy <= 25f || hour24 >= 7.0f)
                                po.IsLit = false;
                        }
                    }
                }
                else
                {
                    lamplighter.IsLightingLamps = false;
                    for (int i = 0; i < placed.PlacedObjects.Count; i++)
                    {
                        PlacedObject po = placed.PlacedObjects[i];
                        if (po.ItemId == "item_poste_tocha" && string.Equals(po.Biome, "Vila", StringComparison.OrdinalIgnoreCase))
                            po.IsLit = false;
                    }
                }
            }

            // 2. Rotina noturna dos moradores acendendo/apagando as tochas internas de TODAS as casas (Casa_01..Casa_10)!
            bool shouldBeLit = (hour24 >= 17.5f || hour24 < 6.5f);
            foreach (var kv in world.Interiors)
            {
                string houseBiome = kv.Key;
                HouseInteriorDef interior = kv.Value;
                if (interior == null || interior.Furniture == null) continue;
                NPCData owner = GetById(interior.OwnerNpcId);
                bool ownerInsideHome = owner != null && string.Equals(owner.Biome, houseBiome, StringComparison.OrdinalIgnoreCase);

                for (int fi = 0; fi < interior.Furniture.Count; fi++)
                {
                    InteriorFurniture f = interior.Furniture[fi];
                    if (f.Kind != "Lamp") continue;
                    if (shouldBeLit && !f.IsLit)
                    {
                        if (ownerInsideHome)
                        {
                            float dx = f.TileX - owner.X, dy = f.TileY - owner.Y;
                            float dist = (float)Math.Sqrt(dx * dx + dy * dy);
                            if (dist <= 2.4f || hour24 >= 20.0f)
                            {
                                f.IsLit = true;
                                owner.LightingAnimTimer = 0.45f;
                            }
                            else if (!owner.IsInDialogueWithPlayer)
                            {
                                float step = Math.Min(dist, 3.8f * dt);
                                owner.X += (dx / dist) * step;
                                owner.Y += (dy / dist) * step;
                                owner.FaceToward(f.TileX, f.TileY);
                                break; // Vai até uma tocha por vez!
                            }
                        }
                        else if (hour24 >= 20.0f || hour24 < 6.0f)
                        {
                            f.IsLit = true;
                        }
                    }
                    else if (!shouldBeLit && f.IsLit)
                    {
                        f.IsLit = false;
                    }
                }
            }
        }

        private void UpdateSingleNPC(NPCData npc, float dt, float hour24, WorldManager world, ResourceSystem resources, ModularBuildingSystem modular = null)
        {
            if (npc.IsInDialogueWithPlayer)
            {
                npc.IsMoving = false;
                return;
            }
            ScheduleSlot slot = GetActiveScheduleSlot(npc, hour24);
            if (slot == null) return;

            if (npc.RepathCooldown > 0f) npc.RepathCooldown -= dt;

            string desiredBiome = slot.TargetBiome;
            int goalX = slot.TargetX;
            int goalY = slot.TargetY;
            bool transitioningDoor = false;
            bool enteringHome = false;
            bool exitingHome = false;
            bool exitingFarmToVila = false;

            // Real house entry & exit through doors (and real East road exit from Fazenda -> Vila for Antônio!)
            if (!string.Equals(npc.Biome, desiredBiome, StringComparison.OrdinalIgnoreCase))
            {
                if (string.Equals(npc.Biome, "Fazenda", StringComparison.OrdinalIgnoreCase) &&
                    string.Equals(desiredBiome, "Vila", StringComparison.OrdinalIgnoreCase))
                {
                    goalX = 55;
                    goalY = 18;
                    transitioningDoor = true;
                    exitingFarmToVila = true;
                    npc.Activity = NPCActivityState.WalkingToWork;
                }
                else if (string.Equals(npc.Biome, npc.HomeBiome, StringComparison.OrdinalIgnoreCase))
                {
                    // Inside home -> must walk to interior exit door (12, 18) first!
                    goalX = 12;
                    goalY = 18;
                    transitioningDoor = true;
                    exitingHome = true;
                    npc.Activity = NPCActivityState.ExitingHome;
                }
                else
                {
                    // Outside in Vila -> must walk to exterior house door (HomeDoorX, HomeDoorY + 1) first!
                    goalX = npc.HomeDoorX;
                    goalY = npc.HomeDoorY + 1;
                    transitioningDoor = true;
                    enteringHome = true;
                    npc.Activity = NPCActivityState.WalkingHome;
                }
            }
            else
            {
                // Already in desired biome
                float distToGoal = (float)Math.Sqrt((npc.X - goalX) * (npc.X - goalX) + (npc.Y - goalY) * (npc.Y - goalY));
                if (distToGoal <= 0.35f)
                {
                    npc.X = goalX;
                    npc.Y = goalY;
                    npc.IsMoving = false;
                    npc.CurrentPath.Clear();
                    npc.Activity = slot.Activity;
                    // Regra obrigatória: ao chegar ao destino ou concluir atividade, ficar de frente (0 = Down)!
                    npc.Facing = 0;
                    return;
                }
                npc.Activity = (slot.Activity == NPCActivityState.Sleeping)
                    ? NPCActivityState.WalkingToBed
                    : (slot.Activity == NPCActivityState.Working ? NPCActivityState.WalkingToWork : slot.Activity);
            }

            // Recompute A* path if needed
            Point goalPt = new Point(goalX, goalY);
            if ((npc.CurrentPath.Count == 0 || npc.LastPathGoal != goalPt) && npc.RepathCooldown <= 0f)
            {
                Queue<Point> path = FindPathAStar(npc.Biome, npc.TileX, npc.TileY, goalX, goalY, world, resources, modular);
                npc.CurrentPath = path;
                npc.LastPathGoal = goalPt;
                npc.RepathCooldown = 0.8f;
            }

            // Advance along path
            if (npc.CurrentPath.Count > 0)
            {
                Point next = npc.CurrentPath.Peek();
                float dx = next.X - npc.X;
                float dy = next.Y - npc.Y;
                float dist = (float)Math.Sqrt(dx * dx + dy * dy);

                if (dist <= 0.12f)
                {
                    npc.X = next.X;
                    npc.Y = next.Y;
                    npc.CurrentPath.Dequeue();
                }
                else
                {
                    float step = npc.MoveSpeed * dt;
                    if (step > dist) step = dist;
                    float nx = npc.X + (dx / dist) * step;
                    float ny = npc.Y + (dy / dist) * step;

                    // Gentle separation so NPCs don't overlap on top of each other
                    for (int j = 0; j < Villagers.Count; j++)
                    {
                        NPCData other = Villagers[j];
                        if (other == npc || !string.Equals(other.Biome, npc.Biome, StringComparison.OrdinalIgnoreCase)) continue;
                        float sdx = nx - other.X;
                        float sdy = ny - other.Y;
                        float sdist = (float)Math.Sqrt(sdx * sdx + sdy * sdy);
                        if (sdist > 0.01f && sdist < 0.55f)
                        {
                            nx += (sdx / sdist) * 0.25f * dt;
                            ny += (sdy / sdist) * 0.25f * dt;
                        }
                    }

                    npc.X = nx;
                    npc.Y = ny;
                    npc.IsMoving = true;
                    npc.WalkAnimPhase += dt * 6.5f;

                    if (Math.Abs(dx) > Math.Abs(dy))
                        npc.Facing = dx < 0 ? 2 : 3;
                    else
                        npc.Facing = dy < 0 ? 1 : 0;
                }
            }
            else
            {
                // Fallback direct step if already adjacent to goal OR Antônio walking out of Fazenda along East trail
                float dx = goalX - npc.X;
                float dy = goalY - npc.Y;
                float dist = (float)Math.Sqrt(dx * dx + dy * dy);
                if ((dist <= 1.25f || exitingFarmToVila) && dist > 0.05f)
                {
                    float step = Math.Min(dist, npc.MoveSpeed * dt);
                    npc.X += (dx / dist) * step;
                    npc.Y += (dy / dist) * step;
                    npc.IsMoving = true;
                    npc.WalkAnimPhase += dt * 6.5f;
                    if (Math.Abs(dx) > Math.Abs(dy))
                        npc.Facing = dx < 0 ? 2 : 3;
                    else
                        npc.Facing = dy < 0 ? 1 : 0;
                }
                else
                {
                    npc.IsMoving = false;
                    npc.Facing = 0; // Regra obrigatória: parado = orientação frontal!
                }
            }

            // Complete real door or biome-border transition when NPC physically arrives!
            if (transitioningDoor)
            {
                float doorDist = (float)Math.Sqrt((npc.X - goalX) * (npc.X - goalX) + (npc.Y - goalY) * (npc.Y - goalY));
                if (doorDist <= (exitingFarmToVila ? 1.15f : 0.45f) || (exitingFarmToVila && npc.X >= 54.0f))
                {
                    npc.CurrentPath.Clear();
                    npc.LastPathGoal = new Point(-999, -999);
                    npc.RepathCooldown = 0f;
                    if (exitingFarmToVila)
                    {
                        npc.Biome = "Vila";
                        npc.X = 2.5f;
                        npc.Y = 27.5f;
                        npc.Facing = 3;
                        npc.Activity = NPCActivityState.WalkingToWork;
                    }
                    else if (enteringHome)
                    {
                        npc.Biome = npc.HomeBiome;
                        npc.X = 12f;
                        npc.Y = 17.5f;
                        npc.Facing = 0;
                        npc.Activity = NPCActivityState.WalkingToBed;
                    }
                    else if (exitingHome)
                    {
                        npc.Biome = "Vila";
                        npc.X = npc.HomeDoorX;
                        npc.Y = npc.HomeDoorY + 1.0f;
                        npc.Facing = 0; // Ao sair de casa, assume orientação frontal!
                        npc.Activity = NPCActivityState.WalkingToWork;
                    }
                }
            }
        }

        private static bool IsWalkableForNPC(string biome, int x, int y, int goalX, int goalY, WorldManager world, ResourceSystem resources, ModularBuildingSystem modular = null)
        {
            if (x == goalX && y == goalY) return true;
            if (world.IsTileBlocked(biome, x, y)) return false;
            if (modular != null)
            {
                // NPCs can walk through modular doors (they open them automatically!), but cannot walk through solid modular walls!
                ModularPiece openFix = modular.GetPieceOnLayer(biome, x, y, ModularLayer.OpeningFixture);
                if (openFix != null && openFix.IsDoor) return true;
                if (modular.IsTileBlocked(biome, x, y)) return false;
            }
            if (resources != null && !world.IsInteriorBiome(biome))
            {
                ResourceNode rn = resources.GetNodeAt(biome, x, y);
                if (rn != null && rn.NodeType != ResourceNodeType.SeaShell)
                    return false;
            }
            return true;
        }

        /// <summary>
        /// Grid A* Pathfinding with road-preference cost so NPCs naturally use streets, walk physically through house doors, and avoid walls/trees/rocks/water.
        /// </summary>
        public Queue<Point> FindPathAStar(string biome, int startX, int startY, int goalX, int goalY, WorldManager world, ResourceSystem resources, ModularBuildingSystem modular = null)
        {
            Queue<Point> result = new Queue<Point>();
            int w = world.GetBiomeWidth(biome);
            int h = world.GetBiomeHeight(biome);
            if (startX < 0 || startX >= w || startY < 0 || startY >= h) return result;
            if (goalX < 0 || goalX >= w || goalY < 0 || goalY >= h) return result;
            if (startX == goalX && startY == goalY) return result;

            int total = w * h;
            int[] gScore = new int[total];
            int[] cameFrom = new int[total];
            bool[] closed = new bool[total];
            for (int i = 0; i < total; i++) { gScore[i] = int.MaxValue; cameFrom[i] = -1; }

            int startIdx = startY * w + startX;
            int goalIdx = goalY * w + goalX;
            gScore[startIdx] = 0;

            List<int> open = new List<int>(64) { startIdx };
            int[] fScore = new int[total];
            fScore[startIdx] = (Math.Abs(goalX - startX) + Math.Abs(goalY - startY)) * 10;

            int[] dx = { 1, -1, 0, 0 };
            int[] dy = { 0, 0, 1, -1 };

            int expansions = 0;
            int bestIdx = startIdx;
            int bestDist = Math.Abs(goalX - startX) + Math.Abs(goalY - startY);

            while (open.Count > 0 && expansions < 1400)
            {
                expansions++;
                int bestOpenPos = 0;
                int current = open[0];
                int curF = fScore[current];
                for (int i = 1; i < open.Count; i++)
                {
                    int idx = open[i];
                    if (fScore[idx] < curF)
                    {
                        curF = fScore[idx];
                        current = idx;
                        bestOpenPos = i;
                    }
                }
                open.RemoveAt(bestOpenPos);
                if (closed[current]) continue;
                closed[current] = true;

                int cx = current % w;
                int cy = current / w;
                int manh = Math.Abs(goalX - cx) + Math.Abs(goalY - cy);
                if (manh < bestDist) { bestDist = manh; bestIdx = current; }

                if (current == goalIdx) { bestIdx = goalIdx; break; }

                for (int d = 0; d < 4; d++)
                {
                    int nx = cx + dx[d];
                    int ny = cy + dy[d];
                    if (nx < 0 || nx >= w || ny < 0 || ny >= h) continue;
                    int nIdx = ny * w + nx;
                    if (closed[nIdx]) continue;
                    if (!IsWalkableForNPC(biome, nx, ny, goalX, goalY, world, resources, modular)) continue;

                    // Prefer paved streets & roads in Vila (cost 10 on roads, 14 off-road)
                    int stepCost = (biome == "Vila" && WorldManager.IsVilaRoadTile(nx, ny)) ? 10 : 14;
                    int tentativeG = gScore[current] + stepCost;
                    if (tentativeG < gScore[nIdx])
                    {
                        cameFrom[nIdx] = current;
                        gScore[nIdx] = tentativeG;
                        fScore[nIdx] = tentativeG + (Math.Abs(goalX - nx) + Math.Abs(goalY - ny)) * 10;
                        open.Add(nIdx);
                    }
                }
            }

            List<Point> rev = new List<Point>();
            int trace = bestIdx;
            while (trace != -1 && trace != startIdx)
            {
                rev.Add(new Point(trace % w, trace / w));
                trace = cameFrom[trace];
            }
            for (int i = rev.Count - 1; i >= 0; i--)
                result.Enqueue(rev[i]);

            return result;
        }

        private static readonly string[] NightForestWarnings =
        {
            "Não se aventure pela floresta durante a noite. Existem coisas antigas vivendo por lá.",
            "Quando o sol desaparece, a mata deixa de ser um lugar seguro.",
            "Há criaturas que vagam por essas terras desde muito antes da existência da nossa vila.",
            "Se ouvir alguma coisa se aproximando no escuro, não espere para descobrir o que é."
        };

        public string GetContextualDialogue(NPCData npc, TimeSystem time, string currentBiome)
        {
            if (npc.Activity == NPCActivityState.Sleeping)
                return string.Format("Zzz... ({0} está dormindo tranquilamente em sua cama.)", npc.Name);

            if (time.Weather == WeatherType.Chuvoso && !string.IsNullOrEmpty(npc.RainLine))
                return npc.RainLine;

            float h = time.GetNormalizedHour24();
            // Alertas naturais dos moradores sobre os perigos noturnos da floresta (fim de tarde e noite)
            if ((h >= 15.5f || h < 5.5f) && npc.DialogueIndex % 2 == 0)
            {
                int wIdx = (Math.Abs(npc.Id.GetHashCode()) + npc.DialogueIndex) % NightForestWarnings.Length;
                npc.DialogueIndex++;
                return NightForestWarnings[wIdx];
            }

            if ((h >= 19.5f || h < 5.5f) && !string.IsNullOrEmpty(npc.NightLine))
                return npc.NightLine;

            if (h >= 6.0f && h < 10.5f && npc.DialogueIndex % 3 == 0 && !string.IsNullOrEmpty(npc.MorningLine))
            {
                npc.DialogueIndex++;
                return npc.MorningLine;
            }

            if (string.Equals(currentBiome, npc.HomeBiome, StringComparison.OrdinalIgnoreCase))
                return string.Format("Fique à vontade na minha casa! ({0} — {1})", npc.Title, npc.GetActivityLabel());

            if (npc.GetHearts() >= 4 && npc.DialogueIndex % 4 == 1)
            {
                npc.DialogueIndex++;
                return string.Format("É sempre uma alegria encontrar um grande amigo como você nesta {0} de {1}!",
                    time.GetDayOfWeek(), time.GetSeasonName());
            }

            string baseLine = npc.Dialogues[npc.DialogueIndex % npc.Dialogues.Length];
            npc.DialogueIndex++;
            return baseLine;
        }

        public NPCData GetNPCAtOrNear(string biome, int tileX, int tileY)
        {
            for (int i = 0; i < Villagers.Count; i++)
            {
                NPCData npc = Villagers[i];
                if (string.Equals(npc.Biome, biome, StringComparison.OrdinalIgnoreCase))
                {
                    int dx = Math.Abs(npc.TileX - tileX);
                    int dy = Math.Abs(npc.TileY - tileY);
                    if (dx <= 1 && dy <= 1)
                        return npc;
                }
            }
            return null;
        }

        public List<NPCSaveRecord> ExportSaveRecords()
        {
            List<NPCSaveRecord> list = new List<NPCSaveRecord>(Villagers.Count);
            for (int i = 0; i < Villagers.Count; i++)
            {
                NPCData n = Villagers[i];
                list.Add(new NPCSaveRecord
                {
                    Id = n.Id,
                    Biome = n.Biome,
                    X = n.X,
                    Y = n.Y,
                    ActivityState = (int)n.Activity,
                    FriendshipPoints = n.FriendshipPoints,
                    DialogueIndex = n.DialogueIndex,
                    HomeBiome = n.HomeBiome
                });
            }
            return list;
        }

        public void ImportSaveRecords(List<NPCSaveRecord> records, TimeSystem time)
        {
            if (records != null)
            {
                for (int i = 0; i < records.Count; i++)
                {
                    NPCSaveRecord rec = records[i];
                    NPCData npc = Villagers.Find(v => string.Equals(v.Id, rec.Id, StringComparison.OrdinalIgnoreCase));
                    if (npc == null) continue;
                    npc.FriendshipPoints = rec.FriendshipPoints;
                    npc.DialogueIndex = rec.DialogueIndex;
                    npc.Biome = rec.Biome;
                    npc.X = rec.X;
                    npc.Y = rec.Y;
                    npc.Activity = (NPCActivityState)rec.ActivityState;
                }
            }

            // Guarantee clock consistency: e.g. never leave an NPC in the street at 03:00 if their schedule says Sleeping
            float h = time.GetNormalizedHour24();
            for (int i = 0; i < Villagers.Count; i++)
            {
                NPCData npc = Villagers[i];
                ScheduleSlot slot = GetActiveScheduleSlot(npc, h);
                if (slot != null && slot.Activity == NPCActivityState.Sleeping && !string.Equals(npc.Biome, npc.HomeBiome, StringComparison.OrdinalIgnoreCase))
                {
                    npc.Biome = npc.HomeBiome;
                    npc.X = npc.BedX;
                    npc.Y = npc.BedY;
                    npc.Activity = NPCActivityState.Sleeping;
                }
            }
        }
    }
}
