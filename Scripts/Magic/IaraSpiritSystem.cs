using System;
using System.Collections.Generic;
using VilaYacanto.NPCs;
using VilaYacanto.Resources;
using VilaYacanto.Story;
using VilaYacanto.Time;
using VilaYacanto.World;

namespace VilaYacanto.Magic
{
    /// <summary>
    /// Controla a presença permanente de Iara — Espírito Guardião da Floresta — na Floresta Norte (acima da fazenda).
    /// - Permanece em área acessível e segura em "Floresta_Norte_Fazenda" (nunca dentro do Templo Asteca).
    /// - No primeiro encontro, apresenta a mitologia amazônica, concede a primeira magia (Vendaval) com efeito visual
    ///   e registra o poder permanentemente no progresso do jogador.
    /// </summary>
    public class IaraSpiritSystem
    {
        public const string IaraHomeBiome = "Floresta_Norte_Fazenda";
        public const int PreferredIaraTileX = 27;
        public const int PreferredIaraTileY = 18;

        public static readonly string[] ForestBiomes =
        {
            "Floresta_Norte_Fazenda"
        };

        public static readonly string[] InitialEncounterDialogueLines =
        {
            "Iara: \"Você finalmente atravessou a trilha ao norte da fazenda... Se consegue me enxergar entre o reflexo das águas e das folhas, então ainda existe esperança.\"",
            "Iara: \"Eu sou Iara, guardiã das águas e dos ventos antigos da Amazônia. Esta floresta é viva: cada árvore, riacho e brisa carrega a memória dos espíritos que a protegem.\"",
            "Iara: \"Mas a harmonia foi quebrada. Tupã, o grande espírito do céu e da tempestade, foi corrompido pelo desequilíbrio e pela destruição das matas. Além da Floresta Leste ergue-se um antigo Templo Asteca que guarda dez altares ligados a este vale.\"",
            "Iara: \"Sinto em você a coragem necessária para restaurar a paz. Receba agora o sopro ancestral da floresta — sua primeira magia: o VENDAVAL!\"",
            "Iara: \"Use o Vendaval com sabedoria para se defender das sombras da mata, jamais para ferir os moradores da vila. Sempre que precisar de orientação, estarei aqui na Floresta Norte.\""
        };

        public static readonly string[] FollowUpNightDialogues =
        {
            "Iara: \"As águas da Floresta Norte cantam seu nome, viajante. Continue aperfeiçoando o Vendaval — o vento obedece a quem respeita a vida da mata.\"",
            "Iara: \"Na mitologia dos antigos povos amazônicos, os rios e os ventos formam um só corpo. Quando você cuida da terra e protege os animais, enfraquece a sombra sobre Tupã.\"",
            "Iara: \"Se desejar desvendar o maior segredo do vale, siga pela saída da Floresta Leste até o antigo Templo Asteca. Meu espírito permanece aqui na Floresta Norte guiando seus passos.\"",
            "Iara: \"Lembre-se: a magia da floresta foi feita para restaurar o equilíbrio. Sempre que voltar a esta clareira, renovarei sua energia mágica.\""
        };

        public bool IsActive { get; private set; }
        public string ActiveBiome { get; private set; }
        public float X { get; private set; }
        public float Y { get; private set; }
        public float AuraPhase { get; private set; }
        public float SpawnFadeAlpha { get; private set; }
        public float MagicGiftEffectTimer { get; private set; }
        public bool HasSpokenThisNight { get; private set; }

        private int _followUpIndex = 0;
        private readonly Random _rng;

        public IaraSpiritSystem(int? seed = null)
        {
            _rng = seed.HasValue ? new Random(seed.Value) : new Random();
            IsActive = false;
            ActiveBiome = IaraHomeBiome;
            X = PreferredIaraTileX;
            Y = PreferredIaraTileY;
        }

        public static bool IsForestBiome(string biome)
        {
            return string.Equals(biome, IaraHomeBiome, StringComparison.OrdinalIgnoreCase);
        }

        public static string GetInitialEncounterFullDialogue()
        {
            return string.Join("\n\n", InitialEncounterDialogueLines);
        }

        public void Update(
            float dt,
            TimeSystem time,
            string currentBiome,
            WorldManager world,
            ResourceSystem resources,
            NPCSystem npcs,
            StoryManager story)
        {
            // Garante que Iara permaneça sempre posicionada em local acessível na Floresta Norte (acima da fazenda)
            if (!IsActive || !string.Equals(ActiveBiome, IaraHomeBiome, StringComparison.OrdinalIgnoreCase))
            {
                TrySpawnInForest(IaraHomeBiome, world, resources, npcs);
            }

            if (IsActive)
            {
                AuraPhase += dt * 2.4f;
                SpawnFadeAlpha = Math.Min(1f, SpawnFadeAlpha + dt * 1.4f);
            }
            if (MagicGiftEffectTimer > 0f)
            {
                MagicGiftEffectTimer = Math.Max(0f, MagicGiftEffectTimer - dt);
            }
        }

        /// <summary>
        /// Posiciona Iara em uma área segura e acessível na Floresta Norte (acima da fazenda),
        /// próximo à clareira central (27, 18), sem sobrepor árvores, água, construções ou NPCs.
        /// </summary>
        public bool TrySpawnInForest(string forestBiome, WorldManager world, ResourceSystem resources, NPCSystem npcs)
        {
            // Iara pertence exclusivamente à Floresta Norte (acima da fazenda)
            string targetBiome = IaraHomeBiome;
            if (!string.Equals(forestBiome, targetBiome, StringComparison.OrdinalIgnoreCase))
                return false;

            if (world == null)
            {
                ActiveBiome = targetBiome;
                X = PreferredIaraTileX;
                Y = PreferredIaraTileY;
                IsActive = true;
                SpawnFadeAlpha = 1f;
                return true;
            }

            int bw = world.GetBiomeWidth(targetBiome);
            int bh = world.GetBiomeHeight(targetBiome);
            int margin = 4;

            // Busca em espiral a partir da clareira acessível (27, 18)
            for (int radius = 0; radius <= 14; radius++)
            {
                for (int dy = -radius; dy <= radius; dy++)
                {
                    for (int dx = -radius; dx <= radius; dx++)
                    {
                        if (Math.Abs(dx) != radius && Math.Abs(dy) != radius) continue;
                        int sx = PreferredIaraTileX + dx;
                        int sy = PreferredIaraTileY + dy;
                        if (sx < margin || sy < margin || sx >= bw - margin || sy >= bh - margin) continue;
                        if (IsSafeSpiritTile(targetBiome, sx, sy, world, resources, npcs))
                        {
                            ActiveBiome = targetBiome;
                            X = sx;
                            Y = sy;
                            IsActive = true;
                            SpawnFadeAlpha = 1f;
                            AuraPhase = 0f;
                            return true;
                        }
                    }
                }
            }

            // Fallback seguro na trilha de entrada da Floresta Norte
            ActiveBiome = targetBiome;
            X = 27.5f;
            Y = 30.0f;
            IsActive = true;
            SpawnFadeAlpha = 1f;
            return true;
        }

        private static bool IsSafeSpiritTile(string biome, int tx, int ty, WorldManager world, ResourceSystem resources, NPCSystem npcs)
        {
            if (world.IsTileBlocked(biome, tx, ty) || world.IsWaterTile(biome, tx, ty)) return false;
            if (resources != null && resources.GetNodeAt(biome, tx, ty) != null) return false;

            // Garante que pelo menos 1 tile adjacente também é caminhável (nunca presa em área inacessível)
            int freeNeighbors = 0;
            int[] dx = { 1, -1, 0, 0 };
            int[] dy = { 0, 0, 1, -1 };
            for (int i = 0; i < 4; i++)
            {
                int nx = tx + dx[i], ny = ty + dy[i];
                if (!world.IsTileBlocked(biome, nx, ny) && !world.IsWaterTile(biome, nx, ny)
                    && (resources == null || resources.GetNodeAt(biome, nx, ny) == null))
                    freeNeighbors++;
            }
            if (freeNeighbors < 2) return false;

            // Sem sobrepor NPCs
            if (npcs != null && npcs.Villagers != null)
            {
                for (int i = 0; i < npcs.Villagers.Count; i++)
                {
                    NPCData n = npcs.Villagers[i];
                    if (n != null && string.Equals(n.Biome, biome, StringComparison.OrdinalIgnoreCase))
                    {
                        float ddx = n.X - tx, ddy = n.Y - ty;
                        if (ddx * ddx + ddy * ddy < 9f) return false;
                    }
                }
            }
            return true;
        }

        public bool IsPlayerNearIara(string currentBiome, float playerX, float playerY, float maxDistTiles = 2.3f)
        {
            if (!IsActive || !string.Equals(ActiveBiome, currentBiome, StringComparison.OrdinalIgnoreCase))
                return false;
            float dx = X - playerX;
            float dy = Y - playerY;
            return (dx * dx + dy * dy) <= (maxDistTiles * maxDistTiles);
        }

        /// <summary>
        /// Processa a conversa com Iara: no primeiro encontro ensina Vendaval, salva progresso e inicia a linha de missões de Tupã.
        /// </summary>
        public string InteractWithIara(StoryManager story, ForestMagicSystem magic, out bool learnedVendavalNow)
        {
            learnedVendavalNow = false;
            HasSpokenThisNight = true;

            if (story != null && story.Progress != null && !story.Progress.IaraMet)
            {
                story.Progress.IaraMet = true;
                story.Progress.ForestBalanceQuestStage = 1;
                MagicGiftEffectTimer = 3.2f;
                if (magic != null)
                {
                    learnedVendavalNow = magic.UnlockPower(story, ForestMagicSystem.PowerVendavalId);
                    magic.RestoreFullMagicEnergy();
                    magic.SaveToStory(story);
                }
                return GetInitialEncounterFullDialogue();
            }

            // Reencontros futuros (sem repetir a introdução!)
            string line = FollowUpNightDialogues[_followUpIndex % FollowUpNightDialogues.Length];
            _followUpIndex++;
            if (magic != null) magic.RestoreFullMagicEnergy();
            return line;
        }

        public NPCData CreateDialogueProxyNpc()
        {
            return new NPCData
            {
                Id = "SPIRIT_Iara",
                Name = "Iara",
                Title = "Espírito Guardião da Floresta",
                Biome = ActiveBiome,
                X = X,
                Y = Y,
                SpritePath = "Magic/iara_spirit.png",
                PortraitPath = "Magic/iara_portrait.png",
                FriendshipPoints = 0
            };
        }
    }
}
