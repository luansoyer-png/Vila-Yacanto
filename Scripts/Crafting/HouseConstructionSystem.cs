using System;
using System.Collections.Generic;
using VilaYacanto.Inventory;
using VilaYacanto.Resources;
using VilaYacanto.World;

namespace VilaYacanto.Crafting
{
    [Serializable]
    public class HouseConstructionData
    {
        public bool HasSitePlaced { get; set; }
        public string Biome { get; set; }
        public int TileX { get; set; }
        public int TileY { get; set; }
        public int WidthTiles { get; set; }
        public int HeightTiles { get; set; }
        public int Rotation { get; set; }
        public int Stage { get; set; }      // 0..7 (7 = Finished & Enterable!)
        public int HouseLevel { get; set; } // 1..4 (Abrigo -> Madeira -> Alvenaria -> Ampliada)

        public HouseConstructionData()
        {
            Biome = "Fazenda";
            WidthTiles = 6;
            HeightTiles = 5;
            Stage = 0;
            HouseLevel = 1;
        }
    }

    public class ConstructionStageSpec
    {
        public int StageIndex;
        public string Title;
        public string Description;
        public string SpriteKey;
        public List<RecipeIngredient> Cost;
    }

    public class HouseConstructionSystem
    {
        public HouseConstructionData Data { get; set; }
        public bool IsInPlacementMode { get; set; }
        public int PreviewTileX { get; set; }
        public int PreviewTileY { get; set; }
        public int PreviewRotation { get; set; }
        public bool PreviewIsValid { get; set; }

        public static readonly ConstructionStageSpec[] Stages =
        {
            new ConstructionStageSpec { StageIndex = 1, Title = "1. Nivelar Terreno", Description = "Limpar e nivelar o solo amazônico com estacas.", SpriteKey = "Construction/stage_1_nivelado.png", Cost = new List<RecipeIngredient> { new RecipeIngredient { ItemId = "madeira", Quantity = 4 }, new RecipeIngredient { ItemId = "fibra", Quantity = 4 } } },
            new ConstructionStageSpec { StageIndex = 2, Title = "2. Fundação e Pilares", Description = "Erguer palafitas de madeira e base de pedra.", SpriteKey = "Construction/stage_2_fundacao.png", Cost = new List<RecipeIngredient> { new RecipeIngredient { ItemId = "pedra", Quantity = 6 }, new RecipeIngredient { ItemId = "viga", Quantity = 2 } } },
            new ConstructionStageSpec { StageIndex = 3, Title = "3. Paredes e Estrutura", Description = "Montar paredes de tábuas e barro preparado.", SpriteKey = "Construction/stage_3_paredes.png", Cost = new List<RecipeIngredient> { new RecipeIngredient { ItemId = "tabua", Quantity = 8 }, new RecipeIngredient { ItemId = "barro", Quantity = 4 } } },
            new ConstructionStageSpec { StageIndex = 4, Title = "4. Portas e Janelas", Description = "Instalar porta de madeira e janelas ventiladas.", SpriteKey = "Construction/stage_4_aberturas.png", Cost = new List<RecipeIngredient> { new RecipeIngredient { ItemId = "tabua", Quantity = 6 }, new RecipeIngredient { ItemId = "cipo", Quantity = 2 } } },
            new ConstructionStageSpec { StageIndex = 5, Title = "5. Vigas e Telhado", Description = "Cobrir a estrutura com vigas e telhado de palha.", SpriteKey = "Construction/stage_5_telhado.png", Cost = new List<RecipeIngredient> { new RecipeIngredient { ItemId = "viga", Quantity = 2 }, new RecipeIngredient { ItemId = "telha_palha", Quantity = 4 } } },
            new ConstructionStageSpec { StageIndex = 6, Title = "6. Piso e Varanda", Description = "Assentar o assoalho de madeira e escada frontal.", SpriteKey = "Construction/stage_6_piso.png", Cost = new List<RecipeIngredient> { new RecipeIngredient { ItemId = "tabua", Quantity = 8 } } },
            new ConstructionStageSpec { StageIndex = 7, Title = "7. Finalizar Residência", Description = "Acabamentos finais — libera entrada e interior!", SpriteKey = "AmazonianHouses/casa_amazonica_nv1.png", Cost = new List<RecipeIngredient> { new RecipeIngredient { ItemId = "madeira", Quantity = 4 }, new RecipeIngredient { ItemId = "fibra", Quantity = 4 } } }
        };

        public HouseConstructionSystem()
        {
            Data = new HouseConstructionData();
        }

        public bool IsHouseFinished { get { return Data.HasSitePlaced && Data.Stage >= 7; } }
        public int DoorTileX { get { return Data.TileX + Data.WidthTiles / 2; } }
        public int DoorTileY { get { return Data.TileY + Data.HeightTiles; } }

        public string GetCurrentSpriteKey()
        {
            if (!Data.HasSitePlaced) return "Construction/stage_1_nivelado.png";
            if (Data.Stage < 7)
            {
                int idx = Math.Max(0, Math.Min(Stages.Length - 1, Data.Stage - 1));
                return Stages[idx].SpriteKey;
            }
            int lvl = Math.Max(1, Math.Min(4, Data.HouseLevel));
            return string.Format("AmazonianHouses/casa_amazonica_nv{0}.png", lvl);
        }

        public string GetHouseLevelTitle()
        {
            switch (Data.HouseLevel)
            {
                case 1: return "Nível 1 — Abrigo Amazônico Simples";
                case 2: return "Nível 2 — Casa de Madeira com Varanda";
                case 3: return "Nível 3 — Casa Reforçada de Alvenaria";
                default: return "Nível 4 — Casa Amazônica Ampliada";
            }
        }

        public bool ValidateSite(string biome, int tx, int ty, WorldManager world, ResourceSystem res, MasonryAndPlacementSystem placed)
        {
            if (!string.Equals(biome, "Fazenda", StringComparison.OrdinalIgnoreCase)) return false;
            int w = Data.WidthTiles;
            int h = Data.HeightTiles;
            if (tx < 3 || ty < 3 || tx + w >= WorldManager.MapWidth - 3 || ty + h >= WorldManager.MapHeight - 3)
                return false;

            for (int y = ty; y <= ty + h; y++)
            {
                for (int x = tx; x < tx + w; x++)
                {
                    if (world.IsTileBlocked(biome, x, y) || world.IsWaterTile(biome, x, y) || world.IsOnBridge(biome, x, y))
                        return false;
                    if (res != null && res.GetNodeAt(biome, x, y) != null)
                        return false;
                    if (placed != null && placed.GetAt(biome, x, y) != null)
                        return false;
                }
            }
            return true;
        }

        public bool ConfirmSitePlacement(string biome, int tx, int ty, WorldManager world, ResourceSystem res, MasonryAndPlacementSystem placed)
        {
            if (!ValidateSite(biome, tx, ty, world, res, placed)) return false;
            Data.HasSitePlaced = true;
            Data.Biome = biome;
            Data.TileX = tx;
            Data.TileY = ty;
            Data.Rotation = PreviewRotation;
            Data.Stage = 1;
            Data.HouseLevel = 1;
            IsInPlacementMode = false;
            return true;
        }

        public List<RecipeIngredient> GetNextStepCost(out string stepTitle)
        {
            if (!Data.HasSitePlaced)
            {
                stepTitle = "Escolha um terreno na Fazenda";
                return new List<RecipeIngredient>();
            }
            if (Data.Stage < 7)
            {
                ConstructionStageSpec spec = Stages[Data.Stage];
                stepTitle = spec.Title;
                return spec.Cost;
            }
            if (Data.HouseLevel == 1)
            {
                stepTitle = "Melhoria Nível 2 — Casa de Madeira com Varanda";
                return new List<RecipeIngredient>
                {
                    new RecipeIngredient { ItemId = "tabua", Quantity = 12 },
                    new RecipeIngredient { ItemId = "viga", Quantity = 4 },
                    new RecipeIngredient { ItemId = "telha_palha", Quantity = 4 }
                };
            }
            if (Data.HouseLevel == 2)
            {
                stepTitle = "Melhoria Nível 3 — Casa Reforçada de Alvenaria";
                return new List<RecipeIngredient>
                {
                    new RecipeIngredient { ItemId = "tijolo_queimado", Quantity = 12 },
                    new RecipeIngredient { ItemId = "barro", Quantity = 6 },
                    new RecipeIngredient { ItemId = "viga", Quantity = 4 }
                };
            }
            if (Data.HouseLevel == 3)
            {
                stepTitle = "Melhoria Nível 4 — Casa Amazônica Ampliada";
                return new List<RecipeIngredient>
                {
                    new RecipeIngredient { ItemId = "tijolo_queimado", Quantity = 16 },
                    new RecipeIngredient { ItemId = "tabua", Quantity = 16 },
                    new RecipeIngredient { ItemId = "viga", Quantity = 6 }
                };
            }
            stepTitle = "Residência Amazônica no Nível Máximo (Nível 4)!";
            return new List<RecipeIngredient>();
        }

        public bool CanAdvance(InventorySystem inv)
        {
            string title;
            List<RecipeIngredient> cost = GetNextStepCost(out title);
            if (!Data.HasSitePlaced || cost.Count == 0) return false;
            for (int i = 0; i < cost.Count; i++)
                if (inv.GetItemCount(cost[i].ItemId) < cost[i].Quantity) return false;
            return true;
        }

        public bool AdvanceConstructionOrUpgrade(InventorySystem inv, out string msg)
        {
            msg = "";
            string title;
            List<RecipeIngredient> cost = GetNextStepCost(out title);
            if (!Data.HasSitePlaced || cost.Count == 0)
            {
                msg = title;
                return false;
            }
            if (!CanAdvance(inv))
            {
                msg = "Materiais insuficientes para: " + title;
                return false;
            }
            for (int i = 0; i < cost.Count; i++)
                inv.RemoveItem(cost[i].ItemId, cost[i].Quantity);

            if (Data.Stage < 7)
            {
                Data.Stage++;
                msg = Data.Stage >= 7
                    ? "Parabéns! Sua Casa Amazônica foi concluída! Entre pela porta com [E]!"
                    : "Etapa concluída: " + Stages[Data.Stage - 1].Title + "!";
                return true;
            }
            if (Data.HouseLevel < 4)
            {
                Data.HouseLevel++;
                msg = "Residência melhorada para: " + GetHouseLevelTitle() + "!";
                return true;
            }
            return false;
        }

        public bool BlocksTile(string biome, int tx, int ty)
        {
            if (!Data.HasSitePlaced || !string.Equals(Data.Biome, biome, StringComparison.OrdinalIgnoreCase))
                return false;
            if (tx == DoorTileX && ty == DoorTileY) return false;
            return tx >= Data.TileX && tx < Data.TileX + Data.WidthTiles &&
                   ty >= Data.TileY && ty < Data.TileY + Data.HeightTiles;
        }

        public bool IsAtDoor(string biome, int tx, int ty)
        {
            if (!IsHouseFinished || !string.Equals(Data.Biome, biome, StringComparison.OrdinalIgnoreCase))
                return false;
            return Math.Abs(tx - DoorTileX) <= 1 && Math.Abs(ty - DoorTileY) <= 1;
        }
    }
}
