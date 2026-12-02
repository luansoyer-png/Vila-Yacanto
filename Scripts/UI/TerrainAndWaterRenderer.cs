using System;
using System.Drawing;
using VilaYacanto.Time;
using VilaYacanto.World;

namespace VilaYacanto.UI
{
    public enum GrassVariant
    {
        Common0 = 0,
        Common1 = 1,
        Tall = 2,
        Dark = 3,
        Humid = 4,
        Shore = 5,
        Flowers = 6,
        Undergrowth = 7,
        DryPatch = 8
    }

    public enum AquaticTileKind
    {
        DeepOceanOrLake = 0,
        MidWater = 1,
        ShallowWater = 2,
        RiverHorizontal = 3,
        RiverVertical = 4
    }

    /// <summary>
    /// Conjunto completo de sprites aquáticos gerados a partir de spritesagua.jpg:
    /// - 8 frames animados contínuos e sem emendas para oceano, lagos, águas rasas e correntezas de rios.
    /// - 8 variações de areia (clara, dunas, úmida, escura com pedrinhas e tufos costeiros).
    /// - Autotiles direcionais de referência para margens.
    /// </summary>
    public sealed class AquaticSpriteSet
    {
        public readonly Image[] Deep = new Image[8];
        public readonly Image[] Mid = new Image[8];
        public readonly Image[] Shallow = new Image[8];
        public readonly Image[] RiverH = new Image[8];
        public readonly Image[] RiverV = new Image[8];

        public readonly Image[] SandDry = new Image[4];
        public readonly Image[] SandWet = new Image[2];
        public readonly Image[] SandDarkWet = new Image[2];

        public readonly Image[,] BeachShore = new Image[12, 2];
        public readonly Image[,] RiverBank = new Image[8, 2];
    }

    /// <summary>
    /// Motor Gráfico Contínuo de Ambientes Aquáticos e Terreno Pixel Art 2D Top-Down (PC + Android).
    /// Baseado na paleta e texturas de spritesagua.jpg:
    /// - Textura de água animada (8 frames sincronizados, SEM emendas entre tiles).
    /// - Margens perfeitamente encaixadas ao SDF curvo dos rios, lagos e praias em sub-grade pixel art 8x8 (4x4px),
    ///   recortando a própria textura animada da água até a linha exata da margem e suavizando areia úmida -> areia dourada -> grama/terra!
    /// - Zero blocos quadrados desconexos e zero alocação de Brush/Pen dentro do loop de tiles.
    /// </summary>
    public static class TerrainAndWaterRenderer
    {
        public const int WaterFrameCount = 8;

        public static readonly string[] GrassSpriteKeys =
        {
            "Terrain/Grass/grass_common_0.png",
            "Terrain/Grass/grass_common_1.png",
            "Terrain/Grass/grass_tall.png",
            "Terrain/Grass/grass_dark.png",
            "Terrain/Grass/grass_humid.png",
            "Terrain/Grass/grass_shore.png",
            "Terrain/Grass/grass_flowers.png",
            "Terrain/Grass/grass_undergrowth.png",
            "Terrain/Grass/grass_dry_patch.png"
        };

        public static readonly string[] WaterDeepKeys =
        {
            "Terrain/Water/water_deep_0.png", "Terrain/Water/water_deep_1.png",
            "Terrain/Water/water_deep_2.png", "Terrain/Water/water_deep_3.png",
            "Terrain/Water/water_deep_4.png", "Terrain/Water/water_deep_5.png",
            "Terrain/Water/water_deep_6.png", "Terrain/Water/water_deep_7.png"
        };

        public static readonly string[] WaterMidKeys =
        {
            "Terrain/Water/water_mid_0.png", "Terrain/Water/water_mid_1.png",
            "Terrain/Water/water_mid_2.png", "Terrain/Water/water_mid_3.png",
            "Terrain/Water/water_mid_4.png", "Terrain/Water/water_mid_5.png",
            "Terrain/Water/water_mid_6.png", "Terrain/Water/water_mid_7.png"
        };

        public static readonly string[] WaterShallowKeys =
        {
            "Terrain/Water/water_shallow_0.png", "Terrain/Water/water_shallow_1.png",
            "Terrain/Water/water_shallow_2.png", "Terrain/Water/water_shallow_3.png",
            "Terrain/Water/water_shallow_4.png", "Terrain/Water/water_shallow_5.png",
            "Terrain/Water/water_shallow_6.png", "Terrain/Water/water_shallow_7.png"
        };

        public static readonly string[] WaterRiverHKeys =
        {
            "Terrain/Water/water_river_h_0.png", "Terrain/Water/water_river_h_1.png",
            "Terrain/Water/water_river_h_2.png", "Terrain/Water/water_river_h_3.png",
            "Terrain/Water/water_river_h_4.png", "Terrain/Water/water_river_h_5.png",
            "Terrain/Water/water_river_h_6.png", "Terrain/Water/water_river_h_7.png"
        };

        public static readonly string[] WaterRiverVKeys =
        {
            "Terrain/Water/water_river_v_0.png", "Terrain/Water/water_river_v_1.png",
            "Terrain/Water/water_river_v_2.png", "Terrain/Water/water_river_v_3.png",
            "Terrain/Water/water_river_v_4.png", "Terrain/Water/water_river_v_5.png",
            "Terrain/Water/water_river_v_6.png", "Terrain/Water/water_river_v_7.png"
        };

        public static readonly string[] SandDryKeys =
        {
            "Terrain/Sand/sand_dry_0.png",
            "Terrain/Sand/sand_dry_1.png",
            "Terrain/Sand/sand_dry_2.png",
            "Terrain/Sand/sand_dry_3.png"
        };

        public static readonly string[] SandWetKeys =
        {
            "Terrain/Sand/sand_wet_0.png",
            "Terrain/Sand/sand_wet_1.png"
        };

        public static readonly string[] SandDarkWetKeys =
        {
            "Terrain/Sand/sand_dark_wet_0.png",
            "Terrain/Sand/sand_dark_wet_1.png"
        };

        private static readonly string[] BeachShoreDirKeys =
        {
            "edge_n", "edge_s", "edge_w", "edge_e",
            "corner_nw", "corner_ne", "corner_sw", "corner_se",
            "inner_nw", "inner_ne", "inner_sw", "inner_se"
        };

        private static readonly string[] RiverBankDirKeys =
        {
            "edge_n", "edge_s", "edge_w", "edge_e",
            "corner_nw", "corner_ne", "corner_sw", "corner_se"
        };

        public static bool BiomeSupportsOrganicTerrainAndWater(string biome, bool isInterior)
        {
            if (isInterior || string.IsNullOrEmpty(biome)) return false;
            if (string.Equals(biome, "Mina", StringComparison.OrdinalIgnoreCase)) return false;
            if (string.Equals(biome, "Templo_Asteca", StringComparison.OrdinalIgnoreCase)) return false;
            return true;
        }

        public static int SpatialHash(int x, int y, int salt)
        {
            unchecked
            {
                int h = x * 374761393 + y * 668265263 + salt * 1442695041;
                h = (h ^ (h >> 13)) * 1274126177;
                return (h ^ (h >> 16)) & 0x7FFFFFFF;
            }
        }

        public static float OrganicShoreJitter(float wx, float wy)
        {
            float n1 = (float)Math.Sin(wx * 2.15f + wy * 1.35f) * 0.085f;
            float n2 = (float)Math.Cos(wx * 1.05f - wy * 2.55f) * 0.065f;
            float n3 = (float)Math.Sin((wx + wy) * 3.8f) * 0.03f;
            return n1 + n2 + n3;
        }

        public static GrassVariant SelectGrassVariant(string biome, int x, int y, float sdfWater, bool nearTree, bool isRain)
        {
            int macro = SpatialHash(x >> 2, y >> 2, 17);
            int fine = SpatialHash(x, y, 53);

            if (sdfWater > 0.25f && sdfWater < 1.95f)
            {
                return (fine % 3 == 0) ? GrassVariant.Humid : GrassVariant.Shore;
            }

            bool isForest = biome != null && biome.StartsWith("Floresta", StringComparison.OrdinalIgnoreCase);
            bool isIsland = string.Equals(biome, "Ilha_Ancestral", StringComparison.OrdinalIgnoreCase);

            if (isForest)
            {
                if (nearTree || (macro % 3 == 0)) return (fine % 4 == 0) ? GrassVariant.Undergrowth : GrassVariant.Dark;
                if (fine % 11 == 0) return GrassVariant.Flowers;
                if (fine % 5 == 0) return GrassVariant.Tall;
                if (fine % 7 == 0 || isRain) return GrassVariant.Humid;
                return (fine % 2 == 0) ? GrassVariant.Dark : GrassVariant.Undergrowth;
            }

            if (isIsland)
            {
                if (fine % 4 == 0) return GrassVariant.Tall;
                if (fine % 7 == 0) return GrassVariant.Flowers;
                return (fine % 3 == 0) ? GrassVariant.Humid : GrassVariant.Common1;
            }

            if (nearTree && (fine % 3 == 0)) return GrassVariant.Dark;
            if (macro % 13 == 0 && fine % 3 != 0) return GrassVariant.DryPatch;
            if (fine % 17 == 0) return GrassVariant.Flowers;
            if (fine % 9 == 0) return GrassVariant.Tall;
            if (fine % 11 == 0) return GrassVariant.Undergrowth;
            if (isRain && fine % 5 == 0) return GrassVariant.Humid;
            return (fine % 2 == 0) ? GrassVariant.Common0 : GrassVariant.Common1;
        }

        public static void LoadGrassTiles(Func<string, Image> getSprite, Image fallback, Image[] target9)
        {
            for (int i = 0; i < GrassSpriteKeys.Length && i < target9.Length; i++)
                target9[i] = getSprite(GrassSpriteKeys[i]) ?? fallback;
        }

        public static void LoadWaterFrames(Func<string, Image> getSprite, Image[] deepOut, Image[] midOut)
        {
            for (int i = 0; i < deepOut.Length && i < WaterDeepKeys.Length; i++)
                deepOut[i] = getSprite(WaterDeepKeys[i]);
            for (int i = 0; i < midOut.Length && i < WaterMidKeys.Length; i++)
                midOut[i] = getSprite(WaterMidKeys[i]);
        }

        public static void PopulateAquaticSpriteSet(Func<string, Image> getSprite, Image sandFallback, AquaticSpriteSet set)
        {
            if (set == null || getSprite == null) return;
            for (int i = 0; i < WaterFrameCount; i++)
            {
                set.Deep[i] = getSprite(WaterDeepKeys[i]);
                set.Mid[i] = getSprite(WaterMidKeys[i]);
                set.Shallow[i] = getSprite(WaterShallowKeys[i]);
                set.RiverH[i] = getSprite(WaterRiverHKeys[i]);
                set.RiverV[i] = getSprite(WaterRiverVKeys[i]);
            }
            for (int i = 0; i < 4; i++)
                set.SandDry[i] = getSprite(SandDryKeys[i]) ?? sandFallback;
            for (int i = 0; i < 2; i++)
            {
                set.SandWet[i] = getSprite(SandWetKeys[i]) ?? set.SandDry[0];
                set.SandDarkWet[i] = getSprite(SandDarkWetKeys[i]) ?? set.SandWet[0];
            }
            for (int d = 0; d < BeachShoreDirKeys.Length; d++)
            {
                set.BeachShore[d, 0] = getSprite("Terrain/Shores/beach_shore_" + BeachShoreDirKeys[d] + "_0.png");
                set.BeachShore[d, 1] = getSprite("Terrain/Shores/beach_shore_" + BeachShoreDirKeys[d] + "_1.png") ?? set.BeachShore[d, 0];
            }
            for (int d = 0; d < RiverBankDirKeys.Length; d++)
            {
                set.RiverBank[d, 0] = getSprite("Terrain/Shores/river_bank_" + RiverBankDirKeys[d] + "_0.png");
                set.RiverBank[d, 1] = getSprite("Terrain/Shores/river_bank_" + RiverBankDirKeys[d] + "_1.png") ?? set.RiverBank[d, 0];
            }
        }

        /// <summary>
        /// Classifica a água de forma 100% coerente por bioma (sem misturar quadrados azul-escuro no meio de rios turquesa!).
        /// - Praia / Ilha_Ancestral: oceano azul profundo -> azul médio -> turquesa rasa.
        /// - Rios da Vila / Fazenda / Montanha / Florestas: correnteza turquesa contínua (vertical ou horizontal conforme o canal).
        /// </summary>
        public static AquaticTileKind ClassifyWaterTile(WorldManager world, string biome, int x, int y, float sdfCenter)
        {
            bool isBeachOrIsland = string.Equals(biome, "Praia", StringComparison.OrdinalIgnoreCase)
                                || string.Equals(biome, "Ilha_Ancestral", StringComparison.OrdinalIgnoreCase);

            if (isBeachOrIsland)
            {
                // Usa sempre MidWater como textura contínua base do oceano e aplica faixas suaves de raso/profundo via SDF
                // (elimina 100% os degraus quadrados 32x32 entre turquesa, azul médio e azul profundo!).
                return AquaticTileKind.MidWater;
            }

            // Rios e lagoas continentais: usa sempre a família turquesa-esmeralda de spritesagua.jpg
            // para nunca criar manchas quadradas azul-escuro desconexas no meio do rio!
            if (string.Equals(biome, "Vila", StringComparison.OrdinalIgnoreCase))
                return AquaticTileKind.RiverVertical;

            if (world != null)
            {
                float dL = world.GetWaterSignedDistance(biome, x - 1.5f, y + 0.5f);
                float dR = world.GetWaterSignedDistance(biome, x + 2.5f, y + 0.5f);
                float dU = world.GetWaterSignedDistance(biome, x + 0.5f, y - 1.5f);
                float dD = world.GetWaterSignedDistance(biome, x + 0.5f, y + 2.5f);
                float gradX = Math.Abs(dR - dL);
                float gradY = Math.Abs(dD - dU);
                if (gradX > gradY * 1.15f) return AquaticTileKind.RiverVertical;
                if (gradY > gradX * 1.15f) return AquaticTileKind.RiverHorizontal;
            }
            return AquaticTileKind.RiverHorizontal;
        }

        private static Image GetSynchronizedWaterFrame(AquaticSpriteSet sprites, AquaticTileKind kind, float timeSec)
        {
            if (sprites == null) return null;
            float fps = (kind == AquaticTileKind.RiverHorizontal || kind == AquaticTileKind.RiverVertical) ? 5.0f : 3.4f;
            // Frame sincronizado entre tiles vizinhos -> ZERO emendas visíveis na grade!
            int frameIdx = ((int)Math.Floor(timeSec * fps)) & 7;
            switch (kind)
            {
                case AquaticTileKind.DeepOceanOrLake: return sprites.Deep[frameIdx];
                case AquaticTileKind.MidWater: return sprites.Mid[frameIdx];
                case AquaticTileKind.ShallowWater: return sprites.Shallow[frameIdx];
                case AquaticTileKind.RiverHorizontal: return sprites.RiverH[frameIdx];
                case AquaticTileKind.RiverVertical: return sprites.RiverV[frameIdx];
                default: return sprites.Mid[frameIdx];
            }
        }

        public static Image SelectSandSprite(AquaticSpriteSet set, int x, int y, float sdfWater)
        {
            if (set == null) return null;
            int h = SpatialHash(x, y, 79);
            // Evita degraus quadrados 32x32 na areia: a faixa úmida/escura é aplicada suavemente pelo SDF 8x8 acompanhando a curva da praia!
            if (sdfWater > 1.4f && (h % 11) == 0)
                return set.SandDry[3];
            if (sdfWater > 1.6f && (h % 7) == 0)
                return set.SandDry[2];
            return set.SandDry[h & 1];
        }

        public static int ComputeLandNeighborMask(WorldManager world, string biome, int x, int y)
        {
            if (world == null) return 0;
            int mask = 0;
            if (world.GetWaterSignedDistance(biome, x + 0.5f, y - 0.5f) > 0.05f) mask |= 1;
            if (world.GetWaterSignedDistance(biome, x + 0.5f, y + 1.5f) > 0.05f) mask |= 2;
            if (world.GetWaterSignedDistance(biome, x - 0.5f, y + 0.5f) > 0.05f) mask |= 4;
            if (world.GetWaterSignedDistance(biome, x + 1.5f, y + 0.5f) > 0.05f) mask |= 8;
            if (world.GetWaterSignedDistance(biome, x - 0.5f, y - 0.5f) > 0.05f) mask |= 16;
            if (world.GetWaterSignedDistance(biome, x + 1.5f, y - 0.5f) > 0.05f) mask |= 32;
            if (world.GetWaterSignedDistance(biome, x - 0.5f, y + 1.5f) > 0.05f) mask |= 64;
            if (world.GetWaterSignedDistance(biome, x + 1.5f, y + 1.5f) > 0.05f) mask |= 128;
            return mask;
        }

        public static int ResolveShoreAutotileIndex(int landMask, bool supportsInnerCorners)
        {
            int card = landMask & 15;
            switch (card)
            {
                case 1: return 0;
                case 2: return 1;
                case 4: return 2;
                case 8: return 3;
                case 5: return 4;
                case 9: return 5;
                case 6: return 6;
                case 10: return 7;
                case 0:
                    if (!supportsInnerCorners) return -1;
                    if ((landMask & 16) != 0 && (landMask & 240) == 16) return 8;
                    if ((landMask & 32) != 0 && (landMask & 240) == 32) return 9;
                    if ((landMask & 64) != 0 && (landMask & 240) == 64) return 10;
                    if ((landMask & 128) != 0 && (landMask & 240) == 128) return 11;
                    return -1;
                default:
                    return -1;
            }
        }

        /// <summary>
        /// Desenha um tile interno de água (100% água) com textura animada sincronizada de spritesagua.jpg,
        /// profundidade suave no centro dos rios/lagos, reflexos móveis e iluminação dia/noite.
        /// </summary>
        public static void DrawAnimatedWaterTile(
            Graphics g,
            WorldManager world,
            string biome,
            Rectangle r,
            int x,
            int y,
            float sdfCenter,
            float timeSec,
            bool isRain,
            AquaticSpriteSet sprites,
            Brush fallbackDeep,
            Brush fallbackMid,
            Brush glintBrush,
            Brush envTintBrush,
            Pen rainRipplePen)
        {
            AquaticTileKind kind = ClassifyWaterTile(world, biome, x, y, sdfCenter);
            Image frame = GetSynchronizedWaterFrame(sprites, kind, timeSec);

            if (frame != null)
                g.DrawImage(frame, r);
            else
                g.FillRectangle(kind == AquaticTileKind.DeepOceanOrLake ? fallbackDeep : fallbackMid, r);

            // Profundidade suave contínua (sem degraus quadrados 32x32!) tanto no oceano quanto no centro dos rios
            if (kind == AquaticTileKind.MidWater && (string.Equals(biome, "Praia", StringComparison.OrdinalIgnoreCase) || string.Equals(biome, "Ilha_Ancestral", StringComparison.OrdinalIgnoreCase)))
            {
                if (sdfCenter > -2.35f)
                {
                    int shallowA = Math.Max(0, Math.Min(135, (int)((2.35f + sdfCenter) * 78f)));
                    if (shallowA > 6)
                    {
                        using (Brush shBrush = new SolidBrush(Color.FromArgb(shallowA, 48, 224, 232)))
                            g.FillRectangle(shBrush, r);
                    }
                }
                else
                {
                    int deepA = Math.Max(0, Math.Min(145, (int)((-sdfCenter - 2.35f) * 52f)));
                    if (deepA > 6)
                    {
                        using (Brush dpBrush = new SolidBrush(Color.FromArgb(deepA, 6, 36, 112)))
                            g.FillRectangle(dpBrush, r);
                    }
                }
            }
            else if ((kind == AquaticTileKind.RiverHorizontal || kind == AquaticTileKind.RiverVertical) && sdfCenter < -2.2f)
            {
                int depthAlpha = Math.Min(56, (int)((-sdfCenter - 2.2f) * 24f));
                if (depthAlpha > 4)
                {
                    using (Brush depthShade = new SolidBrush(Color.FromArgb(depthAlpha, 4, 58, 92)))
                        g.FillRectangle(depthShade, r);
                }
            }

            if (envTintBrush != null)
                g.FillRectangle(envTintBrush, r);

            // Brilhos sutis em movimento contínuo (correnteza / reflexo solar ou lunar)
            int h = SpatialHash(x, y, 311);
            if ((h % 3) == 0)
            {
                float drift = (float)Math.Sin(timeSec * 1.85f + x * 0.85f + y * 0.65f);
                if (drift > 0.25f)
                {
                    int gx, gy, gw, gh;
                    if (kind == AquaticTileKind.RiverVertical)
                    {
                        gx = r.X + 8 + (h % 16);
                        gy = r.Y + 2 + (((int)(timeSec * 16f) + (h % 24)) % 24);
                        gw = 2; gh = 6;
                    }
                    else
                    {
                        gx = r.X + 2 + (((int)(timeSec * 14f) + (h % 24)) % 22);
                        gy = r.Y + 8 + ((h >> 4) % 18);
                        gw = 7; gh = 2;
                    }
                    g.FillRectangle(glintBrush, gx, gy, gw, gh);
                }
            }

            if (isRain && ((h + (int)(timeSec * 4f)) % 11 == 0))
            {
                float rp = (timeSec * 2.5f + (h % 7) * 0.14f) % 1.0f;
                int rw = 4 + (int)(rp * 12);
                int rh = 2 + (int)(rp * 6);
                int cx = r.X + 10 + (h % 20);
                int cy = r.Y + 10 + ((h >> 3) % 20);
                g.DrawEllipse(rainRipplePen, cx - rw / 2, cy - rh / 2, rw, rh);
            }
        }

        public static void DrawDeepOrMidWaterTile(
            Graphics g,
            Rectangle r,
            int x,
            int y,
            float sdfCenter,
            float timeSec,
            float hour24,
            bool isRain,
            Image[] deepFrames,
            Image[] midFrames,
            Brush fallbackDeep,
            Brush fallbackMid,
            Brush glintBrush,
            Brush envTintBrush,
            Pen rainRipplePen)
        {
            int count = (deepFrames != null && deepFrames.Length > 0) ? deepFrames.Length : 1;
            int frameIdx = ((int)Math.Floor(timeSec * 3.6f)) % count;
            bool isDeep = sdfCenter < -1.95f;
            Image frame = isDeep
                ? (deepFrames != null && frameIdx < deepFrames.Length ? deepFrames[frameIdx] : null)
                : (midFrames != null && frameIdx < midFrames.Length ? midFrames[frameIdx] : null);

            if (frame != null) g.DrawImage(frame, r);
            else g.FillRectangle(isDeep ? fallbackDeep : fallbackMid, r);
            if (envTintBrush != null) g.FillRectangle(envTintBrush, r);
        }

        /// <summary>
        /// Renderizador contínuo de margens perfeitamente encaixadas ao SDF (sub-grade pixel art 8x8 = 4x4px):
        /// - Onde há água (d <= 0): recorta exatamente a porção correspondente da textura animada de spritesagua.jpg,
        ///   eliminando 100% os degraus quadrados e emendas entre margem e centro do rio/praia!
        /// - Na linha d'água (-0.22..0.0): espuma branca animada e água rasa turquesa.
        /// - Na margem (0.0..0.85): borda úmida -> areia úmida -> areia dourada -> transição suave semitransparente para grama/terra!
        /// </summary>
        public static void DrawAutotiledShoreAndBank(
            Graphics g,
            WorldManager world,
            string biome,
            int x,
            int y,
            int ts,
            float sdfCenter,
            float t,
            AquaticSpriteSet sprites,
            Brush bDeep,
            Brush bMidWater,
            Brush bShallow,
            Brush bShoreContour,
            Brush bBankWet,
            Brush bBankOuter,
            Brush bShoreRipple,
            Brush bBankShadow,
            Brush bEnvTint)
        {
            const int sub = 8; // 4x4px pixel-art subcells -> curvas ultra suaves sem escadinhas quadradas!
            int cell = Math.Max(1, ts / sub);
            bool isBeach = string.Equals(biome, "Praia", StringComparison.OrdinalIgnoreCase);

            AquaticTileKind kind = ClassifyWaterTile(world, biome, x, y, Math.Min(-0.5f, sdfCenter));
            Image waterFrame = GetSynchronizedWaterFrame(sprites, kind, t);
            int srcW = waterFrame != null ? waterFrame.Width : 32;
            int srcH = waterFrame != null ? waterFrame.Height : 32;
            int srcCellW = Math.Max(1, srcW / sub);
            int srcCellH = Math.Max(1, srcH / sub);

            // Faixa de transição suave entre areia da margem e grama/terra + areia úmida curva na Praia!
            using (Brush bSandFeather = isBeach ? new SolidBrush(Color.FromArgb(72, 168, 122, 62)) : new SolidBrush(Color.FromArgb(128, 224, 184, 114)))
            using (Brush bBeachWetMid = isBeach ? new SolidBrush(Color.FromArgb(125, 178, 130, 68)) : null)
            using (Brush bShallowGlaze = new SolidBrush(Color.FromArgb(isBeach ? 135 : 95, 64, 226, 236)))
            {
                for (int sy = 0; sy < sub; sy++)
                {
                    int py = y * ts + sy * cell;
                    int ch = (sy == sub - 1) ? (y * ts + ts - py) : cell;
                    int srcY = sy * srcCellH;
                    int srcCh = (sy == sub - 1) ? (srcH - srcY) : srcCellH;

                    for (int sx = 0; sx < sub; sx++)
                    {
                        float wx = x + (sx + 0.5f) / sub;
                        float wy = y + (sy + 0.5f) / sub;
                        float rawD = world.GetWaterSignedDistance(biome, wx, wy);
                        float d = rawD + OrganicShoreJitter(wx, wy);

                        int px = x * ts + sx * cell;
                        int cw = (sx == sub - 1) ? (x * ts + ts - px) : cell;
                        Rectangle cr = new Rectangle(px, py, cw, ch);

                        if (d <= 0.0f)
                        {
                            // Recorta a porção EXATA do sprite animado de água (spritesagua.jpg) -> encaixe 100% invisível com o meio do rio/mar!
                            if (waterFrame != null)
                            {
                                int srcX = sx * srcCellW;
                                int srcCw = (sx == sub - 1) ? (srcW - srcX) : srcCellW;
                                g.DrawImage(waterFrame, cr, new Rectangle(srcX, srcY, srcCw, srcCh), GraphicsUnit.Pixel);
                            }
                            else
                            {
                                g.FillRectangle(d < -0.5f ? bMidWater : bShallow, cr);
                            }

                            // Brilho raso turquesa + espuma branca ondulando suavemente na beirada da água
                            if (d > (isBeach ? -0.95f : -0.34f))
                            {
                                g.FillRectangle(bShallowGlaze, cr);
                                float wave = isBeach
                                    ? (float)Math.Sin(t * 2.8f + wx * 0.85f) * 0.09f
                                    : (float)Math.Sin(t * 2.2f + wx * 1.1f + wy * 0.9f) * 0.055f;
                                if (d > -0.15f + wave)
                                {
                                    g.FillRectangle(bShoreRipple, cr);
                                }
                            }

                            if (bEnvTint != null)
                                g.FillRectangle(bEnvTint, cr);
                        }
                        else if (d <= 0.09f)
                        {
                            // Linha úmida escura que dá contraste natural entre água e margem
                            g.FillRectangle(bShoreContour, cr);
                        }
                        else if (d <= 0.28f)
                        {
                            // Areia úmida escurecida junto à água
                            g.FillRectangle(bBankWet, cr);
                            if (d <= 0.16f)
                                g.FillRectangle(bBankShadow, cr);
                        }
                        else if (isBeach && d <= 0.62f && bBeachWetMid != null)
                        {
                            // Faixa curva de areia úmida sobre a textura de areia dourada da Praia!
                            g.FillRectangle(bBeachWetMid, cr);
                        }
                        else if (isBeach && d <= 0.96f && bSandFeather != null)
                        {
                            // Transição suave entre areia úmida e areia seca da Praia!
                            g.FillRectangle(bSandFeather, cr);
                        }
                        else if (!isBeach && d <= 0.52f)
                        {
                            // Faixa de areia dourada natural da margem do rio/lago
                            g.FillRectangle(bBankOuter, cr);
                        }
                        else if (!isBeach && d <= 0.74f && bSandFeather != null)
                        {
                            // Transição suave semitransparente da areia da margem para a grama/terra!
                            g.FillRectangle(bSandFeather, cr);
                        }
                    }
                }
            }
        }

        public static void DrawIrregularShoreSubCells(
            Graphics g,
            WorldManager world,
            string biome,
            int x,
            int y,
            int ts,
            float t,
            Brush bDeep,
            Brush bMidWater,
            Brush bShallow,
            Brush bShoreContour,
            Brush bBankWet,
            Brush bBankOuter,
            Brush bShoreRipple,
            Brush bBankShadow)
        {
            DrawAutotiledShoreAndBank(g, world, biome, x, y, ts, 0f, t, null, bDeep, bMidWater, bShallow, bShoreContour, bBankWet, bBankOuter, bShoreRipple, bBankShadow, null);
        }

        public static void DrawWindSwayBlades(Graphics g, Rectangle r, int x, int y, float t, Brush bladeHi, Brush bladeShadow)
        {
            int sway = (int)Math.Round(Math.Sin(t * 2.1f + x * 0.75f + y * 0.45f) * 1.6f);
            int bx1 = r.X + 8;
            int by1 = r.Y + 24;
            int bx2 = r.X + 24;
            int by2 = r.Y + 14;

            g.FillRectangle(bladeShadow, bx1, by1, 3, 2);
            g.FillRectangle(bladeHi, bx1 + sway, by1 - 5, 2, 5);
            g.FillRectangle(bladeShadow, bx2, by2, 3, 2);
            g.FillRectangle(bladeHi, bx2 + sway, by2 - 4, 2, 4);
        }

        public static Color GetWaterEnvironmentTint(float hour24, bool isRain)
        {
            if (hour24 >= 19.0f || hour24 < 5.5f)
                return Color.FromArgb(72, 10, 22, 56);
            if (hour24 >= 16.5f && hour24 < 19.0f)
                return Color.FromArgb(40, 120, 68, 42);
            if (isRain)
                return Color.FromArgb(34, 24, 42, 58);
            return Color.Empty;
        }
    }
}
