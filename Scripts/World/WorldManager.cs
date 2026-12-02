using System;
using System.Collections.Generic;
using System.Drawing;

namespace VilaYacanto.World
{
    public class PortalInfo
    {
        public int TileX { get; set; }
        public int TileY { get; set; }
        public string TargetBiome { get; set; }
        public float TargetX { get; set; }
        public float TargetY { get; set; }
        public string Label { get; set; }
    }

    public class BuildingObject
    {
        public string Name { get; set; }
        public int TileX { get; set; }
        public int TileY { get; set; }
        public int WidthTiles { get; set; }
        public int HeightTiles { get; set; }
        public int DoorTileX { get; set; }
        public int DoorTileY { get; set; }
        public PointF[] WindowRelPositions { get; set; }
        public Color RoofColor { get; set; }
        public Color WallColor { get; set; }
        public string SpriteKey { get; set; }
        public string InteractionType { get; set; } // e.g., "DoorCasa", "Shop", "Forge", "House:Casa_01"
        public string TargetInteriorBiome { get; set; }
    }

    public class BridgeRect
    {
        public int X { get; set; }
        public int Y { get; set; }
        public int Width { get; set; }
        public int Height { get; set; }
    }

    public class StreetLamp
    {
        public int TileX { get; set; }
        public int TileY { get; set; }
        public bool IsTorch { get; set; }
    }

    public enum WorldPropType
    {
        Bench,
        FlowerBed,
        Crate,
        Barrel,
        TrashBin,
        FenceH,
        FenceV,
        GardenPlanter,
        FallenLog,
        Mushroom,
        Wildflowers,
        FarmTools,
        StreetSign,
        Mailbox,
        Bunting,
        MarketCart,
        Bicycle,
        MiniGarden,
        Waterfall,
        Starfish,
        Boat,
        FishingNet,
        Buoy,
        MineCrystal,
        MineRail,
        MineCart,
        MineLantern,
        SignArrowNorth,
        SignArrowSouth,
        SignArrowEast,
        SignArrowWest,
        TempleRuin,
        AncientStatue,
        CarvedStone,
        TempleColumn,
        NightMoonFlower
    }

    public class WorldProp
    {
        public int TileX { get; set; }
        public int TileY { get; set; }
        public WorldPropType PropType { get; set; }
        public bool BlocksMovement { get; set; }
        public string Label { get; set; }
    }

    public class InteriorFurniture
    {
        public string Name { get; set; }
        public int TileX { get; set; }
        public int TileY { get; set; }
        public int WidthTiles { get; set; }
        public int HeightTiles { get; set; }
        public Color PrimaryColor { get; set; }
        public Color AccentColor { get; set; }
        public string Kind { get; set; } // Bed, Table, Rug, Bookshelf, Stove, Workbench, Desk, Crate, Barrel, Plant, Painting, Lamp, Net
        public bool BlocksMovement { get; set; }
        public bool IsLit { get; set; }
        public string ExamineText { get; set; }
    }

    public class HouseInteriorDef
    {
        public string BiomeId { get; set; }
        public string DisplayName { get; set; }
        public string OwnerNpcId { get; set; }
        public bool StoneFloor { get; set; }
        public Color WallColor { get; set; }
        public Color RugColor { get; set; }
        public int ReturnDoorX { get; set; }
        public int ReturnDoorY { get; set; }
        public int BedX { get; set; }
        public int BedY { get; set; }
        public List<InteriorFurniture> Furniture { get; set; }
    }

    public class WorldManager
    {
        public const int MapWidth = 56;
        public const int MapHeight = 38;
        public const int VilaWidth = 112;
        public const int VilaHeight = 86;
        public const int TileSize = 40;

        public string CurrentBiome { get; set; }
        public bool IsMountainEntranceUnblocked { get; set; }
        public bool IsMineEntranceUnblocked { get; set; }
        public Dictionary<string, List<PortalInfo>> Portals { get; private set; }
        public Dictionary<string, List<BuildingObject>> Buildings { get; private set; }
        public Dictionary<string, List<BridgeRect>> Bridges { get; private set; }
        public Dictionary<string, List<StreetLamp>> Lamps { get; private set; }
        public Dictionary<string, List<WorldProp>> Props { get; private set; }
        public Dictionary<string, HouseInteriorDef> Interiors { get; private set; }

        public WorldManager()
        {
            CurrentBiome = "Fazenda";
            Portals = new Dictionary<string, List<PortalInfo>>(StringComparer.OrdinalIgnoreCase);
            Buildings = new Dictionary<string, List<BuildingObject>>(StringComparer.OrdinalIgnoreCase);
            Bridges = new Dictionary<string, List<BridgeRect>>(StringComparer.OrdinalIgnoreCase);
            Lamps = new Dictionary<string, List<StreetLamp>>(StringComparer.OrdinalIgnoreCase);
            Props = new Dictionary<string, List<WorldProp>>(StringComparer.OrdinalIgnoreCase);
            Interiors = new Dictionary<string, HouseInteriorDef>(StringComparer.OrdinalIgnoreCase);
            BuildAllBiomes();
        }

        public int GetBiomeWidth(string biome)
        {
            if (string.Equals(biome, "Vila", StringComparison.OrdinalIgnoreCase)) return VilaWidth;
            if (string.Equals(biome, "Mina", StringComparison.OrdinalIgnoreCase)) return 20;
            if (IsInteriorBiome(biome)) return 26;
            return MapWidth;
        }

        public int GetBiomeHeight(string biome)
        {
            if (string.Equals(biome, "Vila", StringComparison.OrdinalIgnoreCase)) return VilaHeight;
            if (string.Equals(biome, "Mina", StringComparison.OrdinalIgnoreCase)) return 14;
            if (IsInteriorBiome(biome)) return 22;
            return MapHeight;
        }

        public bool IsInteriorBiome(string biome)
        {
            if (string.IsNullOrEmpty(biome)) return false;
            return string.Equals(biome, "Casa", StringComparison.OrdinalIgnoreCase)
                || biome.StartsWith("Casa_", StringComparison.OrdinalIgnoreCase);
        }

        public static bool IsVilaExitOpening(int x, int y)
        {
            // West -> Fazenda
            if (x <= 3 && y >= 40 && y <= 43) return true;
            // East -> Floresta_Leste (corredor aberto à direita da cidade)
            if (x >= VilaWidth - 4 && y >= 40 && y <= 43) return true;
            // North-West dry land -> Floresta_Norte_Vila (acima da cidade, em terra firme!)
            if (y <= 3 && x >= 24 && x <= 27) return true;
            // North -> Montanha (coberta pela rocha sólida até futura missão)
            if (y <= 3 && x >= 53 && x <= 56) return true;
            // South -> Praia
            if (y >= VilaHeight - 4 && x >= 53 && x <= 56) return true;
            return false;
        }

        public static bool IsFazendaRoadTile(int x, int y)
        {
            // Main horizontal farm road (West forest entrance x=0 -> Farmhouse -> Bridge 1 -> East Vila exit x=55)
            if (y == 18 && x >= 0 && x <= 55) return true;
            // Farmhouse front walkway
            if (x == 9 && y >= 10 && y <= 18) return true;
            // Natural dirt trail North -> Floresta_Norte_Fazenda (dry land x=27..28)
            if (x >= 27 && x <= 28 && y >= 0 && y <= 18) return true;
            // Natural dirt trail South -> Floresta_Sul_Fazenda (dry land x=29..30, connecting main road & Bridge 2)
            if (x >= 29 && x <= 30 && y >= 18 && y <= 37) return true;
            // Secondary path across southern Bridge 2
            if (y == 30 && x >= 17 && x <= 30) return true;
            return false;
        }

        public static bool IsVilaRoadTile(int x, int y)
        {
            // Main East-West Avenue (West Fazenda exit -> Central Plaza -> Bridge 1 -> East Floresta_Leste exit)
            if (y >= 40 && y <= 43 && x >= 0 && x <= VilaWidth - 1) return true;
            // North-West Forest Trail (connects North Civic Boulevard to Floresta_Norte_Vila on dry land!)
            if (x >= 25 && x <= 26 && y >= 0 && y <= 20) return true;
            // Main North-South Avenue (North exit -> Prefeitura -> Plaza -> South exit)
            if (x >= 53 && x <= 56 && y >= 0 && y <= VilaHeight - 1) return true;
            // Central Plaza (symmetric open town square around Fountain at 53..56, 39..42)
            if (x >= 47 && x <= 62 && y >= 35 && y <= 47) return true;
            // North Civic & Residential Boulevard (connects Armazém, Prefeitura, Forja, Casa_01, Casa_02)
            if (y >= 19 && y <= 22 && x >= 6 && x <= 104) return true;
            // South Residential Boulevard (across Bridge 2, connects Casa_06..Casa_10)
            if (y >= 62 && y <= 65 && x >= 6 && x <= 104) return true;
            // West Residential Avenue (connects Casa_02, Casa_03, Casa_05, Casa_06, Casa_07, Casa_10)
            if (x >= 20 && x <= 22 && y >= 19 && y <= 82) return true;
            // East Riverside Avenue (connects Casa_01, Casa_04, Casa_09)
            if (x >= 84 && x <= 87 && y >= 19 && y <= 65) return true;

            // Individual front-door access walkways leading directly to EVERY house & civic door!
            if (x >= 37 && x <= 39 && y >= 15 && y <= 20) return true; // Armazém door
            if (x >= 45 && x <= 48 && y >= 15 && y <= 20) return true; // Caixa de Remessas
            if (x >= 54 && x <= 56 && y >= 15 && y <= 20) return true; // Prefeitura door
            if (x >= 71 && x <= 73 && y >= 15 && y <= 20) return true; // Forja door
            if (x >= 94 && x <= 97 && y >= 17 && y <= 20) return true; // Casa_01 door
            if (x >= 10 && x <= 13 && y >= 18 && y <= 20) return true; // Casa_02 door
            if (x >= 7 && x <= 10 && y >= 37 && y <= 41) return true;  // Casa_03 door
            if (x >= 94 && x <= 97 && y >= 37 && y <= 41) return true; // Casa_04 door
            if (x >= 28 && x <= 31 && y >= 37 && y <= 41) return true; // Casa_05 door
            if (x >= 10 && x <= 13 && y >= 59 && y <= 63) return true; // Casa_06 door
            if (x >= 29 && x <= 32 && y >= 60 && y <= 63) return true; // Casa_07 door
            if (x >= 66 && x <= 69 && y >= 60 && y <= 63) return true; // Casa_08 door
            if (x >= 91 && x <= 94 && y >= 59 && y <= 63) return true; // Casa_09 door
            if (x >= 28 && x <= 31 && y >= 63 && y <= 66) return true; // Casa_10 north connector
            if (x >= 27 && x <= 32 && y >= 78 && y <= 81) return true; // Casa_10 spacious front entrance courtyard
            if (y >= 80 && y <= 81 && x >= 20 && x <= 56) return true; // Southern Residential Lane linking Casa_10 to West & Main Avenues!
            return false;
        }

        private void BuildAllBiomes()
        {
            // =================================================================
            // 1. FAZENDA (Área do Acidente Aéreo P-32 + Abrigo Simples + Córrego + Saída única a Leste)
            // =================================================================
            Portals["Fazenda"] = new List<PortalInfo>
            {
                new PortalInfo { TileX = 55, TileY = 18, TargetBiome = "Vila", TargetX = 2.5f, TargetY = 41.5f, Label = "Leste -> Vila Yacanto" },
                new PortalInfo { TileX = 55, TileY = 19, TargetBiome = "Vila", TargetX = 2.5f, TargetY = 41.5f, Label = "Leste -> Vila Yacanto" },
                // Entrada aberta a Oeste para a nova Floresta Amazônica Densa!
                new PortalInfo { TileX = 0, TileY = 16, TargetBiome = "Floresta", TargetX = 53.5f, TargetY = 16.5f, Label = "Oeste -> Floresta Amazônica" },
                new PortalInfo { TileX = 0, TileY = 17, TargetBiome = "Floresta", TargetX = 53.5f, TargetY = 17.5f, Label = "Oeste -> Floresta Amazônica" },
                new PortalInfo { TileX = 0, TileY = 18, TargetBiome = "Floresta", TargetX = 53.5f, TargetY = 18.5f, Label = "Oeste -> Floresta Amazônica" },
                new PortalInfo { TileX = 0, TileY = 19, TargetBiome = "Floresta", TargetX = 53.5f, TargetY = 19.5f, Label = "Oeste -> Floresta Amazônica" }
            };

            // =================================================================
            // 1B. FLORESTA AMAZÔNICA DENSA (Conectada à lateral esquerda da Fazenda)
            // =================================================================
            Portals["Floresta"] = new List<PortalInfo>
            {
                new PortalInfo { TileX = 55, TileY = 16, TargetBiome = "Fazenda", TargetX = 2.0f, TargetY = 16.5f, Label = "Leste -> Fazenda" },
                new PortalInfo { TileX = 55, TileY = 17, TargetBiome = "Fazenda", TargetX = 2.0f, TargetY = 17.5f, Label = "Leste -> Fazenda" },
                new PortalInfo { TileX = 55, TileY = 18, TargetBiome = "Fazenda", TargetX = 2.0f, TargetY = 18.5f, Label = "Leste -> Fazenda" },
                new PortalInfo { TileX = 55, TileY = 19, TargetBiome = "Fazenda", TargetX = 2.0f, TargetY = 19.5f, Label = "Leste -> Fazenda" }
            };
            Buildings["Floresta"] = new List<BuildingObject>();
            Bridges["Floresta"] = new List<BridgeRect>
            {
                new BridgeRect { X = 21, Y = 17, Width = 6, Height = 3 }
            };
            Lamps["Floresta"] = new List<StreetLamp>();
            Props["Floresta"] = new List<WorldProp>
            {
                new WorldProp { TileX = 48, TileY = 15, PropType = WorldPropType.FallenLog, BlocksMovement = true },
                new WorldProp { TileX = 44, TileY = 21, PropType = WorldPropType.Mushroom, BlocksMovement = false },
                new WorldProp { TileX = 36, TileY = 14, PropType = WorldPropType.FallenLog, BlocksMovement = true },
                new WorldProp { TileX = 32, TileY = 22, PropType = WorldPropType.Wildflowers, BlocksMovement = false },
                new WorldProp { TileX = 16, TileY = 15, PropType = WorldPropType.FallenLog, BlocksMovement = true },
                new WorldProp { TileX = 14, TileY = 21, PropType = WorldPropType.Mushroom, BlocksMovement = false },
                new WorldProp { TileX = 29, TileY = 19, PropType = WorldPropType.Wildflowers, BlocksMovement = false },
                new WorldProp { TileX = 10, TileY = 18, PropType = WorldPropType.Wildflowers, BlocksMovement = false }
            };
            Buildings["Fazenda"] = new List<BuildingObject>
            {
                new BuildingObject
                {
                    Name = "Destroços do Avião P-32",
                    TileX = 6, TileY = 4, WidthTiles = 8, HeightTiles = 6,
                    DoorTileX = 9, DoorTileY = 10,
                    RoofColor = Color.FromArgb(186, 48, 42), WallColor = Color.FromArgb(220, 218, 210),
                    SpriteKey = "CrashSite/aviao_p32_destrocos.png",
                    InteractionType = "CrashWreckage"
                },
                new BuildingObject
                {
                    Name = "Asa Quebrada (P-32)",
                    TileX = 14, TileY = 5, WidthTiles = 2, HeightTiles = 2,
                    DoorTileX = 14, DoorTileY = 7,
                    RoofColor = Color.Gray, WallColor = Color.DarkGray,
                    SpriteKey = "CrashSite/asa_quebrada.png",
                    InteractionType = "CrashWing"
                },
                new BuildingObject
                {
                    Name = "Mala Queimada",
                    TileX = 5, TileY = 8, WidthTiles = 1, HeightTiles = 1,
                    DoorTileX = 5, DoorTileY = 9,
                    RoofColor = Color.SaddleBrown, WallColor = Color.Brown,
                    SpriteKey = "CrashSite/mala_queimada.png",
                    InteractionType = "CrashSuitcase"
                },
                new BuildingObject
                {
                    Name = "Abrigo de Lona (Dormir / Construir)",
                    TileX = 17, TileY = 6, WidthTiles = 4, HeightTiles = 3,
                    DoorTileX = 18, DoorTileY = 9,
                    RoofColor = Color.FromArgb(198, 176, 132), WallColor = Color.FromArgb(148, 122, 82),
                    SpriteKey = "CrashSite/abrigo_lona.png",
                    InteractionType = "CampBed"
                }
            };
            Bridges["Fazenda"] = new List<BridgeRect>
            {
                new BridgeRect { X = 23, Y = 17, Width = 9, Height = 3 },
                new BridgeRect { X = 19, Y = 29, Width = 9, Height = 3 }
            };
            // Postes elétricos gratuitos removidos da Fazenda (substituídos por crafting de Poste de Tocha e Poste Elétrico avançado!)
            Lamps["Fazenda"] = new List<StreetLamp>();
            Props["Fazenda"] = new List<WorldProp>
            {
                // Wooden fence & yard accents near Farmhouse (preserving all agricultural clearings!)
                new WorldProp { TileX = 5, TileY = 10, PropType = WorldPropType.FenceH, BlocksMovement = true },
                new WorldProp { TileX = 6, TileY = 10, PropType = WorldPropType.FlowerBed, BlocksMovement = false },
                new WorldProp { TileX = 7, TileY = 10, PropType = WorldPropType.FarmTools, BlocksMovement = true },
                new WorldProp { TileX = 11, TileY = 10, PropType = WorldPropType.Bench, BlocksMovement = true },
                new WorldProp { TileX = 12, TileY = 10, PropType = WorldPropType.Crate, BlocksMovement = true },
                new WorldProp { TileX = 16, TileY = 9, PropType = WorldPropType.Barrel, BlocksMovement = true },
                new WorldProp { TileX = 16, TileY = 10, PropType = WorldPropType.FlowerBed, BlocksMovement = false },
                // Natural rural details: wildflowers, mushrooms & fallen logs
                new WorldProp { TileX = 8, TileY = 12, PropType = WorldPropType.Wildflowers, BlocksMovement = false },
                new WorldProp { TileX = 17, TileY = 14, PropType = WorldPropType.Wildflowers, BlocksMovement = false },
                new WorldProp { TileX = 20, TileY = 16, PropType = WorldPropType.Mushroom, BlocksMovement = false },
                new WorldProp { TileX = 34, TileY = 16, PropType = WorldPropType.FallenLog, BlocksMovement = true },
                new WorldProp { TileX = 36, TileY = 20, PropType = WorldPropType.Mushroom, BlocksMovement = false },
                new WorldProp { TileX = 46, TileY = 16, PropType = WorldPropType.Wildflowers, BlocksMovement = false },
                new WorldProp { TileX = 18, TileY = 28, PropType = WorldPropType.Wildflowers, BlocksMovement = false },
                // Placas direcionais em terra firme indicando os acessos abertos às florestas e à vila
                new WorldProp { TileX = 3,  TileY = 16, PropType = WorldPropType.SignArrowWest,  BlocksMovement = false, Label = "Floresta" },
                new WorldProp { TileX = 25, TileY = 3,  PropType = WorldPropType.SignArrowNorth, BlocksMovement = false, Label = "Floresta Norte" },
                new WorldProp { TileX = 32, TileY = 34, PropType = WorldPropType.SignArrowSouth, BlocksMovement = false, Label = "Floresta Sul" },
                new WorldProp { TileX = 52, TileY = 16, PropType = WorldPropType.SignArrowEast,  BlocksMovement = false, Label = "Vila Yacanto" }
            };

            // =================================================================
            // 2. CASA DO JOGADOR (Interior da Fazenda)
            // =================================================================
            Portals["Casa"] = new List<PortalInfo>
            {
                new PortalInfo { TileX = 12, TileY = 19, TargetBiome = "Fazenda", TargetX = 9, TargetY = 11.2f, Label = "Sair para a Fazenda" },
                new PortalInfo { TileX = 13, TileY = 19, TargetBiome = "Fazenda", TargetX = 9, TargetY = 11.2f, Label = "Sair para a Fazenda" }
            };
            Buildings["Casa"] = new List<BuildingObject>
            {
                new BuildingObject
                {
                    Name = "Cama (Dormir e Salvar)",
                    TileX = 16, TileY = 11, WidthTiles = 2, HeightTiles = 3,
                    DoorTileX = 15, DoorTileY = 12,
                    RoofColor = Color.FromArgb(200, 55, 55), WallColor = Color.FromArgb(135, 85, 45),
                    SpriteKey = "Casa_Player/cama.png",
                    InteractionType = "Bed"
                }
            };
            Bridges["Casa"] = new List<BridgeRect>();
            Lamps["Casa"] = new List<StreetLamp>();
            Props["Casa"] = new List<WorldProp>();

            // =================================================================
            // 3. VILA YACANTO COMPLETA (112x86 — 10 Casas Modulares Espaçosas + Centro Cívico Modular + Praça + Rio)
            // =================================================================
            Portals["Vila"] = new List<PortalInfo>
            {
                new PortalInfo { TileX = 0,   TileY = 41, TargetBiome = "Fazenda",             TargetX = 53.5f, TargetY = 18.5f, Label = "<- Oeste: Fazenda" },
                new PortalInfo { TileX = 0,   TileY = 42, TargetBiome = "Fazenda",             TargetX = 53.5f, TargetY = 18.5f, Label = "<- Oeste: Fazenda" },
                new PortalInfo { TileX = 54,  TileY = 0,  TargetBiome = "Montanha",            TargetX = 28,    TargetY = 35.5f, Label = "^ Norte: Montanha & Mina" },
                new PortalInfo { TileX = 55,  TileY = 0,  TargetBiome = "Montanha",            TargetX = 28,    TargetY = 35.5f, Label = "^ Norte: Montanha & Mina" },
                new PortalInfo { TileX = 54,  TileY = 85, TargetBiome = "Praia",               TargetX = 28,    TargetY = 2.0f,  Label = "v Sul: Praia de Yacanto" },
                new PortalInfo { TileX = 55,  TileY = 85, TargetBiome = "Praia",               TargetX = 28,    TargetY = 2.0f,  Label = "v Sul: Praia de Yacanto" },
                // Novas conexões florestais: Leste da Cidade e Acima da Cidade (em terra firme, longe do rio!)
                new PortalInfo { TileX = 111, TileY = 41, TargetBiome = "Floresta_Leste",      TargetX = 2.0f,  TargetY = 18.0f, Label = "-> Leste: Floresta Oriental" },
                new PortalInfo { TileX = 111, TileY = 42, TargetBiome = "Floresta_Leste",      TargetX = 2.0f,  TargetY = 19.0f, Label = "-> Leste: Floresta Oriental" },
                new PortalInfo { TileX = 25,  TileY = 0,  TargetBiome = "Floresta_Norte_Vila", TargetX = 25.0f, TargetY = 35.5f, Label = "^ Norte: Bosque de Yacanto" },
                new PortalInfo { TileX = 26,  TileY = 0,  TargetBiome = "Floresta_Norte_Vila", TargetX = 26.0f, TargetY = 35.5f, Label = "^ Norte: Bosque de Yacanto" }
            };

            // Os 3 modelos estáticos antigos (Armazém, Prefeitura e Forja) foram removidos daqui e
            // reconstruídos integralmente no ModularBuildingSystem (com fachadas modulares + interiores reais)!
            List<BuildingObject> vilaBuildings = new List<BuildingObject>
            {
                // Grande rocha sólida bloqueando completamente a passagem norte para a Montanha (futura liberação)
                new BuildingObject
                {
                    Name = "Grande Rocha (Entrada da Montanha Bloqueada)",
                    TileX = 53, TileY = 0, WidthTiles = 4, HeightTiles = 3,
                    DoorTileX = 54, DoorTileY = 3,
                    RoofColor = Color.DimGray, WallColor = Color.Gray,
                    SpriteKey = "Bioma_Montanha/pedra_mina_bloqueio.png",
                    InteractionType = "MountainBoulder"
                },
                new BuildingObject
                {
                    Name = "Caixa de Remessas",
                    TileX = 46, TileY = 13, WidthTiles = 2, HeightTiles = 2,
                    DoorTileX = 46, DoorTileY = 15,
                    RoofColor = Color.FromArgb(182, 122, 54), WallColor = Color.FromArgb(138, 84, 38),
                    SpriteKey = "Furniture/caixa_remessas.png",
                    InteractionType = "ShippingBin"
                },
                new BuildingObject
                {
                    Name = "Fonte da Praça Central",
                    TileX = 53, TileY = 39, WidthTiles = 4, HeightTiles = 4,
                    DoorTileX = 55, DoorTileY = 43,
                    RoofColor = Color.DodgerBlue, WallColor = Color.LightGray,
                    SpriteKey = "Bioma_Vila/fonte_praca.png",
                    InteractionType = "Fountain"
                }
            };
            Buildings["Vila"] = vilaBuildings;

            // Two Bridges crossing Vila's winding river (~x=80)
            Bridges["Vila"] = new List<BridgeRect>
            {
                new BridgeRect { X = 75, Y = 40, Width = 10, Height = 4 },
                new BridgeRect { X = 75, Y = 62, Width = 10, Height = 4 }
            };

            // Postes elétricos gratuitos removidos da Vila (iluminação feita por Postes de Tocha, Tochas e Fogueiras estratégicas!)
            Lamps["Vila"] = new List<StreetLamp>();

            // Organized Central Plaza (symmetric benches, gardens, flowers) & Clean Boulevard Accents
            Props["Vila"] = new List<WorldProp>
            {
                // Symmetric Central Plaza Benches (facing the central fountain at 53..56, 39..42)
                new WorldProp { TileX = 50, TileY = 38, PropType = WorldPropType.Bench, BlocksMovement = true },
                new WorldProp { TileX = 59, TileY = 38, PropType = WorldPropType.Bench, BlocksMovement = true },
                new WorldProp { TileX = 50, TileY = 44, PropType = WorldPropType.Bench, BlocksMovement = true },
                new WorldProp { TileX = 59, TileY = 44, PropType = WorldPropType.Bench, BlocksMovement = true },
                // Symmetric Plaza Flower Beds & Ornamental Gardens
                new WorldProp { TileX = 49, TileY = 37, PropType = WorldPropType.FlowerBed, BlocksMovement = false },
                new WorldProp { TileX = 60, TileY = 37, PropType = WorldPropType.FlowerBed, BlocksMovement = false },
                new WorldProp { TileX = 49, TileY = 45, PropType = WorldPropType.FlowerBed, BlocksMovement = false },
                new WorldProp { TileX = 60, TileY = 45, PropType = WorldPropType.FlowerBed, BlocksMovement = false },
                new WorldProp { TileX = 52, TileY = 36, PropType = WorldPropType.Wildflowers, BlocksMovement = false },
                new WorldProp { TileX = 57, TileY = 36, PropType = WorldPropType.Wildflowers, BlocksMovement = false },
                new WorldProp { TileX = 52, TileY = 46, PropType = WorldPropType.Wildflowers, BlocksMovement = false },
                new WorldProp { TileX = 57, TileY = 46, PropType = WorldPropType.Wildflowers, BlocksMovement = false },
                // Clean civic planters flanking Prefeitura & Armazém
                new WorldProp { TileX = 48, TileY = 16, PropType = WorldPropType.FlowerBed, BlocksMovement = false },
                new WorldProp { TileX = 62, TileY = 16, PropType = WorldPropType.FlowerBed, BlocksMovement = false },
                // Placas com setas indicativas em terra firme para acessos ABERTOS (sem seta para a Montanha bloqueada!)
                new WorldProp { TileX = 4,   TileY = 39, PropType = WorldPropType.SignArrowWest,  BlocksMovement = false, Label = "Fazenda" },
                new WorldProp { TileX = 107, TileY = 39, PropType = WorldPropType.SignArrowEast,  BlocksMovement = false, Label = "Floresta Leste" },
                new WorldProp { TileX = 23,  TileY = 4,  PropType = WorldPropType.SignArrowNorth, BlocksMovement = false, Label = "Bosque Norte" },
                new WorldProp { TileX = 57,  TileY = 81, PropType = WorldPropType.SignArrowSouth, BlocksMovement = false, Label = "Praia" }
            };

            // =================================================================
            // 7. QUATRO NOVAS FLORESTAS CONECTADAS AO MAPA (Total: 5 Florestas!)
            // =================================================================
            // 7a. Floresta à direita da Cidade (Floresta_Leste) — Acesso EXCLUSIVO ao Templo Asteca pela saída Leste!
            Portals["Floresta_Leste"] = new List<PortalInfo>
            {
                new PortalInfo { TileX = 0,  TileY = 18, TargetBiome = "Vila",            TargetX = 109.0f, TargetY = 41.0f, Label = "<- Oeste: Vila Yacanto" },
                new PortalInfo { TileX = 0,  TileY = 19, TargetBiome = "Vila",            TargetX = 109.0f, TargetY = 42.0f, Label = "<- Oeste: Vila Yacanto" },
                new PortalInfo { TileX = 55, TileY = 17, TargetBiome = "Floresta_Templo", TargetX = 2.0f,   TargetY = 17.5f, Label = "Leste -> Região do Templo Asteca" },
                new PortalInfo { TileX = 55, TileY = 18, TargetBiome = "Floresta_Templo", TargetX = 2.0f,   TargetY = 18.5f, Label = "Leste -> Região do Templo Asteca" },
                new PortalInfo { TileX = 55, TileY = 19, TargetBiome = "Floresta_Templo", TargetX = 2.0f,   TargetY = 19.5f, Label = "Leste -> Região do Templo Asteca" },
                new PortalInfo { TileX = 55, TileY = 20, TargetBiome = "Floresta_Templo", TargetX = 2.0f,   TargetY = 20.5f, Label = "Leste -> Região do Templo Asteca" }
            };
            Buildings["Floresta_Leste"] = new List<BuildingObject>();
            Bridges["Floresta_Leste"] = new List<BridgeRect>();
            Lamps["Floresta_Leste"] = new List<StreetLamp>();
            Props["Floresta_Leste"] = new List<WorldProp>
            {
                new WorldProp { TileX = 18, TileY = 14, PropType = WorldPropType.FallenLog, BlocksMovement = true },
                new WorldProp { TileX = 30, TileY = 22, PropType = WorldPropType.Mushroom, BlocksMovement = false },
                new WorldProp { TileX = 40, TileY = 16, PropType = WorldPropType.Wildflowers, BlocksMovement = false }
            };

            // 7b. Floresta acima da Fazenda (Floresta_Norte_Fazenda)
            Portals["Floresta_Norte_Fazenda"] = new List<PortalInfo>
            {
                new PortalInfo { TileX = 27, TileY = 37, TargetBiome = "Fazenda", TargetX = 27.0f, TargetY = 2.0f, Label = "v Sul: Fazenda" },
                new PortalInfo { TileX = 28, TileY = 37, TargetBiome = "Fazenda", TargetX = 28.0f, TargetY = 2.0f, Label = "v Sul: Fazenda" }
            };
            Buildings["Floresta_Norte_Fazenda"] = new List<BuildingObject>();
            Bridges["Floresta_Norte_Fazenda"] = new List<BridgeRect>();
            Lamps["Floresta_Norte_Fazenda"] = new List<StreetLamp>();
            Props["Floresta_Norte_Fazenda"] = new List<WorldProp>
            {
                new WorldProp { TileX = 22, TileY = 24, PropType = WorldPropType.Mushroom, BlocksMovement = false },
                new WorldProp { TileX = 34, TileY = 18, PropType = WorldPropType.FallenLog, BlocksMovement = true }
            };

            // 7c. Floresta abaixo da Fazenda (Floresta_Sul_Fazenda)
            Portals["Floresta_Sul_Fazenda"] = new List<PortalInfo>
            {
                new PortalInfo { TileX = 29, TileY = 0, TargetBiome = "Fazenda", TargetX = 29.0f, TargetY = 35.5f, Label = "^ Norte: Fazenda" },
                new PortalInfo { TileX = 30, TileY = 0, TargetBiome = "Fazenda", TargetX = 30.0f, TargetY = 35.5f, Label = "^ Norte: Fazenda" }
            };
            Buildings["Floresta_Sul_Fazenda"] = new List<BuildingObject>();
            Bridges["Floresta_Sul_Fazenda"] = new List<BridgeRect>();
            Lamps["Floresta_Sul_Fazenda"] = new List<StreetLamp>();
            Props["Floresta_Sul_Fazenda"] = new List<WorldProp>
            {
                new WorldProp { TileX = 16, TileY = 12, PropType = WorldPropType.Wildflowers, BlocksMovement = false },
                new WorldProp { TileX = 36, TileY = 20, PropType = WorldPropType.FallenLog, BlocksMovement = true }
            };

            // 7d. Floresta acima da Cidade (Floresta_Norte_Vila — conectada em terra firme em X=25..26!)
            Portals["Floresta_Norte_Vila"] = new List<PortalInfo>
            {
                new PortalInfo { TileX = 25, TileY = 37, TargetBiome = "Vila", TargetX = 25.0f, TargetY = 2.0f, Label = "v Sul: Vila Yacanto" },
                new PortalInfo { TileX = 26, TileY = 37, TargetBiome = "Vila", TargetX = 26.0f, TargetY = 2.0f, Label = "v Sul: Vila Yacanto" }
            };
            Buildings["Floresta_Norte_Vila"] = new List<BuildingObject>();
            Bridges["Floresta_Norte_Vila"] = new List<BridgeRect>();
            Lamps["Floresta_Norte_Vila"] = new List<StreetLamp>();
            Props["Floresta_Norte_Vila"] = new List<WorldProp>
            {
                new WorldProp { TileX = 20, TileY = 15, PropType = WorldPropType.Mushroom, BlocksMovement = false },
                new WorldProp { TileX = 38, TileY = 22, PropType = WorldPropType.Wildflowers, BlocksMovement = false }
            };

            // Adiciona saídas Norte e Sul na Fazenda em terra firme conectando às novas florestas
            Portals["Fazenda"].Add(new PortalInfo { TileX = 27, TileY = 0,  TargetBiome = "Floresta_Norte_Fazenda", TargetX = 27.0f, TargetY = 35.5f, Label = "^ Norte: Mata Norte da Fazenda" });
            Portals["Fazenda"].Add(new PortalInfo { TileX = 28, TileY = 0,  TargetBiome = "Floresta_Norte_Fazenda", TargetX = 28.0f, TargetY = 35.5f, Label = "^ Norte: Mata Norte da Fazenda" });
            Portals["Fazenda"].Add(new PortalInfo { TileX = 29, TileY = 37, TargetBiome = "Floresta_Sul_Fazenda",   TargetX = 29.0f, TargetY = 2.0f,  Label = "v Sul: Mata Sul da Fazenda" });
            Portals["Fazenda"].Add(new PortalInfo { TileX = 30, TileY = 37, TargetBiome = "Floresta_Sul_Fazenda",   TargetX = 30.0f, TargetY = 2.0f,  Label = "v Sul: Mata Sul da Fazenda" });

            // Build all 10 Decorated Independent House Interiors!
            BuildAllTenInteriors();

            // =================================================================
            // 4. MONTANHA
            // =================================================================
            Portals["Montanha"] = new List<PortalInfo>
            {
                new PortalInfo { TileX = 28, TileY = 37, TargetBiome = "Vila", TargetX = 54.5f, TargetY = 4.5f, Label = "v Sul: Vila Yacanto" },
                new PortalInfo { TileX = 29, TileY = 37, TargetBiome = "Vila", TargetX = 54.5f, TargetY = 4.5f, Label = "v Sul: Vila Yacanto" },
                new PortalInfo { TileX = 36, TileY = 11, TargetBiome = "Mina", TargetX = 10,    TargetY = 3.0f, Label = "Entrar na Mina Subterrânea" }
            };
            Buildings["Montanha"] = new List<BuildingObject>
            {
                new BuildingObject
                {
                    Name = "Entrada da Mina de Yacanto",
                    TileX = 32, TileY = 4, WidthTiles = 8, HeightTiles = 7,
                    DoorTileX = 36, DoorTileY = 11,
                    RoofColor = Color.FromArgb(55, 50, 62), WallColor = Color.FromArgb(35, 30, 40),
                    SpriteKey = "Bioma_Montanha/entrada_mina.png",
                    InteractionType = "MineEntrance"
                },
                // Pedra gigante bloqueando fisicamente a entrada da mina (preparada para futura missão de remoção!)
                new BuildingObject
                {
                    Name = "Pedra Gigante (Entrada da Mina Bloqueada)",
                    TileX = 35, TileY = 10, WidthTiles = 3, HeightTiles = 2,
                    DoorTileX = 36, DoorTileY = 12,
                    RoofColor = Color.DimGray, WallColor = Color.Gray,
                    SpriteKey = "Bioma_Montanha/pedra_mina_bloqueio.png",
                    InteractionType = "MineBoulder"
                }
            };
            Bridges["Montanha"] = new List<BridgeRect>
            {
                new BridgeRect { X = 15, Y = 18, Width = 7, Height = 3 }
            };
            Lamps["Montanha"] = new List<StreetLamp>();
            Props["Montanha"] = new List<WorldProp>
            {
                new WorldProp { TileX = 18, TileY = 4,  PropType = WorldPropType.Waterfall, BlocksMovement = false },
                new WorldProp { TileX = 19, TileY = 4,  PropType = WorldPropType.Waterfall, BlocksMovement = false },
                new WorldProp { TileX = 13, TileY = 12, PropType = WorldPropType.FallenLog, BlocksMovement = true },
                new WorldProp { TileX = 25, TileY = 16, PropType = WorldPropType.Mushroom, BlocksMovement = false },
                new WorldProp { TileX = 30, TileY = 14, PropType = WorldPropType.Wildflowers, BlocksMovement = false },
                new WorldProp { TileX = 26, TileY = 24, PropType = WorldPropType.Wildflowers, BlocksMovement = false },
                new WorldProp { TileX = 34, TileY = 19, PropType = WorldPropType.Mushroom, BlocksMovement = false },
                new WorldProp { TileX = 31, TileY = 12, PropType = WorldPropType.Crate, BlocksMovement = true },
                new WorldProp { TileX = 40, TileY = 12, PropType = WorldPropType.Barrel, BlocksMovement = true }
            };

            // =================================================================
            // 5. PRAIA
            // =================================================================
            Portals["Praia"] = new List<PortalInfo>
            {
                new PortalInfo { TileX = 28, TileY = 0, TargetBiome = "Vila", TargetX = 54.5f, TargetY = 83.0f, Label = "^ Norte: Vila Yacanto" },
                new PortalInfo { TileX = 29, TileY = 0, TargetBiome = "Vila", TargetX = 54.5f, TargetY = 83.0f, Label = "^ Norte: Vila Yacanto" }
            };
            // Cabana antiga substituída pela Loja de Pesca Modular construída pelo ModularBuildingSystem em (36, 9)!
            Buildings["Praia"] = new List<BuildingObject>();
            Bridges["Praia"] = new List<BridgeRect>
            {
                // Ponte completa da Praia: inicia na areia firme (Y=19) e avança sobre o mar (Y=30), totalmente caminhável nos dois sentidos!
                new BridgeRect { X = 26, Y = 19, Width = 5, Height = 12 }
            };
            Lamps["Praia"] = new List<StreetLamp>
            {
                new StreetLamp { TileX = 25, TileY = 21 },
                new StreetLamp { TileX = 31, TileY = 21 },
                new StreetLamp { TileX = 35, TileY = 15 },
                new StreetLamp { TileX = 44, TileY = 15 }
            };
            Props["Praia"] = new List<WorldProp>
            {
                new WorldProp { TileX = 16, TileY = 20, PropType = WorldPropType.Boat, BlocksMovement = true },
                new WorldProp { TileX = 34, TileY = 15, PropType = WorldPropType.FishingNet, BlocksMovement = false },
                new WorldProp { TileX = 35, TileY = 16, PropType = WorldPropType.Barrel, BlocksMovement = true },
                new WorldProp { TileX = 44, TileY = 16, PropType = WorldPropType.Crate, BlocksMovement = true },
                new WorldProp { TileX = 37, TileY = 16, PropType = WorldPropType.StreetSign, BlocksMovement = true, Label = "LOJA DE PESCA" },
                new WorldProp { TileX = 25, TileY = 23, PropType = WorldPropType.Buoy, BlocksMovement = false },
                new WorldProp { TileX = 31, TileY = 24, PropType = WorldPropType.Buoy, BlocksMovement = false },
                new WorldProp { TileX = 12, TileY = 19, PropType = WorldPropType.Starfish, BlocksMovement = false },
                new WorldProp { TileX = 22, TileY = 20, PropType = WorldPropType.Starfish, BlocksMovement = false },
                new WorldProp { TileX = 40, TileY = 19, PropType = WorldPropType.Starfish, BlocksMovement = false },
                new WorldProp { TileX = 44, TileY = 17, PropType = WorldPropType.Wildflowers, BlocksMovement = false }
            };

            // =================================================================
            // 6. MINA SUBTERRÂNEA
            // =================================================================
            Portals["Mina"] = new List<PortalInfo>
            {
                new PortalInfo { TileX = 10, TileY = 1, TargetBiome = "Montanha", TargetX = 36, TargetY = 12.2f, Label = "Escada de Saída -> Montanha" }
            };
            Buildings["Mina"] = new List<BuildingObject>();
            Bridges["Mina"] = new List<BridgeRect>();
            Lamps["Mina"] = new List<StreetLamp>
            {
                new StreetLamp { TileX = 8, TileY = 2 },
                new StreetLamp { TileX = 12, TileY = 2 }
            };
            Props["Mina"] = new List<WorldProp>
            {
                new WorldProp { TileX = 3,  TileY = 3,  PropType = WorldPropType.MineCrystal, BlocksMovement = true },
                new WorldProp { TileX = 16, TileY = 4,  PropType = WorldPropType.MineCrystal, BlocksMovement = true },
                new WorldProp { TileX = 15, TileY = 11, PropType = WorldPropType.MineCrystal, BlocksMovement = true },
                new WorldProp { TileX = 5,  TileY = 2,  PropType = WorldPropType.MineRail, BlocksMovement = false },
                new WorldProp { TileX = 6,  TileY = 2,  PropType = WorldPropType.MineRail, BlocksMovement = false },
                new WorldProp { TileX = 7,  TileY = 2,  PropType = WorldPropType.MineCart, BlocksMovement = true },
                new WorldProp { TileX = 13, TileY = 2,  PropType = WorldPropType.Barrel, BlocksMovement = true },
                new WorldProp { TileX = 14, TileY = 2,  PropType = WorldPropType.Crate, BlocksMovement = true },
                new WorldProp { TileX = 4,  TileY = 9,  PropType = WorldPropType.MineLantern, BlocksMovement = true },
                new WorldProp { TileX = 16, TileY = 8,  PropType = WorldPropType.MineLantern, BlocksMovement = true }
            };

            // =================================================================
            // 8. FLORESTA DO TEMPLO ASTECA (Acesso EXCLUSIVO depois da Floresta Leste)
            // =================================================================
            Portals["Floresta_Templo"] = new List<PortalInfo>
            {
                new PortalInfo { TileX = 0, TileY = 17, TargetBiome = "Floresta_Leste", TargetX = 53.5f, TargetY = 17.5f, Label = "<- Oeste: Floresta Leste" },
                new PortalInfo { TileX = 0, TileY = 18, TargetBiome = "Floresta_Leste", TargetX = 53.5f, TargetY = 18.5f, Label = "<- Oeste: Floresta Leste" },
                new PortalInfo { TileX = 0, TileY = 19, TargetBiome = "Floresta_Leste", TargetX = 53.5f, TargetY = 19.5f, Label = "<- Oeste: Floresta Leste" },
                new PortalInfo { TileX = 0, TileY = 20, TargetBiome = "Floresta_Leste", TargetX = 53.5f, TargetY = 20.5f, Label = "<- Oeste: Floresta Leste" },
                // Entrada monumental do Templo dos Dez Altares!
                new PortalInfo { TileX = 20, TileY = 12, TargetBiome = "Templo_Asteca", TargetX = 27.5f, TargetY = 33.5f, Label = "Entrar no Templo dos Dez Altares" },
                new PortalInfo { TileX = 21, TileY = 12, TargetBiome = "Templo_Asteca", TargetX = 28.5f, TargetY = 33.5f, Label = "Entrar no Templo dos Dez Altares" }
            };
            Buildings["Floresta_Templo"] = new List<BuildingObject>
            {
                new BuildingObject
                {
                    Name = "Templo Asteca dos Dez Altares",
                    TileX = 16, TileY = 4, WidthTiles = 10, HeightTiles = 8,
                    DoorTileX = 20, DoorTileY = 12,
                    RoofColor = Color.FromArgb(118, 108, 86), WallColor = Color.FromArgb(88, 82, 68),
                    SpriteKey = "Temple/templo_asteca_entrada.png",
                    InteractionType = "AztecTempleEntrance"
                }
            };
            Bridges["Floresta_Templo"] = new List<BridgeRect>
            {
                new BridgeRect { X = 32, Y = 17, Width = 6, Height = 3 }
            };
            Lamps["Floresta_Templo"] = new List<StreetLamp>
            {
                // Tochas de madeira acesas (NUNCA postes urbanos!) flanqueando o Templo Asteca e a trilha da mata!
                new StreetLamp { TileX = 18, TileY = 12, IsTorch = true },
                new StreetLamp { TileX = 23, TileY = 12, IsTorch = true },
                new StreetLamp { TileX = 14, TileY = 16, IsTorch = true },
                new StreetLamp { TileX = 27, TileY = 16, IsTorch = true },
                new StreetLamp { TileX = 10, TileY = 17, IsTorch = true },
                new StreetLamp { TileX = 31, TileY = 17, IsTorch = true }
            };
            Props["Floresta_Templo"] = new List<WorldProp>
            {
                new WorldProp { TileX = 6,  TileY = 16, PropType = WorldPropType.SignArrowWest,   BlocksMovement = false, Label = "Templo Asteca ->" },
                new WorldProp { TileX = 44, TileY = 14, PropType = WorldPropType.TempleRuin,      BlocksMovement = true,  Label = "Ruína Asteca Antiga" },
                new WorldProp { TileX = 40, TileY = 22, PropType = WorldPropType.AncientStatue,   BlocksMovement = true,  Label = "Estátua do Guardião" },
                new WorldProp { TileX = 29, TileY = 14, PropType = WorldPropType.CarvedStone,     BlocksMovement = true,  Label = "Pedra Esculpida" },
                new WorldProp { TileX = 27, TileY = 23, PropType = WorldPropType.TempleRuin,      BlocksMovement = true,  Label = "Ruína Coberta por Musgo" },
                new WorldProp { TileX = 16, TileY = 13, PropType = WorldPropType.TempleColumn,    BlocksMovement = true,  Label = "Coluna do Templo" },
                new WorldProp { TileX = 25, TileY = 13, PropType = WorldPropType.TempleColumn,    BlocksMovement = true,  Label = "Coluna do Templo" },
                new WorldProp { TileX = 14, TileY = 19, PropType = WorldPropType.AncientStatue,   BlocksMovement = true,  Label = "Estátua da Caipora" },
                // Vegetação natural, troncos caídos, cogumelos e flores silvestres integrando o templo à floresta
                new WorldProp { TileX = 15, TileY = 11, PropType = WorldPropType.Wildflowers,     BlocksMovement = false, Label = "Samambaia da Mata" },
                new WorldProp { TileX = 26, TileY = 11, PropType = WorldPropType.Wildflowers,     BlocksMovement = false, Label = "Flores Silvestres" },
                new WorldProp { TileX = 13, TileY = 14, PropType = WorldPropType.Mushroom,        BlocksMovement = false, Label = "Cogumelo da Mata" },
                new WorldProp { TileX = 28, TileY = 13, PropType = WorldPropType.Mushroom,        BlocksMovement = false, Label = "Cogumelo da Mata" },
                new WorldProp { TileX = 10, TileY = 22, PropType = WorldPropType.FallenLog,       BlocksMovement = true,  Label = "Tronco Caído" },
                new WorldProp { TileX = 34, TileY = 24, PropType = WorldPropType.FallenLog,       BlocksMovement = true,  Label = "Tronco Caído" },
                new WorldProp { TileX = 12, TileY = 26, PropType = WorldPropType.NightMoonFlower, BlocksMovement = false, Label = "Flor-da-Lua Noturna" },
                new WorldProp { TileX = 38, TileY = 28, PropType = WorldPropType.NightMoonFlower, BlocksMovement = false, Label = "Flor-da-Lua Noturna" },
                new WorldProp { TileX = 46, TileY = 26, PropType = WorldPropType.NightMoonFlower, BlocksMovement = false, Label = "Flor-da-Lua Noturna" },
                new WorldProp { TileX = 18, TileY = 22, PropType = WorldPropType.Wildflowers,     BlocksMovement = false, Label = "Flores Silvestres" },
                new WorldProp { TileX = 23, TileY = 21, PropType = WorldPropType.Wildflowers,     BlocksMovement = false, Label = "Flores Silvestres" }
            };

            // =================================================================
            // 9. TEMPLO ASTECA DOS DEZ ALTARES (Interior Monumental)
            // =================================================================
            Portals["Templo_Asteca"] = new List<PortalInfo>
            {
                new PortalInfo { TileX = 27, TileY = 36, TargetBiome = "Floresta_Templo", TargetX = 20.5f, TargetY = 13.5f, Label = "v Sair para Floresta do Templo" },
                new PortalInfo { TileX = 28, TileY = 36, TargetBiome = "Floresta_Templo", TargetX = 21.5f, TargetY = 13.5f, Label = "v Sair para Floresta do Templo" }
            };
            Buildings["Templo_Asteca"] = new List<BuildingObject>();
            Bridges["Templo_Asteca"] = new List<BridgeRect>();
            Lamps["Templo_Asteca"] = new List<StreetLamp>
            {
                new StreetLamp { TileX = 24, TileY = 33 },
                new StreetLamp { TileX = 31, TileY = 33 },
                new StreetLamp { TileX = 22, TileY = 14 },
                new StreetLamp { TileX = 33, TileY = 14 }
            };
            Props["Templo_Asteca"] = new List<WorldProp>
            {
                new WorldProp { TileX = 12, TileY = 8,  PropType = WorldPropType.TempleColumn, BlocksMovement = true },
                new WorldProp { TileX = 43, TileY = 8,  PropType = WorldPropType.TempleColumn, BlocksMovement = true },
                new WorldProp { TileX = 12, TileY = 20, PropType = WorldPropType.TempleColumn, BlocksMovement = true },
                new WorldProp { TileX = 43, TileY = 20, PropType = WorldPropType.TempleColumn, BlocksMovement = true },
                new WorldProp { TileX = 12, TileY = 30, PropType = WorldPropType.TempleColumn, BlocksMovement = true },
                new WorldProp { TileX = 43, TileY = 30, PropType = WorldPropType.TempleColumn, BlocksMovement = true }
            };

            // =================================================================
            // 10. ILHA ANCESTRAL (Acessível exclusivamente pelo Barco restaurado!)
            // =================================================================
            Portals["Ilha_Ancestral"] = new List<PortalInfo>();
            Buildings["Ilha_Ancestral"] = new List<BuildingObject>();
            Bridges["Ilha_Ancestral"] = new List<BridgeRect>
            {
                new BridgeRect { X = 20, Y = 26, Width = 4, Height = 5 }
            };
            Lamps["Ilha_Ancestral"] = new List<StreetLamp>
            {
                new StreetLamp { TileX = 19, TileY = 25 },
                new StreetLamp { TileX = 24, TileY = 25 }
            };
            Props["Ilha_Ancestral"] = new List<WorldProp>
            {
                new WorldProp { TileX = 22, TileY = 14, PropType = WorldPropType.AncientStatue,  BlocksMovement = true,  Label = "Monólito da Ilha" },
                new WorldProp { TileX = 15, TileY = 18, PropType = WorldPropType.TempleRuin,     BlocksMovement = true,  Label = "Ruína Marinha" },
                new WorldProp { TileX = 28, TileY = 18, PropType = WorldPropType.NightMoonFlower,BlocksMovement = false, Label = "Flor-da-Lua Costeira" },
                new WorldProp { TileX = 18, TileY = 23, PropType = WorldPropType.Starfish,       BlocksMovement = false }
            };
        }

        private void BuildAllTenInteriors()
        {
            RegisterInterior("Casa_01", "Interior — Casa do Ferreiro Bastião", "NPC_01_Ferreiro", true,
                Color.FromArgb(72, 58, 56), Color.FromArgb(145, 58, 42), 62, 12, 16, 11,
                new List<InteriorFurniture>
                {
                    Furn("Bancada de Ferraria", 8, 10, 3, 2, Color.FromArgb(95, 70, 50), Color.Silver, "Workbench", true, "Ferramentas pesadas, martelos e tenazes perfeitamente alinhados."),
                    Furn("Fornalha Decorativa", 12, 9, 2, 2, Color.FromArgb(85, 42, 36), Color.OrangeRed, "Stove", true, "O calor das brasas mantém a casa do ferreiro sempre aconchegante."),
                    Furn("Caixas de Minério", 8, 15, 2, 2, Color.Sienna, Color.Peru, "Crate", true, "Minérios de cobre, ferro e ouro prontos para a forja.")
                });

            RegisterInterior("Casa_02", "Interior — Residência do Prefeito Dom Ramiro", "NPC_02_Prefeito", false,
                Color.FromArgb(62, 72, 98), Color.FromArgb(130, 42, 62), 9, 12, 16, 11,
                new List<InteriorFurniture>
                {
                    Furn("Mesa de Escritório", 8, 11, 3, 2, Color.FromArgb(110, 68, 40), Color.Wheat, "Desk", true, "Documentos oficiais, mapas do vale e livros de registro de Vila Yacanto."),
                    Furn("Estante de Livros", 11, 9, 3, 1, Color.FromArgb(98, 60, 35), Color.Gold, "Bookshelf", true, "Coleção histórica das leis e festas tradicionais da cidade."),
                    Furn("Quadro do Vale", 9, 9, 2, 1, Color.DarkGoldenrod, Color.SkyBlue, "Painting", false, "Uma bela pintura a óleo das montanhas de Yacanto.")
                });

            RegisterInterior("Casa_03", "Interior — Casa da Vendedora Helena", "NPC_03_Vendedora", false,
                Color.FromArgb(115, 76, 82), Color.FromArgb(75, 148, 92), 9, 24, 16, 11,
                new List<InteriorFurniture>
                {
                    Furn("Prateleiras de Sementes", 8, 9, 3, 1, Color.FromArgb(145, 98, 56), Color.LightGreen, "Bookshelf", true, "Pacotes organizados de sementes raras de todas as estações."),
                    Furn("Mesa de Atendimento", 8, 13, 3, 2, Color.FromArgb(165, 118, 72), Color.Gold, "Desk", true, "Caderno de encomendas e balança antiga de latão."),
                    Furn("Caixas de Produtos", 15, 16, 2, 2, Color.Peru, Color.Khaki, "Crate", true, "Estoques frescos de legumes e frutas do vale.")
                });

            RegisterInterior("Casa_04", "Interior — Casa do Pescador Mateus", "NPC_04_Pescador", false,
                Color.FromArgb(52, 82, 102), Color.FromArgb(56, 122, 158), 62, 24, 16, 11,
                new List<InteriorFurniture>
                {
                    Furn("Redes e Varas de Pesca", 8, 10, 2, 2, Color.FromArgb(135, 115, 85), Color.LightSkyBlue, "Net", true, "Redes bem trançadas e varas de bambu tratadas com óleo."),
                    Furn("Barris Marítimos", 11, 9, 2, 2, Color.SaddleBrown, Color.DarkGray, "Barrel", true, "Barris de salga com cheiro de brisa do mar."),
                    Furn("Mesa Náutica", 8, 15, 3, 2, Color.FromArgb(120, 88, 58), Color.Cyan, "Table", true, "Cartas náuticas e anzóis feitos à mão pelo Velho Mateus.")
                });

            RegisterInterior("Casa_05", "Interior — Casa do Mineiro Gael", "NPC_05_Mineiro", true,
                Color.FromArgb(68, 66, 78), Color.FromArgb(142, 104, 52), 21, 24, 16, 11,
                new List<InteriorFurniture>
                {
                    Furn("Estante de Cristais", 8, 9, 3, 1, Color.FromArgb(88, 74, 62), Color.Cyan, "Bookshelf", true, "Amostras brilhantes de quartzo, cobre e ouro das cavernas."),
                    Furn("Bancada de Escavação", 8, 13, 3, 2, Color.FromArgb(108, 80, 56), Color.Orange, "Workbench", true, "Capacetes com lanterna e mapas dos andares profundos da mina."),
                    Furn("Caixas de Ferramentas", 15, 16, 2, 2, Color.DimGray, Color.Gold, "Crate", true, "Picaretas reservas e cordas de escalada.")
                });

            RegisterInterior("Casa_06", "Interior — Casa da Agricultora Clara", "NPC_06_Agricultora", false,
                Color.FromArgb(72, 102, 74), Color.FromArgb(182, 138, 68), 9, 38, 16, 11,
                new List<InteriorFurniture>
                {
                    Furn("Fogão a Lenha", 8, 9, 2, 2, Color.FromArgb(120, 52, 42), Color.Orange, "Stove", true, "Cheirinho de café coado na hora e pão de milho quentinho!"),
                    Furn("Mesa de Colheita", 8, 14, 3, 2, Color.FromArgb(156, 110, 64), Color.LimeGreen, "Table", true, "Cestos de verduras orgânicas e mudas de flores brasileiras."),
                    Furn("Armário Rural", 12, 9, 2, 1, Color.FromArgb(132, 92, 54), Color.Wheat, "Bookshelf", true, "Potes de geleia caseira de jabuticaba e manga.")
                });

            RegisterInterior("Casa_07", "Interior — Oficina do Carpinteiro Bento", "NPC_07_Carpinteiro", false,
                Color.FromArgb(96, 72, 50), Color.FromArgb(140, 88, 48), 21, 38, 16, 11,
                new List<InteriorFurniture>
                {
                    Furn("Bancada de Marcenaria", 8, 11, 3, 2, Color.FromArgb(152, 104, 58), Color.BurlyWood, "Workbench", true, "Serrotes, plainas e aroma de madeira de Ipê e Pau-brasil recém-cortada."),
                    Furn("Pilha de Tábuas", 12, 9, 2, 2, Color.FromArgb(176, 126, 72), Color.Sienna, "Crate", true, "Madeira nobre seca ao sol para construir móveis e pontes."),
                    Furn("Barris Artesanais", 8, 16, 2, 2, Color.SaddleBrown, Color.Peru, "Barrel", true, "Barris de carvalho prontos para entrega na vila.")
                });

            RegisterInterior("Casa_08", "Interior — Cozinha da Dona Rosa", "NPC_08_Cozinheira", false,
                Color.FromArgb(128, 76, 62), Color.FromArgb(196, 86, 62), 45, 38, 16, 11,
                new List<InteriorFurniture>
                {
                    Furn("Fogão Caipira", 8, 9, 3, 2, Color.FromArgb(138, 52, 38), Color.Gold, "Stove", true, "Panelas de ferro borbulhando com comida caseira deliciosa!"),
                    Furn("Mesa Farta de Bolos", 8, 14, 3, 2, Color.FromArgb(180, 130, 82), Color.Pink, "Table", true, "Bolo de fubá, broa de milho e suco fresco de manga."),
                    Furn("Prateleira de Temperos", 12, 9, 2, 1, Color.FromArgb(122, 82, 48), Color.LightGreen, "Bookshelf", true, "Ervas aromáticas, pimentas e receitas da vovó.")
                });

            RegisterInterior("Casa_09", "Interior — Ateliê do Artesão Tiago", "NPC_09_Artesao", false,
                Color.FromArgb(88, 66, 102), Color.FromArgb(168, 92, 142), 62, 38, 16, 11,
                new List<InteriorFurniture>
                {
                    Furn("Bancada de Escultura", 8, 11, 3, 2, Color.FromArgb(148, 108, 68), Color.Violet, "Workbench", true, "Tintas naturais, pincéis e esculturas inspiradas na fauna brasileira."),
                    Furn("Galeria de Quadros", 11, 9, 3, 1, Color.Gold, Color.MediumPurple, "Painting", false, "Telas vibrantes retratando os ipês floridos de Vila Yacanto."),
                    Furn("Estante de Cerâmica", 8, 16, 2, 2, Color.FromArgb(136, 88, 66), Color.Turquoise, "Bookshelf", true, "Vasos de barro pintados à mão com motivos geométricos.")
                });

            RegisterInterior("Casa_10", "Interior — Pousada do Zé Viajante", "NPC_10_Comerciante", false,
                Color.FromArgb(74, 86, 64), Color.FromArgb(178, 122, 54), 23, 49, 16, 11,
                new List<InteriorFurniture>
                {
                    Furn("Baús de Viagem", 8, 10, 3, 2, Color.FromArgb(130, 82, 40), Color.Gold, "Crate", true, "Lembranças, especiarias e raridades trazidas de vilas distantes."),
                    Furn("Mesa de Mapas", 8, 15, 3, 2, Color.FromArgb(145, 105, 62), Color.Khaki, "Desk", true, "Rotas comerciais de todo o interior do Brasil."),
                    Furn("Barris de Especiarias", 12, 9, 2, 2, Color.Sienna, Color.Orange, "Barrel", true, "Aroma marcante de cravo, canela e café torrado.")
                });
        }

        private static InteriorFurniture Furn(string name, int x, int y, int w, int h, Color c1, Color c2, string kind, bool blocks, string text)
        {
            return new InteriorFurniture
            {
                Name = name, TileX = x, TileY = y, WidthTiles = w, HeightTiles = h,
                PrimaryColor = c1, AccentColor = c2, Kind = kind, BlocksMovement = blocks, ExamineText = text
            };
        }

        private void RegisterInterior(string biomeId, string displayName, string ownerNpcId, bool stoneFloor,
            Color wallColor, Color rugColor, int returnDoorX, int returnDoorY, int bedX, int bedY, List<InteriorFurniture> customFurniture)
        {
            List<InteriorFurniture> furn = new List<InteriorFurniture>
            {
                // Standard cozy Brazilian home essentials (Rug, Bed, Lamp, Plant)
                Furn("Tapete da Sala", 11, 13, 4, 3, rugColor, Color.Wheat, "Rug", false, "Um tapete trançado à mão."),
                Furn("Cama do Morador", bedX, bedY, 2, 3, Color.FromArgb(178, 62, 62), Color.Wheat, "Bed", true, "A cama arrumada do morador da casa."),
                Furn("Planta de Vaso", 17, 17, 1, 1, Color.ForestGreen, Color.Sienna, "Plant", true, "Uma samambaia verdinha decorando a sala."),
                Furn("Luminária de Canto", 15, 10, 1, 1, Color.DarkGoldenrod, Color.Gold, "Lamp", true, "Iluminação suave e acolhedora."),
                Furn("Tocha Interna de Parede", 9, 9, 1, 1, Color.DarkOrange, Color.Gold, "Lamp", false, "Tocha de parede mantendo o interior bem iluminado à noite."),
                Furn("Luminária de Cabeceira", Math.Max(8, bedX - 1), bedY, 1, 1, Color.DarkGoldenrod, Color.Gold, "Lamp", false, "Luminária aconchegante ao lado da cama.")
            };
            if (customFurniture != null) furn.AddRange(customFurniture);

            Interiors[biomeId] = new HouseInteriorDef
            {
                BiomeId = biomeId,
                DisplayName = displayName,
                OwnerNpcId = ownerNpcId,
                StoneFloor = stoneFloor,
                WallColor = wallColor,
                RugColor = rugColor,
                ReturnDoorX = returnDoorX,
                ReturnDoorY = returnDoorY,
                BedX = bedX,
                BedY = bedY,
                Furniture = furn
            };

            Portals[biomeId] = new List<PortalInfo>
            {
                new PortalInfo { TileX = 12, TileY = 19, TargetBiome = "Vila", TargetX = returnDoorX, TargetY = returnDoorY + 1.2f, Label = "Sair para Vila Yacanto" },
                new PortalInfo { TileX = 13, TileY = 19, TargetBiome = "Vila", TargetX = returnDoorX, TargetY = returnDoorY + 1.2f, Label = "Sair para Vila Yacanto" }
            };
            Buildings[biomeId] = new List<BuildingObject>();
            Bridges[biomeId] = new List<BridgeRect>();
            Lamps[biomeId] = new List<StreetLamp>();
            Props[biomeId] = new List<WorldProp>();
        }

        public bool IsOnBridge(string biome, float wx, float wy)
        {
            List<BridgeRect> list;
            if (Bridges.TryGetValue(biome, out list))
            {
                for (int i = 0; i < list.Count; i++)
                {
                    BridgeRect b = list[i];
                    if (wx >= b.X - 0.1f && wx <= b.X + b.Width - 0.9f &&
                        wy >= b.Y - 0.1f && wy <= b.Y + b.Height - 0.9f)
                        return true;
                }
            }
            return false;
        }

        public float GetFazendaCreekCenterX(float y)
        {
            float baseX = 36.0f - (y / (float)MapHeight) * 14.0f;
            float curve = 3.6f * (float)Math.Sin(y * 0.19f + 0.5f)
                        + 1.5f * (float)Math.Cos(y * 0.42f);
            return baseX + curve;
        }

        public void GetFazendaCreekFlowDir(float y, out float fx, out float fy)
        {
            float dx = GetFazendaCreekCenterX(y + 0.5f) - GetFazendaCreekCenterX(y - 0.5f);
            float dy = 1.0f;
            float len = (float)Math.Sqrt(dx * dx + dy * dy);
            fx = dx / len;
            fy = dy / len;
        }

        public float GetWaterSignedDistance(string biome, float x, float y)
        {
            if (biome == "Fazenda")
            {
                float creekCenterX = GetFazendaCreekCenterX(y);
                float halfWidth = 1.80f + 0.62f * (float)Math.Sin(y * 0.27f + 0.3f)
                                        + 0.28f * (float)Math.Cos(y * 0.61f);
                float sdfCreek = Math.Abs(x - creekCenterX) - halfWidth;

                float p1x = GetFazendaCreekCenterX(11.0f) + 0.6f;
                float p1Dist = (float)Math.Sqrt((x - p1x) * (x - p1x) + (y - 11.0f) * (y - 11.0f) * 1.15f);
                float sdfPool1 = p1Dist - 3.25f;

                float p2x = GetFazendaCreekCenterX(25.5f) - 0.5f;
                float p2Dist = (float)Math.Sqrt((x - p2x) * (x - p2x) + (y - 25.5f) * (y - 25.5f) * 1.15f);
                float sdfPool2 = p2Dist - 3.45f;

                return Math.Min(sdfCreek, Math.Min(sdfPool1, sdfPool2));
            }
            if (biome == "Vila")
            {
                // Winding river on the east side of Vila (~x = 80.5) crossed by two wooden bridges (75..85)
                float riverCenterX = 80.5f + 2.0f * (float)Math.Sin(y * 0.11f) + 0.8f * (float)Math.Cos(y * 0.25f);
                float halfWidth = 2.15f + 0.55f * (float)Math.Sin(y * 0.18f + 0.4f);
                float poolDist = (float)Math.Sqrt((x - 80.5f) * (x - 80.5f) + (y - 52.0f) * (y - 52.0f));
                float sdfPool = poolDist - 3.6f;
                float sdfRiver = Math.Abs(x - riverCenterX) - halfWidth;
                return Math.Min(sdfRiver, sdfPool);
            }
            if (biome == "Montanha")
            {
                float streamX = 18.5f + 4.0f * (float)Math.Sin(y * 0.19f + 0.4f) + 1.4f * (float)Math.Cos(y * 0.41f);
                float halfWidth = 1.85f + 0.55f * (float)Math.Sin(y * 0.31f);
                return Math.Abs(x - streamX) - halfWidth;
            }
            if (biome == "Floresta")
            {
                // Igarapé sinuoso atravessando a Floresta Amazônica Densa (~x = 24)
                float streamX = 24.0f + 2.4f * (float)Math.Sin(y * 0.22f + 0.6f);
                float halfWidth = 1.45f + 0.40f * (float)Math.Sin(y * 0.35f);
                return Math.Abs(x - streamX) - halfWidth;
            }
            if (biome == "Praia")
            {
                float shoreY = 23.5f + 2.3f * (float)Math.Sin(x * 0.14f) + 1.1f * (float)Math.Cos(x * 0.33f);
                return shoreY - y;
            }
            if (biome == "Floresta_Templo")
            {
                // Lago sagrado e riacho antigo da Floresta do Templo (com ponte em x=32..37, y=17..19)
                float streamX = 35.0f + 1.8f * (float)Math.Sin(y * 0.20f);
                float sdfStream = Math.Abs(x - streamX) - 1.55f;
                float lakeDist = (float)Math.Sqrt((x - 12.0f) * (x - 12.0f) + (y - 29.0f) * (y - 29.0f));
                return Math.Min(sdfStream, lakeDist - 3.6f);
            }
            if (biome == "Ilha_Ancestral")
            {
                // Ilha cercada pelo oceano: terra firme no centro (x=10..34, y=8..26), mar ao redor!
                float dx = (x - 22.0f) / 13.5f;
                float dy = (y - 17.5f) / 9.5f;
                float radial = (float)Math.Sqrt(dx * dx + dy * dy);
                return (1.0f - radial) * 9.0f;
            }
            return 99f;
        }

        public bool IsWaterTile(string biome, int x, int y)
        {
            if (IsOnBridge(biome, x, y))
                return false;
            return GetWaterSignedDistance(biome, x + 0.5f, y + 0.5f) <= 0.0f;
        }

        public bool IsTileBlocked(string biome, int x, int y)
        {
            int maxW = GetBiomeWidth(biome);
            int maxH = GetBiomeHeight(biome);
            if (x < 0 || x >= maxW || y < 0 || y >= maxH)
                return true;

            if (IsInteriorBiome(biome))
            {
                if (x < 7 || x > 18 || y < 9 || y > 19)
                    return true;

                HouseInteriorDef interior;
                if (Interiors.TryGetValue(biome, out interior))
                {
                    for (int i = 0; i < interior.Furniture.Count; i++)
                    {
                        InteriorFurniture f = interior.Furniture[i];
                        if (!f.BlocksMovement) continue;
                        if (x >= f.TileX && x < f.TileX + f.WidthTiles && y >= f.TileY && y < f.TileY + f.HeightTiles)
                            return true;
                    }
                }
            }

            if (IsWaterTile(biome, x, y))
                return true;

            List<BuildingObject> bList;
            if (Buildings.TryGetValue(biome, out bList))
            {
                for (int i = 0; i < bList.Count; i++)
                {
                    BuildingObject b = bList[i];
                    if (b.InteractionType == "MountainBoulder")
                    {
                        if (IsMountainEntranceUnblocked) continue;
                        if (x >= b.TileX && x < b.TileX + b.WidthTiles &&
                            y >= b.TileY && y < b.TileY + b.HeightTiles)
                            return true;
                        continue;
                    }
                    if (b.InteractionType == "MineBoulder")
                    {
                        if (IsMineEntranceUnblocked) continue;
                        if (x >= b.TileX && x < b.TileX + b.WidthTiles &&
                            y >= b.TileY && y < b.TileY + b.HeightTiles)
                            return true;
                        continue;
                    }
                    if (x >= b.TileX && x < b.TileX + b.WidthTiles &&
                        y >= b.TileY + 1 && y < b.TileY + b.HeightTiles)
                        return true;
                }
            }

            List<WorldProp> pList;
            if (Props.TryGetValue(biome, out pList))
            {
                for (int i = 0; i < pList.Count; i++)
                {
                    WorldProp p = pList[i];
                    if (p.BlocksMovement && p.TileX == x && p.TileY == y)
                        return true;
                }
            }
            return false;
        }

        public InteriorFurniture GetInteriorFurnitureNear(string biome, int x, int y)
        {
            HouseInteriorDef interior;
            if (!Interiors.TryGetValue(biome, out interior)) return null;
            for (int i = 0; i < interior.Furniture.Count; i++)
            {
                InteriorFurniture f = interior.Furniture[i];
                if (x >= f.TileX - 1 && x <= f.TileX + f.WidthTiles &&
                    y >= f.TileY - 1 && y <= f.TileY + f.HeightTiles)
                    return f;
            }
            return null;
        }

        public PortalInfo GetPortalAt(string biome, int x, int y)
        {
            List<PortalInfo> list;
            if (Portals.TryGetValue(biome, out list))
            {
                for (int i = 0; i < list.Count; i++)
                {
                    if (list[i].TileX == x && list[i].TileY == y)
                        return list[i];
                }
            }
            return null;
        }

        public string GetBiomeDisplayName()
        {
            HouseInteriorDef interior;
            if (Interiors.TryGetValue(CurrentBiome, out interior))
                return interior.DisplayName;

            switch (CurrentBiome)
            {
                case "Fazenda": return "Fazenda Recanto do Vale";
                case "Floresta": return "Floresta Amazônica Densa";
                case "Floresta_Leste": return "Floresta Oriental de Yacanto";
                case "Floresta_Norte_Fazenda": return "Mata Norte da Fazenda";
                case "Floresta_Sul_Fazenda": return "Mata Sul da Fazenda";
                case "Floresta_Norte_Vila": return "Bosque Norte de Yacanto";
                case "Casa": return "Interior da Casa da Fazenda";
                case "Vila": return "Cidade de Vila Yacanto";
                case "Montanha": return "Serras de Yacanto";
                case "Praia": return "Praia & Píer de Yacanto";
                case "Mina": return "Mina Subterrânea de Yacanto";
                case "Floresta_Templo": return "Floresta Antiga do Templo Asteca";
                case "Templo_Asteca": return "Templo dos Dez Altares";
                case "Ilha_Ancestral": return "Ilha Ancestral do Mar";
                default: return CurrentBiome;
            }
        }
    }
}
