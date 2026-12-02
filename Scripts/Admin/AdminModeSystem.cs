using System;
using System.Collections.Generic;
using VilaYacanto.Crafting;
using VilaYacanto.Inventory;
using VilaYacanto.NPCs;
using VilaYacanto.Resources;
using VilaYacanto.World;

namespace VilaYacanto.Admin
{
    [Serializable]
    public class AdminRecipeOverride
    {
        public string RecipeId { get; set; }
        public int OutputQuantity { get; set; }
        public List<RecipeIngredient> Ingredients { get; set; }

        public AdminRecipeOverride()
        {
            Ingredients = new List<RecipeIngredient>();
            OutputQuantity = 1;
        }
    }

    [Serializable]
    public class PreservedNpcResidence
    {
        public string NpcId { get; set; }
        public string NpcName { get; set; }
        public string OriginalHouseGroupId { get; set; }
        public int OriginalDoorX { get; set; }
        public int OriginalDoorY { get; set; }
        public int OriginalBedX { get; set; }
        public int OriginalBedY { get; set; }
    }

    /// <summary>
    /// Exclusive Administration Mode controller bound ONLY to saves with IsAdminSave == true.
    /// Provides: infinite crafting (never alters normal saves), unlimited Admin Vault overflow storage,
    /// per-save recipe editing, global world editing, click-to-pickup any world object,
    /// full house destruction & rebuilding with NPC preservation, and 6-species Tree Placement!
    /// </summary>
    public class AdminModeSystem
    {
        public bool IsActive { get; set; }
        public bool IsAdminPanelOpen { get; set; }

        // Unlimited Admin Vault (receives crafted/picked-up items when 10-slot backpack is full so Admin is NEVER blocked!)
        public List<InventorySlot> AdminVault { get; set; }

        // Per-save recipe overrides (strictly isolated to Admin Save; never written to global recipes.json!)
        public List<AdminRecipeOverride> RecipeOverrides { get; set; }

        // Preserved NPC residence records when Admin destroys/rebuilds a house (never deletes NPCs!)
        public List<PreservedNpcResidence> PreservedNpcResidences { get; set; }

        // Click-to-Pickup Removal Tool [F7] & Full Building Demolish Tool [F8]
        public bool IsRemovalToolActive { get; set; }
        public bool IsDemolishHouseToolActive { get; set; }
        public string HoveredObjectLabel { get; set; }
        public string HoveredHouseGroupId { get; set; }
        public bool HoveredIsSpecialBuilding { get; set; }
        public int HoveredTileX { get; set; }
        public int HoveredTileY { get; set; }

        // Tree Placement / Move / Replace / Remove Tool State
        public bool IsTreeToolActive { get; set; }
        public int SelectedTreeSpeciesIndex { get; set; }
        public bool IsMovingExistingTree { get; set; }
        public ResourceNode HeldTreeToMove { get; set; }
        public int CursorTileX { get; set; }
        public int CursorTileY { get; set; }
        public bool CursorIsValid { get; set; }
        public string CursorMessage { get; set; }

        public static readonly TreeSpecies[] AllTreeSpecies =
        {
            TreeSpecies.IpeAmarelo,
            TreeSpecies.IpeRoxo,
            TreeSpecies.Mangueira,
            TreeSpecies.Jabuticabeira,
            TreeSpecies.Coqueiro,
            TreeSpecies.PauBrasil
        };

        public AdminModeSystem()
        {
            AdminVault = new List<InventorySlot>();
            RecipeOverrides = new List<AdminRecipeOverride>();
            PreservedNpcResidences = new List<PreservedNpcResidence>();
            CursorMessage = "";
            HoveredObjectLabel = "";
            HoveredHouseGroupId = "";
        }

        public void ResetForNormalSave()
        {
            IsActive = false;
            IsAdminPanelOpen = false;
            IsTreeToolActive = false;
            IsRemovalToolActive = false;
            IsDemolishHouseToolActive = false;
            IsMovingExistingTree = false;
            HeldTreeToMove = null;
            HoveredObjectLabel = "";
            HoveredHouseGroupId = "";
            HoveredIsSpecialBuilding = false;
            AdminVault.Clear();
            RecipeOverrides.Clear();
            PreservedNpcResidences.Clear();
        }

        public TreeSpecies GetSelectedTreeSpecies()
        {
            int idx = Math.Max(0, Math.Min(AllTreeSpecies.Length - 1, SelectedTreeSpeciesIndex));
            return AllTreeSpecies[idx];
        }

        public void CycleTreeSpecies(int delta)
        {
            SelectedTreeSpeciesIndex = (SelectedTreeSpeciesIndex + delta + AllTreeSpecies.Length) % AllTreeSpecies.Length;
        }

        public void StoreInAdminVault(string itemId, int quantity)
        {
            if (string.IsNullOrEmpty(itemId) || quantity <= 0) return;
            for (int i = 0; i < AdminVault.Count; i++)
            {
                if (!AdminVault[i].IsEmpty() && string.Equals(AdminVault[i].ItemId, itemId, StringComparison.OrdinalIgnoreCase))
                {
                    AdminVault[i].Quantity += quantity;
                    return;
                }
            }
            AdminVault.Add(new InventorySlot { ItemId = itemId, Quantity = quantity, ToolLevel = 0 });
        }

        public bool WithdrawFromAdminVault(int vaultIndex, InventorySystem inv, int qty, out string msg)
        {
            msg = "";
            if (vaultIndex < 0 || vaultIndex >= AdminVault.Count || inv == null) return false;
            InventorySlot vs = AdminVault[vaultIndex];
            if (vs.IsEmpty()) return false;
            int take = Math.Min(qty, vs.Quantity);
            if (!inv.AddItem(vs.ItemId, take))
            {
                msg = "Mochila cheia (20/20)! Libere um slot para retirar do Depósito Admin.";
                return false;
            }
            vs.Quantity -= take;
            if (vs.Quantity <= 0) AdminVault.RemoveAt(vaultIndex);
            msg = "Retirado do Depósito Admin para a mochila!";
            return true;
        }

        /// <summary>
        /// Modifies a recipe strictly inside this Admin Save (never touches global recipes.json!).
        /// </summary>
        public bool ModifyRecipeForAdminSave(CraftingSystem crafting, string recipeId, int newOutputQty, List<RecipeIngredient> newIngredients, out string msg)
        {
            msg = "";
            if (!IsActive || crafting == null || string.IsNullOrEmpty(recipeId))
            {
                msg = "Edição de receitas disponível apenas no Save de Administração.";
                return false;
            }
            CraftingRecipe rec = crafting.Recipes.Find(r => string.Equals(r.Id, recipeId, StringComparison.OrdinalIgnoreCase));
            if (rec == null)
            {
                msg = "Receita não encontrada: " + recipeId;
                return false;
            }

            rec.OutputQuantity = Math.Max(1, newOutputQty);
            if (newIngredients != null)
            {
                rec.Ingredients = new List<RecipeIngredient>();
                for (int i = 0; i < newIngredients.Count; i++)
                    rec.Ingredients.Add(new RecipeIngredient { ItemId = newIngredients[i].ItemId, Quantity = Math.Max(1, newIngredients[i].Quantity) });
            }

            RecipeOverrides.RemoveAll(o => string.Equals(o.RecipeId, recipeId, StringComparison.OrdinalIgnoreCase));
            RecipeOverrides.Add(new AdminRecipeOverride
            {
                RecipeId = rec.Id,
                OutputQuantity = rec.OutputQuantity,
                Ingredients = new List<RecipeIngredient>(rec.Ingredients)
            });
            msg = string.Format("[ADMIN] Receita '{0}' modificada neste save (produz {1}x)!", rec.Name, rec.OutputQuantity);
            return true;
        }

        public void ApplyOverridesToCrafting(CraftingSystem crafting)
        {
            if (!IsActive || crafting == null || RecipeOverrides == null) return;
            for (int i = 0; i < RecipeOverrides.Count; i++)
            {
                AdminRecipeOverride ov = RecipeOverrides[i];
                CraftingRecipe rec = crafting.Recipes.Find(r => string.Equals(r.Id, ov.RecipeId, StringComparison.OrdinalIgnoreCase));
                if (rec == null) continue;
                rec.OutputQuantity = Math.Max(1, ov.OutputQuantity);
                if (ov.Ingredients != null && ov.Ingredients.Count > 0)
                    rec.Ingredients = new List<RecipeIngredient>(ov.Ingredients);
            }
        }

        /// <summary>
        /// Validates whether a tree can be placed at (tx, ty) in the given biome without blocking roads, water, buildings, or NPCs!
        /// </summary>
        public bool ValidateTreePlacement(string biome, int tx, int ty, WorldManager world, ModularBuildingSystem modular, MasonryAndPlacementSystem placed, NPCSystem npcs, out string reason)
        {
            reason = "Posição válida para árvore";
            if (!IsActive) { reason = "Ferramenta exclusiva do Save de Administração"; return false; }
            if (world == null || world.IsInteriorBiome(biome) || string.Equals(biome, "Mina", StringComparison.OrdinalIgnoreCase))
            {
                reason = "Não é possível plantar árvores em interiores ou na Mina";
                return false;
            }
            int maxW = world.GetBiomeWidth(biome);
            int maxH = world.GetBiomeHeight(biome);
            if (tx < 2 || ty < 2 || tx >= maxW - 2 || ty >= maxH - 2) { reason = "Fora dos limites do mapa"; return false; }
            if (world.IsWaterTile(biome, tx, ty) || world.IsTileBlocked(biome, tx, ty)) { reason = "Bloqueado por água ou obstáculo"; return false; }
            if (string.Equals(biome, "Vila", StringComparison.OrdinalIgnoreCase) && WorldManager.IsVilaRoadTile(tx, ty))
            {
                reason = "Não é permitido bloquear caminhos da Vila";
                return false;
            }
            if (modular != null && (modular.GetPieceOnLayer(biome, tx, ty, ModularLayer.FoundationFloor) != null || modular.IsTileBlocked(biome, tx, ty)))
            {
                reason = "Bloqueado por construção modular";
                return false;
            }
            if (placed != null && placed.GetAt(biome, tx, ty) != null)
            {
                reason = "Bloqueado por objeto/móvel";
                return false;
            }
            if (npcs != null)
            {
                for (int i = 0; i < npcs.Villagers.Count; i++)
                {
                    NPCData v = npcs.Villagers[i];
                    if (string.Equals(v.Biome, biome, StringComparison.OrdinalIgnoreCase) &&
                        Math.Abs(v.X - tx) < 1.1f && Math.Abs(v.Y - ty) < 1.1f)
                    {
                        reason = "NPC próximo ao local";
                        return false;
                    }
                }
            }
            return true;
        }

        public bool PlaceOrReplaceTree(string biome, int tx, int ty, TreeSpecies species, WorldManager world, ResourceSystem res, ModularBuildingSystem modular, MasonryAndPlacementSystem placed, NPCSystem npcs, out string msg)
        {
            msg = "";
            if (!IsActive || res == null) { msg = "Modo Administração inativo."; return false; }

            // If a tree already exists here, replace its species in place!
            ResourceNode existing = res.GetNodeAt(biome, tx, ty);
            if (existing != null && existing.NodeType == ResourceNodeType.Tree)
            {
                existing.Species = species;
                existing.IsBorderTree = false;
                msg = "[ADMIN] Árvore substituída por " + ResourceSystem.GetSpeciesDisplayName(species) + "!";
                return true;
            }

            if (!ValidateTreePlacement(biome, tx, ty, world, modular, placed, npcs, out msg))
                return false;

            ResourceNode newTree = new ResourceNode
            {
                Biome = biome,
                X = tx,
                Y = ty,
                NodeType = ResourceNodeType.Tree,
                Species = species,
                HP = 3,
                MaxHP = 3,
                DropItemId = "madeira",
                DropCount = 4,
                IsBorderTree = false
            };
            res.Nodes.Add(newTree);
            res.RebuildGridIndex();
            msg = "[ADMIN] Plantada: " + ResourceSystem.GetSpeciesDisplayName(species) + string.Format(" em ({0},{1})!", tx, ty);
            return true;
        }

        public bool RemoveTreeAt(string biome, int tx, int ty, ResourceSystem res, out string msg)
        {
            msg = "";
            if (!IsActive || res == null) return false;
            ResourceNode existing = res.GetNodeAt(biome, tx, ty);
            if (existing == null || existing.NodeType != ResourceNodeType.Tree)
            {
                msg = "Nenhuma árvore neste tile para remover.";
                return false;
            }
            res.Nodes.Remove(existing);
            res.RebuildGridIndex();
            msg = "[ADMIN] Árvore removida de " + string.Format("({0},{1}).", tx, ty);
            return true;
        }

        public bool MoveTree(string biome, int fromX, int fromY, int toX, int toY, WorldManager world, ResourceSystem res, ModularBuildingSystem modular, MasonryAndPlacementSystem placed, NPCSystem npcs, out string msg)
        {
            msg = "";
            if (!IsActive || res == null) return false;
            ResourceNode existing = res.GetNodeAt(biome, fromX, fromY);
            if (existing == null || existing.NodeType != ResourceNodeType.Tree)
            {
                msg = "Nenhuma árvore na posição de origem.";
                return false;
            }
            if (!ValidateTreePlacement(biome, toX, toY, world, modular, placed, npcs, out msg))
                return false;
            if (res.GetNodeAt(biome, toX, toY) != null)
            {
                msg = "Já existe um recurso no destino.";
                return false;
            }
            existing.X = toX;
            existing.Y = toY;
            existing.IsBorderTree = false;
            res.RebuildGridIndex();
            msg = "[ADMIN] Árvore movida para " + string.Format("({0},{1})!", toX, toY);
            return true;
        }

        // =========================================================================
        // 4.1 UNLIMITED CRAFTING FOR ANY ITEM IN CATALOG (ADMIN SAVE ONLY)
        // =========================================================================
        public void GiveToAdminInventoryOrVault(string itemId, int quantity, InventorySystem inv)
        {
            if (string.IsNullOrEmpty(itemId) || quantity <= 0) return;
            if (inv != null && inv.CanFitItem(itemId, quantity))
                inv.AddItem(itemId, quantity);
            else
                StoreInAdminVault(itemId, quantity);
        }

        public bool CraftAnyItemUnlimited(string itemId, int quantity, InventorySystem inv, out string msg)
        {
            msg = "";
            if (!IsActive || inv == null || string.IsNullOrEmpty(itemId) || quantity <= 0)
            {
                msg = "Fabricação ilimitada exclusiva do Save de Administração.";
                return false;
            }
            ItemDefinition def = inv.GetItemDef(itemId);
            if (def == null)
            {
                msg = "Item não encontrado no catálogo: " + itemId;
                return false;
            }
            bool wentToBackpack = inv.CanFitItem(itemId, quantity);
            if (wentToBackpack)
                inv.AddItem(itemId, quantity);
            else
                StoreInAdminVault(itemId, quantity);

            msg = wentToBackpack
                ? string.Format("[ADMIN] Criado: {0}x {1} na mochila!", quantity, def.Name)
                : string.Format("[ADMIN] Criado: {0}x {1} no Depósito Admin!", quantity, def.Name);
            return true;
        }

        public static bool IsSpecialCivicBuilding(string groupId)
        {
            if (string.IsNullOrEmpty(groupId)) return false;
            return groupId.StartsWith("Estab_", StringComparison.OrdinalIgnoreCase)
                || groupId.IndexOf("Prefeitura", StringComparison.OrdinalIgnoreCase) >= 0
                || groupId.IndexOf("Armazem", StringComparison.OrdinalIgnoreCase) >= 0
                || groupId.IndexOf("Forja", StringComparison.OrdinalIgnoreCase) >= 0;
        }

        public static string MapTreeSpeciesToItemId(TreeSpecies sp)
        {
            return "admin_tree_" + sp.ToString();
        }

        public static bool TryParseAdminTreeItem(string itemId, out TreeSpecies species)
        {
            species = TreeSpecies.IpeAmarelo;
            if (string.IsNullOrEmpty(itemId) || !itemId.StartsWith("admin_tree_", StringComparison.OrdinalIgnoreCase))
                return false;
            string name = itemId.Substring("admin_tree_".Length);
            try
            {
                species = (TreeSpecies)Enum.Parse(typeof(TreeSpecies), name, true);
                return true;
            }
            catch { return false; }
        }

        public static string MapWorldPropToItemId(WorldPropType pt)
        {
            switch (pt)
            {
                case WorldPropType.Bench: return "admin_prop_Bench";
                case WorldPropType.Barrel: return "admin_prop_Barrel";
                case WorldPropType.Crate: return "admin_prop_Crate";
                case WorldPropType.FlowerBed: return "admin_prop_FlowerBed";
                case WorldPropType.Wildflowers: return "admin_prop_Wildflowers";
                case WorldPropType.FenceH: return "admin_prop_FenceH";
                case WorldPropType.FenceV: return "admin_prop_FenceV";
                case WorldPropType.FallenLog: return "admin_prop_FallenLog";
                case WorldPropType.Mushroom: return "admin_prop_Mushroom";
                default: return "admin_prop_Generic";
            }
        }

        public static bool TryParseAdminPropItem(string itemId, out WorldPropType propType)
        {
            propType = WorldPropType.Crate;
            if (string.IsNullOrEmpty(itemId) || !itemId.StartsWith("admin_prop_", StringComparison.OrdinalIgnoreCase))
                return false;
            string name = itemId.Substring("admin_prop_".Length);
            if (string.Equals(name, "Lamp", StringComparison.OrdinalIgnoreCase)) return false;
            if (string.Equals(name, "Generic", StringComparison.OrdinalIgnoreCase)) { propType = WorldPropType.Crate; return true; }
            try
            {
                propType = (WorldPropType)Enum.Parse(typeof(WorldPropType), name, true);
                return true;
            }
            catch { return false; }
        }

        public static bool IsAdminWorldPlaceableItem(string itemId)
        {
            if (string.IsNullOrEmpty(itemId)) return false;
            return itemId.StartsWith("admin_tree_", StringComparison.OrdinalIgnoreCase)
                || itemId.StartsWith("admin_prop_", StringComparison.OrdinalIgnoreCase)
                || string.Equals(itemId, "admin_rock_comum", StringComparison.OrdinalIgnoreCase);
        }

        // =========================================================================
        // 4.3 INSPECT & CLICK-TO-PICKUP ANY WORLD OBJECT (WITH CONTAINER PRESERVATION)
        // =========================================================================
        public bool InspectObjectAt(string biome, int tx, int ty, WorldManager world, ResourceSystem res, ModularBuildingSystem modular, MasonryAndPlacementSystem placed,
            out string label, out string houseGroupId, out bool isSpecialBuilding)
        {
            label = "";
            houseGroupId = "";
            isSpecialBuilding = false;
            HoveredTileX = tx;
            HoveredTileY = ty;

            if (placed != null)
            {
                PlacedObject po = placed.GetAt(biome, tx, ty);
                if (po != null)
                {
                    label = po.Name ?? po.ItemId;
                    HoveredObjectLabel = label;
                    HoveredHouseGroupId = "";
                    HoveredIsSpecialBuilding = false;
                    return true;
                }
            }
            if (modular != null)
            {
                List<ModularPiece> pieces = modular.GetPiecesAt(biome, tx, ty);
                if (pieces != null && pieces.Count > 0)
                {
                    ModularPiece top = pieces[pieces.Count - 1];
                    label = top.Name ?? top.ItemId;
                    houseGroupId = top.HouseGroupId ?? "";
                    isSpecialBuilding = IsSpecialCivicBuilding(houseGroupId);
                    HoveredObjectLabel = string.IsNullOrEmpty(houseGroupId) ? label : (label + " [" + houseGroupId + "]");
                    HoveredHouseGroupId = houseGroupId;
                    HoveredIsSpecialBuilding = isSpecialBuilding;
                    return true;
                }
            }
            if (res != null)
            {
                ResourceNode node = res.GetNodeAt(biome, tx, ty);
                if (node != null)
                {
                    label = node.NodeType == ResourceNodeType.Tree
                        ? ("Árvore: " + ResourceSystem.GetSpeciesDisplayName(node.Species))
                        : (node.NodeType == ResourceNodeType.Rock ? "Rocha / Minério" : "Vegetação");
                    HoveredObjectLabel = label;
                    HoveredHouseGroupId = "";
                    HoveredIsSpecialBuilding = false;
                    return true;
                }
            }
            if (world != null)
            {
                List<StreetLamp> lamps;
                if (world.Lamps.TryGetValue(biome, out lamps))
                {
                    for (int i = 0; i < lamps.Count; i++)
                    {
                        if (lamps[i].TileX == tx && lamps[i].TileY == ty)
                        {
                            label = "Poste de Iluminação";
                            HoveredObjectLabel = label;
                            HoveredHouseGroupId = "";
                            HoveredIsSpecialBuilding = false;
                            return true;
                        }
                    }
                }
                List<WorldProp> props;
                if (world.Props.TryGetValue(biome, out props))
                {
                    for (int i = 0; i < props.Count; i++)
                    {
                        if (props[i].TileX == tx && props[i].TileY == ty)
                        {
                            label = string.IsNullOrEmpty(props[i].Label) ? ("Objeto: " + props[i].PropType) : props[i].Label;
                            HoveredObjectLabel = label;
                            HoveredHouseGroupId = "";
                            HoveredIsSpecialBuilding = false;
                            return true;
                        }
                    }
                }
            }

            HoveredObjectLabel = "";
            HoveredHouseGroupId = "";
            HoveredIsSpecialBuilding = false;
            return false;
        }

        public bool PickupObjectAt(string biome, int tx, int ty, WorldManager world, ResourceSystem res, ModularBuildingSystem modular, MasonryAndPlacementSystem placed, InventorySystem inv, out string msg)
        {
            msg = "";
            if (!IsActive) { msg = "Ferramenta exclusiva do Save de Administração."; return false; }

            // 1. Placed furniture / machine / container (preserve ALL stored container items!)
            if (placed != null)
            {
                PlacedObject po = placed.GetAt(biome, tx, ty);
                if (po != null)
                {
                    int savedStored = 0;
                    if (po.IsContainer && po.ContainerSlots != null)
                    {
                        for (int s = 0; s < po.ContainerSlots.Count; s++)
                        {
                            InventorySlot slot = po.ContainerSlots[s];
                            if (!slot.IsEmpty())
                            {
                                GiveToAdminInventoryOrVault(slot.ItemId, slot.Quantity, inv);
                                savedStored += slot.Quantity;
                                slot.Clear();
                            }
                        }
                    }
                    placed.PlacedObjects.Remove(po);
                    string itemToGive = !string.IsNullOrEmpty(po.ItemId) ? po.ItemId : "admin_prop_Generic";
                    GiveToAdminInventoryOrVault(itemToGive, 1, inv);
                    msg = savedStored > 0
                        ? string.Format("[ADMIN] '{0}' retirado + {1} item(ns) do baú preservados!", po.Name, savedStored)
                        : string.Format("[ADMIN] '{0}' retirado para o inventário!", po.Name);
                    return true;
                }
            }

            // 2. Modular building piece (top layer first)
            if (modular != null)
            {
                List<ModularPiece> pieces = modular.GetPiecesAt(biome, tx, ty);
                if (pieces != null && pieces.Count > 0)
                {
                    ModularPiece top = pieces[pieces.Count - 1];
                    modular.Pieces.Remove(top);
                    GiveToAdminInventoryOrVault(top.ItemId, 1, inv);
                    msg = string.Format("[ADMIN] Peça '{0}' retirada para o inventário!", top.Name);
                    return true;
                }
            }

            // 3. ResourceNode (Trees, Rocks, Ores, Bushes)
            if (res != null)
            {
                ResourceNode node = res.GetNodeAt(biome, tx, ty);
                if (node != null)
                {
                    res.Nodes.Remove(node);
                    res.RebuildGridIndex();
                    string givenId = node.NodeType == ResourceNodeType.Tree
                        ? MapTreeSpeciesToItemId(node.Species)
                        : (node.NodeType == ResourceNodeType.Rock ? "admin_rock_comum" : (!string.IsNullOrEmpty(node.DropItemId) ? node.DropItemId : "fibra"));
                    GiveToAdminInventoryOrVault(givenId, 1, inv);
                    msg = string.Format("[ADMIN] {0} retirado para o inventário!",
                        node.NodeType == ResourceNodeType.Tree ? ResourceSystem.GetSpeciesDisplayName(node.Species) : "Recurso");
                    return true;
                }
            }

            // 4. Street Lamps
            if (world != null)
            {
                List<StreetLamp> lamps;
                if (world.Lamps.TryGetValue(biome, out lamps))
                {
                    for (int i = 0; i < lamps.Count; i++)
                    {
                        if (lamps[i].TileX == tx && lamps[i].TileY == ty)
                        {
                            lamps.RemoveAt(i);
                            GiveToAdminInventoryOrVault("admin_prop_Lamp", 1, inv);
                            msg = "[ADMIN] Poste de iluminação retirado para o inventário!";
                            return true;
                        }
                    }
                }

                // 5. World Props (benches, barrels, crates, flower beds, fences, etc.)
                List<WorldProp> props;
                if (world.Props.TryGetValue(biome, out props))
                {
                    for (int i = 0; i < props.Count; i++)
                    {
                        if (props[i].TileX == tx && props[i].TileY == ty)
                        {
                            WorldProp wp = props[i];
                            props.RemoveAt(i);
                            GiveToAdminInventoryOrVault(MapWorldPropToItemId(wp.PropType), 1, inv);
                            msg = string.Format("[ADMIN] Objeto '{0}' retirado para o inventário!", wp.PropType);
                            return true;
                        }
                    }
                }
            }

            msg = "Nenhum objeto removível neste tile.";
            return false;
        }

        // =========================================================================
        // 4.2 & 4.4 DESTROY ENTIRE BUILDING / HOUSE (PRESERVING NPCs & CONTAINERS)
        // =========================================================================
        public bool DestroyEntireBuildingAt(string biome, int tx, int ty, bool confirmedSpecialRemoval,
            WorldManager world, ModularBuildingSystem modular, MasonryAndPlacementSystem placed, NPCSystem npcs, InventorySystem inv,
            out bool requiresSpecialConfirmation, out string specialBuildingName, out string msg)
        {
            requiresSpecialConfirmation = false;
            specialBuildingName = "";
            msg = "";
            if (!IsActive || modular == null) { msg = "Demolição administrativa indisponível fora do Save Admin."; return false; }

            List<ModularPiece> atTile = modular.GetPiecesAt(biome, tx, ty);
            if (atTile == null || atTile.Count == 0)
            {
                msg = "Nenhuma construção modular neste local para demolir.";
                return false;
            }

            string groupId = "";
            for (int i = atTile.Count - 1; i >= 0; i--)
            {
                if (!string.IsNullOrEmpty(atTile[i].HouseGroupId))
                {
                    groupId = atTile[i].HouseGroupId;
                    break;
                }
            }
            if (string.IsNullOrEmpty(groupId))
            {
                msg = "Esta peça não pertence a uma casa agrupada. Use [F7] para retirar peças individuais.";
                return false;
            }

            if (IsSpecialCivicBuilding(groupId) && !confirmedSpecialRemoval)
            {
                requiresSpecialConfirmation = true;
                specialBuildingName = groupId;
                msg = "Confirmação necessária para demolir estabelecimento especial: " + groupId;
                return false;
            }

            // 1. Collect all pieces belonging to this building & compute bounding box
            List<ModularPiece> housePieces = new List<ModularPiece>();
            int minX = int.MaxValue, maxX = int.MinValue, minY = int.MaxValue, maxY = int.MinValue;
            for (int i = 0; i < modular.Pieces.Count; i++)
            {
                ModularPiece p = modular.Pieces[i];
                if (string.Equals(p.Biome, biome, StringComparison.OrdinalIgnoreCase) &&
                    string.Equals(p.HouseGroupId, groupId, StringComparison.OrdinalIgnoreCase))
                {
                    housePieces.Add(p);
                    if (p.TileX < minX) minX = p.TileX;
                    if (p.TileX > maxX) maxX = p.TileX;
                    if (p.TileY < minY) minY = p.TileY;
                    if (p.TileY > maxY) maxY = p.TileY;
                }
            }
            if (housePieces.Count == 0) { msg = "Nenhuma peça encontrada para " + groupId; return false; }

            // 2. Recover ALL interior furniture, machines & container contents inside the footprint!
            int recoveredFurniture = 0;
            int recoveredContainerItems = 0;
            if (placed != null)
            {
                for (int i = placed.PlacedObjects.Count - 1; i >= 0; i--)
                {
                    PlacedObject po = placed.PlacedObjects[i];
                    if (string.Equals(po.Biome, biome, StringComparison.OrdinalIgnoreCase) &&
                        po.TileX >= minX && po.TileX <= maxX && po.TileY >= minY && po.TileY <= maxY)
                    {
                        if (po.IsContainer && po.ContainerSlots != null)
                        {
                            for (int s = 0; s < po.ContainerSlots.Count; s++)
                            {
                                if (!po.ContainerSlots[s].IsEmpty())
                                {
                                    GiveToAdminInventoryOrVault(po.ContainerSlots[s].ItemId, po.ContainerSlots[s].Quantity, inv);
                                    recoveredContainerItems += po.ContainerSlots[s].Quantity;
                                    po.ContainerSlots[s].Clear();
                                }
                            }
                        }
                        GiveToAdminInventoryOrVault(!string.IsNullOrEmpty(po.ItemId) ? po.ItemId : "admin_prop_Generic", 1, inv);
                        placed.PlacedObjects.RemoveAt(i);
                        recoveredFurniture++;
                    }
                }
            }

            // 3. Remove all modular pieces of the building & send recovered materials to Inventory/AdminVault!
            for (int i = 0; i < housePieces.Count; i++)
            {
                modular.Pieces.Remove(housePieces[i]);
                GiveToAdminInventoryOrVault(housePieces[i].ItemId, 1, inv);
            }

            // 4. Preserve & safely relocate any NPCs linked to or inside this house (NEVER delete NPCs or friendship data!)
            int relocatedNpcs = 0;
            if (npcs != null)
            {
                for (int i = 0; i < npcs.Villagers.Count; i++)
                {
                    NPCData v = npcs.Villagers[i];
                    bool homeInside = string.Equals(v.HomeBiome, biome, StringComparison.OrdinalIgnoreCase) &&
                        ((v.HomeDoorX >= minX - 2 && v.HomeDoorX <= maxX + 2 && v.HomeDoorY >= minY - 2 && v.HomeDoorY <= maxY + 2) ||
                         (v.BedX >= minX && v.BedX <= maxX && v.BedY >= minY && v.BedY <= maxY));
                    bool currentlyInside = string.Equals(v.Biome, biome, StringComparison.OrdinalIgnoreCase) &&
                        v.X >= minX - 1 && v.X <= maxX + 1 && v.Y >= minY - 1 && v.Y <= maxY + 1;

                    if (homeInside || currentlyInside)
                    {
                        if (!PreservedNpcResidences.Exists(r => string.Equals(r.NpcId, v.Id, StringComparison.OrdinalIgnoreCase)))
                        {
                            PreservedNpcResidences.Add(new PreservedNpcResidence
                            {
                                NpcId = v.Id,
                                NpcName = v.Name,
                                OriginalHouseGroupId = groupId,
                                OriginalDoorX = v.HomeDoorX,
                                OriginalDoorY = v.HomeDoorY,
                                OriginalBedX = v.BedX,
                                OriginalBedY = v.BedY
                            });
                        }
                        // Safely relocate NPC to Central Plaza open walkway while keeping all friendship/dialogue/data intact!
                        if (string.Equals(v.Biome, "Vila", StringComparison.OrdinalIgnoreCase))
                        {
                            v.X = 54f + (relocatedNpcs % 3);
                            v.Y = 43f;
                        }
                        relocatedNpcs++;
                    }
                }
            }

            msg = string.Format("[ADMIN] '{0}' demolida! {1} peças + {2} móveis ({3} itens de baú) salvos. {4} NPC(s) preservados!",
                groupId, housePieces.Count, recoveredFurniture, recoveredContainerItems, relocatedNpcs);
            return true;
        }

        // =========================================================================
        // 4.5 PLACE REMOVED WORLD OBJECTS BACK WITH VALIDATION & PREVIEW
        // =========================================================================
        public bool ValidateAdminItemPlacement(string itemId, string biome, int tx, int ty, WorldManager world, ResourceSystem res, ModularBuildingSystem modular, MasonryAndPlacementSystem placed, NPCSystem npcs, out string reason)
        {
            reason = "Posição válida";
            if (!IsActive) { reason = "Exclusivo do Save de Administração"; return false; }
            if (world == null) { reason = "Mundo inválido"; return false; }

            TreeSpecies sp;
            if (TryParseAdminTreeItem(itemId, out sp))
                return ValidateTreePlacement(biome, tx, ty, world, modular, placed, npcs, out reason);

            int maxW = world.GetBiomeWidth(biome);
            int maxH = world.GetBiomeHeight(biome);
            if (tx < 1 || ty < 1 || tx >= maxW - 1 || ty >= maxH - 1) { reason = "Fora dos limites do mapa"; return false; }
            if (world.IsWaterTile(biome, tx, ty) || world.IsTileBlocked(biome, tx, ty)) { reason = "Bloqueado por água ou obstáculo"; return false; }
            if (res != null && res.GetNodeAt(biome, tx, ty) != null) { reason = "Já existe um recurso neste tile"; return false; }
            if (placed != null && placed.GetAt(biome, tx, ty) != null) { reason = "Já existe um objeto neste tile"; return false; }
            return true;
        }

        public bool PlaceAdminItemAt(string itemId, string biome, int tx, int ty, WorldManager world, ResourceSystem res, ModularBuildingSystem modular, MasonryAndPlacementSystem placed, NPCSystem npcs, InventorySystem inv, out string msg)
        {
            msg = "";
            if (!IsActive) { msg = "Exclusivo do Save de Administração."; return false; }

            TreeSpecies sp;
            if (TryParseAdminTreeItem(itemId, out sp))
            {
                if (!PlaceOrReplaceTree(biome, tx, ty, sp, world, res, modular, placed, npcs, out msg))
                    return false;
                if (inv != null) inv.RemoveItem(itemId, 1);
                return true;
            }

            if (!ValidateAdminItemPlacement(itemId, biome, tx, ty, world, res, modular, placed, npcs, out msg))
                return false;

            if (string.Equals(itemId, "admin_rock_comum", StringComparison.OrdinalIgnoreCase) && res != null)
            {
                res.Nodes.Add(new ResourceNode
                {
                    Biome = biome, X = tx, Y = ty, NodeType = ResourceNodeType.Rock,
                    HP = 3, MaxHP = 3, DropItemId = "pedra", DropCount = 3
                });
                res.RebuildGridIndex();
                if (inv != null) inv.RemoveItem(itemId, 1);
                msg = string.Format("[ADMIN] Rocha recolocada em ({0},{1})!", tx, ty);
                return true;
            }

            if (string.Equals(itemId, "admin_prop_Lamp", StringComparison.OrdinalIgnoreCase) && world != null)
            {
                List<StreetLamp> lamps;
                if (!world.Lamps.TryGetValue(biome, out lamps)) { lamps = new List<StreetLamp>(); world.Lamps[biome] = lamps; }
                lamps.Add(new StreetLamp { TileX = tx, TileY = ty });
                if (inv != null) inv.RemoveItem(itemId, 1);
                msg = string.Format("[ADMIN] Poste recolocado em ({0},{1})!", tx, ty);
                return true;
            }

            WorldPropType pt;
            if (TryParseAdminPropItem(itemId, out pt) && world != null)
            {
                List<WorldProp> props;
                if (!world.Props.TryGetValue(biome, out props)) { props = new List<WorldProp>(); world.Props[biome] = props; }
                bool blocks = (pt == WorldPropType.Bench || pt == WorldPropType.Barrel || pt == WorldPropType.Crate || pt == WorldPropType.FenceH || pt == WorldPropType.FenceV || pt == WorldPropType.FallenLog);
                props.Add(new WorldProp { TileX = tx, TileY = ty, PropType = pt, BlocksMovement = blocks });
                if (inv != null) inv.RemoveItem(itemId, 1);
                msg = string.Format("[ADMIN] Objeto '{0}' recolocado em ({1},{2})!", pt, tx, ty);
                return true;
            }

            msg = "Item não é um objeto de cenário administrativo.";
            return false;
        }
    }
}
