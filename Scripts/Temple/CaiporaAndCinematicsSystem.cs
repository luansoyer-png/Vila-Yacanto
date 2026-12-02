using System;
using System.Collections.Generic;
using VilaYacanto.Combat;
using VilaYacanto.Story;

namespace VilaYacanto.Temple
{
    public enum CaiporaCinematicKind
    {
        None = 0,
        AltarGenericBlessing = 1,
        Altar2BoatRestoration = 2,
        Altar6FarmProtection = 3,
        Altar10PlaneP32Finale = 4
    }

    public class CaiporaSceneStep
    {
        public string Title { get; set; }
        public string Dialogue { get; set; }
        public string TargetBiome { get; set; }
        public float CaiporaX { get; set; }
        public float CaiporaY { get; set; }
        public bool TriggerWaveEffect { get; set; }
        public bool TriggerRestoredVisual { get; set; }
    }

    /// <summary>
    /// Controla a entidade espiritual Caipora (Guardiã da Floresta) e as cenas cinematográficas
    /// in-world de restauração dos 10 Altares, do Barco da Praia, da Proteção da Fazenda e do Avião P-32!
    /// </summary>
    public class CaiporaAndCinematicsSystem
    {
        public bool IsCinematicActive { get; private set; }
        public CaiporaCinematicKind ActiveKind { get; private set; }
        public int ActiveAltarNumber { get; private set; }
        public int CurrentStepIndex { get; private set; }
        public float SceneTimer { get; private set; }
        public float WaveRadiusTiles { get; private set; }
        public float AuraPhase { get; private set; }

        public List<CaiporaSceneStep> Steps { get; private set; }

        public CaiporaSceneStep CurrentStep
        {
            get
            {
                if (!IsCinematicActive || Steps == null || CurrentStepIndex < 0 || CurrentStepIndex >= Steps.Count)
                    return null;
                return Steps[CurrentStepIndex];
            }
        }

        public CaiporaAndCinematicsSystem()
        {
            Steps = new List<CaiporaSceneStep>();
        }

        public void StartAltarCinematic(int altarNumber, AltarDefinition altarDef, StoryManager story, NocturnalCreatureSystem creatures)
        {
            Steps.Clear();
            ActiveAltarNumber = altarNumber;
            CurrentStepIndex = 0;
            SceneTimer = 0f;
            WaveRadiusTiles = 0.5f;
            IsCinematicActive = true;

            if (story != null && story.Progress != null)
            {
                if (story.Progress.CompletedCaiporaEvents == null)
                    story.Progress.CompletedCaiporaEvents = new List<string>();
                string evKey = "caipora_altar_" + altarNumber;
                if (!story.Progress.CompletedCaiporaEvents.Contains(evKey))
                    story.Progress.CompletedCaiporaEvents.Add(evKey);
            }

            if (altarNumber == 2)
            {
                ActiveKind = CaiporaCinematicKind.Altar2BoatRestoration;
                Steps.Add(new CaiporaSceneStep
                {
                    Title = "A CAIPORA — RESTAURAÇÃO DO BARCO",
                    Dialogue = "Caipora: \"Você respeitou o ritmo das estações, da chuva e das marés... Venha até a praia. As águas devolvem o que a floresta abençoa.\"",
                    TargetBiome = "Praia", CaiporaX = 16f, CaiporaY = 19.5f, TriggerWaveEffect = true
                });
                Steps.Add(new CaiporaSceneStep
                {
                    Title = "O BARCO ABANDONADO RENASCE",
                    Dialogue = "Luzes verde-douradas envolvem a embarcação na areia. Madeiras quebradas se reconstituem diante dos seus olhos! Caipora: \"O barco agora é seu. Navegue pelo mar de Yacanto até a Ilha Ancestral!\"",
                    TargetBiome = "Praia", CaiporaX = 16f, CaiporaY = 19.5f, TriggerWaveEffect = true, TriggerRestoredVisual = true
                });
            }
            else if (altarNumber == 6)
            {
                ActiveKind = CaiporaCinematicKind.Altar6FarmProtection;
                if (creatures != null) creatures.PurgeHostilesInFarm();
                Steps.Add(new CaiporaSceneStep
                {
                    Title = "A CAIPORA — PROTEÇÃO DA FAZENDA",
                    Dialogue = "Caipora: \"Sua oferenda honra o equilíbrio da caça. Esta terra onde você reconstruiu seu lar não será mais atormentada pelas sombras.\"",
                    TargetBiome = "Fazenda", CaiporaX = 18f, CaiporaY = 14f, TriggerWaveEffect = true
                });
                Steps.Add(new CaiporaSceneStep
                {
                    Title = "ONDA DE PROTEÇÃO ESPIRITUAL",
                    Dialogue = "Uma onda luminosa percorre toda a Fazenda! As criaturas hostis fogem para longe, enquanto os animais pacíficos permanecem seguros. As florestas continuam selvagens, mas a fazenda agora é um refúgio permanente.",
                    TargetBiome = "Fazenda", CaiporaX = 18f, CaiporaY = 14f, TriggerWaveEffect = true, TriggerRestoredVisual = true
                });
            }
            else if (altarNumber == 10)
            {
                ActiveKind = CaiporaCinematicKind.Altar10PlaneP32Finale;
                // 4 cenas oficiais da restauração final do avião P-32!
                Steps.Add(new CaiporaSceneStep
                {
                    Title = "CENA 1 — O CHAMADO DOS DEZ ALTARES",
                    Dialogue = "Todos os dez altares do Templo Asteca brilham em harmonia dourada! Caipora: \"Você atravessou as quatro estações, respeitou a mata e devolveu o equilíbrio ao vale. Chegou a hora de cumprir minha última promessa.\"",
                    TargetBiome = "Templo_Asteca", CaiporaX = 27.5f, CaiporaY = 10f, TriggerWaveEffect = true
                });
                Steps.Add(new CaiporaSceneStep
                {
                    Title = "CENA 2 — A JORNADA ATÉ O AVIÃO P-32",
                    Dialogue = "A Caipora guia você pela floresta enquanto flores e folhas luminosas brotam ao longo do caminho até a Fazenda, onde repousam os destroços do P-32.",
                    TargetBiome = "Fazenda", CaiporaX = 12f, CaiporaY = 11f, TriggerWaveEffect = true
                });
                Steps.Add(new CaiporaSceneStep
                {
                    Title = "CENA 3 — A RESTAURAÇÃO DO P-32",
                    Dialogue = "A Caipora ergue os braços e a energia ancestral levanta as chapas da fuselagem, reconstitui as asas quebradas e restaura o motor do avião P-32 em meio a um redemoinho de luz esmeralda!",
                    TargetBiome = "Fazenda", CaiporaX = 10f, CaiporaY = 9.5f, TriggerWaveEffect = true, TriggerRestoredVisual = true
                });
                Steps.Add(new CaiporaSceneStep
                {
                    Title = "CENA 4 — O AVIÃO RESTAURADO",
                    Dialogue = "O avião P-32 está totalmente restaurado e pronto para voar! Caipora: \"Cumpri minha parte. Agora a escolha sobre partir ou ficar em Vila Yacanto pertence somente a você.\"",
                    TargetBiome = "Fazenda", CaiporaX = 10f, CaiporaY = 10.5f, TriggerWaveEffect = false, TriggerRestoredVisual = true
                });
            }
            else
            {
                ActiveKind = CaiporaCinematicKind.AltarGenericBlessing;
                string rewardTitle = altarDef != null ? altarDef.RewardTitle : ("Bênção do Altar " + altarNumber);
                string rewardDesc = altarDef != null ? altarDef.RewardDescription : "A energia da floresta se fortalece.";
                string attitude = altarNumber <= 3
                    ? "Caipora: \"Ainda observo seus passos com cautela... mas sua oferenda foi sincera. Aceite a bênção da floresta.\""
                    : "Caipora: \"Seu respeito pela natureza conquistou a confiança dos espíritos antigos. Veja o vale se transformar!\"";
                Steps.Add(new CaiporaSceneStep
                {
                    Title = string.Format("ALTAR {0} RESTAURADO — {1}", altarNumber, rewardTitle.ToUpperInvariant()),
                    Dialogue = attitude + "\n\n" + rewardDesc,
                    TargetBiome = "Templo_Asteca", CaiporaX = altarDef != null ? altarDef.TileX : 27.5f, CaiporaY = altarDef != null ? altarDef.TileY + 1.5f : 15f,
                    TriggerWaveEffect = true, TriggerRestoredVisual = true
                });
            }
        }

        public void Update(float dt)
        {
            if (!IsCinematicActive) return;
            SceneTimer += dt;
            AuraPhase += dt * 3.0f;
            CaiporaSceneStep st = CurrentStep;
            if (st != null && st.TriggerWaveEffect)
            {
                WaveRadiusTiles += dt * 7.5f;
                if (WaveRadiusTiles > 16f) WaveRadiusTiles = 0.8f;
            }
        }

        /// <summary>
        /// Avança para a próxima cena cinematográfica. Retorna true quando toda a sequência termina.
        /// </summary>
        public bool AdvanceStep()
        {
            if (!IsCinematicActive) return true;
            CurrentStepIndex++;
            SceneTimer = 0f;
            WaveRadiusTiles = 0.6f;
            if (CurrentStepIndex >= Steps.Count)
            {
                IsCinematicActive = false;
                ActiveKind = CaiporaCinematicKind.None;
                return true;
            }
            return false;
        }
    }
}
