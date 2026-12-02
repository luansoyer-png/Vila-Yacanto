using System;
using System.Collections.Generic;
using VilaYacanto.Crafting;
using VilaYacanto.Inventory;
using VilaYacanto.Resources;
using VilaYacanto.Time;
using VilaYacanto.World;

namespace VilaYacanto.Economy
{
    public enum EndOfDayPhase
    {
        None = 0,
        FadingOut = 1,
        ShowingAccounting = 2,
        FadingIn = 3
    }

    [Serializable]
    public class ShippingSaleLine
    {
        public string ItemId { get; set; }
        public string ItemName { get; set; }
        public string SpriteKey { get; set; }
        public int Quantity { get; set; }
        public int UnitPrice { get; set; }
        public int TotalPrice { get; set; }
    }

    [Serializable]
    public class DailyAccountingReport
    {
        public string DayKey { get; set; }
        public string ClosedDateFormatted { get; set; }
        public int Day { get; set; }
        public int Season { get; set; }
        public int Year { get; set; }
        public List<ShippingSaleLine> Lines { get; set; }
        public int TotalItemsSold { get; set; }
        public int SubtotalGold { get; set; }
        public int BonusGold { get; set; }
        public string BonusDescription { get; set; }
        public int GrandTotalGold { get; set; }
        public bool IsSettled { get; set; }

        public DailyAccountingReport()
        {
            Lines = new List<ShippingSaleLine>();
            BonusDescription = "";
        }
    }

    [Serializable]
    public class WorldGroundItem
    {
        public string Id { get; set; }
        public string Biome { get; set; }
        public float X { get; set; }
        public float Y { get; set; }
        public string ItemId { get; set; }
        public int Quantity { get; set; }
        public int ToolLevel { get; set; }
    }

    public class ShippingBinSystem
    {
        public const int BinSlotCount = 10;

        public InventorySlot[] Slots { get; set; }
        public List<DailyAccountingReport> SalesHistory { get; set; }
        public string LastProcessedDayKey { get; set; }
        public DailyAccountingReport ActiveReport { get; set; }
        public EndOfDayPhase ClosingPhase { get; set; }
        public float FadeAlpha { get; set; }

        public ShippingBinSystem()
        {
            Slots = new InventorySlot[BinSlotCount];
            for (int i = 0; i < BinSlotCount; i++)
                Slots[i] = new InventorySlot();
            SalesHistory = new List<DailyAccountingReport>();
            LastProcessedDayKey = "";
            ClosingPhase = EndOfDayPhase.None;
            FadeAlpha = 0f;
        }

        public void EnsureSlots()
        {
            if (Slots == null || Slots.Length != BinSlotCount)
            {
                InventorySlot[] fixedArr = new InventorySlot[BinSlotCount];
                for (int i = 0; i < BinSlotCount; i++)
                    fixedArr[i] = (Slots != null && i < Slots.Length && Slots[i] != null) ? Slots[i] : new InventorySlot();
                Slots = fixedArr;
            }
            for (int i = 0; i < BinSlotCount; i++)
                if (Slots[i] == null) Slots[i] = new InventorySlot();
            if (SalesHistory == null) SalesHistory = new List<DailyAccountingReport>();
        }

        public void ClearAll()
        {
            EnsureSlots();
            for (int i = 0; i < BinSlotCount; i++)
                Slots[i].Clear();
            SalesHistory.Clear();
            LastProcessedDayKey = "";
            ActiveReport = null;
            ClosingPhase = EndOfDayPhase.None;
            FadeAlpha = 0f;
        }

        public static bool IsSellableItem(InventorySystem inv, string itemId, out string rejectReason)
        {
            rejectReason = "";
            if (inv == null || string.IsNullOrEmpty(itemId))
            {
                rejectReason = "Item inválido para remessa.";
                return false;
            }
            ItemDefinition def = inv.GetItemDef(itemId);
            if (def == null)
            {
                rejectReason = "Item desconhecido não pode ser enviado.";
                return false;
            }
            if (def.Category == ItemCategory.Tool)
            {
                rejectReason = "Ferramentas não podem ser colocadas na caixa de venda! Guarde-as em baús ou barris.";
                return false;
            }
            if (def.SellPrice <= 0)
            {
                rejectReason = def.Name + " não possui valor comercial para venda.";
                return false;
            }
            return true;
        }

        public bool DepositFromInventorySlot(InventorySystem inv, int invSlotIdx, int targetBinSlot, out string msg)
        {
            msg = "";
            EnsureSlots();
            if (inv == null || invSlotIdx < 0 || invSlotIdx >= InventorySystem.TotalSlots) return false;
            InventorySlot src = inv.Slots[invSlotIdx];
            if (src.IsEmpty()) return false;

            string reason;
            if (!IsSellableItem(inv, src.ItemId, out reason))
            {
                msg = reason;
                return false;
            }
            ItemDefinition def = inv.GetItemDef(src.ItemId);
            int maxStack = def.Stackable ? Math.Max(1, def.MaxStack) : 1;

            // Specific target slot requested (drag-and-drop)
            if (targetBinSlot >= 0 && targetBinSlot < BinSlotCount)
            {
                InventorySlot dst = Slots[targetBinSlot];
                if (dst.IsEmpty())
                {
                    dst.ItemId = src.ItemId;
                    dst.Quantity = src.Quantity;
                    dst.ToolLevel = src.ToolLevel;
                    src.Clear();
                    msg = string.Format("{0} depositado na Caixa de Remessas (slot {1}).", def.Name, targetBinSlot + 1);
                    return true;
                }
                if (def.Stackable && string.Equals(dst.ItemId, src.ItemId, StringComparison.OrdinalIgnoreCase) && dst.Quantity < maxStack)
                {
                    int add = Math.Min(src.Quantity, maxStack - dst.Quantity);
                    dst.Quantity += add;
                    src.Quantity -= add;
                    if (src.Quantity <= 0) src.Clear();
                    msg = string.Format("Empilhado +{0}x {1} na Caixa de Remessas.", add, def.Name);
                    return true;
                }
                // Swap with inventory slot
                string tmpId = dst.ItemId; int tmpQty = dst.Quantity; int tmpLvl = dst.ToolLevel;
                dst.ItemId = src.ItemId; dst.Quantity = src.Quantity; dst.ToolLevel = src.ToolLevel;
                src.ItemId = tmpId; src.Quantity = tmpQty; src.ToolLevel = tmpLvl;
                msg = "Itens trocados entre mochila e Caixa de Remessas.";
                return true;
            }

            // Auto-stack then first empty slot
            int remaining = src.Quantity;
            if (def.Stackable)
            {
                for (int i = 0; i < BinSlotCount && remaining > 0; i++)
                {
                    InventorySlot dst = Slots[i];
                    if (!dst.IsEmpty() && string.Equals(dst.ItemId, src.ItemId, StringComparison.OrdinalIgnoreCase) && dst.Quantity < maxStack)
                    {
                        int add = Math.Min(remaining, maxStack - dst.Quantity);
                        dst.Quantity += add;
                        remaining -= add;
                    }
                }
            }
            for (int i = 0; i < BinSlotCount && remaining > 0; i++)
            {
                if (Slots[i].IsEmpty())
                {
                    int add = Math.Min(remaining, maxStack);
                    Slots[i].ItemId = src.ItemId;
                    Slots[i].Quantity = add;
                    Slots[i].ToolLevel = src.ToolLevel;
                    remaining -= add;
                }
            }
            int moved = src.Quantity - remaining;
            if (moved <= 0)
            {
                msg = "Caixa de Remessas cheia (10/10 slots ocupados)!";
                return false;
            }
            src.Quantity = remaining;
            if (src.Quantity <= 0) src.Clear();
            msg = string.Format("Depositado {0}x {1} na Caixa de Remessas (vendido ao encerrar o dia).", moved, def.Name);
            return true;
        }

        public bool WithdrawToInventorySlot(InventorySystem inv, int binSlotIdx, int targetInvSlot, out string msg)
        {
            msg = "";
            EnsureSlots();
            if (inv == null || binSlotIdx < 0 || binSlotIdx >= BinSlotCount) return false;
            InventorySlot src = Slots[binSlotIdx];
            if (src.IsEmpty()) return false;

            ItemDefinition def = inv.GetItemDef(src.ItemId);
            int maxStack = (def != null && def.Stackable) ? Math.Max(1, def.MaxStack) : 1;

            if (targetInvSlot >= 0 && targetInvSlot < InventorySystem.TotalSlots)
            {
                InventorySlot dst = inv.Slots[targetInvSlot];
                if (dst.IsEmpty())
                {
                    dst.ItemId = src.ItemId;
                    dst.Quantity = src.Quantity;
                    dst.ToolLevel = src.ToolLevel;
                    src.Clear();
                    msg = (def != null ? def.Name : "Item") + " retirado da Caixa de Remessas.";
                    return true;
                }
                if (def != null && def.Stackable && string.Equals(dst.ItemId, src.ItemId, StringComparison.OrdinalIgnoreCase) && dst.Quantity < maxStack)
                {
                    int add = Math.Min(src.Quantity, maxStack - dst.Quantity);
                    dst.Quantity += add;
                    src.Quantity -= add;
                    if (src.Quantity <= 0) src.Clear();
                    msg = string.Format("Retirado +{0}x {1} para a mochila.", add, def.Name);
                    return true;
                }
                // Swap only if destination backpack item is sellable!
                string reason;
                if (!IsSellableItem(inv, dst.ItemId, out reason))
                {
                    msg = reason;
                    return false;
                }
                string tmpId = dst.ItemId; int tmpQty = dst.Quantity; int tmpLvl = dst.ToolLevel;
                dst.ItemId = src.ItemId; dst.Quantity = src.Quantity; dst.ToolLevel = src.ToolLevel;
                src.ItemId = tmpId; src.Quantity = tmpQty; src.ToolLevel = tmpLvl;
                msg = "Itens trocados entre Caixa de Remessas e mochila.";
                return true;
            }

            if (inv.AddItem(src.ItemId, src.Quantity))
            {
                string nm = def != null ? def.Name : src.ItemId;
                src.Clear();
                msg = nm + " retirado da Caixa de Remessas para a mochila.";
                return true;
            }
            msg = "Mochila cheia (20/20)! Libere espaço antes de retirar.";
            return false;
        }

        public bool MoveOrSwapOrStackBinSlots(InventorySystem inv, int fromIdx, int toIdx)
        {
            EnsureSlots();
            if (fromIdx < 0 || fromIdx >= BinSlotCount || toIdx < 0 || toIdx >= BinSlotCount || fromIdx == toIdx)
                return false;
            InventorySlot src = Slots[fromIdx];
            InventorySlot dst = Slots[toIdx];
            if (src.IsEmpty()) return false;

            ItemDefinition def = inv != null ? inv.GetItemDef(src.ItemId) : null;
            if (!dst.IsEmpty() && def != null && def.Stackable &&
                string.Equals(src.ItemId, dst.ItemId, StringComparison.OrdinalIgnoreCase))
            {
                int maxStack = Math.Max(1, def.MaxStack);
                int space = Math.Max(0, maxStack - dst.Quantity);
                if (space > 0)
                {
                    int move = Math.Min(src.Quantity, space);
                    dst.Quantity += move;
                    src.Quantity -= move;
                    if (src.Quantity <= 0) src.Clear();
                    return true;
                }
            }

            InventorySlot temp = dst.Clone();
            dst.ItemId = src.ItemId; dst.Quantity = src.Quantity; dst.ToolLevel = src.ToolLevel;
            src.ItemId = temp.ItemId; src.Quantity = temp.Quantity; src.ToolLevel = temp.ToolLevel;
            return true;
        }

        public bool SplitBinStack(InventorySystem inv, int slotIdx, out string msg)
        {
            msg = "";
            EnsureSlots();
            if (slotIdx < 0 || slotIdx >= BinSlotCount) return false;
            InventorySlot src = Slots[slotIdx];
            if (src.IsEmpty() || src.Quantity <= 1) return false;
            ItemDefinition def = inv != null ? inv.GetItemDef(src.ItemId) : null;
            if (def == null || !def.Stackable) return false;

            for (int i = 0; i < BinSlotCount; i++)
            {
                if (Slots[i].IsEmpty())
                {
                    int half = src.Quantity / 2;
                    if (half <= 0) return false;
                    src.Quantity -= half;
                    Slots[i].ItemId = src.ItemId;
                    Slots[i].Quantity = half;
                    Slots[i].ToolLevel = src.ToolLevel;
                    msg = string.Format("Pilha dividida: {0}x e {1}x na Caixa de Remessas.", src.Quantity, half);
                    return true;
                }
            }
            msg = "Sem slot vazio na Caixa de Remessas para dividir a pilha.";
            return false;
        }

        public int GetEstimatedTotalValue(InventorySystem inv)
        {
            EnsureSlots();
            int total = 0;
            for (int i = 0; i < BinSlotCount; i++)
            {
                InventorySlot s = Slots[i];
                if (s.IsEmpty()) continue;
                ItemDefinition d = inv != null ? inv.GetItemDef(s.ItemId) : null;
                if (d != null && d.Category != ItemCategory.Tool && d.SellPrice > 0)
                    total += d.SellPrice * s.Quantity;
            }
            return total;
        }

        public int GetTotalItemCount()
        {
            EnsureSlots();
            int count = 0;
            for (int i = 0; i < BinSlotCount; i++)
                if (!Slots[i].IsEmpty()) count += Slots[i].Quantity;
            return count;
        }

        public static string BuildDayKey(TimeSystem time)
        {
            return string.Format("Y{0}_S{1}_D{2}", time.Year, (int)time.CurrentSeason, time.Day);
        }

        /// <summary>
        /// Processes ONLY the 10 slots of the Shipping Bin once per day key (idempotent — prevents duplicate sales on Save/Load!).
        /// Credits the player's Gold and empties sold slots, returning the DailyAccountingReport for the UI.
        /// </summary>
        public DailyAccountingReport ProcessEndOfDaySales(TimeSystem time, InventorySystem inv, ref int playerGold)
        {
            EnsureSlots();
            string dayKey = BuildDayKey(time);

            // Idempotency guard: never process or credit the same day twice!
            if (ActiveReport != null && string.Equals(ActiveReport.DayKey, dayKey, StringComparison.OrdinalIgnoreCase) && ActiveReport.IsSettled)
                return ActiveReport;
            if (string.Equals(LastProcessedDayKey, dayKey, StringComparison.OrdinalIgnoreCase))
            {
                DailyAccountingReport existing = SalesHistory.Find(r => string.Equals(r.DayKey, dayKey, StringComparison.OrdinalIgnoreCase));
                if (existing != null)
                {
                    ActiveReport = existing;
                    return existing;
                }
            }

            DailyAccountingReport report = new DailyAccountingReport
            {
                DayKey = dayKey,
                ClosedDateFormatted = time.GetFormattedDate(),
                Day = time.Day,
                Season = (int)time.CurrentSeason,
                Year = time.Year,
                IsSettled = true
            };

            Dictionary<string, ShippingSaleLine> grouped = new Dictionary<string, ShippingSaleLine>(StringComparer.OrdinalIgnoreCase);

            for (int i = 0; i < BinSlotCount; i++)
            {
                InventorySlot sl = Slots[i];
                if (sl.IsEmpty()) continue;

                string reject;
                if (!IsSellableItem(inv, sl.ItemId, out reject))
                    continue; // Never sell tools or invalid items!

                ItemDefinition def = inv.GetItemDef(sl.ItemId);
                ShippingSaleLine line;
                if (!grouped.TryGetValue(def.Id, out line))
                {
                    line = new ShippingSaleLine
                    {
                        ItemId = def.Id,
                        ItemName = def.Name,
                        SpriteKey = def.SpriteKey,
                        Quantity = 0,
                        UnitPrice = def.SellPrice,
                        TotalPrice = 0
                    };
                    grouped[def.Id] = line;
                    report.Lines.Add(line);
                }

                line.Quantity += sl.Quantity;
                line.TotalPrice = line.Quantity * line.UnitPrice;
                report.TotalItemsSold += sl.Quantity;
                report.SubtotalGold += def.SellPrice * sl.Quantity;

                // Empty sold slot
                sl.Clear();
            }

            // Optional merchant volume bonus: +5% when shipping 10+ items in a single day!
            if (report.TotalItemsSold >= 10 && report.SubtotalGold > 0)
            {
                report.BonusGold = Math.Max(1, (int)Math.Round(report.SubtotalGold * 0.05f));
                report.BonusDescription = "Bônus de Remessa (+5% por 10+ itens vendidos)";
            }

            report.GrandTotalGold = report.SubtotalGold + report.BonusGold;
            if (report.GrandTotalGold > 0)
                playerGold += report.GrandTotalGold;

            LastProcessedDayKey = dayKey;
            ActiveReport = report;
            SalesHistory.Add(report);
            if (SalesHistory.Count > 30)
                SalesHistory.RemoveAt(0);

            return report;
        }
    }

    public class WorldGroundItemSystem
    {
        public List<WorldGroundItem> Items { get; set; }
        public float PickupRadius { get; set; }
        public float MagnetRadius { get; set; }

        public WorldGroundItemSystem()
        {
            Items = new List<WorldGroundItem>();
            PickupRadius = 1.25f;
            MagnetRadius = 2.35f;
        }

        public WorldGroundItem SpawnResourceDrop(string biome, float originX, float originY, string itemId, int quantity,
            WorldManager world, ResourceSystem res, ModularBuildingSystem modular, MasonryAndPlacementSystem placed, float scatterOffsetX = 0f, float scatterOffsetY = 0f)
        {
            if (string.IsNullOrEmpty(itemId) || quantity <= 0) return null;
            int tx, ty;
            if (!TryFindValidDropTile(biome, originX + scatterOffsetX, originY + scatterOffsetY, world, res, modular, placed, out tx, out ty))
            {
                // Fallback: search wider radius 0..2 around origin so chopped trees/mined rocks never drop into walls/water
                if (!TryFindNearestWalkableFallback(biome, (int)Math.Round(originX), (int)Math.Round(originY), world, modular, out tx, out ty))
                    return null;
            }
            WorldGroundItem gi = new WorldGroundItem
            {
                Id = "gi_" + Guid.NewGuid().ToString("N").Substring(0, 8),
                Biome = biome,
                X = tx + Math.Max(-0.22f, Math.Min(0.22f, scatterOffsetX * 0.3f)),
                Y = ty + Math.Max(-0.22f, Math.Min(0.22f, scatterOffsetY * 0.3f)),
                ItemId = itemId,
                Quantity = quantity,
                ToolLevel = 0
            };
            Items.Add(gi);
            return gi;
        }

        private static bool TryFindNearestWalkableFallback(string biome, int cx, int cy, WorldManager world, ModularBuildingSystem modular, out int outX, out int outY)
        {
            int maxW = world != null ? world.GetBiomeWidth(biome) : 56;
            int maxH = world != null ? world.GetBiomeHeight(biome) : 38;
            for (int r = 0; r <= 3; r++)
            {
                for (int dy = -r; dy <= r; dy++)
                {
                    for (int dx = -r; dx <= r; dx++)
                    {
                        int tx = cx + dx, ty = cy + dy;
                        if (tx < 1 || ty < 1 || tx >= maxW - 1 || ty >= maxH - 1) continue;
                        if (world != null && (world.IsTileBlocked(biome, tx, ty) || world.IsWaterTile(biome, tx, ty))) continue;
                        if (modular != null && modular.IsTileBlocked(biome, tx, ty)) continue;
                        outX = tx; outY = ty;
                        return true;
                    }
                }
            }
            outX = cx; outY = cy;
            return false;
        }

        /// <summary>
        /// Automatically pulls nearby ground items toward the player and collects them into the backpack if space is available.
        /// Never collects an item twice and never deletes an item when the backpack is full!
        /// </summary>
        public List<WorldGroundItem> UpdateProximityAutoPickup(float dt, string biome, float playerX, float playerY, InventorySystem inv, out bool blockedByFullInventory)
        {
            List<WorldGroundItem> collected = new List<WorldGroundItem>();
            blockedByFullInventory = false;
            if (inv == null || Items.Count == 0) return collected;

            float pickR = Math.Max(0.5f, PickupRadius);
            float magR = Math.Max(pickR, MagnetRadius);

            for (int i = Items.Count - 1; i >= 0; i--)
            {
                WorldGroundItem gi = Items[i];
                if (!string.Equals(gi.Biome, biome, StringComparison.OrdinalIgnoreCase)) continue;
                float dx = playerX - gi.X;
                float dy = playerY - gi.Y;
                float dist = (float)Math.Sqrt(dx * dx + dy * dy);
                if (dist > magR) continue;

                if (!inv.CanFitItem(gi.ItemId, gi.Quantity))
                {
                    if (dist <= pickR)
                        blockedByFullInventory = true;
                    continue; // Backpack full -> leave item safely on the ground!
                }

                // Gentle magnetic glide toward player before entering backpack
                if (dist > 0.45f && dt > 0f)
                {
                    float pull = Math.Min(dist, 7.2f * dt);
                    gi.X += (dx / dist) * pull;
                    gi.Y += (dy / dist) * pull;
                    dist -= pull;
                }

                if (dist <= pickR)
                {
                    string ignoreMsg;
                    if (TryPickup(gi, inv, out ignoreMsg))
                        collected.Add(gi);
                }
            }
            return collected;
        }

        public bool TryFindValidDropTile(string biome, float desiredX, float desiredY, WorldManager world, ResourceSystem res, ModularBuildingSystem modular, MasonryAndPlacementSystem placed, out int outX, out int outY)
        {
            int cx = (int)Math.Round(desiredX);
            int cy = (int)Math.Round(desiredY);
            int maxW = world != null ? world.GetBiomeWidth(biome) : 56;
            int maxH = world != null ? world.GetBiomeHeight(biome) : 38;

            // Strictly block dropping directly into water, walls, buildings, or out-of-bounds!
            if (cx < 1 || cy < 1 || cx >= maxW - 1 || cy >= maxH - 1 ||
                (world != null && (world.IsTileBlocked(biome, cx, cy) || world.IsWaterTile(biome, cx, cy))) ||
                (modular != null && modular.IsTileBlocked(biome, cx, cy)))
            {
                outX = cx;
                outY = cy;
                return false;
            }

            for (int radius = 0; radius <= 1; radius++)
            {
                for (int dy = -radius; dy <= radius; dy++)
                {
                    for (int dx = -radius; dx <= radius; dx++)
                    {
                        if (radius > 0 && Math.Abs(dx) != radius && Math.Abs(dy) != radius) continue;
                        int tx = cx + dx;
                        int ty = cy + dy;
                        if (tx < 1 || ty < 1 || tx >= maxW - 1 || ty >= maxH - 1) continue;
                        if (world != null && (world.IsTileBlocked(biome, tx, ty) || world.IsWaterTile(biome, tx, ty))) continue;
                        if (res != null && res.GetNodeAt(biome, tx, ty) != null) continue;
                        if (modular != null && modular.IsTileBlocked(biome, tx, ty)) continue;
                        if (placed != null && placed.IsTileBlockedByPlaced(biome, tx, ty)) continue;
                        outX = tx;
                        outY = ty;
                        return true;
                    }
                }
            }
            outX = cx;
            outY = cy;
            return false;
        }

        public WorldGroundItem TryDropSlotToGround(string biome, float desiredX, float desiredY, InventorySlot srcSlot, WorldManager world, ResourceSystem res, ModularBuildingSystem modular, MasonryAndPlacementSystem placed, out string msg)
        {
            msg = "";
            if (srcSlot == null || srcSlot.IsEmpty())
            {
                msg = "Nenhum item selecionado para soltar.";
                return null;
            }
            int tx, ty;
            if (!TryFindValidDropTile(biome, desiredX, desiredY, world, res, modular, placed, out tx, out ty))
            {
                msg = "Local bloqueado (parede/água/obstáculo)! Item devolvido ao slot original.";
                return null;
            }

            WorldGroundItem gi = new WorldGroundItem
            {
                Id = "gi_" + Guid.NewGuid().ToString("N").Substring(0, 8),
                Biome = biome,
                X = tx + 0.08f,
                Y = ty + 0.08f,
                ItemId = srcSlot.ItemId,
                Quantity = srcSlot.Quantity,
                ToolLevel = srcSlot.ToolLevel
            };
            Items.Add(gi);
            srcSlot.Clear();
            msg = "Item solto no chão! Clique ou pressione [E] próximo para recolher.";
            return gi;
        }

        public WorldGroundItem FindNear(string biome, float px, float py, float maxRadius = 1.65f)
        {
            WorldGroundItem best = null;
            float bestD = maxRadius;
            for (int i = 0; i < Items.Count; i++)
            {
                WorldGroundItem gi = Items[i];
                if (!string.Equals(gi.Biome, biome, StringComparison.OrdinalIgnoreCase)) continue;
                float d = (float)Math.Sqrt((gi.X - px) * (gi.X - px) + (gi.Y - py) * (gi.Y - py));
                if (d <= bestD)
                {
                    bestD = d;
                    best = gi;
                }
            }
            return best;
        }

        public bool TryPickup(WorldGroundItem gi, InventorySystem inv, out string msg)
        {
            msg = "";
            if (gi == null || inv == null) return false;
            ItemDefinition def = inv.GetItemDef(gi.ItemId);
            if (!inv.CanFitItem(gi.ItemId, gi.Quantity))
            {
                msg = "Mochila cheia (20/20)! Não foi possível recolher o item do chão.";
                return false;
            }
            if (inv.AddItem(gi.ItemId, gi.Quantity))
            {
                // Preserve ToolLevel if it was an upgraded tool
                if (gi.ToolLevel > 0)
                {
                    for (int i = 0; i < InventorySystem.TotalSlots; i++)
                    {
                        if (!inv.Slots[i].IsEmpty() && string.Equals(inv.Slots[i].ItemId, gi.ItemId, StringComparison.OrdinalIgnoreCase) && inv.Slots[i].ToolLevel == 0)
                        {
                            inv.Slots[i].ToolLevel = gi.ToolLevel;
                            break;
                        }
                    }
                }
                Items.Remove(gi);
                msg = string.Format("Recolhido do chão: {0}x {1}!", gi.Quantity, def != null ? def.Name : gi.ItemId);
                return true;
            }
            msg = "Não foi possível recolher o item.";
            return false;
        }
    }
}
