using System;
using System.Collections.Generic;
using VilaYacanto.NPCs;
using VilaYacanto.Story;

namespace VilaYacanto.Temple
{
    public class IaraTempleSceneStep
    {
        public string HeaderTag { get; set; }
        public string Dialogue { get; set; }
        public float CameraFocusX { get; set; }
        public float CameraFocusY { get; set; }
    }

    /// <summary>
    /// Controla o evento cinematográfico especial de primeira chegada à entrada do Templo dos Dez Altares,
    /// conectando o templo a Iara, Tupã, o ciclo das quatro estações e a missão "O Segredo dos Dez Altares",
    /// além dos diálogos dinâmicos de progresso nas visitas seguintes!
    /// </summary>
    public class IaraTempleEncounterSystem
    {
        public const float TempleEntranceX = 20.5f;
        public const float TempleEntranceY = 12.5f;
        public const float SubsequentVisitIaraX = 27.5f;
        public const float SubsequentVisitIaraY = 22.0f;

        public bool IsIntroActive { get; private set; }
        public int CurrentStepIndex { get; private set; }
        public float AuraPhase { get; private set; }
        public float SpawnAlpha { get; private set; }
        public float ActiveIaraX { get; private set; }
        public float ActiveIaraY { get; private set; }
        public string ActiveIaraBiome { get; private set; }

        public List<IaraTempleSceneStep> IntroSteps { get; private set; }

        public IaraTempleSceneStep CurrentStep
        {
            get
            {
                if (!IsIntroActive || IntroSteps == null || CurrentStepIndex < 0 || CurrentStepIndex >= IntroSteps.Count)
                    return null;
                return IntroSteps[CurrentStepIndex];
            }
        }

        public IaraTempleEncounterSystem()
        {
            IntroSteps = new List<IaraTempleSceneStep>();
            ActiveIaraBiome = "";
        }

        public bool CanInteractWithAltars(StoryManager story)
        {
            return story != null && story.Progress != null && story.Progress.IaraTempleIntroCompleted;
        }

        /// <summary>
        /// Dispara automaticamente na primeira chegada à entrada do templo (Floresta_Templo) ou ao entrar em Templo_Asteca.
        /// Nunca repete após IaraTempleIntroCompleted == true.
        /// </summary>
        public bool CheckAndTriggerFirstArrival(string currentBiome, float playerX, float playerY, StoryManager story)
        {
            if (IsIntroActive || story == null || story.Progress == null) return false;
            if (story.Progress.IaraTempleIntroCompleted) return false;

            bool atMonumentalEntrance = false;
            if (string.Equals(currentBiome, "Floresta_Templo", StringComparison.OrdinalIgnoreCase))
            {
                float dx = playerX - TempleEntranceX;
                float dy = playerY - TempleEntranceY;
                if (dx * dx + dy * dy <= 5.5f * 5.5f)
                    atMonumentalEntrance = true;
            }
            else if (string.Equals(currentBiome, "Templo_Asteca", StringComparison.OrdinalIgnoreCase))
            {
                atMonumentalEntrance = true;
            }

            if (!atMonumentalEntrance) return false;

            StartIntroCinematic(currentBiome, playerX, playerY);
            return true;
        }

        private void StartIntroCinematic(string biome, float playerX, float playerY)
        {
            IntroSteps.Clear();
            IsIntroActive = true;
            CurrentStepIndex = 0;
            AuraPhase = 0f;
            SpawnAlpha = 0.08f;
            ActiveIaraBiome = "";
            ActiveIaraX = -999f;
            ActiveIaraY = -999f;

            float monX = string.Equals(biome, "Floresta_Templo", StringComparison.OrdinalIgnoreCase) ? 20.5f : 27.5f;
            float monY = string.Equals(biome, "Floresta_Templo", StringComparison.OrdinalIgnoreCase) ? 8.0f : 18.0f;
            float pairX = playerX;
            float pairY = playerY;

            // Cena 1: Destaca a entrada monumental antiga (Iara permanece na Floresta Norte — nunca dentro do templo!)
            IntroSteps.Add(new IaraTempleSceneStep
            {
                HeaderTag = "DESCOBERTA ANCESTRAL — O TEMPLO DOS DEZ ALTARES",
                Dialogue = "Inscrição Ancestral: \"Você alcançou o Templo Asteca além da Floresta Leste. Suas pedras erguidas há séculos guardam a magia antiga dos dez altares ligados às quatro estações do vale.\"",
                CameraFocusX = monX, CameraFocusY = monY
            });

            // Cena 2: Revelação sobre os altares e Tupã
            IntroSteps.Add(new IaraTempleSceneStep
            {
                HeaderTag = "O EQUILÍBRIO DOS ESPÍRITOS E TUPÃ",
                Dialogue = "Inscrição Ancestral: \"Os antigos construíram estes dez altares para canalizar a força da natureza, devolver vida a lugares esquecidos e acalmar espíritos tomados pela corrupção como Tupã.\"",
                CameraFocusX = pairX, CameraFocusY = pairY
            });

            // Cena 3: Ciclo das quatro estações e 1º ano
            IntroSteps.Add(new IaraTempleSceneStep
            {
                HeaderTag = "O CICLO DAS QUATRO ESTAÇÕES",
                Dialogue = "Inscrição Ancestral: \"Cada altar exige oferendas colhidas, pescadas ou forjadas ao longo das quatro estações. O ritual final só poderá ser concluído após o ciclo completo do primeiro ano.\"",
                CameraFocusX = pairX, CameraFocusY = pairY
            });

            // Cena 4: Funcionamento das oferendas
            IntroSteps.Add(new IaraTempleSceneStep
            {
                HeaderTag = "COMO DESPERTAR OS DEZ ALTARES",
                Dialogue = "Inscrição Ancestral: \"Examine cada um dos dez altares no interior do templo para revelar o que os espíritos pedem. Quando todos brilharem em harmonia, a Caipora despertará o poder final do vale.\"",
                CameraFocusX = pairX, CameraFocusY = pairY
            });
        }

        public void Update(float dt)
        {
            AuraPhase += dt * 2.6f;
            if (IsIntroActive)
                SpawnAlpha = Math.Min(1f, SpawnAlpha + dt * 1.4f);
        }

        /// <summary>
        /// Avança a cena da primeira chegada. Quando conclui, salva a conclusão, atualiza enciclopédia/mapa
        /// e libera os 10 altares e a missão "O Segredo dos Dez Altares"!
        /// </summary>
        public bool AdvanceIntroStep(StoryManager story)
        {
            if (!IsIntroActive) return true;
            CurrentStepIndex++;
            if (CurrentStepIndex >= IntroSteps.Count)
            {
                IsIntroActive = false;
                if (story != null && story.Progress != null)
                {
                    story.Progress.IaraTempleIntroCompleted = true;
                    story.Progress.TempleDiscovered = true;
                    story.Progress.TempleMapMarked = true;
                    story.RecordBiomeVisited("Floresta_Templo");
                    story.RecordBiomeVisited("Templo_Asteca");
                }
                return true;
            }
            return false;
        }

        /// <summary>
        /// Regra de progressão: Iara permanece exclusivamente na Floresta Norte, NUNCA dentro do Templo Asteca.
        /// Ao chegar ao templo pela primeira vez, as inscrições ancestrais nas pedras revelam o segredo dos 10 altares!
        /// </summary>
        public bool IsSubsequentVisitIaraVisible(string currentBiome, StoryManager story)
        {
            return false;
        }

        public bool IsPlayerNearTempleIara(string currentBiome, float px, float py, StoryManager story, float maxDist = 2.4f)
        {
            if (!IsSubsequentVisitIaraVisible(currentBiome, story)) return false;
            float dx = SubsequentVisitIaraX - px;
            float dy = SubsequentVisitIaraY - py;
            return (dx * dx + dy * dy) <= (maxDist * maxDist);
        }

        /// <summary>
        /// Gera diálogo curto e dinâmico de progresso para visitas posteriores ao templo (incluindo comentários
        /// sobre altares concluídos e preparação para o evento final da Caipora e do avião P-32!).
        /// </summary>
        public string BuildProgressDialogue(StoryManager story, TenAltarsSystem altars)
        {
            if (story == null || story.Progress == null || altars == null)
                return "Iara: \"Examine os altares com calma. Cada oferenda fortalece o equilíbrio da floresta.\"";

            int completed = altars.GetCompletedCount(story);
            int lastAltar = story.Progress.LastCompletedAltarNumber;

            if (completed >= 10 || story.Progress.PlaneP32Restored)
            {
                return "Iara: \"Todos os dez altares despertaram! A harmonia retornou à mata, a corrupção recua e a Caipora prepara a restauração final do seu avião P-32. Você mudou o destino de Vila Yacanto!\"";
            }

            if (completed == 9)
            {
                return "Iara: \"Nove altares já brilham com a força da natureza! Agora resta apenas o décimo altar — quando o ciclo completo do primeiro ano se encerrar, a Caipora cumprirá sua promessa final.\"";
            }

            if (completed > 0 && lastAltar > 0)
            {
                AltarDefinition def = altars.GetAltar(lastAltar);
                string aName = def != null ? def.Name : ("Altar " + lastAltar);
                string reward = def != null ? def.RewardTitle : "uma nova bênção";
                return string.Format(
                    "Iara: \"Senti a floresta vibrar quando você concluiu o {0} ({1})! Já são {2} de 10 altares restaurados — Tupã começa a sentir o equilíbrio retornando.\"",
                    aName, reward, completed);
            }

            return "Iara: \"Os dez altares aguardam em silêncio. Examine cada pedra esculpida para descobrir o que a natureza pede — sem pressa, seguindo o ritmo das quatro estações.\"";
        }

        public NPCData CreateTempleIaraProxyNpc()
        {
            return new NPCData
            {
                Id = "SPIRIT_Iara_Temple",
                Name = "Iara",
                Title = "Espírito Guardião da Floresta",
                Biome = "Templo_Asteca",
                X = SubsequentVisitIaraX,
                Y = SubsequentVisitIaraY,
                SpritePath = "Magic/iara_spirit.png",
                PortraitPath = "Magic/iara_portrait.png",
                FriendshipPoints = 0
            };
        }
    }
}
