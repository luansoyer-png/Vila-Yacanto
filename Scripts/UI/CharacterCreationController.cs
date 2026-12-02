using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using VilaYacanto.Player;

namespace VilaYacanto.UI
{
    public enum CharCreationAction
    {
        None,
        BackToMainMenu,
        Confirmed
    }

    public class CharacterCreationController
    {
        public bool IsOpen { get; set; }
        public string PlayerName { get; set; }
        public string SelectedPresetCharacterId { get; set; }
        public CharacterAppearance Draft { get; private set; }
        public FacingDirection PreviewFacing { get; set; }
        public bool PreviewWalk { get; set; }
        public PortraitExpression PreviewExpression { get; set; }
        public string ValidationError { get; set; }

        private readonly CharacterSpriteCache _previewCache = new CharacterSpriteCache();
        private readonly Random _rng = new Random();
        private float _animTimer = 0f;
        private float _fadeIn = 0f;

        public CharacterCreationController()
        {
            IsOpen = false;
            PlayerName = "Lanita";
            SelectedPresetCharacterId = "char_lanita";
            Draft = CharacterAppearance.CreateDefault();
            PreviewFacing = FacingDirection.Down;
            PreviewWalk = false;
            PreviewExpression = PortraitExpression.Normal;
            ValidationError = "";
        }

        public void Open(string defaultName = "Lanita")
        {
            IsOpen = true;
            PlayerName = string.IsNullOrWhiteSpace(defaultName) ? "Lanita" : defaultName;
            SelectedPresetCharacterId = "char_lanita";
            Draft = CharacterAppearance.CreateDefault();
            PreviewFacing = FacingDirection.Down;
            PreviewWalk = false;
            PreviewExpression = PortraitExpression.Normal;
            ValidationError = "";
            _fadeIn = 0f;
        }

        public void Update(float dt)
        {
            _animTimer += dt;
            if (_fadeIn < 1f) _fadeIn = Math.Min(1f, _fadeIn + dt * 3.5f);
        }

        public void HandleKeyPress(char ch)
        {
            if (ch == '\b')
            {
                if (PlayerName.Length > 0)
                    PlayerName = PlayerName.Substring(0, PlayerName.Length - 1);
                ValidationError = "";
                return;
            }
            if (char.IsControl(ch)) return;
            if (PlayerName.Length < 16 && (char.IsLetterOrDigit(ch) || ch == ' ' || ch == '-'))
            {
                PlayerName += ch;
                ValidationError = "";
            }
        }

        public CharCreationAction HandleClick(Point pt, int w, int h)
        {
            int mx = (w - 1020) / 2;
            int my = (h - 620) / 2;

            // Top Preset Strip: 6 Lanita Run Characters (quick-load into modular editor!)
            for (int i = 0; i < 6; i++)
            {
                Rectangle pr = new Rectangle(mx + 220 + i * 126, my + 52, 118, 28);
                if (pr.Contains(pt))
                {
                    PlayableCharacterDef ch = PlayableCharacterCatalog.AllCharacters[i];
                    SelectedPresetCharacterId = ch.Id;
                    PlayerName = ch.Name;
                    Draft.ApplyLanitaRunPreset(i);
                    ValidationError = "";
                    return CharCreationAction.None;
                }
            }

            // Left Panel (mx + 22, w = 318): Nome, Corpo, Tom de Pele, Cabelo, Cor Cabelo
            int lx = mx + 22;
            if (new Rectangle(lx + 10, my + 166, 144, 30).Contains(pt))
            {
                Draft.BodyModelIndex = 0; Draft.Gender = CharacterGender.Masculino; Draft.BuildSpriteSetId();
                return CharCreationAction.None;
            }
            if (new Rectangle(lx + 164, my + 166, 144, 30).Contains(pt))
            {
                Draft.BodyModelIndex = 1; Draft.Gender = CharacterGender.Feminino; Draft.BuildSpriteSetId();
                return CharCreationAction.None;
            }

            // Skin Tone (8 options)
            if (new Rectangle(lx + 10, my + 234, 34, 30).Contains(pt)) { Draft.SkinToneIndex = (Draft.SkinToneIndex + 7) % 8; Draft.BuildSpriteSetId(); return CharCreationAction.None; }
            if (new Rectangle(lx + 274, my + 234, 34, 30).Contains(pt)) { Draft.SkinToneIndex = (Draft.SkinToneIndex + 1) % 8; Draft.BuildSpriteSetId(); return CharCreationAction.None; }

            // Hair Style (18 options)
            int hCount = CharacterAppearance.HairStyleNames.Length;
            if (new Rectangle(lx + 10, my + 306, 34, 30).Contains(pt)) { Draft.HairStyleIndex = (Draft.HairStyleIndex + hCount - 1) % hCount; Draft.BuildSpriteSetId(); return CharCreationAction.None; }
            if (new Rectangle(lx + 274, my + 306, 34, 30).Contains(pt)) { Draft.HairStyleIndex = (Draft.HairStyleIndex + 1) % hCount; Draft.BuildSpriteSetId(); return CharCreationAction.None; }

            // Hair Color (10 options)
            if (new Rectangle(lx + 10, my + 378, 34, 30).Contains(pt)) { Draft.HairColorIndex = (Draft.HairColorIndex + 9) % 10; Draft.BuildSpriteSetId(); return CharCreationAction.None; }
            if (new Rectangle(lx + 274, my + 378, 34, 30).Contains(pt)) { Draft.HairColorIndex = (Draft.HairColorIndex + 1) % 10; Draft.BuildSpriteSetId(); return CharCreationAction.None; }

            // Beard toggle
            if (new Rectangle(lx + 10, my + 448, 298, 30).Contains(pt))
            {
                Draft.HasBeard = !Draft.HasBeard; Draft.BuildSpriteSetId();
                return CharCreationAction.None;
            }

            // Center Panel (mx + 358, w = 304): Rotate, Walk Toggle, Portrait Expression, Randomize
            int cx = mx + 358;
            if (new Rectangle(cx + 14, my + 388, 130, 32).Contains(pt)) { RotatePreview(-1); return CharCreationAction.None; }
            if (new Rectangle(cx + 160, my + 388, 130, 32).Contains(pt)) { RotatePreview(1); return CharCreationAction.None; }
            if (new Rectangle(cx + 14, my + 428, 130, 30).Contains(pt)) { PreviewWalk = !PreviewWalk; return CharCreationAction.None; }
            if (new Rectangle(cx + 160, my + 428, 130, 30).Contains(pt))
            {
                PreviewExpression = (PortraitExpression)(((int)PreviewExpression + 1) % 6);
                return CharCreationAction.None;
            }
            if (new Rectangle(cx + 62, my + 468, 180, 30).Contains(pt))
            {
                Draft.BodyModelIndex = _rng.Next(2);
                Draft.Gender = Draft.BodyModelIndex == 0 ? CharacterGender.Masculino : CharacterGender.Feminino;
                Draft.SkinToneIndex = _rng.Next(8);
                Draft.HairStyleIndex = _rng.Next(hCount);
                Draft.HairColorIndex = _rng.Next(10);
                Draft.TopStyle = (TopClothingStyle)_rng.Next(8);
                Draft.TopColorIndex = _rng.Next(10);
                Draft.BottomStyle = (BottomClothingStyle)_rng.Next(5);
                Draft.BottomColorIndex = _rng.Next(10);
                Draft.FootwearStyle = (FootwearStyle)_rng.Next(4);
                Draft.AccessoryIndex = _rng.Next(7);
                Draft.HasBeard = (Draft.BodyModelIndex == 0 && _rng.Next(3) == 0);
                Draft.BuildSpriteSetId();
                return CharCreationAction.None;
            }

            // Right Panel (mx + 680, w = 318): Top Style/Color, Bottom Style/Color, Footwear, Accessory
            int rx = mx + 680;
            // Top Style (8)
            if (new Rectangle(rx + 10, my + 120, 34, 28).Contains(pt)) { Draft.TopStyle = (TopClothingStyle)(((int)Draft.TopStyle + 7) % 8); Draft.BuildSpriteSetId(); return CharCreationAction.None; }
            if (new Rectangle(rx + 274, my + 120, 34, 28).Contains(pt)) { Draft.TopStyle = (TopClothingStyle)(((int)Draft.TopStyle + 1) % 8); Draft.BuildSpriteSetId(); return CharCreationAction.None; }
            // Top Color (10)
            if (new Rectangle(rx + 10, my + 186, 34, 28).Contains(pt)) { Draft.TopColorIndex = (Draft.TopColorIndex + 9) % 10; Draft.BuildSpriteSetId(); return CharCreationAction.None; }
            if (new Rectangle(rx + 274, my + 186, 34, 28).Contains(pt)) { Draft.TopColorIndex = (Draft.TopColorIndex + 1) % 10; Draft.BuildSpriteSetId(); return CharCreationAction.None; }
            // Bottom Style (5)
            if (new Rectangle(rx + 10, my + 252, 34, 28).Contains(pt)) { Draft.BottomStyle = (BottomClothingStyle)(((int)Draft.BottomStyle + 4) % 5); Draft.BuildSpriteSetId(); return CharCreationAction.None; }
            if (new Rectangle(rx + 274, my + 252, 34, 28).Contains(pt)) { Draft.BottomStyle = (BottomClothingStyle)(((int)Draft.BottomStyle + 1) % 5); Draft.BuildSpriteSetId(); return CharCreationAction.None; }
            // Bottom Color (10)
            if (new Rectangle(rx + 10, my + 318, 34, 28).Contains(pt)) { Draft.BottomColorIndex = (Draft.BottomColorIndex + 9) % 10; Draft.BuildSpriteSetId(); return CharCreationAction.None; }
            if (new Rectangle(rx + 274, my + 318, 34, 28).Contains(pt)) { Draft.BottomColorIndex = (Draft.BottomColorIndex + 1) % 10; Draft.BuildSpriteSetId(); return CharCreationAction.None; }
            // Footwear (4)
            if (new Rectangle(rx + 10, my + 384, 34, 28).Contains(pt)) { Draft.FootwearStyle = (FootwearStyle)(((int)Draft.FootwearStyle + 3) % 4); Draft.BuildSpriteSetId(); return CharCreationAction.None; }
            if (new Rectangle(rx + 274, my + 384, 34, 28).Contains(pt)) { Draft.FootwearStyle = (FootwearStyle)(((int)Draft.FootwearStyle + 1) % 4); Draft.BuildSpriteSetId(); return CharCreationAction.None; }
            // Accessory (7)
            if (new Rectangle(rx + 10, my + 450, 34, 28).Contains(pt)) { Draft.AccessoryIndex = (Draft.AccessoryIndex + 6) % 7; Draft.BuildSpriteSetId(); return CharCreationAction.None; }
            if (new Rectangle(rx + 274, my + 450, 34, 28).Contains(pt)) { Draft.AccessoryIndex = (Draft.AccessoryIndex + 1) % 7; Draft.BuildSpriteSetId(); return CharCreationAction.None; }

            // Bottom Bar: Voltar / Confirmar
            if (new Rectangle(mx + 22, my + 556, 210, 44).Contains(pt))
            {
                IsOpen = false;
                return CharCreationAction.BackToMainMenu;
            }
            if (new Rectangle(mx + 708, my + 556, 290, 44).Contains(pt))
            {
                return TryConfirm();
            }

            return CharCreationAction.None;
        }

        public CharCreationAction TryConfirm()
        {
            string trimmed = (PlayerName ?? "").Trim();
            if (string.IsNullOrEmpty(trimmed))
            {
                ValidationError = "Digite um nome para o seu personagem antes de confirmar!";
                return CharCreationAction.None;
            }
            PlayerName = trimmed;
            Draft.UseCustomAppearance = true;
            Draft.BuildSpriteSetId();
            IsOpen = false;
            return CharCreationAction.Confirmed;
        }

        private void RotatePreview(int delta)
        {
            FacingDirection[] order = { FacingDirection.Down, FacingDirection.Right, FacingDirection.Up, FacingDirection.Left };
            int idx = Array.IndexOf(order, PreviewFacing);
            if (idx < 0) idx = 0;
            PreviewFacing = order[(idx + delta + 4) % 4];
        }

        private string GetDirectionLabel()
        {
            switch (PreviewFacing)
            {
                case FacingDirection.Up: return "Costas";
                case FacingDirection.Left: return "Esquerda";
                case FacingDirection.Right: return "Direita";
                default: return "Frente";
            }
        }

        public void Draw(Graphics g, int w, int h)
        {
            int alphaShade = (int)(172 * _fadeIn);
            using (Brush shade = new SolidBrush(Color.FromArgb(alphaShade, 14, 18, 14)))
                g.FillRectangle(shade, 0, 0, w, h);

            int mx = (w - 1020) / 2;
            int my = (h - 620) / 2;

            using (Font titleF = new Font("Segoe UI", 15f, FontStyle.Bold))
            using (Font headF = new Font("Segoe UI", 10f, FontStyle.Bold))
            using (Font lblF = new Font("Segoe UI", 8.8f, FontStyle.Bold))
            using (Font smF = new Font("Segoe UI", 8.2f, FontStyle.Regular))
            {
                // Rounded Amazonian Wooden Panel with Vines & Leaves
                PixelArtTheme.DrawRoundedVineWoodPanel(g, new Rectangle(mx, my, 1020, 620), false, true);
                g.DrawString("🌿 CRIAÇÃO DE PERSONAGEM — VILA YACANTO", titleF, Brushes.Gold, mx + 24, my + 14);

                // Quick-Select Presets for the 6 Lanita Run Characters
                g.DrawString("Modelos Lanita Run:", lblF, Brushes.Khaki, mx + 24, my + 57);
                for (int i = 0; i < 6; i++)
                {
                    PlayableCharacterDef ch = PlayableCharacterCatalog.AllCharacters[i];
                    bool isSel = string.Equals(SelectedPresetCharacterId, ch.Id, StringComparison.OrdinalIgnoreCase);
                    Rectangle pr = new Rectangle(mx + 220 + i * 126, my + 52, 118, 28);
                    PixelArtTheme.DrawWoodButton(g, pr, ch.Name, isSel ? Color.FromArgb(54, 134, 68) : Color.FromArgb(92, 68, 46), lblF);
                }

                // --- LEFT PANEL: Nome, Corpo, Pele, Cabelo ---
                int lx = mx + 22;
                PixelArtTheme.DrawRoundedVineWoodPanel(g, new Rectangle(lx, my + 90, 318, 446), true, false);

                g.DrawString("Nome do Personagem:", lblF, Brushes.Khaki, lx + 12, my + 100);
                Rectangle nameBox = new Rectangle(lx + 10, my + 118, 298, 28);
                g.FillRectangle(Brushes.Black, nameBox);
                g.DrawRectangle(Pens.Gold, nameBox);
                string blink = ((int)(_animTimer * 2.5f) % 2 == 0) ? "_" : "";
                g.DrawString(PlayerName + blink, headF, Brushes.White, nameBox.X + 8, nameBox.Y + 4);

                g.DrawString("Modelo Corporal:", lblF, Brushes.Khaki, lx + 12, my + 149);
                PixelArtTheme.DrawWoodButton(g, new Rectangle(lx + 10, my + 166, 144, 30), "CORPO A",
                    Draft.BodyModelIndex == 0 ? Color.SeaGreen : Color.DimGray, lblF);
                PixelArtTheme.DrawWoodButton(g, new Rectangle(lx + 164, my + 166, 144, 30), "CORPO B",
                    Draft.BodyModelIndex == 1 ? Color.MediumVioletRed : Color.DimGray, lblF);

                DrawSelectorRow(g, lx, my + 214, "Tom de Pele (" + (Draft.SkinToneIndex + 1) + "/8):",
                    CharacterAppearance.SkinToneNames[Math.Max(0, Math.Min(7, Draft.SkinToneIndex))],
                    CharacterAppearance.SkinTones[Math.Max(0, Math.Min(7, Draft.SkinToneIndex))], lblF, 318, 30);

                DrawSelectorRow(g, lx, my + 286, "Cabelo (" + (Draft.HairStyleIndex + 1) + "/" + CharacterAppearance.HairStyleNames.Length + "):",
                    CharacterAppearance.HairStyleNames[Math.Max(0, Math.Min(CharacterAppearance.HairStyleNames.Length - 1, Draft.HairStyleIndex))],
                    null, lblF, 318, 30);

                DrawSelectorRow(g, lx, my + 358, "Cor do Cabelo:",
                    CharacterAppearance.HairColorNames[Math.Max(0, Math.Min(9, Draft.HairColorIndex))],
                    CharacterAppearance.HairColors[Math.Max(0, Math.Min(9, Draft.HairColorIndex))], lblF, 318, 30);

                PixelArtTheme.DrawWoodButton(g, new Rectangle(lx + 10, my + 448, 298, 30),
                    Draft.HasBeard ? "BARBA: ATIVADA" : "BARBA: DESATIVADA",
                    Draft.HasBeard ? Color.SaddleBrown : Color.DimGray, lblF);

                // --- CENTER PANEL: Enlarged 4-Direction Preview + Live Dialogue Portrait ---
                int cx = mx + 358;
                PixelArtTheme.DrawRoundedVineWoodPanel(g, new Rectangle(cx, my + 90, 304, 446), true, false);
                g.DrawString("PRÉVIA (" + GetDirectionLabel() + ")", headF, Brushes.Gold, cx + 18, my + 102);

                // Live 64x64 Dialogue Portrait Preview (personagem_caixa style!) in top-right of center panel
                Bitmap portBmp = _previewCache.GetPortrait(Draft, PreviewExpression);
                if (portBmp != null)
                {
                    g.InterpolationMode = InterpolationMode.NearestNeighbor;
                    g.DrawImage(portBmp, new Rectangle(cx + 224, my + 100, 68, 68));
                    g.DrawString(CharacterAppearance.ExpressionNames[(int)PreviewExpression], smF, Brushes.Wheat, cx + 226, my + 170);
                }

                // Grass pedestal
                g.FillEllipse(Brushes.ForestGreen, cx + 62, my + 332, 180, 36);
                using (Brush sh = new SolidBrush(Color.FromArgb(95, 10, 14, 18)))
                    g.FillEllipse(sh, cx + 98, my + 340, 108, 20);

                int walkFrame = PreviewWalk ? ((int)(_animTimer * 5.6f) % 4) : 0;
                float bob = PreviewWalk ? (float)Math.Abs(Math.Sin(_animTimer * 5.6f)) * 3.0f : (float)Math.Sin(_animTimer * 2.4f) * 1.5f;
                Bitmap prevBmp = _previewCache.GetFrame(Draft, PreviewFacing, PreviewWalk, walkFrame);
                if (prevBmp != null)
                {
                    g.InterpolationMode = InterpolationMode.NearestNeighbor;
                    g.DrawImage(prevBmp, new Rectangle(cx + 80, (int)(my + 148 - bob), 144, 216));
                }

                PixelArtTheme.DrawWoodButton(g, new Rectangle(cx + 14, my + 388, 130, 32), "◀ GIRAR", Color.SteelBlue, lblF);
                PixelArtTheme.DrawWoodButton(g, new Rectangle(cx + 160, my + 388, 130, 32), "GIRAR ▶", Color.SteelBlue, lblF);
                PixelArtTheme.DrawWoodButton(g, new Rectangle(cx + 14, my + 428, 130, 30),
                    PreviewWalk ? "ANDANDO" : "PARADO", PreviewWalk ? Color.DarkGoldenrod : Color.DimGray, lblF);
                PixelArtTheme.DrawWoodButton(g, new Rectangle(cx + 160, my + 428, 130, 30),
                    "EXPRESSÃO ⟳", Color.FromArgb(92, 118, 68), lblF);
                PixelArtTheme.DrawWoodButton(g, new Rectangle(cx + 62, my + 468, 180, 30), "🎲 ALEATÓRIO", Color.SlateBlue, lblF);

                // --- RIGHT PANEL: Camisa, Calça/Saia, Calçado, Acessório ---
                int rx = mx + 680;
                PixelArtTheme.DrawRoundedVineWoodPanel(g, new Rectangle(rx, my + 90, 318, 446), true, false);

                DrawSelectorRow(g, rx, my + 102, "Parte Superior (8):",
                    CharacterAppearance.TopStyleNames[(int)Draft.TopStyle], null, lblF, 318, 28);
                DrawSelectorRow(g, rx, my + 168, "Cor da Camisa:",
                    CharacterAppearance.ClothingColorNames[Math.Max(0, Math.Min(9, Draft.TopColorIndex))],
                    CharacterAppearance.ClothingColors[Math.Max(0, Math.Min(9, Draft.TopColorIndex))], lblF, 318, 28);
                DrawSelectorRow(g, rx, my + 234, "Parte Inferior (5):",
                    CharacterAppearance.BottomStyleNames[(int)Draft.BottomStyle], null, lblF, 318, 28);
                DrawSelectorRow(g, rx, my + 300, "Cor da Parte Inferior:",
                    CharacterAppearance.ClothingColorNames[Math.Max(0, Math.Min(9, Draft.BottomColorIndex))],
                    CharacterAppearance.ClothingColors[Math.Max(0, Math.Min(9, Draft.BottomColorIndex))], lblF, 318, 28);
                DrawSelectorRow(g, rx, my + 366, "Calçado (4):",
                    CharacterAppearance.FootwearStyleNames[(int)Draft.FootwearStyle], null, lblF, 318, 28);
                DrawSelectorRow(g, rx, my + 432, "Acessório (7):",
                    CharacterAppearance.AccessoryNames[Math.Max(0, Math.Min(6, Draft.AccessoryIndex))], null, lblF, 318, 28);

                if (!string.IsNullOrEmpty(ValidationError))
                    g.DrawString(ValidationError, lblF, Brushes.OrangeRed, mx + 250, my + 568);

                PixelArtTheme.DrawWoodButton(g, new Rectangle(mx + 22, my + 556, 210, 44), "◀ VOLTAR", Color.DimGray, headF);
                PixelArtTheme.DrawWoodButton(g, new Rectangle(mx + 708, my + 556, 290, 44), "CONFIRMAR PERSONAGEM ▶", Color.SeaGreen, headF);
            }
        }

        private static void DrawSelectorRow(Graphics g, int px, int y, string label, string value, Color? swatch, Font f, int panelW, int btnH)
        {
            g.DrawString(label, f, Brushes.Khaki, px + 12, y);
            int by = y + 18;
            PixelArtTheme.DrawWoodButton(g, new Rectangle(px + 10, by, 34, btnH), "◀", Color.SaddleBrown, f);
            Rectangle valBox = new Rectangle(px + 48, by, panelW - 96, btnH);
            using (Brush vb = new SolidBrush(Color.FromArgb(205, 22, 18, 16)))
                g.FillRectangle(vb, valBox);
            g.DrawRectangle(Pens.Goldenrod, valBox);

            int textX = valBox.X + 8;
            if (swatch.HasValue)
            {
                using (Brush sb = new SolidBrush(swatch.Value))
                    g.FillRectangle(sb, valBox.X + 6, valBox.Y + 5, 16, btnH - 10);
                g.DrawRectangle(Pens.White, valBox.X + 6, valBox.Y + 5, 16, btnH - 10);
                textX += 22;
            }
            g.DrawString(value, f, Brushes.White, textX, valBox.Y + 5);
            PixelArtTheme.DrawWoodButton(g, new Rectangle(px + panelW - 44, by, 34, btnH), "▶", Color.SaddleBrown, f);
        }
    }
}
