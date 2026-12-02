using System;
using System.Collections.Generic;
using VilaYacanto.Inventory;
using VilaYacanto.Time;

namespace VilaYacanto.Crafting
{
    public enum ProductionStationType
    {
        None = 0,
        CraftingBench = 1,
        ClayPit = 2,        // Área de Preparação do Barro (argila + água -> barro)
        BrickMold = 3,      // Molde de Tijolos (barro -> tijolo_cru secando ao sol)
        BrickKiln = 4,      // Forno de Queima (tijolo_cru + madeira -> tijolo_queimado)
        CarpentryBench = 5,     // Bancada de Carpintaria (madeira -> tábuas / vigas)
        Campfire = 6,           // Fogueira de Acampamento (iluminação + assar carne)
        FishingShopCounter = 7, // Balcão da Loja de Pesca da Praia (comprar/vender pesca)
        GeneralShopCounter = 8, // Balcão do Armazém Modular (sementes & venda)
        TownHallCounter = 9,    // Balcão Administrativo da Prefeitura Modular
        ForgeCounter = 10       // Bancada / Bigorna da Forja Modular do Ferreiro
    }

    [Serializable]
    public class PlacedObject
    {
        public string Id { get; set; }
        public string ItemId { get; set; }
        public string Name { get; set; }
        public string SpriteKey { get; set; }
        public string Biome { get; set; }
        public int TileX { get; set; }
        public int TileY { get; set; }
        public int Rotation { get; set; } // 0, 1, 2, 3
        public bool BlocksMovement { get; set; }
        public bool IsContainer { get; set; }
        public List<InventorySlot> ContainerSlots { get; set; }
        public ProductionStationType StationType { get; set; }

        // Timed masonry production state (BrickMold drying / BrickKiln firing)
        public bool IsProcessing { get; set; }
        public bool IsOutputReady { get; set; }
        public string ProcessingOutputItemId { get; set; }
        public int ProcessingOutputQty { get; set; }
        public float HoursRemaining { get; set; }

        // Interactive Campfire cooking & charcoal production state (persisted in Save/Load)
        public bool IsLit { get; set; }
        public bool IsPermanentWorldCampfire { get; set; }
        public float RemainingBurnHours { get; set; } // Fogueiras construídas pelo jogador duram 1 dia (24h de jogo)
        public int CharcoalWoodQueued { get; set; }
        public float CharcoalProgressSeconds { get; set; }
        public int CharcoalReadyCount { get; set; }
        public string TorchMountType { get; set; } // "ground", "tree", "wall"
        public string CookingInputItemId { get; set; }
        public float CookingProgressSeconds { get; set; }
        public float CookingDurationSeconds { get; set; }
        public bool IsCookedReady { get; set; }

        // Artisan Barrel 5-day Fermentation state (persisted in Save/Load)
        public string FermentRecipeId { get; set; }
        public string FermentOutputItemId { get; set; }
        public int FermentStartTotalDay { get; set; }
        public int FermentDurationDays { get; set; }
        public bool FermentReady { get; set; }

        // Snare Trap capture state (persisted in Save/Load)
        public string TrapCapturedAnimalId { get; set; }
        public string TrapCapturedSpecies { get; set; }
        public string TrapCapturedName { get; set; }
        public float TrapArmedSeconds { get; set; }

        public PlacedObject()
        {
            ContainerSlots = new List<InventorySlot>();
            IsLit = true;
            RemainingBurnHours = 24.0f;
            CookingDurationSeconds = 5.0f;
        }

        public void EnsureContainerSlots()
        {
            if (ContainerSlots == null) ContainerSlots = new List<InventorySlot>();
            while (ContainerSlots.Count < 12)
                ContainerSlots.Add(new InventorySlot());
        }
    }

    public class MasonryAndPlacementSystem
    {
        public List<PlacedObject> PlacedObjects { get; set; }

        public MasonryAndPlacementSystem()
        {
            PlacedObjects = new List<PlacedObject>();
        }

        public PlacedObject GetAt(string biome, int tx, int ty)
        {
            for (int i = 0; i < PlacedObjects.Count; i++)
            {
                PlacedObject p = PlacedObjects[i];
                if (string.Equals(p.Biome, biome, StringComparison.OrdinalIgnoreCase) && p.TileX == tx && p.TileY == ty)
                    return p;
            }
            return null;
        }

        public PlacedObject GetNear(string biome, int tx, int ty)
        {
            PlacedObject exact = GetAt(biome, tx, ty);
            if (exact != null) return exact;
            for (int i = 0; i < PlacedObjects.Count; i++)
            {
                PlacedObject p = PlacedObjects[i];
                if (string.Equals(p.Biome, biome, StringComparison.OrdinalIgnoreCase) &&
                    Math.Abs(p.TileX - tx) <= 1 && Math.Abs(p.TileY - ty) <= 1)
                    return p;
            }
            return null;
        }

        public bool IsTileBlockedByPlaced(string biome, int tx, int ty)
        {
            PlacedObject p = GetAt(biome, tx, ty);
            return p != null && p.BlocksMovement;
        }

        public static bool IsPlaceableItem(string itemId)
        {
            if (string.IsNullOrEmpty(itemId)) return false;
            if (string.Equals(itemId, "item_cantil_couro", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(itemId, "item_flecha", StringComparison.OrdinalIgnoreCase))
                return false;
            return itemId.StartsWith("item_", StringComparison.OrdinalIgnoreCase) ||
                   itemId.StartsWith("station_", StringComparison.OrdinalIgnoreCase);
        }

        public PlacedObject PlaceItem(string itemId, InventorySystem inv, string biome, int tx, int ty, int rotation)
        {
            ItemDefinition def = inv.GetItemDef(itemId);
            if (def == null || !IsPlaceableItem(itemId)) return null;
            if (GetAt(biome, tx, ty) != null) return null;
            if (!inv.RemoveItem(itemId, 1)) return null;

            bool isContainer = itemId == "item_barril" || itemId == "item_bau" || itemId == "item_caixa" ||
                               itemId == "item_cesto" || itemId == "item_deposito" || itemId == "item_prateleira" ||
                               itemId == "item_bau_madeira" || itemId == "item_armario_madeira";
            bool blocks = itemId != "item_portao" && itemId != "item_ponte_pequena" && itemId != "item_tapete_artesanal" && itemId != "item_armadilha_laco";

            ProductionStationType st = ProductionStationType.None;
            if (itemId == "item_bancada_crafting" || itemId == "item_bancada_trabalho" || itemId == "item_bancada_artesanato")
                st = ProductionStationType.CraftingBench;
            else if (itemId == "station_barro") st = ProductionStationType.ClayPit;
            else if (itemId == "station_molde") st = ProductionStationType.BrickMold;
            else if (itemId == "station_forno") st = ProductionStationType.BrickKiln;
            else if (itemId == "station_carpintaria") st = ProductionStationType.CarpentryBench;
            else if (itemId == "item_fogueira") st = ProductionStationType.Campfire;

            PlacedObject obj = new PlacedObject
            {
                Id = "obj_" + Guid.NewGuid().ToString("N").Substring(0, 8),
                ItemId = itemId,
                Name = def.Name,
                SpriteKey = def.SpriteKey,
                Biome = biome,
                TileX = tx,
                TileY = ty,
                Rotation = rotation % 4,
                BlocksMovement = blocks,
                IsContainer = isContainer,
                StationType = st,
                IsLit = (st == ProductionStationType.Campfire || itemId == "item_tocha"),
                CookingDurationSeconds = 5.0f
            };
            if (isContainer) obj.EnsureContainerSlots();
            PlacedObjects.Add(obj);
            return obj;
        }

        public static bool IsValidCampfireMeat(string itemId)
        {
            if (string.IsNullOrEmpty(itemId)) return false;
            return string.Equals(itemId, "carne", StringComparison.OrdinalIgnoreCase) ||
                   string.Equals(itemId, "carne_crua", StringComparison.OrdinalIgnoreCase);
        }

        public bool TryInsertCampfireMeat(PlacedObject campfire, InventorySystem inv, string itemId, out string msg)
        {
            msg = "";
            if (campfire == null || campfire.StationType != ProductionStationType.Campfire)
            {
                msg = "Fogueira inválida.";
                return false;
            }
            if (!campfire.IsLit)
            {
                msg = "A fogueira está apagada! Reacenda antes de cozinhar.";
                return false;
            }
            if (!IsValidCampfireMeat(itemId))
            {
                msg = "Apenas carne crua válida pode ser assada na fogueira!";
                return false;
            }
            if (!string.IsNullOrEmpty(campfire.CookingInputItemId) || campfire.IsCookedReady)
            {
                msg = campfire.IsCookedReady
                    ? "Retire a Carne Assada pronta antes de colocar outra!"
                    : "Já há uma carne assando nesta fogueira!";
                return false;
            }
            if (inv == null || !inv.RemoveItem(itemId, 1))
            {
                msg = "Você não possui Carne de Caça crua na mochila!";
                return false;
            }
            campfire.CookingInputItemId = itemId;
            campfire.CookingProgressSeconds = 0f;
            if (campfire.CookingDurationSeconds <= 0.5f) campfire.CookingDurationSeconds = 5.0f;
            campfire.IsCookedReady = false;
            msg = "Carne colocada na brasa! Aguarde assar até ficar dourada.";
            return true;
        }

        public bool TryTakeCampfireOutput(PlacedObject campfire, InventorySystem inv, out string msg)
        {
            msg = "";
            if (campfire == null || campfire.StationType != ProductionStationType.Campfire)
            {
                msg = "Fogueira inválida.";
                return false;
            }
            if (!campfire.IsCookedReady)
            {
                if (!string.IsNullOrEmpty(campfire.CookingInputItemId))
                {
                    int pct = (int)Math.Min(99, Math.Round((campfire.CookingProgressSeconds / Math.Max(0.5f, campfire.CookingDurationSeconds)) * 100f));
                    msg = string.Format("A carne ainda está assando ({0}%)! Aguarde concluir ou cancele.", pct);
                }
                else
                {
                    msg = "Não há carne pronta para retirar na fogueira.";
                }
                return false;
            }
            if (inv == null || !inv.AddItem("carne_assada", 1))
            {
                msg = "Mochila cheia (20/20)! Libere espaço para retirar a Carne Assada.";
                return false;
            }
            campfire.IsCookedReady = false;
            campfire.CookingInputItemId = null;
            campfire.CookingProgressSeconds = 0f;
            msg = "Coletado: +1 Carne Assada na Brasa!";
            return true;
        }

        public bool CancelCampfireCooking(PlacedObject campfire, InventorySystem inv, out string msg)
        {
            msg = "";
            if (campfire == null || campfire.StationType != ProductionStationType.Campfire)
                return false;
            if (campfire.IsCookedReady)
                return TryTakeCampfireOutput(campfire, inv, out msg);
            if (string.IsNullOrEmpty(campfire.CookingInputItemId))
            {
                msg = "Nenhuma carne na fogueira.";
                return false;
            }
            string rawId = campfire.CookingInputItemId;
            if (inv != null && !inv.AddItem(rawId, 1))
            {
                msg = "Mochila cheia! Não foi possível devolver a carne crua.";
                return false;
            }
            campfire.CookingInputItemId = null;
            campfire.CookingProgressSeconds = 0f;
            campfire.IsCookedReady = false;
            msg = "Cozimento cancelado — carne crua devolvida à mochila.";
            return true;
        }

        public bool TryLightWithFlint(PlacedObject obj, InventorySystem inv, out string msg)
        {
            msg = "";
            if (obj == null) return false;
            if (obj.IsLit)
            {
                msg = obj.StationType == ProductionStationType.Campfire ? "A fogueira já está acesa." : "A tocha já está acesa.";
                return false;
            }
            if (inv == null || inv.GetItemCount("silex") <= 0)
            {
                msg = "Você precisa de 1 Sílex na mochila para acender o fogo!";
                return false;
            }
            inv.RemoveItem("silex", 1);
            obj.IsLit = true;
            if (obj.StationType == ProductionStationType.Campfire && !obj.IsPermanentWorldCampfire && obj.RemainingBurnHours <= 0.1f)
                obj.RemainingBurnHours = 24.0f;
            msg = obj.StationType == ProductionStationType.Campfire
                ? "Fogueira acesa com Sílex! (Duração: 1 dia de jogo)"
                : "Tocha acesa com Sílex!";
            return true;
        }

        public void ExtinguishManually(PlacedObject obj, out string msg)
        {
            msg = "";
            if (obj == null) return;
            obj.IsLit = false;
            msg = obj.StationType == ProductionStationType.Campfire
                ? "Fogueira apagada manualmente. A madeira restante foi preservada."
                : "Tocha apagada.";
        }

        public bool TryAddWoodForCharcoal(PlacedObject campfire, InventorySystem inv, out string msg)
        {
            msg = "";
            if (campfire == null || campfire.StationType != ProductionStationType.Campfire) return false;
            if (inv == null || !inv.RemoveItem("madeira", 1))
            {
                msg = "Você precisa de Madeira na mochila para produzir carvão vegetal!";
                return false;
            }
            campfire.CharcoalWoodQueued++;
            if (!campfire.IsPermanentWorldCampfire && campfire.RemainingBurnHours <= 0.1f)
                campfire.RemainingBurnHours = 24.0f;
            msg = campfire.IsLit
                ? string.Format("Madeira adicionada! Queimando para produzir Carvão Vegetal ({0} na fila).", campfire.CharcoalWoodQueued)
                : string.Format("Madeira abastecida ({0} na fila). Use Sílex para acender a fogueira!", campfire.CharcoalWoodQueued);
            return true;
        }

        public bool TryCollectCharcoal(PlacedObject campfire, InventorySystem inv, out string msg)
        {
            msg = "";
            if (campfire == null || campfire.StationType != ProductionStationType.Campfire) return false;
            if (campfire.CharcoalReadyCount <= 0)
            {
                msg = "Ainda não há Carvão Vegetal pronto para recolher.";
                return false;
            }
            if (inv == null || !inv.CanFitItem("carvao_vegetal", campfire.CharcoalReadyCount))
            {
                msg = "Mochila cheia! Libere espaço antes de recolher o Carvão Vegetal.";
                return false;
            }
            int qty = campfire.CharcoalReadyCount;
            inv.AddItem("carvao_vegetal", qty);
            campfire.CharcoalReadyCount = 0;
            msg = string.Format("+{0} Carvão Vegetal recolhido da fogueira!", qty);
            return true;
        }

        public bool ValidateTorchPlacement(string biome, int tx, int ty, VilaYacanto.World.WorldManager world, VilaYacanto.Resources.ResourceSystem resources, ModularBuildingSystem modular, out string mountType, out string errMsg)
        {
            mountType = "ground";
            errMsg = "";
            if (world == null) return false;
            if (tx < 0 || ty < 0 || tx >= world.GetBiomeWidth(biome) || ty >= world.GetBiomeHeight(biome))
            {
                errMsg = "Posição fora dos limites do mapa.";
                return false;
            }
            if (world.IsWaterTile(biome, tx, ty) || world.IsOnBridge(biome, tx, ty))
            {
                errMsg = "Não é possível posicionar uma tocha sobre água ou ponte!";
                return false;
            }
            if (GetAt(biome, tx, ty) != null)
            {
                errMsg = "Já existe um objeto nesta posição.";
                return false;
            }
            if (resources != null)
            {
                VilaYacanto.Resources.ResourceNode node = resources.GetNodeAt(biome, tx, ty);
                if (node != null)
                {
                    if (node.NodeType == VilaYacanto.Resources.ResourceNodeType.Tree)
                    {
                        mountType = "tree"; // Apoiada no tronco da árvore!
                        return true;
                    }
                    errMsg = "Não é possível posicionar a tocha atravessando pedras ou arbustos.";
                    return false;
                }
            }
            if (world.IsTileBlocked(biome, tx, ty) || (modular != null && modular.IsTileBlocked(biome, tx, ty)))
            {
                errMsg = "Posição bloqueada! Apoie a tocha em um tronco de árvore, parede ou no chão livre.";
                return false;
            }
            // Verifica se está encostada em parede/construção
            bool nearWall = (modular != null && (modular.IsTileBlocked(biome, tx, ty - 1) || modular.IsTileBlocked(biome, tx - 1, ty) || modular.IsTileBlocked(biome, tx + 1, ty)))
                         || world.IsTileBlocked(biome, tx, ty - 1);
            mountType = nearWall ? "wall" : "ground";
            return true;
        }

        public void ToggleCampfireLit(PlacedObject campfire, out string msg)
        {
            msg = "";
            if (campfire == null || campfire.StationType != ProductionStationType.Campfire) return;
            campfire.IsLit = !campfire.IsLit;
            msg = campfire.IsLit
                ? "Fogueira acesa! O calor e a luz retornaram."
                : "Fogueira apagada. O cozimento foi pausado.";
        }

        public void UpdateCampfires(float dtSeconds, float deltaGameHours = 0f)
        {
            if (dtSeconds <= 0f && deltaGameHours <= 0f) return;
            for (int i = 0; i < PlacedObjects.Count; i++)
            {
                PlacedObject p = PlacedObjects[i];
                if (p.StationType != ProductionStationType.Campfire) continue;
                if (!p.IsLit) continue;

                // 1. Cozimento de carne
                if (!p.IsCookedReady && !string.IsNullOrEmpty(p.CookingInputItemId) && dtSeconds > 0f)
                {
                    if (p.CookingDurationSeconds <= 0.5f) p.CookingDurationSeconds = 5.0f;
                    p.CookingProgressSeconds += dtSeconds;
                    if (p.CookingProgressSeconds >= p.CookingDurationSeconds)
                    {
                        p.CookingProgressSeconds = p.CookingDurationSeconds;
                        p.IsCookedReady = true;
                    }
                }

                // 2. Queima de madeira -> Carvão Vegetal (6 segundos por unidade)
                if (p.CharcoalWoodQueued > 0 && dtSeconds > 0f)
                {
                    p.CharcoalProgressSeconds += dtSeconds;
                    if (p.CharcoalProgressSeconds >= 6.0f)
                    {
                        p.CharcoalProgressSeconds = 0f;
                        p.CharcoalWoodQueued--;
                        p.CharcoalReadyCount++;
                    }
                }

                // 3. Duração de 1 dia de jogo (24h) para fogueiras construídas pelo jogador!
                if (!p.IsPermanentWorldCampfire && deltaGameHours > 0f)
                {
                    p.RemainingBurnHours -= deltaGameHours;
                    if (p.RemainingBurnHours <= 0f)
                    {
                        p.RemainingBurnHours = 0f;
                        p.IsLit = false;
                        p.CharcoalReadyCount += 1; // Deixa carvão vegetal como resultado da queima do dia!
                    }
                }
            }
        }

        /// <summary>
        /// Advances drying bricks in BrickMold & firing bricks in BrickKiln synced with in-game clock!
        /// </summary>
        public void UpdateProductionTimers(float deltaGameHours, WeatherType weather)
        {
            if (deltaGameHours <= 0f) return;
            for (int i = 0; i < PlacedObjects.Count; i++)
            {
                PlacedObject p = PlacedObjects[i];
                if (!p.IsProcessing || p.IsOutputReady) continue;

                float speed = 1.0f;
                // Rain slows sun-drying bricks slightly (Amazonian tropical climate!)
                if (p.StationType == ProductionStationType.BrickMold && weather == WeatherType.Chuvoso)
                    speed = 0.45f;

                p.HoursRemaining -= deltaGameHours * speed;
                if (p.HoursRemaining <= 0f)
                {
                    p.HoursRemaining = 0f;
                    p.IsProcessing = false;
                    p.IsOutputReady = true;
                }
            }
        }

        public void AdvanceOvernightProduction()
        {
            UpdateProductionTimers(8.0f, WeatherType.Ensolarado);
        }

        public bool InteractWithStation(PlacedObject station, InventorySystem inv, out string feedback, out bool openCraftingUi)
        {
            feedback = "";
            openCraftingUi = false;
            if (station == null) return false;

            if (station.StationType == ProductionStationType.CraftingBench ||
                station.StationType == ProductionStationType.CarpentryBench)
            {
                openCraftingUi = true;
                feedback = "Abrindo " + station.Name + "...";
                return true;
            }

            // Collect ready output first!
            if (station.IsOutputReady && !string.IsNullOrEmpty(station.ProcessingOutputItemId))
            {
                inv.AddItem(station.ProcessingOutputItemId, Math.Max(1, station.ProcessingOutputQty));
                ItemDefinition outDef = inv.GetItemDef(station.ProcessingOutputItemId);
                feedback = string.Format("Coletado: +{0} {1}!", station.ProcessingOutputQty, outDef != null ? outDef.Name : station.ProcessingOutputItemId);
                station.IsOutputReady = false;
                station.ProcessingOutputItemId = null;
                station.ProcessingOutputQty = 0;
                return true;
            }

            if (station.IsProcessing)
            {
                feedback = string.Format("{0}: em produção ({1:0.0}h restantes no relógio).", station.Name, station.HoursRemaining);
                return true;
            }

            if (station.StationType == ProductionStationType.ClayPit)
            {
                if (inv.GetItemCount("argila") >= 2 && inv.WateringCanWater >= 2)
                {
                    inv.RemoveItem("argila", 2);
                    inv.WateringCanWater -= 2;
                    inv.AddItem("barro", 3);
                    feedback = "Área de Barro: 2 Argilas + Água -> +3 Barro Preparado!";
                    return true;
                }
                feedback = "Área de Barro precisa de 2x Argila e água no Regador!";
                return true;
            }

            if (station.StationType == ProductionStationType.BrickMold)
            {
                if (inv.GetItemCount("barro") >= 2)
                {
                    inv.RemoveItem("barro", 2);
                    station.IsProcessing = true;
                    station.IsOutputReady = false;
                    station.ProcessingOutputItemId = "tijolo_cru";
                    station.ProcessingOutputQty = 4;
                    station.HoursRemaining = 3.0f; // 3 in-game hours drying in the sun!
                    feedback = "Molde de Tijolos: 4 Tijolos Crus secando ao sol (3h)!";
                    return true;
                }
                feedback = "Molde de Tijolos precisa de 2x Barro Preparado!";
                return true;
            }

            if (station.StationType == ProductionStationType.BrickKiln)
            {
                if (inv.GetItemCount("tijolo_cru") >= 4 && inv.GetItemCount("madeira") >= 2)
                {
                    inv.RemoveItem("tijolo_cru", 4);
                    inv.RemoveItem("madeira", 2);
                    station.IsProcessing = true;
                    station.IsOutputReady = false;
                    station.ProcessingOutputItemId = "tijolo_queimado";
                    station.ProcessingOutputQty = 4;
                    station.HoursRemaining = 4.0f; // 4 in-game hours burning in kiln!
                    feedback = "Forno de Queima aceso! 4 Tijolos Queimados ficarão prontos em 4h!";
                    return true;
                }
                feedback = "Forno de Queima precisa de 4x Tijolo Cru + 2x Madeira (combustível)!";
                return true;
            }

            return false;
        }

        public bool DepositToContainer(PlacedObject container, InventorySystem inv, int playerSlotIdx, int qty = 1)
        {
            if (container == null || !container.IsContainer || playerSlotIdx < 0 || playerSlotIdx >= InventorySystem.TotalSlots)
                return false;
            InventorySlot src = inv.Slots[playerSlotIdx];
            if (src.IsEmpty()) return false;
            ItemDefinition def = inv.GetItemDef(src.ItemId);
            if (def == null) return false;

            int move = Math.Min(qty, src.Quantity);
            container.EnsureContainerSlots();

            // Stack first (respecting MaxStack; tools are non-stackable and go into an empty slot!)
            if (def.Stackable)
            {
                int maxStack = Math.Max(1, def.MaxStack);
                for (int i = 0; i < container.ContainerSlots.Count; i++)
                {
                    InventorySlot cs = container.ContainerSlots[i];
                    if (!cs.IsEmpty() && string.Equals(cs.ItemId, src.ItemId, StringComparison.OrdinalIgnoreCase) && cs.Quantity < maxStack)
                    {
                        int add = Math.Min(move, maxStack - cs.Quantity);
                        cs.Quantity += add;
                        src.Quantity -= add;
                        if (src.Quantity <= 0) src.Clear();
                        return true;
                    }
                }
            }
            // Empty slot
            for (int i = 0; i < container.ContainerSlots.Count; i++)
            {
                InventorySlot cs = container.ContainerSlots[i];
                if (cs.IsEmpty())
                {
                    cs.ItemId = src.ItemId;
                    cs.Quantity = move;
                    cs.ToolLevel = src.ToolLevel;
                    src.Quantity -= move;
                    if (src.Quantity <= 0) src.Clear();
                    return true;
                }
            }
            return false;
        }

        public bool TransferInventorySlotToContainerSlot(PlacedObject container, InventorySystem inv, int invSlotIdx, int containerSlotIdx, out string msg)
        {
            msg = "";
            if (container == null || !container.IsContainer || inv == null) return false;
            if (invSlotIdx < 0 || invSlotIdx >= InventorySystem.TotalSlots) return false;
            container.EnsureContainerSlots();
            if (containerSlotIdx < 0 || containerSlotIdx >= container.ContainerSlots.Count) return false;

            InventorySlot src = inv.Slots[invSlotIdx];
            InventorySlot dst = container.ContainerSlots[containerSlotIdx];
            if (src.IsEmpty()) return false;

            ItemDefinition def = inv.GetItemDef(src.ItemId);
            if (def == null) return false;
            int maxStack = def.Stackable ? Math.Max(1, def.MaxStack) : 1;

            if (dst.IsEmpty())
            {
                dst.ItemId = src.ItemId; dst.Quantity = src.Quantity; dst.ToolLevel = src.ToolLevel;
                src.Clear();
                msg = def.Name + " guardado em " + container.Name + ".";
                return true;
            }
            if (def.Stackable && string.Equals(dst.ItemId, src.ItemId, StringComparison.OrdinalIgnoreCase) && dst.Quantity < maxStack)
            {
                int add = Math.Min(src.Quantity, maxStack - dst.Quantity);
                dst.Quantity += add;
                src.Quantity -= add;
                if (src.Quantity <= 0) src.Clear();
                msg = string.Format("Empilhado +{0}x {1} em {2}.", add, def.Name, container.Name);
                return true;
            }
            // Swap items
            string tid = dst.ItemId; int tq = dst.Quantity; int tl = dst.ToolLevel;
            dst.ItemId = src.ItemId; dst.Quantity = src.Quantity; dst.ToolLevel = src.ToolLevel;
            src.ItemId = tid; src.Quantity = tq; src.ToolLevel = tl;
            msg = "Itens trocados entre mochila e " + container.Name + ".";
            return true;
        }

        public bool TransferContainerSlotToInventorySlot(PlacedObject container, InventorySystem inv, int containerSlotIdx, int invSlotIdx, out string msg)
        {
            msg = "";
            if (container == null || !container.IsContainer || inv == null) return false;
            container.EnsureContainerSlots();
            if (containerSlotIdx < 0 || containerSlotIdx >= container.ContainerSlots.Count) return false;
            if (invSlotIdx < 0 || invSlotIdx >= InventorySystem.TotalSlots) return false;

            InventorySlot src = container.ContainerSlots[containerSlotIdx];
            InventorySlot dst = inv.Slots[invSlotIdx];
            if (src.IsEmpty()) return false;

            ItemDefinition def = inv.GetItemDef(src.ItemId);
            int maxStack = (def != null && def.Stackable) ? Math.Max(1, def.MaxStack) : 1;

            if (dst.IsEmpty())
            {
                dst.ItemId = src.ItemId; dst.Quantity = src.Quantity; dst.ToolLevel = src.ToolLevel;
                src.Clear();
                msg = (def != null ? def.Name : "Item") + " movido para a mochila.";
                return true;
            }
            if (def != null && def.Stackable && string.Equals(dst.ItemId, src.ItemId, StringComparison.OrdinalIgnoreCase) && dst.Quantity < maxStack)
            {
                int add = Math.Min(src.Quantity, maxStack - dst.Quantity);
                dst.Quantity += add;
                src.Quantity -= add;
                if (src.Quantity <= 0) src.Clear();
                msg = string.Format("Empilhado +{0}x {1} na mochila.", add, def.Name);
                return true;
            }
            // Swap
            string tid = dst.ItemId; int tq = dst.Quantity; int tl = dst.ToolLevel;
            dst.ItemId = src.ItemId; dst.Quantity = src.Quantity; dst.ToolLevel = src.ToolLevel;
            src.ItemId = tid; src.Quantity = tq; src.ToolLevel = tl;
            msg = "Itens trocados entre " + container.Name + " e mochila.";
            return true;
        }

        public bool MoveBetweenContainers(PlacedObject srcContainer, int srcSlotIdx, PlacedObject dstContainer, int dstSlotIdx, InventorySystem inv, out string msg)
        {
            msg = "";
            if (srcContainer == null || dstContainer == null || !srcContainer.IsContainer || !dstContainer.IsContainer) return false;
            srcContainer.EnsureContainerSlots();
            dstContainer.EnsureContainerSlots();
            if (srcSlotIdx < 0 || srcSlotIdx >= srcContainer.ContainerSlots.Count) return false;
            if (dstSlotIdx < 0 || dstSlotIdx >= dstContainer.ContainerSlots.Count) return false;
            if (srcContainer == dstContainer && srcSlotIdx == dstSlotIdx) return false;

            InventorySlot src = srcContainer.ContainerSlots[srcSlotIdx];
            InventorySlot dst = dstContainer.ContainerSlots[dstSlotIdx];
            if (src.IsEmpty()) return false;

            ItemDefinition def = inv != null ? inv.GetItemDef(src.ItemId) : null;
            int maxStack = (def != null && def.Stackable) ? Math.Max(1, def.MaxStack) : 1;

            if (dst.IsEmpty())
            {
                dst.ItemId = src.ItemId; dst.Quantity = src.Quantity; dst.ToolLevel = src.ToolLevel;
                src.Clear();
                msg = "Item movido entre containers.";
                return true;
            }
            if (def != null && def.Stackable && string.Equals(dst.ItemId, src.ItemId, StringComparison.OrdinalIgnoreCase) && dst.Quantity < maxStack)
            {
                int add = Math.Min(src.Quantity, maxStack - dst.Quantity);
                dst.Quantity += add;
                src.Quantity -= add;
                if (src.Quantity <= 0) src.Clear();
                msg = "Itens empilhados entre containers.";
                return true;
            }
            // Swap
            string tid = dst.ItemId; int tq = dst.Quantity; int tl = dst.ToolLevel;
            dst.ItemId = src.ItemId; dst.Quantity = src.Quantity; dst.ToolLevel = src.ToolLevel;
            src.ItemId = tid; src.Quantity = tq; src.ToolLevel = tl;
            msg = "Itens trocados entre containers.";
            return true;
        }

        public bool SplitContainerStack(PlacedObject container, int slotIdx, InventorySystem inv, out string msg)
        {
            msg = "";
            if (container == null || !container.IsContainer) return false;
            container.EnsureContainerSlots();
            if (slotIdx < 0 || slotIdx >= container.ContainerSlots.Count) return false;
            InventorySlot src = container.ContainerSlots[slotIdx];
            if (src.IsEmpty() || src.Quantity <= 1) return false;
            ItemDefinition def = inv != null ? inv.GetItemDef(src.ItemId) : null;
            if (def == null || !def.Stackable) return false;

            for (int i = 0; i < container.ContainerSlots.Count; i++)
            {
                if (container.ContainerSlots[i].IsEmpty())
                {
                    int half = src.Quantity / 2;
                    if (half <= 0) return false;
                    src.Quantity -= half;
                    container.ContainerSlots[i].ItemId = src.ItemId;
                    container.ContainerSlots[i].Quantity = half;
                    container.ContainerSlots[i].ToolLevel = src.ToolLevel;
                    msg = string.Format("Pilha dividida em {0}: {1}x e {2}x.", container.Name, src.Quantity, half);
                    return true;
                }
            }
            msg = "Sem espaço livre em " + container.Name + " para dividir a pilha.";
            return false;
        }

        public bool WithdrawFromContainer(PlacedObject container, InventorySystem inv, int containerSlotIdx, int qty = 1)
        {
            if (container == null || !container.IsContainer || container.ContainerSlots == null) return false;
            if (containerSlotIdx < 0 || containerSlotIdx >= container.ContainerSlots.Count) return false;
            InventorySlot cs = container.ContainerSlots[containerSlotIdx];
            if (cs.IsEmpty()) return false;

            int move = Math.Min(qty, cs.Quantity);
            if (inv.AddItem(cs.ItemId, move))
            {
                if (cs.ToolLevel > 0)
                {
                    for (int i = 0; i < InventorySystem.TotalSlots; i++)
                    {
                        if (!inv.Slots[i].IsEmpty() && string.Equals(inv.Slots[i].ItemId, cs.ItemId, StringComparison.OrdinalIgnoreCase) && inv.Slots[i].ToolLevel == 0)
                        {
                            inv.Slots[i].ToolLevel = cs.ToolLevel;
                            break;
                        }
                    }
                }
                cs.Quantity -= move;
                if (cs.Quantity <= 0) cs.Clear();
                return true;
            }
            return false;
        }
    }
}
