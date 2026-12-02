using System;
using System.Collections.Generic;
using System.Drawing;
using VilaYacanto.Crafting;
using VilaYacanto.Economy;
using VilaYacanto.Inventory;
using VilaYacanto.Skills;

namespace VilaYacanto.UI
{
    public class CraftingAndConstructionUI
    {
        public int SelectedCategoryIndex = 0;
        public int SelectedRecipeIndex = 0;
        public int RecipeScrollOffset = 0;
        public bool ShowFullCatalog = false; // False = Main Crafting List (ONLY recipes with all ingredients available!)

        // Discreet Secret Code Input State ("19048819")
        public bool IsTypingSecretCode = false;
        public string SecretCodeBuffer = "";
        public string SecretCodeFeedback = "";

        public void DrawCraftingModal(Graphics g, int w, int h, CraftingSystem crafting, InventorySystem inv, SkillSystem skills, Func<string, Image> getSprite, bool adminInfiniteMode = false)
        {
            int mw = 880, mh = 540;
            int mx = (w - mw) / 2;
            int my = (h - mh) / 2;

            PixelArtTheme.DrawWoodPanel(g, new Rectangle(mx, my, mw, mh));
            using (Font tf = new Font("Segoe UI", 13f, FontStyle.Bold))
            using (Font bf = new Font("Segoe UI", 9f, FontStyle.Bold))
            using (Font sf = new Font("Segoe UI", 8.2f, FontStyle.Regular))
            {
                g.DrawString("MENU DE CRAFTING [C]", tf, Brushes.Gold, mx + 18, my + 12);
                PixelArtTheme.DrawWoodButton(g, new Rectangle(mx + 260, my + 10, 220, 28),
                    ShowFullCatalog ? "MODO: CATÁLOGO COMPLETO" : "MODO: FABRICÁVEIS AGORA",
                    ShowFullCatalog ? Color.DarkSlateBlue : Color.SeaGreen, bf);
                PixelArtTheme.DrawWoodButton(g, new Rectangle(mx + 492, my + 10, 190, 28), "VER PROFISSÕES [N]", Color.SteelBlue, bf);
                PixelArtTheme.DrawWoodButton(g, new Rectangle(mx + mw - 48, my + 10, 34, 28), "X", Color.Crimson, bf);

                // Category Tabs (fitted cleanly across modal width)
                int catCount = CraftingSystem.Categories.Length;
                int tabW = Math.Max(64, (mw - 28) / Math.Max(1, catCount) - 3);
                for (int i = 0; i < catCount; i++)
                {
                    Rectangle tab = new Rectangle(mx + 14 + i * (tabW + 3), my + 46, tabW, 28);
                    Color col = (i == SelectedCategoryIndex) ? Color.DarkGoldenrod : Color.FromArgb(62, 54, 48);
                    PixelArtTheme.DrawWoodButton(g, tab, CraftingSystem.Categories[i], col, sf);
                }

                string activeCat = CraftingSystem.Categories[Math.Max(0, Math.Min(catCount - 1, SelectedCategoryIndex))];
                List<CraftingRecipe> list = (ShowFullCatalog || adminInfiniteMode)
                    ? crafting.GetByCategory(activeCat)
                    : crafting.GetCraftableRecipes(inv, skills, activeCat);
                if (SelectedRecipeIndex >= list.Count) SelectedRecipeIndex = Math.Max(0, list.Count - 1);
                if (RecipeScrollOffset > Math.Max(0, list.Count - 8)) RecipeScrollOffset = Math.Max(0, list.Count - 8);

                // Left Recipe List (8 visible rows + Page Up/Down buttons)
                using (Brush listBg = new SolidBrush(Color.FromArgb(205, 26, 20, 16)))
                using (Brush selBg = new SolidBrush(Color.FromArgb(225, 92, 68, 36)))
                {
                    g.FillRectangle(listBg, mx + 14, my + 82, 390, 404);
                    g.DrawRectangle(Pens.SaddleBrown, mx + 14, my + 82, 390, 404);

                    if (list.Count == 0 && !ShowFullCatalog)
                    {
                        int totalAvail = crafting.GetCraftableRecipes(inv, skills, null).Count;
                        g.DrawString("Nenhuma receita fabricável nesta aba\ncom os ingredientes atuais.", bf, Brushes.Wheat, mx + 28, my + 130);
                        g.DrawString(string.Format("Total fabricável em todas as abas: {0}\nClique em 'MODO: FABRICÁVEIS AGORA'\npara consultar o Catálogo Completo.", totalAvail),
                            sf, Brushes.LightGoldenrodYellow, mx + 28, my + 178);
                    }

                    for (int rowIdx = 0; rowIdx < 8; rowIdx++)
                    {
                        int i = RecipeScrollOffset + rowIdx;
                        if (i >= list.Count) break;
                        CraftingRecipe r = list[i];
                        Rectangle row = new Rectangle(mx + 20, my + 88 + rowIdx * 49, 378, 45);
                        if (i == SelectedRecipeIndex) g.FillRectangle(selBg, row);
                        g.DrawRectangle(i == SelectedRecipeIndex ? Pens.Gold : Pens.DimGray, row);

                        ItemDefinition outDef = inv.GetItemDef(r.OutputItemId);
                        Image spr = outDef != null ? getSprite(outDef.SpriteKey) : null;
                        if (spr != null) g.DrawImage(spr, row.X + 6, row.Y + 5, 34, 34);

                        RecipeCraftState st = crafting.EvaluateState(r, inv, skills);
                        Brush titleB = st == RecipeCraftState.LockedBySkillLevel ? Brushes.Gray : Brushes.White;
                        string subTxt;
                        Brush subB;
                        if (st == RecipeCraftState.UnlockedAndCraftable) { subTxt = "Desbloqueada • Pronto para fabricar"; subB = Brushes.LightGreen; }
                        else if (st == RecipeCraftState.UnlockedMissingMaterials) { subTxt = "Desbloqueada • Faltam materiais"; subB = Brushes.Orange; }
                        else if (st == RecipeCraftState.LockedByWorkstation) { subTxt = "Exige estação: " + r.RequiredStation; subB = Brushes.Plum; }
                        else { subTxt = string.Format("BLOQUEADA — Exige {0} Nível {1}", r.RequiredSkill, r.RequiredLevel); subB = Brushes.Salmon; }

                        g.DrawString(r.Name, bf, titleB, row.X + 46, row.Y + 5);
                        g.DrawString(subTxt, sf, subB, row.X + 46, row.Y + 24);
                    }
                }

                // Scroll controls
                PixelArtTheme.DrawWoodButton(g, new Rectangle(mx + 14, my + 492, 130, 32), "< ANTERIOR", RecipeScrollOffset > 0 ? Color.SaddleBrown : Color.DimGray, bf);
                g.DrawString(string.Format("{0} receitas", list.Count), bf, Brushes.Khaki, mx + 170, my + 500);
                PixelArtTheme.DrawWoodButton(g, new Rectangle(mx + 274, my + 492, 130, 32), "PRÓXIMA >", (RecipeScrollOffset + 8 < list.Count) ? Color.SaddleBrown : Color.DimGray, bf);

                // Right Detail Panel
                if (list.Count > 0 && SelectedRecipeIndex < list.Count)
                {
                    CraftingRecipe sel = list[SelectedRecipeIndex];
                    ItemDefinition outDef = inv.GetItemDef(sel.OutputItemId);
                    int rx = mx + 418;
                    using (Brush detBg = new SolidBrush(Color.FromArgb(205, 34, 26, 20)))
                    {
                        g.FillRectangle(detBg, rx, my + 82, 446, 442);
                        g.DrawRectangle(Pens.SaddleBrown, rx, my + 82, 446, 442);
                    }

                    Image bigSpr = outDef != null ? getSprite(outDef.SpriteKey) : null;
                    if (bigSpr != null) g.DrawImage(bigSpr, rx + 18, my + 96, 72, 72);

                    g.DrawString(sel.Name, tf, Brushes.Gold, rx + 102, my + 94);
                    int playerLvl = skills != null ? skills.GetLevelByName(sel.RequiredSkill) : 1;
                    bool unlocked = crafting.IsUnlockedBySkill(sel, skills);
                    g.DrawString(string.Format("Profissão: {0} Nível {1} (Seu nível: {2})", sel.RequiredSkill, sel.RequiredLevel, playerLvl),
                        bf, unlocked ? Brushes.LightCyan : Brushes.Salmon, rx + 102, my + 120);
                    g.DrawString(string.Format("Categoria: {0}  |  Produz: {1}x  |  Na mochila: {2}", sel.Category, sel.OutputQuantity, inv.GetItemCount(sel.OutputItemId)),
                        sf, Brushes.Khaki, rx + 102, my + 140);
                    g.DrawString(sel.Description, sf, Brushes.WhiteSmoke, new RectangleF(rx + 102, my + 160, 330, 38));

                    g.DrawString("MATERIAIS NECESSÁRIOS:", bf, Brushes.Gold, rx + 18, my + 206);
                    int iy = my + 232;
                    foreach (RecipeIngredient ing in sel.Ingredients)
                    {
                        int have = inv.GetItemCount(ing.ItemId);
                        ItemDefinition iDef = inv.GetItemDef(ing.ItemId);
                        string iName = iDef != null ? iDef.Name : ing.ItemId;
                        bool ok = have >= ing.Quantity;
                        int missing = Math.Max(0, ing.Quantity - have);
                        Image iSpr = iDef != null ? getSprite(iDef.SpriteKey) : null;
                        if (iSpr != null) g.DrawImage(iSpr, rx + 20, iy - 2, 22, 22);
                        string line = ok
                            ? string.Format("{0}: {1} / {2} (OK)", iName, have, ing.Quantity)
                            : string.Format("{0}: {1} / {2} (Faltam {3})", iName, have, ing.Quantity, missing);
                        g.DrawString(line, bf, ok ? Brushes.LightGreen : Brushes.Salmon, rx + 48, iy);
                        iy += 28;
                    }

                    RecipeCraftState st = crafting.EvaluateState(sel, inv, skills);
                    string stateBanner = st == RecipeCraftState.UnlockedAndCraftable ? "ESTADO: DESBLOQUEADA E FABRICÁVEL"
                        : (st == RecipeCraftState.UnlockedMissingMaterials ? "ESTADO: DESBLOQUEADA (FALTAM MATERIAIS)"
                        : string.Format("ESTADO: BLOQUEADA — EXIGE {0} NÍVEL {1}", sel.RequiredSkill.ToUpperInvariant(), sel.RequiredLevel));
                    g.DrawString(stateBanner, bf, st == RecipeCraftState.UnlockedAndCraftable ? Brushes.LightGreen : Brushes.Salmon, rx + 18, my + 430);

                    int maxBatch = adminInfiniteMode ? 99 : crafting.GetMaxCraftable(sel, inv, skills);
                    PixelArtTheme.DrawWoodButton(g, new Rectangle(rx + 18, my + 462, 200, 44),
                        adminInfiniteMode ? "FABRICAR GRÁTIS (1x)" : "FABRICAR 1x",
                        (adminInfiniteMode || maxBatch >= 1) ? Color.SeaGreen : Color.DimGray, bf);
                    PixelArtTheme.DrawWoodButton(g, new Rectangle(rx + 230, my + 462, 198, 44),
                        adminInfiniteMode ? "FABRICAR GRÁTIS (10x)" : (maxBatch >= 5 ? "FABRICAR 5x" : string.Format("FABRICAR MAX ({0}x)", maxBatch)),
                        (adminInfiniteMode || maxBatch >= 2) ? Color.DarkGoldenrod : Color.DimGray, bf);
                }

                DrawSecretCodePopupIfOpen(g, w, h, bf);
            }
        }

        public bool HandleCraftingClick(Point pt, int w, int h, CraftingSystem crafting, InventorySystem inv, SkillSystem skills,
            out bool closeModal, out bool switchToSkills, out CraftingRecipe craftedRecipe, out int craftedCount, out string msg,
            bool adminInfiniteMode = false, Action<string, int> adminVaultOverflow = null)
        {
            closeModal = false;
            switchToSkills = false;
            craftedRecipe = null;
            craftedCount = 0;
            msg = "";

            if (IsTypingSecretCode)
            {
                return HandleSecretCodeModalClick(pt, w, h, skills, inv, out msg);
            }

            int mw = 880, mh = 540;
            int mx = (w - mw) / 2;
            int my = (h - mh) / 2;

            if (new Rectangle(mx + mw - 48, my + 10, 34, 28).Contains(pt)) { closeModal = true; return true; }
            if (new Rectangle(mx + 260, my + 10, 220, 28).Contains(pt))
            {
                ShowFullCatalog = !ShowFullCatalog;
                SelectedRecipeIndex = 0;
                RecipeScrollOffset = 0;
                return true;
            }
            if (new Rectangle(mx + 492, my + 10, 190, 28).Contains(pt)) { switchToSkills = true; return true; }

            int catCount = CraftingSystem.Categories.Length;
            int tabW = Math.Max(64, (mw - 28) / Math.Max(1, catCount) - 3);
            for (int i = 0; i < catCount; i++)
            {
                if (new Rectangle(mx + 14 + i * (tabW + 3), my + 46, tabW, 28).Contains(pt))
                {
                    SelectedCategoryIndex = i;
                    SelectedRecipeIndex = 0;
                    RecipeScrollOffset = 0;
                    return true;
                }
            }

            string activeCat = CraftingSystem.Categories[Math.Max(0, Math.Min(catCount - 1, SelectedCategoryIndex))];
            List<CraftingRecipe> list = ShowFullCatalog
                ? crafting.GetByCategory(activeCat)
                : crafting.GetCraftableRecipes(inv, skills, activeCat);

            if (new Rectangle(mx + 14, my + 492, 130, 32).Contains(pt))
            {
                RecipeScrollOffset = Math.Max(0, RecipeScrollOffset - 8);
                SelectedRecipeIndex = RecipeScrollOffset;
                return true;
            }
            if (new Rectangle(mx + 274, my + 492, 130, 32).Contains(pt))
            {
                if (RecipeScrollOffset + 8 < list.Count)
                {
                    RecipeScrollOffset += 8;
                    SelectedRecipeIndex = RecipeScrollOffset;
                }
                return true;
            }

            for (int rowIdx = 0; rowIdx < 8; rowIdx++)
            {
                int i = RecipeScrollOffset + rowIdx;
                if (i >= list.Count) break;
                if (new Rectangle(mx + 20, my + 88 + rowIdx * 49, 378, 45).Contains(pt))
                {
                    SelectedRecipeIndex = i;
                    return true;
                }
            }

            if (list.Count > 0 && SelectedRecipeIndex < list.Count)
            {
                CraftingRecipe sel = list[SelectedRecipeIndex];
                int rx = mx + 418;
                if (new Rectangle(rx + 18, my + 462, 200, 44).Contains(pt))
                {
                    if (crafting.Craft(sel, inv, 1, out msg, skills, adminInfiniteMode, adminVaultOverflow))
                    {
                        craftedRecipe = sel;
                        craftedCount = 1;
                    }
                    return true;
                }
                if (new Rectangle(rx + 230, my + 462, 198, 44).Contains(pt))
                {
                    int qty = adminInfiniteMode ? 10 : (crafting.GetMaxCraftable(sel, inv, skills) >= 5 ? 5 : Math.Max(1, crafting.GetMaxCraftable(sel, inv, skills)));
                    if (crafting.Craft(sel, inv, qty, out msg, skills, adminInfiniteMode, adminVaultOverflow))
                    {
                        craftedRecipe = sel;
                        craftedCount = qty;
                    }
                    return true;
                }
            }
            return false;
        }

        // =====================================================================
        // 9 PROFESSIONS SCREEN ([N] Key or Button from Crafting Menu)
        // =====================================================================
        public void DrawSkillsModal(Graphics g, int w, int h, SkillSystem skills, CraftingSystem crafting, Func<string, Image> getSprite)
        {
            int mw = 880, mh = 540;
            int mx = (w - mw) / 2;
            int my = (h - mh) / 2;

            PixelArtTheme.DrawWoodPanel(g, new Rectangle(mx, my, mw, mh));
            using (Font tf = new Font("Segoe UI", 13f, FontStyle.Bold))
            using (Font bf = new Font("Segoe UI", 9.2f, FontStyle.Bold))
            using (Font sf = new Font("Segoe UI", 8f, FontStyle.Regular))
            {
                g.DrawString("PROFISSÕES E EXPERIÊNCIA — VILA YACANTO (9 PROFISSÕES • NÍVEIS 1 A 10) [N]", tf, Brushes.Gold, mx + 18, my + 12);
                PixelArtTheme.DrawWoodButton(g, new Rectangle(mx + mw - 48, my + 10, 34, 28), "X", Color.Crimson, bf);

                // 3x3 Grid of the 9 Professions
                for (int i = 0; i < skills.Skills.Count && i < 9; i++)
                {
                    SkillRecord rec = skills.Skills[i];
                    int col = i % 3;
                    int row = i / 3;
                    Rectangle card = new Rectangle(mx + 18 + col * 284, my + 52 + row * 154, 274, 144);
                    using (Brush cb = new SolidBrush(Color.FromArgb(210, 30, 24, 18)))
                    {
                        g.FillRectangle(cb, card);
                        g.DrawRectangle(rec.Level >= SkillSystem.MaxLevel ? Pens.Gold : Pens.SaddleBrown, card);
                    }

                    Image icon = getSprite(SkillSystem.GetIconKey(rec.Skill));
                    if (icon != null) g.DrawImage(icon, card.X + 10, card.Y + 10, 36, 36);

                    string sName = SkillSystem.GetDisplayName(rec.Skill);
                    string lvlTxt = rec.Level >= SkillSystem.MaxLevel ? "NÍVEL 10 (MÁX!)" : string.Format("Nível {0} / 10", rec.Level);
                    g.DrawString(sName, tf, Brushes.Gold, card.X + 54, card.Y + 8);
                    g.DrawString(lvlTxt, bf, rec.Level >= SkillSystem.MaxLevel ? Brushes.LimeGreen : Brushes.LightCyan, card.X + 54, card.Y + 30);

                    // XP Bar
                    int barW = card.Width - 20;
                    Rectangle barR = new Rectangle(card.X + 10, card.Y + 54, barW, 16);
                    g.FillRectangle(Brushes.Black, barR);
                    float prog = SkillSystem.GetLevelProgress01(rec);
                    g.FillRectangle(rec.Level >= 10 ? Brushes.Gold : Brushes.SeaGreen, barR.X, barR.Y, (int)(barW * prog), barR.Height);
                    g.DrawRectangle(Pens.DimGray, barR);

                    int nextXP = SkillSystem.GetNextLevelThreshold(rec.Level);
                    string xpTxt = rec.Level >= 10
                        ? string.Format("XP Total: {0} (DOMÍNIO COMPLETO)", rec.TotalXP)
                        : string.Format("XP: {0} / {1} (Faltam {2} XP)", rec.TotalXP, nextXP, Math.Max(0, nextXP - rec.TotalXP));
                    g.DrawString(xpTxt, sf, Brushes.White, card.X + 14, card.Y + 55);

                    // Benefit & Unlocked Recipes Count
                    string ben = SkillSystem.GetLevelBenefitDescription(rec.Skill, rec.Level);
                    g.DrawString("Benefício: " + ben, sf, Brushes.Wheat, new RectangleF(card.X + 10, card.Y + 76, card.Width - 18, 32));

                    int unlockedCount = 0, totalCount = 0;
                    for (int r = 0; r < crafting.Recipes.Count; r++)
                    {
                        SkillType rSt;
                        if (SkillSystem.TryParseSkill(crafting.Recipes[r].RequiredSkill, out rSt) && rSt == rec.Skill)
                        {
                            totalCount++;
                            if (crafting.IsUnlockedBySkill(crafting.Recipes[r], skills)) unlockedCount++;
                        }
                    }
                    g.DrawString(string.Format("Receitas liberadas: {0} / {1}", unlockedCount, totalCount),
                        sf, Brushes.LightGreen, card.X + 10, card.Y + 118);
                }

                DrawSecretCodePopupIfOpen(g, w, h, bf);
            }
        }

        public bool HandleSkillsClick(Point pt, int w, int h, SkillSystem skills, InventorySystem inv, out bool closeModal, out string msg)
        {
            closeModal = false;
            msg = "";
            if (IsTypingSecretCode)
                return HandleSecretCodeModalClick(pt, w, h, skills, inv, out msg);

            int mw = 880, mh = 540;
            int mx = (w - mw) / 2;
            int my = (h - mh) / 2;

            if (new Rectangle(mx + mw - 48, my + 10, 34, 28).Contains(pt)) { closeModal = true; return true; }
            return false;
        }

        private void DrawSecretCodePopupIfOpen(Graphics g, int w, int h, Font bf)
        {
            IsTypingSecretCode = false;
        }

        private bool HandleSecretCodeModalClick(Point pt, int w, int h, SkillSystem skills, InventorySystem inv, out string msg)
        {
            msg = "";
            IsTypingSecretCode = false;
            return false;
        }

        public bool ConfirmSecretCode(SkillSystem skills, InventorySystem inv, out string msg)
        {
            msg = "";
            IsTypingSecretCode = false;
            return false;
        }

        public void DrawConstructionModal(Graphics g, int w, int h, HouseConstructionSystem house, InventorySystem inv, Func<string, Image> getSprite)
        {
            int mw = 700, mh = 470;
            int mx = (w - mw) / 2;
            int my = (h - mh) / 2;

            PixelArtTheme.DrawWoodPanel(g, new Rectangle(mx, my, mw, mh));
            using (Font tf = new Font("Segoe UI", 13.5f, FontStyle.Bold))
            using (Font bf = new Font("Segoe UI", 9.5f, FontStyle.Bold))
            using (Font sf = new Font("Segoe UI", 8.8f, FontStyle.Regular))
            {
                g.DrawString("CONSTRUÇÃO DA RESIDÊNCIA AMAZÔNICA [V]", tf, Brushes.Gold, mx + 20, my + 14);
                PixelArtTheme.DrawWoodButton(g, new Rectangle(mx + mw - 48, my + 12, 34, 28), "X", Color.Crimson, bf);

                Image prev = getSprite(house.GetCurrentSpriteKey());
                using (Brush pb = new SolidBrush(Color.FromArgb(200, 26, 36, 26)))
                {
                    g.FillRectangle(pb, mx + 24, my + 60, 230, 190);
                    g.DrawRectangle(Pens.Gold, mx + 24, my + 60, 230, 190);
                }
                if (prev != null) g.DrawImage(prev, mx + 34, my + 68, 210, 174);

                string status = !house.Data.HasSitePlaced
                    ? "Terreno ainda não escolhido na Fazenda."
                    : (house.IsHouseFinished
                        ? house.GetHouseLevelTitle() + " (CONCLUÍDA!)"
                        : string.Format("Em obra — Etapa {0} de 7", house.Data.Stage));
                g.DrawString(status, bf, Brushes.LightGreen, mx + 24, my + 260);

                int barW = 230;
                g.FillRectangle(Brushes.Black, mx + 24, my + 286, barW, 18);
                int fill = house.Data.HasSitePlaced ? (int)(barW * Math.Min(1f, house.Data.Stage / 7f)) : 0;
                g.FillRectangle(Brushes.ForestGreen, mx + 24, my + 286, fill, 18);
                g.DrawRectangle(Pens.Gold, mx + 24, my + 286, barW, 18);

                int rx = mx + 276;
                string nextTitle;
                List<RecipeIngredient> cost = house.GetNextStepCost(out nextTitle);
                g.DrawString("PRÓXIMA ETAPA / MELHORIA:", bf, Brushes.Khaki, rx, my + 60);
                g.DrawString(nextTitle, tf, Brushes.White, new RectangleF(rx, my + 84, 396, 48));

                int iy = my + 144;
                if (cost.Count == 0 && !house.Data.HasSitePlaced)
                {
                    g.DrawString("Dica: Você também pode construir sua casa peça por peça diretamente no mapa apertando [B] (Modo Construção Modular Tinkerlands)!",
                        sf, Brushes.Wheat, new RectangleF(rx, iy, 390, 90));
                }
                else
                {
                    foreach (RecipeIngredient ing in cost)
                    {
                        int have = inv.GetItemCount(ing.ItemId);
                        ItemDefinition iDef = inv.GetItemDef(ing.ItemId);
                        bool ok = have >= ing.Quantity;
                        Image iSpr = iDef != null ? getSprite(iDef.SpriteKey) : null;
                        if (iSpr != null) g.DrawImage(iSpr, rx, iy - 2, 22, 22);
                        g.DrawString(string.Format("{0}: {1} / {2}{3}", iDef != null ? iDef.Name : ing.ItemId, have, ing.Quantity, ok ? "" : " (FALTA)"),
                            bf, ok ? Brushes.LightGreen : Brushes.Salmon, rx + 28, iy);
                        iy += 30;
                    }
                }

                if (!house.Data.HasSitePlaced)
                {
                    PixelArtTheme.DrawWoodButton(g, new Rectangle(mx + 24, my + 392, 650, 48),
                        "ESCOLHER TERRENO NA FAZENDA (PRÉVIA VERDE/VERMELHO)", Color.SeaGreen, bf);
                }
                else
                {
                    bool canAdv = house.CanAdvance(inv);
                    string btnTxt = house.Data.Stage < 7 ? "CONSTRUIR PRÓXIMA ETAPA DA CASA" : "MELHORAR RESIDÊNCIA PARA PRÓXIMO NÍVEL";
                    PixelArtTheme.DrawWoodButton(g, new Rectangle(mx + 24, my + 392, 650, 48),
                        btnTxt, canAdv ? Color.SeaGreen : Color.DimGray, bf);
                }
            }
        }

        public bool HandleConstructionClick(Point pt, int w, int h, HouseConstructionSystem house, InventorySystem inv, string currentBiome, out bool closeModal, out string msg)
        {
            closeModal = false;
            msg = "";
            int mw = 700, mh = 470;
            int mx = (w - mw) / 2;
            int my = (h - mh) / 2;

            if (new Rectangle(mx + mw - 48, my + 12, 34, 28).Contains(pt)) { closeModal = true; return true; }

            if (new Rectangle(mx + 24, my + 392, 650, 48).Contains(pt))
            {
                if (!house.Data.HasSitePlaced)
                {
                    if (!string.Equals(currentBiome, "Fazenda", StringComparison.OrdinalIgnoreCase))
                    {
                        msg = "Vá para a Fazenda para escolher o terreno da sua casa!";
                        return true;
                    }
                    house.IsInPlacementMode = true;
                    closeModal = true;
                    msg = "Modo Construção ativo! Posicione no terreno VERDE e pressione [Espaço]/Clique ([R] girar, [ESC] cancelar).";
                    return true;
                }
                house.AdvanceConstructionOrUpgrade(inv, out msg);
                return true;
            }
            return false;
        }

        public Rectangle GetContainerSlotRect(int slotIndex, int w, int h)
        {
            int mw = 540, mh = 356;
            int mx = (w - mw) / 2;
            int my = (h - mh) / 2;
            int col = slotIndex % 6;
            int row = slotIndex / 6;
            return new Rectangle(mx + 24 + col * 82, my + 86 + row * 82, 72, 72);
        }

        public int GetContainerSlotAtPoint(Point pt, int w, int h)
        {
            for (int i = 0; i < 12; i++)
                if (GetContainerSlotRect(i, w, h).Contains(pt)) return i;
            return -1;
        }

        public void DrawContainerModal(Graphics g, int w, int h, PlacedObject container, InventorySystem inv, Func<string, Image> getSprite)
        {
            if (container == null) return;
            container.EnsureContainerSlots();
            int mw = 540, mh = 356;
            int mx = (w - mw) / 2;
            int my = (h - mh) / 2;

            PixelArtTheme.DrawWoodPanel(g, new Rectangle(mx, my, mw, mh));
            using (Font tf = new Font("Segoe UI", 12.5f, FontStyle.Bold))
            using (Font bf = new Font("Segoe UI", 8.8f, FontStyle.Bold))
            using (Font sf = new Font("Segoe UI", 8f, FontStyle.Regular))
            {
                g.DrawString("ARMAZENAMENTO — " + container.Name.ToUpperInvariant(), tf, Brushes.Gold, mx + 18, my + 14);
                PixelArtTheme.DrawWoodButton(g, new Rectangle(mx + mw - 46, my + 12, 32, 26), "X", Color.Crimson, bf);

                g.DrawString("Arraste itens (inclusive ferramentas) entre mochila, container e chão.", bf, Brushes.Wheat, mx + 18, my + 48);
                g.DrawString("Clique Dir: dividir pilha | Clique Esq: arrastar ou retirar", sf, Brushes.LightGoldenrodYellow, mx + 18, my + 66);

                for (int i = 0; i < 12; i++)
                {
                    Rectangle r = GetContainerSlotRect(i, w, h);
                    PixelArtTheme.DrawSlotFrame(g, r, false);
                    InventorySlot cs = container.ContainerSlots[i];
                    if (!cs.IsEmpty())
                    {
                        ItemDefinition def = inv.GetItemDef(cs.ItemId);
                        Image spr = def != null ? getSprite(def.SpriteKey) : null;
                        if (spr != null) g.DrawImage(spr, r.X + 12, r.Y + 8, 46, 46);
                        if (cs.Quantity > 1)
                            g.DrawString("x" + cs.Quantity, bf, Brushes.White, r.X + 6, r.Y + 52);
                    }
                }

                InventorySlot sel = inv.GetSelectedSlot();
                ItemDefinition sDef = !sel.IsEmpty() ? inv.GetItemDef(sel.ItemId) : null;
                string depLbl = sDef != null
                    ? string.Format("GUARDAR ITEM EQUIPADO: {0} (x{1})", sDef.Name, sel.Quantity)
                    : "SELECIONE OU ARRASTE UM ITEM DA HOTBAR PARA GUARDAR";
                PixelArtTheme.DrawWoodButton(g, new Rectangle(mx + 24, my + 278, mw - 48, 44), depLbl,
                    (sDef != null) ? Color.SeaGreen : Color.DimGray, bf);
            }
        }

        public bool HandleContainerClick(Point pt, int w, int h, PlacedObject container, MasonryAndPlacementSystem placed, InventorySystem inv, out bool closeModal, out string msg)
        {
            closeModal = false;
            msg = "";
            if (container == null) return false;
            int mw = 540, mh = 356;
            int mx = (w - mw) / 2;
            int my = (h - mh) / 2;

            if (new Rectangle(mx + mw - 46, my + 12, 32, 26).Contains(pt)) { closeModal = true; return true; }

            if (new Rectangle(mx + 24, my + 278, mw - 48, 44).Contains(pt))
            {
                if (placed.DepositToContainer(container, inv, inv.SelectedHotbarIndex, 1))
                    msg = "Item guardado em " + container.Name + "!";
                else
                    msg = "Selecione um item na hotbar ou libere espaço em " + container.Name + ".";
                return true;
            }
            return false;
        }

        // =====================================================================
        // 10-SLOT SHIPPING BIN MODAL (Caixa de Remessas ao lado do Armazém)
        // =====================================================================
        public Rectangle GetShippingBinSlotRect(int slotIndex, int w, int h)
        {
            int mw = 580, mh = 390;
            int mx = (w - mw) / 2;
            int my = (h - mh) / 2;
            int col = slotIndex % 5;
            int row = slotIndex / 5;
            return new Rectangle(mx + 34 + col * 104, my + 92 + row * 100, 92, 90);
        }

        public int GetShippingBinSlotAtPoint(Point pt, int w, int h)
        {
            for (int i = 0; i < ShippingBinSystem.BinSlotCount; i++)
                if (GetShippingBinSlotRect(i, w, h).Contains(pt)) return i;
            return -1;
        }

        public void DrawShippingBinModal(Graphics g, int w, int h, ShippingBinSystem shipping, InventorySystem inv, Func<string, Image> getSprite)
        {
            if (shipping == null) return;
            shipping.EnsureSlots();
            int mw = 580, mh = 390;
            int mx = (w - mw) / 2;
            int my = (h - mh) / 2;

            PixelArtTheme.DrawWoodPanel(g, new Rectangle(mx, my, mw, mh));
            using (Font tf = new Font("Segoe UI", 12.5f, FontStyle.Bold))
            using (Font bf = new Font("Segoe UI", 8.8f, FontStyle.Bold))
            using (Font sf = new Font("Segoe UI", 7.8f, FontStyle.Regular))
            {
                g.DrawString("CAIXA DE REMESSAS (10 SLOTS — VENDA NO FIM DO DIA)", tf, Brushes.Gold, mx + 18, my + 14);
                PixelArtTheme.DrawWoodButton(g, new Rectangle(mx + mw - 46, my + 12, 32, 26), "X", Color.Crimson, bf);

                g.DrawString("Arraste produtos da hotbar para depositar ou retire antes do fechamento do dia.", bf, Brushes.Wheat, mx + 18, my + 48);
                g.DrawString("Ferramentas não são aceitas na remessa. Botão Dir: dividir pilha.", sf, Brushes.LightGoldenrodYellow, mx + 18, my + 68);

                for (int i = 0; i < ShippingBinSystem.BinSlotCount; i++)
                {
                    Rectangle r = GetShippingBinSlotRect(i, w, h);
                    PixelArtTheme.DrawSlotFrame(g, r, false);
                    InventorySlot sl = shipping.Slots[i];
                    if (!sl.IsEmpty())
                    {
                        ItemDefinition def = inv.GetItemDef(sl.ItemId);
                        Image spr = def != null ? getSprite(def.SpriteKey) : null;
                        if (spr != null) g.DrawImage(spr, r.X + 24, r.Y + 6, 42, 42);
                        g.DrawString("x" + sl.Quantity, bf, Brushes.White, r.X + 6, r.Y + 50);
                        int est = (def != null ? def.SellPrice * sl.Quantity : 0);
                        g.DrawString(est + "G", sf, Brushes.Gold, r.X + 6, r.Y + 68);
                    }
                    else
                    {
                        g.DrawString((i + 1).ToString(), sf, Brushes.Gray, r.X + 6, r.Y + 4);
                    }
                }

                int totalEst = shipping.GetEstimatedTotalValue(inv);
                int totalItems = shipping.GetTotalItemCount();
                g.DrawString(string.Format("Itens depositados: {0}  |  Valor estimado total: {1} Ouro", totalItems, totalEst),
                    bf, Brushes.Gold, mx + 34, my + 300);

                InventorySlot sel = inv.GetSelectedSlot();
                string reject;
                bool canDep = !sel.IsEmpty() && ShippingBinSystem.IsSellableItem(inv, sel.ItemId, out reject);
                ItemDefinition sDef = !sel.IsEmpty() ? inv.GetItemDef(sel.ItemId) : null;
                string btnTxt = canDep && sDef != null
                    ? string.Format("DEPOSITAR EQUIPADO: {0} (x{1} = {2}G)", sDef.Name, sel.Quantity, sDef.SellPrice * sel.Quantity)
                    : "SELECIONE OU ARRASTE UM PRODUTO VENDÁVEL DA HOTBAR";
                PixelArtTheme.DrawWoodButton(g, new Rectangle(mx + 34, my + 328, mw - 68, 42), btnTxt,
                    canDep ? Color.SeaGreen : Color.DimGray, bf);
            }
        }

        public Rectangle GetShippingBinCloseRect(int w, int h)
        {
            int mw = 580, mh = 390;
            return new Rectangle((w - mw) / 2 + mw - 46, (h - mh) / 2 + 12, 32, 26);
        }

        public Rectangle GetShippingBinDepositButtonRect(int w, int h)
        {
            int mw = 580, mh = 390;
            return new Rectangle((w - mw) / 2 + 34, (h - mh) / 2 + 328, mw - 68, 42);
        }

        // =====================================================================
        // DAILY ACCOUNTING SCREEN (Tela de Contabilidade Diária)
        // =====================================================================
        public Rectangle GetAccountingContinueButtonRect(int w, int h)
        {
            int mw = 680, mh = 490;
            int mx = (w - mw) / 2;
            int my = (h - mh) / 2;
            return new Rectangle(mx + (mw - 240) / 2, my + mh - 62, 240, 44);
        }

        public void DrawDailyAccountingScreen(Graphics g, int w, int h, DailyAccountingReport report, Func<string, Image> getSprite)
        {
            using (Brush dark = new SolidBrush(Color.FromArgb(228, 10, 12, 18)))
                g.FillRectangle(dark, 0, 0, w, h);

            if (report == null) return;
            int mw = 680, mh = 490;
            int mx = (w - mw) / 2;
            int my = (h - mh) / 2;

            PixelArtTheme.DrawWoodPanel(g, new Rectangle(mx, my, mw, mh));
            using (Font titleF = new Font("Segoe UI", 14f, FontStyle.Bold))
            using (Font subF = new Font("Segoe UI", 10f, FontStyle.Bold))
            using (Font rowF = new Font("Segoe UI", 9.5f, FontStyle.Regular))
            using (Font boldF = new Font("Segoe UI", 10f, FontStyle.Bold))
            using (Brush rowBg = new SolidBrush(Color.FromArgb(145, 28, 22, 16)))
            {
                g.DrawString("CONTABILIDADE DIÁRIA — FECHAMENTO DO EXPEDIENTE", titleF, Brushes.Gold, mx + 24, my + 18);
                g.DrawString("Data encerrada: " + (report.ClosedDateFormatted ?? ""), subF, Brushes.Wheat, mx + 24, my + 48);

                // Table header
                Rectangle hdr = new Rectangle(mx + 24, my + 78, mw - 48, 28);
                g.FillRectangle(Brushes.SaddleBrown, hdr);
                g.DrawString("Produto", subF, Brushes.Gold, hdr.X + 44, hdr.Y + 4);
                g.DrawString("Qtd", subF, Brushes.Gold, hdr.X + 320, hdr.Y + 4);
                g.DrawString("Unitário", subF, Brushes.Gold, hdr.X + 400, hdr.Y + 4);
                g.DrawString("Total", subF, Brushes.Gold, hdr.X + 520, hdr.Y + 4);

                int y = my + 112;
                if (report.Lines == null || report.Lines.Count == 0)
                {
                    g.FillRectangle(rowBg, mx + 24, y, mw - 48, 44);
                    g.DrawString("Nenhum produto depositado na Caixa de Remessas hoje.", rowF, Brushes.LightGray, mx + 140, y + 12);
                }
                else
                {
                    int maxRows = Math.Min(7, report.Lines.Count);
                    for (int i = 0; i < maxRows; i++)
                    {
                        ShippingSaleLine ln = report.Lines[i];
                        Rectangle rr = new Rectangle(mx + 24, y + i * 34, mw - 48, 30);
                        g.FillRectangle(rowBg, rr);
                        Image spr = getSprite != null ? getSprite(ln.SpriteKey) : null;
                        if (spr != null) g.DrawImage(spr, rr.X + 8, rr.Y + 3, 24, 24);
                        g.DrawString(ln.ItemName, rowF, Brushes.White, rr.X + 42, rr.Y + 5);
                        g.DrawString(ln.Quantity.ToString(), rowF, Brushes.LightCyan, rr.X + 324, rr.Y + 5);
                        g.DrawString(ln.UnitPrice + " G", rowF, Brushes.Wheat, rr.X + 402, rr.Y + 5);
                        g.DrawString(ln.TotalPrice + " G", boldF, Brushes.Gold, rr.X + 520, rr.Y + 5);
                    }
                    if (report.Lines.Count > maxRows)
                    {
                        g.DrawString(string.Format("... e mais {0} produto(s) vendidos.", report.Lines.Count - maxRows),
                            rowF, Brushes.Silver, mx + 34, y + maxRows * 34 + 4);
                    }
                }

                int sumY = my + mh - 146;
                g.DrawLine(Pens.Goldenrod, mx + 24, sumY, mx + mw - 24, sumY);
                g.DrawString("Produtos comercializados: " + report.TotalItemsSold, subF, Brushes.Wheat, mx + 28, sumY + 10);
                if (report.BonusGold > 0)
                {
                    g.DrawString(string.Format("{0}: +{1} G", report.BonusDescription, report.BonusGold),
                        subF, Brushes.LightGreen, mx + 28, sumY + 32);
                }
                g.DrawString("TOTAL ARRECADADO NO DIA: " + report.GrandTotalGold + " Ouro",
                    titleF, Brushes.Gold, mx + 28, sumY + 56);

                Rectangle contBtn = GetAccountingContinueButtonRect(w, h);
                PixelArtTheme.DrawWoodButton(g, contBtn, "CONTINUAR (PRÓXIMO DIA)", Color.SeaGreen, subF);
            }
        }

        public void DrawModularBuildModeBanner(Graphics g, int viewW, ModularBuildingSystem modular, InventorySystem inv, Func<string, Image> getSprite)
        {
            if (modular == null || !modular.IsBuildModeActive) return;

            Rectangle bar = new Rectangle((viewW - 760) / 2, 48, 760, 68);
            PixelArtTheme.DrawWoodPanel(g, bar);
            using (Font tf = new Font("Segoe UI", 9.5f, FontStyle.Bold))
            using (Font sf = new Font("Segoe UI", 8.2f, FontStyle.Bold))
            {
                ItemDefinition def = inv.GetItemDef(modular.SelectedPieceItemId);
                string pName = def != null ? def.Name : modular.SelectedPieceItemId;
                int count = inv.GetItemCount(modular.SelectedPieceItemId);
                Image spr = def != null ? getSprite(def.SpriteKey) : null;
                if (spr != null) g.DrawImage(spr, bar.X + 14, bar.Y + 10, 46, 46);

                g.DrawString(string.Format("MODO CONSTRUÇÃO TINKERLANDS [B] — Peça: {0} (Na mochila: {1})", pName, count),
                    tf, Brushes.Gold, bar.X + 70, bar.Y + 8);
                g.DrawString("Clique Esq/[Espaço]: Construir  |  [X]/Clique Meio: Remover Peça  |  [Q]/[Tab]: Trocar Peça  |  Clique Dir/[ESC]: Sair",
                    sf, Brushes.Wheat, bar.X + 70, bar.Y + 28);
                g.DrawString(modular.CursorValidationMessage ?? "",
                    sf, modular.CursorIsValid ? Brushes.LightGreen : Brushes.Salmon, bar.X + 70, bar.Y + 46);
            }
        }
    }
}
