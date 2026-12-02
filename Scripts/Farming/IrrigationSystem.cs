using System;
using System.Collections.Generic;
using VilaYacanto.Resources;
using VilaYacanto.World;

namespace VilaYacanto.Farming
{
    [Serializable]
    public class IrrigationDitchTile
    {
        public int X { get; set; }
        public int Y { get; set; }
        public bool HasWater { get; set; }
        public string IrrigatedTargetKey { get; set; } // "tx,ty" do quadrado de plantação irrigado hoje
    }

    /// <summary>
    /// Sistema de Irrigação por Valas escavadas com a Enxada.
    /// - Valas conectadas a fontes de água (rios, córregos, lagos) recebem fluxo automático por BFS.
    /// - Cada quadrado de vala com água irriga EXATAMENTE 1 quadrado adjacente (N/S/L/O) de plantação por dia.
    /// - Emparelhamento bipartido ótimo (Kuhn) evita que duas valas desperdicem água na mesma plantação.
    /// - A água não é consumida permanentemente e renova a irrigação a cada novo dia.
    /// </summary>
    public class IrrigationSystem
    {
        public Dictionary<string, IrrigationDitchTile> Ditches { get; set; }

        private static readonly int[] Dx = { 0, 1, 0, -1 }; // N, E, S, W
        private static readonly int[] Dy = { -1, 0, 1, 0 };

        public IrrigationSystem()
        {
            Ditches = new Dictionary<string, IrrigationDitchTile>();
        }

        public void Reset()
        {
            Ditches.Clear();
        }

        public static string Key(int x, int y)
        {
            return x + "," + y;
        }

        public IrrigationDitchTile GetDitch(int x, int y)
        {
            IrrigationDitchTile d;
            return Ditches.TryGetValue(Key(x, y), out d) ? d : null;
        }

        public bool HasDitch(int x, int y)
        {
            return Ditches.ContainsKey(Key(x, y));
        }

        public bool IsFilledDitch(int x, int y)
        {
            IrrigationDitchTile d = GetDitch(x, y);
            return d != null && d.HasWater;
        }

        public bool CanDigDitchAt(int x, int y, WorldManager world, ResourceSystem resources, FarmingSystem farming, Func<int, int, bool> isObstacleBlocked)
        {
            if (world == null || farming == null) return false;
            if (!farming.IsWithinFarmableArea(x, y)) return false;
            if (HasDitch(x, y)) return false;
            if (world.IsWaterTile("Fazenda", x, y) || world.IsOnBridge("Fazenda", x, y)) return false;
            if (world.IsTileBlocked("Fazenda", x, y)) return false;
            if (isObstacleBlocked != null && isObstacleBlocked(x, y)) return false;
            if (resources != null && resources.GetNodeAt("Fazenda", x, y) != null) return false;
            FarmTileData ft = farming.GetTile(x, y);
            if (ft != null && ft.HasCrop()) return false;
            return true;
        }

        public bool DigDitch(int x, int y, WorldManager world, ResourceSystem resources, FarmingSystem farming, Func<int, int, bool> isObstacleBlocked)
        {
            if (!CanDigDitchAt(x, y, world, resources, farming, isObstacleBlocked))
                return false;

            // Remove solo arado vazio caso exista neste tile
            if (farming != null)
                farming.UntillTile(x, y);

            Ditches[Key(x, y)] = new IrrigationDitchTile { X = x, Y = y, HasWater = false, IrrigatedTargetKey = null };
            RecalculateWaterNetwork(world, resources, isObstacleBlocked);
            return true;
        }

        public bool RemoveDitch(int x, int y, WorldManager world, ResourceSystem resources, Func<int, int, bool> isObstacleBlocked)
        {
            if (!Ditches.Remove(Key(x, y))) return false;
            RecalculateWaterNetwork(world, resources, isObstacleBlocked);
            return true;
        }

        /// <summary>
        /// Recalcula por BFS quais valas estão conectadas a uma fonte de água válida (rio/córrego/lago).
        /// Água nunca atravessa terrenos bloqueados ou obstáculos.
        /// </summary>
        public int RecalculateWaterNetwork(WorldManager world, ResourceSystem resources, Func<int, int, bool> isObstacleBlocked)
        {
            foreach (var kv in Ditches)
                kv.Value.HasWater = false;

            if (world == null || Ditches.Count == 0) return 0;

            Queue<IrrigationDitchTile> queue = new Queue<IrrigationDitchTile>();

            foreach (var kv in Ditches)
            {
                IrrigationDitchTile d = kv.Value;
                if (world.IsTileBlocked("Fazenda", d.X, d.Y)) continue;
                if (isObstacleBlocked != null && isObstacleBlocked(d.X, d.Y)) continue;

                // Conectada diretamente a uma fonte de água válida?
                bool touchesWater = false;
                for (int i = 0; i < 4; i++)
                {
                    int nx = d.X + Dx[i];
                    int ny = d.Y + Dy[i];
                    if (world.IsWaterTile("Fazenda", nx, ny) && !world.IsOnBridge("Fazenda", nx, ny))
                    {
                        touchesWater = true;
                        break;
                    }
                }
                if (touchesWater)
                {
                    d.HasWater = true;
                    queue.Enqueue(d);
                }
            }

            int filledCount = queue.Count;
            while (queue.Count > 0)
            {
                IrrigationDitchTile cur = queue.Dequeue();
                for (int i = 0; i < 4; i++)
                {
                    int nx = cur.X + Dx[i];
                    int ny = cur.Y + Dy[i];
                    IrrigationDitchTile nb = GetDitch(nx, ny);
                    if (nb == null || nb.HasWater) continue;
                    if (world.IsTileBlocked("Fazenda", nb.X, nb.Y)) continue;
                    if (isObstacleBlocked != null && isObstacleBlocked(nb.X, nb.Y)) continue;
                    nb.HasWater = true;
                    filledCount++;
                    queue.Enqueue(nb);
                }
            }
            return filledCount;
        }

        /// <summary>
        /// Bitmask de conexão visual (N=1, E=2, S=4, W=8) para conectar valas entre si e a fontes de água sem espaços.
        /// </summary>
        public int GetAutoTileMask(int x, int y, WorldManager world)
        {
            int mask = 0;
            for (int i = 0; i < 4; i++)
            {
                int nx = x + Dx[i];
                int ny = y + Dy[i];
                bool conn = HasDitch(nx, ny)
                    || (world != null && world.IsWaterTile("Fazenda", nx, ny) && !world.IsOnBridge("Fazenda", nx, ny));
                if (conn) mask |= (1 << i);
            }
            return mask;
        }

        /// <summary>
        /// Distribuição diária inteligente de irrigação:
        /// - Cada quadrado de vala com água irriga NO MÁXIMO 1 plantação adjacente (cima, baixo, esquerda, direita) por dia.
        /// - Usa emparelhamento bipartido máximo (Kuhn) para distribuir a água de forma ótima sem desperdício.
        /// </summary>
        public int ApplyDailyAutomaticIrrigation(FarmingSystem farming, WorldManager world, ResourceSystem resources, Func<int, int, bool> isObstacleBlocked)
        {
            RecalculateWaterNetwork(world, resources, isObstacleBlocked);

            foreach (var kv in Ditches)
                kv.Value.IrrigatedTargetKey = null;

            if (farming == null) return 0;

            foreach (var kv in farming.Tiles)
                kv.Value.IrrigatedByDitch = false;

            // 1. Coletar todas as valas com água (lado esquerdo do grafo bipartido)
            List<IrrigationDitchTile> wetDitches = new List<IrrigationDitchTile>();
            foreach (var kv in Ditches)
            {
                if (kv.Value.HasWater)
                    wetDitches.Add(kv.Value);
            }
            if (wetDitches.Count == 0) return 0;

            // 2. Construir adjacências: priorizar tiles COM plantação; se não houver, aceitar solo arado adjacente
            Dictionary<string, List<string>> adj = new Dictionary<string, List<string>>();
            for (int i = 0; i < wetDitches.Count; i++)
            {
                IrrigationDitchTile d = wetDitches[i];
                string dKey = Key(d.X, d.Y);
                List<string> cropNeighbors = new List<string>();
                List<string> tilledNeighbors = new List<string>();

                for (int dir = 0; dir < 4; dir++)
                {
                    int nx = d.X + Dx[dir];
                    int ny = d.Y + Dy[dir];
                    if (world != null && world.IsTileBlocked("Fazenda", nx, ny)) continue;
                    if (isObstacleBlocked != null && isObstacleBlocked(nx, ny)) continue;
                    FarmTileData ft = farming.GetTile(nx, ny);
                    if (ft == null || ft.State == SoilState.Untilled) continue;
                    string tKey = Key(nx, ny);
                    if (ft.HasCrop())
                        cropNeighbors.Add(tKey);
                    else
                        tilledNeighbors.Add(tKey);
                }

                // Plantios têm prioridade sobre solo arado vazio
                cropNeighbors.AddRange(tilledNeighbors);
                adj[dKey] = cropNeighbors;
            }

            // 3. Emparelhamento bipartido máximo (Kuhn): 1 vala -> no máximo 1 plantação
            Dictionary<string, string> matchCropToDitch = new Dictionary<string, string>();
            for (int i = 0; i < wetDitches.Count; i++)
            {
                string dKey = Key(wetDitches[i].X, wetDitches[i].Y);
                HashSet<string> visited = new HashSet<string>();
                TryAugment(dKey, adj, visited, matchCropToDitch);
            }

            // 4. Aplicar umidade e registrar exatamente qual plantação cada vala irrigou hoje
            int irrigatedCount = 0;
            foreach (var kv in matchCropToDitch)
            {
                string cropKey = kv.Key;
                string ditchKey = kv.Value;
                FarmTileData ft;
                IrrigationDitchTile ditch;
                if (farming.Tiles.TryGetValue(cropKey, out ft) && Ditches.TryGetValue(ditchKey, out ditch))
                {
                    ft.State = SoilState.Watered;
                    ft.IrrigatedByDitch = true;
                    ditch.IrrigatedTargetKey = cropKey;
                    irrigatedCount++;
                }
            }
            return irrigatedCount;
        }

        private static bool TryAugment(string ditchKey, Dictionary<string, List<string>> adj, HashSet<string> visited, Dictionary<string, string> matchCropToDitch)
        {
            List<string> neighbors;
            if (!adj.TryGetValue(ditchKey, out neighbors)) return false;
            for (int i = 0; i < neighbors.Count; i++)
            {
                string cropKey = neighbors[i];
                if (visited.Contains(cropKey)) continue;
                visited.Add(cropKey);

                string existingDitch;
                if (!matchCropToDitch.TryGetValue(cropKey, out existingDitch)
                    || TryAugment(existingDitch, adj, visited, matchCropToDitch))
                {
                    matchCropToDitch[cropKey] = ditchKey;
                    return true;
                }
            }
            return false;
        }
    }
}
