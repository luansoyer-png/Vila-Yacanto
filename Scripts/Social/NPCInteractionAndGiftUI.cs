using System;
using System.Collections.Generic;
using System.Drawing;
using VilaYacanto.Inventory;
using VilaYacanto.NPCs;
using VilaYacanto.Story;
using VilaYacanto.Time;
using VilaYacanto.UI;

namespace VilaYacanto.Social
{
    /// <summary>
    /// Interfaces de Conversação Interativa (3 Opções de Resposta) e Janela Universal de Presentes
    /// 100% compatíveis com PC e Android (sem interferir na barra inferior do APK) e adaptativas
    /// à configuração de Acessibilidade (Tamanho dos textos: 0.85x, 1.00x, 1.20x, 1.40x).
    /// </summary>
    public static class NPCInteractionAndGiftUI
    {
        private static int _dialogueScrollOffset = 0;
        private static string _lastDialogueTextKey = "";

        public static void ResetDialogueScroll()
        {
            _dialogueScrollOffset = 0;
            _lastDialogueTextKey = "";
        }

        public static void ScrollDialogue(int deltaLines)
        {
            _dialogueScrollOffset = Math.Max(0, _dialogueScrollOffset + deltaLines);
        }

        public static Rectangle GetDialoguePanelRect(int screenW, int screenH)
        {
            float scale = TextScaleManager.GetBoxHeightScaleFactor();
            int w = Math.Min(860, Math.Max(460, screenW - 36));
            int baseH = (int)Math.Round(332 * (1f + (scale - 1f) * 0.65f));
            int maxAllowedH = Math.Max(265, screenH - 114); // Sempre preserva espaço da barra inferior do APK!
            int h = Math.Min(maxAllowedH, Math.Max(268, baseH));
            int y = Math.Max(14, screenH - h - 98);
            return new Rectangle((screenW - w) / 2, y, w, h);
        }

        private static int GetOptionButtonHeight()
        {
            float scale = TextScaleManager.GetBoxHeightScaleFactor();
            return Math.Max(32, Math.Min(48, (int)Math.Round(34 * (1f + (scale - 1f) * 0.55f))));
        }

        private static int GetOptionsTopY(Rectangle box)
        {
            int btnH = GetOptionButtonHeight();
            int gap = Math.Max(5, (int)Math.Round(6 * TextScaleManager.GetBoxHeightScaleFactor()));
            int totalOptionsH = 3 * btnH + 2 * gap;
            int footerReserve = 56;
            return Math.Max(box.Y + 116, box.Bottom - footerReserve - totalOptionsH);
        }

        public static Rectangle GetOptionButtonRect(Rectangle box, int index)
        {
            int btnH = GetOptionButtonHeight();
            int gap = Math.Max(5, (int)Math.Round(6 * TextScaleManager.GetBoxHeightScaleFactor()));
            int top = GetOptionsTopY(box) + index * (btnH + gap);
            return new Rectangle(box.X + 18, top, box.Width - 36, btnH);
        }

        public static Rectangle GetDialogueTextBounds(Rectangle box)
        {
            int textTop = box.Y + Math.Max(54, (int)Math.Round(54 * TextScaleManager.GetBoxHeightScaleFactor()));
            int optionsTop = GetOptionsTopY(box);
            int textH = Math.Max(44, optionsTop - textTop - 8);
            return new Rectangle(box.X + 100, textTop, Math.Max(140, box.Width - 118), textH);
        }

        public static Rectangle GetGiftButtonRect(Rectangle box)
        {
            return new Rectangle(box.X + 18, box.Bottom - 46, 224, 34);
        }

        public static Rectangle GetShopButtonRect(Rectangle box)
        {
            return new Rectangle(box.X + 250, box.Bottom - 46, 170, 34);
        }

        public static Rectangle GetCloseDialogueButtonRect(Rectangle box)
        {
            return new Rectangle(box.Right - 130, box.Bottom - 46, 112, 34);
        }

        private static List<string> WrapDialogueLines(Graphics g, string text, Font font, float maxWidth)
        {
            List<string> lines = new List<string>();
            if (string.IsNullOrEmpty(text)) return lines;
            string[] paragraphs = text.Replace("\r\n", "\n").Split('\n');
            for (int p = 0; p < paragraphs.Length; p++)
            {
                string[] words = paragraphs[p].Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                string cur = "";
                for (int i = 0; i < words.Length; i++)
                {
                    string test = string.IsNullOrEmpty(cur) ? words[i] : (cur + " " + words[i]);
                    if (g.MeasureString(test, font).Width > maxWidth && !string.IsNullOrEmpty(cur))
                    {
                        lines.Add(cur);
                        cur = words[i];
                    }
                    else cur = test;
                }
                if (!string.IsNullOrEmpty(cur)) lines.Add(cur);
            }
            return lines;
        }

        public static void DrawConversationPanel(
            Graphics g,
            int screenW,
            int screenH,
            NPCData npc,
            SocialConversationNode activeNode,
            string currentText,
            bool waitingForOptionChoice,
            bool alreadyGiftedToday,
            Func<string, Image> getSprite)
        {
            if (npc == null) return;
            Rectangle box = GetDialoguePanelRect(screenW, screenH);
            PixelArtTheme.DrawWoodPanel(g, box);

            if (!string.Equals(_lastDialogueTextKey, currentText ?? "", StringComparison.Ordinal))
            {
                _lastDialogueTextKey = currentText ?? "";
                _dialogueScrollOffset = 0;
            }

            using (Font tf = TextScaleManager.CreateScaledFont("Segoe UI", 11.2f, FontStyle.Bold, "npc_dlg_name"))
            using (Font bf = TextScaleManager.CreateScaledFont("Segoe UI", 8.8f, FontStyle.Bold, "npc_dlg_option"))
            using (Font sf = TextScaleManager.CreateScaledFont("Segoe UI", 8.8f, FontStyle.Regular, "npc_dlg_body"))
            using (Font actionF = TextScaleManager.CreateScaledFont("Segoe UI", 8.5f, FontStyle.Bold, "npc_dlg_action"))
            {
                // Retrato mantém proporção fixa original (nunca distorce sprites!)
                Image port = getSprite != null ? (getSprite(npc.PortraitPath) ?? getSprite(npc.SpritePath)) : null;
                Rectangle pr = new Rectangle(box.X + 16, box.Y + 14, 72, 72);
                using (Brush pbg = new SolidBrush(Color.FromArgb(215, 24, 18, 14)))
                    g.FillRectangle(pbg, pr);
                g.DrawRectangle(Pens.Gold, pr);
                if (port != null) g.DrawImage(port, new Rectangle(pr.X + 4, pr.Y + 4, 64, 64));

                g.DrawString(npc.Name.ToUpperInvariant(), tf, Brushes.Gold, box.X + 100, box.Y + 12);
                int subY = box.Y + Math.Max(34, (int)Math.Round(14 + tf.Size * 1.45f));
                g.DrawString(npc.Title ?? "", sf, Brushes.Khaki, box.X + 100, subY);

                // Fala do NPC com quebra de linhas e rolagem automática (nunca reduz a fonte!)
                Rectangle textArea = GetDialogueTextBounds(box);
                List<string> lines = WrapDialogueLines(g, currentText ?? "", sf, textArea.Width);
                float lineH = Math.Max(14f, sf.Size * 1.42f);
                int visibleLines = Math.Max(1, (int)Math.Floor(textArea.Height / lineH));
                int maxScroll = Math.Max(0, lines.Count - visibleLines);
                if (_dialogueScrollOffset > maxScroll) _dialogueScrollOffset = maxScroll;

                for (int i = 0; i < visibleLines && (_dialogueScrollOffset + i) < lines.Count; i++)
                {
                    g.DrawString(lines[_dialogueScrollOffset + i], sf, Brushes.WhiteSmoke,
                        textArea.X, textArea.Y + i * lineH);
                }

                if (maxScroll > 0)
                {
                    string scrollHint = string.Format("▲▼ {0}/{1}", _dialogueScrollOffset + 1, maxScroll + 1);
                    g.DrawString(scrollHint, actionF, Brushes.Gold, box.Right - 72, box.Y + 14);
                }

                if (waitingForOptionChoice && activeNode != null && activeNode.Options != null)
                {
                    for (int i = 0; i < Math.Min(3, activeNode.Options.Length); i++)
                    {
                        Rectangle or = GetOptionButtonRect(box, i);
                        string lbl = string.Format("[{0}] {1}", i + 1, activeNode.Options[i].Label);
                        PixelArtTheme.DrawWoodButton(g, or, lbl, Color.FromArgb(56, 76, 62), bf);
                    }
                }
                else
                {
                    g.DrawString("Pressione [Espaço] ou toque em FECHAR para continuar.", sf, Brushes.Silver, box.X + 18, GetOptionsTopY(box) + 12);
                }

                string giftLbl = alreadyGiftedToday ? "PRESENTE JÁ ENTREGUE HOJE" : "ENTREGAR PRESENTE";
                PixelArtTheme.DrawWoodButton(g, GetGiftButtonRect(box), giftLbl,
                    alreadyGiftedToday ? Color.DimGray : Color.DarkGoldenrod, actionF);

                if (npc.OpensShop || npc.OpensBlacksmith)
                {
                    PixelArtTheme.DrawWoodButton(g, GetShopButtonRect(box),
                        npc.OpensBlacksmith ? "ABRIR FORJA" : "ABRIR LOJA", Color.SeaGreen, actionF);
                }

                PixelArtTheme.DrawWoodButton(g, GetCloseDialogueButtonRect(box), "FECHAR", Color.Crimson, actionF);
            }
        }

        // =====================================================================
        // JANELA UNIVERSAL DE PRESENTES
        // =====================================================================
        public static Rectangle GetGiftModalRect(int screenW, int screenH)
        {
            int w = Math.Min(680, Math.Max(460, screenW - 50));
            int h = Math.Min(450, Math.Max(320, screenH - 110));
            return new Rectangle((screenW - w) / 2, Math.Max(16, (screenH - h) / 2 - 20), w, h);
        }

        public static Rectangle GetGiftItemCellRect(Rectangle box, int index)
        {
            int col = index % 4;
            int row = index / 4;
            return new Rectangle(box.X + 20 + col * 158, box.Y + 84 + row * 68, 150, 60);
        }

        public static Rectangle GetGiftConfirmButtonRect(Rectangle box)
        {
            return new Rectangle(box.X + 20, box.Bottom - 50, 250, 36);
        }

        public static Rectangle GetGiftCancelButtonRect(Rectangle box)
        {
            return new Rectangle(box.Right - 140, box.Bottom - 50, 120, 36);
        }

        public static void DrawGiftSelectionModal(
            Graphics g,
            int screenW,
            int screenH,
            NPCData npc,
            List<InventorySlot> giftableSlots,
            int selectedIndex,
            InventorySystem inv,
            Func<string, Image> getSprite)
        {
            if (npc == null) return;
            Rectangle box = GetGiftModalRect(screenW, screenH);
            using (Brush dim = new SolidBrush(Color.FromArgb(145, 8, 10, 14)))
                g.FillRectangle(dim, 0, 0, screenW, screenH);

            PixelArtTheme.DrawWoodPanel(g, box);

            using (Font tf = TextScaleManager.CreateScaledFont("Segoe UI", 11.5f, FontStyle.Bold, "gift_title"))
            using (Font bf = TextScaleManager.CreateScaledFont("Segoe UI", 8.6f, FontStyle.Bold, "gift_btn"))
            using (Font sf = TextScaleManager.CreateScaledFont("Segoe UI", 8.0f, FontStyle.Regular, "gift_sub"))
            using (Brush cellBg = new SolidBrush(Color.FromArgb(215, 32, 24, 18)))
            using (Brush selBg = new SolidBrush(Color.FromArgb(230, 82, 64, 30)))
            {
                g.DrawString("ENTREGAR PRESENTE PARA " + npc.Name.ToUpperInvariant(), tf, Brushes.Gold, box.X + 20, box.Y + 14);
                g.DrawString("Selecione um item da mochila e confirme a entrega (1 presente por dia).",
                    sf, Brushes.Wheat, new RectangleF(box.X + 20, box.Y + 42, box.Width - 40, 36));

                if (giftableSlots == null || giftableSlots.Count == 0)
                {
                    g.DrawString("Nenhum item presenteável disponível na mochila no momento.", bf, Brushes.Silver, box.X + 20, box.Y + 114);
                }
                else
                {
                    int maxShow = Math.Min(12, giftableSlots.Count);
                    for (int i = 0; i < maxShow; i++)
                    {
                        InventorySlot sl = giftableSlots[i];
                        ItemDefinition def = inv != null ? inv.GetItemDef(sl.ItemId) : null;
                        Rectangle cr = GetGiftItemCellRect(box, i);
                        bool sel = (i == selectedIndex);
                        g.FillRectangle(sel ? selBg : cellBg, cr);
                        g.DrawRectangle(sel ? Pens.Gold : Pens.SaddleBrown, cr);

                        Image ic = (def != null && getSprite != null) ? getSprite(def.SpriteKey) : null;
                        if (ic != null) g.DrawImage(ic, new Rectangle(cr.X + 6, cr.Y + 10, 38, 38));
                        string nm = def != null ? def.Name : sl.ItemId;
                        if (nm.Length > 14) nm = nm.Substring(0, 13) + "…";
                        g.DrawString(nm, bf, Brushes.White, cr.X + 48, cr.Y + 8);
                        g.DrawString("x" + sl.Quantity, sf, Brushes.Khaki, cr.X + 48, cr.Y + 32);
                    }
                }

                bool canConfirm = (giftableSlots != null && selectedIndex >= 0 && selectedIndex < giftableSlots.Count);
                PixelArtTheme.DrawWoodButton(g, GetGiftConfirmButtonRect(box), "CONFIRMAR ENTREGA",
                    canConfirm ? Color.SeaGreen : Color.DimGray, bf);
                PixelArtTheme.DrawWoodButton(g, GetGiftCancelButtonRect(box), "CANCELAR", Color.Crimson, bf);
            }
        }
    }
}
