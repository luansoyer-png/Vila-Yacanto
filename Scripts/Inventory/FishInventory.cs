using System;
using System.Collections.Generic;
using VilaYacanto.Fishing;

namespace VilaYacanto.Inventory
{
    public class FishInventory
    {
        public Dictionary<string, float> LastCaughtWeightKg { get; private set; }

        public FishInventory()
        {
            LastCaughtWeightKg = new Dictionary<string, float>(StringComparer.OrdinalIgnoreCase);
        }

        public static void RegisterAllFishAndAnimalProducts(InventorySystem inv)
        {
            // Register all 20 Brazilian fish species in the main inventory catalog under ItemCategory.Fish
            foreach (FishSpeciesDef f in FishDatabase.AllSpecies)
            {
                inv.Catalog[f.Id] = new ItemDefinition
                {
                    Id = f.Id,
                    Name = f.Name,
                    Description = string.Format("[{0} • {1}] {2}", f.GetRarityName(), f.Habitat, f.Description),
                    Category = ItemCategory.Fish,
                    BuyPrice = 0,
                    SellPrice = f.SellPrice,
                    EnergyRestore = f.EnergyRestore,
                    SpriteKey = f.SpriteKey,
                    Stackable = true
                };
            }

            // Animal products (Eggs)
            inv.Catalog["ovo_comum"] = new ItemDefinition
            {
                Id = "ovo_comum",
                Name = "Ovo de Galinha",
                Description = "Ovo fresco botado pelas galinhas bem alimentadas da fazenda.",
                Category = ItemCategory.Crop,
                BuyPrice = 0,
                SellPrice = 55,
                EnergyRestore = 32,
                SpriteKey = "Animals/Galinhas/ovo_comum.png",
                Stackable = true,
                MaxStack = InventorySystem.DefaultMaxStack
            };
            inv.Catalog["ovo_galinha"] = new ItemDefinition
            {
                Id = "ovo_galinha",
                Name = "Ovo de Galinha",
                Description = "Ovo fresco botado pelas galinhas bem alimentadas da fazenda.",
                Category = ItemCategory.Crop,
                BuyPrice = 0,
                SellPrice = 55,
                EnergyRestore = 32,
                SpriteKey = "Animals/Galinhas/ovo_comum.png",
                Stackable = true,
                MaxStack = InventorySystem.DefaultMaxStack
            };
            inv.Catalog["ovo_pato"] = new ItemDefinition
            {
                Id = "ovo_pato",
                Name = "Ovo de Pato",
                Description = "Ovo grande e nutritivo produzido pelos patos do córrego.",
                Category = ItemCategory.Crop,
                BuyPrice = 0,
                SellPrice = 90,
                EnergyRestore = 45,
                SpriteKey = "Animals/Patos/ovo_pato.png",
                Stackable = true,
                MaxStack = InventorySystem.DefaultMaxStack
            };
        }

        public void AddCaughtFish(InventorySystem inv, FishSpeciesDef fish, float weightKg)
        {
            inv.AddItem(fish.Id, 1);
            LastCaughtWeightKg[fish.Id] = weightKg;
        }

        public List<InventorySlot> GetFishSlots(InventorySystem inv)
        {
            List<InventorySlot> list = new List<InventorySlot>();
            for (int i = 0; i < InventorySystem.TotalSlots; i++)
            {
                InventorySlot sl = inv.Slots[i];
                if (sl.IsEmpty()) continue;
                ItemDefinition def = inv.GetItemDef(sl.ItemId);
                if (def != null && def.Category == ItemCategory.Fish)
                    list.Add(sl);
            }
            return list;
        }
    }
}
