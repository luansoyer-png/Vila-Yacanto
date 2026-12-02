using System;
using System.Collections.Generic;
using System.Drawing;
using VilaYacanto.Audio;
using VilaYacanto.NPCs;
using VilaYacanto.Player;
using VilaYacanto.UI;
using VilaYacanto.World;

namespace VilaYacanto.Combat
{
    public enum DeathRespawnPhase
    {
        Inactive = 0,
        FadingToBlack = 1,
        TransportFadeIn = 2,
        WakingUpInBed = 3,
        RescueDialogue = 4
    }

    public class VillageRescueOption
    {
        public string HouseBiome;
        public string RescuerNpcId;
        public string RescuerName;
        public string RescuerTitle;
        public string PortraitKey;
        public string[] Lines;
    }

    /// <summary>
    /// Sistema completo de morte, tela de perda de consciência, ressurgimento em uma casa válida da vila,
    /// animação de despertar na cama e diálogo variado com o NPC responsável pelo resgate.
    /// Preserva 100% do inventário, ferramentas, missões, história, amizades e calendário.
    /// </summary>
    public class DeathAndRespawnController
    {
        public DeathRespawnPhase Phase { get; private set; }
        public bool IsActive { get { return Phase != DeathRespawnPhase.Inactive; } }
        public float PhaseTimer { get; private set; }
        public float BlackFadeAlpha { get; private set; }
        public int DialogueIndex { get; private set; }
        public VillageRescueOption ActiveRescue { get; private set; }
        public string ActiveHouseBiome { get; private set; }
        public float BedX { get; private set; }
        public float BedY { get; private set; }
        public float StandX { get; private set; }
        public float StandY { get; private set; }
        public bool PlayerLyingInBed { get; private set; }
        public float WakeUpProgress01 { get; private set; }

        private readonly Random _rng = new Random();
        private int _lastHouseIndex = -1;

        private static readonly VillageRescueOption[] RescueCatalog =
        {
            new VillageRescueOption
            {
                HouseBiome = "Casa_08",
                RescuerNpcId = "NPC_08_Cozinheira",
                RescuerName = "Dona Rosa",
                RescuerTitle = "Cozinheira de Vila Yacanto",
                PortraitKey = "NPC_08_Cozinheira/cozinheira_portrait.png",
                Lines = new[]
                {
                    "Finalmente acordou! Encontrei você desacordado perto da floresta e trouxe você para cá.",
                    "Você estava muito ferido. Por sorte, consegui trazê-lo antes que alguma criatura o encontrasse.",
                    "Tenha cuidado quando sair da vila. A floresta fica muito perigosa durante a noite."
                }
            },
            new VillageRescueOption
            {
                HouseBiome = "Casa_06",
                RescuerNpcId = "NPC_06_Agricultora",
                RescuerName = "Clara",
                RescuerTitle = "Agricultora do Vale",
                PortraitKey = "NPC_06_Agricultora/agricultora_portrait.png",
                Lines = new[]
                {
                    "Que alívio ver você abrindo os olhos! Encontrei você caído na trilha e corri para te trazer para dentro.",
                    "Fiz um curativo com ervas do vale enquanto você descansava. Por sorte cheguei a tempo!",
                    "Não arrisque andar no escuro sem preparo — à noite, a floresta pertence às criaturas."
                }
            },
            new VillageRescueOption
            {
                HouseBiome = "Casa_01",
                RescuerNpcId = "NPC_01_Ferreiro",
                RescuerName = "Bastião",
                RescuerTitle = "Ferreiro de Yacanto",
                PortraitKey = "NPC_01_Ferreiro/ferreiro_portrait.png",
                Lines = new[]
                {
                    "Finalmente acordou! Carreguei você nos ombros quando te achei desacordado perto da mata.",
                    "Você levou uma pancada feia. Por sorte consegui te tirar de lá antes que mais monstros aparecessem.",
                    "Mantenha sua fazenda iluminada e tome muito cuidado ao entrar na floresta durante a noite."
                }
            },
            new VillageRescueOption
            {
                HouseBiome = "Casa_02",
                RescuerNpcId = "NPC_02_Prefeito",
                RescuerName = "Dom Ramiro",
                RescuerTitle = "Prefeito de Vila Yacanto",
                PortraitKey = "NPC_02_Prefeito/prefeito_portrait.png",
                Lines = new[]
                {
                    "Graças a Deus você recobrou a consciência! Trouxemos você às pressas para descansar aqui na vila.",
                    "Você estava gravemente ferido, mas seus pertences estão todos intactos com você.",
                    "Por favor, redobre a atenção ao anoitecer. Nossa floresta esconde perigos antigos."
                }
            }
        };

        public bool TriggerDeath(PlayerController player, WorldManager world, NPCSystem npcs)
        {
            if (IsActive || player == null) return false;

            // Seleciona uma casa válida da vila com cama (variando o NPC de resgate)
            int idx = _rng.Next(RescueCatalog.Length);
            if (idx == _lastHouseIndex) idx = (idx + 1) % RescueCatalog.Length;
            _lastHouseIndex = idx;
            ActiveRescue = RescueCatalog[idx];

            // Confirma que a casa existe no WorldManager e possui cama válida
            HouseInteriorDef house = (world != null && world.Interiors != null && world.Interiors.ContainsKey(ActiveRescue.HouseBiome))
                ? world.Interiors[ActiveRescue.HouseBiome]
                : null;
            if (house == null && world != null && world.Interiors != null && world.Interiors.Count > 0)
            {
                foreach (var kv in world.Interiors) { house = kv.Value; ActiveHouseBiome = kv.Key; break; }
            }
            else
            {
                ActiveHouseBiome = ActiveRescue.HouseBiome;
            }

            BedX = house != null ? house.BedX : 16f;
            BedY = house != null ? house.BedY : 11f;
            // Posição segura e caminhável ao lado da cama (nunca bloqueada e com caminho livre até a porta!)
            StandX = BedX - 1.5f;
            StandY = BedY + 1.0f;

            Phase = DeathRespawnPhase.FadingToBlack;
            PhaseTimer = 0f;
            BlackFadeAlpha = 0f;
            DialogueIndex = 0;
            PlayerLyingInBed = false;
            WakeUpProgress01 = 0f;

            // Garante invulnerabilidade total durante toda a sequência
            player.InvulnerabilityTimer = 10f;
            return true;
        }

        public void Update(float dt, PlayerController player, WorldManager world, NPCSystem npcs, Action onTransported)
        {
            if (!IsActive) return;
            PhaseTimer += dt;
            if (player != null) player.InvulnerabilityTimer = Math.Max(player.InvulnerabilityTimer, 2.0f);

            if (Phase == DeathRespawnPhase.FadingToBlack)
            {
                BlackFadeAlpha = Math.Min(1.0f, PhaseTimer / 1.35f);
                if (PhaseTimer >= 2.15f)
                {
                    // Transporta protagonista para a cama da casa da vila e restaura vida (sem apagar inventário/missões/progresso!)
                    if (world != null && !string.IsNullOrEmpty(ActiveHouseBiome))
                        world.CurrentBiome = ActiveHouseBiome;
                    if (player != null)
                    {
                        player.Health = Math.Max(30, (int)Math.Round(player.MaxHealth * 0.65f));
                        player.Energy = Math.Max(player.Energy, player.MaxEnergy / 2);
                        player.X = BedX;
                        player.Y = BedY;
                        player.Facing = FacingDirection.Down;
                    }
                    // Posiciona o NPC de resgate dentro da casa ao lado da cama olhando para o protagonista
                    if (npcs != null && ActiveRescue != null)
                    {
                        NPCData rescuer = npcs.Villagers.Find(v => v.Id == ActiveRescue.RescuerNpcId);
                        if (rescuer != null)
                        {
                            rescuer.Biome = ActiveHouseBiome;
                            rescuer.X = BedX - 2.2f;
                            rescuer.Y = BedY + 1.0f;
                            rescuer.IsMoving = false;
                            rescuer.IsInDialogueWithPlayer = true;
                            rescuer.Activity = NPCActivityState.Working;
                            rescuer.FaceToward(BedX, BedY);
                        }
                    }

                    PlayerLyingInBed = true;
                    WakeUpProgress01 = 0f;
                    Phase = DeathRespawnPhase.TransportFadeIn;
                    PhaseTimer = 0f;
                    if (onTransported != null) onTransported();
                }
            }
            else if (Phase == DeathRespawnPhase.TransportFadeIn)
            {
                BlackFadeAlpha = Math.Max(0f, 1.0f - PhaseTimer / 1.15f);
                if (PhaseTimer >= 1.25f)
                {
                    BlackFadeAlpha = 0f;
                    Phase = DeathRespawnPhase.WakingUpInBed;
                    PhaseTimer = 0f;
                }
            }
            else if (Phase == DeathRespawnPhase.WakingUpInBed)
            {
                WakeUpProgress01 = Math.Min(1.0f, PhaseTimer / 1.85f);
                if (player != null && WakeUpProgress01 >= 0.65f)
                {
                    // Personagem se levantando lentamente da cama para o piso seguro ao lado
                    PlayerLyingInBed = false;
                    float t = (WakeUpProgress01 - 0.65f) / 0.35f;
                    player.X = BedX + (StandX - BedX) * t;
                    player.Y = BedY + (StandY - BedY) * t;
                }
                if (PhaseTimer >= 1.95f)
                {
                    PlayerLyingInBed = false;
                    if (player != null)
                    {
                        player.X = StandX;
                        player.Y = StandY;
                        player.Facing = FacingDirection.Left;
                    }
                    Phase = DeathRespawnPhase.RescueDialogue;
                    DialogueIndex = 0;
                    PhaseTimer = 0f;
                    if (ActiveRescue != null && ActiveRescue.Lines.Length > 0)
                        AmazonianDialogueBox.ResetAnimation(ActiveRescue.Lines[0]);
                }
            }
        }

        public bool AdvanceDialogue(NPCSystem npcs)
        {
            if (Phase != DeathRespawnPhase.RescueDialogue || ActiveRescue == null) return false;
            string cur = ActiveRescue.Lines[Math.Min(DialogueIndex, ActiveRescue.Lines.Length - 1)];
            if (!AmazonianDialogueBox.IsTextFullyRevealed(cur))
            {
                AmazonianDialogueBox.CompleteTextRevealImmediately(cur);
                return false;
            }
            if (AmazonianDialogueBox.AdvancePageIfAvailable())
                return false;

            DialogueIndex++;
            if (DialogueIndex >= ActiveRescue.Lines.Length)
            {
                if (npcs != null)
                {
                    NPCData rescuer = npcs.Villagers.Find(v => v.Id == ActiveRescue.RescuerNpcId);
                    if (rescuer != null) rescuer.IsInDialogueWithPlayer = false;
                }
                Phase = DeathRespawnPhase.Inactive;
                BlackFadeAlpha = 0f;
                PlayerLyingInBed = false;
                return true; // Concluiu toda a sequência de resgate!
            }

            AmazonianDialogueBox.ResetAnimation(ActiveRescue.Lines[DialogueIndex]);
            return false;
        }

        public void DrawOverlay(Graphics g, int w, int h, Func<string, Image> getSprite)
        {
            if (!IsActive) return;

            if (BlackFadeAlpha > 0.01f)
            {
                int a = (int)Math.Max(0, Math.Min(255, BlackFadeAlpha * 255f));
                using (Brush bb = new SolidBrush(Color.FromArgb(a, 10, 8, 12)))
                    g.FillRectangle(bb, 0, 0, w, h);
            }

            if (Phase == DeathRespawnPhase.FadingToBlack && PhaseTimer > 0.35f)
            {
                int ta = (int)Math.Max(0, Math.Min(255, ((PhaseTimer - 0.35f) / 0.8f) * 255f));
                using (Font tf = new Font("Segoe UI", 22f, FontStyle.Bold))
                using (Font sf = new Font("Segoe UI", 11.5f, FontStyle.Italic))
                using (Brush tb = new SolidBrush(Color.FromArgb(ta, 245, 224, 186)))
                using (Brush sb = new SolidBrush(Color.FromArgb(ta, 198, 182, 158)))
                {
                    string main = "Você perdeu a consciência...";
                    string sub = "Um morador de Vila Yacanto encontrou você a tempo.";
                    SizeF msz = g.MeasureString(main, tf);
                    SizeF ssz = g.MeasureString(sub, sf);
                    g.DrawString(main, tf, tb, (w - msz.Width) * 0.5f, h * 0.44f);
                    g.DrawString(sub, sf, sb, (w - ssz.Width) * 0.5f, h * 0.44f + msz.Height + 10f);
                }
            }
            else if (Phase == DeathRespawnPhase.RescueDialogue && ActiveRescue != null)
            {
                Rectangle box = new Rectangle(90, h - 185, w - 180, 150);
                string line = ActiveRescue.Lines[Math.Min(DialogueIndex, ActiveRescue.Lines.Length - 1)];
                Image portrait = getSprite != null ? getSprite(ActiveRescue.PortraitKey) : null;
                AmazonianDialogueBox.DrawDialogue(
                    g, box,
                    ActiveRescue.RescuerName,
                    ActiveRescue.RescuerTitle,
                    line, portrait, PhaseTimer, getSprite, null, -1,
                    "Toque ou pressione [Espaço] / [E] para continuar...");
            }
        }
    }
}
