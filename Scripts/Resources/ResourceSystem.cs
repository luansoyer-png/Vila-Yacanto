using System;
using System.Collections.Generic;
using System.Drawing;
using VilaYacanto.Crafting;
using VilaYacanto.World;

namespace VilaYacanto.Resources
{
    public enum ResourceNodeType
    {
        Tree,
        Stump,
        Rock,
        CopperRock,
        IronRock,
        GoldRock,
        CoalRock,
        SeaShell,
        Bush
    }

    public enum TreeSpecies
    {
        Default = 0,
        IpeAmarelo = 1,
        IpeRoxo = 2,
        Mangueira = 3,
        Jabuticabeira = 4,
        Coqueiro = 5,
        PauBrasil = 6
    }

    [Serializable]
    public class ResourceNode
    {
        public string Biome { get; set; }
        public int X { get; set; }
        public int Y { get; set; }
        public ResourceNodeType NodeType { get; set; }
        public TreeSpecies Species { get; set; }
        public int HP { get; set; }
        public int MaxHP { get; set; }
        public string DropItemId { get; set; }
        public int DropCount { get; set; }
        public string BonusDropItemId { get; set; }
        public int BonusDropCount { get; set; }
        public float ScaleVariant { get; set; }
        public bool IsBorderTree { get; set; }
        public string LastFruitHarvestDayKey { get; set; }

        // Hit reaction & progressive trunk crack state
        [NonSerialized] public float HitShakeTimer;
        [NonSerialized] public int LastHitDir; // -1 = left, +1 = right

        public int GetCrackStage()
        {
            if (MaxHP <= 0 || HP >= MaxHP) return 0;
            return Math.Max(1, Math.Min(3, MaxHP - HP));
        }
    }

    public class FallingTreeParticle
    {
        public float X;
        public float Y;
        public float Vx;
        public float Vy;
        public float Life;
        public Color Color;
        public int Size;
    }

    public class FallingTreeAnimation
    {
        public string Biome;
        public int TileX;
        public int TileY;
        public TreeSpecies Species;
        public float ScaleVariant;
        public int FallDirection; // -1 = falls left, +1 = falls right
        public float Progress;    // 0.0 (upright) -> 1.0 (impact on ground)
        public float ImpactDustTimer;
        public bool ImpactTriggered;
        public bool RewardsCollected;
        public string DropItemId;
        public int DropCount;
        public string BonusDropItemId;
        public int BonusDropCount;
        public List<FallingTreeParticle> Particles = new List<FallingTreeParticle>();
    }

    public class ResourceSystem
    {
        public List<ResourceNode> Nodes { get; set; }
        public List<FallingTreeAnimation> FallingTrees { get; private set; }
        public List<FallingTreeParticle> HitParticles { get; private set; }
        private readonly Dictionary<string, ResourceNode> _grid = new Dictionary<string, ResourceNode>(StringComparer.OrdinalIgnoreCase);
        private readonly Random _animRng = new Random(20261122);

        // Farm generation audit statistics
        public int FarmDistributableTiles { get; private set; }
        public int FarmBorderTrees { get; private set; }
        public int FarmInteriorTrees { get; private set; }
        public int FarmTreeFootprintTiles { get; private set; }
        public int FarmRocks { get; private set; }
        public int FarmBushes { get; private set; }
        public int FarmFreeTiles { get; private set; }

        public ResourceSystem()
        {
            Nodes = new List<ResourceNode>();
            FallingTrees = new List<FallingTreeAnimation>();
            HitParticles = new List<FallingTreeParticle>();
        }

        private static string GridKey(string biome, int x, int y)
        {
            return biome + ":" + x + "," + y;
        }

        public void RebuildGridIndex()
        {
            _grid.Clear();
            for (int i = 0; i < Nodes.Count; i++)
            {
                ResourceNode n = Nodes[i];
                _grid[GridKey(n.Biome, n.X, n.Y)] = n;
            }
        }

        public void InitializeWorldResources(WorldManager world)
        {
            Nodes.Clear();
            _grid.Clear();

            // 1. Procedural Brazilian Farm (Border Forest + 50% Trees, 15% Rocks, 10% Bushes, 25% Open)
            GenerateBrazilianFarm(world);

            // 1B. Dense Amazonian Forest to the West of Fazenda + 4 New Expanded Forests!
            GenerateDenseAmazonianForest(world);
            GenerateNamedExpandedForest(world, "Floresta_Leste",         20261201, 0,  18, 55, 18);
            GenerateNamedExpandedForest(world, "Floresta_Norte_Fazenda", 20261202, 27, 37, 27, 4);
            GenerateNamedExpandedForest(world, "Floresta_Sul_Fazenda",   20261203, 29, 0,  29, 33);
            GenerateNamedExpandedForest(world, "Floresta_Norte_Vila",    20261204, 25, 37, 25, 4);
            GenerateTempleAncientForest(world);

            // 2. Vila Yacanto: Continuous Natural Forest Border (with 3 planned exits) + Planned Ornamental Brazilian Trees
            GenerateVilaForestAndTrees(world);

            // 3. Mountain pine forest & copper veins
            int[,] mtTrees = { { 6, 6 }, { 9, 9 }, { 11, 14 }, { 25, 8 }, { 44, 8 }, { 47, 15 }, { 8, 25 }, { 42, 27 } };
            for (int i = 0; i < mtTrees.GetLength(0); i++)
                AddTreeNode("Montanha", mtTrees[i, 0], mtTrees[i, 1], TreeSpecies.Default, 1.0f, false);

            int[,] mtRocks = { { 24, 13 }, { 26, 15 }, { 42, 13 }, { 45, 12 }, { 11, 22 } };
            for (int i = 0; i < mtRocks.GetLength(0); i++)
                AddNode("Montanha", mtRocks[i, 0], mtRocks[i, 1], ResourceNodeType.CopperRock, 4, "minerio_cobre", 2);

            // Depósitos de Carvão Mineral (distinto do carvão vegetal!)
            int[,] coalVeins = { { 20, 14 }, { 30, 18 }, { 40, 22 }, { 15, 25 } };
            for (int i = 0; i < coalVeins.GetLength(0); i++)
                AddNode("Montanha", coalVeins[i, 0], coalVeins[i, 1], ResourceNodeType.CoalRock, 4, "carvao_mineral", 2);
            AddNode("Fazenda", 42, 12, ResourceNodeType.CoalRock, 3, "carvao_mineral", 2);
            AddNode("Fazenda", 44, 24, ResourceNodeType.CoalRock, 3, "carvao_mineral", 2);

            // 4. Beach coconut palms & shells
            int[,] praiaPalms = { { 6, 8 }, { 13, 12 }, { 20, 9 }, { 46, 11 }, { 50, 16 } };
            for (int i = 0; i < praiaPalms.GetLength(0); i++)
                AddTreeNode("Praia", praiaPalms[i, 0], praiaPalms[i, 1], TreeSpecies.Coqueiro, 1.05f, false);

            SpawnDailySurfaceNodes(false);
        }

        public int VilaBorderTrees { get; private set; }
        public int VilaOrnamentalTrees { get; private set; }
        public int ForestTreesCount { get; private set; }

        public void GenerateDenseAmazonianForest(WorldManager world)
        {
            Random rng = new Random(20261123);
            TreeSpecies[] species =
            {
                TreeSpecies.IpeAmarelo,
                TreeSpecies.IpeRoxo,
                TreeSpecies.Mangueira,
                TreeSpecies.Jabuticabeira,
                TreeSpecies.Coqueiro,
                TreeSpecies.PauBrasil
            };
            ForestTreesCount = 0;
            int w = WorldManager.MapWidth;
            int h = WorldManager.MapHeight;

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    // Keep open East return passage to Fazenda & main winding forest trail + central clearing clear!
                    if (x >= w - 4 && y >= 15 && y <= 20) continue;
                    float trailY = 18.0f + (float)Math.Sin(x * 0.16f) * 2.4f;
                    bool onTrail = Math.Abs(y - trailY) <= 1.8f && x >= 7;
                    bool inClearing = (x >= 11 && x <= 18 && y >= 15 && y <= 22) || (x >= 32 && x <= 39 && y >= 15 && y <= 21);
                    if (onTrail || inClearing) continue;

                    if (world.IsWaterTile("Floresta", x, y) || world.IsOnBridge("Floresta", x, y)) continue;
                    if (world.IsTileBlocked("Floresta", x, y)) continue;

                    bool isBorder = (x <= 2 || x >= w - 3 || y <= 2 || y >= h - 3);
                    if (isBorder)
                    {
                        if (x == 0 || x == w - 1 || y == 0 || y == h - 1 || rng.NextDouble() < 0.72)
                        {
                            TreeSpecies sp = species[(x * 3 + y * 5 + rng.Next(6)) % species.Length];
                            AddTreeNode("Floresta", x, y, sp, 0.92f + (float)rng.NextDouble() * 0.28f, true);
                            ForestTreesCount++;
                        }
                        continue;
                    }

                    double roll = rng.NextDouble();
                    if (roll < 0.34 && (x % 2 == 0 || y % 2 == 0))
                    {
                        TreeSpecies sp = species[(x * 7 + y * 3 + rng.Next(6)) % species.Length];
                        AddTreeNode("Floresta", x, y, sp, 0.88f + (float)rng.NextDouble() * 0.30f, false);
                        ForestTreesCount++;
                    }
                    else if (roll < 0.44)
                    {
                        AddNode("Floresta", x, y, ResourceNodeType.Bush, 1, "fibra", 2);
                    }
                    else if (roll < 0.49)
                    {
                        AddNode("Floresta", x, y, ResourceNodeType.Rock, 3, "pedra", 2);
                    }
                }
            }
        }

        private void GenerateNamedExpandedForest(WorldManager world, string biome, int seed, int entryX, int entryY, int targetX, int targetY)
        {
            Random rng = new Random(seed);
            int w = world.GetBiomeWidth(biome);
            int h = world.GetBiomeHeight(biome);
            TreeSpecies[] species =
            {
                TreeSpecies.Default, TreeSpecies.IpeAmarelo, TreeSpecies.IpeRoxo,
                TreeSpecies.Mangueira, TreeSpecies.Jabuticabeira, TreeSpecies.PauBrasil
            };

            // Duas clareiras naturais distintas por floresta
            int clear1X = 14 + (seed % 7) * 2, clear1Y = 12 + (seed % 5) * 2;
            int clear2X = 34 + (seed % 5) * 2, clear2Y = 22 + (seed % 4) * 2;

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    // Trilha acessível conectando a entrada às clareiras sem nunca bloquear o portal!
                    bool nearEntry = Math.Abs(x - entryX) <= 4 && Math.Abs(y - entryY) <= 4;
                    bool onMainTrail = (Math.Abs(x - entryX) <= 2 && Math.Min(entryY, targetY) <= y && y <= Math.Max(entryY, targetY))
                                    || (Math.Abs(y - entryY) <= 2 && Math.Min(entryX, targetX) <= x && x <= Math.Max(entryX, targetX));
                    bool inClear1 = Math.Abs(x - clear1X) <= 4 && Math.Abs(y - clear1Y) <= 3;
                    bool inClear2 = Math.Abs(x - clear2X) <= 4 && Math.Abs(y - clear2Y) <= 3;
                    if (nearEntry || onMainTrail || inClear1 || inClear2) continue;

                    if (world.IsWaterTile(biome, x, y) || world.IsTileBlocked(biome, x, y)) continue;

                    bool isBorder = (x <= 2 || x >= w - 3 || y <= 2 || y >= h - 3);
                    if (isBorder)
                    {
                        if (x == 0 || x == w - 1 || y == 0 || y == h - 1 || rng.NextDouble() < 0.70)
                        {
                            TreeSpecies sp = species[(x * 3 + y * 5 + rng.Next(6)) % species.Length];
                            AddTreeNode(biome, x, y, sp, 0.90f + (float)rng.NextDouble() * 0.28f, true);
                        }
                        continue;
                    }

                    double roll = rng.NextDouble();
                    if (roll < 0.32 && (x % 2 == 0 || y % 2 == 0))
                    {
                        TreeSpecies sp = species[(x * 7 + y * 3 + rng.Next(6)) % species.Length];
                        AddTreeNode(biome, x, y, sp, 0.88f + (float)rng.NextDouble() * 0.30f, false);
                    }
                    else if (roll < 0.42)
                    {
                        AddNode(biome, x, y, ResourceNodeType.Bush, 1, "fibra", 2);
                    }
                    else if (roll < 0.47)
                    {
                        AddNode(biome, x, y, ResourceNodeType.Rock, 3, "pedra", 2);
                    }
                }
            }
        }

        /// <summary>
        /// Garante que "Floresta_Templo" possua árvores densas mesmo ao carregar um save antigo!
        /// </summary>
        public void EnsureTempleAncientForestPopulated(WorldManager world)
        {
            int templeTrees = 0;
            for (int i = 0; i < Nodes.Count; i++)
            {
                if (string.Equals(Nodes[i].Biome, "Floresta_Templo", StringComparison.OrdinalIgnoreCase)
                    && Nodes[i].NodeType == ResourceNodeType.Tree)
                    templeTrees++;
            }
            if (templeTrees < 15)
            {
                GenerateTempleAncientForest(world);
                RebuildGridIndex();
            }
        }

        /// <summary>
        /// Gera a Floresta Antiga ao redor do Templo Asteca ("Floresta_Templo") com a mesma densidade,
        /// variedade de árvores amazônicas, arbustos e rochas das demais florestas do jogo,
        /// mantendo a clareira central do templo, a entrada e a trilha principal livres e acessíveis.
        /// </summary>
        private void GenerateTempleAncientForest(WorldManager world)
        {
            const string biome = "Floresta_Templo";
            Random rng = new Random(20261299);
            int w = world.GetBiomeWidth(biome);
            int h = world.GetBiomeHeight(biome);
            TreeSpecies[] species =
            {
                TreeSpecies.Default, TreeSpecies.IpeAmarelo, TreeSpecies.IpeRoxo,
                TreeSpecies.Mangueira, TreeSpecies.Jabuticabeira, TreeSpecies.PauBrasil
            };

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    // Protege entrada oeste (portal Floresta_Leste), trilha até o templo, clareira imediata do templo e ponte!
                    bool nearWestEntry = (x <= 5 && y >= 15 && y <= 21);
                    bool onMainTrail = (y >= 16 && y <= 19 && x >= 0 && x <= 38)
                                    || (x >= 19 && x <= 22 && y >= 12 && y <= 19);
                    bool nearTempleFootprint = (x >= 15 && x <= 26 && y >= 4 && y <= 13);
                    bool nearBridge = (x >= 30 && x <= 39 && y >= 16 && y <= 20);

                    if (nearWestEntry || onMainTrail || nearTempleFootprint || nearBridge) continue;
                    if (world.IsWaterTile(biome, x, y) || world.IsTileBlocked(biome, x, y)) continue;
                    if (GetNodeAt(biome, x, y) != null) continue;

                    bool isBorder = (x <= 2 || x >= w - 3 || y <= 2 || y >= h - 3);
                    if (isBorder)
                    {
                        if (x == 0 || x == w - 1 || y == 0 || y == h - 1 || rng.NextDouble() < 0.78)
                        {
                            TreeSpecies sp = species[(x * 5 + y * 3 + rng.Next(6)) % species.Length];
                            AddTreeNode(biome, x, y, sp, 0.90f + (float)rng.NextDouble() * 0.30f, true);
                        }
                        continue;
                    }

                    // Floresta fechada e exuberante igual às outras florestas do jogo!
                    double cluster = Math.Sin(x * 0.45) * Math.Cos(y * 0.42);
                    double roll = rng.NextDouble();
                    if (roll < (0.38 + Math.Max(0, cluster) * 0.16) && ((x + y * 2) % 2 == 0 || roll < 0.24))
                    {
                        TreeSpecies sp = species[(x * 7 + y * 5 + rng.Next(6)) % species.Length];
                        AddTreeNode(biome, x, y, sp, 0.86f + (float)rng.NextDouble() * 0.34f, false);
                    }
                    else if (roll < 0.50)
                    {
                        AddNode(biome, x, y, ResourceNodeType.Bush, 1, "fibra", 2);
                    }
                    else if (roll < 0.56)
                    {
                        AddNode(biome, x, y, ResourceNodeType.Rock, 3, "pedra", 2);
                    }
                }
            }
        }

        private void GenerateVilaForestAndTrees(WorldManager world)
        {
            Random rng = new Random(20261122);
            TreeSpecies[] species =
            {
                TreeSpecies.IpeAmarelo,
                TreeSpecies.IpeRoxo,
                TreeSpecies.Mangueira,
                TreeSpecies.Jabuticabeira,
                TreeSpecies.Coqueiro,
                TreeSpecies.PauBrasil
            };

            VilaBorderTrees = 0;
            VilaOrnamentalTrees = 0;
            int w = WorldManager.VilaWidth;
            int h = WorldManager.VilaHeight;

            // 1. Continuous Natural Forest Border around ALL 4 edges of Vila (leaving ONLY the 3 planned exits open)
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    if (WorldManager.IsVilaExitOpening(x, y) || WorldManager.IsVilaRoadTile(x, y)) continue;
                    // Keep Casa_10's southern front courtyard & residential lane completely clear of border trees!
                    if (y >= 78 && y <= 82 && x >= 22 && x <= 38) continue;

                    bool isOuter = (x == 0 || x == w - 1 || y == 0 || y == h - 1);
                    bool isSecond = (x == 1 || x == w - 2 || y == 1 || y == h - 2);
                    bool isThird = (x == 2 || x == w - 3 || y == 2 || y == h - 3);
                    if (!isOuter && !isSecond && !isThird) continue;

                    float sdf = world.GetWaterSignedDistance("Vila", x + 0.5f, y + 0.5f);
                    float minWater = isOuter ? 0.0f : 0.35f;
                    if (sdf <= minWater || world.IsOnBridge("Vila", x, y)) continue;

                    bool place = isOuter
                        || (isSecond && ((x * 5 + y * 11) % 3 != 0))
                        || (isThird && rng.NextDouble() < 0.42);
                    if (place)
                    {
                        TreeSpecies sp = species[(x * 3 + y * 7 + rng.Next(6)) % species.Length];
                        float scale = 0.90f + (float)rng.NextDouble() * 0.24f;
                        AddTreeNode("Vila", x, y, sp, scale, true);
                        VilaBorderTrees++;
                    }
                }
            }

            // 2. Planned Brazilian Landscaping in Central Plaza (47..62, 35..47), Entrances & Gardens (never blocking doors, roads or houses!)
            int[,] planned =
            {
                // 4 symmetric corners around Central Plaza (clear of Casa_08 at X=60..74, Y=46..60!)
                { 45, 34 }, { 64, 34 }, { 45, 48 }, { 57, 48 },
                { 45, 39 }, { 64, 39 }, { 45, 44 }, { 64, 43 },
                // Framing the 3 Village Entrances (West, North, South) with >=2 tile house clearance
                { 20, 34 }, { 20, 39 }, { 20, 49 }, { 20, 56 },
                { 47, 17 }, { 64, 17 }, { 50, 81 }, { 59, 81 },
                // Civic Center Gardens flanking Armazém, Prefeitura & Forja
                { 28, 8 }, { 28, 14 }, { 47, 8 }, { 64, 8 }, { 79, 8 },
                // Riverside & Southern Park Groves (east of Casa_08 along river park)
                { 77, 28 }, { 77, 35 }, { 77, 50 }, { 77, 58 },
                { 44, 55 }, { 50, 55 }, { 44, 72 }, { 50, 72 }, { 62, 72 }, { 68, 72 },
                { 92, 68 }, { 98, 68 }, { 104, 68 }, { 92, 76 }, { 100, 76 }
            };
            for (int i = 0; i < planned.GetLength(0); i++)
            {
                int tx = planned[i, 0];
                int ty = planned[i, 1];
                if (world.IsTileBlocked("Vila", tx, ty) || WorldManager.IsVilaRoadTile(tx, ty)) continue;
                if (world.GetWaterSignedDistance("Vila", tx + 0.5f, ty + 0.5f) <= 0.65f) continue;
                TreeSpecies sp = species[i % species.Length];
                float scale = 0.92f + (float)(rng.NextDouble() * 0.20);
                AddTreeNode("Vila", tx, ty, sp, scale, false);
                VilaOrnamentalTrees++;
            }
        }

        private static bool IsFazendaEastExitOpening(int x, int y)
        {
            return x >= 52 && y >= 17 && y <= 20;
        }

        private static bool IsFazendaMainPathOrReserved(int x, int y)
        {
            // Destroços do P-32 + Barraca de Seu Antônio (17..20, 6..8) + Fogueira (22, 8) 100% livres de árvores!
            if (x >= 4 && x <= 23 && y >= 3 && y <= 12) return true;
            // Starter farm plot right in front of farmhouse
            if (x >= 9 && x <= 16 && y >= 12 && y <= 16) return true;
            // Dirt path from Farmhouse door down to main road (x=9, y=10..19)
            if (x >= 8 && x <= 10 && y >= 10 && y <= 19) return true;
            // Main horizontal road from West forest entrance (x=0) across Bridge 1 to East Vila exit (x=55)
            if (y >= 16 && y <= 20 && x >= 0 && x <= 55) return true;
            // Natural corridor North -> Floresta_Norte_Fazenda (dry land x=25..30, y=0..19)
            if (x >= 25 && x <= 30 && y >= 0 && y <= 19) return true;
            // Natural corridor South -> Floresta_Sul_Fazenda (dry land x=27..32, y=17..37)
            if (x >= 27 && x <= 32 && y >= 17 && y <= WorldManager.MapHeight - 1) return true;
            // Secondary path across southern Bridge 2 (y=29..31, x=17..30)
            if (y >= 29 && y <= 31 && x >= 17 && x <= 30) return true;
            return false;
        }

        private void GenerateBrazilianFarm(WorldManager world)
        {
            Random rng = new Random(20261121);
            TreeSpecies[] brazilianSpecies =
            {
                TreeSpecies.IpeAmarelo,
                TreeSpecies.IpeRoxo,
                TreeSpecies.Mangueira,
                TreeSpecies.Jabuticabeira,
                TreeSpecies.Coqueiro,
                TreeSpecies.PauBrasil
            };

            FarmBorderTrees = 0;
            FarmInteriorTrees = 0;
            FarmTreeFootprintTiles = 0;
            FarmRocks = 0;
            FarmBushes = 0;

            int mapW = WorldManager.MapWidth;
            int mapH = WorldManager.MapHeight;

            // -----------------------------------------------------------------
            // STEP 1: NATURAL FOREST BORDER ALL AROUND FAZENDA (Openings: East, West, North, South!)
            // -----------------------------------------------------------------
            for (int y = 0; y < mapH; y++)
            {
                for (int x = 0; x < mapW; x++)
                {
                    if (IsFazendaEastExitOpening(x, y)) continue;
                    // Open natural passage on West side of Fazenda leading into the Dense Amazonian Forest!
                    if (x <= 3 && y >= 15 && y <= 20) continue;
                    // Open natural corridor North -> Floresta_Norte_Fazenda!
                    if (y <= 3 && x >= 25 && x <= 30) continue;
                    // Open natural corridor South -> Floresta_Sul_Fazenda!
                    if (y >= mapH - 4 && x >= 27 && x <= 32) continue;

                    bool isOuterRim = (x == 0 || x == mapW - 1 || y == 0 || y == mapH - 1);
                    bool isSecondRing = (x == 1 || x == mapW - 2 || y == 1 || y == mapH - 2);
                    bool isThirdRing = (x == 2 || x == mapW - 3 || y == 2 || y == mapH - 3);

                    if (!isOuterRim && !isSecondRing && !isThirdRing) continue;

                    // Do not place border trees in water or on bridges (outer rim hugs the creek bank with 0 gaps)
                    float sdf = world.GetWaterSignedDistance("Fazenda", x + 0.5f, y + 0.5f);
                    float minWaterDist = isOuterRim ? 0.0f : 0.35f;
                    if (sdf <= minWaterDist || world.IsOnBridge("Fazenda", x, y)) continue;

                    // Outer rim is 100% continuous impassable barrier; 2nd/3rd rings are irregular organic forest depth
                    bool place = isOuterRim
                        || (isSecondRing && ((x * 7 + y * 13) % 3 != 0))
                        || (isThirdRing && rng.NextDouble() < 0.42);

                    if (place)
                    {
                        TreeSpecies sp = brazilianSpecies[(x * 5 + y * 3 + rng.Next(6)) % brazilianSpecies.Length];
                        float scale = 0.90f + (float)rng.NextDouble() * 0.24f;
                        AddTreeNode("Fazenda", x, y, sp, scale, true);
                        FarmBorderTrees++;
                    }
                }
            }

            // -----------------------------------------------------------------
            // STEP 2: COLLECT ALL DISTRIBUTABLE INTERIOR LAND TILES
            // -----------------------------------------------------------------
            List<Point> distributable = new List<Point>();
            bool[,] occupied = new bool[mapW, mapH];

            for (int y = 3; y < mapH - 3; y++)
            {
                for (int x = 3; x < mapW - 3; x++)
                {
                    if (world.IsTileBlocked("Fazenda", x, y)) continue;
                    if (world.IsOnBridge("Fazenda", x, y)) continue;
                    if (GetNodeAt("Fazenda", x, y) != null) continue;
                    if (world.GetWaterSignedDistance("Fazenda", x + 0.5f, y + 0.5f) <= 0.60f) continue;
                    if (IsFazendaMainPathOrReserved(x, y)) continue;

                    distributable.Add(new Point(x, y));
                }
            }

            FarmDistributableTiles = distributable.Count;

            // Exact target budgets over distributable land area:
            // 50% Trees (each 8x tree represents a 4-tile canopy footprint), 15% Rocks, 10% Bushes, 25% Free
            int targetTreeArea = (int)Math.Round(FarmDistributableTiles * 0.50);
            int targetRocks    = (int)Math.Round(FarmDistributableTiles * 0.15);
            int targetBushes   = (int)Math.Round(FarmDistributableTiles * 0.10);

            // -----------------------------------------------------------------
            // STEP 3: PLACE 50% BRAZILIAN TREES IN ORGANIC GROVES (BOSQUES)
            // -----------------------------------------------------------------
            // Score each tile using smooth multi-frequency waves so groves cluster naturally
            // and leave organic open pastures (25%) for farming!
            List<KeyValuePair<double, Point>> groveCandidates = new List<KeyValuePair<double, Point>>(distributable.Count);
            for (int i = 0; i < distributable.Count; i++)
            {
                Point p = distributable[i];
                double wave = Math.Sin(p.X * 0.21 + 0.4) * Math.Cos(p.Y * 0.25 - 0.3)
                            + 0.55 * Math.Sin((p.X - p.Y) * 0.16)
                            + 0.35 * (rng.NextDouble() - 0.5);
                groveCandidates.Add(new KeyValuePair<double, Point>(wave, p));
            }
            groveCandidates.Sort((a, b) => b.Key.CompareTo(a.Key));

            // Guarantee all 6 Brazilian species appear abundantly across the farm
            int speciesCounter = 0;
            int treeFootprintAccum = 0;
            for (int i = 0; i < groveCandidates.Count && treeFootprintAccum < targetTreeArea; i++)
            {
                Point p = groveCandidates[i].Value;
                if (occupied[p.X, p.Y]) continue;

                // Keep irregular natural spacing between trunks (at least 1 tile gap in all directions)
                bool tooCloseToTrunk = false;
                for (int oy = -1; oy <= 1 && !tooCloseToTrunk; oy++)
                {
                    for (int ox = -1; ox <= 1; ox++)
                    {
                        ResourceNode near = GetNodeAt("Fazenda", p.X + ox, p.Y + oy);
                        if (near != null && near.NodeType == ResourceNodeType.Tree && !near.IsBorderTree)
                        {
                            tooCloseToTrunk = true;
                            break;
                        }
                    }
                }
                if (tooCloseToTrunk) continue;

                TreeSpecies sp = brazilianSpecies[(speciesCounter + rng.Next(2)) % brazilianSpecies.Length];
                speciesCounter++;
                float scale = 0.88f + (float)rng.NextDouble() * 0.28f;
                AddTreeNode("Fazenda", p.X, p.Y, sp, scale, false);
                FarmInteriorTrees++;

                // Mark 4-tile canopy footprint on distributable land
                occupied[p.X, p.Y] = true;
                int claimed = 1;
                int[,] offsets = { { 1, 0 }, { -1, 0 }, { 0, -1 }, { 0, 1 } };
                for (int k = 0; k < 4 && claimed < 4; k++)
                {
                    int nx = p.X + offsets[k, 0];
                    int ny = p.Y + offsets[k, 1];
                    if (nx >= 3 && nx < mapW - 3 && ny >= 3 && ny < mapH - 3 && !occupied[nx, ny])
                    {
                        occupied[nx, ny] = true;
                        claimed++;
                    }
                }
                treeFootprintAccum += claimed;
            }
            FarmTreeFootprintTiles = treeFootprintAccum;

            // -----------------------------------------------------------------
            // STEP 4: PLACE 15% ROCKS & 10% BUSHES ON REMAINING TILES
            // -----------------------------------------------------------------
            List<Point> remaining = new List<Point>();
            for (int i = 0; i < distributable.Count; i++)
            {
                Point p = distributable[i];
                if (!occupied[p.X, p.Y])
                    remaining.Add(p);
            }

            // Shuffle remaining tiles deterministically
            for (int i = remaining.Count - 1; i > 0; i--)
            {
                int j = rng.Next(i + 1);
                Point tmp = remaining[i];
                remaining[i] = remaining[j];
                remaining[j] = tmp;
            }

            int cursor = 0;
            // 15% Rocks
            while (cursor < remaining.Count && FarmRocks < targetRocks)
            {
                Point p = remaining[cursor++];
                AddNode("Fazenda", p.X, p.Y, ResourceNodeType.Rock, 3, "pedra", 2);
                occupied[p.X, p.Y] = true;
                FarmRocks++;
            }

            // 10% Bushes (yield Fibra Vegetal when cut!)
            while (cursor < remaining.Count && FarmBushes < targetBushes)
            {
                Point p = remaining[cursor++];
                AddNode("Fazenda", p.X, p.Y, ResourceNodeType.Bush, 1, "fibra", 2);
                occupied[p.X, p.Y] = true;
                FarmBushes++;
            }

            FarmFreeTiles = Math.Max(0, FarmDistributableTiles - FarmTreeFootprintTiles - FarmRocks - FarmBushes);
        }

        public void SpawnDailySurfaceNodes(bool initialFullSpawn)
        {
            // Daily seashells along the natural curved shoreline of Praia
            Nodes.RemoveAll(n => n.Biome == "Praia" && n.NodeType == ResourceNodeType.SeaShell);
            int[,] shells = { { 8, 19 }, { 14, 18 }, { 20, 20 }, { 35, 19 }, { 42, 18 }, { 48, 20 } };
            for (int i = 0; i < shells.GetLength(0); i++)
                AddNode("Praia", shells[i, 0], shells[i, 1], ResourceNodeType.SeaShell, 1, "concha", 1);
            RebuildGridIndex();
        }

        public void AddTreeNode(string biome, int x, int y, TreeSpecies species, float scaleVariant, bool isBorderTree)
        {
            if (GetNodeAt(biome, x, y) != null) return;

            int hp = isBorderTree ? 9999 : 4;
            int woodQty = 4;
            string bonusId = null;
            int bonusQty = 0;

            switch (species)
            {
                case TreeSpecies.IpeAmarelo:    woodQty = 5; break;
                case TreeSpecies.IpeRoxo:       woodQty = 5; break;
                case TreeSpecies.Mangueira:     woodQty = 4; bonusId = "manga"; bonusQty = 2; break;
                case TreeSpecies.Jabuticabeira: woodQty = 4; bonusId = "jabuticaba"; bonusQty = 2; break;
                case TreeSpecies.Coqueiro:      woodQty = 4; bonusId = "coco"; bonusQty = 2; break;
                case TreeSpecies.PauBrasil:     woodQty = 7; hp = isBorderTree ? 9999 : 5; break;
            }

            ResourceNode node = new ResourceNode
            {
                Biome = biome,
                X = x,
                Y = y,
                NodeType = ResourceNodeType.Tree,
                Species = species,
                HP = hp,
                MaxHP = hp,
                DropItemId = "madeira",
                DropCount = woodQty,
                BonusDropItemId = bonusId,
                BonusDropCount = bonusQty,
                ScaleVariant = scaleVariant <= 0f ? 1.0f : scaleVariant,
                IsBorderTree = isBorderTree
            };
            Nodes.Add(node);
            _grid[GridKey(biome, x, y)] = node;
        }

        public void AddNode(string biome, int x, int y, ResourceNodeType type, int hp, string dropId, int dropQty)
        {
            if (GetNodeAt(biome, x, y) != null) return;
            ResourceNode node = new ResourceNode
            {
                Biome = biome,
                X = x,
                Y = y,
                NodeType = type,
                Species = TreeSpecies.Default,
                HP = hp,
                MaxHP = hp,
                DropItemId = dropId,
                DropCount = dropQty,
                ScaleVariant = 1.0f,
                IsBorderTree = false
            };
            Nodes.Add(node);
            _grid[GridKey(biome, x, y)] = node;
        }

        public ResourceNode GetNodeAt(string biome, int x, int y)
        {
            ResourceNode n;
            return _grid.TryGetValue(GridKey(biome, x, y), out n) ? n : null;
        }

        public static void RollStoneBonusDrops(Random rng, out bool gotFlint, out bool gotObsidian)
        {
            if (rng == null) rng = new Random();
            // Chances independentes: 15% Sílex e 5% Obsidiana (nunca substituem a pedra normal!)
            gotFlint = rng.NextDouble() < 0.15;
            gotObsidian = rng.NextDouble() < 0.05;
        }

        public void RemoveNode(ResourceNode node)
        {
            if (node == null) return;
            Nodes.Remove(node);
            _grid.Remove(GridKey(node.Biome, node.X, node.Y));
        }

        public bool HitNode(ResourceNode node, int power, out string droppedItem, out int droppedQty, out string bonusItem, out int bonusQty,
            float playerX = -1f, Func<int, int, bool> isObstacleTile = null, bool startFallingAnimForTrees = false)
        {
            droppedItem = null;
            droppedQty = 0;
            bonusItem = null;
            bonusQty = 0;
            if (node == null || node.IsBorderTree) return false;

            int fallDir = (playerX >= 0f && playerX > node.X + 0.5f) ? -1 : 1;
            if (isObstacleTile != null && isObstacleTile(node.X + fallDir * 2, node.Y))
                fallDir = -fallDir; // Never fall into a building/wall if the opposite side is clear!

            node.LastHitDir = fallDir;
            node.HitShakeTimer = 0.28f;
            SpawnHitChips(node.X, node.Y, fallDir, node.NodeType == ResourceNodeType.Tree ? 7 : 4);

            node.HP -= Math.Max(1, power);
            if (node.HP <= 0)
            {
                string dItem = node.DropItemId;
                int dQty = node.DropCount;
                string bItem = node.BonusDropItemId;
                int bQty = node.BonusDropCount;

                if (node.NodeType == ResourceNodeType.Tree)
                {
                    TreeSpecies treeSp = node.Species;
                    float treeScale = node.ScaleVariant;

                    // Convert base tile to Stump immediately
                    node.NodeType = ResourceNodeType.Stump;
                    node.HP = 2;
                    node.MaxHP = 2;
                    node.DropCount = 2;
                    node.BonusDropItemId = null;
                    node.BonusDropCount = 0;

                    if (startFallingAnimForTrees)
                    {
                        FallingTreeAnimation anim = new FallingTreeAnimation
                        {
                            Biome = node.Biome,
                            TileX = node.X,
                            TileY = node.Y,
                            Species = treeSp,
                            ScaleVariant = treeScale,
                            FallDirection = fallDir,
                            Progress = 0f,
                            ImpactDustTimer = 0f,
                            ImpactTriggered = false,
                            RewardsCollected = false,
                            DropItemId = dItem,
                            DropCount = dQty,
                            BonusDropItemId = bItem,
                            BonusDropCount = bQty
                        };
                        SpawnCanopyLeaves(anim, 10);
                        FallingTrees.Add(anim);
                        // Resources will be granted at final ground impact (no premature or duplicate drops!)
                        return true;
                    }
                }
                else
                {
                    RemoveNode(node);
                }

                droppedItem = dItem;
                droppedQty = dQty;
                bonusItem = bItem;
                bonusQty = bQty;
                return true;
            }
            return false;
        }

        private void SpawnHitChips(int tileX, int tileY, int dir, int count)
        {
            for (int i = 0; i < count; i++)
            {
                HitParticles.Add(new FallingTreeParticle
                {
                    X = tileX * 40 + 20 + _animRng.Next(-8, 9),
                    Y = tileY * 40 + 24 + _animRng.Next(-8, 5),
                    Vx = dir * _animRng.Next(18, 56) + _animRng.Next(-15, 16),
                    Vy = _animRng.Next(-52, -18),
                    Life = 0.42f + (float)_animRng.NextDouble() * 0.2f,
                    Color = (i % 2 == 0) ? Color.FromArgb(208, 146, 94) : Color.FromArgb(136, 84, 28),
                    Size = _animRng.Next(3, 6)
                });
            }
        }

        private void SpawnCanopyLeaves(FallingTreeAnimation anim, int count)
        {
            Color leafCol = (anim.Species == TreeSpecies.IpeAmarelo) ? Color.Gold
                : (anim.Species == TreeSpecies.IpeRoxo ? Color.MediumOrchid : Color.FromArgb(86, 168, 66));
            for (int i = 0; i < count; i++)
            {
                anim.Particles.Add(new FallingTreeParticle
                {
                    X = anim.TileX * 40 + 20 + _animRng.Next(-38, 39),
                    Y = anim.TileY * 40 - _animRng.Next(30, 120),
                    Vx = anim.FallDirection * _animRng.Next(12, 48) + _animRng.Next(-14, 15),
                    Vy = _animRng.Next(14, 46),
                    Life = 0.75f + (float)_animRng.NextDouble() * 0.35f,
                    Color = leafCol,
                    Size = 4
                });
            }
        }

        public void UpdateAnimations(float dt, Action<FallingTreeAnimation> onTreeImpactGround)
        {
            for (int i = 0; i < Nodes.Count; i++)
            {
                if (Nodes[i].HitShakeTimer > 0f)
                    Nodes[i].HitShakeTimer = Math.Max(0f, Nodes[i].HitShakeTimer - dt);
            }

            for (int i = HitParticles.Count - 1; i >= 0; i--)
            {
                FallingTreeParticle p = HitParticles[i];
                p.X += p.Vx * dt;
                p.Y += p.Vy * dt;
                p.Vy += 140f * dt;
                p.Life -= dt;
                if (p.Life <= 0f) HitParticles.RemoveAt(i);
            }

            for (int i = FallingTrees.Count - 1; i >= 0; i--)
            {
                FallingTreeAnimation ft = FallingTrees[i];
                if (!ft.ImpactTriggered)
                {
                    // Accelerating gravity fall curve (natural timber fall in ~0.78s!)
                    float speed = 0.55f + ft.Progress * 2.15f;
                    ft.Progress = Math.Min(1.0f, ft.Progress + dt * speed);
                    if (ft.Progress >= 1.0f)
                    {
                        ft.ImpactTriggered = true;
                        ft.ImpactDustTimer = 0.50f;
                        // Spawn ground impact dust, leaves & wood splinters!
                        for (int k = 0; k < 16; k++)
                        {
                            ft.Particles.Add(new FallingTreeParticle
                            {
                                X = (ft.TileX * 40 + 20) + ft.FallDirection * _animRng.Next(24, 136),
                                Y = ft.TileY * 40 + 32 + _animRng.Next(-10, 10),
                                Vx = ft.FallDirection * _animRng.Next(10, 60) + _animRng.Next(-25, 26),
                                Vy = _animRng.Next(-62, -16),
                                Life = 0.48f,
                                Color = (k % 3 == 0) ? Color.FromArgb(190, 178, 158) : ((k % 3 == 1) ? Color.FromArgb(179, 122, 78) : Color.FromArgb(86, 168, 66)),
                                Size = _animRng.Next(4, 7)
                            });
                        }
                        if (!ft.RewardsCollected && onTreeImpactGround != null)
                        {
                            ft.RewardsCollected = true;
                            onTreeImpactGround(ft);
                        }
                    }
                }
                else
                {
                    ft.ImpactDustTimer -= dt;
                }

                for (int p = ft.Particles.Count - 1; p >= 0; p--)
                {
                    FallingTreeParticle pt = ft.Particles[p];
                    pt.X += pt.Vx * dt;
                    pt.Y += pt.Vy * dt;
                    pt.Vy += 95f * dt;
                    pt.Life -= dt;
                    if (pt.Life <= 0f) ft.Particles.RemoveAt(p);
                }

                if (ft.ImpactTriggered && ft.ImpactDustTimer <= 0f && ft.Particles.Count == 0)
                    FallingTrees.RemoveAt(i);
            }
        }

        public static string GetSpeciesDisplayName(TreeSpecies sp)
        {
            switch (sp)
            {
                case TreeSpecies.IpeAmarelo: return "Ipê-amarelo";
                case TreeSpecies.IpeRoxo: return "Ipê-roxo";
                case TreeSpecies.Mangueira: return "Mangueira";
                case TreeSpecies.Jabuticabeira: return "Jabuticabeira";
                case TreeSpecies.Coqueiro: return "Coqueiro";
                case TreeSpecies.PauBrasil: return "Pau-brasil";
                default: return "Árvore";
            }
        }

        /// <summary>
        /// Guarantees NO tree in Vila overlaps or crowds any modular house/establishment (both on New Game and Loaded Saves).
        /// Relocates any conflicting tree to the nearest open grass tile and rebuilds spatial collisions.
        /// </summary>
        public int RelocateTreesOverlappingModularHouses(WorldManager world, ModularBuildingSystem modular)
        {
            if (world == null || modular == null || Nodes == null) return 0;

            Dictionary<string, int[]> houseBounds = new Dictionary<string, int[]>(StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < modular.Pieces.Count; i++)
            {
                ModularPiece p = modular.Pieces[i];
                if (!string.Equals(p.Biome, "Vila", StringComparison.OrdinalIgnoreCase)) continue;
                string gid = string.IsNullOrEmpty(p.HouseGroupId) ? ("piece_" + p.TileX + "_" + p.TileY) : p.HouseGroupId;
                int[] b;
                if (!houseBounds.TryGetValue(gid, out b))
                {
                    houseBounds[gid] = new[] { p.TileX, p.TileY, p.TileX, p.TileY };
                }
                else
                {
                    if (p.TileX < b[0]) b[0] = p.TileX;
                    if (p.TileY < b[1]) b[1] = p.TileY;
                    if (p.TileX > b[2]) b[2] = p.TileX;
                    if (p.TileY > b[3]) b[3] = p.TileY;
                }
            }
            if (houseBounds.Count == 0) return 0;

            Func<int, int, bool> conflictsWithHouse = (x, y) =>
            {
                foreach (KeyValuePair<string, int[]> kv in houseBounds)
                {
                    int[] b = kv.Value;
                    // Keep 1-tile horizontal & north margin + 2-tile south margin so canopies/trunks never clip roofs, walls, or doors!
                    if (x >= b[0] - 1 && x <= b[2] + 1 && y >= b[1] - 1 && y <= b[3] + 2)
                        return true;
                }
                return false;
            };

            HashSet<long> occupiedTrees = new HashSet<long>();
            for (int i = 0; i < Nodes.Count; i++)
            {
                if (string.Equals(Nodes[i].Biome, "Vila", StringComparison.OrdinalIgnoreCase))
                    occupiedTrees.Add(((long)Nodes[i].X << 32) | (uint)Nodes[i].Y);
            }

            int relocated = 0;
            int w = WorldManager.VilaWidth;
            int h = WorldManager.VilaHeight;
            for (int i = 0; i < Nodes.Count; i++)
            {
                ResourceNode n = Nodes[i];
                if (!string.Equals(n.Biome, "Vila", StringComparison.OrdinalIgnoreCase) || n.NodeType != ResourceNodeType.Tree)
                    continue;
                if (!conflictsWithHouse(n.X, n.Y))
                    continue;

                bool moved = false;
                for (int r = 1; r <= 12 && !moved; r++)
                {
                    for (int dy = -r; dy <= r && !moved; dy++)
                    {
                        for (int dx = -r; dx <= r && !moved; dx++)
                        {
                            if (Math.Abs(dx) != r && Math.Abs(dy) != r) continue;
                            int nx = n.X + dx;
                            int ny = n.Y + dy;
                            if (nx < 3 || ny < 3 || nx >= w - 3 || ny >= h - 3) continue;
                            if (conflictsWithHouse(nx, ny)) continue;
                            if (world.IsTileBlocked("Vila", nx, ny) || WorldManager.IsVilaRoadTile(nx, ny)) continue;
                            if (world.GetWaterSignedDistance("Vila", nx + 0.5f, ny + 0.5f) <= 0.75f) continue;
                            long key = ((long)nx << 32) | (uint)ny;
                            if (occupiedTrees.Contains(key)) continue;

                            occupiedTrees.Remove(((long)n.X << 32) | (uint)n.Y);
                            n.X = nx;
                            n.Y = ny;
                            occupiedTrees.Add(key);
                            moved = true;
                            relocated++;
                        }
                    }
                }
            }

            if (relocated > 0)
                RebuildGridIndex();
            return relocated;
        }

        public static bool IsFruitTreeSpecies(TreeSpecies sp)
        {
            return sp == TreeSpecies.Mangueira || sp == TreeSpecies.Jabuticabeira || sp == TreeSpecies.Coqueiro;
        }

        public static string GetFruitItemIdForTree(TreeSpecies sp)
        {
            switch (sp)
            {
                case TreeSpecies.Mangueira: return "manga";
                case TreeSpecies.Jabuticabeira: return "jabuticaba";
                case TreeSpecies.Coqueiro: return "coco";
                default: return "";
            }
        }

        /// <summary>
        /// Harvests fruit from a fruit tree when struck by the Machete (tool_facao).
        /// Strictly limited to ONCE per in-game day per individual tree (persisted via LastFruitHarvestDayKey).
        /// </summary>
        public bool TryHarvestFruitWithMachete(ResourceNode node, string currentDayKey, out string fruitItemId, out int qty, out string msg)
        {
            fruitItemId = "";
            qty = 0;
            msg = "";
            if (node == null || node.NodeType != ResourceNodeType.Tree) return false;
            if (!IsFruitTreeSpecies(node.Species))
            {
                msg = "Esta árvore não produz frutos. Use o Machado para cortar árvores grandes!";
                return false;
            }
            if (!string.IsNullOrEmpty(node.LastFruitHarvestDayKey)
                && string.Equals(node.LastFruitHarvestDayKey, currentDayKey, StringComparison.OrdinalIgnoreCase))
            {
                node.HitShakeTimer = 0.22f;
                msg = "Esta árvore já soltou seus frutos hoje. Volte amanhã para colher novamente!";
                return false;
            }

            fruitItemId = GetFruitItemIdForTree(node.Species);
            qty = (node.Species == TreeSpecies.Jabuticabeira) ? 3 : 2;
            node.LastFruitHarvestDayKey = currentDayKey ?? "Y1_S0_D1";
            node.HitShakeTimer = 0.36f;
            msg = string.Format("Você bateu na {0} com o Facão e derrubou {1} frutos no chão!", GetSpeciesDisplayName(node.Species), qty);
            return true;
        }

        public static string GetSpeciesSpriteKey(TreeSpecies sp, string biome)
        {
            switch (sp)
            {
                case TreeSpecies.IpeAmarelo: return "Recursos_Madeira/ipe_amarelo.png";
                case TreeSpecies.IpeRoxo: return "Recursos_Madeira/ipe_roxo.png";
                case TreeSpecies.Mangueira: return "Recursos_Madeira/mangueira.png";
                case TreeSpecies.Jabuticabeira: return "Recursos_Madeira/jabuticabeira.png";
                case TreeSpecies.Coqueiro: return "Recursos_Madeira/coqueiro.png";
                case TreeSpecies.PauBrasil: return "Recursos_Madeira/pau_brasil.png";
                default:
                    return (biome == "Montanha")
                        ? "Bioma_Montanha/pinheiro_montanha.png"
                        : "Recursos_Madeira/arvore_inteira.png";
            }
        }
    }
}
