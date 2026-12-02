using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;

namespace VilaYacanto.Player
{
    public enum CharacterGender
    {
        Masculino = 0,
        Feminino = 1
    }

    public enum TopClothingStyle
    {
        CamisetaSimples = 0,
        CamisaMangaLonga = 1,
        CamisaMangaCurta = 2,
        Regata = 3,
        Blusa = 4,
        CamisaXadrez = 5,
        CamisaTrabalho = 6,
        JaquetaLeve = 7
    }

    public enum BottomClothingStyle
    {
        CalcaComprida = 0,
        CalcaCurta = 1,
        Bermuda = 2,
        Saia = 3,
        CalcaTrabalho = 4
    }

    public enum FootwearStyle
    {
        Botas = 0,
        Sapatos = 1,
        Sandalias = 2,
        CalcadoTrabalho = 3
    }

    public enum PortraitExpression
    {
        Normal = 0,
        Feliz = 1,
        Triste = 2,
        Surpreso = 3,
        Irritado = 4,
        Preocupado = 5
    }

    [Serializable]
    public class CharacterAppearance
    {
        public CharacterGender Gender { get; set; }
        public int BodyModelIndex { get; set; }      // 0 = Padrão, 1 = Delicado
        public int SkinToneIndex { get; set; }       // 0..7 (8 tons de pele naturais)
        public int HairStyleIndex { get; set; }      // 0..17 (18 estilos baseados em cabelos_f + masculinos/unissex)
        public int HairColorIndex { get; set; }      // 0..9 (10 cores)
        public int OutfitPresetIndex { get; set; }   // 0..5 (6 presets de Lanita Run ou personalizado)
        public TopClothingStyle TopStyle { get; set; }
        public int TopColorIndex { get; set; }       // 0..9
        public BottomClothingStyle BottomStyle { get; set; }
        public int BottomColorIndex { get; set; }    // 0..9
        public FootwearStyle FootwearStyle { get; set; }
        public int AccessoryIndex { get; set; }      // 0..6
        public bool HasBeard { get; set; }
        public bool UseCustomAppearance { get; set; }
        public string SpriteSetId { get; set; }

        public static readonly string[] BodyModelNames = { "Padrão (Corpo A)", "Delicado (Corpo B)" };

        // 8 Natural Skin Tone Palettes (mid tone for UI swatch; full 5-shade ramp in SkinRamps)
        public static readonly Color[] SkinTones =
        {
            Color.FromArgb(242, 206, 186), // 0 Muito Claro
            Color.FromArgb(238, 194, 160), // 1 Claro (boneco_base)
            Color.FromArgb(226, 178, 138), // 2 Bege
            Color.FromArgb(208, 154, 112), // 3 Moreno Claro
            Color.FromArgb(182, 128, 88),  // 4 Moreno
            Color.FromArgb(162, 108, 68),  // 5 Bronzeado
            Color.FromArgb(136, 84, 56),   // 6 Pardo Escuro
            Color.FromArgb(104, 62, 44)    // 7 Retinto
        };
        public static readonly string[] SkinToneNames =
        {
            "Muito Claro", "Claro", "Bege", "Moreno Claro",
            "Moreno", "Bronzeado", "Pardo Escuro", "Retinto"
        };

        public static readonly string[] HairStyleIds =
        {
            "00_bob_liso", "01_franja_lateral", "02_coques_duplos", "03_meio_preso",
            "04_rabo_lateral", "05_rabo_baixo", "06_tranca_grossa", "07_ondulado_rabo",
            "08_chiquinhas", "09_cachos_longos", "10_medio_ondulado", "11_longo_liso",
            "12_curto_classico", "13_repartido", "14_espetado", "15_cacheado",
            "16_topete", "17_raspado"
        };

        public static readonly string[] HairStyleNames =
        {
            "Bob Liso", "Franja Lateral", "Coques Duplos", "Meio Preso",
            "Rabo Lateral", "Rabo Baixo", "Trança Grossa", "Ondulado Preso",
            "Chiquinhas", "Cachos Longos", "Médio Ondulado", "Longo Liso",
            "Curto Clássico", "Repartido", "Espetado", "Cacheado",
            "Topete Rural", "Raspado"
        };

        public static readonly Color[] HairColors =
        {
            Color.FromArgb(56, 52, 64),    // 0 Preto
            Color.FromArgb(94, 58, 36),    // 1 Castanho Escuro
            Color.FromArgb(138, 88, 52),   // 2 Castanho Claro
            Color.FromArgb(212, 168, 68),  // 3 Loiro
            Color.FromArgb(174, 130, 58),  // 4 Loiro Escuro
            Color.FromArgb(192, 78, 38),   // 5 Ruivo
            Color.FromArgb(164, 68, 42),   // 6 Acobreado
            Color.FromArgb(136, 140, 148), // 7 Grisalho
            Color.FromArgb(204, 210, 220), // 8 Branco
            Color.FromArgb(148, 60, 196)   // 9 Roxo Lanita
        };
        public static readonly string[] HairColorNames =
        {
            "Preto", "Castanho Escuro", "Castanho Claro", "Loiro", "Loiro Escuro",
            "Ruivo", "Acobreado", "Grisalho", "Branco", "Roxo Lanita"
        };

        public static readonly string[] TopStyleNames =
        {
            "Camiseta Simples", "Camisa Manga Longa", "Camisa Manga Curta", "Regata",
            "Blusa", "Camisa Xadrez", "Camisa de Trabalho", "Jaqueta Leve"
        };

        public static readonly string[] BottomStyleNames =
        {
            "Calça Comprida", "Calça Curta", "Bermuda", "Saia", "Calça de Trabalho"
        };

        public static readonly string[] FootwearStyleNames =
        {
            "Botas", "Sapatos", "Sandálias", "Calçado de Trabalho"
        };

        public static readonly Color[] ClothingColors =
        {
            Color.FromArgb(222, 224, 230), // 0 Branco
            Color.FromArgb(66, 114, 186),  // 1 Azul
            Color.FromArgb(186, 52, 48),   // 2 Vermelho
            Color.FromArgb(66, 144, 72),   // 3 Verde
            Color.FromArgb(132, 84, 50),   // 4 Marrom
            Color.FromArgb(60, 64, 78),    // 5 Escuro
            Color.FromArgb(228, 182, 52),  // 6 Amarelo
            Color.FromArgb(196, 170, 126), // 7 Bege
            Color.FromArgb(226, 118, 38),  // 8 Laranja
            Color.FromArgb(138, 48, 64)    // 9 Vinho
        };
        public static readonly string[] ClothingColorNames =
        {
            "Branco", "Azul", "Vermelho", "Verde", "Marrom",
            "Escuro", "Amarelo", "Bege", "Laranja", "Vinho"
        };

        public static readonly string[] AccessoryNames =
        {
            "Nenhum", "Chapéu de Palha", "Boné", "Lenço", "Cinto", "Mochila Rural", "Óculos"
        };

        public static readonly string[] ExpressionNames =
        {
            "Normal", "Feliz", "Triste", "Surpreso", "Irritado", "Preocupado"
        };

        public static CharacterAppearance CreateDefault()
        {
            CharacterAppearance a = new CharacterAppearance();
            a.ApplyLanitaRunPreset(0);
            return a;
        }

        public void ApplyLanitaRunPreset(int index)
        {
            OutfitPresetIndex = ((index % 6) + 6) % 6;
            UseCustomAppearance = true;
            HasBeard = false;
            switch (OutfitPresetIndex)
            {
                case 0: // Lanita
                    Gender = CharacterGender.Feminino; BodyModelIndex = 1;
                    SkinToneIndex = 3; HairStyleIndex = 6; HairColorIndex = 9;
                    TopStyle = TopClothingStyle.JaquetaLeve; TopColorIndex = 2;
                    BottomStyle = BottomClothingStyle.CalcaComprida; BottomColorIndex = 5;
                    FootwearStyle = FootwearStyle.Botas; AccessoryIndex = 0;
                    break;
                case 1: // Elisa
                    Gender = CharacterGender.Feminino; BodyModelIndex = 1;
                    SkinToneIndex = 4; HairStyleIndex = 15; HairColorIndex = 1;
                    TopStyle = TopClothingStyle.JaquetaLeve; TopColorIndex = 1;
                    BottomStyle = BottomClothingStyle.CalcaComprida; BottomColorIndex = 5;
                    FootwearStyle = FootwearStyle.Botas; AccessoryIndex = 6;
                    break;
                case 2: // Luan
                    Gender = CharacterGender.Masculino; BodyModelIndex = 0;
                    SkinToneIndex = 3; HairStyleIndex = 12; HairColorIndex = 1;
                    TopStyle = TopClothingStyle.CamisetaSimples; TopColorIndex = 8;
                    BottomStyle = BottomClothingStyle.CalcaComprida; BottomColorIndex = 5;
                    FootwearStyle = FootwearStyle.CalcadoTrabalho; AccessoryIndex = 0;
                    break;
                case 3: // Danilo
                    Gender = CharacterGender.Masculino; BodyModelIndex = 0;
                    SkinToneIndex = 1; HairStyleIndex = 13; HairColorIndex = 1;
                    TopStyle = TopClothingStyle.CamisaXadrez; TopColorIndex = 2;
                    BottomStyle = BottomClothingStyle.CalcaComprida; BottomColorIndex = 1;
                    FootwearStyle = FootwearStyle.Botas; AccessoryIndex = 6; HasBeard = true;
                    break;
                case 4: // Wagner
                    Gender = CharacterGender.Masculino; BodyModelIndex = 0;
                    SkinToneIndex = 2; HairStyleIndex = 16; HairColorIndex = 7;
                    TopStyle = TopClothingStyle.CamisaMangaLonga; TopColorIndex = 9;
                    BottomStyle = BottomClothingStyle.CalcaComprida; BottomColorIndex = 4;
                    FootwearStyle = FootwearStyle.Botas; AccessoryIndex = 0; HasBeard = true;
                    break;
                case 5: // Ytalo
                    Gender = CharacterGender.Masculino; BodyModelIndex = 0;
                    SkinToneIndex = 5; HairStyleIndex = 17; HairColorIndex = 0;
                    TopStyle = TopClothingStyle.CamisetaSimples; TopColorIndex = 5;
                    BottomStyle = BottomClothingStyle.CalcaComprida; BottomColorIndex = 1;
                    FootwearStyle = FootwearStyle.Sapatos; AccessoryIndex = 0;
                    break;
            }
            BuildSpriteSetId();
        }

        public CharacterAppearance Clone()
        {
            return new CharacterAppearance
            {
                Gender = Gender,
                BodyModelIndex = BodyModelIndex,
                SkinToneIndex = SkinToneIndex,
                HairStyleIndex = HairStyleIndex,
                HairColorIndex = HairColorIndex,
                OutfitPresetIndex = OutfitPresetIndex,
                TopStyle = TopStyle,
                TopColorIndex = TopColorIndex,
                BottomStyle = BottomStyle,
                BottomColorIndex = BottomColorIndex,
                FootwearStyle = FootwearStyle,
                AccessoryIndex = AccessoryIndex,
                HasBeard = HasBeard,
                UseCustomAppearance = UseCustomAppearance,
                SpriteSetId = BuildSpriteSetId()
            };
        }

        public string BuildSpriteSetId()
        {
            SpriteSetId = string.Format("B{0}_S{1}_HS{2}_HC{3}_TS{4}_TC{5}_BS{6}_BC{7}_FW{8}_A{9}_BD{10}",
                BodyModelIndex, SkinToneIndex, HairStyleIndex, HairColorIndex,
                (int)TopStyle, TopColorIndex, (int)BottomStyle, BottomColorIndex,
                (int)FootwearStyle, AccessoryIndex, HasBeard ? 1 : 0);
            return SpriteSetId;
        }
    }

    /// <summary>
    /// Modular 16-bit Pixel-Art Character Sprite & Portrait Compositor built directly on
    /// boneco_base (4 directions x 4 walk frames + actions), cabelos_f (18 hairstyles),
    /// roupas (8 tops, 5 bottoms, 4 footwear, 7 accessories), and personagem_caixa (64x64 portraits).
    /// </summary>
    public class CharacterSpriteCache
    {
        private string _cachedId = null;
        private readonly Dictionary<string, Bitmap> _frames = new Dictionary<string, Bitmap>();
        private readonly Dictionary<PortraitExpression, Bitmap> _portraits = new Dictionary<PortraitExpression, Bitmap>();
        private readonly Dictionary<string, Bitmap> _diskAssetCache = new Dictionary<string, Bitmap>();
        private string _spritesRoot;

        public CharacterSpriteCache(string spritesRoot = null)
        {
            _spritesRoot = spritesRoot;
        }

        public void SetSpritesRoot(string spritesRoot)
        {
            _spritesRoot = spritesRoot;
        }

        private string ResolveSpritesRoot()
        {
            if (!string.IsNullOrEmpty(_spritesRoot) && Directory.Exists(_spritesRoot))
                return _spritesRoot;
            string p1 = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", "Sprites");
            if (Directory.Exists(p1)) return p1;
            string p2 = @"c:\Users\luanm\OneDrive\Área de Trabalho\Programação\Vila Yacanto\Assets\Sprites";
            if (Directory.Exists(p2)) return p2;
            return p1;
        }

        private Bitmap LoadDiskSprite(string relPath)
        {
            Bitmap cached;
            if (_diskAssetCache.TryGetValue(relPath, out cached))
                return cached;

            string full = Path.Combine(ResolveSpritesRoot(), relPath.Replace('/', Path.DirectorySeparatorChar));
            if (File.Exists(full))
            {
                try
                {
                    using (Image img = Image.FromFile(full))
                    {
                        Bitmap copy = new Bitmap(img.Width, img.Height, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
                        using (Graphics g = Graphics.FromImage(copy))
                        {
                            g.InterpolationMode = InterpolationMode.NearestNeighbor;
                            g.DrawImage(img, 0, 0, img.Width, img.Height);
                        }
                        _diskAssetCache[relPath] = copy;
                        return copy;
                    }
                }
                catch { }
            }
            _diskAssetCache[relPath] = null;
            return null;
        }

        public void EnsureBuilt(CharacterAppearance app)
        {
            if (app == null) app = CharacterAppearance.CreateDefault();
            string id = app.BuildSpriteSetId();
            if (_cachedId == id && _frames.Count > 0) return;

            foreach (var kv in _frames) kv.Value.Dispose();
            _frames.Clear();
            foreach (var kv in _portraits) kv.Value.Dispose();
            _portraits.Clear();
            _cachedId = id;

            for (int dir = 0; dir < 4; dir++)
            {
                for (int step = 0; step < 3; step++) // 0=idle, 1=step_l, 2=step_r
                {
                    _frames[dir + "_" + step] = ComposeModularFrame(app, (FacingDirection)dir, step, AnimationState.Idle);
                }
            }
            // Pre-build action frames for ALL 4 DIRECTIONS (down, up, left, right) so using tools, fishing,
            // harvesting, or interacting NEVER snaps the character back to Down and preserves exact hair alignment!
            AnimationState[] actions =
            {
                AnimationState.UseHoe, AnimationState.UseWateringCan, AnimationState.UseAxe,
                AnimationState.UsePickaxe, AnimationState.Fishing, AnimationState.Harvest, AnimationState.Interact
            };
            for (int dir = 0; dir < 4; dir++)
            {
                foreach (AnimationState act in actions)
                {
                    _frames["act_" + dir + "_" + (int)act] = ComposeModularFrame(app, (FacingDirection)dir, 0, act);
                }
            }
        }

        public Bitmap GetFrame(CharacterAppearance app, FacingDirection dir, bool isWalking, int walkStep,
            AnimationState actionState = AnimationState.Idle, bool isActionActive = false)
        {
            EnsureBuilt(app);
            if (isActionActive && actionState != AnimationState.Idle && actionState != AnimationState.Walk)
            {
                Bitmap actBmp;
                if (_frames.TryGetValue("act_" + ((int)dir) + "_" + (int)actionState, out actBmp))
                    return actBmp;
            }
            int step = 0;
            if (isWalking)
            {
                int m = ((walkStep % 4) + 4) % 4;
                step = (m == 1) ? 1 : ((m == 3) ? 2 : 0);
            }
            Bitmap bmp;
            return _frames.TryGetValue(((int)dir) + "_" + step, out bmp) ? bmp : null;
        }

        public Bitmap GetPortrait(CharacterAppearance app, PortraitExpression expression = PortraitExpression.Normal)
        {
            EnsureBuilt(app);
            Bitmap bmp;
            if (!_portraits.TryGetValue(expression, out bmp))
            {
                bmp = BuildPortrait64(app, expression);
                _portraits[expression] = bmp;
            }
            return bmp;
        }

        private static readonly Color[,] SkinRamps =
        {
            { Color.FromArgb(58,30,24), Color.FromArgb(186,134,114), Color.FromArgb(218,170,148), Color.FromArgb(242,206,186), Color.FromArgb(254,232,218) },
            { Color.FromArgb(56,28,20), Color.FromArgb(176,118,88),  Color.FromArgb(210,154,120), Color.FromArgb(238,194,160), Color.FromArgb(252,222,194) },
            { Color.FromArgb(54,26,18), Color.FromArgb(162,106,74),  Color.FromArgb(198,142,104), Color.FromArgb(226,178,138), Color.FromArgb(244,206,168) },
            { Color.FromArgb(50,24,16), Color.FromArgb(144,90,58),   Color.FromArgb(178,120,82),  Color.FromArgb(208,154,112), Color.FromArgb(228,182,140) },
            { Color.FromArgb(44,20,14), Color.FromArgb(120,72,44),   Color.FromArgb(152,98,64),   Color.FromArgb(182,128,88),  Color.FromArgb(204,154,114) },
            { Color.FromArgb(40,18,12), Color.FromArgb(102,58,34),   Color.FromArgb(132,80,48),   Color.FromArgb(162,108,68),  Color.FromArgb(186,134,92)  },
            { Color.FromArgb(34,16,12), Color.FromArgb(82,44,28),    Color.FromArgb(108,62,40),   Color.FromArgb(136,84,56),   Color.FromArgb(160,108,76)  },
            { Color.FromArgb(26,12,10), Color.FromArgb(58,30,20),    Color.FromArgb(80,44,30),    Color.FromArgb(104,62,44),   Color.FromArgb(128,82,60)   }
        };

        private static readonly Color[,] HairRamps =
        {
            { Color.FromArgb(18,14,20), Color.FromArgb(34,30,40),   Color.FromArgb(56,52,64),   Color.FromArgb(88,84,98)   },
            { Color.FromArgb(34,18,12), Color.FromArgb(62,36,22),   Color.FromArgb(94,58,36),   Color.FromArgb(132,86,56)  },
            { Color.FromArgb(48,26,16), Color.FromArgb(96,58,34),   Color.FromArgb(138,88,52),  Color.FromArgb(178,124,78) },
            { Color.FromArgb(72,48,18), Color.FromArgb(156,114,42), Color.FromArgb(212,168,68), Color.FromArgb(246,218,116)},
            { Color.FromArgb(62,40,18), Color.FromArgb(126,88,36),  Color.FromArgb(174,130,58), Color.FromArgb(214,174,94) },
            { Color.FromArgb(62,20,14), Color.FromArgb(138,48,24),  Color.FromArgb(192,78,38),  Color.FromArgb(234,124,66) },
            { Color.FromArgb(56,22,16), Color.FromArgb(118,44,28),  Color.FromArgb(164,68,42),  Color.FromArgb(204,104,68) },
            { Color.FromArgb(38,40,46), Color.FromArgb(86,90,98),   Color.FromArgb(136,140,148),Color.FromArgb(186,190,198)},
            { Color.FromArgb(62,66,76), Color.FromArgb(146,152,164),Color.FromArgb(204,210,220),Color.FromArgb(242,246,252)},
            { Color.FromArgb(44,14,64), Color.FromArgb(102,34,142), Color.FromArgb(148,60,196), Color.FromArgb(196,108,238)}
        };

        private static readonly Color[,] ClothRamps =
        {
            { Color.FromArgb(52,48,54), Color.FromArgb(168,168,176), Color.FromArgb(222,224,230), Color.FromArgb(248,250,254) },
            { Color.FromArgb(22,34,58), Color.FromArgb(42,76,132),   Color.FromArgb(66,114,186),  Color.FromArgb(112,162,226) },
            { Color.FromArgb(52,16,18), Color.FromArgb(128,32,34),   Color.FromArgb(186,52,48),   Color.FromArgb(228,92,82)   },
            { Color.FromArgb(18,42,22), Color.FromArgb(40,96,48),    Color.FromArgb(66,144,72),   Color.FromArgb(110,190,104) },
            { Color.FromArgb(42,22,14), Color.FromArgb(88,52,32),    Color.FromArgb(132,84,50),   Color.FromArgb(174,122,78)  },
            { Color.FromArgb(16,16,22), Color.FromArgb(38,40,50),    Color.FromArgb(60,64,78),    Color.FromArgb(92,96,112)   },
            { Color.FromArgb(68,46,14), Color.FromArgb(168,122,28),  Color.FromArgb(228,182,52),  Color.FromArgb(252,224,106) },
            { Color.FromArgb(58,44,28), Color.FromArgb(146,122,86),  Color.FromArgb(196,170,126), Color.FromArgb(232,212,170) },
            { Color.FromArgb(64,28,12), Color.FromArgb(168,76,24),   Color.FromArgb(226,118,38),  Color.FromArgb(250,164,78)  },
            { Color.FromArgb(42,14,22), Color.FromArgb(96,30,44),    Color.FromArgb(138,48,64),   Color.FromArgb(178,82,98)   }
        };

        private static readonly Color[,] ShoeRamps =
        {
            { Color.FromArgb(38,20,12), Color.FromArgb(82,46,26),  Color.FromArgb(118,68,38), Color.FromArgb(154,96,58)  },
            { Color.FromArgb(24,22,26), Color.FromArgb(52,48,56),  Color.FromArgb(82,78,88),  Color.FromArgb(114,110,122)},
            { Color.FromArgb(46,28,16), Color.FromArgb(118,78,42), Color.FromArgb(168,118,68),Color.FromArgb(206,158,102)},
            { Color.FromArgb(32,24,18), Color.FromArgb(68,52,38),  Color.FromArgb(102,80,58), Color.FromArgb(138,110,82) }
        };

        private Bitmap ComposeModularFrame(CharacterAppearance app, FacingDirection dir, int step, AnimationState actionState)
        {
            string dirName = AnimationController.DirectionToName(dir);
            string stepName = step == 1 ? "walk_0" : (step == 2 ? "walk_2" : "idle");
            Bitmap baseDisk = LoadDiskSprite(string.Format("Characters/Base/boneco_base_{0}_{1}.png", dirName, stepName));

            int skinIdx = Math.Max(0, Math.Min(7, app.SkinToneIndex));
            int hStyleIdx = Math.Max(0, Math.Min(CharacterAppearance.HairStyleIds.Length - 1, app.HairStyleIndex));
            int hColIdx = Math.Max(0, Math.Min(9, app.HairColorIndex));
            int tColIdx = Math.Max(0, Math.Min(9, app.TopColorIndex));
            int bColIdx = Math.Max(0, Math.Min(9, app.BottomColorIndex));
            int sStyleIdx = Math.Max(0, Math.Min(3, (int)app.FootwearStyle));

            // Work on 32x48 logical pixel grid, then export crisp 2x (64x96)!
            Bitmap log = new Bitmap(32, 48, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
            byte[,] baseIdx = new byte[48, 32];

            // 1. Decode base body from boneco_base_<dir>_<step>.png and remap to curated 5-shade Skin Tone palette!
            if (baseDisk != null)
            {
                for (int y = 0; y < 48; y++)
                {
                    int sy = Math.Min(baseDisk.Height - 1, y * 2);
                    for (int x = 0; x < 32; x++)
                    {
                        int sx = Math.Min(baseDisk.Width - 1, x * 2);
                        Color px = baseDisk.GetPixel(sx, sy);
                        if (px.A < 128) continue;

                        // Identify semantic code from boneco_base skin tone 1
                        byte code;
                        if (px.B > px.R + 20 && px.R < 100) code = 7;        // Eye iris
                        else if (px.R > 240 && px.G > 240 && px.B > 240) code = 6; // Eye white
                        else
                        {
                            int lum = (px.R * 30 + px.G * 59 + px.B * 11) / 100;
                            if (lum < 75) code = 1;
                            else if (lum < 145) code = 2;
                            else if (lum < 182) code = 3;
                            else if (lum < 218) code = 4;
                            else code = 5;
                        }
                        baseIdx[y, x] = code;

                        Color mapped;
                        if (code == 6) mapped = Color.FromArgb(248, 250, 254);
                        else if (code == 7) mapped = Color.FromArgb(42, 92, 148);
                        else mapped = SkinRamps[skinIdx, code - 1];
                        log.SetPixel(x, y, mapped);
                    }
                }
            }

            // 2. Footwear (y=36..41)
            int shoeTop = (sStyleIdx == 0 || sStyleIdx == 3) ? 36 : (sStyleIdx == 1 ? 38 : 39);
            for (int y = shoeTop; y < 42; y++)
            {
                for (int x = 8; x < 24; x++)
                {
                    byte c = baseIdx[y, x];
                    if (c == 0) continue;
                    if (sStyleIdx == 2 && y == 39 && (x % 2 == 0)) continue;
                    Color sc = c == 1 ? ShoeRamps[sStyleIdx, 0]
                        : (y == 41 || c == 2 || c == 3 ? ShoeRamps[sStyleIdx, 1]
                        : (c == 5 ? ShoeRamps[sStyleIdx, 3] : ShoeRamps[sStyleIdx, 2]));
                    log.SetPixel(x, y, sc);
                }
            }

            // 3. Bottom Clothing (Calça Comprida, Calça Curta, Bermuda, Saia, Calça de Trabalho)
            if (app.BottomStyle == BottomClothingStyle.Saia)
            {
                for (int y = 30; y < 38; y++)
                {
                    int x0 = 31, x1 = 0;
                    for (int x = 0; x < 32; x++) if (baseIdx[y, x] > 0) { if (x < x0) x0 = x; if (x > x1) x1 = x; }
                    if (x0 > x1) continue;
                    int ext = y >= 34 ? 1 : 0;
                    x0 = Math.Max(7, x0 - ext);
                    x1 = Math.Min(24, x1 + ext);
                    for (int x = x0; x <= x1; x++)
                    {
                        Color bc;
                        if (x == x0 || x == x1 || y == 37) bc = ClothRamps[bColIdx, 0];
                        else if (y == 36 || (x - x0) > (x1 - x0) * 0.72f) bc = ClothRamps[bColIdx, 1];
                        else if ((x - x0) < (x1 - x0) * 0.35f && (x + y) % 3 == 0) bc = ClothRamps[bColIdx, 3];
                        else bc = ClothRamps[bColIdx, 2];
                        log.SetPixel(x, y, bc);
                    }
                }
            }
            else
            {
                int botEnd = (app.BottomStyle == BottomClothingStyle.CalcaComprida || app.BottomStyle == BottomClothingStyle.CalcaTrabalho)
                    ? 38 : (app.BottomStyle == BottomClothingStyle.CalcaCurta ? 35 : 34);
                for (int y = 30; y < botEnd; y++)
                {
                    for (int x = 8; x < 24; x++)
                    {
                        byte c = baseIdx[y, x];
                        if (c == 0) continue;
                        Color bc = (c == 1 || (y == botEnd - 1 && (app.BottomStyle == BottomClothingStyle.CalcaCurta || app.BottomStyle == BottomClothingStyle.Bermuda)))
                            ? ClothRamps[bColIdx, 0]
                            : (c == 2 || c == 3 ? ClothRamps[bColIdx, 1]
                            : (c == 5 ? ClothRamps[bColIdx, 3] : ClothRamps[bColIdx, 2]));
                        log.SetPixel(x, y, bc);
                    }
                }
            }

            // 4. Top Clothing (8 distinct silhouettes & pixel patterns!)
            int ts = (int)app.TopStyle;
            for (int y = 21; y <= 30; y++)
            {
                int x0 = 31, x1 = 0;
                for (int x = 0; x < 32; x++) if (baseIdx[y, x] > 0) { if (x < x0) x0 = x; if (x > x1) x1 = x; }
                if (x0 > x1) continue;
                int cx = (x0 + x1) / 2;

                for (int x = x0; x <= x1; x++)
                {
                    byte c = baseIdx[y, x];
                    if (c == 0) continue;

                    bool isArmOuter = (dir == FacingDirection.Down || dir == FacingDirection.Up) && (x <= x0 + 2 || x >= x1 - 2);
                    if (ts == 3 && isArmOuter) continue; // Regata
                    if ((ts == 0 || ts == 2 || ts == 4) && isArmOuter && y >= 26) continue; // Manga curta
                    if ((ts == 1 || ts == 5 || ts == 6 || ts == 7) && isArmOuter && y >= 29) continue; // Manga longa

                    if (c == 1) { log.SetPixel(x, y, ClothRamps[tColIdx, 0]); continue; }

                    Color tc;
                    if (ts == 5) // Camisa Xadrez
                    {
                        if (x % 2 == 0 && y % 2 == 0) tc = ClothRamps[tColIdx, 0];
                        else if (x % 2 == 0 || y % 2 == 0) tc = ClothRamps[tColIdx, 1];
                        else tc = c == 5 ? ClothRamps[tColIdx, 3] : ClothRamps[tColIdx, 2];
                    }
                    else if (ts == 7 && dir == FacingDirection.Down && Math.Abs(x - cx) <= 1 && y >= 22)
                    {
                        tc = (y % 2 == 0) ? Color.FromArgb(46, 48, 56) : Color.FromArgb(64, 66, 78);
                    }
                    else if (ts == 6 && dir == FacingDirection.Down && Math.Abs(x - cx) <= 3 && y >= 24)
                    {
                        tc = y < 29 ? Color.FromArgb(124, 78, 44) : Color.FromArgb(88, 52, 28);
                    }
                    else if (ts == 4 && dir == FacingDirection.Down && y == 22 && Math.Abs(x - cx) <= 2)
                    {
                        tc = Color.FromArgb(246, 242, 232);
                    }
                    else if ((ts == 1 || ts == 2) && dir == FacingDirection.Down && x == cx && (y == 23 || y == 25 || y == 27))
                    {
                        tc = ClothRamps[tColIdx, 3];
                    }
                    else
                    {
                        tc = (c == 2 || c == 3) ? ClothRamps[tColIdx, 1] : (c == 5 ? ClothRamps[tColIdx, 3] : ClothRamps[tColIdx, 2]);
                    }
                    log.SetPixel(x, y, tc);
                }

                // Calça de Trabalho / Jardineira bib & straps
                if (app.BottomStyle == BottomClothingStyle.CalcaTrabalho && y >= 22 && y <= 30 && (dir == FacingDirection.Down || dir == FacingDirection.Up))
                {
                    if (y >= 25)
                    {
                        for (int x = cx - 3; x <= cx + 3; x++)
                            if (x >= 0 && x < 32 && baseIdx[y, x] > 1)
                                log.SetPixel(x, y, x < cx + 2 ? ClothRamps[bColIdx, 2] : ClothRamps[bColIdx, 1]);
                    }
                    else
                    {
                        if (cx - 2 >= 0 && baseIdx[y, cx - 2] > 1) log.SetPixel(cx - 2, y, ClothRamps[bColIdx, 2]);
                        if (cx + 2 < 32 && baseIdx[y, cx + 2] > 1) log.SetPixel(cx + 2, y, ClothRamps[bColIdx, 2]);
                    }
                }
            }

            // Optional Beard (for Danilo / Wagner presets)
            if (app.HasBeard && dir != FacingDirection.Up)
            {
                Color bc = HairRamps[hColIdx, 2];
                Color bcd = HairRamps[hColIdx, 1];
                for (int y = 19; y <= 21; y++)
                {
                    for (int x = 13; x <= 18; x++)
                    {
                        if (dir == FacingDirection.Left && x > 15) continue;
                        if (dir == FacingDirection.Right && x < 16) continue;
                        if (baseIdx[y, x] > 0) log.SetPixel(x, y, y == 21 ? bcd : bc);
                    }
                }
            }

            // 5. Hair Layer loaded directly from Assets/Sprites/Characters/Hair/<style>_<dir>.png & recolored to HairRamps!
            int bob = (step == 1 || step == 2) ? 1 : 0;
            string hairId = CharacterAppearance.HairStyleIds[hStyleIdx];
            Bitmap hairDisk = LoadDiskSprite(string.Format("Characters/Hair/{0}_{1}.png", hairId, dirName));
            if (hairDisk != null)
            {
                for (int y = 0; y < 48; y++)
                {
                    int sy = Math.Min(hairDisk.Height - 1, y * 2);
                    int dy = y + bob;
                    if (dy < 0 || dy >= 48) continue;
                    for (int x = 0; x < 32; x++)
                    {
                        int sx = Math.Min(hairDisk.Width - 1, x * 2);
                        Color hp = hairDisk.GetPixel(sx, sy);
                        if (hp.A < 128) continue;
                        int v = hp.R;
                        int idx = v < 75 ? 0 : (v < 145 ? 1 : (v < 208 ? 2 : 3));
                        log.SetPixel(x, dy, HairRamps[hColIdx, idx]);
                    }
                }
            }

            // 6. Accessories Layer loaded from Assets/Sprites/Characters/Accessories/
            string[] accFiles = { null, "chapeu_palha", "bone", "lenco", "cinto", "mochila", "oculos" };
            int aIdx = Math.Max(0, Math.Min(accFiles.Length - 1, app.AccessoryIndex));
            if (aIdx > 0)
            {
                Bitmap accDisk = LoadDiskSprite(string.Format("Characters/Accessories/acc_{0}_{1}.png", accFiles[aIdx], dirName));
                if (accDisk != null)
                {
                    for (int y = 0; y < 48; y++)
                    {
                        int sy = Math.Min(accDisk.Height - 1, y * 2);
                        int dy = y + bob;
                        if (dy < 0 || dy >= 48) continue;
                        for (int x = 0; x < 32; x++)
                        {
                            int sx = Math.Min(accDisk.Width - 1, x * 2);
                            Color ap = accDisk.GetPixel(sx, sy);
                            if (ap.A >= 128) log.SetPixel(x, dy, ap);
                        }
                    }
                }
            }

            // 7. Action Tool Overlay oriented to the character's exact facing direction!
            if (actionState != AnimationState.Idle && actionState != AnimationState.Walk)
            {
                DrawActionToolOnLogical(log, actionState, dir);
            }

            // Export crisp 2x nearest-neighbor (64x96)
            Bitmap out64 = new Bitmap(64, 96, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
            using (Graphics g = Graphics.FromImage(out64))
            {
                g.InterpolationMode = InterpolationMode.NearestNeighbor;
                g.PixelOffsetMode = PixelOffsetMode.Half;
                g.DrawImage(log, new Rectangle(0, 0, 64, 96));
            }
            log.Dispose();
            return out64;
        }

        private static void DrawActionToolOnLogical(Bitmap log, AnimationState st, FacingDirection dir)
        {
            bool leftDir = (dir == FacingDirection.Left);
            Func<int, int> mx = (x) => leftDir ? (31 - x) : x;
            Action<int, int, Color> p = (x, y, c) =>
            {
                int fx = mx(x);
                if (fx >= 1 && fx < 31 && y >= 1 && y < 47) log.SetPixel(fx, y, c);
            };
            Action<int, int, int, int> handle = (x0, y0, x1, y1) =>
            {
                int steps = Math.Max(Math.Abs(x1 - x0), Math.Abs(y1 - y0));
                if (steps < 1) steps = 1;
                for (int i = 0; i <= steps; i++)
                {
                    int x = x0 + (x1 - x0) * i / steps;
                    int y = y0 + (y1 - y0) * i / steps;
                    p(x, y, Color.FromArgb(164, 102, 54));
                    p(x, y + 1, Color.FromArgb(96, 54, 28));
                }
            };

            if (st == AnimationState.UseHoe || st == AnimationState.UseAxe || st == AnimationState.UsePickaxe)
            {
                handle(20, 27, 28, 18);
                if (st == AnimationState.UseHoe)
                {
                    for (int dy = 0; dy < 5; dy++) { p(28, 18 + dy, dy < 2 ? Color.FromArgb(182, 190, 204) : Color.FromArgb(112, 118, 132)); p(29, 18 + dy, Color.FromArgb(52, 56, 66)); }
                }
                else if (st == AnimationState.UseAxe)
                {
                    for (int dy = -2; dy <= 2; dy++)
                        for (int dx = 0; dx < 3; dx++)
                            p(27 + dx, 18 + dy, dx == 2 ? Color.FromArgb(192, 200, 214) : Color.FromArgb(116, 122, 136));
                }
                else
                {
                    for (int i = -3; i <= 3; i++) p(27 + i, 18 + Math.Abs(i) / 2, Color.FromArgb(186, 194, 208));
                }
            }
            else if (st == AnimationState.UseWateringCan)
            {
                for (int y = 25; y < 31; y++)
                    for (int x = 21; x < 27; x++)
                        p(x, y, y < 27 ? Color.FromArgb(132, 204, 246) : Color.FromArgb(62, 138, 204));
                handle(27, 27, 29, 24);
                p(30, 27, Color.FromArgb(124, 216, 255)); p(29, 30, Color.FromArgb(124, 216, 255)); p(30, 33, Color.FromArgb(124, 216, 255));
            }
            else if (st == AnimationState.Fishing)
            {
                handle(20, 27, 29, 8);
                for (int y = 9; y < 38; y++) p(29, y, Color.FromArgb(230, 238, 248));
                p(29, 38, Color.FromArgb(228, 48, 42)); p(29, 39, Color.FromArgb(248, 248, 252));
            }
            else if (st == AnimationState.Harvest)
            {
                for (int y = 26; y < 32; y++)
                    for (int x = 19; x < 26; x++)
                        p(x, y, (x + y) % 2 == 0 ? Color.FromArgb(176, 122, 68) : Color.FromArgb(132, 84, 42));
                for (int x = 20; x < 25; x++)
                    p(x, 25, x % 2 == 0 ? Color.FromArgb(224, 58, 48) : Color.FromArgb(84, 186, 68));
            }
        }

        private static Bitmap BuildPortrait64(CharacterAppearance app, PortraitExpression expr)
        {
            Bitmap bmp = new Bitmap(64, 64, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
            int skinIdx = Math.Max(0, Math.Min(7, app.SkinToneIndex));
            int hColIdx = Math.Max(0, Math.Min(9, app.HairColorIndex));
            int tColIdx = Math.Max(0, Math.Min(9, app.TopColorIndex));
            bool isLong = app.HairStyleIndex <= 11 || app.HairStyleIndex == 15;

            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.None;
                g.Clear(Color.FromArgb(228, 224, 202));

                // Frame
                using (Pen pOut = new Pen(Color.FromArgb(42, 20, 16), 2f))
                using (Pen pWood = new Pen(Color.FromArgb(146, 92, 48), 2f))
                {
                    g.DrawRectangle(pWood, 2, 2, 59, 59);
                    g.DrawRectangle(pOut, 0, 0, 63, 63);
                }

                using (Brush bH0 = new SolidBrush(HairRamps[hColIdx, 0]))
                using (Brush bH1 = new SolidBrush(HairRamps[hColIdx, 1]))
                using (Brush bH2 = new SolidBrush(HairRamps[hColIdx, 2]))
                using (Brush bH3 = new SolidBrush(HairRamps[hColIdx, 3]))
                using (Brush bS2 = new SolidBrush(SkinRamps[skinIdx, 2]))
                using (Brush bS3 = new SolidBrush(SkinRamps[skinIdx, 3]))
                using (Brush bS4 = new SolidBrush(SkinRamps[skinIdx, 4]))
                using (Brush bT2 = new SolidBrush(ClothRamps[tColIdx, 2]))
                using (Brush bT3 = new SolidBrush(ClothRamps[tColIdx, 3]))
                using (Pen pS0 = new Pen(SkinRamps[skinIdx, 0], 1.5f))
                using (Pen pH0 = new Pen(HairRamps[hColIdx, 0], 2f))
                {
                    if (isLong)
                    {
                        g.FillEllipse(bH1, 12, 8, 40, 50);
                        g.FillRectangle(bH1, 14, 28, 36, 32);
                    }
                    // Shoulders
                    g.FillPie(bT2, 8, 44, 48, 32, 180, 180);
                    g.FillPie(bT3, 12, 48, 40, 26, 180, 180);
                    // Neck & Head
                    g.FillRectangle(bS3, 26, 40, 12, 12);
                    g.FillRectangle(bS2, 27, 40, 10, 4);
                    g.FillEllipse(bS3, 17, 13, 30, 32);
                    g.FillEllipse(bS4, 19, 15, 23, 25);
                    g.DrawEllipse(pS0, 17, 13, 30, 32);

                    // Eyes & Expressions
                    int[] exs = { 22, 36 };
                    foreach (int ex in exs)
                    {
                        if (expr == PortraitExpression.Feliz)
                        {
                            g.DrawLines(pS0, new[] { new Point(ex, 28), new Point(ex + 2, 26), new Point(ex + 5, 28) });
                        }
                        else
                        {
                            g.FillRectangle(Brushes.White, ex, 26, 5, 4);
                            g.FillRectangle(Brushes.SteelBlue, ex + 1, 26, 3, 4);
                            g.FillRectangle(Brushes.Black, ex + 2, 27, 2, 2);
                            g.FillRectangle(Brushes.White, ex + 1, 26, 1, 1);
                            g.DrawLine(pS0, ex, 25, ex + 5, 25);
                        }
                    }

                    // Eyebrows
                    if (expr == PortraitExpression.Irritado)
                    {
                        g.DrawLine(pH0, 22, 22, 27, 24); g.DrawLine(pH0, 41, 22, 36, 24);
                    }
                    else if (expr == PortraitExpression.Triste || expr == PortraitExpression.Preocupado)
                    {
                        g.DrawLine(pH0, 22, 24, 27, 22); g.DrawLine(pH0, 41, 24, 36, 22);
                    }
                    else if (expr == PortraitExpression.Surpreso)
                    {
                        g.DrawLine(pH0, 22, 21, 27, 21); g.DrawLine(pH0, 36, 21, 41, 21);
                    }
                    else
                    {
                        g.DrawLine(pH0, 22, 23, 27, 23); g.DrawLine(pH0, 36, 23, 41, 23);
                    }

                    if (app.HasBeard)
                        g.FillPie(bH2, 19, 32, 26, 15, 0, 180);

                    // Mouth
                    using (Pen mp = new Pen(Color.FromArgb(164, 66, 62), 2f))
                    {
                        if (expr == PortraitExpression.Feliz) g.DrawArc(mp, 27, 34, 10, 7, 10, 160);
                        else if (expr == PortraitExpression.Triste) g.DrawArc(mp, 28, 37, 8, 5, 190, 160);
                        else if (expr == PortraitExpression.Surpreso) g.FillEllipse(Brushes.IndianRed, 29, 35, 5, 5);
                        else g.DrawLine(mp, 28, 37, 35, 37);
                    }

                    // Front Hair Crown & Side Locks
                    if (app.HairStyleIndex != 17)
                    {
                        g.FillPie(bH2, 14, 8, 36, 28, 180, 180);
                        g.FillPie(bH3, 18, 10, 26, 16, 190, 160);
                        g.FillPolygon(bH2, new[] { new Point(16, 18), new Point(22, 16), new Point(19, 32), new Point(14, 30) });
                        g.FillPolygon(bH1, new[] { new Point(48, 18), new Point(42, 16), new Point(45, 32), new Point(50, 30) });
                    }

                    // Glasses / Hat on portrait
                    if (app.AccessoryIndex == 6)
                    {
                        g.DrawRectangle(Pens.Black, 21, 25, 7, 6);
                        g.DrawRectangle(Pens.Black, 35, 25, 7, 6);
                        g.DrawLine(Pens.Black, 28, 27, 35, 27);
                    }
                    else if (app.AccessoryIndex == 1)
                    {
                        g.FillEllipse(Brushes.Goldenrod, 6, 11, 52, 10);
                        g.FillPie(Brushes.Gold, 16, 4, 32, 18, 180, 180);
                        g.DrawLine(Pens.Crimson, 17, 15, 47, 15);
                    }
                    else if (app.AccessoryIndex == 2)
                    {
                        g.FillPie(Brushes.RoyalBlue, 15, 6, 34, 18, 180, 180);
                        g.FillRectangle(Brushes.SteelBlue, 16, 15, 36, 4);
                    }
                }
            }
            return bmp;
        }
    }
}
