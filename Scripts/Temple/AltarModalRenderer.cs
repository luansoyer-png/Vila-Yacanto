using System;
using System.Drawing;
using VilaYacanto.Inventory;
using VilaYacanto.Story;
using VilaYacanto.Time;
using VilaYacanto.UI;

namespace VilaYacanto.Temple
{
    /// <summary>
    /// Interface interativa de um Altar do Templo Asteca (PC e Android).
    /// Exibe nome, história, oferendas (depositado/necessário/restante), recompensa e botões de entrega individual ou total.
    /// </summary>
    public static class AltarModalRenderer
    {
        public static Rectangle GetModalRect(int screenW, int screenH)
        {
            int w = Math.Min(760, Math.Max(480, screenW - 48));
            int h = Math.Min(520, Math.Max(390, screenH - 56));
            return new Rectangle((screenW - w) / 2, (screenH - h) / 2, w, h);
        }

        public static Rectangle GetCloseButtonRect(Rectangle box)
        {
            return new Rectangle(box.Right - 44, box.Y + 10, 32, 28);
        }

        public static Rectangle GetDepositAllButtonRect(Rectangle box)
        {
            return new Rectangle(box.X + 20, box.Bottom - 54, 240, 38);
        }

        public static Rectangle GetRowDepositOneRect(Rectangle box, int rowIndex)
        {
            int y = box.Y + 152 + rowIndex * 44;
            return new Rectangle(box.Right - 134, y + 4, 114, 30);
        }

        public static void Draw(
            Graphics g,
            int screenW,
            int screenH,
            AltarDefinition altar,
            StoryManager story,
            InventorySystem inv,
            TimeSystem time)
        {
            if (altar == null) return;
            Rectangle box = GetModalRect(screenW, screenH);
            AltarSaveRecord rec = TenAltarsSystem.GetOrCreateRecord(story, altar.Number);

            using (Brush dim = new SolidBrush(Color.FromArgb(155, 6, 10, 12)))
                g.FillRectangle(dim, 0, 0, screenW, screenH);

            PixelArtTheme.DrawWoodPanel(g, box);

            using (Font tf = new Font("Segoe UI", 12.5f, FontStyle.Bold))
            using (Font bf = new Font("Segoe UI", 9.5f, FontStyle.Bold))
            using (Font sf = new Font("Segoe UI", 8.6f, FontStyle.Regular))
            using (Brush cardBg = new SolidBrush(Color.FromArgb(215, 28, 24, 20)))
            using (Pen goldPen = new Pen(Color.Gold, 1.5f))
            using (Pen donePen = new Pen(Color.LimeGreen, 1.5f))
            {
                string statusTag = rec.Completed ? " [RESTAURADO]" : string.Format(" [{0}/10]", altar.Number);
                g.DrawString(altar.Name.ToUpperInvariant() + statusTag, tf, rec.Completed ? Brushes.LightGreen : Brushes.Gold, box.X + 20, box.Y + 14);
                PixelArtTheme.DrawWoodButton(g, GetCloseButtonRect(box), "X", Color.Crimson, bf);

                g.DrawString(altar.Lore, sf, Brushes.Wheat, new RectangleF(box.X + 20, box.Y + 46, box.Width - 40, 40));

                g.DrawString("RECOMPENSA: " + altar.RewardTitle, bf, Brushes.LightCyan, box.X + 20, box.Y + 90);
                g.DrawString(altar.RewardDescription, sf, Brushes.WhiteSmoke, new RectangleF(box.X + 20, box.Y + 110, box.Width - 40, 32));

                for (int i = 0; i < altar.Offerings.Count; i++)
                {
                    AltarOfferingDef req = altar.Offerings[i];
                    AltarOfferingProgress op = TenAltarsSystem.GetOrCreateOfferingProgress(rec, req.Key);
                    int dep = op.DepositedCount;
                    int rem = Math.Max(0, req.RequiredCount - dep);
                    bool done = (rem == 0);

                    Rectangle row = new Rectangle(box.X + 20, box.Y + 152 + i * 44, box.Width - 40, 38);
                    g.FillRectangle(cardBg, row);
                    g.DrawRectangle(done ? donePen : goldPen, row);

                    g.DrawString(req.DisplayName, bf, done ? Brushes.LightGreen : Brushes.White, row.X + 12, row.Y + 4);
                    g.DrawString(string.Format("Entregue: {0} / {1}  •  Faltam: {2}", dep, req.RequiredCount, rem),
                        sf, done ? Brushes.LightGreen : Brushes.Khaki, row.X + 12, row.Y + 21);

                    if (!done && !rec.Completed)
                    {
                        PixelArtTheme.DrawWoodButton(g, GetRowDepositOneRect(box, i), "+1 OFERENDA", Color.SeaGreen, sf);
                    }
                }

                // Aviso narrativo do ciclo do 1º ano no Altar 10
                if (altar.Number == 10 && !TenAltarsSystem.IsFirstYearCycleComplete(time))
                {
                    g.DrawString(TenAltarsSystem.YearCycleWaitMessage, sf, Brushes.Gold,
                        new RectangleF(box.X + 274, box.Bottom - 54, box.Width - 294, 42));
                }

                if (!rec.Completed)
                {
                    PixelArtTheme.DrawWoodButton(g, GetDepositAllButtonRect(box), "ENTREGAR TUDO DO INVENTÁRIO", Color.DarkGoldenrod, bf);
                }
                else
                {
                    g.DrawString("Este altar já irradia a energia restaurada pela Caipora!", bf, Brushes.LightGreen, box.X + 20, box.Bottom - 44);
                }
            }
        }
    }
}
