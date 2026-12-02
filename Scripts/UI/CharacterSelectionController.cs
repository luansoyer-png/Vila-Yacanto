using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using VilaYacanto.Player;

namespace VilaYacanto.UI
{
    public enum CharSelectAction
    {
        None,
        BackToMainMenu,
        Confirmed
    }

    public class CharacterSelectionController
    {
        public bool IsOpen { get; set; }
        public int SelectedIndex { get; set; }
        public bool PreviewWalking { get; set; }
        public bool PreviewFacingLeft { get; set; }

        private float _animTime = 0f;
        private float _fadeIn = 0f;

        public PlayableCharacterDef SelectedCharacter
        {
            get { return PlayableCharacterCatalog.AllCharacters[Math.Max(0, Math.Min(5, SelectedIndex))]; }
        }

        public CharacterSelectionController()
        {
            IsOpen = false;
            SelectedIndex = 0;
            PreviewWalking = false;
            PreviewFacingLeft = false;
        }

        public void Open()
        {
            IsOpen = true;
            SelectedIndex = 0;
            PreviewWalking = false;
            PreviewFacingLeft = false;
            _fadeIn = 0f;
        }

        public void Update(float dt)
        {
            _animTime += dt;
            if (_fadeIn < 1f) _fadeIn = Math.Min(1f, _fadeIn + dt * 3.5f);
        }

        public CharSelectAction HandleClick(Point pt, int w, int h)
        {
            int mx = (w - 980) / 2;
            int my = (h - 580) / 2;

            // 2 rows x 3 columns character grid on the left (mx + 24, my + 74)
            for (int i = 0; i < 6; i++)
            {
                int col = i % 3;
                int row = i / 3;
                Rectangle card = new Rectangle(mx + 24 + col * 204, my + 74 + row * 212, 192, 198);
                if (card.Contains(pt))
                {
                    SelectedIndex = i;
                    return CharSelectAction.None;
                }
            }

            // Right preview panel controls (mx + 648)
            int px = mx + 648;
            if (new Rectangle(px + 20, my + 372, 128, 34).Contains(pt))
            {
                PreviewWalking = !PreviewWalking;
                return CharSelectAction.None;
            }
            if (new Rectangle(px + 158, my + 372, 128, 34).Contains(pt))
            {
                PreviewFacingLeft = !PreviewFacingLeft;
                return CharSelectAction.None;
            }

            // Bottom buttons: VOLTAR & CONFIRMAR
            if (new Rectangle(mx + 24, my + 516, 200, 44).Contains(pt))
            {
                IsOpen = false;
                return CharSelectAction.BackToMainMenu;
            }
            if (new Rectangle(mx + 676, my + 516, 280, 44).Contains(pt))
            {
                IsOpen = false;
                return CharSelectAction.Confirmed;
            }
            return CharSelectAction.None;
        }

        public void Draw(Graphics g, int w, int h, Func<string, Image> getSprite)
        {
            int shadeA = (int)(172 * _fadeIn);
            using (Brush shade = new SolidBrush(Color.FromArgb(shadeA, 10, 14, 22)))
                g.FillRectangle(shade, 0, 0, w, h);

            int mx = (w - 980) / 2;
            int my = (h - 580) / 2;

            using (Font titleF = new Font("Segoe UI", 17f, FontStyle.Bold))
            using (Font nameF = new Font("Segoe UI", 11f, FontStyle.Bold))
            using (Font descF = new Font("Segoe UI", 8.5f, FontStyle.Regular))
            using (Font btnF = new Font("Segoe UI", 10.5f, FontStyle.Bold))
            {
                PixelArtTheme.DrawWoodPanel(g, new Rectangle(mx, my, 980, 580));
                g.DrawString("ESCOLHA SEU PERSONAGEM", titleF, Brushes.Gold, mx + 24, my + 14);
                g.DrawString("Selecione um dos 6 protagonistas de Lanita Run para iniciar sua jornada após o acidente do P-32:",
                    descF, Brushes.Wheat, mx + 24, my + 46);

                // --- 2x3 CHARACTER GRID ---
                for (int i = 0; i < 6; i++)
                {
                    PlayableCharacterDef ch = PlayableCharacterCatalog.AllCharacters[i];
                    int col = i % 3;
                    int row = i / 3;
                    Rectangle card = new Rectangle(mx + 24 + col * 204, my + 74 + row * 212, 192, 198);
                    bool selected = (i == SelectedIndex);

                    PixelArtTheme.DrawSlotFrame(g, card, selected);
                    if (selected)
                    {
                        using (Pen hi = new Pen(Color.Gold, 3f))
                            g.DrawRectangle(hi, card.X - 1, card.Y - 1, card.Width + 2, card.Height + 2);
                    }

                    // Idle breathing animation in grid
                    float breath = (float)Math.Sin(_animTime * 2.8f + i) * 2.0f;
                    Image spr = getSprite(ch.IdleSpriteKey);
                    if (spr != null)
                    {
                        g.InterpolationMode = InterpolationMode.NearestNeighbor;
                        DrawCenteredAspect(g, spr, new Rectangle(card.X + 26, (int)(card.Y + 12 - breath), 140, 122), false);
                    }

                    SizeF nSz = g.MeasureString(ch.Name, nameF);
                    g.DrawString(ch.Name, nameF, selected ? Brushes.Gold : Brushes.White,
                        card.X + (card.Width - nSz.Width) / 2f, card.Y + 138);
                    g.DrawString(ch.AppearanceSummary, descF, Brushes.Wheat,
                        new RectangleF(card.X + 8, card.Y + 160, card.Width - 16, 32));
                }

                // --- RIGHT ENLARGED LIVE PREVIEW PANEL ---
                int px = mx + 648;
                Rectangle prevPanel = new Rectangle(px, my + 74, 308, 410);
                PixelArtTheme.DrawWoodPanel(g, prevPanel, true);

                PlayableCharacterDef sel = SelectedCharacter;
                g.DrawString("PRÉVIA: " + sel.Name.ToUpper(), nameF, Brushes.Gold, px + 20, my + 88);

                // Rural grass pedestal
                g.FillEllipse(Brushes.ForestGreen, px + 68, my + 300, 172, 36);
                using (Brush sh = new SolidBrush(Color.FromArgb(95, 14, 12, 10)))
                    g.FillEllipse(sh, px + 100, my + 308, 108, 22);

                int walkFrame = PreviewWalking ? ((int)(_animTime * 9.0f) % 6) : 0;
                string pKey = PreviewWalking ? sel.GetWalkSpriteKey(walkFrame) : sel.IdleSpriteKey;
                Image pSpr = getSprite(pKey) ?? getSprite(sel.IdleSpriteKey);
                float bob = PreviewWalking ? (float)Math.Abs(Math.Sin(_animTime * 9.0f)) * 4.5f : (float)Math.Sin(_animTime * 2.6f) * 2.0f;
                if (pSpr != null)
                {
                    g.InterpolationMode = InterpolationMode.NearestNeighbor;
                    DrawCenteredAspect(g, pSpr, new Rectangle(px + 54, (int)(my + 122 - bob), 200, 198), PreviewFacingLeft);
                }

                g.DrawString(sel.AppearanceSummary, descF, Brushes.LightCyan, new RectangleF(px + 18, my + 340, 272, 28));

                MainMenuController.DrawMenuButton(g, new Rectangle(px + 20, my + 372, 128, 34),
                    PreviewWalking ? "ANDANDO" : "PARADO", PreviewWalking ? Color.DarkGoldenrod : Color.DimGray, descF);
                MainMenuController.DrawMenuButton(g, new Rectangle(px + 158, my + 372, 128, 34),
                    PreviewFacingLeft ? "◀ ESQUERDA" : "DIREITA ▶", Color.SteelBlue, descF);

                g.DrawString("Base oficial: Lanita Run (6 frames + 4 direções)", descF, Brushes.Silver, px + 20, my + 420);
                g.DrawString("Use [1..6] ou clique na grade para escolher.", descF, Brushes.Silver, px + 20, my + 442);

                // Bottom Bar Buttons
                MainMenuController.DrawMenuButton(g, new Rectangle(mx + 24, my + 516, 200, 44), "◀ VOLTAR", Color.DimGray, btnF);
                MainMenuController.DrawMenuButton(g, new Rectangle(mx + 676, my + 516, 280, 44), "CONFIRMAR (" + sel.Name.ToUpper() + ") ▶", Color.SeaGreen, btnF);
            }
        }

        private static void DrawCenteredAspect(Graphics g, Image img, Rectangle box, bool flipX)
        {
            float aspect = (float)img.Width / Math.Max(1, img.Height);
            int drawH = box.Height;
            int drawW = (int)Math.Round(drawH * aspect);
            if (drawW > box.Width)
            {
                drawW = box.Width;
                drawH = (int)Math.Round(drawW / aspect);
            }
            int dx = box.X + (box.Width - drawW) / 2;
            int dy = box.Bottom - drawH;

            if (flipX)
            {
                PointF[] dest = { new PointF(dx + drawW, dy), new PointF(dx, dy), new PointF(dx + drawW, dy + drawH) };
                g.DrawImage(img, dest);
            }
            else
            {
                g.DrawImage(img, new Rectangle(dx, dy, drawW, drawH));
            }
        }
    }
}
