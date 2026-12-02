using System;
using VilaYacanto.Story;
using VilaYacanto.World;

namespace VilaYacanto.Temple
{
    /// <summary>
    /// Sistema funcional de navegação por barco desbloqueado após o Altar 2 (Restauração pela Caipora).
    /// - Permite embarcar/desembarcar na Praia, Ilha Ancestral e rios compatíveis.
    /// - Impede atravessar terra, pedras ou obstáculos.
    /// - Conecta o mar da Praia à nova região explorável exclusiva: Ilha_Ancestral.
    /// - Persiste a posição da embarcação no save!
    /// </summary>
    public class BoatNavigationSystem
    {
        public bool IsPlayerInBoat { get; private set; }
        public string BoatBiome { get; set; }
        public float BoatX { get; set; }
        public float BoatY { get; set; }
        public float BoatSpeedTilesPerSec { get; set; }
        public float FacingX { get; private set; }
        public float FacingY { get; private set; }
        public float WakePhase { get; private set; }

        public BoatNavigationSystem()
        {
            BoatBiome = "Praia";
            BoatX = 16.0f;
            BoatY = 23.0f;
            BoatSpeedTilesPerSec = 5.4f;
            FacingX = 0f;
            FacingY = 1f;
            IsPlayerInBoat = false;
        }

        public void SyncFromStory(StoryManager story)
        {
            if (story == null || story.Progress == null) return;
            if (!string.IsNullOrEmpty(story.Progress.SavedBoatBiome))
                BoatBiome = story.Progress.SavedBoatBiome;
            if (story.Progress.SavedBoatX > 0.5f && story.Progress.SavedBoatY > 0.5f)
            {
                BoatX = story.Progress.SavedBoatX;
                BoatY = story.Progress.SavedBoatY;
            }
        }

        public void SaveToStory(StoryManager story)
        {
            if (story == null || story.Progress == null) return;
            story.Progress.SavedBoatBiome = BoatBiome;
            story.Progress.SavedBoatX = BoatX;
            story.Progress.SavedBoatY = BoatY;
        }

        public bool IsBoatUnlocked(StoryManager story)
        {
            return story != null && story.Progress != null && story.Progress.BoatRestored;
        }

        public bool IsNearBoat(string currentBiome, float px, float py, float maxDist = 2.8f)
        {
            if (!string.Equals(BoatBiome, currentBiome, StringComparison.OrdinalIgnoreCase)) return false;
            float dx = BoatX - px, dy = BoatY - py;
            return (dx * dx + dy * dy) <= (maxDist * maxDist);
        }

        public bool TryToggleBoardOrDisembark(
            string currentBiome,
            ref float playerX,
            ref float playerY,
            WorldManager world,
            StoryManager story,
            out string statusMessage)
        {
            statusMessage = "";
            if (!IsBoatUnlocked(story))
            {
                statusMessage = "Este barco está muito danificado. Talvez o Altar das Águas no Templo Asteca possa restaurá-lo.";
                return false;
            }

            if (!IsPlayerInBoat)
            {
                if (!IsNearBoat(currentBiome, playerX, playerY, 3.0f))
                {
                    statusMessage = "Aproxime-se do barco restaurado para embarcar.";
                    return false;
                }
                IsPlayerInBoat = true;
                BoatBiome = currentBiome;
                // Garante que o barco inicia na água próxima se estava na margem
                if (world != null && !world.IsWaterTile(currentBiome, (int)Math.Round(BoatX), (int)Math.Round(BoatY)))
                {
                    int wx, wy;
                    if (FindNearestWaterTile(world, currentBiome, (int)Math.Round(BoatX), (int)Math.Round(BoatY), out wx, out wy))
                    {
                        BoatX = wx;
                        BoatY = wy;
                    }
                }
                playerX = BoatX;
                playerY = BoatY;
                SaveToStory(story);
                statusMessage = "Embarcado no Barco de Yacanto! Navegue para o Sul para alcançar a Ilha Ancestral.";
                return true;
            }
            else
            {
                // Procura um ponto de desembarque em terra firme adjacente (raio até 3 tiles)
                int landX, landY;
                if (FindNearestLandTile(world, currentBiome, (int)Math.Round(BoatX), (int)Math.Round(BoatY), out landX, out landY))
                {
                    IsPlayerInBoat = false;
                    playerX = landX;
                    playerY = landY;
                    SaveToStory(story);
                    statusMessage = "Você desembarcou em segurança na margem.";
                    return true;
                }
                statusMessage = "Aproxime-se da margem ou de um píer para desembarcar!";
                return false;
            }
        }

        /// <summary>
        /// Move o barco exclusivamente sobre água válida, bloqueando terra/obstáculos e gerenciando a travessia Praia <-> Ilha_Ancestral!
        /// </summary>
        public bool UpdateNavigation(
            float dt,
            float inputDx,
            float inputDy,
            WorldManager world,
            StoryManager story,
            ref float playerX,
            ref float playerY,
            out string transitionBiome,
            out string transitionMessage)
        {
            transitionBiome = null;
            transitionMessage = null;
            if (!IsPlayerInBoat || world == null) return false;

            WakePhase += dt * 5.0f;

            float len = (float)Math.Sqrt(inputDx * inputDx + inputDy * inputDy);
            if (len < 0.05f) return false;
            inputDx /= len;
            inputDy /= len;
            FacingX = inputDx;
            FacingY = inputDy;

            float nx = BoatX + inputDx * BoatSpeedTilesPerSec * dt;
            float ny = BoatY + inputDy * BoatSpeedTilesPerSec * dt;

            int bw = world.GetBiomeWidth(BoatBiome);
            int bh = world.GetBiomeHeight(BoatBiome);

            // Travessia oceânica: Sul da Praia -> Ilha Ancestral!
            if (string.Equals(BoatBiome, "Praia", StringComparison.OrdinalIgnoreCase) && ny >= bh - 2.2f)
            {
                BoatBiome = "Ilha_Ancestral";
                BoatX = 22.0f;
                BoatY = 30.5f;
                playerX = BoatX;
                playerY = BoatY;
                transitionBiome = "Ilha_Ancestral";
                transitionMessage = "Você navegou até a Ilha Ancestral! Aproxime-se do píer para desembarcar.";
                SaveToStory(story);
                return true;
            }
            // Travessia de volta: Sul/Norte da Ilha Ancestral -> Praia!
            if (string.Equals(BoatBiome, "Ilha_Ancestral", StringComparison.OrdinalIgnoreCase) && (ny <= 1.8f || ny >= bh - 1.8f))
            {
                BoatBiome = "Praia";
                BoatX = 22.0f;
                BoatY = 32.0f;
                playerX = BoatX;
                playerY = BoatY;
                transitionBiome = "Praia";
                transitionMessage = "Retornando às águas da Praia de Vila Yacanto.";
                SaveToStory(story);
                return true;
            }

            nx = Math.Max(2f, Math.Min(bw - 3f, nx));
            ny = Math.Max(2f, Math.Min(bh - 2f, ny));

            // Regra obrigatória: barco só pode navegar sobre água — nunca atravessa terra, pedras ou pontes!
            int tx = (int)Math.Round(nx);
            int ty = (int)Math.Round(ny);
            if (world.IsWaterTile(BoatBiome, tx, ty))
            {
                BoatX = nx;
                BoatY = ny;
                playerX = BoatX;
                playerY = BoatY;
                SaveToStory(story);
                return true;
            }
            return false;
        }

        private static bool FindNearestWaterTile(WorldManager world, string biome, int cx, int cy, out int wx, out int wy)
        {
            wx = cx; wy = cy;
            for (int r = 1; r <= 5; r++)
            {
                for (int dy = -r; dy <= r; dy++)
                {
                    for (int dx = -r; dx <= r; dx++)
                    {
                        if (world.IsWaterTile(biome, cx + dx, cy + dy))
                        {
                            wx = cx + dx; wy = cy + dy;
                            return true;
                        }
                    }
                }
            }
            return false;
        }

        private static bool FindNearestLandTile(WorldManager world, string biome, int cx, int cy, out int lx, out int ly)
        {
            lx = cx; ly = cy;
            if (world == null) return true;
            for (int r = 1; r <= 3; r++)
            {
                for (int dy = -r; dy <= r; dy++)
                {
                    for (int dx = -r; dx <= r; dx++)
                    {
                        int tx = cx + dx, ty = cy + dy;
                        if (!world.IsWaterTile(biome, tx, ty) && !world.IsTileBlocked(biome, tx, ty))
                        {
                            lx = tx; ly = ty;
                            return true;
                        }
                    }
                }
            }
            return false;
        }
    }
}
