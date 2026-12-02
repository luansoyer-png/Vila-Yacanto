using System;
using System.Collections.Generic;
using VilaYacanto.Resources;
using VilaYacanto.Time;
using VilaYacanto.World;

namespace VilaYacanto.Farming
{
    public enum SoilState
    {
        Untilled = 0,
        Tilled = 1,
        Watered = 2
    }

    [Serializable]
    public class FarmTileData
    {
        public int X { get; set; }
        public int Y { get; set; }
        public SoilState State { get; set; }
        public string CropId { get; set; }
        public int DaysGrown { get; set; }
        public int DaysRequired { get; set; }
        public bool Regrows { get; set; }
        public int RegrowDays { get; set; }
        public int HarvestsDone { get; set; }
        public int MaxHarvests { get; set; } // 0 = permanente (Café, Cacau, Mamão)
        public bool IrrigatedByDitch { get; set; }

        public bool HasCrop()
        {
            return !string.IsNullOrEmpty(CropId);
        }

        public bool IsReadyToHarvest()
        {
            return HasCrop() && DaysGrown >= DaysRequired;
        }

        public int GetVisualStage()
        {
            if (!HasCrop()) return 0;
            if (IsReadyToHarvest()) return 4;
            float ratio = (float)DaysGrown / Math.Max(1, DaysRequired);
            if (ratio <= 0.25f) return 1;
            if (ratio <= 0.60f) return 2;
            return 3;
        }
    }

    public class FarmingSystem
    {
        public Dictionary<string, FarmTileData> Tiles { get; set; }
        public IrrigationSystem Irrigation { get; set; }
        public int PendingShippingBinGold { get; set; }
        public int ItemsShippedToday { get; set; }

        public FarmingSystem()
        {
            Tiles = new Dictionary<string, FarmTileData>();
            Irrigation = new IrrigationSystem();
            PendingShippingBinGold = 0;
            ItemsShippedToday = 0;
        }

        public void ResetCleanFarm()
        {
            Tiles.Clear();
            if (Irrigation != null) Irrigation.Reset();
            PendingShippingBinGold = 0;
            ItemsShippedToday = 0;
        }

        private static string Key(int x, int y)
        {
            return x + "," + y;
        }

        public void SeedInitialFarmPlot()
        {
            // Positioned cleanly in front of the 7x larger Farmhouse (x: 10..15, y: 13..16)
            for (int x = 10; x <= 15; x++)
            {
                for (int y = 13; y <= 15; y++)
                {
                    FarmTileData td = new FarmTileData
                    {
                        X = x,
                        Y = y,
                        State = SoilState.Tilled,
                        CropId = null,
                        DaysGrown = 0,
                        DaysRequired = 3,
                        Regrows = false
                    };
                    if (y == 13)
                    {
                        td.CropId = "nabo";
                        td.DaysGrown = (x <= 11) ? 3 : 1;
                        td.DaysRequired = 3;
                        td.State = SoilState.Watered;
                    }
                    Tiles[Key(x, y)] = td;
                }
            }
        }

        public FarmTileData GetTile(int x, int y)
        {
            FarmTileData td;
            return Tiles.TryGetValue(Key(x, y), out td) ? td : null;
        }

        public bool IsWithinFarmableArea(int x, int y)
        {
            // Qualquer tile terrestre válido dentro dos limites da fazenda pode ser cultivado
            return x >= 1 && x < 55 && y >= 1 && y < 37;
        }

        public bool TillTile(int x, int y)
        {
            if (!IsWithinFarmableArea(x, y)) return false;
            string k = Key(x, y);
            FarmTileData td;
            if (!Tiles.TryGetValue(k, out td))
            {
                Tiles[k] = new FarmTileData { X = x, Y = y, State = SoilState.Tilled };
                return true;
            }
            if (td.State == SoilState.Untilled)
            {
                td.State = SoilState.Tilled;
                return true;
            }
            return false;
        }

        public bool UntillTile(int x, int y)
        {
            string k = Key(x, y);
            FarmTileData td;
            if (Tiles.TryGetValue(k, out td))
            {
                if (td.HasCrop()) return false; // Não destrói plantações ativas acidentalmente
                Tiles.Remove(k);
                return true;
            }
            return false;
        }

        public bool WaterTile(int x, int y)
        {
            FarmTileData td = GetTile(x, y);
            if (td == null || td.State == SoilState.Untilled) return false;
            if (td.State == SoilState.Watered) return false;
            td.State = SoilState.Watered;
            return true;
        }

        /// <summary>
        /// Solo especial extremamente nutritivo ao redor dos destroços do avião P-32 na Fazenda!
        /// Acelera o crescimento das plantações e dobra a produtividade da colheita.
        /// </summary>
        public static bool IsCrashSiteFertileTile(int x, int y)
        {
            return x >= 11 && x <= 25 && y >= 15 && y <= 26;
        }

        public bool PlantSeed(int x, int y, string seedItemId)
        {
            string err;
            return PlantSeed(x, y, seedItemId, null, out err);
        }

        public bool PlantSeed(int x, int y, string seedItemId, Season? currentSeason, out string errorMsg)
        {
            errorMsg = "";
            if (Irrigation != null && Irrigation.HasDitch(x, y))
            {
                errorMsg = "Não é possível plantar dentro de uma vala de irrigação!";
                return false;
            }
            FarmTileData td = GetTile(x, y);
            if (td == null || td.State == SoilState.Untilled || td.HasCrop())
            {
                errorMsg = "Are a terra na Fazenda com a Enxada antes de plantar sementes!";
                return false;
            }

            CropDefinition def = CropCatalog.GetBySeedId(seedItemId);
            if (def == null)
            {
                errorMsg = "Semente desconhecida.";
                return false;
            }

            if (currentSeason.HasValue && !def.IsCompatibleWithSeason(currentSeason.Value))
            {
                errorMsg = string.Format("{0} não é indicada para {1}. Época ideal: {2}.",
                    def.Name, CropDefinition.SeasonName(currentSeason.Value), def.GetSeasonsDisplay());
                return false;
            }

            td.CropId = def.CropId;
            td.DaysGrown = 0;
            td.DaysRequired = def.DaysToGrow;
            td.Regrows = def.Regrows;
            td.RegrowDays = def.RegrowDays;
            td.HarvestsDone = 0;
            td.MaxHarvests = def.MaxHarvests;
            return true;
        }

        public string TryHarvest(int x, int y)
        {
            string crop; int qty; string err;
            return TryHarvestWithTool(x, y, null, out crop, out qty, out err) ? crop : null;
        }

        public bool TryHarvestWithTool(int x, int y, string equippedToolId, out string harvestedCrop, out int yieldQty, out string errorMsg)
        {
            harvestedCrop = null;
            yieldQty = 0;
            errorMsg = "";
            FarmTileData td = GetTile(x, y);
            if (td == null || !td.IsReadyToHarvest())
                return false;

            CropDefinition def = CropCatalog.GetByCropId(td.CropId);
            if (def != null && !string.IsNullOrEmpty(def.RequiredHarvestTool) && !string.IsNullOrEmpty(equippedToolId))
            {
                // Se o jogador está segurando outra ferramenta que não a exigida nem o Cesto, avisa com clareza
                if (!string.Equals(equippedToolId, def.RequiredHarvestTool, StringComparison.OrdinalIgnoreCase)
                    && !string.Equals(equippedToolId, "item_cesto", StringComparison.OrdinalIgnoreCase))
                {
                    string toolLabel = def.RequiredHarvestTool == "tool_facao" ? "Facão" : "Enxada";
                    errorMsg = string.Format("Para colher {0}, utilize o(a) {1}!", def.Name, toolLabel);
                    return false;
                }
            }

            harvestedCrop = td.CropId;
            int minY = def != null ? Math.Max(1, def.YieldMin) : 1;
            int maxY = def != null ? Math.Max(minY, def.YieldMax) : 1;
            int baseQty = (minY == maxY) ? minY : (minY + ((x * 7 + y * 13 + td.HarvestsDone) % (maxY - minY + 1)));
            yieldQty = baseQty * GetHarvestYieldMultiplier(x, y);

            td.HarvestsDone++;
            bool keepsGrowing = td.Regrows && (td.MaxHarvests == 0 || td.HarvestsDone < td.MaxHarvests);
            if (keepsGrowing)
            {
                int regrow = td.RegrowDays > 0 ? td.RegrowDays : 2;
                td.DaysGrown = Math.Max(1, td.DaysRequired - regrow);
            }
            else
            {
                td.CropId = null;
                td.DaysGrown = 0;
                td.DaysRequired = 0;
                td.Regrows = false;
                td.RegrowDays = 0;
                td.HarvestsDone = 0;
                td.MaxHarvests = 0;
            }
            return true;
        }

        public static int GetHarvestYieldMultiplier(int x, int y)
        {
            return IsCrashSiteFertileTile(x, y) ? 2 : 1;
        }

        public void ProcessOvernightGrowth(bool isRainingToday, WorldManager world = null, ResourceSystem resources = null, Func<int, int, bool> isObstacleBlocked = null)
        {
            foreach (var kv in Tiles)
            {
                FarmTileData td = kv.Value;
                if (td.HasCrop() && td.State == SoilState.Watered)
                {
                    int growStep = IsCrashSiteFertileTile(td.X, td.Y) ? 2 : 1;
                    if (td.DaysGrown < td.DaysRequired)
                        td.DaysGrown = Math.Min(td.DaysRequired, td.DaysGrown + growStep);
                }
                if (td.State != SoilState.Untilled)
                {
                    td.State = isRainingToday ? SoilState.Watered : SoilState.Tilled;
                    td.IrrigatedByDitch = false;
                }
            }

            // Renovação automática diária da irrigação por valas (1 quadrado de água -> 1 plantação adjacente/dia)
            if (Irrigation != null && world != null)
                Irrigation.ApplyDailyAutomaticIrrigation(this, world, resources, isObstacleBlocked);
        }
    }
}
