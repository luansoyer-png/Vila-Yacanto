using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace VilaYacanto.UI
{
    /// <summary>
    /// Componente central padronizado para TODAS as caixas de diálogo, conversas com NPCs/animais,
    /// notificações, avisos de inventário/crafting e confirmações de Vila Yacanto.
    /// Compartilha o design arredondado, natural e ornamentado com madeira trabalhada, papel envelhecido,
    /// vinhas entrelaçadas, ramos nos cantos, folhas amazônicas e grafismos geométricos originais e respeitosos.
    /// </summary>
    public static class AmazonianDialogueBox
    {
        public static readonly Color JenipapoBlack = PixelArtTheme.OutlineDark;
        public static readonly Color HardwoodBg    = PixelArtTheme.PanelInterior;
        public static readonly Color UrucumRed     = PixelArtTheme.EarthRedAccent;
        public static readonly Color UrucumBright  = Color.FromArgb(232, 82, 58);
        public static readonly Color OchreYellow   = PixelArtTheme.GoldHighlight;
        public static readonly Color EarthBrown    = PixelArtTheme.WoodFrameMid;
        public static readonly Color FiberCream    = PixelArtTheme.CreamText;

        public const float BaseDialogueFontSize = 10.2f;
#if ANDROID
        public const float AndroidDialogueFontMultiplier = 1.5f;
        public const float ActiveDialogueFontSize = BaseDialogueFontSize * AndroidDialogueFontMultiplier; // Reduced 50% from 30.6f -> 15.3f!
#else
        public const float AndroidDialogueFontMultiplier = 1.0f;
        public const float ActiveDialogueFontSize = BaseDialogueFontSize;
#endif

        private static string _lastFullText = "";
        private static float _typewriterChars = 0f;
        private static float _entrySlide01 = 1f;
        private static int _currentPage = 0;
        private static int _totalPages = 1;

        public static int CurrentPage { get { return _currentPage; } }
        public static int TotalPages { get { return _totalPages; } }

        public static void ResetAnimation(string newText)
        {
            _lastFullText = newText ?? "";
            _typewriterChars = 0f;
            _entrySlide01 = 0f;
            _currentPage = 0;
            _totalPages = 1;
        }

        public static bool HasNextPage()
        {
            return _currentPage + 1 < _totalPages;
        }

        public static bool AdvancePageIfAvailable()
        {
            if (_currentPage + 1 < _totalPages)
            {
                _currentPage++;
                _typewriterChars = 0f;
                return true;
            }
            return false;
        }

        public static System.Collections.Generic.List<string> PaginateText(Graphics g, string fullText, Font font, float maxWidth, int maxLinesPerPage)
        {
            var pages = new System.Collections.Generic.List<string>();
            string text = fullText ?? "";
            if (string.IsNullOrEmpty(text)) { pages.Add(""); return pages; }

            var lines = new System.Collections.Generic.List<string>();
            string[] paragraphs = text.Split('\n');
            for (int p = 0; p < paragraphs.Length; p++)
            {
                string[] words = paragraphs[p].Split(' ');
                string cur = "";
                for (int w = 0; w < words.Length; w++)
                {
                    string cand = string.IsNullOrEmpty(cur) ? words[w] : (cur + " " + words[w]);
                    float mw = (g != null) ? g.MeasureString(cand, font).Width : (cand.Length * font.Size * 0.68f);
                    if (!string.IsNullOrEmpty(cur) && mw > maxWidth)
                    {
                        lines.Add(cur);
                        cur = words[w];
                    }
                    else cur = cand;
                }
                if (!string.IsNullOrEmpty(cur)) lines.Add(cur);
            }
            if (lines.Count == 0) { pages.Add(""); return pages; }

            int perPage = Math.Max(1, maxLinesPerPage);
            for (int i = 0; i < lines.Count; i += perPage)
            {
                int count = Math.Min(perPage, lines.Count - i);
                pages.Add(string.Join("\n", lines.GetRange(i, count).ToArray()));
            }
            return pages;
        }

        public static void UpdateAnimation(float dt, string currentText)
        {
            if (!string.Equals(_lastFullText, currentText ?? "", StringComparison.Ordinal))
            {
                _lastFullText = currentText ?? "";
                _typewriterChars = 0f;
                _entrySlide01 = 0.25f;
                _currentPage = 0;
                _totalPages = 1;
            }
            if (_entrySlide01 < 1f)
                _entrySlide01 = Math.Min(1f, _entrySlide01 + dt * 6.5f);
            if (_typewriterChars < _lastFullText.Length)
                _typewriterChars = Math.Min(_lastFullText.Length, _typewriterChars + dt * 58f);
        }

        public static bool IsTextFullyRevealed(string currentText)
        {
            if (string.IsNullOrEmpty(currentText)) return true;
            return _typewriterChars >= currentText.Length - 1;
        }

        public static void CompleteTextRevealImmediately(string currentText)
        {
            if (!string.IsNullOrEmpty(currentText))
                _typewriterChars = currentText.Length;
        }

        /// <summary>
        /// Desenha a moldura arredondada artesanal de madeira, papel envelhecido, vinhas, folhas nos cantos
        /// e discretos grafismos geométricos originais.
        /// </summary>
        public static void DrawOrnateFrame(Graphics g, Rectangle rect, Func<string, Image> getSprite = null)
        {
            // 1. Quadro arredondado de madeira trabalhada com vinhas e folhas nos cantos
            PixelArtTheme.DrawRoundedVineWoodPanel(g, rect, false, true);

            // 2. Pergaminho / Madeira interna arredondada bem separada da decoração externa
            Rectangle innerParch = new Rectangle(rect.X + 12, rect.Y + 12, rect.Width - 24, rect.Height - 24);
            if (innerParch.Width > 20 && innerParch.Height > 20)
            {
                SmoothingMode prev = g.SmoothingMode;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                using (GraphicsPath inPath = PixelArtTheme.CreateRoundedPath(innerParch, 10))
                using (Brush pb = new SolidBrush(Color.FromArgb(245, 52, 35, 23)))
                using (Pen pBorder = new Pen(PixelArtTheme.WoodFrameLight, 1.5f))
                {
                    g.FillPath(pb, inPath);
                    g.DrawPath(pBorder, inPath);
                }
                g.SmoothingMode = prev;

                // 3. Grafismos geométricos originais discretos (losangos de madeira/ocre/vermelho-terra) nas faixas internas
                using (Brush bOchre = new SolidBrush(OchreYellow))
                using (Brush bUrucum = new SolidBrush(UrucumRed))
                using (Brush bLeaf = new SolidBrush(PixelArtTheme.LeafMidGreen))
                {
                    int step = 28;
                    for (int x = innerParch.X + 18; x < innerParch.Right - 22; x += step)
                    {
                        g.FillRectangle(bUrucum, x, innerParch.Y + 3, 6, 3);
                        g.FillRectangle(bOchre, x + 2, innerParch.Y + 3, 2, 3);
                        g.FillRectangle(bLeaf, x + 12, innerParch.Y + 3, 4, 2);

                        g.FillRectangle(bUrucum, x, innerParch.Bottom - 6, 6, 3);
                        g.FillRectangle(bOchre, x + 2, innerParch.Bottom - 6, 2, 3);
                        g.FillRectangle(bLeaf, x + 12, innerParch.Bottom - 5, 4, 2);
                    }
                }
            }
        }

        /// <summary>
        /// Desenha uma caixa de notificação, coleta, fabricação ou aviso padronizada com o mesmo visual arredondado de vinhas e folhas.
        /// </summary>
        public static void DrawVineToastBox(
            Graphics g,
            Rectangle box,
            string title,
            string message,
            Image icon = null)
        {
            DrawOrnateFrame(g, box, null);
            int tx = box.X + 22;
            if (icon != null)
            {
                g.DrawImage(icon, new Rectangle(box.X + 20, box.Y + (box.Height - 28) / 2, 28, 28));
                tx = box.X + 56;
            }

            using (Font tf = TextScaleManager.CreateScaledFont("Segoe UI", 9.2f, FontStyle.Bold, "toast_title"))
            using (Font mf = TextScaleManager.CreateScaledFont("Segoe UI", 8.6f, FontStyle.Regular, "toast_body"))
            using (Brush goldB = new SolidBrush(OchreYellow))
            using (Brush creamB = new SolidBrush(FiberCream))
            {
                if (!string.IsNullOrEmpty(title))
                {
                    g.DrawString(title, tf, Brushes.Black, tx + 1, box.Y + 14);
                    g.DrawString(title, tf, goldB, tx, box.Y + 13);
                    g.DrawString(message ?? "", mf, creamB, new RectangleF(tx, box.Y + 31, box.Right - tx - 20, box.Height - 38));
                }
                else
                {
                    SizeF sz = g.MeasureString(message ?? "", tf);
                    float ty = box.Y + (box.Height - sz.Height) / 2f;
                    g.DrawString(message ?? "", tf, Brushes.Black, tx + 1, ty + 1);
                    g.DrawString(message ?? "", tf, creamB, tx, ty);
                }
            }
        }

        /// <summary>
        /// Desenha a caixa de diálogo completa (NPCs, animais, missões, eventos e escolhas) com moldura arredondada
        /// de madeira, vinhas e folhas, retrato emoldurado, texto progressivo e botões de resposta padronizados.
        /// </summary>
        public static void DrawDialogue(
            Graphics g,
            Rectangle box,
            string speakerName,
            string speakerSubtitle,
            string fullText,
            Image portrait,
            float elapsedSeconds,
            Func<string, Image> getSprite = null,
            string[] choices = null,
            int hoveredChoice = -1,
            string footerHint = "Pressione [Espaço], [E] ou Clique para continuar...",
            bool isThought = false)
        {
            UpdateAnimation(0.03f, fullText);

            int slideOffset = (int)((1f - _entrySlide01) * 12f);
            Rectangle animBox = new Rectangle(box.X, box.Y + slideOffset, box.Width, box.Height);

            DrawOrnateFrame(g, animBox, getSprite);

            // Diferenciação sutil e elegante para pensamentos internos (mesma caixa, tom introspectivo)
            if (isThought)
            {
                Rectangle innerTint = new Rectangle(animBox.X + 13, animBox.Y + 13, animBox.Width - 26, animBox.Height - 26);
                if (innerTint.Width > 16 && innerTint.Height > 16)
                {
                    using (GraphicsPath tp = PixelArtTheme.CreateRoundedPath(innerTint, 9))
                    using (Brush tb = new SolidBrush(Color.FromArgb(145, 22, 34, 48)))
                    using (Pen tPen = new Pen(Color.FromArgb(150, 170, 198, 224), 1.4f))
                    {
                        g.FillPath(tb, tp);
                        g.DrawPath(tPen, tp);
                    }
                }
            }

            int contentX = animBox.X + 26;
            int contentY = animBox.Y + 22;

            // 1. Retrato do NPC/Protagonista em moldura arredondada com folhas nos cantos
            if (portrait != null)
            {
                Rectangle pFrame = new Rectangle(animBox.X + 22, animBox.Y + 22, 92, 92);
                PixelArtTheme.DrawRoundedVineWoodPanel(g, pFrame, true, true);

                float sc = Math.Min(74f / Math.Max(1, portrait.Width), 74f / Math.Max(1, portrait.Height));
                int pw = Math.Max(1, (int)(portrait.Width * sc));
                int ph = Math.Max(1, (int)(portrait.Height * sc));
                g.DrawImage(portrait, pFrame.X + (pFrame.Width - pw) / 2, pFrame.Y + (pFrame.Height - ph) / 2, pw, ph);

                if (isThought)
                {
                    using (Brush dotB = new SolidBrush(Color.FromArgb(205, 214, 232, 248)))
                    {
                        g.FillEllipse(dotB, pFrame.Right - 4, pFrame.Top + 14, 5, 5);
                        g.FillEllipse(dotB, pFrame.Right + 3, pFrame.Top + 7, 7, 7);
                    }
                }

                contentX = animBox.X + 128;
            }

            using (Font nameF = TextScaleManager.CreateScaledFont("Segoe UI", 11.2f, FontStyle.Bold, "amz_dlg_name"))
            using (Font txtF = TextScaleManager.CreateScaledFont("Segoe UI", ActiveDialogueFontSize, isThought ? FontStyle.Italic : FontStyle.Regular, "amz_dlg_body"))
            using (Font hintF = TextScaleManager.CreateScaledFont("Segoe UI", 8.4f, FontStyle.Italic, "amz_dlg_hint"))
            using (Brush ochreB = new SolidBrush(isThought ? Color.FromArgb(220, 234, 248) : OchreYellow))
            using (Brush creamB = new SolidBrush(isThought ? Color.FromArgb(236, 242, 250) : FiberCream))
            {
                // 2. Nome do Personagem + Divisória orgânica com folhinha
                string header = string.IsNullOrEmpty(speakerSubtitle)
                    ? (speakerName ?? "Vila Yacanto")
                    : string.Format("{0}  •  {1}", speakerName, speakerSubtitle);
                g.DrawString(header, nameF, Brushes.Black, contentX + 1, contentY + 1);
                g.DrawString(header, nameF, ochreB, contentX, contentY);

                using (Pen divPen = new Pen(PixelArtTheme.LeafMidGreen, 1.8f))
                    g.DrawLine(divPen, contentX, contentY + 24, animBox.Right - 26, contentY + 24);
                using (Brush lb = new SolidBrush(PixelArtTheme.LeafLightGreen))
                    g.FillEllipse(lb, contentX, contentY + 22, 6, 4);

                // 3. Texto com paginação automática (suporta fonte 3x no Android sem corte nem perda de texto!)
                float availW = Math.Max(120f, animBox.Right - contentX - 28);
                int textHeight = (choices != null && choices.Length > 0) ? Math.Max(54, animBox.Height - 150) : Math.Max(48, animBox.Height - 86);
                float lineH = txtF.Size * 1.48f;
                int maxLines = Math.Max(1, (int)Math.Floor(textHeight / Math.Max(12f, lineH)));

                var pages = PaginateText(g, fullText ?? "", txtF, availW, maxLines);
                _totalPages = Math.Max(1, pages.Count);
                if (_currentPage >= _totalPages) _currentPage = _totalPages - 1;
                string pageText = pages[_currentPage];

                int visLen = Math.Max(0, Math.Min(pageText.Length, (int)_typewriterChars));
                string shownText = pageText.Substring(0, visLen);

                RectangleF textArea = new RectangleF(contentX, contentY + 30, availW, textHeight);
                g.DrawString(shownText, txtF, creamB, textArea);

                // 4. Botões de Resposta Arredondados com o mesmo estilo
                if (choices != null && choices.Length > 0)
                {
                    int cy = contentY + 36 + textHeight;
                    for (int i = 0; i < choices.Length; i++)
                    {
                        Rectangle cRect = new Rectangle(contentX, cy + i * 36, animBox.Right - contentX - 28, 32);
                        bool sel = (i == hoveredChoice);
                        Color btnCol = sel ? Color.FromArgb(146, 86, 38) : Color.FromArgb(72, 46, 28);
                        PixelArtTheme.DrawWoodButton(g, cRect, "🌿 " + choices[i], btnCol, nameF);
                    }
                }
                else
                {
                    // 5. Indicador Animado de Continuação / Paginação
                    int bob = (int)(Math.Sin(elapsedSeconds * 6f) * 3f);
                    string pageHint = (_totalPages > 1)
                        ? string.Format("Pág. {0}/{1}  •  Toque para continuar...", _currentPage + 1, _totalPages)
                        : footerHint;
                    g.DrawString(pageHint, hintF, Brushes.Tan, animBox.Right - 320, animBox.Bottom - 32);
                    using (Brush leafArr = new SolidBrush(PixelArtTheme.LeafLightGreen))
                    {
                        g.FillPolygon(ochreB, new[] {
                            new Point(animBox.Right - 38, animBox.Bottom - 31 + bob),
                            new Point(animBox.Right - 24, animBox.Bottom - 31 + bob),
                            new Point(animBox.Right - 31, animBox.Bottom - 21 + bob)
                        });
                        g.FillEllipse(leafArr, animBox.Right - 34, animBox.Bottom - 34 + bob, 6, 4);
                    }
                }
            }
        }
    }
}
