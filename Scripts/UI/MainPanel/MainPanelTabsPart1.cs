using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using VilaYacanto.Crafting;
using VilaYacanto.Inventory;
using VilaYacanto.NPCs;
using VilaYacanto.Player;
using VilaYacanto.Quests;
using VilaYacanto.Skills;
using VilaYacanto.Social;
using VilaYacanto.Story;
using VilaYacanto.World;

namespace VilaYacanto.UI.MainPanel
{
    public partial class MainPanelController
    {
        // =====================================================================
        // 5.1. ABA INVENTÁRIO (10 Slots, Drag-and-Drop, Dividir Pilhas, Detalhes)
        // =====================================================================
        private void DrawInventoryTab(Graphics g, Rectangle c, MainPanelContext ctx)
        {
            InventorySystem inv = ctx.Inventory;
            using (Font tf = new Font("Segoe UI", F(12f), FontStyle.Bold))
            using (Font bf = new Font("Segoe UI", F(9.2f), FontStyle.Bold))
            using (Font sf = new Font("Segoe UI", F(8.4f), FontStyle.Regular))
            {
                g.DrawString(string.Format("MOCHILA DO SOBREVIVENTE ({0} / {1} ESPAÇOS OCUPADOS)",
                    inv.GetUsedSlotCount(), InventorySystem.TotalSlots), tf, Brushes.Gold, c.X + 24, c.Y + 16);
                g.DrawString("Arraste com o mouse para mover/trocar/empilhar, ou use [DIVIDIR PILHA] para separar metade em um espaço livre.",
                    sf, Brushes.Wheat, c.X + 24, c.Y + 38);

                // 5x4 Grid of the 20 Backpack Slots (Slots 1-10 linked to Hotbar, 11-20 extended backpack)
                for (int i = 0; i < InventorySystem.TotalSlots; i++)
                {
                    Rectangle sr = GetInventorySlotRect(c, i);
                    bool sel = (i == SelectedInventorySlot || i == inv.SelectedHotbarIndex);
                    PixelArtTheme.DrawSlotFrame(g, sr, sel);
                    string keyLbl = i < 9 ? ("[" + (i + 1) + "]") : (i == 9 ? "[0]" : ("#" + (i + 1)));
                    g.DrawString(keyLbl, sf, i < 10 ? Brushes.Khaki : Brushes.Silver, sr.X + 5, sr.Y + 3);

                    InventorySlot sl = inv.Slots[i];
                    if (!sl.IsEmpty())
                    {
                        ItemDefinition def = inv.GetItemDef(sl.ItemId);
                        if (def != null)
                        {
                            Image ic = ctx.GetSprite(def.SpriteKey);
                            if (ic != null) g.DrawImage(ic, new Rectangle(sr.X + 24, sr.Y + 14, 42, 42));
                            if (sl.Quantity > 1)
                                g.DrawString("x" + sl.Quantity, bf, Brushes.White, sr.Right - 36, sr.Bottom - 20);
                            else if (def.Category == ItemCategory.Tool && sl.ToolLevel > 1)
                                g.DrawString("Nv." + sl.ToolLevel, sf, Brushes.Gold, sr.Right - 34, sr.Bottom - 18);
                        }
                    }
                }

                // Bottom Resource Summary Box on Left (below 5x4 grid)
                Rectangle resBox = new Rectangle(c.X + 24, c.Y + 374, 524, 96);
                using (Brush rb = new SolidBrush(Color.FromArgb(200, 28, 20, 14)))
                {
                    g.FillRectangle(rb, resBox);
                    g.DrawRectangle(Pens.SaddleBrown, resBox);
                }
                g.DrawString("RESUMO DE MATERIAIS E SUPRIMENTOS (MOCHILA 20 SLOTS):", bf, Brushes.Gold, resBox.X + 12, resBox.Y + 6);
                string[] sumIds = { "madeira", "pedra", "fibra", "cipo", "item_flecha", "carne", "pena", "pele", "osso", "ovo_comum", "ovo_pato", "argila" };
                for (int k = 0; k < sumIds.Length; k++)
                {
                    int col = k % 4;
                    int row = k / 4;
                    ItemDefinition sDef = inv.GetItemDef(sumIds[k]);
                    int qty = inv.GetItemCount(sumIds[k]);
                    int sx = resBox.X + 12 + col * 128;
                    int sy = resBox.Y + 28 + row * 22;
                    Image sic = sDef != null ? ctx.GetSprite(sDef.SpriteKey) : null;
                    if (sic != null) g.DrawImage(sic, new Rectangle(sx, sy, 18, 18));
                    g.DrawString(string.Format("{0}: {1}", sDef != null ? sDef.Name.Split(' ')[0] : sumIds[k], qty),
                        sf, qty > 0 ? Brushes.LightGreen : Brushes.Gray, sx + 22, sy + 1);
                }

                // Right Item Details & Actions Panel
                Rectangle detBox = new Rectangle(c.X + 566, c.Y + 16, Math.Max(418, c.Width - 580), Math.Max(430, c.Height - 28));
                using (Brush db = new SolidBrush(Color.FromArgb(215, 32, 22, 16)))
                {
                    g.FillRectangle(db, detBox);
                    g.DrawRectangle(Pens.Gold, detBox);
                }

                int idx = Math.Max(0, Math.Min(InventorySystem.TotalSlots - 1, SelectedInventorySlot));
                InventorySlot curSlot = inv.Slots[idx];
                if (curSlot.IsEmpty())
                {
                    g.DrawString(string.Format("ESPAÇO {0} (VAZIO)", idx + 1), tf, Brushes.Silver, detBox.X + 20, detBox.Y + 24);
                    g.DrawString("Selecione um item nos 20 espaços da mochila ao lado para ver suas propriedades, equipá-lo na mão principal ou dividir pilhas.",
                        sf, Brushes.Wheat, new RectangleF(detBox.X + 20, detBox.Y + 64, 376, 80));
                }
                else
                {
                    ItemDefinition def = inv.GetItemDef(curSlot.ItemId);
                    Image bigIc = def != null ? ctx.GetSprite(def.SpriteKey) : null;
                    if (bigIc != null) g.DrawImage(bigIc, new Rectangle(detBox.X + 20, detBox.Y + 20, 72, 72));

                    string title = def != null ? def.Name : curSlot.ItemId;
                    if (def != null && def.Category == ItemCategory.Tool && curSlot.ToolLevel > 1)
                        title += " (" + inv.GetToolTierName(curSlot.ToolLevel) + ")";
                    g.DrawString(title, tf, Brushes.Gold, detBox.X + 104, detBox.Y + 20);
                    g.DrawString(string.Format("Quantidade no Slot {0}: {1} / {2}", idx + 1, curSlot.Quantity, def != null ? def.MaxStack : 1),
                        bf, Brushes.LightCyan, detBox.X + 104, detBox.Y + 48);
                    g.DrawString(string.Format("Categoria: {0}  •  Total na Mochila: {1}", def != null ? def.Category.ToString() : "-", inv.GetItemCount(curSlot.ItemId)),
                        sf, Brushes.Khaki, detBox.X + 104, detBox.Y + 70);

                    g.DrawString("DESCRIÇÃO DO ITEM:", bf, Brushes.Gold, detBox.X + 20, detBox.Y + 110);
                    g.DrawString(def != null ? def.Description : "", sf, Brushes.WhiteSmoke, new RectangleF(detBox.X + 20, detBox.Y + 132, 376, 56));

                    g.DrawString(string.Format("Valor de Venda: {0} Ouro  |  Restaura Energia: +{1}",
                        def != null ? def.SellPrice : 0, def != null ? def.EnergyRestore : 0),
                        bf, Brushes.LightGreen, detBox.X + 20, detBox.Y + 198);

                    bool canSplit = (def != null && def.Stackable && curSlot.Quantity > 1 && inv.GetUsedSlotCount() < InventorySystem.TotalSlots);
                    PixelArtTheme.DrawWoodButton(g, new Rectangle(detBox.X + 20, detBox.Y + 250, 378, 42),
                        "EQUIPAR NA MÃO PRINCIPAL (HOTBAR)", Color.SeaGreen, bf);
                    PixelArtTheme.DrawWoodButton(g, new Rectangle(detBox.X + 20, detBox.Y + 306, 378, 42),
                        canSplit ? string.Format("DIVIDIR PILHA ({0} + {1})", curSlot.Quantity - curSlot.Quantity / 2, curSlot.Quantity / 2) : "DIVIDIR PILHA (EXIGE PILHA > 1 E SLOT LIVRE)",
                        canSplit ? Color.DarkGoldenrod : Color.DimGray, bf);
                }
            }
        }

        private bool HandleInventoryTabClick(Point pt, MouseButtons button, Rectangle c, MainPanelContext ctx,
            out int startDragSlot, out string statusBanner)
        {
            startDragSlot = -1;
            statusBanner = "";
            InventorySystem inv = ctx.Inventory;

            for (int i = 0; i < InventorySystem.TotalSlots; i++)
            {
                if (GetInventorySlotRect(c, i).Contains(pt))
                {
                    SelectedInventorySlot = i;
                    inv.SelectedHotbarIndex = i;
                    if (!inv.Slots[i].IsEmpty())
                    {
                        if (button == MouseButtons.Right)
                        {
                            int newSlot;
                            if (inv.SplitStack(i, out newSlot))
                            {
                                statusBanner = string.Format("Pilha dividida entre os espaços {0} e {1} da mochila!", i + 1, newSlot + 1);
                                if (ctx.PlaySound != null) ctx.PlaySound("menu_click.wav");
                            }
                            else
                            {
                                statusBanner = inv.LastFullBackpackMessage;
                            }
                        }
                        else if (button == MouseButtons.Left)
                        {
                            startDragSlot = i;
                        }
                    }
                    if (ctx.PlaySound != null) ctx.PlaySound("menu_click.wav");
                    return true;
                }
            }

            Rectangle detBox = new Rectangle(c.X + 566, c.Y + 16, Math.Max(418, c.Width - 580), Math.Max(430, c.Height - 28));
            int idx = Math.Max(0, Math.Min(InventorySystem.TotalSlots - 1, SelectedInventorySlot));
            if (new Rectangle(detBox.X + 20, detBox.Y + 250, 378, 42).Contains(pt))
            {
                inv.SelectedHotbarIndex = idx;
                statusBanner = string.Format("Espaço {0} selecionado como item ativo na barra rápida!", idx + 1);
                if (ctx.PlaySound != null) ctx.PlaySound("menu_click.wav");
                return true;
            }
            if (new Rectangle(detBox.X + 20, detBox.Y + 306, 378, 42).Contains(pt))
            {
                int targetSlot;
                if (inv.SplitStack(idx, out targetSlot))
                {
                    statusBanner = string.Format("Pilha dividida! Metade movida para o Espaço {0}.", targetSlot + 1);
                    if (ctx.PlaySound != null) ctx.PlaySound("coin_chime.wav");
                }
                else
                {
                    statusBanner = "Para dividir uma pilha, selecione um item com quantidade >= 2 e tenha ao menos 1 slot livre nos 20 espaços.";
                }
                return true;
            }
            return true;
        }

        // =====================================================================
        // 5.2. ABA CRAFTING (Receitas, Categorias, Materiais, Profissões, Estações)
        // =====================================================================
        private void DrawCraftingTab(Graphics g, Rectangle c, MainPanelContext ctx)
        {
            CraftingAndConstructionUI ui = ctx.CraftUi;
            CraftingSystem crafting = ctx.Crafting;
            InventorySystem inv = ctx.Inventory;
            SkillSystem skills = ctx.Skills;

            using (Font tf = new Font("Segoe UI", F(11.5f), FontStyle.Bold))
            using (Font bf = new Font("Segoe UI", F(8.8f), FontStyle.Bold))
            using (Font sf = new Font("Segoe UI", F(8.0f), FontStyle.Regular))
            {
                // 9 Category Sub-Tabs (full width cleanly distributed now that Secret Code button is removed)
                int catTabW = Math.Max(89, (c.Width - 28) / CraftingSystem.Categories.Length - 3);
                for (int i = 0; i < CraftingSystem.Categories.Length; i++)
                {
                    Rectangle tab = new Rectangle(c.X + 12 + i * (catTabW + 3), c.Y + 10, catTabW, 28);
                    Color col = (i == ui.SelectedCategoryIndex) ? Color.DarkGoldenrod : Color.FromArgb(62, 48, 36);
                    PixelArtTheme.DrawWoodButton(g, tab, CraftingSystem.Categories[i], col, sf);
                }

                string activeCat = CraftingSystem.Categories[Math.Max(0, Math.Min(CraftingSystem.Categories.Length - 1, ui.SelectedCategoryIndex))];
                List<CraftingRecipe> list = crafting.GetByCategory(activeCat);
                if (ui.SelectedRecipeIndex >= list.Count) ui.SelectedRecipeIndex = Math.Max(0, list.Count - 1);
                if (ui.RecipeScrollOffset > Math.Max(0, list.Count - 7)) ui.RecipeScrollOffset = Math.Max(0, list.Count - 7);

                // Left Recipe List (7 visible rows + Scroll buttons)
                Rectangle listRect = new Rectangle(c.X + 12, c.Y + 46, 440, 366);
                using (Brush lb = new SolidBrush(Color.FromArgb(205, 26, 18, 14)))
                using (Brush sb = new SolidBrush(Color.FromArgb(225, 96, 68, 34)))
                {
                    g.FillRectangle(lb, listRect);
                    g.DrawRectangle(Pens.SaddleBrown, listRect);

                    for (int rowIdx = 0; rowIdx < 7; rowIdx++)
                    {
                        int i = ui.RecipeScrollOffset + rowIdx;
                        if (i >= list.Count) break;
                        CraftingRecipe r = list[i];
                        Rectangle row = new Rectangle(listRect.X + 6, listRect.Y + 6 + rowIdx * 50, listRect.Width - 12, 46);
                        if (i == ui.SelectedRecipeIndex) g.FillRectangle(sb, row);
                        g.DrawRectangle(i == ui.SelectedRecipeIndex ? Pens.Gold : Pens.DimGray, row);

                        ItemDefinition outDef = inv.GetItemDef(r.OutputItemId);
                        Image spr = outDef != null ? ctx.GetSprite(outDef.SpriteKey) : null;
                        if (spr != null) g.DrawImage(spr, row.X + 6, row.Y + 6, 34, 34);

                        RecipeCraftState st = crafting.EvaluateState(r, inv, skills);
                        Brush titleB = st == RecipeCraftState.LockedBySkillLevel ? Brushes.Gray : Brushes.White;
                        string subTxt = st == RecipeCraftState.UnlockedAndCraftable ? "Desbloqueada • Materiais prontos"
                            : (st == RecipeCraftState.UnlockedMissingMaterials ? "Desbloqueada • Faltam materiais"
                            : string.Format("Bloqueada • Exige {0} Nível {1}", r.RequiredSkill, r.RequiredLevel));
                        Brush subB = st == RecipeCraftState.UnlockedAndCraftable ? Brushes.LightGreen
                            : (st == RecipeCraftState.UnlockedMissingMaterials ? Brushes.Orange : Brushes.Salmon);

                        g.DrawString(r.Name, bf, titleB, row.X + 46, row.Y + 5);
                        g.DrawString(subTxt, sf, subB, row.X + 46, row.Y + 24);
                    }
                }

                PixelArtTheme.DrawWoodButton(g, new Rectangle(c.X + 12, c.Y + 418, 130, 30), "< ANTERIOR", ui.RecipeScrollOffset > 0 ? Color.SaddleBrown : Color.DimGray, bf);
                g.DrawString(string.Format("{0} receitas (Role com o Scroll)", list.Count), sf, Brushes.Khaki, c.X + 152, c.Y + 425);
                PixelArtTheme.DrawWoodButton(g, new Rectangle(c.X + 322, c.Y + 418, 130, 30), "PRÓXIMA >", (ui.RecipeScrollOffset + 7 < list.Count) ? Color.SaddleBrown : Color.DimGray, bf);

                // Right Recipe Details
                Rectangle detRect = new Rectangle(c.X + 466, c.Y + 46, Math.Max(526, c.Width - 480), Math.Max(402, c.Height - 58));
                using (Brush db = new SolidBrush(Color.FromArgb(210, 32, 22, 16)))
                {
                    g.FillRectangle(db, detRect);
                    g.DrawRectangle(Pens.Gold, detRect);
                }

                if (list.Count > 0 && ui.SelectedRecipeIndex < list.Count)
                {
                    CraftingRecipe sel = list[ui.SelectedRecipeIndex];
                    ItemDefinition outDef = inv.GetItemDef(sel.OutputItemId);
                    Image bigSpr = outDef != null ? ctx.GetSprite(outDef.SpriteKey) : null;
                    if (bigSpr != null) g.DrawImage(bigSpr, detRect.X + 16, detRect.Y + 16, 68, 68);

                    g.DrawString(sel.Name, tf, Brushes.Gold, detRect.X + 96, detRect.Y + 14);
                    int pLvl = skills != null ? skills.GetLevelByName(sel.RequiredSkill) : 1;
                    bool unl = crafting.IsUnlockedBySkill(sel, skills);
                    g.DrawString(string.Format("Profissão Exigida: {0} Nível {1} (Seu Nível: {2})", sel.RequiredSkill, sel.RequiredLevel, pLvl),
                        bf, unl ? Brushes.LightCyan : Brushes.Salmon, detRect.X + 96, detRect.Y + 38);
                    string stName = string.IsNullOrEmpty(sel.RequiredStation) ? "Fabricação Manual / Bancada Básica" : sel.RequiredStation;
                    g.DrawString(string.Format("Estação: {0}  •  Produz: {1}x  •  Na mochila: {2}", stName, sel.OutputQuantity, inv.GetItemCount(sel.OutputItemId)),
                        sf, Brushes.Khaki, detRect.X + 96, detRect.Y + 58);
                    g.DrawString(sel.Description, sf, Brushes.WhiteSmoke, new RectangleF(detRect.X + 96, detRect.Y + 78, 414, 36));

                    g.DrawString("MATERIAIS NECESSÁRIOS / DISPONÍVEIS:", bf, Brushes.Gold, detRect.X + 16, detRect.Y + 122);
                    int iy = detRect.Y + 146;
                    foreach (RecipeIngredient ing in sel.Ingredients)
                    {
                        int have = inv.GetItemCount(ing.ItemId);
                        ItemDefinition iDef = inv.GetItemDef(ing.ItemId);
                        string iName = iDef != null ? iDef.Name : ing.ItemId;
                        bool ok = have >= ing.Quantity;
                        Image iSpr = iDef != null ? ctx.GetSprite(iDef.SpriteKey) : null;
                        if (iSpr != null) g.DrawImage(iSpr, detRect.X + 18, iy - 2, 22, 22);
                        g.DrawString(string.Format("{0}: {1} / {2} {3}", iName, have, ing.Quantity, ok ? "(OK)" : "(Faltam " + (ing.Quantity - have) + ")"),
                            bf, ok ? Brushes.LightGreen : Brushes.Salmon, detRect.X + 46, iy);
                        iy += 26;
                    }

                    int maxBatch = crafting.GetMaxCraftable(sel, inv, skills);
                    PixelArtTheme.DrawWoodButton(g, new Rectangle(detRect.X + 16, detRect.Bottom - 54, 240, 40), "FABRICAR 1x",
                        maxBatch >= 1 ? Color.SeaGreen : Color.DimGray, bf);
                    PixelArtTheme.DrawWoodButton(g, new Rectangle(detRect.X + 270, detRect.Bottom - 54, 240, 40),
                        maxBatch >= 5 ? "FABRICAR 5x" : string.Format("FABRICAR MÁX ({0}x)", maxBatch),
                        maxBatch >= 2 ? Color.DarkGoldenrod : Color.DimGray, bf);
                }
            }
        }

        private bool HandleCraftingTabClick(Point pt, Rectangle c, int screenW, int screenH, MainPanelContext ctx, out string statusBanner)
        {
            statusBanner = "";
            CraftingAndConstructionUI ui = ctx.CraftUi;
            CraftingSystem crafting = ctx.Crafting;
            InventorySystem inv = ctx.Inventory;
            SkillSystem skills = ctx.Skills;

            int catTabW = Math.Max(89, (c.Width - 28) / CraftingSystem.Categories.Length - 3);
            for (int i = 0; i < CraftingSystem.Categories.Length; i++)
            {
                if (new Rectangle(c.X + 12 + i * (catTabW + 3), c.Y + 10, catTabW, 28).Contains(pt))
                {
                    ui.SelectedCategoryIndex = i;
                    ui.SelectedRecipeIndex = 0;
                    ui.RecipeScrollOffset = 0;
                    if (ctx.PlaySound != null) ctx.PlaySound("menu_click.wav");
                    return true;
                }
            }

            string activeCat = CraftingSystem.Categories[Math.Max(0, Math.Min(CraftingSystem.Categories.Length - 1, ui.SelectedCategoryIndex))];
            List<CraftingRecipe> list = crafting.GetByCategory(activeCat);

            if (new Rectangle(c.X + 12, c.Y + 418, 130, 30).Contains(pt))
            {
                ui.RecipeScrollOffset = Math.Max(0, ui.RecipeScrollOffset - 7);
                ui.SelectedRecipeIndex = ui.RecipeScrollOffset;
                return true;
            }
            if (new Rectangle(c.X + 322, c.Y + 418, 130, 30).Contains(pt))
            {
                if (ui.RecipeScrollOffset + 7 < list.Count)
                {
                    ui.RecipeScrollOffset += 7;
                    ui.SelectedRecipeIndex = ui.RecipeScrollOffset;
                }
                return true;
            }

            Rectangle listRect = new Rectangle(c.X + 12, c.Y + 46, 440, 366);
            for (int rowIdx = 0; rowIdx < 7; rowIdx++)
            {
                int i = ui.RecipeScrollOffset + rowIdx;
                if (i >= list.Count) break;
                if (new Rectangle(listRect.X + 6, listRect.Y + 6 + rowIdx * 50, listRect.Width - 12, 46).Contains(pt))
                {
                    ui.SelectedRecipeIndex = i;
                    if (ctx.PlaySound != null) ctx.PlaySound("menu_click.wav");
                    return true;
                }
            }

            if (list.Count > 0 && ui.SelectedRecipeIndex < list.Count)
            {
                CraftingRecipe sel = list[ui.SelectedRecipeIndex];
                Rectangle detRect = new Rectangle(c.X + 466, c.Y + 46, Math.Max(526, c.Width - 480), Math.Max(402, c.Height - 58));
                int craftQty = 0;
                if (new Rectangle(detRect.X + 16, detRect.Bottom - 54, 240, 40).Contains(pt))
                    craftQty = 1;
                else if (new Rectangle(detRect.X + 270, detRect.Bottom - 54, 240, 40).Contains(pt))
                {
                    int maxB = crafting.GetMaxCraftable(sel, inv, skills);
                    craftQty = maxB >= 5 ? 5 : Math.Max(1, maxB);
                }

                if (craftQty > 0)
                {
                    if (crafting.Craft(sel, inv, craftQty, out statusBanner, skills))
                    {
                        if (ctx.Story != null) ctx.Story.RecordItemDiscovery(sel.OutputItemId);
                        if (ctx.OnItemCraftedCallback != null) ctx.OnItemCraftedCallback(sel.OutputItemId, Math.Max(1, sel.OutputQuantity * craftQty));
                        if (ctx.PlaySound != null) ctx.PlaySound("coin_chime.wav");
                        if (ctx.AwardXpCallback != null)
                        {
                            SkillType sk;
                            if (!SkillSystem.TryParseSkill(sel.RequiredSkill, out sk)) sk = SkillType.Artesanato;
                            ctx.AwardXpCallback(sk, 22 * craftQty, "Fabricar " + sel.Name);
                        }
                    }
                    else if (ctx.PlaySound != null) ctx.PlaySound("menu_click.wav");
                    return true;
                }
            }
            return true;
        }

        // =====================================================================
        // 5.3. ABA HABILIDADES E PROFISSÕES (9 Profissões Independentes • Níveis 1 a 10)
        // =====================================================================
        private void DrawSkillsTab(Graphics g, Rectangle c, MainPanelContext ctx)
        {
            SkillSystem skills = ctx.Skills;
            CraftingSystem crafting = ctx.Crafting;
            using (Font tf = new Font("Segoe UI", F(11.5f), FontStyle.Bold))
            using (Font bf = new Font("Segoe UI", F(8.8f), FontStyle.Bold))
            using (Font sf = new Font("Segoe UI", F(7.8f), FontStyle.Regular))
            {
                // Left 3x3 Grid of the 9 Professions (click any profession to inspect its level recipes & benefits on the right!)
                for (int i = 0; i < skills.Skills.Count && i < 9; i++)
                {
                    SkillRecord rec = skills.Skills[i];
                    int col = i % 3;
                    int row = i / 3;
                    Rectangle card = new Rectangle(c.X + 12 + col * 204, c.Y + 12 + row * 146, 198, 138);
                    bool sel = (i == SelectedProfessionIndex);
                    using (Brush cb = new SolidBrush(sel ? Color.FromArgb(225, 76, 54, 30) : Color.FromArgb(205, 28, 20, 14)))
                    {
                        g.FillRectangle(cb, card);
                        g.DrawRectangle(sel ? Pens.Gold : Pens.SaddleBrown, card);
                    }

                    Image ic = ctx.GetSprite(SkillSystem.GetIconKey(rec.Skill));
                    if (ic != null) g.DrawImage(ic, card.X + 8, card.Y + 8, 30, 30);

                    g.DrawString(SkillSystem.GetDisplayName(rec.Skill), bf, Brushes.Gold, card.X + 44, card.Y + 6);
                    g.DrawString(string.Format("Nível {0} / 10", rec.Level), bf, rec.Level >= 10 ? Brushes.LimeGreen : Brushes.LightCyan, card.X + 44, card.Y + 24);

                    int barW = card.Width - 16;
                    Rectangle barR = new Rectangle(card.X + 8, card.Y + 46, barW, 13);
                    g.FillRectangle(Brushes.Black, barR);
                    float prog = SkillSystem.GetLevelProgress01(rec);
                    g.FillRectangle(rec.Level >= 10 ? Brushes.Gold : Brushes.SeaGreen, barR.X, barR.Y, (int)(barW * prog), barR.Height);
                    g.DrawRectangle(Pens.DimGray, barR);

                    int nextXP = SkillSystem.GetNextLevelThreshold(rec.Level);
                    g.DrawString(rec.Level >= 10 ? string.Format("XP: {0} (MÁX)", rec.TotalXP) : string.Format("XP: {0} / {1}", rec.TotalXP, nextXP),
                        sf, Brushes.White, card.X + 10, card.Y + 62);
                    g.DrawString("Atual: " + SkillSystem.GetLevelBenefitDescription(rec.Skill, rec.Level),
                        sf, Brushes.Wheat, new RectangleF(card.X + 8, card.Y + 80, card.Width - 14, 52));
                }

                // Right Detail Panel for Selected Profession
                Rectangle det = new Rectangle(c.X + 628, c.Y + 12, Math.Max(366, c.Width - 642), Math.Max(434, c.Height - 24));
                using (Brush db = new SolidBrush(Color.FromArgb(215, 32, 22, 16)))
                {
                    g.FillRectangle(db, det);
                    g.DrawRectangle(Pens.Gold, det);
                }

                int pIdx = Math.Max(0, Math.Min(skills.Skills.Count - 1, SelectedProfessionIndex));
                SkillRecord sRec = skills.Skills[pIdx];
                g.DrawString(SkillSystem.GetDisplayName(sRec.Skill).ToUpperInvariant(), tf, Brushes.Gold, det.X + 14, det.Y + 12);
                g.DrawString(string.Format("Nível Atual: {0} / 10  •  XP Acumulado: {1}", sRec.Level, sRec.TotalXP),
                    bf, Brushes.LightCyan, det.X + 14, det.Y + 38);

                g.DrawString("BENEFÍCIO DESBLOQUEADO:", bf, Brushes.LightGreen, det.X + 14, det.Y + 66);
                g.DrawString(SkillSystem.GetLevelBenefitDescription(sRec.Skill, sRec.Level), sf, Brushes.White, new RectangleF(det.X + 14, det.Y + 86, 338, 34));

                int nextLvl = Math.Min(10, sRec.Level + 1);
                g.DrawString(sRec.Level < 10 ? ("PRÓXIMO BENEFÍCIO (NÍVEL " + nextLvl + "):") : "DOMÍNIO MÁXIMO ATINGIDO (NÍVEL 10):",
                    bf, Brushes.Khaki, det.X + 14, det.Y + 124);
                g.DrawString(SkillSystem.GetLevelBenefitDescription(sRec.Skill, nextLvl), sf, Brushes.Wheat, new RectangleF(det.X + 14, det.Y + 144, 338, 34));

                g.DrawString("RECEITAS LIBERADAS POR NÍVEL:", bf, Brushes.Gold, det.X + 14, det.Y + 184);
                int ry = det.Y + 206;
                int shown = 0;
                for (int r = 0; r < crafting.Recipes.Count && shown < 9; r++)
                {
                    CraftingRecipe cr = crafting.Recipes[r];
                    SkillType rSt;
                    if (SkillSystem.TryParseSkill(cr.RequiredSkill, out rSt) && rSt == sRec.Skill)
                    {
                        bool unl = crafting.IsUnlockedBySkill(cr, skills);
                        g.DrawString(string.Format("[Nv.{0}] {1} ({2})", cr.RequiredLevel, cr.Name, unl ? "Liberada" : "Bloqueada"),
                            sf, unl ? Brushes.LightGreen : Brushes.Gray, det.X + 16, ry);
                        ry += 22;
                        shown++;
                    }
                }
            }
        }

        private bool HandleSkillsTabClick(Point pt, Rectangle c, int screenW, int screenH, MainPanelContext ctx, out string statusBanner)
        {
            statusBanner = "";
            for (int i = 0; i < 9; i++)
            {
                int col = i % 3;
                int row = i / 3;
                Rectangle card = new Rectangle(c.X + 12 + col * 204, c.Y + 12 + row * 146, 198, 138);
                if (card.Contains(pt))
                {
                    SelectedProfessionIndex = i;
                    if (ctx.PlaySound != null) ctx.PlaySound("menu_click.wav");
                    return true;
                }
            }
            return true;
        }

        // =====================================================================
        // 5.4. ABA RELACIONAMENTOS (10 NPCs + Antônio + 5 Personagens Lanita Run)
        // =====================================================================
        private static string GetRelationshipTierName(int hearts)
        {
            if (hearts >= 9) return "Melhor Amigo(a) de Yacanto";
            if (hearts >= 6) return "Grande Amigo(a)";
            if (hearts >= 4) return "Amigo(a) de Confiança";
            if (hearts >= 2) return "Vizinho(a) Amigável";
            if (hearts >= 1) return "Conhecido(a)";
            return "Recém-Chegado(a)";
        }

        private void DrawRelationshipsTab(Graphics g, Rectangle c, MainPanelContext ctx)
        {
            List<NPCData> villagers = ctx.Npcs.Villagers;
            if (SelectedNpcIndex >= villagers.Count) SelectedNpcIndex = Math.Max(0, villagers.Count - 1);
            if (NpcScrollOffset > Math.Max(0, villagers.Count - 6)) NpcScrollOffset = Math.Max(0, villagers.Count - 6);

            using (Font tf = new Font("Segoe UI", F(11.5f), FontStyle.Bold))
            using (Font bf = new Font("Segoe UI", F(8.8f), FontStyle.Bold))
            using (Font sf = new Font("Segoe UI", F(8.0f), FontStyle.Regular))
            {
                // Left List of Villagers (6 visible rows)
                Rectangle listRect = new Rectangle(c.X + 12, c.Y + 12, 460, 396);
                using (Brush lb = new SolidBrush(Color.FromArgb(205, 26, 18, 14)))
                using (Brush sb = new SolidBrush(Color.FromArgb(225, 96, 68, 34)))
                {
                    g.FillRectangle(lb, listRect);
                    g.DrawRectangle(Pens.SaddleBrown, listRect);

                    for (int rowIdx = 0; rowIdx < 6; rowIdx++)
                    {
                        int i = NpcScrollOffset + rowIdx;
                        if (i >= villagers.Count) break;
                        NPCData npc = villagers[i];
                        Rectangle row = new Rectangle(listRect.X + 6, listRect.Y + 6 + rowIdx * 64, listRect.Width - 12, 60);
                        if (i == SelectedNpcIndex) g.FillRectangle(sb, row);
                        g.DrawRectangle(i == SelectedNpcIndex ? Pens.Gold : Pens.DimGray, row);

                        Image port = ctx.GetSprite(npc.PortraitPath) ?? ctx.GetSprite(npc.SpritePath);
                        if (port != null) g.DrawImage(port, new Rectangle(row.X + 6, row.Y + 6, 48, 48));

                        int hearts = npc.GetHearts();
                        NPCProfile prof = NPCProfileRegistry.GetOrCreateProfile(npc);
                        NPCMemoryRecord mem = NPCMemoryManager.GetOrCreate(ctx.Story, npc.Id);
                        bool known = mem.HasMet || npc.FriendshipPoints > 0
                                  || (ctx.Story != null && ctx.Story.Progress.TalkedNpcIds != null && ctx.Story.Progress.TalkedNpcIds.Contains(npc.Id));
                        string catTag = (prof != null && prof.Category == NPCCategory.Principal) ? "★ " : "";
                        string dispName = known ? (catTag + npc.Name + " — " + npc.Title) : (catTag + "??? (Morador ainda não encontrado)");
                        g.DrawString(dispName, bf, known ? Brushes.Gold : Brushes.Gray, row.X + 62, row.Y + 6);
                        string heartStr = new string('♥', hearts) + new string('♡', 10 - hearts);
                        g.DrawString(string.Format("{0} ({1}/10 ♥ • {2} pts)", heartStr, hearts, npc.FriendshipPoints),
                            bf, hearts > 0 ? Brushes.HotPink : Brushes.Silver, row.X + 62, row.Y + 24);
                        g.DrawString(string.Format("Local: {0} ({1})", npc.Biome, npc.GetActivityLabel()),
                            sf, Brushes.Khaki, row.X + 62, row.Y + 42);
                    }
                }

                PixelArtTheme.DrawWoodButton(g, new Rectangle(c.X + 12, c.Y + 414, 130, 30), "< ANTERIOR", NpcScrollOffset > 0 ? Color.SaddleBrown : Color.DimGray, bf);
                g.DrawString(string.Format("{0} moradores em Vila Yacanto", villagers.Count), sf, Brushes.Khaki, c.X + 156, c.Y + 421);
                PixelArtTheme.DrawWoodButton(g, new Rectangle(c.X + 342, c.Y + 414, 130, 30), "PRÓXIMO >", (NpcScrollOffset + 6 < villagers.Count) ? Color.SaddleBrown : Color.DimGray, bf);

                // Right Relationship Details Card
                Rectangle det = new Rectangle(c.X + 486, c.Y + 12, Math.Max(506, c.Width - 500), Math.Max(432, c.Height - 24));
                using (Brush db = new SolidBrush(Color.FromArgb(215, 32, 22, 16)))
                {
                    g.FillRectangle(db, det);
                    g.DrawRectangle(Pens.Gold, det);
                }

                if (villagers.Count > 0 && SelectedNpcIndex < villagers.Count)
                {
                    NPCData sel = villagers[SelectedNpcIndex];
                    Image port = ctx.GetSprite(sel.PortraitPath) ?? ctx.GetSprite(sel.SpritePath);
                    if (port != null) g.DrawImage(port, new Rectangle(det.X + 18, det.Y + 18, 84, 84));

                    int hearts = sel.GetHearts();
                    g.DrawString(sel.Name.ToUpperInvariant(), tf, Brushes.Gold, det.X + 114, det.Y + 16);
                    g.DrawString(sel.Title + "  •  Personalidade: " + sel.Personality, bf, Brushes.LightCyan, det.X + 114, det.Y + 40);
                    g.DrawString("Nível de Relacionamento: " + GetRelationshipTierName(hearts), bf, Brushes.HotPink, det.X + 114, det.Y + 62);

                    // Friendship Progress Bar
                    int barW = 370;
                    Rectangle barR = new Rectangle(det.X + 114, det.Y + 86, barW, 16);
                    g.FillRectangle(Brushes.Black, barR);
                    float fProg = Math.Max(0f, Math.Min(1f, sel.FriendshipPoints / 1000f));
                    g.FillRectangle(Brushes.HotPink, barR.X, barR.Y, (int)(barW * fProg), barR.Height);
                    g.DrawRectangle(Pens.Gold, barR);
                    g.DrawString(string.Format("Amizade: {0} / 1000 ({1} / 10 Corações)", sel.FriendshipPoints, hearts),
                        sf, Brushes.White, barR.X + 8, barR.Y + 1);

                    NPCMemoryRecord selMem = NPCMemoryManager.GetOrCreate(ctx.Story, sel.Id);
                    NPCProfile selProf = NPCProfileRegistry.GetOrCreateProfile(sel);
                    bool talked = selMem.HasMet || sel.FriendshipPoints > 0
                               || (ctx.Story != null && ctx.Story.Progress.TalkedNpcIds != null && ctx.Story.Progress.TalkedNpcIds.Contains(sel.Id));
                    string catName = (selProf != null && selProf.Category == NPCCategory.Principal) ? "Personagem Principal" : "Morador da Vila";
                    g.DrawString("HISTÓRICO & ROTINA (" + catName + "):", bf, Brushes.Gold, det.X + 18, det.Y + 122);
                    g.DrawString(string.Format("Conversas: {0}  |  Presentes dados: {1}  |  Agora em: {2} ({3})",
                        selMem.TotalConversations, selMem.ReceivedGifts.Count, sel.Biome, sel.GetActivityLabel()),
                        sf, Brushes.WhiteSmoke, det.X + 18, det.Y + 144);

                    // Mostra SOMENTE preferências realmente descobertas (nunca revela gostos ocultos antecipadamente!)
                    g.DrawString("PREFERÊNCIAS DESCOBERTAS (Conversas & Presentes):", bf, Brushes.Gold, det.X + 18, det.Y + 174);
                    if (selMem.DiscoveredPreferences.Count == 0)
                    {
                        g.DrawString("Nenhuma preferência descoberta ainda. Converse e entregue presentes para conhecer os gostos deste morador!",
                            sf, Brushes.Silver, new RectangleF(det.X + 18, det.Y + 196, 470, 38));
                    }
                    else
                    {
                        List<string> prefTags = new List<string>();
                        for (int pi = 0; pi < Math.Min(6, selMem.DiscoveredPreferences.Count); pi++)
                        {
                            DiscoveredPreferenceEntry dp = selMem.DiscoveredPreferences[pi];
                            string clsTxt = ((GiftClassification)dp.Classification).ToString().ToUpperInvariant();
                            prefTags.Add(dp.ItemName + " (" + clsTxt + ")");
                        }
                        g.DrawString(string.Join(" • ", prefTags.ToArray()), sf, Brushes.LightGreen, new RectangleF(det.X + 18, det.Y + 196, 470, 38));
                    }

                    g.DrawString("EVENTOS DE AMIZADE DESBLOQUEADOS:", bf, Brushes.Gold, det.X + 18, det.Y + 240);
                    string[] evs =
                    {
                        "[2 ♥] Boas-vindas à Comunidade — Diálogos amigáveis sobre a rotina em Vila Yacanto",
                        "[4 ♥] Confiança da Vizinhança — Histórias sobre a floresta amazônica e o passado da vila",
                        "[6 ♥] Convite Residencial — Visita acolhedora e dicas especiais de profissão",
                        "[8 ♥] Segredos do Vale — Relatos sobre a noite do acidente do avião P-32",
                        "[10 ♥] Laço Inquebrável — Melhor Amigo(a) de Vila Yacanto!"
                    };
                    int[] reqH = { 2, 4, 6, 8, 10 };
                    for (int e = 0; e < evs.Length; e++)
                    {
                        bool evOk = hearts >= reqH[e];
                        g.DrawString((evOk ? "✔ " : "🔒 ") + evs[e], sf, evOk ? Brushes.Khaki : Brushes.Gray, det.X + 20, det.Y + 266 + e * 28);
                    }
                }
            }
        }

        private bool HandleRelationshipsTabClick(Point pt, Rectangle c, MainPanelContext ctx, out string statusBanner)
        {
            statusBanner = "";
            List<NPCData> villagers = ctx.Npcs.Villagers;
            if (new Rectangle(c.X + 12, c.Y + 414, 130, 30).Contains(pt))
            {
                NpcScrollOffset = Math.Max(0, NpcScrollOffset - 6);
                SelectedNpcIndex = NpcScrollOffset;
                return true;
            }
            if (new Rectangle(c.X + 342, c.Y + 414, 130, 30).Contains(pt))
            {
                if (NpcScrollOffset + 6 < villagers.Count)
                {
                    NpcScrollOffset += 6;
                    SelectedNpcIndex = NpcScrollOffset;
                }
                return true;
            }

            Rectangle listRect = new Rectangle(c.X + 12, c.Y + 12, 460, 396);
            for (int rowIdx = 0; rowIdx < 6; rowIdx++)
            {
                int i = NpcScrollOffset + rowIdx;
                if (i >= villagers.Count) break;
                if (new Rectangle(listRect.X + 6, listRect.Y + 6 + rowIdx * 64, listRect.Width - 12, 60).Contains(pt))
                {
                    SelectedNpcIndex = i;
                    if (ctx.PlaySound != null) ctx.PlaySound("menu_click.wav");
                    return true;
                }
            }
            return true;
        }

        // =====================================================================
        // 5.5. ABA MAPA (Mapa Geral e Local, Regiões Descobertas, Posição do Jogador)
        // =====================================================================
        private void DrawMapTab(Graphics g, Rectangle c, MainPanelContext ctx)
        {
            ctx.Story.EnsureListsInitialized();
            ctx.Story.RecordBiomeVisited(ctx.World.CurrentBiome);
            List<string> discovered = ctx.Story.Progress.DiscoveredBiomes;

            string[] allBiomes = { "Fazenda", "Vila", "Montanha", "Praia", "Mina" };
            using (Font tf = new Font("Segoe UI", F(11.5f), FontStyle.Bold))
            using (Font bf = new Font("Segoe UI", F(8.8f), FontStyle.Bold))
            using (Font sf = new Font("Segoe UI", F(8.0f), FontStyle.Regular))
            {
                // Top Region Selector Buttons
                for (int i = 0; i < allBiomes.Length; i++)
                {
                    string b = allBiomes[i];
                    bool isDisc = discovered.Contains(b);
                    bool isSel = string.Equals(SelectedMapBiome, b, StringComparison.OrdinalIgnoreCase);
                    Rectangle btn = new Rectangle(c.X + 14 + i * 194, c.Y + 12, 186, 32);
                    Color col = isSel ? Color.DarkGoldenrod : (isDisc ? Color.FromArgb(56, 78, 48) : Color.FromArgb(48, 44, 42));
                    PixelArtTheme.DrawWoodButton(g, btn, isDisc ? ("🗺 " + b.ToUpperInvariant()) : ("🔒 " + b.ToUpperInvariant() + " (?)"), col, bf);
                }

                // Left Visual Map Canvas
                Rectangle mapBox = new Rectangle(c.X + 14, c.Y + 54, 620, 390);
                using (Brush mb = new SolidBrush(Color.FromArgb(225, 24, 34, 24)))
                {
                    g.FillRectangle(mb, mapBox);
                    g.DrawRectangle(Pens.Gold, mapBox);
                }

                bool selDiscovered = discovered.Contains(SelectedMapBiome);
                if (!selDiscovered)
                {
                    using (Brush fog = new SolidBrush(Color.FromArgb(230, 18, 18, 22)))
                        g.FillRectangle(fog, mapBox.X + 2, mapBox.Y + 2, mapBox.Width - 4, mapBox.Height - 4);
                    g.DrawString("🔒 REGIÃO AINDA NÃO EXPLORADA: " + SelectedMapBiome.ToUpperInvariant(),
                        tf, Brushes.Khaki, mapBox.X + 95, mapBox.Y + 150);
                    g.DrawString("Caminhe até os portais de transição de Vila Yacanto para descobrir e mapear esta área!",
                        bf, Brushes.Silver, mapBox.X + 75, mapBox.Y + 185);
                }
                else
                {
                    int bw = ctx.World.GetBiomeWidth(SelectedMapBiome);
                    int bh = ctx.World.GetBiomeHeight(SelectedMapBiome);
                    float scaleX = (mapBox.Width - 24f) / Math.Max(1, bw);
                    float scaleY = (mapBox.Height - 24f) / Math.Max(1, bh);
                    int ox = mapBox.X + 12;
                    int oy = mapBox.Y + 12;

                    // Draw simplified biome terrain & water on the map
                    Color groundCol = SelectedMapBiome == "Praia" ? Color.FromArgb(214, 188, 132)
                        : (SelectedMapBiome == "Montanha" ? Color.FromArgb(92, 76, 56)
                        : (SelectedMapBiome == "Mina" ? Color.FromArgb(62, 58, 70) : Color.FromArgb(56, 122, 52)));
                    using (Brush gb = new SolidBrush(groundCol))
                        g.FillRectangle(gb, ox, oy, mapBox.Width - 24, mapBox.Height - 24);

                    using (Brush wb = new SolidBrush(Color.FromArgb(44, 146, 178)))
                    using (Brush rb = new SolidBrush(Color.FromArgb(148, 108, 68)))
                    {
                        for (int ty = 0; ty < bh; ty += 2)
                        {
                            for (int tx = 0; tx < bw; tx += 2)
                            {
                                Rectangle cell = new Rectangle(ox + (int)(tx * scaleX), oy + (int)(ty * scaleY),
                                    Math.Max(2, (int)(scaleX * 2.2f)), Math.Max(2, (int)(scaleY * 2.2f)));
                                if (ctx.World.IsWaterTile(SelectedMapBiome, tx, ty))
                                    g.FillRectangle(wb, cell);
                                else if (SelectedMapBiome == "Vila" && WorldManager.IsVilaRoadTile(tx, ty))
                                    g.FillRectangle(rb, cell);
                            }
                        }
                    }

                    // Draw Buildings / Landmarks
                    List<BuildingObject> bList;
                    if (ctx.World.Buildings.TryGetValue(SelectedMapBiome, out bList))
                    {
                        foreach (BuildingObject b in bList)
                        {
                            int bx = ox + (int)(b.TileX * scaleX);
                            int by = oy + (int)(b.TileY * scaleY);
                            int rw = Math.Max(8, (int)(b.WidthTiles * scaleX));
                            int rh = Math.Max(8, (int)(b.HeightTiles * scaleY));
                            g.FillRectangle(Brushes.SaddleBrown, bx, by, rw, rh);
                            g.DrawRectangle(Pens.Gold, bx, by, rw, rh);
                        }
                    }

                    // Draw NPC pins in this biome
                    for (int n = 0; n < ctx.Npcs.Villagers.Count; n++)
                    {
                        NPCData npc = ctx.Npcs.Villagers[n];
                        if (!string.Equals(npc.Biome, SelectedMapBiome, StringComparison.OrdinalIgnoreCase)) continue;
                        int nx = ox + (int)(npc.X * scaleX);
                        int ny = oy + (int)(npc.Y * scaleY);
                        g.FillEllipse(Brushes.Cyan, nx - 4, ny - 4, 8, 8);
                    }

                    // Draw Player Pin if currently in this biome
                    string pRootBiome = ctx.World.CurrentBiome.StartsWith("Casa_", StringComparison.OrdinalIgnoreCase) ? "Vila"
                        : (ctx.World.CurrentBiome == "Casa" ? "Fazenda" : ctx.World.CurrentBiome);
                    if (string.Equals(pRootBiome, SelectedMapBiome, StringComparison.OrdinalIgnoreCase))
                    {
                        int px = ox + (int)(ctx.Player.X * scaleX);
                        int py = oy + (int)(ctx.Player.Y * scaleY);
                        g.FillEllipse(Brushes.Red, px - 7, py - 7, 14, 14);
                        g.DrawEllipse(Pens.Yellow, px - 7, py - 7, 14, 14);
                        g.DrawString("VOCÊ", bf, Brushes.Yellow, px + 8, py - 8);
                    }
                }

                // Right Map Legend & Regional Info Panel
                Rectangle info = new Rectangle(c.X + 648, c.Y + 54, Math.Max(344, c.Width - 662), Math.Max(390, c.Height - 66));
                using (Brush ib = new SolidBrush(Color.FromArgb(215, 32, 22, 16)))
                {
                    g.FillRectangle(ib, info);
                    g.DrawRectangle(Pens.Gold, info);
                }

                g.DrawString("MAPA DE VILA YACANTO", tf, Brushes.Gold, info.X + 16, info.Y + 14);
                g.DrawString(string.Format("Sua Localização Atual:\n• Região: {0}\n• Coordenadas: ({1:F1}, {2:F1})",
                    ctx.World.GetBiomeDisplayName(), ctx.Player.X, ctx.Player.Y),
                    bf, Brushes.LightCyan, info.X + 16, info.Y + 44);

                g.DrawString(string.Format("Regiões Descobertas: {0} / 5", discovered.Count), bf, Brushes.LightGreen, info.X + 16, info.Y + 114);
                g.DrawString("PONTOS IMPORTANTES DA REGIÃO:", bf, Brushes.Gold, info.X + 16, info.Y + 146);

                string poi = !selDiscovered ? "• Explore esta região primeiro para revelar seus pontos de interesse."
                    : (SelectedMapBiome == "Fazenda" ? "• Destroços do Avião P-32 (Noroeste)\n• Abrigo & Terreno de Plantio\n• Córrego Amazônico & Pontes\n• Pasto de Galinhas, Patos, Coelhos e Pacas\n• Saída Leste -> Vila Yacanto"
                    : (SelectedMapBiome == "Vila" ? "• Praça Central de Vila Yacanto\n• Armazém de Sementes da Helena\n• Forja do Ferreiro Bastião\n• 10 Casas Modulares dos Moradores\n• Rio Leste, Saída Norte (Montanha) e Sul (Praia)"
                    : (SelectedMapBiome == "Montanha" ? "• Trilha Serrana e Córrego da Serra\n• Entrada da Mina Subterrânea\n• Habitat da Paca-Serrana e Minérios de Cobre"
                    : (SelectedMapBiome == "Praia" ? "• Orla Costeira e Mar de Yacanto\n• Píer de Pesca Oceânica\n• Coqueiros e Conchas Marinhas"
                    : "• Andares Subterrâneos de Mineração\n• Veios de Cobre, Ferro e Ouro\n• Escadas de Descida e Retorno"))));
                g.DrawString(poi, sf, Brushes.WhiteSmoke, new RectangleF(info.X + 16, info.Y + 170, 312, 140));

                g.DrawString("LEGENDA:\n🔴 Você (Jogador)   🔵 Moradores (NPCs)\n🟤 Construções e Casas   🟦 Rios, Córrego e Mar",
                    sf, Brushes.Khaki, info.X + 16, info.Bottom - 68);
            }
        }

        private bool HandleMapTabClick(Point pt, Rectangle c, MainPanelContext ctx, out string statusBanner)
        {
            statusBanner = "";
            string[] allBiomes = { "Fazenda", "Vila", "Montanha", "Praia", "Mina" };
            for (int i = 0; i < allBiomes.Length; i++)
            {
                if (new Rectangle(c.X + 14 + i * 194, c.Y + 12, 186, 32).Contains(pt))
                {
                    SelectedMapBiome = allBiomes[i];
                    if (ctx.PlaySound != null) ctx.PlaySound("menu_click.wav");
                    return true;
                }
            }
            return true;
        }

        // =====================================================================
        // 5.6. ABA MISSÕES (Campanha de 31 Missões, 6 Etapas, Nível Geral 1..30)
        // =====================================================================
        private static readonly string[] QuestFilterNames = { "TODAS", "ATIVAS", "CONCLUÍDAS", "PROFISSÕES" };

        private QuestEvalContext BuildQuestEvalContext(MainPanelContext ctx)
        {
            return new QuestEvalContext
            {
                Quests = ctx.Quests,
                Player = ctx.Player,
                Inventory = ctx.Inventory,
                Skills = ctx.Skills,
                Story = ctx.Story,
                FishCatalog = ctx.FishCatalog,
                Mining = ctx.Mining,
                Modular = ctx.Modular,
                Placed = ctx.Placed
            };
        }

        private List<QuestDefinition> GetFilteredQuests(MainPanelContext ctx)
        {
            List<QuestDefinition> result = new List<QuestDefinition>();
            if (ctx.Quests == null) return result;
            foreach (QuestDefinition q in ctx.Quests.Catalog)
            {
                QuestStatus st = ctx.Quests.GetStatus(q.Id);
                if (SelectedQuestFilter == 1 && (st != QuestStatus.Available && st != QuestStatus.InProgress && st != QuestStatus.RewardPending))
                    continue;
                if (SelectedQuestFilter == 2 && st != QuestStatus.Completed)
                    continue;
                if (SelectedQuestFilter == 3 && q.Stage != 5)
                    continue;
                result.Add(q);
            }
            return result;
        }

        private void DrawQuestsTab(Graphics g, Rectangle c, MainPanelContext ctx)
        {
            if (ctx.Quests == null) return;
            QuestEvalContext qCtx = BuildQuestEvalContext(ctx);
            List<QuestDefinition> quests = GetFilteredQuests(ctx);
            if (SelectedQuestIndex >= quests.Count) SelectedQuestIndex = Math.Max(0, quests.Count - 1);
            int visibleRows = 6;
            int maxScroll = Math.Max(0, quests.Count - visibleRows);
            if (QuestScrollOffset > maxScroll) QuestScrollOffset = maxScroll;

            using (Font tf = new Font("Segoe UI", F(10.8f), FontStyle.Bold))
            using (Font bf = new Font("Segoe UI", F(8.4f), FontStyle.Bold))
            using (Font sf = new Font("Segoe UI", F(7.6f), FontStyle.Regular))
            {
                // Top Player Level & Campaign Progress Header
                int pLvl = ctx.Player != null ? Math.Max(1, ctx.Player.PlayerLevel) : 1;
                string pTitle = ctx.Player != null ? ctx.Player.GetPlayerTitle() : "Sobrevivente";
                int doneTotal = 0;
                foreach (QuestDefinition q in ctx.Quests.Catalog)
                    if (ctx.Quests.GetStatus(q.Id) == QuestStatus.Completed) doneTotal++;

                g.DrawString(string.Format("CAMPANHA — Nível {0}/{1} ({2})  •  {3}/{4} Missões Concluídas",
                    pLvl, PlayerController.MaxPlayerLevel, pTitle, doneTotal, ctx.Quests.Catalog.Count),
                    tf, Brushes.Gold, c.X + 14, c.Y + 8);

                // Filter buttons
                for (int fi = 0; fi < QuestFilterNames.Length; fi++)
                {
                    Rectangle fb = new Rectangle(c.X + 14 + fi * 116, c.Y + 34, 112, 26);
                    PixelArtTheme.DrawWoodButton(g, fb, QuestFilterNames[fi],
                        fi == SelectedQuestFilter ? Color.DarkGoldenrod : Color.FromArgb(62, 48, 36), sf);
                }

                // Pending NPC Equipment Rewards button (if any!)
                int pendNpc = (ctx.Story != null && ctx.Story.Progress != null && ctx.Story.Progress.PendingRewards != null)
                    ? ctx.Story.Progress.PendingRewards.Count : 0;
                if (pendNpc > 0)
                {
                    PixelArtTheme.DrawWoodButton(g, new Rectangle(c.Right - 270, c.Y + 32, 256, 28),
                        string.Format("RESGATAR {0} ITEM(NS) PENDENTE(S)", pendNpc), Color.SeaGreen, bf);
                }

                // Left Quest List (6 visible rows + Prev/Next scroll)
                Rectangle listRect = new Rectangle(c.X + 14, c.Y + 66, 464, 366);
                using (Brush lb = new SolidBrush(Color.FromArgb(205, 26, 18, 14)))
                using (Brush sb = new SolidBrush(Color.FromArgb(225, 96, 68, 34)))
                {
                    g.FillRectangle(lb, listRect);
                    g.DrawRectangle(Pens.SaddleBrown, listRect);

                    for (int rowIdx = 0; rowIdx < visibleRows; rowIdx++)
                    {
                        int qi = QuestScrollOffset + rowIdx;
                        if (qi >= quests.Count) break;
                        QuestDefinition q = quests[qi];
                        QuestStatus st = ctx.Quests.GetStatus(q.Id);
                        float prog01 = ctx.Quests.ComputeQuestProgress01(q, qCtx);

                        Rectangle row = new Rectangle(listRect.X + 6, listRect.Y + 6 + rowIdx * 59, listRect.Width - 12, 55);
                        if (qi == SelectedQuestIndex) g.FillRectangle(sb, row);
                        g.DrawRectangle(qi == SelectedQuestIndex ? Pens.Gold : Pens.DimGray, row);

                        Brush titleBrush = st == QuestStatus.Completed ? Brushes.LightGreen
                            : (st == QuestStatus.RewardPending ? Brushes.Cyan
                            : (st == QuestStatus.Locked ? Brushes.Gray : Brushes.Gold));
                        string badge = "[" + QuestManager.GetStatusLabel(st) + "] ";
                        g.DrawString(badge + q.Title, bf, titleBrush, row.X + 8, row.Y + 4);
                        g.DrawString(string.Format("{0}  •  {1}  •  +{2} XP", q.StageName, q.RelatedSkillName, q.PlayerXpReward),
                            sf, st == QuestStatus.Locked ? Brushes.DimGray : Brushes.WhiteSmoke, row.X + 8, row.Y + 23);

                        Rectangle pb = new Rectangle(row.X + 8, row.Y + 42, row.Width - 16, 7);
                        g.FillRectangle(Brushes.Black, pb);
                        g.FillRectangle(st == QuestStatus.Completed ? Brushes.LimeGreen : (st == QuestStatus.Locked ? Brushes.DimGray : Brushes.DarkGoldenrod),
                            pb.X, pb.Y, (int)(pb.Width * prog01), pb.Height);
                    }
                }

                // Scroll buttons under list
                PixelArtTheme.DrawWoodButton(g, new Rectangle(c.X + 14, c.Y + 436, 130, 28), "< ANTERIOR", QuestScrollOffset > 0 ? Color.SaddleBrown : Color.DimGray, bf);
                g.DrawString(string.Format("Mostrando {0}-{1} de {2}", quests.Count == 0 ? 0 : QuestScrollOffset + 1, Math.Min(quests.Count, QuestScrollOffset + visibleRows), quests.Count),
                    sf, Brushes.Khaki, c.X + 162, c.Y + 442);
                PixelArtTheme.DrawWoodButton(g, new Rectangle(c.X + 348, c.Y + 436, 130, 28), "PRÓXIMA >", QuestScrollOffset < maxScroll ? Color.SaddleBrown : Color.DimGray, bf);

                // Right Quest Details Panel
                Rectangle det = new Rectangle(c.X + 490, c.Y + 66, Math.Max(496, c.Width - 504), Math.Max(398, c.Height - 78));
                using (Brush db = new SolidBrush(Color.FromArgb(215, 32, 22, 16)))
                {
                    g.FillRectangle(db, det);
                    g.DrawRectangle(Pens.Gold, det);
                }

                if (quests.Count > 0 && SelectedQuestIndex < quests.Count)
                {
                    QuestDefinition sel = quests[SelectedQuestIndex];
                    QuestStatus st = ctx.Quests.GetStatus(sel.Id);
                    QuestRecordData rec = ctx.Quests.GetRecord(sel.Id);

                    g.DrawString(sel.Title, tf, Brushes.Gold, new RectangleF(det.X + 14, det.Y + 10, det.Width - 28, 28));
                    string stTxt = "Estado: " + QuestManager.GetStatusLabel(st)
                        + (st == QuestStatus.Completed && !string.IsNullOrEmpty(rec.CompletedDateLabel) ? " (" + rec.CompletedDateLabel + ")" : "");
                    g.DrawString(stTxt, bf, st == QuestStatus.Completed ? Brushes.LightGreen : (st == QuestStatus.Locked ? Brushes.Salmon : Brushes.Orange), det.X + 14, det.Y + 36);
                    g.DrawString(string.Format("Responsável: {0}  •  Profissão: {1}", sel.GiverNpc, sel.RelatedSkillName), sf, Brushes.LightCyan, det.X + 14, det.Y + 56);
                    g.DrawString(sel.Description, sf, Brushes.WhiteSmoke, new RectangleF(det.X + 14, det.Y + 74, det.Width - 28, 46));

                    // Individual Objectives List with Numeric Counters (e.g. 1/1, 2/5)
                    g.DrawString("OBJETIVOS:", bf, Brushes.Gold, det.X + 14, det.Y + 124);
                    int oy = det.Y + 144;
                    for (int oi = 0; oi < sel.Objectives.Count && oi < 7; oi++)
                    {
                        QuestObjectiveDef obj = sel.Objectives[oi];
                        int cur = Math.Min(obj.RequiredCount, Math.Max(0, obj.ComputeProgress(qCtx)));
                        bool ok = cur >= obj.RequiredCount;
                        string line = string.Format("{0} {1}: {2}/{3}", ok ? "✔" : "•", obj.Label, cur, obj.RequiredCount);
                        g.DrawString(line, sf, ok ? Brushes.LightGreen : Brushes.Wheat, new RectangleF(det.X + 16, oy, det.Width - 30, 18));
                        oy += 19;
                    }

                    // Rewards, Requirements & Next Quest
                    int footY = Math.Max(oy + 6, det.Bottom - 118);
                    string rew = string.Format("+{0} XP Jogador", sel.PlayerXpReward);
                    if (sel.SkillXpReward > 0 && sel.RelatedSkill.HasValue)
                        rew += string.Format("  •  +{0} XP {1}", sel.SkillXpReward, SkillSystem.GetDisplayName(sel.RelatedSkill.Value));
                    if (sel.GoldReward > 0) rew += string.Format("  •  +{0} Ouro", sel.GoldReward);
                    if (sel.RewardItems != null)
                    {
                        foreach (QuestRewardItem ri in sel.RewardItems)
                        {
                            ItemDefinition rDef = ctx.Inventory != null ? ctx.Inventory.GetItemDef(ri.ItemId) : null;
                            rew += string.Format("  •  {0}x {1}", ri.Quantity, rDef != null ? rDef.Name : ri.ItemId);
                        }
                    }
                    g.DrawString("RECOMPENSAS: " + rew, bf, Brushes.LightGreen, new RectangleF(det.X + 14, footY, det.Width - 28, 32));
                    g.DrawString("Desbloqueio: " + sel.UnlockRequirementText, sf, Brushes.Khaki, det.X + 14, footY + 34);
                    if (!string.IsNullOrEmpty(sel.NextQuestId))
                    {
                        QuestDefinition nextQ = ctx.Quests.GetDef(sel.NextQuestId);
                        if (nextQ != null)
                            g.DrawString("Próxima missão: " + nextQ.Title, sf, Brushes.SkyBlue, det.X + 14, footY + 52);
                    }

                    if (st == QuestStatus.RewardPending)
                    {
                        PixelArtTheme.DrawWoodButton(g, new Rectangle(det.X + 14, det.Bottom - 44, det.Width - 28, 34),
                            "RESGATAR RECOMPENSA DA MISSÃO PARA A MOCHILA", Color.SeaGreen, bf);
                    }
                }
            }
        }

        private bool HandleQuestsTabClick(Point pt, Rectangle c, MainPanelContext ctx, out string statusBanner)
        {
            statusBanner = "";
            if (ctx.Quests == null) return true;

            // Filter clicks
            for (int fi = 0; fi < QuestFilterNames.Length; fi++)
            {
                if (new Rectangle(c.X + 14 + fi * 116, c.Y + 34, 112, 26).Contains(pt))
                {
                    SelectedQuestFilter = fi;
                    SelectedQuestIndex = 0;
                    QuestScrollOffset = 0;
                    if (ctx.PlaySound != null) ctx.PlaySound("menu_click.wav");
                    return true;
                }
            }

            // Claim Pending NPC Equipment Rewards button
            int pendNpc = (ctx.Story != null && ctx.Story.Progress != null && ctx.Story.Progress.PendingRewards != null)
                ? ctx.Story.Progress.PendingRewards.Count : 0;
            if (pendNpc > 0 && new Rectangle(c.Right - 270, c.Y + 32, 256, 28).Contains(pt))
            {
                ctx.Story.ClaimPendingRewards(ctx.Inventory, out statusBanner);
                if (ctx.PlaySound != null) ctx.PlaySound("coin_chime.wav");
                return true;
            }

            List<QuestDefinition> quests = GetFilteredQuests(ctx);
            int visibleRows = 6;
            int maxScroll = Math.Max(0, quests.Count - visibleRows);

            if (new Rectangle(c.X + 14, c.Y + 436, 130, 28).Contains(pt))
            {
                QuestScrollOffset = Math.Max(0, QuestScrollOffset - visibleRows);
                SelectedQuestIndex = QuestScrollOffset;
                if (ctx.PlaySound != null) ctx.PlaySound("menu_click.wav");
                return true;
            }
            if (new Rectangle(c.X + 348, c.Y + 436, 130, 28).Contains(pt))
            {
                QuestScrollOffset = Math.Min(maxScroll, QuestScrollOffset + visibleRows);
                SelectedQuestIndex = QuestScrollOffset;
                if (ctx.PlaySound != null) ctx.PlaySound("menu_click.wav");
                return true;
            }

            Rectangle listRect = new Rectangle(c.X + 14, c.Y + 66, 464, 366);
            for (int rowIdx = 0; rowIdx < visibleRows; rowIdx++)
            {
                int qi = QuestScrollOffset + rowIdx;
                if (qi >= quests.Count) break;
                if (new Rectangle(listRect.X + 6, listRect.Y + 6 + rowIdx * 59, listRect.Width - 12, 55).Contains(pt))
                {
                    SelectedQuestIndex = qi;
                    if (ctx.PlaySound != null) ctx.PlaySound("menu_click.wav");
                    return true;
                }
            }

            // Claim Pending Quest Reward button
            Rectangle det = new Rectangle(c.X + 490, c.Y + 66, Math.Max(496, c.Width - 504), Math.Max(398, c.Height - 78));
            if (quests.Count > 0 && SelectedQuestIndex < quests.Count)
            {
                QuestDefinition sel = quests[SelectedQuestIndex];
                if (ctx.Quests.GetStatus(sel.Id) == QuestStatus.RewardPending
                    && new Rectangle(det.X + 14, det.Bottom - 44, det.Width - 28, 34).Contains(pt))
                {
                    ctx.Quests.ClaimPendingQuestReward(sel.Id, ctx.Inventory, ctx.Story, out statusBanner);
                    if (ctx.PlaySound != null) ctx.PlaySound("coin_chime.wav");
                    return true;
                }
            }

            return true;
        }
    }
}
