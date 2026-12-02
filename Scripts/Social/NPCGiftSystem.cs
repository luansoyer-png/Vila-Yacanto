using System;
using System.Collections.Generic;
using VilaYacanto.Inventory;
using VilaYacanto.NPCs;
using VilaYacanto.Story;
using VilaYacanto.Time;

namespace VilaYacanto.Social
{
    public class GiftDeliveryResult
    {
        public bool Success { get; set; }
        public bool BlockedAlreadyGiftedToday { get; set; }
        public bool BlockedInvalidItem { get; set; }
        public GiftClassification Classification { get; set; }
        public GiftReactionAnim ReactionAnim { get; set; }
        public int FriendshipDelta { get; set; }
        public string ReactionDialogue { get; set; }
        public string SummaryBanner { get; set; }
    }

    /// <summary>
    /// Sistema Universal de Presentes para TODOS os NPCs de Vila Yacanto (principais, secundários e futuros).
    /// - 4 classificações configuráveis: Ama (+80), Gosta (+40), Indiferente (+5), Odeia (-40).
    /// - Limite de 1 presente por NPC por dia de jogo.
    /// - Protege ferramentas, itens ausentes e relíquias intransferíveis.
    /// - Registra automaticamente na memória do NPC e nas preferências descobertas.
    /// </summary>
    public class NPCGiftSystem
    {
        public int PointsLove { get; set; }
        public int PointsLike { get; set; }
        public int PointsNeutral { get; set; }
        public int PointsHate { get; set; }

        public NPCGiftSystem()
        {
            PointsLove = 80;
            PointsLike = 40;
            PointsNeutral = 5;
            PointsHate = -40;
        }

        public static bool CanItemBeGifted(string itemId, InventorySystem inv)
        {
            if (string.IsNullOrEmpty(itemId) || inv == null) return false;
            if (inv.GetItemCount(itemId) <= 0) return false;
            ItemDefinition def = inv.GetItemDef(itemId);
            if (def == null) return false;
            // Ferramentas protegidas e relíquias de história não podem ser presenteadas
            if (def.Category == ItemCategory.Tool) return false;
            if (itemId.StartsWith("reliquia_altar_", StringComparison.OrdinalIgnoreCase)) return false;
            if (string.Equals(itemId, "selo_caipora", StringComparison.OrdinalIgnoreCase)) return false;
            return true;
        }

        public List<InventorySlot> GetGiftableInventorySlots(InventorySystem inv)
        {
            List<InventorySlot> list = new List<InventorySlot>();
            if (inv == null || inv.Slots == null) return list;
            for (int i = 0; i < InventorySystem.TotalSlots; i++)
            {
                InventorySlot sl = inv.Slots[i];
                if (sl != null && !sl.IsEmpty() && CanItemBeGifted(sl.ItemId, inv))
                    list.Add(sl);
            }
            return list;
        }

        public bool HasAlreadyGiftedToday(NPCData npc, StoryManager story, TimeSystem time)
        {
            if (npc == null) return false;
            NPCMemoryRecord mem = NPCMemoryManager.GetOrCreate(story, npc.Id);
            string today = NPCMemoryManager.BuildDayKey(time);
            return string.Equals(mem.LastGiftDayKey, today, StringComparison.OrdinalIgnoreCase);
        }

        public GiftDeliveryResult GiveGift(
            NPCData npc,
            string itemId,
            InventorySystem inv,
            StoryManager story,
            TimeSystem time)
        {
            if (npc == null || inv == null)
                return new GiftDeliveryResult { Success = false, BlockedInvalidItem = true, ReactionDialogue = "Não foi possível entregar o presente." };

            NPCProfile profile = NPCProfileRegistry.GetOrCreateProfile(npc);
            NPCMemoryRecord mem = NPCMemoryManager.GetOrCreate(story, npc.Id);
            string today = NPCMemoryManager.BuildDayKey(time);

            // 1. Controle de frequência: máximo 1 presente por NPC por dia!
            if (string.Equals(mem.LastGiftDayKey, today, StringComparison.OrdinalIgnoreCase))
            {
                return new GiftDeliveryResult
                {
                    Success = false,
                    BlockedAlreadyGiftedToday = true,
                    ReactionAnim = GiftReactionAnim.NeutralNod,
                    ReactionDialogue = profile.AlreadyGiftedTodayLine,
                    SummaryBanner = npc.Name + " já recebeu um presente hoje."
                };
            }

            // 2. Validação do item no inventário
            if (!CanItemBeGifted(itemId, inv))
            {
                return new GiftDeliveryResult
                {
                    Success = false,
                    BlockedInvalidItem = true,
                    ReactionDialogue = "Este item não pode ser entregue como presente.",
                    SummaryBanner = "Item inválido ou protegido para presente."
                };
            }

            ItemDefinition def = inv.GetItemDef(itemId);
            string itemName = def != null ? def.Name : itemId;

            // 3. Remove 1 unidade do inventário antes de aplicar amizade
            if (!inv.RemoveItem(itemId, 1))
            {
                return new GiftDeliveryResult { Success = false, BlockedInvalidItem = true, ReactionDialogue = "Você não tem mais este item na mochila." };
            }

            // 4. Consulta preferência individual do NPC
            GiftClassification cls = profile.GiftPreferences.Evaluate(itemId, def);
            int delta = PointsNeutral;
            GiftReactionAnim anim = GiftReactionAnim.NeutralNod;
            string line = profile.NeutralReactionLine;
            string clsLabel = "Indiferente";

            switch (cls)
            {
                case GiftClassification.Ama:
                    delta = PointsLove;
                    anim = GiftReactionAnim.HappySpecial;
                    line = profile.LoveReactionLine;
                    clsLabel = "AMA";
                    if (!mem.LovedGiftsReceived.Contains(itemName)) mem.LovedGiftsReceived.Add(itemName);
                    break;
                case GiftClassification.Gosta:
                    delta = PointsLike;
                    anim = GiftReactionAnim.WarmSmile;
                    line = profile.LikeReactionLine;
                    clsLabel = "GOSTA";
                    break;
                case GiftClassification.Indiferente:
                    delta = PointsNeutral;
                    anim = GiftReactionAnim.NeutralNod;
                    line = profile.NeutralReactionLine;
                    clsLabel = "INDIFERENTE";
                    break;
                case GiftClassification.Odeia:
                    delta = PointsHate;
                    anim = GiftReactionAnim.DispleasedShake;
                    line = profile.HateReactionLine;
                    clsLabel = "ODEIA";
                    if (!mem.HatedGiftsReceived.Contains(itemName)) mem.HatedGiftsReceived.Add(itemName);
                    break;
            }

            // 5. Atualiza amizade respeitando limites [0..1000]
            npc.FriendshipPoints = Math.Max(0, Math.Min(1000, npc.FriendshipPoints + delta));

            // 6. Registra na memória persistente + preferências descobertas
            mem.HasMet = true;
            mem.LastGiftDayKey = today;
            mem.LastGiftItemName = itemName;
            mem.LastGiftClassification = (int)cls;
            mem.ReceivedGifts.Add(new GiftHistoryEntry
            {
                ItemId = itemId,
                ItemName = itemName,
                Classification = (int)cls,
                DayKey = today
            });
            NPCMemoryManager.RecordDiscoveredPreference(mem, itemId, itemName, cls, "Presente");

            return new GiftDeliveryResult
            {
                Success = true,
                Classification = cls,
                ReactionAnim = anim,
                FriendshipDelta = delta,
                ReactionDialogue = string.Format("{0}: \"{1}\"", npc.Name, line),
                SummaryBanner = string.Format("{0} ({1}): {2} ({3}{4} amizade)",
                    npc.Name, clsLabel, itemName, delta >= 0 ? "+" : "", delta)
            };
        }
    }
}
