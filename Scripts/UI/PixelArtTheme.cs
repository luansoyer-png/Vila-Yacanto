using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace VilaYacanto.UI
{
    /// <summary>
    /// Identidade Visual Oficial Arredondada, Natural e Ornamentada de Vila Yacanto.
    /// Inspirada em quadros artesanais de madeira trabalhada, papel envelhecido, vinhas entrelaçadas,
    /// ramos nos cantos e folhas amazônicas, mantendo nitidez de pixel art.
    /// </summary>
    public static class PixelArtTheme
    {
        // Paleta Amazônica Terrosa, Madeira, Pergaminho (referência painel inventario.jpg & arte para icones.jpg) e Vegetação
        public static readonly Color OutlineDark        = Color.FromArgb(30, 18, 12);    // #1E120C
        public static readonly Color WoodFrameDark      = Color.FromArgb(62, 37, 21);    // #3E2515
        public static readonly Color WoodFrameMid       = Color.FromArgb(106, 66, 36);   // #6A4224
        public static readonly Color WoodFrameLight     = Color.FromArgb(174, 118, 64);  // #AE7640 (bronze/madeira dourada)
        public static readonly Color PanelInterior      = Color.FromArgb(246, 54, 36, 23); // Madeira artesanal profunda
        public static readonly Color SubPanelFill       = Color.FromArgb(240, 74, 52, 34); // Pergaminho/madeira interno quente
        public static readonly Color ParchmentFill      = Color.FromArgb(246, 226, 207, 168); // Pergaminho claro (painel inventario.jpg)
        public static readonly Color ParchmentShade     = Color.FromArgb(246, 203, 177, 130); // Sombra do pergaminho
        public static readonly Color SlotFill           = Color.FromArgb(240, 78, 54, 35);
        public static readonly Color SlotSelected       = Color.FromArgb(248, 136, 94, 40);
        public static readonly Color GoldHighlight      = Color.FromArgb(244, 200, 62);  // Ouro artesanal
        public static readonly Color EarthRedAccent     = Color.FromArgb(196, 66, 48);   // Vermelho-terra / Urucum
        public static readonly Color CreamText          = Color.FromArgb(248, 238, 212); // Creme legível
        public static readonly Color DarkInkText        = Color.FromArgb(40, 24, 15);    // Tinta escura em pergaminho
        public static readonly Color WarmAccent         = Color.FromArgb(232, 182, 92);

        // Tons de Vegetação, Vinhas e Folhas Amazônicas
        public static readonly Color VineDarkGreen      = Color.FromArgb(34, 78, 36);    // #224E24
        public static readonly Color LeafMidGreen       = Color.FromArgb(64, 136, 56);   // #408838
        public static readonly Color LeafLightGreen     = Color.FromArgb(108, 184, 78);  // #6CB84E
        public static readonly Color BranchBrown        = Color.FromArgb(112, 68, 38);   // #704426

        // Cores Oficiais das 4 Necessidades de Sobrevivência (Vida, Energia, Fome, Sede)
        public static readonly Color HealthRed          = Color.FromArgb(218, 52, 48);   // Vida (Vermelho)
        public static readonly Color EnergyLime         = Color.FromArgb(184, 222, 56);  // Energia (Verde-Amarelado)
        public static readonly Color HungerAmber        = Color.FromArgb(238, 148, 38);  // Fome (Laranja)
        public static readonly Color ThirstBlue         = Color.FromArgb(48, 158, 232);  // Sede (Azul)

        public static GraphicsPath CreateRoundedPath(Rectangle r, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            int rad = Math.Max(2, Math.Min(radius, Math.Min(r.Width, r.Height) / 2 - 1));
            int d = rad * 2;
            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        public static void DrawWoodPanel(Graphics g, Rectangle r, bool isInset = false)
        {
            DrawRoundedVineWoodPanel(g, r, isInset, !isInset && r.Width >= 110 && r.Height >= 30);
        }

        public static void DrawRoundedVineWoodPanel(Graphics g, Rectangle r, bool isInset = false, bool drawVinesAndLeaves = true)
        {
            if (r.Width < 8 || r.Height < 8) return;
            SmoothingMode prevSmooth = g.SmoothingMode;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int radius = isInset ? 10 : (r.Height <= 42 ? 12 : 16);
            Rectangle inner1 = new Rectangle(r.X + 3, r.Y + 3, r.Width - 6, r.Height - 6);
            Rectangle inner2 = new Rectangle(r.X + 6, r.Y + 6, r.Width - 12, r.Height - 12);

            // 1. Sombra suave projetada abaixo do quadro arredondado
            if (!isInset)
            {
                Rectangle shRect = new Rectangle(r.X + 2, r.Y + 4, r.Width, r.Height);
                using (GraphicsPath shPath = CreateRoundedPath(shRect, radius))
                using (Brush shBrush = new SolidBrush(Color.FromArgb(95, 10, 8, 6)))
                {
                    g.FillPath(shBrush, shPath);
                }
            }

            // 2. Corpo arredondado de madeira trabalhada e textura interna sutil
            using (GraphicsPath outerPath = CreateRoundedPath(r, radius))
            using (GraphicsPath midPath = CreateRoundedPath(inner1, Math.Max(4, radius - 2)))
            using (GraphicsPath inPath = CreateRoundedPath(inner2, Math.Max(3, radius - 4)))
            using (Brush fill = new SolidBrush(isInset ? SubPanelFill : PanelInterior))
            using (Pen pOuter = new Pen(OutlineDark, 2.5f))
            using (Pen pWoodMid = new Pen(WoodFrameMid, 3.5f))
            using (Pen pWoodLight = new Pen(WoodFrameLight, 1.8f))
            using (Pen pWoodDark = new Pen(WoodFrameDark, 1.8f))
            {
                g.FillPath(fill, outerPath);

                // Veios horizontais sutis de madeira/papel artesanal
                using (Pen grainPen = new Pen(Color.FromArgb(28, 152, 98, 56), 1f))
                {
                    for (int gy = r.Y + 12; gy < r.Bottom - 12; gy += 8)
                        g.DrawLine(grainPen, r.X + 12, gy, r.Right - 12, gy);
                }

                g.DrawPath(pWoodMid, midPath);
                g.DrawPath(pWoodLight, inPath);
                g.DrawPath(pOuter, outerPath);
            }

            // 3. Vinhas entrelaçadas, ramos nas extremidades e pequenas folhas amazônicas integradas à moldura
            if (drawVinesAndLeaves)
            {
                DrawOrganicVinesAndCornerLeaves(g, r, radius);
            }

            g.SmoothingMode = prevSmooth;
        }

        public static void DrawOrganicVinesAndCornerLeaves(Graphics g, Rectangle r, int radius)
        {
            using (Pen vineDark = new Pen(VineDarkGreen, 2.2f))
            using (Pen vineMid = new Pen(LeafMidGreen, 1.5f))
            using (Pen branchPen = new Pen(BranchBrown, 2.2f))
            using (Brush leafMidB = new SolidBrush(LeafMidGreen))
            using (Brush leafHiB = new SolidBrush(LeafLightGreen))
            using (Brush leafDkB = new SolidBrush(VineDarkGreen))
            using (Brush budGold = new SolidBrush(GoldHighlight))
            using (Brush budRed = new SolidBrush(EarthRedAccent))
            {
                // Vinhas sinuosas percorrendo a borda superior e inferior
                int step = 36;
                for (int x = r.X + 22; x < r.Right - 36; x += step)
                {
                    // Vinha superior
                    g.DrawBezier(vineDark,
                        new Point(x, r.Y + 3),
                        new Point(x + 10, r.Y + 1),
                        new Point(x + 20, r.Y + 6),
                        new Point(x + 32, r.Y + 3));
                    DrawSmallLeafCluster(g, x + 14, r.Y + 3, 1, leafDkB, leafMidB, leafHiB);

                    if ((x / step) % 2 == 0)
                        g.FillEllipse(budGold, x + 26, r.Y + 2, 4, 4);
                    else
                        g.FillEllipse(budRed, x + 26, r.Y + 2, 4, 4);

                    // Vinha inferior
                    if (r.Height >= 64)
                    {
                        g.DrawBezier(vineDark,
                            new Point(x, r.Bottom - 4),
                            new Point(x + 12, r.Bottom - 2),
                            new Point(x + 22, r.Bottom - 7),
                            new Point(x + 32, r.Bottom - 4));
                        DrawSmallLeafCluster(g, x + 16, r.Bottom - 5, -1, leafDkB, leafMidB, leafHiB);
                    }
                }

                // Ramos orgânicos e folhas nos 4 cantos arredondados
                DrawCornerBranchAndLeaves(g, r.X + 6, r.Y + 6, 1, 1, branchPen, leafDkB, leafMidB, leafHiB, budGold, budRed);
                DrawCornerBranchAndLeaves(g, r.Right - 6, r.Y + 6, -1, 1, branchPen, leafDkB, leafMidB, leafHiB, budGold, budRed);
                if (r.Height >= 52)
                {
                    DrawCornerBranchAndLeaves(g, r.X + 6, r.Bottom - 6, 1, -1, branchPen, leafDkB, leafMidB, leafHiB, budGold, budRed);
                    DrawCornerBranchAndLeaves(g, r.Right - 6, r.Bottom - 6, -1, -1, branchPen, leafDkB, leafMidB, leafHiB, budGold, budRed);
                }
            }
        }

        private static void DrawCornerBranchAndLeaves(
            Graphics g, int cx, int cy, int dirX, int dirY,
            Pen branchPen, Brush leafDk, Brush leafMid, Brush leafHi, Brush budGold, Brush budRed)
        {
            // Pequeno ramo curvado acompanhando o canto arredondado
            g.DrawLine(branchPen, cx, cy + dirY * 10, cx + dirX * 4, cy + dirY * 3);
            g.DrawLine(branchPen, cx + dirX * 4, cy + dirY * 3, cx + dirX * 14, cy + dirY * 1);

            // Par de folhas tropicais no canto
            Point[] leaf1 =
            {
                new Point(cx + dirX * 4, cy + dirY * 2),
                new Point(cx + dirX * 11, cy - dirY * 2),
                new Point(cx + dirX * 15, cy + dirY * 2),
                new Point(cx + dirX * 9, cy + dirY * 5)
            };
            g.FillPolygon(leafMid, leaf1);
            g.FillRectangle(leafHi, cx + dirX * 8, cy + dirY * 1, 3, 2);

            Point[] leaf2 =
            {
                new Point(cx + dirX * 1, cy + dirY * 5),
                new Point(cx - dirX * 2, cy + dirY * 11),
                new Point(cx + dirX * 2, cy + dirY * 14),
                new Point(cx + dirX * 5, cy + dirY * 8)
            };
            g.FillPolygon(leafDk, leaf2);
            g.FillEllipse(budRed, cx + dirX * 3 - 2, cy + dirY * 3 - 2, 4, 4);
            g.FillEllipse(budGold, cx + dirX * 13 - 2, cy + dirY * 2 - 2, 3, 3);
        }

        private static void DrawSmallLeafCluster(Graphics g, int x, int y, int dirY, Brush dk, Brush mid, Brush hi)
        {
            Point[] pts =
            {
                new Point(x - 5, y),
                new Point(x, y - 4 * dirY),
                new Point(x + 6, y),
                new Point(x, y + 3 * dirY)
            };
            g.FillPolygon(mid, pts);
            g.FillRectangle(hi, x - 1, y - (dirY > 0 ? 2 : 0), 3, 2);
        }

        public static void DrawWoodButton(Graphics g, Rectangle r, string text, Color baseFill, Font font)
        {
            if (r.Width < 6 || r.Height < 6) return;
            SmoothingMode prevSmooth = g.SmoothingMode;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Color light = Color.FromArgb(
                Math.Min(255, baseFill.R + 36),
                Math.Min(255, baseFill.G + 32),
                Math.Min(255, baseFill.B + 22));
            Color dark = Color.FromArgb(
                (int)(baseFill.R * 0.62f),
                (int)(baseFill.G * 0.62f),
                (int)(baseFill.B * 0.62f));

            int rad = Math.Min(9, r.Height / 3);
            Rectangle inner = new Rectangle(r.X + 2, r.Y + 2, r.Width - 4, r.Height - 4);

            using (GraphicsPath path = CreateRoundedPath(r, rad))
            using (GraphicsPath inPath = CreateRoundedPath(inner, Math.Max(3, rad - 2)))
            using (Brush b = new SolidBrush(baseFill))
            using (Pen hi = new Pen(light, 1.6f))
            using (Pen sh = new Pen(dark, 1.6f))
            using (Pen outP = new Pen(OutlineDark, 2f))
            using (Brush txtB = new SolidBrush(CreamText))
            using (Brush leafB = new SolidBrush(LeafLightGreen))
            {
                g.FillPath(b, path);
                g.DrawPath(hi, inPath);
                g.DrawPath(outP, path);

                // Pequeno broto de folha nos cantos superiores de botões maiores
                if (r.Width >= 90 && r.Height >= 26)
                {
                    g.FillEllipse(leafB, r.X + 4, r.Y + 4, 4, 3);
                    g.FillEllipse(leafB, r.Right - 8, r.Y + 4, 4, 3);
                }

                g.SmoothingMode = prevSmooth;
                SizeF sz = g.MeasureString(text, font);
                float tx = r.X + (r.Width - sz.Width) / 2f;
                float ty = r.Y + (r.Height - sz.Height) / 2f;
                g.DrawString(text, font, Brushes.Black, tx + 1, ty + 1);
                g.DrawString(text, font, txtB, tx, ty);
            }
        }

        public static void DrawSlotFrame(Graphics g, Rectangle r, bool selected)
        {
            if (r.Width < 6 || r.Height < 6) return;
            SmoothingMode prevSmooth = g.SmoothingMode;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int rad = 9;
            Rectangle inner = new Rectangle(r.X + 2, r.Y + 2, r.Width - 4, r.Height - 4);

            using (GraphicsPath path = CreateRoundedPath(r, rad))
            using (GraphicsPath inPath = CreateRoundedPath(inner, rad - 2))
            using (Brush bg = new SolidBrush(selected ? SlotSelected : SlotFill))
            using (Pen border = new Pen(selected ? GoldHighlight : WoodFrameLight, selected ? 2.4f : 1.5f))
            using (Pen outP = new Pen(OutlineDark, 1.8f))
            using (Brush leafB = new SolidBrush(selected ? LeafLightGreen : LeafMidGreen))
            {
                g.FillPath(bg, path);
                g.DrawPath(border, inPath);
                g.DrawPath(outP, path);

                // Detalhe de folha no canto do slot selecionado
                if (selected)
                {
                    g.FillEllipse(leafB, r.Right - 9, r.Y + 3, 5, 4);
                    g.FillEllipse(Brushes.Gold, r.X + 4, r.Bottom - 7, 3, 3);
                }
            }
            g.SmoothingMode = prevSmooth;
        }

        /// <summary>
        /// Desenha uma barra arredondada de necessidade de sobrevivência (0=Vida/Vermelha, 1=Fome/Amarela-Laranja, 2=Sede/Azul)
        /// com ícone próprio em pixel art, valor numérico claro e destaque sutil quando estiver baixa (<= 25%).
        /// </summary>
        /// <summary>
        /// Desenha o novo Painel Lateral Direito fixo inspirado em painel de dia.jpg, painel inventario.jpg e arte para icones.jpg:
        /// - Mostrador semicircular de Dia/Noite com Sol/Lua
        /// - Ícone de Clima (esquerda) + Relógio/Dia/Estação/Ano (centro) + Ícone de Estação (direita)
        /// - 4 Barras reais de condição (Vida, Energia, Fome, Sede) com ícones pixel art próprios (sem emojis)
        /// - Ouro, Bioma e limite diário de Pau-Brasil
        /// </summary>
        public static void DrawRightSideHudPanel(
            Graphics g,
            Rectangle panel,
            string timeText,
            string weekDayShort,
            int dayOfMonth,
            string seasonName,
            int seasonIndex,
            int year,
            int weatherIndex,
            bool isNight,
            float normalizedHour24,
            int health, int maxHealth,
            int energy, int maxEnergy,
            int hunger, int maxHunger,
            int thirst, int maxThirst,
            int gold,
            string biomeLabel,
            int pauBrasilToday, int pauBrasilMax,
            float elapsedSeconds,
            Func<string, Image> getSprite)
        {
            DrawRoundedVineWoodPanel(g, panel, false, true);

            using (Font clockF = new Font("Segoe UI", 10.5f, FontStyle.Bold))
            using (Font dayF = new Font("Segoe UI", 8.6f, FontStyle.Bold))
            using (Font smF = new Font("Segoe UI", 7.8f, FontStyle.Bold))
            {
                int cx = panel.X + panel.Width / 2;

                // 1. SEMI-CIRCULAR DAY/NIGHT SKY DIAL (painel de dia.jpg reference!)
                Rectangle dialRect = new Rectangle(cx - 46, panel.Y + 10, 92, 62);
                SmoothingMode prevSm = g.SmoothingMode;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                using (Brush skyB = new SolidBrush(isNight ? Color.FromArgb(26, 36, 86) : Color.FromArgb(104, 186, 224)))
                using (Pen goldRim = new Pen(GoldHighlight, 2.4f))
                using (Pen darkRim = new Pen(OutlineDark, 1.8f))
                {
                    g.FillPie(skyB, dialRect, 180, 180);
                    // Sun or Moon crest inside the dial
                    if (isNight)
                    {
                        g.FillEllipse(Brushes.LightYellow, cx - 10, dialRect.Y + 12, 18, 18);
                        g.FillEllipse(skyB, cx - 5, dialRect.Y + 10, 16, 16);
                        g.FillRectangle(Brushes.White, cx - 26, dialRect.Y + 14, 2, 2);
                        g.FillRectangle(Brushes.White, cx + 22, dialRect.Y + 18, 2, 2);
                    }
                    else
                    {
                        g.FillEllipse(Brushes.Gold, cx - 13, dialRect.Y + 10, 26, 26);
                        g.FillEllipse(Brushes.LightYellow, cx - 8, dialRect.Y + 15, 16, 16);
                    }
                    g.DrawArc(goldRim, dialRect, 180, 180);
                    g.DrawArc(darkRim, new Rectangle(dialRect.X - 2, dialRect.Y - 2, dialRect.Width + 4, dialRect.Height + 4), 180, 180);

                    // Top ornate pointer needle
                    Point[] ptr = { new Point(cx, dialRect.Y - 4), new Point(cx - 5, dialRect.Y + 26), new Point(cx + 5, dialRect.Y + 26) };
                    g.FillPolygon(Brushes.Goldenrod, ptr);
                    g.DrawPolygon(darkRim, ptr);
                    g.FillEllipse(Brushes.Turquoise, cx - 3, dialRect.Y - 5, 6, 6);
                }
                g.SmoothingMode = prevSm;

                // 2. THREE-COLUMN DAY WIDGET: Weather Badge (Left) + Time/Day/Year Plaques (Center) + Season Badge (Right)
                int rowY = panel.Y + 42;
                Rectangle weatherBox = new Rectangle(panel.X + 12, rowY + 8, 42, 42);
                Rectangle seasonBox  = new Rectangle(panel.Right - 54, rowY + 8, 42, 42);
                Rectangle timePlaque = new Rectangle(panel.X + 58, rowY, panel.Width - 116, 22);
                Rectangle dayPlaque  = new Rectangle(panel.X + 58, rowY + 24, panel.Width - 116, 20);
                Rectangle yearPlaque = new Rectangle(panel.X + 58, rowY + 46, panel.Width - 116, 19);

                // Weather badge (Left)
                using (Brush wb = new SolidBrush(isNight ? Color.FromArgb(46, 62, 108) : Color.FromArgb(92, 166, 204)))
                using (Pen gp = new Pen(GoldHighlight, 2f))
                using (Pen op = new Pen(OutlineDark, 1.5f))
                {
                    g.FillRectangle(wb, weatherBox);
                    g.DrawRectangle(gp, weatherBox);
                    g.DrawRectangle(op, weatherBox.X - 1, weatherBox.Y - 1, weatherBox.Width + 2, weatherBox.Height + 2);
                }
                string wKey = weatherIndex == 1 ? "UI_HUD/Icons/icon_nublado.png"
                    : (weatherIndex == 2 ? "UI_HUD/Icons/icon_chuva.png"
                    : (weatherIndex == 3 ? "UI_HUD/Icons/icon_tempestade.png"
                    : (isNight ? "UI_HUD/Icons/icon_lua.png" : "UI_HUD/Icons/icon_sol.png")));
                Image wImg = getSprite != null ? getSprite(wKey) : null;
                if (wImg != null)
                {
                    g.InterpolationMode = InterpolationMode.NearestNeighbor;
                    g.DrawImage(wImg, new Rectangle(weatherBox.X + 5, weatherBox.Y + 5, 32, 32));
                }

                // Season badge (Right)
                Color[] seasonBgs = { Color.FromArgb(78, 152, 62), Color.FromArgb(56, 164, 92), Color.FromArgb(196, 126, 42), Color.FromArgb(108, 178, 214) };
                string[] seasonKeys = { "UI_HUD/Icons/icon_primavera.png", "UI_HUD/Icons/icon_verao.png", "UI_HUD/Icons/icon_outono.png", "UI_HUD/Icons/icon_inverno.png" };
                int sIdx = Math.Max(0, Math.Min(3, seasonIndex));
                using (Brush sb = new SolidBrush(seasonBgs[sIdx]))
                using (Pen gp = new Pen(GoldHighlight, 2f))
                using (Pen op = new Pen(OutlineDark, 1.5f))
                {
                    g.FillRectangle(sb, seasonBox);
                    g.DrawRectangle(gp, seasonBox);
                    g.DrawRectangle(op, seasonBox.X - 1, seasonBox.Y - 1, seasonBox.Width + 2, seasonBox.Height + 2);
                }
                Image sImg = getSprite != null ? getSprite(seasonKeys[sIdx]) : null;
                if (sImg != null)
                {
                    g.InterpolationMode = InterpolationMode.NearestNeighbor;
                    g.DrawImage(sImg, new Rectangle(seasonBox.X + 5, seasonBox.Y + 5, 32, 32));
                }

                // Center Plaques (Time, Day, Season/Year)
                using (Brush darkPl = new SolidBrush(Color.FromArgb(98, 62, 30)))
                using (Brush parchPl = new SolidBrush(ParchmentFill))
                using (Brush amberPl = new SolidBrush(ParchmentShade))
                using (Brush inkB = new SolidBrush(DarkInkText))
                using (Pen gp = new Pen(GoldHighlight, 1.6f))
                using (Pen op = new Pen(OutlineDark, 1.2f))
                {
                    g.FillRectangle(darkPl, timePlaque); g.DrawRectangle(gp, timePlaque); g.DrawRectangle(op, timePlaque.X - 1, timePlaque.Y - 1, timePlaque.Width + 2, timePlaque.Height + 2);
                    g.FillRectangle(parchPl, dayPlaque); g.DrawRectangle(gp, dayPlaque); g.DrawRectangle(op, dayPlaque.X - 1, dayPlaque.Y - 1, dayPlaque.Width + 2, dayPlaque.Height + 2);
                    g.FillRectangle(amberPl, yearPlaque); g.DrawRectangle(gp, yearPlaque); g.DrawRectangle(op, yearPlaque.X - 1, yearPlaque.Y - 1, yearPlaque.Width + 2, yearPlaque.Height + 2);

                    StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                    g.DrawString(timeText, clockF, Brushes.White, timePlaque, sf);
                    g.DrawString(string.Format("{0}. {1:00}", weekDayShort, dayOfMonth), dayF, inkB, dayPlaque, sf);
                    g.DrawString(string.Format("{0} • Ano {1:00}", seasonName, year), smF, inkB, yearPlaque, sf);
                }

                // Divider line
                int divY = rowY + 72;
                using (Pen divP = new Pen(WoodFrameLight, 1.8f))
                    g.DrawLine(divP, panel.X + 14, divY, panel.Right - 14, divY);

                // 3. FOUR REAL-TIME SURVIVAL CONDITION BARS (Vida, Energia, Fome, Sede) with Pixel-Art PNG Icons!
                int bx = panel.X + 12;
                int bw = panel.Width - 24;
                int by = divY + 8;
                DrawConditionBarWithPngIcon(g, new Rectangle(bx, by,      bw, 22), "Vida",    health, maxHealth, HealthRed,   getSprite != null ? getSprite("UI_HUD/Icons/icon_vida.png") : null,    0, elapsedSeconds, smF);
                DrawConditionBarWithPngIcon(g, new Rectangle(bx, by + 28, bw, 22), "Energia", energy, maxEnergy, EnergyLime,  getSprite != null ? getSprite("UI_HUD/Icons/icon_energia.png") : null, 1, elapsedSeconds, smF);
                DrawConditionBarWithPngIcon(g, new Rectangle(bx, by + 56, bw, 22), "Fome",    hunger, maxHunger, HungerAmber, getSprite != null ? getSprite("UI_HUD/Icons/icon_fome.png") : null,    2, elapsedSeconds, smF);
                DrawConditionBarWithPngIcon(g, new Rectangle(bx, by + 84, bw, 22), "Sede",    thirst, maxThirst, ThirstBlue,  getSprite != null ? getSprite("UI_HUD/Icons/icon_sede.png") : null,    3, elapsedSeconds, smF);

                // 4. GOLD & BIOME / PAU-BRASIL FOOTER (with pixel-art coin & wood icons, ZERO emojis!)
                int fy = by + 114;
                using (Pen divP = new Pen(WoodFrameLight, 1.5f))
                    g.DrawLine(divP, panel.X + 14, fy - 4, panel.Right - 14, fy - 4);

                Image coinImg = getSprite != null ? getSprite("UI_HUD/Icons/icon_ouro.png") : null;
                if (coinImg != null) g.DrawImage(coinImg, new Rectangle(bx, fy, 18, 18));
                g.DrawString(string.Format("{0} Ouro", gold), dayF, Brushes.Gold, bx + 22, fy + 1);

                Image woodImg = getSprite != null ? getSprite("UI_HUD/Icons/icon_madeira.png") : null;
                if (woodImg != null) g.DrawImage(woodImg, new Rectangle(panel.Right - 90, fy, 18, 18));
                g.DrawString(string.Format("PB {0}/{1}", pauBrasilToday, pauBrasilMax), smF, Brushes.LightGoldenrodYellow, panel.Right - 70, fy + 2);

                Image mapImg = getSprite != null ? getSprite("UI_HUD/Icons/icon_mapa.png") : null;
                if (mapImg != null) g.DrawImage(mapImg, new Rectangle(bx, fy + 22, 16, 16));
                g.DrawString(biomeLabel, smF, Brushes.Wheat, bx + 20, fy + 23);
            }
        }

        private static void DrawConditionBarWithPngIcon(
            Graphics g, Rectangle r, string label, int cur, int max, Color col,
            Image iconImg, int fallbackKind, float elapsedSeconds, Font f)
        {
            int safeMax = Math.Max(1, max);
            int safeCur = Math.Max(0, Math.Min(safeMax, cur));
            float ratio = (float)safeCur / safeMax;
            bool isLow = (ratio <= 0.25f);

            if (iconImg != null)
            {
                g.InterpolationMode = InterpolationMode.NearestNeighbor;
                g.DrawImage(iconImg, new Rectangle(r.X, r.Y + 1, 20, 20));
            }
            else
            {
                DrawSurvivalIcon(g, r.X, r.Y + 2, fallbackKind, isLow, elapsedSeconds);
            }

            Rectangle track = new Rectangle(r.X + 24, r.Y + 2, r.Width - 24, r.Height - 4);
            SmoothingMode prev = g.SmoothingMode;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (GraphicsPath tp = CreateRoundedPath(track, 5))
            using (Brush bg = new SolidBrush(Color.FromArgb(228, 26, 17, 12)))
            {
                g.FillPath(bg, tp);
                int fw = (int)Math.Round((track.Width - 4) * ratio);
                if (fw > 2)
                {
                    Rectangle fr = new Rectangle(track.X + 2, track.Y + 2, fw, track.Height - 4);
                    using (GraphicsPath fp = CreateRoundedPath(fr, 4))
                    using (Brush fb = new SolidBrush(col))
                    {
                        g.FillPath(fb, fp);
                    }
                    using (Brush hi = new SolidBrush(Color.FromArgb(75, 255, 255, 255)))
                        g.FillRectangle(hi, fr.X + 2, fr.Y + 1, Math.Max(2, fr.Width - 4), Math.Max(2, fr.Height / 3));
                }
                Color bCol = isLow && ((int)(elapsedSeconds * 4f) % 2 == 0) ? Color.Gold : WoodFrameLight;
                using (Pen bp = new Pen(bCol, 1.5f))
                using (Pen op = new Pen(OutlineDark, 1.2f))
                {
                    g.DrawPath(bp, tp);
                    g.DrawPath(op, tp);
                }
            }
            g.SmoothingMode = prev;

            string txt = string.Format("{0}  {1}/{2}", label, safeCur, safeMax);
            g.DrawString(txt, f, Brushes.Black, track.X + 7, track.Y + 2);
            g.DrawString(txt, f, CreamText == Color.Empty ? Brushes.White : Brushes.White, track.X + 6, track.Y + 1);
        }

        public static void DrawSurvivalNeedBar(
            Graphics g,
            Rectangle barRect,
            string label,
            int current,
            int max,
            Color barColor,
            int iconKind,
            float elapsedSeconds,
            Font font)
        {
            int safeMax = Math.Max(1, max);
            int safeCur = Math.Max(0, Math.Min(safeMax, current));
            float ratio = (float)safeCur / safeMax;
            bool isLow = (ratio <= 0.25f);

            // Ícone próprio à esquerda da barra (20x20)
            int ix = barRect.X;
            int iy = barRect.Y + (barRect.Height - 18) / 2;
            DrawSurvivalIcon(g, ix, iy, iconKind, isLow, elapsedSeconds);

            // Trilha arredondada da barra
            Rectangle track = new Rectangle(barRect.X + 22, barRect.Y + 1, barRect.Width - 22, barRect.Height - 2);
            SmoothingMode prev = g.SmoothingMode;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            using (GraphicsPath tPath = CreateRoundedPath(track, 6))
            using (Brush tBg = new SolidBrush(Color.FromArgb(220, 22, 14, 10)))
            {
                g.FillPath(tBg, tPath);

                int fillW = (int)Math.Round((track.Width - 4) * ratio);
                if (fillW > 2)
                {
                    Rectangle fillR = new Rectangle(track.X + 2, track.Y + 2, Math.Max(4, fillW), track.Height - 4);
                    Color hiCol = Color.FromArgb(
                        Math.Min(255, barColor.R + 35),
                        Math.Min(255, barColor.G + 35),
                        Math.Min(255, barColor.B + 35));
                    using (Brush fb = new SolidBrush(barColor))
                    using (Brush fHi = new SolidBrush(Color.FromArgb(95, hiCol)))
                    {
                        g.FillRectangle(fb, fillR);
                        g.FillRectangle(fHi, fillR.X, fillR.Y, fillR.Width, Math.Max(2, fillR.Height / 3));
                    }
                }

                // Destaque visual discreto quando o indicador estiver baixo (<= 25%)
                Color borderCol = isLow
                    ? ((int)(elapsedSeconds * 4f) % 2 == 0 ? Color.FromArgb(255, 248, 92, 64) : GoldHighlight)
                    : WoodFrameLight;
                using (Pen bp = new Pen(borderCol, isLow ? 2.0f : 1.3f))
                    g.DrawPath(bp, tPath);
            }
            g.SmoothingMode = prev;

            string txt = string.Format("{0}: {1}/{2}{3}", label, safeCur, safeMax, isLow ? " !" : "");
            SizeF sz = g.MeasureString(txt, font);
            float tx = track.X + (track.Width - sz.Width) / 2f;
            float ty = track.Y + (track.Height - sz.Height) / 2f;
            g.DrawString(txt, font, Brushes.Black, tx + 1, ty + 1);
            g.DrawString(txt, font, isLow ? Brushes.Yellow : Brushes.White, tx, ty);
        }

        private static void DrawSurvivalIcon(Graphics g, int x, int y, int kind, bool isLow, float t)
        {
            if (kind == 0)
            {
                // 0 = Vida: Coração em pixel art vermelho
                using (Brush b = new SolidBrush(HealthRed))
                using (Brush hi = new SolidBrush(Color.FromArgb(255, 248, 148, 142)))
                {
                    g.FillEllipse(b, x + 1, y + 3, 8, 8);
                    g.FillEllipse(b, x + 8, y + 3, 8, 8);
                    g.FillPolygon(b, new[] { new Point(x + 1, y + 8), new Point(x + 16, y + 8), new Point(x + 8, y + 17) });
                    g.FillRectangle(hi, x + 3, y + 5, 2, 2);
                }
            }
            else if (kind == 1)
            {
                // 1 = Energia: Raio / Folha energética verde-amarelada
                using (Brush b = new SolidBrush(EnergyLime))
                using (Brush hi = new SolidBrush(Color.FromArgb(255, 248, 244, 140)))
                {
                    g.FillPolygon(b, new[] {
                        new Point(x + 10, y + 1),
                        new Point(x + 3, y + 10),
                        new Point(x + 8, y + 10),
                        new Point(x + 6, y + 17),
                        new Point(x + 14, y + 8),
                        new Point(x + 9, y + 8)
                    });
                    g.FillRectangle(hi, x + 8, y + 4, 2, 3);
                }
            }
            else if (kind == 2)
            {
                // 2 = Fome: Fruto / Alimento laranja
                using (Brush b = new SolidBrush(HungerAmber))
                using (Brush leaf = new SolidBrush(LeafLightGreen))
                {
                    g.FillEllipse(b, x + 3, y + 3, 11, 12);
                    g.FillPolygon(leaf, new[] { new Point(x + 8, y + 1), new Point(x + 14, y + 4), new Point(x + 8, y + 6) });
                    g.FillRectangle(Brushes.LightYellow, x + 6, y + 6, 3, 3);
                }
            }
            else
            {
                // 3 = Sede: Gota d'água cristalina azul
                using (Brush b = new SolidBrush(ThirstBlue))
                using (Brush hi = new SolidBrush(Color.LightCyan))
                {
                    g.FillPolygon(b, new[] { new Point(x + 8, y + 1), new Point(x + 2, y + 11), new Point(x + 14, y + 11) });
                    g.FillEllipse(b, x + 2, y + 7, 12, 10);
                    g.FillRectangle(hi, x + 5, y + 10, 2, 3);
                }
            }
        }

        public static void DrawWeatherIcon(Graphics g, int x, int y, int weatherType, float t)
        {
            SmoothingMode prev = g.SmoothingMode;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            if (weatherType == 0) // Ensolarado
            {
                using (Brush sunB = new SolidBrush(Color.FromArgb(250, 212, 54)))
                using (Pen rayP = new Pen(Color.FromArgb(244, 176, 36), 2f))
                {
                    g.DrawLine(rayP, x + 11, y + 1, x + 11, y + 21);
                    g.DrawLine(rayP, x + 1, y + 11, x + 21, y + 11);
                    g.DrawLine(rayP, x + 4, y + 4, x + 18, y + 18);
                    g.DrawLine(rayP, x + 18, y + 4, x + 4, y + 18);
                    g.FillEllipse(sunB, x + 4, y + 4, 14, 14);
                }
            }
            else // Chuvoso / Nublado / Tempestade
            {
                using (Brush clB = new SolidBrush(Color.FromArgb(182, 198, 216)))
                using (Pen rainP = new Pen(Color.FromArgb(88, 178, 248), 1.8f))
                {
                    g.FillEllipse(clB, x + 2, y + 5, 11, 9);
                    g.FillEllipse(clB, x + 7, y + 2, 12, 11);
                    g.DrawLine(rainP, x + 6, y + 15, x + 4, y + 20);
                    g.DrawLine(rainP, x + 11, y + 15, x + 9, y + 20);
                    g.DrawLine(rainP, x + 16, y + 15, x + 14, y + 20);
                }
            }
            g.SmoothingMode = prev;
        }
    }
}
