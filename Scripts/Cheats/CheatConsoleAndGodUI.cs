using System;
using System.Collections.Generic;
using System.Drawing;
using VilaYacanto.Inventory;
using VilaYacanto.Story;
using VilaYacanto.UI;

namespace VilaYacanto.Cheats
{
    /// <summary>
    /// Interface gráfica do Console Secreto de Desenvolvedor (tecla T no PC / botão CMD no Android)
    /// e do Inventário Secreto (comando DEUS) com pesquisa, filtros por categoria e escolha de quantidade.
    /// </summary>
    public static class CheatConsoleAndGodUI
    {
        public static Rectangle GetConsoleBounds(int screenW, int screenH)
        {
            int w = Math.Min(560, Math.Max(380, screenW - 40));
            int h = 168;
            return new Rectangle((screenW - w) / 2, Math.Max(22, (screenH - h) / 2 - 40), w, h);
        }

        public static Rectangle GetConsoleRunButtonRect(Rectangle box)
        {
            return new Rectangle(box.Right - 224, box.Bottom - 44, 112, 32);
        }

        public static Rectangle GetConsoleCloseButtonRect(Rectangle box)
        {
            return new Rectangle(box.Right - 104, box.Bottom - 44, 88, 32);
        }

        public static Rectangle GetAndroidConsoleHudButtonRect(int safeLeft, int safeTop)
        {
            return new Rectangle(Math.Max(12, safeLeft + 10), Math.Max(12, safeTop + 10), 58, 32);
        }

        public static void DrawConsoleOverlay(Graphics g, int screenW, int screenH, CheatManager cheats, StoryManager story, float elapsedSec)
        {
            if (cheats == null || !cheats.IsConsoleOpen) return;
            Rectangle box = GetConsoleBounds(screenW, screenH);
            CheatStateData st = CheatManager.GetState(story);

            using (Brush dim = new SolidBrush(Color.FromArgb(135, 6, 10, 14)))
                g.FillRectangle(dim, 0, 0, screenW, screenH);

            PixelArtTheme.DrawWoodPanel(g, box);

            using (Font tf = TextScaleManager.CreateScaledFont("Segoe UI", 11f, FontStyle.Bold, "cheat_title"))
            using (Font inF = TextScaleManager.CreateScaledFont("Consolas", 11f, FontStyle.Bold, "cheat_input"))
            using (Font sf = TextScaleManager.CreateScaledFont("Segoe UI", 8.4f, FontStyle.Regular, "cheat_sub"))
            using (Font bf = TextScaleManager.CreateScaledFont("Segoe UI", 8.8f, FontStyle.Bold, "cheat_btn"))
            using (Brush fieldBg = new SolidBrush(Color.FromArgb(235, 16, 22, 20)))
            using (Pen fieldPen = new Pen(Color.FromArgb(220, 110, 226, 152), 2f))
            {
                g.DrawString("CONSOLE SECRETO — VILA YACANTO", tf, Brushes.Gold, box.X + 18, box.Y + 12);

                // Badges de estados ativos
                string activeTags = "";
                if (st.CreativeMode) activeTags += "[CRIATIVO] ";
                if (st.InvincibleMode) activeTags += "[INVENCÍVEL] ";
                if (st.InfiniteMode) activeTags += "[INFINITO] ";
                if (!string.IsNullOrEmpty(activeTags))
                    g.DrawString(activeTags.Trim(), sf, Brushes.LightGreen, box.X + 18, box.Y + 34);

                Rectangle inputR = new Rectangle(box.X + 18, box.Y + 54, box.Width - 36, 36);
                g.FillRectangle(fieldBg, inputR);
                g.DrawRectangle(fieldPen, inputR);

                bool blink = ((int)(elapsedSec * 2.4f) % 2) == 0;
                string display = "> " + (cheats.ConsoleInput ?? "") + (blink ? "_" : "");
                g.DrawString(display, inF, Brushes.LightGreen, inputR.X + 10, inputR.Y + 8);

                string fb = string.IsNullOrEmpty(cheats.LastFeedback)
                    ? "Digite um comando e pressione ENTER (ESC para fechar)."
                    : cheats.LastFeedback;
                Brush fbBrush = cheats.LastFeedbackIsError ? Brushes.Salmon : Brushes.Khaki;
                g.DrawString(fb, sf, fbBrush, new RectangleF(box.X + 18, box.Y + 96, box.Width - 36, 24));

                PixelArtTheme.DrawWoodButton(g, GetConsoleRunButtonRect(box), "EXECUTAR", Color.SeaGreen, bf);
                PixelArtTheme.DrawWoodButton(g, GetConsoleCloseButtonRect(box), "FECHAR", Color.Crimson, bf);
            }
        }

        // =====================================================================
        // INVENTÁRIO SECRETO (COMANDO DEUS) — TODOS OS ITENS REAIS DO CATÁLOGO
        // =====================================================================
        public static Rectangle GetGodModalBounds(int screenW, int screenH)
        {
            int w = Math.Min(820, Math.Max(600, screenW - 36));
            int h = Math.Min(540, Math.Max(420, screenH - 76));
            return new Rectangle((screenW - w) / 2, Math.Max(14, (screenH - h) / 2 - 12), w, h);
        }

        public static Rectangle GetGodCloseButtonRect(Rectangle box) { return new Rectangle(box.Right - 46, box.Y + 12, 34, 28); }
        public static Rectangle GetGodPrevPageRect(Rectangle box) { return new Rectangle(box.X + 18, box.Bottom - 44, 108, 30); }
        public static Rectangle GetGodNextPageRect(Rectangle box) { return new Rectangle(box.X + 134, box.Bottom - 44, 108, 30); }
        public static Rectangle GetGodGiveButtonRect(Rectangle box) { return new Rectangle(box.Right - 246, box.Bottom - 46, 228, 34); }

        public static Rectangle GetGodCategoryTabRect(Rectangle box, int index)
        {
            int count = CheatManager.GodCategoryNames.Length;
            int totalW = box.Width - 36;
            int gap = 4;
            int tw = (totalW - gap * (count - 1)) / count;
            return new Rectangle(box.X + 18 + index * (tw + gap), box.Y + 80, tw, 26);
        }

        public static Rectangle GetGodQtyButtonRect(Rectangle box, int index)
        {
            return new Rectangle(box.Right - 246 + index * 46, box.Bottom - 84, 42, 28);
        }

        public static Rectangle GetGodItemCellRect(Rectangle box, int indexOnPage)
        {
            int col = indexOnPage % 5;
            int row = indexOnPage / 5;
            return new Rectangle(box.X + 18 + col * 104, box.Y + 114 + row * 78, 98, 72);
        }

        public static void DrawGodInventoryModal(
            Graphics g,
            int screenW,
            int screenH,
            CheatManager cheats,
            InventorySystem inv,
            Func<string, Image> getSprite,
            float elapsedSec)
        {
            if (cheats == null || !cheats.IsGodInventoryOpen || inv == null) return;
            Rectangle box = GetGodModalBounds(screenW, screenH);

            using (Brush dim = new SolidBrush(Color.FromArgb(155, 8, 10, 16)))
                g.FillRectangle(dim, 0, 0, screenW, screenH);

            PixelArtTheme.DrawWoodPanel(g, box);

            List<ItemDefinition> items = cheats.GetFilteredCatalogItems(inv);
            const int perPage = 20; // 5x4
            int maxPage = Math.Max(0, (items.Count - 1) / perPage);
            if (cheats.GodPage > maxPage) cheats.GodPage = maxPage;

            using (Font tf = TextScaleManager.CreateScaledFont("Segoe UI", 12f, FontStyle.Bold, "god_title"))
            using (Font bf = TextScaleManager.CreateScaledFont("Segoe UI", 8.2f, FontStyle.Bold, "god_btn"))
            using (Font sf = TextScaleManager.CreateScaledFont("Segoe UI", 8.0f, FontStyle.Regular, "god_sub"))
            using (Brush searchBg = new SolidBrush(Color.FromArgb(230, 18, 24, 22)))
            using (Brush cellBg = new SolidBrush(Color.FromArgb(210, 32, 24, 18)))
            using (Brush selBg = new SolidBrush(Color.FromArgb(235, 76, 62, 26)))
            {
                g.DrawString(string.Format("INVENTÁRIO SECRETO (DEUS) — {0} itens no catálogo", items.Count), tf, Brushes.Gold, box.X + 18, box.Y + 14);
                PixelArtTheme.DrawWoodButton(g, GetGodCloseButtonRect(box), "X", Color.Crimson, bf);

                // Barra de pesquisa
                Rectangle searchR = new Rectangle(box.X + 18, box.Y + 46, box.Width - 36, 26);
                g.FillRectangle(searchBg, searchR);
                g.DrawRectangle(Pens.Goldenrod, searchR);
                bool blink = ((int)(elapsedSec * 2.2f) % 2) == 0;
                string sLbl = string.IsNullOrEmpty(cheats.GodSearchText)
                    ? ("Pesquisar por nome (digite aqui)..." + (blink ? "_" : ""))
                    : ("Busca: " + cheats.GodSearchText + (blink ? "_" : ""));
                g.DrawString(sLbl, sf, string.IsNullOrEmpty(cheats.GodSearchText) ? Brushes.Silver : Brushes.LightGreen, searchR.X + 8, searchR.Y + 5);

                // Abas de categoria
                for (int i = 0; i < CheatManager.GodCategoryNames.Length; i++)
                {
                    Rectangle tr = GetGodCategoryTabRect(box, i);
                    PixelArtTheme.DrawWoodButton(g, tr, CheatManager.GodCategoryNames[i],
                        cheats.GodCategoryFilter == i ? Color.SeaGreen : Color.FromArgb(62, 48, 36), bf);
                }

                // Grade 5x4 de itens reais
                int start = cheats.GodPage * perPage;
                ItemDefinition selectedDef = !string.IsNullOrEmpty(cheats.GodSelectedItemId) ? inv.GetItemDef(cheats.GodSelectedItemId) : null;
                for (int i = 0; i < perPage && start + i < items.Count; i++)
                {
                    ItemDefinition def = items[start + i];
                    Rectangle cr = GetGodItemCellRect(box, i);
                    bool isSel = string.Equals(cheats.GodSelectedItemId, def.Id, StringComparison.OrdinalIgnoreCase);
                    g.FillRectangle(isSel ? selBg : cellBg, cr);
                    g.DrawRectangle(isSel ? Pens.Gold : Pens.SaddleBrown, cr);

                    Image ic = getSprite != null ? getSprite(def.SpriteKey) : null;
                    if (ic != null) g.DrawImage(ic, new Rectangle(cr.X + 30, cr.Y + 6, 38, 38));
                    string shortName = (def.Name ?? def.Id);
                    if (shortName.Length > 13) shortName = shortName.Substring(0, 12) + "…";
                    g.DrawString(shortName, sf, Brushes.WhiteSmoke, cr.X + 4, cr.Y + 48);
                }

                // Painel lateral direito de detalhes do item selecionado + quantidade + botão Adicionar
                Rectangle detailR = new Rectangle(box.Right - 246, box.Y + 114, 228, box.Height - 208);
                g.FillRectangle(cellBg, detailR);
                g.DrawRectangle(Pens.Goldenrod, detailR);

                if (selectedDef != null)
                {
                    Image sic = getSprite != null ? getSprite(selectedDef.SpriteKey) : null;
                    if (sic != null) g.DrawImage(sic, new Rectangle(detailR.X + 86, detailR.Y + 12, 56, 56));
                    g.DrawString(selectedDef.Name ?? selectedDef.Id, bf, Brushes.Gold, new RectangleF(detailR.X + 10, detailR.Y + 76, detailR.Width - 20, 36));
                    g.DrawString("Categoria: " + selectedDef.Category, sf, Brushes.Khaki, detailR.X + 10, detailR.Y + 114);
                    g.DrawString(selectedDef.Description ?? "", sf, Brushes.WhiteSmoke, new RectangleF(detailR.X + 10, detailR.Y + 134, detailR.Width - 20, detailR.Height - 144));
                }
                else
                {
                    g.DrawString("Clique em um item da grade para ver detalhes e adicioná-lo à sua mochila.", sf, Brushes.Silver,
                        new RectangleF(detailR.X + 12, detailR.Y + 24, detailR.Width - 24, 90));
                }

                // Seletor de quantidade (x1, x5, x10, x25, x99)
                for (int q = 0; q < CheatManager.GodQuantities.Length; q++)
                {
                    Rectangle qr = GetGodQtyButtonRect(box, q);
                    PixelArtTheme.DrawWoodButton(g, qr, "x" + CheatManager.GodQuantities[q],
                        cheats.GodQuantityIndex == q ? Color.DarkGoldenrod : Color.FromArgb(58, 46, 36), bf);
                }

                PixelArtTheme.DrawWoodButton(g, GetGodPrevPageRect(box), "< ANTERIOR", cheats.GodPage > 0 ? Color.SteelBlue : Color.DimGray, bf);
                PixelArtTheme.DrawWoodButton(g, GetGodNextPageRect(box), "PRÓXIMA >", cheats.GodPage < maxPage ? Color.SteelBlue : Color.DimGray, bf);
                g.DrawString(string.Format("Pág. {0}/{1}", cheats.GodPage + 1, maxPage + 1), sf, Brushes.Khaki, box.X + 252, box.Bottom - 36);

                string giveLbl = selectedDef != null
                    ? string.Format("ADICIONAR x{0} À MOCHILA", selectedDef.Stackable ? cheats.CurrentGodQuantity : 1)
                    : "SELECIONE UM ITEM";
                PixelArtTheme.DrawWoodButton(g, GetGodGiveButtonRect(box), giveLbl, selectedDef != null ? Color.SeaGreen : Color.DimGray, bf);

                if (!string.IsNullOrEmpty(cheats.GodStatusMessage))
                    g.DrawString(cheats.GodStatusMessage, sf, Brushes.LightGreen, box.X + 330, box.Bottom - 36);
            }
        }

        public static bool HandleGodInventoryClick(Point pt, int screenW, int screenH, CheatManager cheats, InventorySystem inv, StoryManager story)
        {
            if (cheats == null || !cheats.IsGodInventoryOpen || inv == null) return false;
            Rectangle box = GetGodModalBounds(screenW, screenH);

            if (GetGodCloseButtonRect(box).Contains(pt))
            {
                cheats.IsGodInventoryOpen = false;
                return true;
            }

            for (int i = 0; i < CheatManager.GodCategoryNames.Length; i++)
            {
                if (GetGodCategoryTabRect(box, i).Contains(pt))
                {
                    cheats.GodCategoryFilter = i;
                    cheats.GodPage = 0;
                    return true;
                }
            }

            for (int q = 0; q < CheatManager.GodQuantities.Length; q++)
            {
                if (GetGodQtyButtonRect(box, q).Contains(pt))
                {
                    cheats.GodQuantityIndex = q;
                    return true;
                }
            }

            List<ItemDefinition> items = cheats.GetFilteredCatalogItems(inv);
            const int perPage = 20;
            int maxPage = Math.Max(0, (items.Count - 1) / perPage);

            if (GetGodPrevPageRect(box).Contains(pt) && cheats.GodPage > 0) { cheats.GodPage--; return true; }
            if (GetGodNextPageRect(box).Contains(pt) && cheats.GodPage < maxPage) { cheats.GodPage++; return true; }

            if (GetGodGiveButtonRect(box).Contains(pt) && !string.IsNullOrEmpty(cheats.GodSelectedItemId))
            {
                string msg;
                cheats.GiveSelectedGodItem(inv, story, cheats.GodSelectedItemId, cheats.CurrentGodQuantity, out msg);
                return true;
            }

            int start = cheats.GodPage * perPage;
            for (int i = 0; i < perPage && start + i < items.Count; i++)
            {
                if (GetGodItemCellRect(box, i).Contains(pt))
                {
                    cheats.GodSelectedItemId = items[start + i].Id;
                    return true;
                }
            }

            return true; // Bloqueia cliques atrás do modal
        }
    }
}
