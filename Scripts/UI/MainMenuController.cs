using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using VilaYacanto.SaveSystem;

namespace VilaYacanto.UI
{
    public enum MainMenuScreen
    {
        Home,
        LoadList,
        Settings,
        Credits
    }

    public enum MainMenuAction
    {
        None,
        NewGame,
        LoadSlot,
        ExitGame,
        ApplySettings,
        OpenManual
    }

    public class MainMenuController
    {
        public bool IsOpen { get; set; }
        public MainMenuScreen CurrentScreen { get; set; }
        public string SelectedSlotId { get; private set; }
        public List<SaveSlotSummary> CachedSlots { get; private set; }
        public int HoveredButtonIndex { get; set; }
        public int SelectedButtonIndex { get; set; }
        public int PressedButtonIndex { get; set; }

        private static readonly string[] HomeButtonLabels =
        {
            "NOVO JOGO",
            "CARREGAR JOGO",
            "MANUAL DE INSTRUÇÕES",
            "CONFIGURAÇÕES",
            "CRÉDITOS",
            "SAIR"
        };

        public MainMenuController()
        {
            IsOpen = true;
            CurrentScreen = MainMenuScreen.Home;
            CachedSlots = new List<SaveSlotSummary>();
            HoveredButtonIndex = -1;
            SelectedButtonIndex = 0;
            PressedButtonIndex = -1;
        }

        public void RefreshSlots(string baseDir)
        {
            CachedSlots = SaveManager.ListSaveSlots(baseDir);
        }

        public static Rectangle GetHomeButtonRect(int screenW, int screenH, int index)
        {
            int bw = 276;
            int bh = 38;
            int cx = screenW / 2;
            int total = HomeButtonLabels.Length;
            int step = 44;
            int startY = Math.Max(screenH / 2 + 2, 320);
            if (startY + total * step > screenH - 14)
                startY = screenH - total * step - 14;
            return new Rectangle(cx - bw / 2, startY + index * step, bw, bh);
        }

        public void UpdateMouseHover(Point pt, int w, int h)
        {
            HoveredButtonIndex = -1;
            if (CurrentScreen != MainMenuScreen.Home) return;
            for (int i = 0; i < HomeButtonLabels.Length; i++)
            {
                if (GetHomeButtonRect(w, h, i).Contains(pt))
                {
                    HoveredButtonIndex = i;
                    SelectedButtonIndex = i;
                    break;
                }
            }
        }

        public MainMenuAction HandleClick(Point pt, int w, int h, string baseDir, GameSettings settings)
        {
            if (CurrentScreen == MainMenuScreen.Home)
            {
                for (int i = 0; i < HomeButtonLabels.Length; i++)
                {
                    if (GetHomeButtonRect(w, h, i).Contains(pt))
                    {
                        SelectedButtonIndex = i;
                        PressedButtonIndex = i;
                        if (i == 0) return MainMenuAction.NewGame;
                        if (i == 1)
                        {
                            RefreshSlots(baseDir);
                            CurrentScreen = MainMenuScreen.LoadList;
                            return MainMenuAction.None;
                        }
                        if (i == 2) return MainMenuAction.OpenManual;
                        if (i == 3)
                        {
                            CurrentScreen = MainMenuScreen.Settings;
                            return MainMenuAction.None;
                        }
                        if (i == 4)
                        {
                            CurrentScreen = MainMenuScreen.Credits;
                            return MainMenuAction.None;
                        }
                        if (i == 5) return MainMenuAction.ExitGame;
                    }
                }
                return MainMenuAction.None;
            }

            if (CurrentScreen == MainMenuScreen.Credits)
            {
                int mx = (w - 680) / 2;
                int my = (h - 440) / 2;
                if (new Rectangle(mx + 624, my + 14, 38, 30).Contains(pt) ||
                    new Rectangle(mx + 240, my + 376, 200, 42).Contains(pt))
                {
                    CurrentScreen = MainMenuScreen.Home;
                }
                return MainMenuAction.None;
            }

            if (CurrentScreen == MainMenuScreen.LoadList)
            {
                int mx = (w - 640) / 2;
                int my = (h - 420) / 2;
                if (new Rectangle(mx + 585, my + 14, 38, 30).Contains(pt) ||
                    new Rectangle(mx + 220, my + 360, 200, 40).Contains(pt))
                {
                    CurrentScreen = MainMenuScreen.Home;
                    return MainMenuAction.None;
                }
                for (int i = 0; i < CachedSlots.Count && i < 4; i++)
                {
                    Rectangle loadBtn = new Rectangle(mx + 470, my + 78 + i * 64, 140, 44);
                    if (loadBtn.Contains(pt))
                    {
                        SelectedSlotId = CachedSlots[i].SlotId;
                        return MainMenuAction.LoadSlot;
                    }
                }
                return MainMenuAction.None;
            }

            if (CurrentScreen == MainMenuScreen.Settings)
            {
                return HandleSettingsClick(pt, w, h, settings, () => CurrentScreen = MainMenuScreen.Home);
            }
            return MainMenuAction.None;
        }

        public static Rectangle GetSettingsPanelBounds(int w, int h)
        {
            int pw = Math.Min(860, Math.Max(680, w - 24));
            int ph = Math.Min(650, Math.Max(580, h - 20));
            return new Rectangle((w - pw) / 2, (h - ph) / 2, pw, ph);
        }

        public static Rectangle GetTextSizeButtonRect(Rectangle panel, int index)
        {
            int totalW = panel.Width - 56;
            int gap = 10;
            int bw = (totalW - gap * 3) / 4;
            int bx = panel.X + 28 + index * (bw + gap);
            int by = panel.Y + 480;
            return new Rectangle(bx, by, bw, 32);
        }

        public static MainMenuAction HandleSettingsClick(Point pt, int w, int h, GameSettings s, Action onClose, Action onResetZoom = null)
        {
            Rectangle panel = GetSettingsPanelBounds(w, h);
            int mx = panel.X;
            int my = panel.Y;
            if (new Rectangle(mx + panel.Width - 54, my + 14, 38, 30).Contains(pt) ||
                new Rectangle(mx + (panel.Width - 200) / 2, panel.Bottom - 50, 200, 38).Contains(pt))
            {
                onClose();
                return MainMenuAction.ApplySettings;
            }

            // Seção ACESSIBILIDADE — Tamanho dos textos (Pequeno / Normal / Grande / Muito grande)
            for (int i = 0; i < 4; i++)
            {
                if (GetTextSizeButtonRect(panel, i).Contains(pt))
                {
                    TextScaleManager.ApplyToSettings(s, (TextSizePreset)i);
                    return MainMenuAction.ApplySettings;
                }
            }

            if (new Rectangle(mx + 225, my + 68, 36, 28).Contains(pt)) { s.MasterVolume = Math.Max(0, s.MasterVolume - 10); return MainMenuAction.ApplySettings; }
            if (new Rectangle(mx + 335, my + 68, 36, 28).Contains(pt)) { s.MasterVolume = Math.Min(100, s.MasterVolume + 10); return MainMenuAction.ApplySettings; }

            if (new Rectangle(mx + 225, my + 108, 36, 28).Contains(pt)) { s.MusicVolume = Math.Max(0, s.MusicVolume - 10); return MainMenuAction.ApplySettings; }
            if (new Rectangle(mx + 335, my + 108, 36, 28).Contains(pt)) { s.MusicVolume = Math.Min(100, s.MusicVolume + 10); return MainMenuAction.ApplySettings; }

            if (new Rectangle(mx + 225, my + 148, 36, 28).Contains(pt)) { s.SfxVolume = Math.Max(0, s.SfxVolume - 10); return MainMenuAction.ApplySettings; }
            if (new Rectangle(mx + 335, my + 148, 36, 28).Contains(pt)) { s.SfxVolume = Math.Min(100, s.SfxVolume + 10); return MainMenuAction.ApplySettings; }

            if (new Rectangle(mx + 225, my + 188, 36, 28).Contains(pt)) { s.AnimalVolume = Math.Max(0, s.AnimalVolume - 10); return MainMenuAction.ApplySettings; }
            if (new Rectangle(mx + 335, my + 188, 36, 28).Contains(pt)) { s.AnimalVolume = Math.Min(100, s.AnimalVolume + 10); return MainMenuAction.ApplySettings; }

            if (new Rectangle(mx + 225, my + 228, 36, 28).Contains(pt)) { s.NatureVolume = Math.Max(0, s.NatureVolume - 10); return MainMenuAction.ApplySettings; }
            if (new Rectangle(mx + 335, my + 228, 36, 28).Contains(pt)) { s.NatureVolume = Math.Min(100, s.NatureVolume + 10); return MainMenuAction.ApplySettings; }

            if (new Rectangle(mx + 225, my + 268, 36, 28).Contains(pt)) { s.AmbienceVolume = Math.Max(0, s.AmbienceVolume - 10); return MainMenuAction.ApplySettings; }
            if (new Rectangle(mx + 335, my + 268, 36, 28).Contains(pt)) { s.AmbienceVolume = Math.Min(100, s.AmbienceVolume + 10); return MainMenuAction.ApplySettings; }

            if (new Rectangle(mx + 225, my + 324, 146, 30).Contains(pt)) { s.ResolutionIndex = (s.ResolutionIndex + 1) % 3; return MainMenuAction.ApplySettings; }
            if (new Rectangle(mx + 225, my + 370, 146, 30).Contains(pt)) { s.Fullscreen = !s.Fullscreen; return MainMenuAction.ApplySettings; }
            if (new Rectangle(mx + 225, my + 416, 146, 30).Contains(pt))
            {
                if (s.GameSpeed < 0.9f) s.GameSpeed = 1.0f;
                else if (s.GameSpeed < 1.4f) s.GameSpeed = 1.5f;
                else if (s.GameSpeed < 1.9f) s.GameSpeed = 2.0f;
                else s.GameSpeed = 0.5f;
                return MainMenuAction.ApplySettings;
            }

            int rx = mx + 445;
            if (new Rectangle(rx + 215, my + 74, 155, 30).Contains(pt)) { s.ScrollZoomEnabled = !s.ScrollZoomEnabled; return MainMenuAction.ApplySettings; }
            if (new Rectangle(rx + 215, my + 120, 155, 30).Contains(pt))
            {
                s.ZoomSensitivity = s.ZoomSensitivity < 0.09f ? 0.10f : (s.ZoomSensitivity < 0.14f ? 0.15f : (s.ZoomSensitivity < 0.22f ? 0.25f : 0.05f));
                return MainMenuAction.ApplySettings;
            }
            if (new Rectangle(rx + 215, my + 166, 155, 30).Contains(pt))
            {
                s.MinZoom = s.MinZoom < 0.65f ? 0.75f : (s.MinZoom < 0.90f ? 1.0f : 0.5f);
                return MainMenuAction.ApplySettings;
            }
            if (new Rectangle(rx + 215, my + 212, 155, 30).Contains(pt))
            {
                s.MaxZoom = s.MaxZoom < 1.9f ? 2.0f : (s.MaxZoom < 2.4f ? 2.5f : (s.MaxZoom < 2.9f ? 3.0f : 1.5f));
                return MainMenuAction.ApplySettings;
            }
            if (new Rectangle(rx + 215, my + 258, 155, 30).Contains(pt))
            {
                s.ZoomSmoothSpeed = s.ZoomSmoothSpeed < 7f ? 10.0f : (s.ZoomSmoothSpeed < 13f ? 16.0f : 5.0f);
                return MainMenuAction.ApplySettings;
            }
            if (new Rectangle(rx + 215, my + 304, 155, 30).Contains(pt)) { s.ShowZoomIndicator = !s.ShowZoomIndicator; return MainMenuAction.ApplySettings; }
            if (new Rectangle(rx + 15, my + 356, 355, 34).Contains(pt))
            {
                if (onResetZoom != null) onResetZoom();
                return MainMenuAction.ApplySettings;
            }
            if (new Rectangle(rx + 215, my + 402, 155, 30).Contains(pt))
            {
                s.AutoAttackEnabled = !s.AutoAttackEnabled;
                return MainMenuAction.ApplySettings;
            }
            return MainMenuAction.None;
        }

        public void Draw(Graphics g, int w, int h, GameSettings settings, Image titleBg = null, float elapsedSeconds = 0f)
        {
            // 1. Original Amazonian Pixel-Art Illustration Background (NEVER the farm tilemap!)
            InterpolationMode prevInterp = g.InterpolationMode;
            g.InterpolationMode = InterpolationMode.NearestNeighbor;
            if (titleBg != null)
            {
                g.DrawImage(titleBg, new Rectangle(0, 0, w, h));
            }
            else
            {
                using (Brush skyB = new SolidBrush(Color.FromArgb(34, 62, 74)))
                    g.FillRectangle(skyB, 0, 0, w, h);
            }
            g.InterpolationMode = prevInterp;

            // 2. Subtle Live Environmental Animations on the Amazonian Landscape
            DrawTitleScreenAmbientAnimations(g, w, h, elapsedSeconds);

            int cx = w / 2;

            if (CurrentScreen == MainMenuScreen.Home)
            {
                // 3. When using the Gemini pixel-art title background (which already features the integrated
                //    carved wood & vine "VILA YACANTO" logo), keep the upper-center clear! Fallback plaque only if titleBg is null.
                if (titleBg == null)
                    DrawArtisanalLogoPlaque(g, cx, Math.Max(24, h / 2 - 220), elapsedSeconds);

                // 4. Main Menu Buttons with Normal, Hover, Selected, and Pressed States
                using (Font btnF = new Font("Segoe UI", 11.2f, FontStyle.Bold))
                {
                    Color[] baseCols =
                    {
                        Color.FromArgb(54, 132, 68),   // Novo Jogo (Verde Floresta)
                        Color.FromArgb(56, 108, 146),  // Carregar Jogo (Azul Rio)
                        Color.FromArgb(74, 118, 56),   // Manual de Instruções (Verde Musgo)
                        Color.FromArgb(148, 102, 42),  // Configurações (Ocre Madeira)
                        Color.FromArgb(118, 76, 48),   // Créditos (Marrom Castanheira)
                        Color.FromArgb(156, 52, 44)    // Sair (Vermelho Urucum)
                    };

                    for (int i = 0; i < HomeButtonLabels.Length; i++)
                    {
                        Rectangle br = GetHomeButtonRect(w, h, i);
                        bool isHov = (i == HoveredButtonIndex);
                        bool isSel = (i == SelectedButtonIndex);
                        bool isPrs = (i == PressedButtonIndex);

                        if (isPrs) br.Offset(0, 2);
                        Color col = baseCols[i % baseCols.Length];
                        if (isHov || isSel)
                        {
                            col = Color.FromArgb(
                                Math.Min(255, col.R + 28),
                                Math.Min(255, col.G + 28),
                                Math.Min(255, col.B + 20));
                        }

                        string lbl = (isHov || isSel) ? ("🌿 " + HomeButtonLabels[i] + " 🌿") : HomeButtonLabels[i];
                        PixelArtTheme.DrawWoodButton(g, br, lbl, col, btnF);
                        if (isHov || isSel)
                        {
                            using (Pen selP = new Pen(PixelArtTheme.GoldHighlight, 2f))
                                g.DrawRectangle(selP, br.X + 1, br.Y + 1, br.Width - 2, br.Height - 2);
                        }
                    }
                }
                PressedButtonIndex = -1;
            }
            else if (CurrentScreen == MainMenuScreen.LoadList)
            {
                DrawLoadListPanel(g, w, h);
            }
            else if (CurrentScreen == MainMenuScreen.Settings)
            {
                DrawSettingsPanel(g, w, h, settings);
            }
            else if (CurrentScreen == MainMenuScreen.Credits)
            {
                DrawCreditsPanel(g, w, h);
            }
        }

        private static void DrawTitleScreenAmbientAnimations(Graphics g, int w, int h, float t)
        {
            // 1. Animated birds gliding across the golden Amazonian sky
            using (Pen birdP = new Pen(Color.FromArgb(215, 36, 24, 18), 2f))
            {
                for (int b = 0; b < 5; b++)
                {
                    float bx = ((t * (28f + b * 6f) + b * 190f) % (w + 120)) - 60;
                    float by = 58 + b * 22 + (float)Math.Sin(t * 2.5f + b) * 8f;
                    int wing = (int)(Math.Sin(t * 7.5f + b * 1.4f) * 5f);
                    g.DrawLine(birdP, bx - 7, by - wing, bx, by);
                    g.DrawLine(birdP, bx, by, bx + 7, by - wing);
                }
            }

            // 2. Shimmering water ripples on the winding river
            using (Brush glintB = new SolidBrush(Color.FromArgb(165, 252, 224, 126)))
            {
                for (int r = 0; r < 10; r++)
                {
                    float ry = h * 0.56f + (r * 24f);
                    float rx = w * 0.44f - r * 14f + (float)Math.Sin(t * 2.2f + r) * 26f;
                    int gw = 10 + (int)(Math.Sin(t * 3.8f + r) * 6f);
                    if (gw > 2)
                        g.FillRectangle(glintB, rx, ry, gw, 3);
                }
            }

            // 3. Floating golden sunbeam particles & swaying canopy leaves
            using (Brush lightP = new SolidBrush(Color.FromArgb(175, 255, 238, 142)))
            using (Brush leafB = new SolidBrush(PixelArtTheme.LeafMidGreen))
            {
                for (int p = 0; p < 18; p++)
                {
                    float px = ((p * 97 + (float)Math.Sin(t * 1.1f + p) * 28f) % w);
                    if (px < 0) px += w;
                    float py = 90 + ((p * 61 + t * 14f) % (h - 140));
                    g.FillEllipse(lightP, px, py, 4, 4);
                }

                // Subtle swaying leaves on left and right foreground tree canopies
                int sway = (int)(Math.Sin(t * 2.0f) * 5f);
                g.FillEllipse(leafB, 28 + sway, 82, 14, 8);
                g.FillEllipse(leafB, w - 46 - sway, 86, 14, 8);
            }
        }

        private static void DrawArtisanalLogoPlaque(Graphics g, int cx, int topY, float t)
        {
            Rectangle plaque = new Rectangle(cx - 290, topY, 580, 148);
            PixelArtTheme.DrawRoundedVineWoodPanel(g, plaque, false, true);

            using (Font logoF = new Font("Segoe UI", 36f, FontStyle.Bold))
            using (Font subF = new Font("Segoe UI", 10.5f, FontStyle.Bold))
            using (Brush shadowB = new SolidBrush(Color.FromArgb(24, 14, 8)))
            using (Brush woodB = new SolidBrush(Color.FromArgb(142, 84, 38)))
            using (Brush goldB = new SolidBrush(Color.FromArgb(248, 206, 64)))
            using (Brush leafB = new SolidBrush(PixelArtTheme.LeafLightGreen))
            using (Brush creamB = new SolidBrush(PixelArtTheme.CreamText))
            {
                string title = "VILA YACANTO";
                SizeF ts = g.MeasureString(title, logoF);
                float tx = cx - ts.Width / 2f;
                float ty = topY + 18;

                // 3D Carved Wood & Golden-Ochre Lettering with Botanical Flourishes
                g.DrawString(title, logoF, shadowB, tx + 4, ty + 4);
                g.DrawString(title, logoF, woodB, tx + 2, ty + 2);
                g.DrawString(title, logoF, goldB, tx, ty);

                // Small leaves sprouting from the carved letters
                g.FillEllipse(leafB, tx + 16, ty + 8, 9, 5);
                g.FillEllipse(leafB, tx + ts.Width - 26, ty + 10, 9, 5);
                g.FillEllipse(leafB, cx - 4, ty + 6, 8, 4);

                string sub = "🌿 VIDA RURAL, FLORESTA AMAZÔNICA & MISTÉRIO DO P-32 🌿";
                SizeF ss = g.MeasureString(sub, subF);
                g.DrawString(sub, subF, shadowB, cx - ss.Width / 2f + 1, topY + 105);
                g.DrawString(sub, subF, creamB, cx - ss.Width / 2f, topY + 104);
            }
        }

        private void DrawCreditsPanel(Graphics g, int w, int h)
        {
            int mx = (w - 680) / 2;
            int my = (h - 440) / 2;
            Rectangle box = new Rectangle(mx, my, 680, 440);
            AmazonianDialogueBox.DrawOrnateFrame(g, box, null);

            using (Font tf = new Font("Segoe UI", 14f, FontStyle.Bold))
            using (Font bf = new Font("Segoe UI", 10f, FontStyle.Bold))
            using (Font sf = new Font("Segoe UI", 9.2f, FontStyle.Regular))
            {
                g.DrawString("🌿 CRÉDITOS — VILA YACANTO 🌿", tf, Brushes.Gold, mx + 26, my + 20);
                DrawMenuButton(g, new Rectangle(mx + 624, my + 16, 36, 28), "X", Color.Crimson, bf);

                string[] lines =
                {
                    "DIREÇÃO, CONCEITO E UNIVERSO DE VILA YACANTO:",
                    "• Ambientação Rural e Floresta Amazônica Brasileira",
                    "• Elenco Jogável e Moradores: Lanita, Elisa, Luan, Danilo, Wagner e Ytalo",
                    "• Comunidade de Vila Yacanto: Antônio, Bastião, Dom Ramiro, Helena,",
                    "  Velho Mateus, Gael, Clara, Seu Bento, Dona Rosa, Tiago e Zé Viajante",
                    "",
                    "SISTEMAS E IDENTIDADE ARTÍSTICA:",
                    "• Pixel Art 16-Bit Padronizada, Construção Modular Amazônica e 6 Madeiras Regionais",
                    "• Conservação Ética do Pau-Brasil, Fauna Nativa, Pesca de 20 Espécies e Áudio Espacial",
                    "• Interface Artesanal em Madeira, Pergaminho, Vinhas e Folhas Amazônicas"
                };

                int ly = my + 64;
                for (int i = 0; i < lines.Length; i++)
                {
                    bool isHdr = lines[i].EndsWith(":");
                    g.DrawString(lines[i], isHdr ? bf : sf, isHdr ? Brushes.Gold : Brushes.WhiteSmoke, mx + 32, ly);
                    ly += isHdr ? 28 : 24;
                }

                DrawMenuButton(g, new Rectangle(mx + 240, my + 376, 200, 42), "VOLTAR AO MENU", Color.SeaGreen, bf);
            }
        }

        private void DrawLoadListPanel(Graphics g, int w, int h)
        {
            int mx = (w - 640) / 2;
            int my = (h - 420) / 2;
            using (Brush rowBg = new SolidBrush(Color.FromArgb(210, 48, 34, 22)))
            using (Font tf = new Font("Segoe UI", 13.5f, FontStyle.Bold))
            using (Font rf = new Font("Segoe UI", 10f, FontStyle.Bold))
            using (Font sf = new Font("Segoe UI", 9f, FontStyle.Regular))
            {
                AmazonianDialogueBox.DrawOrnateFrame(g, new Rectangle(mx, my, 640, 420), null);
                g.DrawString("CARREGAR PARTIDA SALVA — VILA YACANTO", tf, Brushes.Gold, mx + 26, my + 18);
                DrawMenuButton(g, new Rectangle(mx + 585, my + 16, 36, 28), "X", Color.Crimson, rf);

                if (CachedSlots.Count == 0)
                {
                    g.DrawString("Nenhuma partida salva foi encontrada ainda.\nClique em 'NOVO JOGO' no menu inicial para começar sua jornada!",
                        rf, Brushes.LightGray, mx + 60, my + 160);
                }
                else
                {
                    for (int i = 0; i < CachedSlots.Count && i < 4; i++)
                    {
                        SaveSlotSummary sl = CachedSlots[i];
                        int ry = my + 72 + i * 64;
                        g.FillRectangle(rowBg, mx + 24, ry, 592, 54);
                        g.DrawRectangle(Pens.Gold, mx + 24, ry, 592, 54);
                        g.DrawString(sl.DisplayName, rf, Brushes.Gold, mx + 36, ry + 6);
                        string meta = string.Format("Dia {0:00} • {1} • Ano {2}  |  Tempo: {3}  |  {4} Ouro",
                            sl.Day, sl.SeasonName, sl.Year, sl.FormattedPlayTime, sl.Gold);
                        g.DrawString(meta, sf, Brushes.White, mx + 36, ry + 28);
                        DrawMenuButton(g, new Rectangle(mx + 470, ry + 6, 140, 42), "CARREGAR", Color.SeaGreen, rf);
                    }
                }
                DrawMenuButton(g, new Rectangle(mx + 220, my + 360, 200, 40), "VOLTAR", Color.SaddleBrown, rf);
            }
        }

        public static void DrawSettingsPanel(Graphics g, int w, int h, GameSettings s)
        {
            Rectangle panel = GetSettingsPanelBounds(w, h);
            int mx = panel.X;
            int my = panel.Y;
            TextScaleManager.ApplyFromSettings(s);

            using (Font tf = TextScaleManager.CreateScaledFont("Segoe UI", 12.5f, FontStyle.Bold, "settings_title"))
            using (Font rf = new Font("Segoe UI", 9.2f, FontStyle.Bold))
            using (Font previewF = TextScaleManager.CreateScaledFont("Segoe UI", 10.2f, FontStyle.Regular, "settings_preview"))
            {
                AmazonianDialogueBox.DrawOrnateFrame(g, panel, null);
                g.DrawString("CONFIGURAÇÕES — VILA YACANTO", tf, Brushes.Gold, mx + 26, my + 16);
                DrawMenuButton(g, new Rectangle(mx + panel.Width - 54, my + 16, 36, 28), "X", Color.Crimson, rf);

                DrawVolumeRow(g, mx, my + 68, "Volume Geral:", s.MasterVolume, rf);
                DrawVolumeRow(g, mx, my + 108, "Volume Música:", s.MusicVolume, rf);
                DrawVolumeRow(g, mx, my + 148, "Volume Efeitos:", s.SfxVolume, rf);
                DrawVolumeRow(g, mx, my + 188, "Volume Animais:", s.AnimalVolume, rf);
                DrawVolumeRow(g, mx, my + 228, "Volume Natureza:", s.NatureVolume, rf);
                DrawVolumeRow(g, mx, my + 268, "Volume Ambiente:", s.AmbienceVolume, rf);

                g.DrawString("Resolução:", rf, Brushes.White, mx + 28, my + 330);
                DrawMenuButton(g, new Rectangle(mx + 225, my + 324, 146, 30), s.GetResolutionLabel(), Color.SteelBlue, rf);

                g.DrawString("Modo de Tela:", rf, Brushes.White, mx + 28, my + 376);
                DrawMenuButton(g, new Rectangle(mx + 225, my + 370, 146, 30), s.Fullscreen ? "TELA CHEIA" : "MODO JANELA", s.Fullscreen ? Color.SeaGreen : Color.DimGray, rf);

                g.DrawString("Velocidade Relógio:", rf, Brushes.White, mx + 28, my + 422);
                DrawMenuButton(g, new Rectangle(mx + 225, my + 416, 146, 30), string.Format("{0:0.0}x", s.GameSpeed), Color.DarkGoldenrod, rf);

                int rx = mx + 445;
                g.DrawString("CÂMERA E CONTROLE DE ZOOM (+ / -)", rf, Brushes.Gold, rx + 15, my + 44);

                g.DrawString("Botões de Zoom (+ / -):", rf, Brushes.White, rx + 15, my + 80);
                DrawMenuButton(g, new Rectangle(rx + 215, my + 74, 155, 30), "ATIVADOS NA HUD", Color.SeaGreen, rf);

                g.DrawString("Passo do Zoom:", rf, Brushes.White, rx + 15, my + 126);
                DrawMenuButton(g, new Rectangle(rx + 215, my + 120, 155, 30), string.Format("{0:0.00}x", s.ZoomSensitivity), Color.SteelBlue, rf);

                g.DrawString("Zoom Mínimo (Afastar):", rf, Brushes.White, rx + 15, my + 172);
                DrawMenuButton(g, new Rectangle(rx + 215, my + 166, 155, 30), string.Format("{0:0.00}x", s.MinZoom), Color.SteelBlue, rf);

                g.DrawString("Zoom Máximo (Aproximar):", rf, Brushes.White, rx + 15, my + 218);
                DrawMenuButton(g, new Rectangle(rx + 215, my + 212, 155, 30), string.Format("{0:0.00}x", s.MaxZoom), Color.SteelBlue, rf);

                g.DrawString("Suavização do Zoom:", rf, Brushes.White, rx + 15, my + 264);
                DrawMenuButton(g, new Rectangle(rx + 215, my + 258, 155, 30), string.Format("{0:0}", s.ZoomSmoothSpeed), Color.DarkGoldenrod, rf);

                g.DrawString("Indicador de Zoom:", rf, Brushes.White, rx + 15, my + 310);
                DrawMenuButton(g, new Rectangle(rx + 215, my + 304, 155, 30), s.ShowZoomIndicator ? "VISÍVEL" : "OCULTO", s.ShowZoomIndicator ? Color.SeaGreen : Color.DimGray, rf);

                DrawMenuButton(g, new Rectangle(rx + 15, my + 356, 355, 34), "RESTAURAR ZOOM PADRÃO (1,0x)", Color.SaddleBrown, rf);
                g.DrawString("ATAQUE AUTOMÁTICO:", rf, Brushes.White, rx + 15, my + 408);
                DrawMenuButton(g, new Rectangle(rx + 215, my + 402, 155, 30), s.AutoAttackEnabled ? "ATIVADO" : "DESATIVADO", s.AutoAttackEnabled ? Color.SeaGreen : Color.DimGray, rf);

                // =============================================================
                // SEÇÃO ACESSIBILIDADE — TAMANHO DOS TEXTOS + PRÉ-VISUALIZAÇÃO
                // =============================================================
                using (Pen divPen = new Pen(Color.FromArgb(145, 198, 152, 66), 1.5f))
                    g.DrawLine(divPen, mx + 26, my + 454, panel.Right - 26, my + 454);

                TextSizePreset activePreset = TextScaleManager.CurrentPreset;
                g.DrawString(string.Format("ACESSIBILIDADE — TAMANHO DOS TEXTOS ({0} • {1})",
                    TextScaleManager.GetPresetLabel(activePreset),
                    TextScaleManager.GetPresetMultiplierText(activePreset)),
                    rf, Brushes.Gold, mx + 28, my + 460);

                for (int i = 0; i < 4; i++)
                {
                    TextSizePreset p = (TextSizePreset)i;
                    Rectangle br = GetTextSizeButtonRect(panel, i);
                    bool selected = (activePreset == p);
                    string lbl = string.Format("{0} ({1})", TextScaleManager.GetPresetLabel(p), TextScaleManager.GetPresetMultiplierText(p));
                    DrawMenuButton(g, br, lbl, selected ? Color.SeaGreen : Color.FromArgb(72, 56, 42), rf);
                    if (selected)
                    {
                        using (Pen selPen = new Pen(Color.Gold, 2.2f))
                            g.DrawRectangle(selPen, br);
                    }
                }

                // Pré-visualização imediata em tempo real
                Rectangle previewBox = new Rectangle(mx + 28, my + 518, panel.Width - 56, Math.Max(48, panel.Bottom - (my + 518) - 58));
                using (Brush pbg = new SolidBrush(Color.FromArgb(205, 22, 16, 12)))
                using (Pen pbd = new Pen(Color.FromArgb(175, 198, 152, 66), 1.4f))
                {
                    g.FillRectangle(pbg, previewBox);
                    g.DrawRectangle(pbd, previewBox);
                }
                RectangleF previewTextRect = new RectangleF(previewBox.X + 12, previewBox.Y + 6, previewBox.Width - 24, previewBox.Height - 10);
                g.DrawString(TextScaleManager.PreviewSampleText, previewF, Brushes.WhiteSmoke, previewTextRect);

                DrawMenuButton(g, new Rectangle(mx + (panel.Width - 200) / 2, panel.Bottom - 50, 200, 38), "SALVAR E VOLTAR", Color.SeaGreen, rf);
            }
        }

        private static void DrawVolumeRow(Graphics g, int mx, int ry, string label, int value, Font rf)
        {
            g.DrawString(label, rf, Brushes.White, mx + 28, ry + 5);
            DrawMenuButton(g, new Rectangle(mx + 225, ry, 36, 28), "-", Color.SaddleBrown, rf);
            g.DrawString(value + "%", rf, Brushes.Gold, mx + 274, ry + 5);
            DrawMenuButton(g, new Rectangle(mx + 335, ry, 36, 28), "+", Color.SeaGreen, rf);
        }

        public static void DrawMenuButton(Graphics g, Rectangle r, string text, Color fill, Font f)
        {
            PixelArtTheme.DrawWoodButton(g, r, text, fill, f);
        }
    }
}
