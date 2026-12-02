using System;
using System.Collections.Generic;
using System.Drawing;
using VilaYacanto.Audio;
using VilaYacanto.Inventory;
using VilaYacanto.Player;
using VilaYacanto.SaveSystem;
using VilaYacanto.UI;

namespace VilaYacanto.Story
{
    public enum IntroPhase
    {
        Inactive,
        Narration,
        AwakeningFade,
        AntonioEncounter,
        NameChoice,
        PostChoiceDialogue,
        CrashWreckageThoughts,
        VillageNameRecoveryThoughts
    }

    public class IntroSequenceController
    {
        public IntroPhase Phase { get; private set; }
        public bool IsActive { get { return Phase != IntroPhase.Inactive; } }
        public int NarrationIndex { get; private set; }
        public int DialogueIndex { get; private set; }
        public float PhaseTimer { get; private set; }
        public float PlaneFlyX { get; private set; }
        public float PlaneFlyY { get; private set; }
        public float CrashFlashAlpha { get; private set; }
        public float AwakeningDarkAlpha { get; private set; }
        public float AntonioWalkX { get; private set; }
        public bool AntonioExitingFarm { get; set; }
        public bool CanSkip { get; private set; }
        public string LastToolDeliveryBanner { get; private set; }

        private string _playerName = "Viajante";
        private bool _choseUnknownName = true;
        private StoryManager _story;
        private InventorySystem _inventory;
        private AudioManager _audio;
        private GameSettings _settings;

        private static readonly string[] NarrationBeats =
        {
            "Naquela manhã, o céu de Vila Yacanto parecia tranquilo. Os moradores seguiam suas rotinas, os animais pastavam e o vento atravessava lentamente a floresta amazônica.",
            "Mas a tranquilidade foi interrompida por um barulho ensurdecedor.",
            "Um avião P-32 surgiu entre as nuvens, perdendo altitude de maneira descontrolada. Antes que alguém pudesse compreender o que estava acontecendo, a aeronave desapareceu atrás das árvores.",
            "Segundos depois, uma forte explosão ecoou pela região.",
            "Os moradores correram em direção ao local da queda. Entre os destroços retorcidos, encontraram uma pessoa ainda viva.",
            "Era um desconhecido. Seu corpo estava ferido, suas roupas estavam sujas e sua memória parecia ter desaparecido por completo.",
            "Ele não sabia seu nome, não reconhecia o lugar e não conseguia se lembrar de onde vinha.",
            "Ninguém sabia ao certo o que havia acontecido naquele avião. E, enquanto Vila Yacanto tentava compreender o acidente, uma nova história começava para aquele estranho sobrevivente."
        };

        private static readonly string[] AntonioPreLines =
        {
            "Antônio: Ei! Você consegue me ouvir?",
            "Antônio: Graças a Deus... Achei que não tivesse sobrevivido.",
            "Antônio: Eu vi o avião cair. Estava trabalhando quando ouvi aquele barulho. Nunca vi uma coisa dessas!",
            "Antônio: Você estava entre os destroços. Precisa ficar calmo.",
            "Antônio: Como você se chama?"
        };

        private static readonly string[] CrashWreckageThoughtLines =
        {
            "Meu Deus... O que aconteceu?",
            "O avião... Está completamente destruído. Como eu sobrevivi a isso?",
            "É um milagre eu não ter me machucado gravemente. Meu corpo está inteiro, mas minha cabeça... Dói muito. Devo ter batido com força durante a queda.",
            "Eu não consigo me lembrar de nada. Não sei quem sou, de onde vim ou para onde estava indo. É como se alguém tivesse apagado tudo da minha memória.",
            "Espera... Tem alguma coisa...",
            "Antes da queda, eu me lembro de ter visto uma vila. Uma pequena comunidade ribeirinha, cercada pela floresta. É a única lembrança que ainda tenho.",
            "Talvez aquela vila seja a minha única pista.",
            "Aquele caminho parece uma trilha... Talvez leve até algum lugar habitado. Não posso ficar aqui entre esses destroços. Preciso descobrir onde estou e encontrar alguém que possa me ajudar.",
            "Talvez, quando chegar àquela vila, eu consiga descobrir quem sou... e o que aconteceu comigo."
        };

        private string[] _villageRecoveryLines;
        private string[] _postChoiceLines;

        public bool IsThoughtSequenceActive
        {
            get { return Phase == IntroPhase.CrashWreckageThoughts || Phase == IntroPhase.VillageNameRecoveryThoughts; }
        }

        public static string[] BuildVillageNameRecoveryLines(string chosenPlayerName)
        {
            string nome = string.IsNullOrWhiteSpace(chosenPlayerName) ? "Viajante" : chosenPlayerName.Trim();
            return new[]
            {
                "Então... é aqui. A vila que eu vi antes da queda...",
                "Parece familiar, mas não consigo entender o motivo. Talvez alguém daqui possa me ajudar a descobrir o que aconteceu.",
                "Espera... Minha cabeça... Estou me lembrando de alguma coisa!",
                "Meu nome... Eu sei meu nome!",
                string.Format("{0}... É esse! Meu nome é {0}!", nome),
                "Como pude esquecer uma coisa tão importante?",
                "Ainda não consigo me lembrar de mais nada. Não sei de onde vim, quem estava comigo naquele avião ou por que estava voando por esta região.",
                "Mas agora tenho pelo menos uma coisa de volta: meu nome.",
                "Preciso encontrar alguém nesta vila. Talvez seus moradores possam me ajudar a recuperar o restante da minha memória."
            };
        }

        public string GetActiveThoughtLine()
        {
            if (Phase == IntroPhase.CrashWreckageThoughts)
                return CrashWreckageThoughtLines[Math.Max(0, Math.Min(DialogueIndex, CrashWreckageThoughtLines.Length - 1))];
            if (Phase == IntroPhase.VillageNameRecoveryThoughts && _villageRecoveryLines != null && _villageRecoveryLines.Length > 0)
                return _villageRecoveryLines[Math.Max(0, Math.Min(DialogueIndex, _villageRecoveryLines.Length - 1))];
            return "";
        }

        /// <summary>
        /// MOMENTO 1 — O Despertar nos Destroços do Avião (Fazenda, após a introdução cinematográfica do P-32).
        /// Nunca revela o nome do personagem e nunca se repete após concluído.
        /// </summary>
        public bool StartCrashWreckageThoughts(PlayerController player, StoryManager story, AudioManager audio, GameSettings settings)
        {
            if (story == null || story.Progress == null || story.Progress.introducao_destrocos_concluida)
                return false;

            _playerName = (player != null && !string.IsNullOrWhiteSpace(player.Name)) ? player.Name.Trim() : "Viajante";
            _story = story;
            _audio = audio;
            _settings = settings;
            CanSkip = false;
            LastToolDeliveryBanner = "";

            Phase = IntroPhase.CrashWreckageThoughts;
            DialogueIndex = 0;
            PhaseTimer = 0f;
            CrashFlashAlpha = 0f;
            AwakeningDarkAlpha = 0f;
            AmazonianDialogueBox.ResetAnimation(CrashWreckageThoughtLines[0]);

            if (_audio != null)
            {
                _audio.SyncVolumes(_settings);
                _audio.Play("Nature/birds_chirp.wav", AudioCategory.Nature, 0.55f, 0.06f, 0f, 100);
            }
            return true;
        }

        /// <summary>
        /// MOMENTO 2 — Recuperação do Nome ao Chegar à Vila pela primeira vez.
        /// Substitui automaticamente {NOME_DO_PERSONAGEM} pelo nome escolhido na criação e nunca se repete após concluído.
        /// </summary>
        public bool StartVillageNameRecoveryThoughts(PlayerController player, StoryManager story, AudioManager audio, GameSettings settings)
        {
            if (story == null || story.Progress == null || story.Progress.nome_recuperado_na_vila)
                return false;

            _playerName = (player != null && !string.IsNullOrWhiteSpace(player.Name)) ? player.Name.Trim() : "Viajante";
            _story = story;
            _audio = audio;
            _settings = settings;
            CanSkip = false;
            LastToolDeliveryBanner = "";
            _villageRecoveryLines = BuildVillageNameRecoveryLines(_playerName);

            Phase = IntroPhase.VillageNameRecoveryThoughts;
            DialogueIndex = 0;
            PhaseTimer = 0f;
            CrashFlashAlpha = 0f;
            AwakeningDarkAlpha = 0f;
            AmazonianDialogueBox.ResetAnimation(_villageRecoveryLines[0]);

            if (_audio != null)
            {
                _audio.SyncVolumes(_settings);
                _audio.Play("Nature/birds_chirp.wav", AudioCategory.Nature, 0.50f, 0.05f, 0f, 100);
            }
            return true;
        }

        public IntroSequenceController()
        {
            Phase = IntroPhase.Inactive;
        }

        public void StartIntro(PlayerController player, StoryManager story, AudioManager audio, GameSettings settings, InventorySystem inventory = null)
        {
            _playerName = player.Name;
            _story = story;
            _inventory = inventory;
            _audio = audio;
            _settings = settings;
            LastToolDeliveryBanner = "";
            CanSkip = settings != null && settings.HasWatchedIntroOnce;

            Phase = IntroPhase.Narration;
            NarrationIndex = 0;
            DialogueIndex = 0;
            PhaseTimer = 0f;
            PlaneFlyX = -120f;
            PlaneFlyY = 60f;
            CrashFlashAlpha = 0f;
            AwakeningDarkAlpha = 0f;
            AntonioWalkX = 16.5f;
            AmazonianDialogueBox.ResetAnimation(NarrationBeats[0]);

            if (_audio != null)
            {
                _audio.SyncVolumes(_settings);
                _audio.Play("Nature/birds_chirp.wav", AudioCategory.Nature, 0.72f, 0.08f, 0f, 100);
            }
        }

        public void SkipIfAllowed()
        {
            if (!CanSkip || !IsActive) return;
            CompleteIntro(false);
        }

        public void Update(float dt)
        {
            if (!IsActive) return;
            PhaseTimer += dt;

            if (CrashFlashAlpha > 0f)
                CrashFlashAlpha = Math.Max(0f, CrashFlashAlpha - dt * 1.8f);

            if (Phase == IntroPhase.Narration && NarrationIndex == 2)
            {
                PlaneFlyX += 320f * dt;
                PlaneFlyY += 105f * dt;
            }
            else if (Phase == IntroPhase.AwakeningFade)
            {
                if (PhaseTimer < 1.2f)
                    AwakeningDarkAlpha = Math.Min(0.95f, PhaseTimer / 0.8f);
                else if (PhaseTimer < 2.6f)
                {
                    AwakeningDarkAlpha = Math.Max(0f, 1.0f - (PhaseTimer - 1.2f) / 1.4f);
                    AntonioWalkX = Math.Max(12.0f, AntonioWalkX - 2.8f * dt);
                }
                else
                {
                    AwakeningDarkAlpha = 0f;
                    AntonioWalkX = 12.0f;
                    Phase = IntroPhase.AntonioEncounter;
                    DialogueIndex = 0;
                    AmazonianDialogueBox.ResetAnimation(AntonioPreLines[0]);
                }
            }
        }

        public void AdvanceInput()
        {
            if (!IsActive) return;

            if (Phase == IntroPhase.Narration)
            {
                string curBeat = NarrationBeats[Math.Min(NarrationIndex, NarrationBeats.Length - 1)];
                if (!AmazonianDialogueBox.IsTextFullyRevealed(curBeat))
                {
                    AmazonianDialogueBox.CompleteTextRevealImmediately(curBeat);
                    return;
                }

                NarrationIndex++;
                PhaseTimer = 0f;
                if (NarrationIndex == 1 && _audio != null)
                {
                    _audio.Play("Airplane/p32_engine_run.wav", AudioCategory.Sfx, 0.75f, 0.03f, -0.3f, 80);
                    _audio.Play("Airplane/p32_engine_fail.wav", AudioCategory.Sfx, 0.88f, 0.03f, 0f, 80);
                }
                else if (NarrationIndex == 2)
                {
                    PlaneFlyX = -90f; PlaneFlyY = 48f;
                    if (_audio != null) _audio.Play("Airplane/p32_dive_wind.wav", AudioCategory.Sfx, 0.85f, 0.04f, 0.1f, 80);
                }
                else if (NarrationIndex == 3)
                {
                    CrashFlashAlpha = 0.95f;
                    if (_audio != null)
                    {
                        _audio.Play("Airplane/p32_crash_impact.wav", AudioCategory.Sfx, 0.98f, 0.02f, 0f, 80);
                        _audio.Play("Airplane/p32_debris_crackle.wav", AudioCategory.Ambience, 0.72f, 0.06f, 0.15f, 80);
                    }
                }
                else if (NarrationIndex == 5 && _audio != null)
                {
                    _audio.Play("Airplane/p32_awaken_tone.wav", AudioCategory.Music, 0.75f, 0.02f, 0f, 80);
                }

                if (NarrationIndex >= NarrationBeats.Length)
                {
                    Phase = IntroPhase.AwakeningFade;
                    PhaseTimer = 0f;
                    AwakeningDarkAlpha = 0f;
                    if (_audio != null) _audio.Play("Environment/crash_fire_loop.wav", AudioCategory.Ambience, 0.45f, 0.04f, 0f, 100);
                }
            }
            else if (Phase == IntroPhase.AntonioEncounter)
            {
                string curLine = AntonioPreLines[Math.Min(DialogueIndex, AntonioPreLines.Length - 1)];
                if (!AmazonianDialogueBox.IsTextFullyRevealed(curLine))
                {
                    AmazonianDialogueBox.CompleteTextRevealImmediately(curLine);
                    return;
                }
                if (_audio != null) _audio.Play("NPCs/npc_talk.wav", AudioCategory.Sfx, 0.65f, 0.09f, 0f, 80);
                DialogueIndex++;
                if (DialogueIndex >= AntonioPreLines.Length)
                {
                    Phase = IntroPhase.NameChoice;
                }
            }
            else if (Phase == IntroPhase.CrashWreckageThoughts)
            {
                string curLine = CrashWreckageThoughtLines[Math.Min(DialogueIndex, CrashWreckageThoughtLines.Length - 1)];
                if (!AmazonianDialogueBox.IsTextFullyRevealed(curLine))
                {
                    AmazonianDialogueBox.CompleteTextRevealImmediately(curLine);
                    return;
                }
                if (AmazonianDialogueBox.AdvancePageIfAvailable())
                    return;

                DialogueIndex++;
                PhaseTimer = 0f;
                if (DialogueIndex >= CrashWreckageThoughtLines.Length)
                {
                    Phase = IntroPhase.Inactive;
                    if (_story != null && _story.Progress != null)
                    {
                        _story.Progress.introducao_destrocos_concluida = true;
                        _story.Progress.IntroCompleted = true;
                    }
                    LastToolDeliveryBanner = "A trilha a leste parece levar para fora da floresta... Siga até a vila.";
                }
                else
                {
                    AmazonianDialogueBox.ResetAnimation(CrashWreckageThoughtLines[DialogueIndex]);
                }
            }
            else if (Phase == IntroPhase.VillageNameRecoveryThoughts)
            {
                if (_villageRecoveryLines == null || _villageRecoveryLines.Length == 0)
                {
                    Phase = IntroPhase.Inactive;
                    return;
                }
                string curLine = _villageRecoveryLines[Math.Min(DialogueIndex, _villageRecoveryLines.Length - 1)];
                if (!AmazonianDialogueBox.IsTextFullyRevealed(curLine))
                {
                    AmazonianDialogueBox.CompleteTextRevealImmediately(curLine);
                    return;
                }
                if (AmazonianDialogueBox.AdvancePageIfAvailable())
                    return;

                DialogueIndex++;
                PhaseTimer = 0f;
                if (DialogueIndex == 4 && _audio != null)
                {
                    // Tom suave no momento exato em que o protagonista lembra o próprio nome!
                    _audio.Play("Airplane/p32_awaken_tone.wav", AudioCategory.Music, 0.55f, 0.02f, 0f, 80);
                }
                if (DialogueIndex >= _villageRecoveryLines.Length)
                {
                    Phase = IntroPhase.Inactive;
                    if (_story != null && _story.Progress != null)
                    {
                        _story.Progress.nome_recuperado_na_vila = true;
                        _story.Progress.RememberedOwnName = true;
                    }
                    LastToolDeliveryBanner = string.Format("Memória recuperada: seu nome é {0}! Converse com os moradores de Vila Yacanto.", _playerName);
                }
                else
                {
                    AmazonianDialogueBox.ResetAnimation(_villageRecoveryLines[DialogueIndex]);
                }
            }
            else if (Phase == IntroPhase.PostChoiceDialogue)
            {
                string curLine = _postChoiceLines[Math.Min(DialogueIndex, _postChoiceLines.Length - 1)];
                if (!AmazonianDialogueBox.IsTextFullyRevealed(curLine))
                {
                    AmazonianDialogueBox.CompleteTextRevealImmediately(curLine);
                    return;
                }
                if (_audio != null) _audio.Play("NPCs/npc_talk.wav", AudioCategory.Sfx, 0.65f, 0.09f, 0f, 80);
                DialogueIndex++;
                if (_postChoiceLines == null || DialogueIndex >= _postChoiceLines.Length)
                {
                    CompleteIntro(!_choseUnknownName);
                }
            }
        }

        public void ChooseNameResponse(bool sayDontKnow)
        {
            if (Phase != IntroPhase.NameChoice) return;
            _choseUnknownName = sayDontKnow;
            if (sayDontKnow)
            {
                _postChoiceLines = new[]
                {
                    "Você: Eu... não sei.",
                    "Antônio: Como assim não sabe?",
                    "Você: Não me lembro de nada. Não sei quem sou, de onde vim ou como cheguei aqui.",
                    "Antônio: Você perdeu a memória... Meu Deus!",
                    "Antônio: Meu nome é Antônio. Seja lá quem você for, agora está em Vila Yacanto.",
                    "Antônio: Você vai precisar dessas ferramentas para começar sua nova vida por aqui.",
                    "Antônio: Trouxe uma Picareta, um Machado, uma Enxada, um Regador, uma Vara de Pesca, além de um Arco Simples e 20 Flechas para sua proteção e caça.",
                    "Antônio: Cuide bem deles. Pressione [TAB] para abrir seu Painel de Vida e organizar sua jornada!"
                };
            }
            else
            {
                _postChoiceLines = new[]
                {
                    string.Format("Você: Acho que me chamo {0}... mas é a única coisa que vem à mente.", _playerName),
                    "Antônio: E de onde você vinha naquele avião P-32?",
                    "Você: Não me lembro de nada... Nem de onde vim, nem por que estava lá.",
                    string.Format("Antônio: Meu nome é Antônio. Bem-vindo(a) a Vila Yacanto, {0}.", _playerName),
                    "Antônio: Você vai precisar dessas ferramentas para começar sua nova vida por aqui.",
                    "Antônio: Trouxe uma Picareta, um Machado, uma Enxada, um Regador, uma Vara de Pesca, além de um Arco Simples e 20 Flechas para sua proteção e caça.",
                    "Antônio: Cuide bem deles. Pressione [TAB] para abrir seu Painel de Vida e organizar sua jornada!"
                };
            }
            Phase = IntroPhase.PostChoiceDialogue;
            DialogueIndex = 0;
            AmazonianDialogueBox.ResetAnimation(_postChoiceLines[0]);
        }

        private void CompleteIntro(bool rememberedName)
        {
            Phase = IntroPhase.Inactive;
            AntonioExitingFarm = true; // Antônio caminha fisicamente até a saída leste da fazenda!
            if (_story != null)
            {
                _story.Progress.IntroCompleted = true;
                _story.Progress.AntonioMet = true;
                _story.Progress.RememberedOwnName = rememberedName;
                string toolNotif;
                if (_story.DeliverStarterTools(_inventory, out toolNotif))
                {
                    LastToolDeliveryBanner = toolNotif;
                    if (_audio != null) _audio.Play("UI/coin_chime.wav", AudioCategory.UI, 0.85f, 0.03f, 0f, 50);
                }
            }
            if (_settings != null)
            {
                _settings.HasWatchedIntroOnce = true;
            }
        }

        public void HandleClick(Point pt, int w, int h)
        {
            if (!IsActive) return;

            if (CanSkip && new Rectangle(w - 190, 18, 170, 32).Contains(pt))
            {
                SkipIfAllowed();
                return;
            }

            if (Phase == IntroPhase.NameChoice)
            {
                Rectangle box = new Rectangle(90, h - 185, w - 180, 150);
                int contentX = box.X + 126;
                int cy = box.Y + 20 + 68;
                if (new Rectangle(contentX, cy, box.Right - contentX - 28, 32).Contains(pt)) { ChooseNameResponse(true); return; }
                if (new Rectangle(contentX, cy + 36, box.Right - contentX - 28, 32).Contains(pt)) { ChooseNameResponse(false); return; }
                return;
            }

            AdvanceInput();
        }

        public void DrawOverlay(Graphics g, int w, int h, Image antonioPortrait, Func<string, Image> getSprite = null, Image playerPortrait = null)
        {
            if (!IsActive) return;

            if (Phase == IntroPhase.Narration && NarrationIndex == 2)
            {
                float px = PlaneFlyX;
                float py = PlaneFlyY;
                using (Brush sm = new SolidBrush(Color.FromArgb(145, 70, 70, 78)))
                {
                    g.FillEllipse(sm, px - 28, py - 12, 22, 14);
                    g.FillEllipse(sm, px - 52, py - 20, 26, 16);
                }
                g.FillPolygon(Brushes.WhiteSmoke, new[] { new PointF(px, py), new PointF(px + 34, py + 12), new PointF(px + 26, py + 20), new PointF(px - 6, py + 8) });
                g.FillPolygon(Brushes.Crimson, new[] { new PointF(px + 10, py + 4), new PointF(px + 26, py + 10), new PointF(px + 20, py + 15) });
            }

            if (CrashFlashAlpha > 0.02f)
            {
                using (Brush fb = new SolidBrush(Color.FromArgb((int)(CrashFlashAlpha * 245), 255, 228, 175)))
                    g.FillRectangle(fb, 0, 0, w, h);
            }

            if (AwakeningDarkAlpha > 0.02f)
            {
                using (Brush db = new SolidBrush(Color.FromArgb((int)(AwakeningDarkAlpha * 255), 6, 8, 14)))
                    g.FillRectangle(db, 0, 0, w, h);
            }

            Rectangle box = new Rectangle(90, h - 185, w - 180, 150);

            if (Phase == IntroPhase.Narration)
            {
                string text = NarrationBeats[Math.Min(NarrationIndex, NarrationBeats.Length - 1)];
                AmazonianDialogueBox.DrawDialogue(
                    g, box,
                    "VILA YACANTO — UM ESTRANHO COMEÇO",
                    string.Format("Prólogo ({0}/{1})", NarrationIndex + 1, NarrationBeats.Length),
                    text, null, PhaseTimer, getSprite);
            }
            else if (Phase == IntroPhase.AntonioEncounter || Phase == IntroPhase.PostChoiceDialogue)
            {
                string line = (Phase == IntroPhase.AntonioEncounter)
                    ? AntonioPreLines[Math.Min(DialogueIndex, AntonioPreLines.Length - 1)]
                    : _postChoiceLines[Math.Min(DialogueIndex, _postChoiceLines.Length - 1)];
                bool isAntonio = line.StartsWith("Antônio:");
                AmazonianDialogueBox.DrawDialogue(
                    g, box,
                    isAntonio ? "Antônio" : _playerName,
                    isAntonio ? "Morador & Guia de Vila Yacanto" : "Sobrevivente do P-32",
                    line, isAntonio ? antonioPortrait : null, PhaseTimer, getSprite);
            }
            else if (Phase == IntroPhase.CrashWreckageThoughts)
            {
                string line = CrashWreckageThoughtLines[Math.Min(DialogueIndex, CrashWreckageThoughtLines.Length - 1)];
                AmazonianDialogueBox.DrawDialogue(
                    g, box,
                    "Pensamento",
                    string.Format("Destroços do P-32 ({0}/{1})", DialogueIndex + 1, CrashWreckageThoughtLines.Length),
                    line, playerPortrait, PhaseTimer, getSprite, null, -1,
                    "Toque ou pressione [Espaço] / [E] para continuar...",
                    isThought: true);
            }
            else if (Phase == IntroPhase.VillageNameRecoveryThoughts && _villageRecoveryLines != null && _villageRecoveryLines.Length > 0)
            {
                int idx = Math.Min(DialogueIndex, _villageRecoveryLines.Length - 1);
                string line = _villageRecoveryLines[idx];
                bool nameRevealedNow = idx >= 4;
                AmazonianDialogueBox.DrawDialogue(
                    g, box,
                    nameRevealedNow ? _playerName : "Pensamento",
                    string.Format(nameRevealedNow ? "Pensamento • Vila Yacanto ({0}/{1})" : "Entrada da Vila ({0}/{1})", idx + 1, _villageRecoveryLines.Length),
                    line, playerPortrait, PhaseTimer, getSprite, null, -1,
                    "Toque ou pressione [Espaço] / [E] para continuar...",
                    isThought: true);
            }
            else if (Phase == IntroPhase.NameChoice)
            {
                string[] choices =
                {
                    "[1] \"Eu... não sei. Não me lembro de nada.\"",
                    string.Format("[2] \"Acho que... {0}? Mas não lembro de onde vim.\"", _playerName)
                };
                AmazonianDialogueBox.DrawDialogue(
                    g, box,
                    "Antônio",
                    "Escolha sua resposta ([1], [2] ou Clique)",
                    "Antônio pergunta com preocupação: \"Como você se chama?\"",
                    antonioPortrait, PhaseTimer, getSprite, choices, 0);
            }

            if (CanSkip)
            {
                using (Font sf = new Font("Segoe UI", 8.5f, FontStyle.Bold))
                    MainMenuController.DrawMenuButton(g, new Rectangle(w - 190, 18, 170, 32), "PULAR INTRO [S]", Color.DarkSlateGray, sf);
            }
        }
    }
}
