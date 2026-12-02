using System;
using System.Drawing;
using VilaYacanto.NPCs;
using VilaYacanto.Story;

namespace VilaYacanto.Festivals
{
    /// <summary>
    /// Renderiza fisicamente a decoração dinâmica das 8 Festividades Brasileiras na Praça e Ruas da Vila
    /// (bandeirinhas, barracas, arcos, ovos de Páscoa coletáveis, fogueira junina, árvore de Natal, partículas e fogos virtuais).
    /// 100% compatível com PC e GdiAndroidCompat (Android).
    /// </summary>
    public static class FestivalWorldRenderer
    {
        public static void DrawActiveFestivalInVila(
            Graphics g,
            int ts,
            BrazilianFestivalsSystem festSys,
            NPCSystem npcs,
            StoryManager story)
        {
            if (festSys == null || festSys.ActiveFestival == null) return;
            FestivalDefinition f = festSys.ActiveFestival;
            bool isRev = festSys.IsReveillonStage;

            Color c1 = isRev ? Color.White : f.ThemePrimaryColor;
            Color c2 = isRev ? Color.Gold : f.ThemeAccentColor;

            // 1. Bandeirinhas coloridas atravessando as ruas e a Praça Central (X=43..63, Y=37, 42, 47)
            int[] bannerRows = { 37, 42, 47 };
            using (Pen rope = new Pen(Color.FromArgb(180, 120, 90, 50), 1.5f))
            using (Brush b1 = new SolidBrush(c1))
            using (Brush b2 = new SolidBrush(c2))
            using (Brush b3 = new SolidBrush(Color.Gold))
            {
                for (int r = 0; r < bannerRows.Length; r++)
                {
                    int yPx = bannerRows[r] * ts;
                    g.DrawLine(rope, 43 * ts, yPx, 63 * ts, yPx);
                    for (int bx = 43; bx < 63; bx++)
                    {
                        float sway = (float)Math.Sin(festSys.FestivalAnimPhase + bx * 0.6f) * 2.5f;
                        int px = bx * ts + 8;
                        Brush fl = (bx % 3 == 0) ? b1 : ((bx % 3 == 1) ? b2 : b3);
                        g.FillPolygon(fl, new[]
                        {
                            new PointF(px, yPx),
                            new PointF(px + 14, yPx),
                            new PointF(px + 7 + sway, yPx + 14)
                        });
                    }
                }
            }

            // 2. Barracas temáticas na Praça Central (esquerda e direita) + Palco/Mesa de Atividades no centro (53, 42)
            Rectangle stallLeft = new Rectangle(44 * ts, 38 * ts, ts * 2, ts + 10);
            Rectangle stallRight = new Rectangle(60 * ts, 38 * ts, ts * 2, ts + 10);
            Rectangle stageCenter = new Rectangle(52 * ts, 41 * ts, ts * 2, ts + 12);

            using (Brush woodB = new SolidBrush(Color.FromArgb(142, 88, 44)))
            using (Brush roof1 = new SolidBrush(c1))
            using (Brush roof2 = new SolidBrush(c2))
            using (Font ff = new Font("Segoe UI", 8.2f, FontStyle.Bold))
            {
                DrawStall(g, stallLeft, woodB, roof1, "BARRACA", ff);
                DrawStall(g, stallRight, woodB, roof2, "OFICINA", ff);
                DrawStall(g, stageCenter, woodB, roof1, "ATIVIDADE [E]", ff);
            }

            // 3. Elementos temáticos exclusivos por festividade
            if (f.Id == FestivalId.FestaJunina)
            {
                // Grande Fogueira Junina na Praça (53, 44) + Balões decorativos seguros sem fogo
                float fx = 53 * ts + ts * 0.5f, fy = 44 * ts + ts * 0.5f;
                float flk = 1f + 0.14f * (float)Math.Sin(festSys.FestivalAnimPhase * 3.5f);
                using (Brush glow = new SolidBrush(Color.FromArgb(95, 255, 165, 42)))
                using (Brush fire = new SolidBrush(Color.OrangeRed))
                using (Brush core = new SolidBrush(Color.Gold))
                {
                    g.FillEllipse(glow, fx - 34 * flk, fy - 34 * flk, 68 * flk, 68 * flk);
                    g.FillEllipse(fire, fx - 14 * flk, fy - 18 * flk, 28 * flk, 32 * flk);
                    g.FillEllipse(core, fx - 7, fy - 8, 14, 16);
                }
            }
            else if (f.Id == FestivalId.NatalEReveillon && !isRev)
            {
                // Árvore de Natal iluminada na Praça (53, 44)
                int tx = 53 * ts + ts / 2, ty = 44 * ts;
                using (Brush treeB = new SolidBrush(Color.ForestGreen))
                {
                    g.FillPolygon(treeB, new[] { new Point(tx, ty - 34), new Point(tx - 24, ty + 18), new Point(tx + 24, ty + 18) });
                }
                g.FillEllipse(Brushes.Gold, tx - 6, ty - 40, 12, 12);
                g.FillEllipse(Brushes.Red, tx - 10, ty - 10, 6, 6);
                g.FillEllipse(Brushes.Cyan, tx + 6, ty - 4, 6, 6);
                g.FillEllipse(Brushes.Gold, tx - 4, ty + 6, 6, 6);
            }
            else if (f.Id == FestivalId.PascoaEColheita && story != null && story.Progress != null && story.Progress.Festivals != null)
            {
                // 6 Ovos Decorados coletáveis espalhados pela Praça e margem do Rio!
                for (int i = 0; i < festSys.EasterEggs.Count; i++)
                {
                    FestivalCollectibleEgg egg = festSys.EasterEggs[i];
                    if (story.Progress.Festivals.EasterEggsFoundIndices.Contains(egg.Index)) continue;
                    int ex = egg.TileX * ts + 10, ey = egg.TileY * ts + 8;
                    using (Brush eb = new SolidBrush(egg.EggColor))
                    {
                        g.FillEllipse(eb, ex, ey, 16, 20);
                        g.DrawEllipse(Pens.White, ex, ey, 16, 20);
                    }
                }
            }

            // 4. Balões discretos de interação comunitária dos NPCs reunidos na festa
            if (npcs != null && npcs.Villagers != null)
            {
                using (Font cf = new Font("Segoe UI", 7.4f, FontStyle.Bold))
                using (Brush bg = new SolidBrush(Color.FromArgb(165, 22, 18, 14)))
                {
                    for (int i = 0; i < npcs.Villagers.Count; i++)
                    {
                        NPCData n = npcs.Villagers[i];
                        if (!string.Equals(n.Biome, "Vila", StringComparison.OrdinalIgnoreCase)) continue;
                        if ((i + (int)(festSys.FestivalAnimPhase * 0.4f)) % 4 != 0) continue; // Mostra alternadamente sem poluir a tela!
                        string tag = festSys.GetNpcAmbientChatter(n.Id);
                        if (string.IsNullOrEmpty(tag)) continue;
                        int nx = (int)(n.X * ts) - 18, ny = (int)(n.Y * ts) - 34;
                        Rectangle br = new Rectangle(nx, ny, Math.Max(78, tag.Length * 5 + 10), 16);
                        g.FillRectangle(bg, br);
                        g.DrawString(tag, cf, Brushes.Wheat, br.X + 4, br.Y + 1);
                    }
                }
            }

            // 5. Partículas temáticas (pétalas, confetes, lanternas ou fogos virtuais de Ano Novo!)
            for (int p = 0; p < festSys.Particles.Count; p++)
            {
                FestivalParticle fp = festSys.Particles[p];
                float a = Math.Max(0f, Math.Min(1f, fp.Life / Math.Max(0.01f, fp.MaxLife)));
                using (Brush pb = new SolidBrush(Color.FromArgb((int)(230 * a), fp.Color)))
                    g.FillEllipse(pb, fp.X * ts, fp.Y * ts, fp.Size, fp.Size);
            }
        }

        private static void DrawStall(Graphics g, Rectangle r, Brush wood, Brush roof, string label, Font f)
        {
            g.FillRectangle(wood, new Rectangle(r.X, r.Y + 14, r.Width, r.Height - 14));
            g.FillRectangle(roof, new Rectangle(r.X - 4, r.Y, r.Width + 8, 16));
            g.DrawRectangle(Pens.Gold, new Rectangle(r.X - 4, r.Y, r.Width + 8, 16));
            g.DrawString(label, f, Brushes.White, r.X + 4, r.Y + 2);
        }
    }
}
