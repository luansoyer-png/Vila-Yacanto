using System;
using System.Collections.Generic;
using System.Drawing;
using VilaYacanto.Animals;
using VilaYacanto.Crafting;
using VilaYacanto.Festivals;
using VilaYacanto.Fishing;
using VilaYacanto.Inventory;
using VilaYacanto.NPCs;
using VilaYacanto.SaveSystem;
using VilaYacanto.Skills;
using VilaYacanto.Time;

namespace VilaYacanto.UI.MainPanel
{
    public partial class MainPanelController
    {
        // =====================================================================
        // 5.7. ABA COLEÇÕES (Peixes, Animais, Plantações, Recursos, Materiais, Especiais)
        // =====================================================================
        private static readonly string[] CollectionCatNames =
        {
            "Peixes (20)",
            "Animais (4)",
            "Plantações (7)",
            "Recursos (12)",
            "Materiais (12)",
            "Especiais (11)"
        };

        private class CollectionCardItem
        {
            public string Id;
            public string Name;
            public string Subtitle;
            public string SpriteKey;
            public bool Discovered;
        }

        private List<CollectionCardItem> BuildCollectionItems(int catIdx, MainPanelContext ctx)
        {
            List<CollectionCardItem> list = new List<CollectionCardItem>();
            ctx.Story.SyncDiscoveriesFromInventory(ctx.Inventory);
            List<string> discIds = ctx.Story.Progress.DiscoveredItems;
            bool master = ctx.Skills != null && ctx.Skills.MasterUnlockActivated;

            if (catIdx == 0)
            {
                // 20 Brazilian Fish Species from FishDatabase + FishCatalog
                foreach (FishSpeciesDef f in FishDatabase.AllSpecies)
                {
                    bool d = master || (ctx.FishCatalog != null && ctx.FishCatalog.IsDiscovered(f.Id)) || discIds.Contains(f.Id);
                    FishCatalogEntry ent = (ctx.FishCatalog != null && ctx.FishCatalog.Entries.ContainsKey(f.Id)) ? ctx.FishCatalog.Entries[f.Id] : null;
                    string sub = d && ent != null ? string.Format("{0} • Qtd: {1} ({2:F1}kg)", f.Habitat, ent.TimesCaught, ent.MaxWeightKg) : f.Habitat;
                    list.Add(new CollectionCardItem { Id = f.Id, Name = f.Name, Subtitle = sub, SpriteKey = f.SpriteKey, Discovered = d });
                }
            }
            else if (catIdx == 1)
            {
                // 4 Animal Species
                list.Add(new CollectionCardItem { Id = "col_galinha", Name = "Galinha Caipira", Subtitle = "Fazenda • Produz Ovo de Galinha", SpriteKey = "Animals/Galinhas/galinha_branca.png", Discovered = true });
                list.Add(new CollectionCardItem { Id = "col_pato", Name = "Pato do Córrego", Subtitle = "Córrego • Produz Ovo de Pato", SpriteKey = "Animals/Patos/pato_real.png", Discovered = true });
                list.Add(new CollectionCardItem { Id = "col_coelho", Name = "Coelho Silvestre", Subtitle = "Campos e Vila • Fauna Nativa", SpriteKey = "Animals/Coelhos/coelho_branco.png", Discovered = true });
                list.Add(new CollectionCardItem { Id = "col_paca", Name = "Paca Amazônica", Subtitle = "Mata e Montanha • Fauna Nativa", SpriteKey = "Animals/Pacas/paca_pintada.png", Discovered = true });
            }
            else
            {
                string[] ids;
                if (catIdx == 2)
                    ids = new[] { "nabo", "tomate", "milho", "abobora", "manga", "jabuticaba", "coco" };
                else if (catIdx == 3)
                    ids = new[] { "madeira", "fibra", "pedra", "cipo", "palha", "concha", "madeira_ipe_amarelo", "madeira_ipe_roxo", "madeira_mangueira", "madeira_jabuticabeira", "madeira_coqueiro", "madeira_pau_brasil" };
                else if (catIdx == 4)
                    ids = new[] { "argila", "barro", "tijolo_cru", "tijolo_queimado", "areia", "cal", "tabua", "viga", "telha_palha", "minerio_cobre", "minerio_ferro", "minerio_ouro" };
                else
                    ids = new[] { "tool_arco_simples", "tool_arco_reforcado", "item_flecha", "ovo_comum", "ovo_pato", "carne", "pena", "pele", "osso", "assado_amazonico", "bolsa_couro" };

                foreach (string id in ids)
                {
                    ItemDefinition def = ctx.Inventory.GetItemDef(id);
                    if (def == null) continue;
                    bool d = master || discIds.Contains(id) || ctx.Inventory.GetItemCount(id) > 0;
                    list.Add(new CollectionCardItem
                    {
                        Id = id,
                        Name = def.Name,
                        Subtitle = string.Format("Venda: {0}G  •  Mochila: {1}", def.SellPrice, ctx.Inventory.GetItemCount(id)),
                        SpriteKey = def.SpriteKey,
                        Discovered = d
                    });
                }
            }
            return list;
        }

        private void DrawCollectionsTab(Graphics g, Rectangle c, MainPanelContext ctx)
        {
            using (Font tf = new Font("Segoe UI", F(11f), FontStyle.Bold))
            using (Font bf = new Font("Segoe UI", F(8.5f), FontStyle.Bold))
            using (Font sf = new Font("Segoe UI", F(7.5f), FontStyle.Regular))
            {
                for (int i = 0; i < CollectionCatNames.Length; i++)
                {
                    Rectangle tab = new Rectangle(c.X + 14 + i * 162, c.Y + 10, 156, 28);
                    Color col = (i == SelectedCollectionCategory) ? Color.DarkGoldenrod : Color.FromArgb(62, 48, 36);
                    PixelArtTheme.DrawWoodButton(g, tab, CollectionCatNames[i], col, bf);
                }

                List<CollectionCardItem> items = BuildCollectionItems(SelectedCollectionCategory, ctx);
                int discCount = 0;
                foreach (var it in items) if (it.Discovered) discCount++;

                g.DrawString(string.Format("CATÁLOGO DE DESCOBERTAS — {0} / {1} Descobertos nesta categoria", discCount, items.Count),
                    bf, Brushes.Gold, c.X + 16, c.Y + 46);

                // 5x4 Grid of Collection Cards (with silhouettes for undiscovered items!)
                for (int i = 0; i < items.Count && i < 20; i++)
                {
                    CollectionCardItem it = items[i];
                    int col = i % 5;
                    int row = i / 5;
                    Rectangle card = new Rectangle(c.X + 14 + col * 196, c.Y + 70 + row * 94, 190, 88);
                    using (Brush cb = new SolidBrush(it.Discovered ? Color.FromArgb(215, 34, 26, 18) : Color.FromArgb(215, 18, 16, 20)))
                    {
                        g.FillRectangle(cb, card);
                        g.DrawRectangle(it.Discovered ? Pens.Gold : Pens.DimGray, card);
                    }

                    Image spr = ctx.GetSprite(it.SpriteKey);
                    if (it.Discovered)
                    {
                        if (spr != null) g.DrawImage(spr, new Rectangle(card.X + 8, card.Y + 10, 44, 44));
                        g.DrawString(it.Name, bf, Brushes.Gold, new RectangleF(card.X + 56, card.Y + 8, 128, 34));
                        g.DrawString(it.Subtitle, sf, Brushes.LightCyan, new RectangleF(card.X + 8, card.Y + 56, 174, 28));
                    }
                    else
                    {
                        // Dark silhouette placeholder for undiscovered item!
                        using (Brush sil = new SolidBrush(Color.FromArgb(220, 10, 10, 14)))
                            g.FillEllipse(sil, card.X + 10, card.Y + 12, 40, 40);
                        g.DrawString("?", tf, Brushes.DimGray, card.X + 23, card.Y + 20);
                        g.DrawString("???", bf, Brushes.Gray, card.X + 60, card.Y + 16);
                        g.DrawString("Ainda não descoberto", sf, Brushes.DimGray, card.X + 10, card.Y + 60);
                    }
                }
            }
        }

        private bool HandleCollectionsTabClick(Point pt, Rectangle c, MainPanelContext ctx, out string statusBanner)
        {
            statusBanner = "";
            for (int i = 0; i < CollectionCatNames.Length; i++)
            {
                if (new Rectangle(c.X + 14 + i * 162, c.Y + 10, 156, 28).Contains(pt))
                {
                    SelectedCollectionCategory = i;
                    CollectionScrollOffset = 0;
                    if (ctx.PlaySound != null) ctx.PlaySound("menu_click.wav");
                    return true;
                }
            }
            return true;
        }

        // =====================================================================
        // 5.8. ABA CONSTRUÇÃO (Pisos, Paredes, Portas, Janelas, Telhados, Móveis)
        // =====================================================================
        private static readonly string[] ConstructionCatNames =
        {
            "Pisos & Bases",
            "Paredes",
            "Portas",
            "Janelas",
            "Telhados",
            "Varandas & Cercas",
            "Móveis & Estações"
        };

        private List<string> GetConstructionCategoryItemIds(int catIdx)
        {
            switch (catIdx)
            {
                case 0:
                    return new List<string> {
                        "mod_fundacao_madeira", "mod_fundacao_pedra", "mod_piso_madeira", "mod_piso_pedra", "mod_piso_barro",
                        "mod_piso_ipe_amarelo", "mod_piso_ipe_roxo", "mod_piso_mangueira", "mod_piso_jabuticabeira", "mod_piso_coqueiro", "mod_piso_pau_brasil"
                    };
                case 1:
                    return new List<string> {
                        "mod_parede_madeira", "mod_parede_tabuas", "mod_parede_barro", "mod_parede_tijolo", "mod_pilar_madeira", "mod_coluna_pedra",
                        "mod_parede_ipe_amarelo", "mod_parede_ipe_roxo", "mod_parede_mangueira", "mod_parede_jabuticabeira", "mod_parede_coqueiro", "mod_parede_pau_brasil"
                    };
                case 2:
                    return new List<string> {
                        "mod_parede_porta", "mod_porta_simples", "mod_porta_reforcada",
                        "mod_porta_ipe_amarelo", "mod_porta_ipe_roxo", "mod_porta_mangueira", "mod_porta_jabuticabeira", "mod_porta_coqueiro", "mod_porta_pau_brasil"
                    };
                case 3:
                    return new List<string> {
                        "mod_parede_janela", "mod_janela_madeira", "mod_janela_veneziana",
                        "mod_janela_ipe_amarelo", "mod_janela_ipe_roxo", "mod_janela_mangueira", "mod_janela_jabuticabeira", "mod_janela_coqueiro", "mod_janela_pau_brasil"
                    };
                case 4:
                    return new List<string> {
                        "mod_telhado_palha", "mod_telhado_madeira", "mod_telhado_telhas", "mod_telhado_inclinado", "mod_telhado_canto",
                        "mod_telhado_ipe_amarelo", "mod_telhado_ipe_roxo", "mod_telhado_mangueira", "mod_telhado_jabuticabeira", "mod_telhado_coqueiro", "mod_telhado_pau_brasil"
                    };
                case 5:
                    return new List<string> {
                        "mod_varanda", "mod_escada", "mod_viga_horizontal", "mod_viga_sustentacao", "item_cerca", "item_portao", "item_poste", "item_placa"
                    };
                default:
                    return new List<string> {
                        "item_cama", "item_mesa", "item_cadeira", "item_banco", "item_barril", "item_bau", "item_caixa", "item_cesto",
                        "item_prateleira", "item_bancada_crafting", "station_carpintaria", "station_barro", "station_molde", "station_forno"
                    };
            }
        }

        private void DrawConstructionTab(Graphics g, Rectangle c, MainPanelContext ctx)
        {
            using (Font tf = new Font("Segoe UI", F(11.5f), FontStyle.Bold))
            using (Font bf = new Font("Segoe UI", F(8.5f), FontStyle.Bold))
            using (Font sf = new Font("Segoe UI", F(7.8f), FontStyle.Regular))
            {
                for (int i = 0; i < ConstructionCatNames.Length; i++)
                {
                    Rectangle tab = new Rectangle(c.X + 12 + i * 140, c.Y + 10, 136, 28);
                    Color col = (i == SelectedConstructionCategory) ? Color.DarkGoldenrod : Color.FromArgb(62, 48, 36);
                    PixelArtTheme.DrawWoodButton(g, tab, ConstructionCatNames[i], col, bf);
                }

                List<string> itemIds = GetConstructionCategoryItemIds(SelectedConstructionCategory);
                if (SelectedConstructionItemIndex >= itemIds.Count) SelectedConstructionItemIndex = 0;

                // Left 3x4 Grid of Construction Pieces
                Rectangle gridBox = new Rectangle(c.X + 12, c.Y + 46, 540, 400);
                using (Brush gb = new SolidBrush(Color.FromArgb(205, 26, 18, 14)))
                {
                    g.FillRectangle(gb, gridBox);
                    g.DrawRectangle(Pens.SaddleBrown, gridBox);
                }

                for (int i = 0; i < itemIds.Count && i < 12; i++)
                {
                    string id = itemIds[i];
                    ItemDefinition def = ctx.Inventory.GetItemDef(id);
                    if (def == null) continue;
                    int col = i % 3;
                    int row = i / 3;
                    Rectangle card = new Rectangle(gridBox.X + 10 + col * 176, gridBox.Y + 10 + row * 95, 168, 88);
                    bool sel = (i == SelectedConstructionItemIndex);
                    using (Brush cb = new SolidBrush(sel ? Color.FromArgb(225, 96, 68, 34) : Color.FromArgb(210, 36, 26, 18)))
                    {
                        g.FillRectangle(cb, card);
                        g.DrawRectangle(sel ? Pens.Gold : Pens.DimGray, card);
                    }

                    Image spr = ctx.GetSprite(def.SpriteKey);
                    if (spr != null) g.DrawImage(spr, new Rectangle(card.X + 8, card.Y + 10, 42, 42));
                    int count = ctx.Inventory.GetItemCount(id);
                    g.DrawString(def.Name, bf, Brushes.White, new RectangleF(card.X + 54, card.Y + 8, 108, 36));
                    g.DrawString("Na mochila: " + count, sf, count > 0 ? Brushes.LightGreen : Brushes.Silver, card.X + 54, card.Y + 48);

                    CraftingRecipe rec = ctx.Crafting.Recipes.Find(r => string.Equals(r.OutputItemId, id, StringComparison.OrdinalIgnoreCase));
                    bool unl = rec == null || ctx.Crafting.IsUnlockedBySkill(rec, ctx.Skills);
                    g.DrawString(unl ? "✔ Desbloqueado" : string.Format("🔒 {0} Nv.{1}", rec.RequiredSkill, rec.RequiredLevel),
                        sf, unl ? Brushes.Khaki : Brushes.Salmon, card.X + 8, card.Y + 66);
                }

                // Right Construction Details & World Placement Mode Launch
                Rectangle det = new Rectangle(c.X + 564, c.Y + 46, Math.Max(428, c.Width - 578), Math.Max(400, c.Height - 58));
                using (Brush db = new SolidBrush(Color.FromArgb(215, 32, 22, 16)))
                {
                    g.FillRectangle(db, det);
                    g.DrawRectangle(Pens.Gold, det);
                }

                string selId = itemIds[SelectedConstructionItemIndex];
                ItemDefinition sDef = ctx.Inventory.GetItemDef(selId);
                CraftingRecipe sRec = ctx.Crafting.Recipes.Find(r => string.Equals(r.OutputItemId, selId, StringComparison.OrdinalIgnoreCase));
                if (sDef != null)
                {
                    Image bSpr = ctx.GetSprite(sDef.SpriteKey);
                    if (bSpr != null) g.DrawImage(bSpr, new Rectangle(det.X + 18, det.Y + 18, 68, 68));
                    g.DrawString(sDef.Name, tf, Brushes.Gold, new RectangleF(det.X + 96, det.Y + 16, 316, 32));
                    g.DrawString("Em estoque na mochila: " + ctx.Inventory.GetItemCount(selId), bf, Brushes.LightCyan, det.X + 96, det.Y + 48);
                    g.DrawString(sDef.Description, sf, Brushes.WhiteSmoke, new RectangleF(det.X + 96, det.Y + 70, 316, 42));

                    if (sRec != null)
                    {
                        g.DrawString(string.Format("RECEITA ({0} Nível {1} -> Produz {2}x):", sRec.RequiredSkill, sRec.RequiredLevel, sRec.OutputQuantity),
                            bf, Brushes.Gold, det.X + 18, det.Y + 124);
                        int iy = det.Y + 148;
                        foreach (RecipeIngredient ing in sRec.Ingredients)
                        {
                            ItemDefinition iDef = ctx.Inventory.GetItemDef(ing.ItemId);
                            int have = ctx.Inventory.GetItemCount(ing.ItemId);
                            g.DrawString(string.Format("• {0}: {1} / {2}", iDef != null ? iDef.Name : ing.ItemId, have, ing.Quantity),
                                bf, have >= ing.Quantity ? Brushes.LightGreen : Brushes.Salmon, det.X + 22, iy);
                            iy += 24;
                        }

                        bool canCraft = ctx.Crafting.CanCraft(sRec, ctx.Inventory, 1, ctx.Skills);
                        PixelArtTheme.DrawWoodButton(g, new Rectangle(det.X + 18, det.Y + 240, 392, 38),
                            string.Format("FABRICAR {0}x {1} AGORA", sRec.OutputQuantity, sDef.Name),
                            canCraft ? Color.DarkGoldenrod : Color.DimGray, bf);
                    }

                    PixelArtTheme.DrawWoodButton(g, new Rectangle(det.X + 18, det.Y + 292, 392, 42),
                        "POSICIONAR PEÇA NO MUNDO (MODO CONSTRUÇÃO [B])", Color.SeaGreen, bf);
                    PixelArtTheme.DrawWoodButton(g, new Rectangle(det.X + 18, det.Y + 344, 392, 38),
                        "OBRA DA RESIDÊNCIA AMAZÔNICA PROGRESSIVA", Color.SteelBlue, bf);
                }
            }
        }

        private bool HandleConstructionTabClick(Point pt, Rectangle c, MainPanelContext ctx, out string statusBanner)
        {
            statusBanner = "";
            for (int i = 0; i < ConstructionCatNames.Length; i++)
            {
                if (new Rectangle(c.X + 12 + i * 140, c.Y + 10, 136, 28).Contains(pt))
                {
                    SelectedConstructionCategory = i;
                    SelectedConstructionItemIndex = 0;
                    if (ctx.PlaySound != null) ctx.PlaySound("menu_click.wav");
                    return true;
                }
            }

            List<string> itemIds = GetConstructionCategoryItemIds(SelectedConstructionCategory);
            Rectangle gridBox = new Rectangle(c.X + 12, c.Y + 46, 540, 400);
            for (int i = 0; i < itemIds.Count && i < 12; i++)
            {
                int col = i % 3;
                int row = i / 3;
                if (new Rectangle(gridBox.X + 10 + col * 176, gridBox.Y + 10 + row * 95, 168, 88).Contains(pt))
                {
                    SelectedConstructionItemIndex = i;
                    if (ctx.PlaySound != null) ctx.PlaySound("menu_click.wav");
                    return true;
                }
            }

            Rectangle det = new Rectangle(c.X + 564, c.Y + 46, Math.Max(428, c.Width - 578), Math.Max(400, c.Height - 58));
            string selId = itemIds[Math.Max(0, Math.Min(itemIds.Count - 1, SelectedConstructionItemIndex))];
            CraftingRecipe sRec = ctx.Crafting.Recipes.Find(r => string.Equals(r.OutputItemId, selId, StringComparison.OrdinalIgnoreCase));

            if (sRec != null && new Rectangle(det.X + 18, det.Y + 240, 392, 38).Contains(pt))
            {
                if (ctx.Crafting.Craft(sRec, ctx.Inventory, 1, out statusBanner, ctx.Skills))
                {
                    if (ctx.Story != null) ctx.Story.RecordItemDiscovery(selId);
                    if (ctx.PlaySound != null) ctx.PlaySound("coin_chime.wav");
                }
                return true;
            }
            if (new Rectangle(det.X + 18, det.Y + 292, 392, 42).Contains(pt))
            {
                if (ModularBuildingSystem.IsModularPieceItem(selId))
                {
                    ctx.Modular.SelectedPieceItemId = selId;
                    ctx.Modular.IsBuildModeActive = true;
                    ctx.Modular.CursorTileX = ctx.Player.GetTileX() + 1;
                    ctx.Modular.CursorTileY = ctx.Player.GetTileY();
                    Close();
                    statusBanner = "Modo Construção Modular ativo com: " + selId + "! Posicione com o mouse e clique para construir.";
                }
                else
                {
                    // Equip placeable furniture/fence in hotbar if in backpack
                    for (int s = 0; s < InventorySystem.TotalSlots; s++)
                    {
                        if (string.Equals(ctx.Inventory.Slots[s].ItemId, selId, StringComparison.OrdinalIgnoreCase))
                        {
                            ctx.Inventory.SelectedHotbarIndex = s;
                            break;
                        }
                    }
                    Close();
                    statusBanner = "Item selecionado! Mire no terreno com o mouse e clique para posicionar.";
                }
                if (ctx.PlaySound != null) ctx.PlaySound("menu_click.wav");
                return true;
            }
            if (new Rectangle(det.X + 18, det.Y + 344, 392, 38).Contains(pt))
            {
                if (!ctx.House.Data.HasSitePlaced)
                {
                    ctx.House.IsInPlacementMode = true;
                    Close();
                    statusBanner = "Escolha o terreno da sua Residência Amazônica na Fazenda e clique para iniciar a obra!";
                }
                else
                {
                    ctx.House.AdvanceConstructionOrUpgrade(ctx.Inventory, out statusBanner);
                }
                if (ctx.PlaySound != null) ctx.PlaySound("wood_chop.wav");
                return true;
            }
            return true;
        }

        // =====================================================================
        // 5.9. ABA ANIMAIS E PECUÁRIA (Domésticos vs. Fauna Silvestre, Saúde, Ovos)
        // =====================================================================
        private void DrawAnimalsTab(Graphics g, Rectangle c, MainPanelContext ctx)
        {
            List<AnimalData> animals = ctx.Animals.Animals;
            if (SelectedAnimalIndex >= animals.Count) SelectedAnimalIndex = Math.Max(0, animals.Count - 1);

            using (Font tf = new Font("Segoe UI", F(11.5f), FontStyle.Bold))
            using (Font bf = new Font("Segoe UI", F(8.8f), FontStyle.Bold))
            using (Font sf = new Font("Segoe UI", F(8.0f), FontStyle.Regular))
            {
                int domCount = 0, wildCount = 0;
                foreach (var a in animals) { if (a.IsWildControlled) wildCount++; else domCount++; }
                g.DrawString(string.Format("GESTÃO DE ANIMAIS E PECUÁRIA — {0} Criados na Fazenda (Domésticos)  •  {1} Fauna Silvestre Nativa", domCount, wildCount),
                    tf, Brushes.Gold, c.X + 14, c.Y + 10);

                // Left Animal List
                Rectangle listRect = new Rectangle(c.X + 14, c.Y + 40, 470, 404);
                using (Brush lb = new SolidBrush(Color.FromArgb(205, 26, 18, 14)))
                using (Brush sb = new SolidBrush(Color.FromArgb(225, 96, 68, 34)))
                {
                    g.FillRectangle(lb, listRect);
                    g.DrawRectangle(Pens.SaddleBrown, listRect);

                    for (int i = 0; i < animals.Count && i < 8; i++)
                    {
                        AnimalData a = animals[i];
                        Rectangle row = new Rectangle(listRect.X + 6, listRect.Y + 6 + i * 49, listRect.Width - 12, 45);
                        if (i == SelectedAnimalIndex) g.FillRectangle(sb, row);
                        g.DrawRectangle(i == SelectedAnimalIndex ? Pens.Gold : Pens.DimGray, row);

                        Image spr = ctx.GetSprite(a.GetCurrentAnimationSpriteKey(0f)) ?? ctx.GetSprite(a.SpriteKey);
                        if (spr != null) g.DrawImage(spr, new Rectangle(row.X + 6, row.Y + 5, 34, 34));

                        string sexGlyph = a.Sex == AnimalSex.Male ? "♂" : "♀";
                        string kindTag = "[" + a.GetOwnershipStatusLabel().ToUpperInvariant() + "]";
                        Brush tagB = a.OwnershipState == AnimalOwnershipState.Domesticated ? Brushes.LightGreen
                            : (a.OwnershipState == AnimalOwnershipState.Captured ? Brushes.Cyan : Brushes.Khaki);
                        g.DrawString(string.Format("{0} {1} {2}", kindTag, a.GetDisplayName(), sexGlyph), bf, tagB, row.X + 46, row.Y + 4);
                        g.DrawString(string.Format("{0}  •  HP: {1}/{2}  •  Local: {3}", a.GetSpeciesLabel(), a.HP, a.MaxHP, a.Biome),
                            sf, Brushes.WhiteSmoke, row.X + 46, row.Y + 24);
                    }
                }

                // Right Animal Care & Production Card
                Rectangle det = new Rectangle(c.X + 498, c.Y + 40, Math.Max(494, c.Width - 512), Math.Max(404, c.Height - 52));
                using (Brush db = new SolidBrush(Color.FromArgb(215, 32, 22, 16)))
                {
                    g.FillRectangle(db, det);
                    g.DrawRectangle(Pens.Gold, det);
                }

                if (animals.Count > 0 && SelectedAnimalIndex < animals.Count)
                {
                    AnimalData sel = animals[SelectedAnimalIndex];
                    Image spr = ctx.GetSprite(sel.GetCurrentAnimationSpriteKey(0f)) ?? ctx.GetSprite(sel.SpriteKey);
                    if (spr != null) g.DrawImage(spr, new Rectangle(det.X + 18, det.Y + 18, 72, 72));

                    g.DrawString(string.Format("{0} ({1})", sel.GetDisplayName().ToUpperInvariant(), sel.Sex == AnimalSex.Male ? "Macho ♂" : "Fêmea ♀"), tf, Brushes.Gold, det.X + 102, det.Y + 16);
                    g.DrawString(string.Format("Espécie: {0}  •  Status: {1}", sel.GetSpeciesLabel(), sel.GetOwnershipStatusLabel()), bf, Brushes.LightCyan, det.X + 102, det.Y + 40);
                    string dateInfo = !string.IsNullOrEmpty(sel.DomesticatedDateLabel) ? ("Domesticado em: " + sel.DomesticatedDateLabel)
                        : (!string.IsNullOrEmpty(sel.CapturedDateLabel) ? ("Capturado em: " + sel.CapturedDateLabel) : "Fauna Silvestre Nativa");
                    g.DrawString(dateInfo, bf, sel.OwnershipState == AnimalOwnershipState.Domesticated ? Brushes.LightGreen : Brushes.Khaki, det.X + 102, det.Y + 62);

                    g.DrawString(string.Format("Estado Atual: {0}   |   Localização: {1} ({2:F0}, {3:F0})",
                        sel.GetStateName(), sel.Biome, sel.X, sel.Y), bf, Brushes.White, det.X + 18, det.Y + 104);

                    // Health & Feeding Bars
                    g.DrawString(string.Format("Saúde: {0} / {1} HP ({2})", sel.HP, sel.MaxHP, sel.IsWounded ? "Ferido" : "Saudável"),
                        bf, sel.IsWounded ? Brushes.Salmon : Brushes.LimeGreen, det.X + 18, det.Y + 132);
                    g.DrawString(string.Format("Alimentação: {0}% ({1})   |   Afeto: {2}/10 ♥",
                        sel.Hunger, sel.FedToday ? "Alimentado Hoje" : "Com Fome", sel.GetHearts()),
                        bf, Brushes.Wheat, det.X + 18, det.Y + 156);

                    g.DrawString("PRODUÇÃO E PRODUTOS DISPONÍVEIS:", bf, Brushes.Gold, det.X + 18, det.Y + 190);
                    string prodInfo;
                    if (sel.Species == AnimalSpecies.Galinha)
                        prodInfo = sel.HasProductReady ? "🥚 Ovo de Galinha PRONTO no ninho para coleta ([E])!"
                            : string.Format("Produz Ovo de Galinha a cada {0:F0}h quando alimentada (Progresso: {1:F1}h / {0:F0}h).", sel.EggLayRequiredHours, sel.EggLayTimerHours);
                    else if (sel.Species == AnimalSpecies.Pato)
                        prodInfo = sel.HasProductReady ? "🥚 Ovo de Pato PRONTO no ninho para coleta ([E])!"
                            : string.Format("Produz Ovo de Pato a cada {0:F0}h com acesso ao córrego (Progresso: {1:F1}h / {0:F0}h).", sel.EggLayRequiredHours, sel.EggLayTimerHours);
                    else
                        prodInfo = "Animal silvestre nativo. Foge ao detectar aproximação. Na caça fornece Carne, Pele/Couro e Osso.";
                    g.DrawString(prodInfo, sf, Brushes.LightGreen, new RectangleF(det.X + 18, det.Y + 214, 456, 42));

                    g.DrawString("INFORMAÇÕES DE CUIDADO E COMPORTAMENTO:", bf, Brushes.Gold, det.X + 18, det.Y + 260);
                    g.DrawString("• Alimente galinhas e patos segurando Milho, Nabo ou Fibra Vegetal e apertando [E].\n• Todos os animais reagem à aproximação do jogador e fogem caso se assustem.\n• Patos nadam no córrego da fazenda; coelhos e pacas buscam cobertura na vegetação.",
                        sf, Brushes.WhiteSmoke, new RectangleF(det.X + 18, det.Y + 282, 456, 62));

                    if (IsRenamingAnimalInTab)
                    {
                        g.DrawString("Digite o novo nome e pressione [ENTER]: " + AnimalRenameBuffer + "_", bf, Brushes.Yellow, det.X + 18, det.Y + 350);
                    }
                    else
                    {
                        PixelArtTheme.DrawWoodButton(g, new Rectangle(det.X + 18, det.Y + 348, 220, 40),
                            "RENOMEAR ANIMAL", Color.SteelBlue, bf);
                    }
                }
            }
        }

        private bool HandleAnimalsTabClick(Point pt, Rectangle c, MainPanelContext ctx, out string statusBanner)
        {
            statusBanner = "";
            List<AnimalData> animals = ctx.Animals.Animals;
            Rectangle listRect = new Rectangle(c.X + 14, c.Y + 40, 470, 404);
            for (int i = 0; i < animals.Count && i < 8; i++)
            {
                if (new Rectangle(listRect.X + 6, listRect.Y + 6 + i * 49, listRect.Width - 12, 45).Contains(pt))
                {
                    SelectedAnimalIndex = i;
                    IsRenamingAnimalInTab = false;
                    if (ctx.PlaySound != null) ctx.PlaySound("menu_click.wav");
                    return true;
                }
            }

            Rectangle det = new Rectangle(c.X + 498, c.Y + 40, Math.Max(494, c.Width - 512), Math.Max(404, c.Height - 52));
            if (animals.Count > 0 && SelectedAnimalIndex < animals.Count && new Rectangle(det.X + 18, det.Y + 348, 220, 40).Contains(pt))
            {
                IsRenamingAnimalInTab = true;
                AnimalRenameBuffer = animals[SelectedAnimalIndex].GetDisplayName();
                if (ctx.PlaySound != null) ctx.PlaySound("menu_click.wav");
                return true;
            }
            return true;
        }

        // =====================================================================
        // 5.10. ABA CALENDÁRIO (4 Estações x 28 Dias, Clima, Eventos e Aniversários)
        // =====================================================================
        private static readonly string[] WeekDayNames =
        {
            "Segunda", "Terça", "Quarta", "Quinta", "Sexta", "Sábado", "Domingo"
        };

        private static string GetCalendarDayEventOrBirthday(Season season, int day)
        {
            if (day == 7) return "🎂 Aniversário de Helena (Armazém)";
            if (day == 14) return "🎪 Feira Rural & Artesanato de Yacanto";
            if (day == 18) return "🎂 Aniversário de Antônio";
            if (day == 21) return "🎣 Torneio de Pesca do Rio Yacanto";
            if (day == 24) return "🎂 Aniversário de Bastião (Ferreiro)";
            if (day == 28) return "🌾 Festival da Colheita de " + season;
            return "";
        }

        private void DrawCalendarTab(Graphics g, Rectangle c, MainPanelContext ctx)
        {
            TimeSystem t = ctx.Time;
            string weekDay = WeekDayNames[(Math.Max(1, t.Day) - 1) % 7];

            using (Font tf = new Font("Segoe UI", F(11.5f), FontStyle.Bold))
            using (Font bf = new Font("Segoe UI", F(8.8f), FontStyle.Bold))
            using (Font sf = new Font("Segoe UI", F(7.6f), FontStyle.Regular))
            {
                g.DrawString(string.Format("CALENDÁRIO DE VILA YACANTO — {0}  •  Dia {1} de 28 ({2}-feira)  •  Ano {3}",
                    t.GetSeasonName().ToUpperInvariant(), t.Day, weekDay, t.Year), tf, Brushes.Gold, c.X + 16, c.Y + 12);

                // Left 7x4 Calendar Grid (28 Days)
                Rectangle calBox = new Rectangle(c.X + 14, c.Y + 44, 616, 400);
                using (Brush cb = new SolidBrush(Color.FromArgb(205, 26, 18, 14)))
                {
                    g.FillRectangle(cb, calBox);
                    g.DrawRectangle(Pens.SaddleBrown, calBox);
                }

                int cellW = 84, cellH = 84;
                for (int d = 0; d < 7; d++)
                {
                    g.DrawString(WeekDayNames[d], bf, Brushes.Khaki, calBox.X + 18 + d * cellW, calBox.Y + 8);
                }

                for (int day = 1; day <= 28; day++)
                {
                    int col = (day - 1) % 7;
                    int row = (day - 1) / 7;
                    Rectangle cell = new Rectangle(calBox.X + 12 + col * cellW, calBox.Y + 32 + row * cellH, cellW - 4, cellH - 4);
                    bool isToday = (day == t.Day);
                    string ev = GetCalendarDayEventOrBirthday(t.CurrentSeason, day);
                    if (ctx.Festivals != null)
                    {
                        bool isRev;
                        FestivalDefinition fd = ctx.Festivals.GetFestivalOnDate(t.CurrentSeason, day, t.Year, out isRev);
                        if (fd != null) ev = isRev ? "Réveillon da Vila" : fd.Name;
                    }

                    using (Brush db = new SolidBrush(isToday ? Color.FromArgb(230, 118, 84, 34) : Color.FromArgb(210, 38, 28, 20)))
                    {
                        g.FillRectangle(db, cell);
                        g.DrawRectangle(isToday ? Pens.Gold : Pens.DimGray, cell);
                    }

                    g.DrawString("Dia " + day + (isToday ? " (HOJE)" : ""), bf, isToday ? Brushes.Gold : Brushes.White, cell.X + 4, cell.Y + 4);
                    if (!string.IsNullOrEmpty(ev))
                    {
                        g.DrawString(ev, sf, Brushes.LightGreen, new RectangleF(cell.X + 4, cell.Y + 24, cell.Width - 6, 52));
                    }
                }

                // Right Clock, Weather & Upcoming Events Card
                Rectangle det = new Rectangle(c.X + 644, c.Y + 44, Math.Max(348, c.Width - 658), Math.Max(400, c.Height - 56));
                using (Brush db = new SolidBrush(Color.FromArgb(215, 32, 22, 16)))
                {
                    g.FillRectangle(db, det);
                    g.DrawRectangle(Pens.Gold, det);
                }

                g.DrawString("RELÓGIO E CLIMA ATUAL", tf, Brushes.Gold, det.X + 16, det.Y + 14);
                g.DrawString(string.Format("• Horário: {0} ({1})\n• Clima de Hoje: {2}\n• Estação: {3} (28 dias por estação)\n• Dia da Semana: {4}-feira",
                    t.GetFormattedTime(), t.GetPeriodName(), t.GetWeatherName(), t.GetSeasonName(), weekDay),
                    bf, Brushes.LightCyan, det.X + 16, det.Y + 44);

                g.DrawString("FESTIVIDADES BRASILEIRAS DESTA ESTAÇÃO:", bf, Brushes.Gold, det.X + 16, det.Y + 146);
                int ey = det.Y + 170;
                if (ctx.Festivals != null)
                {
                    List<FestivalDefinition> seasonFests = ctx.Festivals.GetFestivalsForSeason(t.CurrentSeason);
                    for (int fi = 0; fi < seasonFests.Count; fi++)
                    {
                        FestivalDefinition fd = seasonFests[fi];
                        int fDay = BrazilianFestivalsSystem.GetStartDayForYear(fd, t.Year);
                        string dateStr = fd.ExtraReveillonDay > 0
                            ? string.Format("Dias {0}-{1} & {2}", fDay, fDay + fd.DurationDays - 1, fd.ExtraReveillonDay)
                            : (fd.DurationDays > 1 ? string.Format("Dias {0}-{1}", fDay, fDay + fd.DurationDays - 1) : ("Dia " + fDay));
                        if (fd.IsMovableDate) dateStr += " (móvel)";
                        g.DrawString(string.Format("★ {0} — {1}", fd.Name, dateStr), bf, Brushes.LightGreen, det.X + 16, ey);
                        ey += 18;
                        g.DrawString(string.Format("Local: {0} ({1:00}h–{2:00}h)", fd.Location, (int)fd.StartHour, (int)fd.EndHour),
                            sf, Brushes.Khaki, det.X + 18, ey);
                        ey += 16;
                        g.DrawString(fd.Description, sf, Brushes.WhiteSmoke, new RectangleF(det.X + 18, ey, det.Width - 32, 46));
                        ey += 52;
                    }
                }
            }
        }

        private bool HandleCalendarTabClick(Point pt, Rectangle c, MainPanelContext ctx, out string statusBanner)
        {
            statusBanner = "";
            return true;
        }

        // =====================================================================
        // 5.11. ABA CONFIGURAÇÕES (Áudio, Resolução, Tela Cheia, Sensibilidade, Zoom)
        // =====================================================================
        private void DrawSettingsTab(Graphics g, Rectangle c, MainPanelContext ctx)
        {
            GameSettings s = ctx.Settings;
            using (Font tf = new Font("Segoe UI", F(11.5f), FontStyle.Bold))
            using (Font bf = new Font("Segoe UI", F(9.0f), FontStyle.Bold))
            using (Font sf = new Font("Segoe UI", 8.0f, FontStyle.Regular))
            {
                g.DrawString("CONFIGURAÇÕES GERAIS DE ÁUDIO, VÍDEO E CÂMERA", tf, Brushes.Gold, c.X + 18, c.Y + 12);

                string[] volNames =
                {
                    "Volume Geral (Master): " + s.MasterVolume + "%",
                    "Volume da Música: " + s.MusicVolume + "%",
                    "Volume de Efeitos Sonoros (SFX): " + s.SfxVolume + "%",
                    "Volume de Sons Ambientais e Natureza: " + s.AmbienceVolume + "%",
                    "Volume dos Animais: " + s.AnimalVolume + "%"
                };
                int[] volVals = { s.MasterVolume, s.MusicVolume, s.SfxVolume, s.AmbienceVolume, s.AnimalVolume };

                for (int i = 0; i < volNames.Length; i++)
                {
                    int ry = c.Y + 48 + i * 52;
                    g.DrawString(volNames[i], bf, Brushes.White, c.X + 20, ry + 8);
                    PixelArtTheme.DrawWoodButton(g, new Rectangle(c.X + 310, ry, 44, 34), "-", Color.SaddleBrown, bf);

                    Rectangle bar = new Rectangle(c.X + 362, ry + 7, 150, 20);
                    g.FillRectangle(Brushes.Black, bar);
                    g.FillRectangle(Brushes.SeaGreen, bar.X, bar.Y, (int)(bar.Width * (volVals[i] / 100f)), bar.Height);
                    g.DrawRectangle(Pens.Gold, bar);

                    PixelArtTheme.DrawWoodButton(g, new Rectangle(c.X + 520, ry, 44, 34), "+", Color.SeaGreen, bf);
                }

                // Right Column: Video, Mouse Sensitivity & Zoom Buttons Configuration
                int rx = c.X + 590;
                PixelArtTheme.DrawWoodButton(g, new Rectangle(rx, c.Y + 48, 386, 40),
                    "RESOLUÇÃO: " + s.GetResolutionLabel() + " (CLIQUE P/ ALTERNAR)", Color.SteelBlue, bf);
                PixelArtTheme.DrawWoodButton(g, new Rectangle(rx, c.Y + 100, 386, 40),
                    "TELA CHEIA: " + (s.Fullscreen ? "ATIVADA" : "MODO JANELA"), s.Fullscreen ? Color.SeaGreen : Color.DimGray, bf);
                PixelArtTheme.DrawWoodButton(g, new Rectangle(rx, c.Y + 152, 386, 40),
                    string.Format("PASSO DOS BOTÕES DE ZOOM (+ / -): {0:F2}x", s.ZoomSensitivity), Color.DarkGoldenrod, bf);
                PixelArtTheme.DrawWoodButton(g, new Rectangle(rx, c.Y + 204, 386, 40),
                    "INDICADOR DE NÍVEL DE ZOOM NA TELA: " + (s.ShowZoomIndicator ? "VISÍVEL" : "OCULTO"),
                    s.ShowZoomIndicator ? Color.SeaGreen : Color.DimGray, bf);
                PixelArtTheme.DrawWoodButton(g, new Rectangle(rx, c.Y + 256, 386, 40),
                    string.Format("VELOCIDADE DE TRANSIÇÃO DO ZOOM: {0:F0}", s.ZoomSmoothSpeed), Color.SaddleBrown, bf);

                PixelArtTheme.DrawWoodButton(g, new Rectangle(c.X + 20, c.Y + 340, 460, 44),
                    "RESTAURAR CONFIGURAÇÕES PADRÃO", Color.Crimson, bf);
                PixelArtTheme.DrawWoodButton(g, new Rectangle(rx, c.Y + 340, 386, 44),
                    "SALVAR CONFIGURAÇÕES AGORA", Color.SeaGreen, bf);

                g.DrawString("Nota: Os botões [+] e [-] no canto superior direito da tela controlam o zoom. O scroll do mouse troca os slots da barra rápida.",
                    sf, Brushes.Khaki, c.X + 20, c.Y + 404);
            }
        }

        private bool HandleSettingsTabClick(Point pt, Rectangle c, MainPanelContext ctx, out string statusBanner)
        {
            statusBanner = "";
            GameSettings s = ctx.Settings;

            for (int i = 0; i < 5; i++)
            {
                int ry = c.Y + 48 + i * 52;
                int delta = 0;
                if (new Rectangle(c.X + 310, ry, 44, 34).Contains(pt)) delta = -10;
                else if (new Rectangle(c.X + 520, ry, 44, 34).Contains(pt)) delta = 10;

                if (delta != 0)
                {
                    if (i == 0) s.MasterVolume = Math.Max(0, Math.Min(100, s.MasterVolume + delta));
                    else if (i == 1) s.MusicVolume = Math.Max(0, Math.Min(100, s.MusicVolume + delta));
                    else if (i == 2) s.SfxVolume = Math.Max(0, Math.Min(100, s.SfxVolume + delta));
                    else if (i == 3) { s.AmbienceVolume = Math.Max(0, Math.Min(100, s.AmbienceVolume + delta)); s.NatureVolume = s.AmbienceVolume; }
                    else if (i == 4) s.AnimalVolume = Math.Max(0, Math.Min(100, s.AnimalVolume + delta));

                    SaveManager.SaveSettings(ctx.BaseDir, s);
                    if (ctx.ApplySettingsCallback != null) ctx.ApplySettingsCallback();
                    if (ctx.PlaySound != null) ctx.PlaySound("menu_click.wav");
                    statusBanner = "Volume atualizado e salvo!";
                    return true;
                }
            }

            int rx = c.X + 590;
            if (new Rectangle(rx, c.Y + 48, 386, 40).Contains(pt))
            {
                s.ResolutionIndex = (s.ResolutionIndex + 1) % 3;
                SaveManager.SaveSettings(ctx.BaseDir, s);
                if (ctx.ApplySettingsCallback != null) ctx.ApplySettingsCallback();
                statusBanner = "Resolução alterada para: " + s.GetResolutionLabel();
                return true;
            }
            if (new Rectangle(rx, c.Y + 100, 386, 40).Contains(pt))
            {
                s.Fullscreen = !s.Fullscreen;
                SaveManager.SaveSettings(ctx.BaseDir, s);
                if (ctx.ApplySettingsCallback != null) ctx.ApplySettingsCallback();
                statusBanner = "Modo de tela atualizado!";
                return true;
            }
            if (new Rectangle(rx, c.Y + 152, 386, 40).Contains(pt))
            {
                s.ZoomSensitivity = s.ZoomSensitivity < 0.14f ? 0.15f : (s.ZoomSensitivity < 0.22f ? 0.25f : 0.10f);
                SaveManager.SaveSettings(ctx.BaseDir, s);
                statusBanner = string.Format("Passo dos botões de zoom ajustado para {0:F2}x.", s.ZoomSensitivity);
                return true;
            }
            if (new Rectangle(rx, c.Y + 204, 386, 40).Contains(pt))
            {
                s.ShowZoomIndicator = !s.ShowZoomIndicator;
                SaveManager.SaveSettings(ctx.BaseDir, s);
                statusBanner = "Indicador de zoom atualizado.";
                return true;
            }
            if (new Rectangle(rx, c.Y + 256, 386, 40).Contains(pt))
            {
                s.ZoomSmoothSpeed = s.ZoomSmoothSpeed < 9f ? 10f : (s.ZoomSmoothSpeed < 14f ? 16f : 6f);
                SaveManager.SaveSettings(ctx.BaseDir, s);
                statusBanner = "Velocidade de suavização do zoom atualizada.";
                return true;
            }
            if (new Rectangle(c.X + 20, c.Y + 340, 460, 44).Contains(pt))
            {
                s.MasterVolume = 80; s.MusicVolume = 70; s.SfxVolume = 85; s.AmbienceVolume = 75; s.NatureVolume = 80; s.AnimalVolume = 85;
                s.Fullscreen = false; s.ResolutionIndex = 0; s.ZoomSensitivity = 0.15f; s.ShowZoomIndicator = true; s.ZoomSmoothSpeed = 10f;
                if (ctx.Zoom != null) ctx.Zoom.ResetToDefault();
                SaveManager.SaveSettings(ctx.BaseDir, s);
                if (ctx.ApplySettingsCallback != null) ctx.ApplySettingsCallback();
                statusBanner = "Configurações padrão restauradas!";
                return true;
            }
            if (new Rectangle(rx, c.Y + 340, 386, 44).Contains(pt))
            {
                SaveManager.SaveSettings(ctx.BaseDir, s);
                if (ctx.ApplySettingsCallback != null) ctx.ApplySettingsCallback();
                statusBanner = "Configurações salvas com sucesso!";
                return true;
            }
            return true;
        }
    }
}
