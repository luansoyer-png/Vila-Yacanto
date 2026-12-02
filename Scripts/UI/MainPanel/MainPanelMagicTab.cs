using System;
using System.Drawing;
using VilaYacanto.Magic;
using VilaYacanto.Story;

namespace VilaYacanto.UI.MainPanel
{
    public partial class MainPanelController
    {
        public int SelectedMagicSlotIndex { get; set; }

        private Rectangle GetMagicSlotCardRect(Rectangle c, int index)
        {
            return new Rectangle(c.X + 24, c.Y + 86 + index * 90, 440, 80);
        }

        private void DrawMagicTab(Graphics g, Rectangle c, MainPanelContext ctx)
        {
            ForestMagicSystem magic = ctx.Magic;
            StoryManager story = ctx.Story;
            bool magicUnlocked = (magic != null && magic.HasAnyUnlockedPower(story));

            using (Font tf = new Font("Segoe UI", F(12.5f), FontStyle.Bold))
            using (Font bf = new Font("Segoe UI", F(9.5f), FontStyle.Bold))
            using (Font sf = new Font("Segoe UI", F(8.6f), FontStyle.Regular))
            {
                g.DrawString("MAGIA DA FLORESTA & ESPÍRITOS AMAZÔNICOS", tf, Brushes.LightCyan, c.X + 24, c.Y + 14);

                if (!magicUnlocked)
                {
                    g.DrawString("Nenhuma magia descoberta ainda. Explore as florestas de Vila Yacanto durante a noite para encontrar os espíritos guardiões.",
                        sf, Brushes.Wheat, new RectangleF(c.X + 24, c.Y + 42, c.Width - 48, 36));
                }
                else
                {
                    float curE = magic.MagicEnergy;
                    float maxE = magic.MaxMagicEnergy;
                    g.DrawString(string.Format("Energia Mágica: {0}/{1}  •  PC: tecla [G] para conjurar  •  Android: botão [MAGIA]  •  Proibido perto de moradores",
                        (int)curE, (int)maxE), sf, Brushes.LightCyan, c.X + 24, c.Y + 42);

                    // Barra compacta de energia mágica dentro da aba
                    Rectangle eBar = new Rectangle(c.X + 24, c.Y + 62, 440, 14);
                    using (Brush bg = new SolidBrush(Color.FromArgb(200, 16, 32, 34)))
                    using (Brush fill = new SolidBrush(Color.FromArgb(230, 56, 214, 184)))
                    using (Pen ePen = new Pen(Color.MediumAquamarine, 1.2f))
                    {
                        g.FillRectangle(bg, eBar);
                        int fw = (int)(eBar.Width * Math.Max(0f, Math.Min(1f, curE / Math.Max(1f, maxE))));
                        g.FillRectangle(fill, new Rectangle(eBar.X, eBar.Y, fw, eBar.Height));
                        g.DrawRectangle(ePen, eBar);
                    }
                }

                if (magic == null || magic.Catalog == null) return;

                // Lista de 4 espaços (1º: Vendaval; demais: espaços bloqueados para expansão futura)
                for (int i = 0; i < magic.Catalog.Count; i++)
                {
                    MagicPowerDefinition def = magic.Catalog[i];
                    bool unlocked = magic.IsPowerUnlocked(story, def.Id);
                    bool selected = (i == SelectedMagicSlotIndex);
                    bool activePower = (unlocked && magic.SelectedPowerId == def.Id);

                    Rectangle card = GetMagicSlotCardRect(c, i);
                    Color bgCol = unlocked
                        ? (selected ? Color.FromArgb(225, 22, 74, 68) : Color.FromArgb(210, 18, 48, 46))
                        : (selected ? Color.FromArgb(205, 42, 36, 30) : Color.FromArgb(190, 28, 24, 20));
                    using (Brush cb = new SolidBrush(bgCol))
                    using (Pen cp = new Pen(activePower ? Color.Aquamarine : (selected ? Color.Gold : Color.FromArgb(100, 86, 68)), activePower ? 2.2f : 1.2f))
                    {
                        g.FillRectangle(cb, card);
                        g.DrawRectangle(cp, card);
                    }

                    Rectangle iconBox = new Rectangle(card.X + 12, card.Y + 14, 52, 52);
                    using (Brush ib = new SolidBrush(Color.FromArgb(215, 14, 28, 28)))
                    using (Pen ibPen = new Pen(unlocked ? Color.Aquamarine : Color.DimGray, 1.2f))
                    {
                        g.FillRectangle(ib, iconBox);
                        g.DrawRectangle(ibPen, iconBox);
                    }

                    if (unlocked && !string.IsNullOrEmpty(def.IconKey))
                    {
                        Image ic = ctx.GetSprite != null ? ctx.GetSprite(def.IconKey) : null;
                        if (ic != null) g.DrawImage(ic, new Rectangle(iconBox.X + 6, iconBox.Y + 6, 40, 40));
                    }
                    else
                    {
                        g.DrawString("?", tf, Brushes.Gray, iconBox.X + 18, iconBox.Y + 12);
                    }

                    string title = unlocked ? def.Name : (def.IsImplemented ? "??? (Bloqueado)" : def.Name);
                    g.DrawString(title, bf, unlocked ? Brushes.LightCyan : Brushes.Silver, card.X + 76, card.Y + 12);

                    if (unlocked)
                    {
                        float cd = magic.GetCooldownRemaining(def.Id);
                        string statusTxt = activePower
                            ? (cd > 0.01f ? string.Format("EQUIPADO • Recarga: {0:0.0}s", cd) : "EQUIPADO • Pronto para conjurar")
                            : "Desbloqueado (clique para equipar)";
                        g.DrawString(statusTxt, sf, activePower ? Brushes.LightGreen : Brushes.Khaki, card.X + 76, card.Y + 34);
                        g.DrawString(string.Format("Energia: {0}  •  Dano: {1}  •  Alcance: {2:0.0}m  •  Recarga: {3:0.0}s",
                            def.EnergyCost, def.Damage, def.RangeTiles, def.CooldownSeconds),
                            sf, Brushes.WhiteSmoke, card.X + 76, card.Y + 54);
                    }
                    else
                    {
                        g.DrawString("Bloqueado — aguarda descoberta na jornada dos espíritos.",
                            sf, Brushes.Gray, card.X + 76, card.Y + 38);
                    }
                }

                // Painel de detalhes à direita
                Rectangle det = new Rectangle(c.X + 486, c.Y + 86, Math.Max(460, c.Width - 510), 350);
                using (Brush db = new SolidBrush(Color.FromArgb(215, 22, 34, 34)))
                using (Pen dp = new Pen(Color.MediumAquamarine, 1.4f))
                {
                    g.FillRectangle(db, det);
                    g.DrawRectangle(dp, det);
                }

                int selIdx = Math.Max(0, Math.Min(magic.Catalog.Count - 1, SelectedMagicSlotIndex));
                MagicPowerDefinition cur = magic.Catalog[selIdx];
                bool curUnlocked = magic.IsPowerUnlocked(story, cur.Id);

                g.DrawString(curUnlocked ? cur.Name.ToUpperInvariant() : "PODER BLOQUEADO", tf,
                    curUnlocked ? Brushes.LightCyan : Brushes.Silver, det.X + 18, det.Y + 16);
                g.DrawString(curUnlocked ? cur.Description : "Explore as florestas à noite e acompanhe a história de Iara e Tupã para despertar os poderes ancestrais da mata.",
                    sf, Brushes.WhiteSmoke, new RectangleF(det.X + 18, det.Y + 48, det.Width - 36, 86));

                g.DrawString("DESBLOQUEIO:", bf, Brushes.Gold, det.X + 18, det.Y + 142);
                g.DrawString(cur.UnlockRuleText, sf, Brushes.Wheat, new RectangleF(det.X + 18, det.Y + 164, det.Width - 36, 48));

                g.DrawString("RESTRIÇÃO DE SEGURANÇA:", bf, Brushes.Orange, det.X + 18, det.Y + 216);
                g.DrawString(cur.RestrictionText, sf, Brushes.LightGoldenrodYellow, new RectangleF(det.X + 18, det.Y + 238, det.Width - 36, 44));

                if (curUnlocked)
                {
                    Rectangle eqBtn = new Rectangle(det.X + 18, det.Bottom - 54, det.Width - 36, 38);
                    bool isEq = magic.SelectedPowerId == cur.Id;
                    PixelArtTheme.DrawWoodButton(g, eqBtn,
                        isEq ? "PODER ATIVO (PC: [G] / ANDROID: [MAGIA])" : "EQUIPAR PODER MÁGICO",
                        isEq ? Color.Teal : Color.SeaGreen, bf);
                }
            }
        }

        private bool HandleMagicTabClick(Point pt, Rectangle c, MainPanelContext ctx, out string statusBanner)
        {
            statusBanner = "";
            if (ctx == null || ctx.Magic == null) return true;

            for (int i = 0; i < ctx.Magic.Catalog.Count; i++)
            {
                if (GetMagicSlotCardRect(c, i).Contains(pt))
                {
                    SelectedMagicSlotIndex = i;
                    MagicPowerDefinition def = ctx.Magic.Catalog[i];
                    if (ctx.Magic.IsPowerUnlocked(ctx.Story, def.Id))
                    {
                        ctx.Magic.SelectedPowerId = def.Id;
                        ctx.Magic.SaveToStory(ctx.Story);
                        statusBanner = "Magia equipada: " + def.Name;
                    }
                    if (ctx.PlaySound != null) ctx.PlaySound("menu_click.wav");
                    return true;
                }
            }

            Rectangle det = new Rectangle(c.X + 486, c.Y + 86, Math.Max(460, c.Width - 510), 350);
            Rectangle eqBtn = new Rectangle(det.X + 18, det.Bottom - 54, det.Width - 36, 38);
            if (eqBtn.Contains(pt))
            {
                int selIdx = Math.Max(0, Math.Min(ctx.Magic.Catalog.Count - 1, SelectedMagicSlotIndex));
                MagicPowerDefinition cur = ctx.Magic.Catalog[selIdx];
                if (ctx.Magic.IsPowerUnlocked(ctx.Story, cur.Id))
                {
                    ctx.Magic.SelectedPowerId = cur.Id;
                    ctx.Magic.SaveToStory(ctx.Story);
                    statusBanner = "Magia equipada: " + cur.Name;
                    if (ctx.PlaySound != null) ctx.PlaySound("iara_chime.wav");
                }
            }
            return true;
        }
    }
}
