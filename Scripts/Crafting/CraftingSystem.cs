using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Web.Script.Serialization;
using VilaYacanto.Inventory;
using VilaYacanto.Skills;

namespace VilaYacanto.Crafting
{
    public enum RecipeCraftState
    {
        UnlockedAndCraftable = 0,
        UnlockedMissingMaterials = 1,
        LockedBySkillLevel = 2,
        LockedByWorkstation = 3
    }

    [Serializable]
    public class RecipeIngredient
    {
        public string ItemId { get; set; }
        public int Quantity { get; set; }
    }

    [Serializable]
    public class CraftingRecipe
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Category { get; set; }
        public string Description { get; set; }
        public string OutputItemId { get; set; }
        public int OutputQuantity { get; set; }
        public string RequiredSkill { get; set; }
        public int RequiredLevel { get; set; }
        public string RequiredStation { get; set; }
        public List<RecipeIngredient> Ingredients { get; set; }

        public CraftingRecipe()
        {
            Ingredients = new List<RecipeIngredient>();
            OutputQuantity = 1;
            RequiredSkill = "Carpintaria";
            RequiredLevel = 1;
        }
    }

    public class CraftingSystem
    {
        public static readonly string[] Categories =
        {
            "Construção",
            "Móveis",
            "Decoração",
            "Sobrevivência",
            "Carpintaria",
            "Agricultura",
            "Pecuária",
            "Pesca",
            "Artesanato",
            "Forja",
            "Mineração",
            "Outros"
        };

        public List<CraftingRecipe> Recipes { get; private set; }
        public HashSet<string> UnlockedRecipeIds { get; private set; }

        public CraftingSystem()
        {
            Recipes = new List<CraftingRecipe>();
            UnlockedRecipeIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        }

        public void LoadRecipes(string baseDir)
        {
            Recipes.Clear();
            string path = Path.Combine(baseDir, "Assets", "Data", "recipes.json");
            if (File.Exists(path))
            {
                try
                {
                    JavaScriptSerializer ser = new JavaScriptSerializer { MaxJsonLength = int.MaxValue };
                    List<CraftingRecipe> list = ser.Deserialize<List<CraftingRecipe>>(File.ReadAllText(path, Encoding.UTF8));
                    if (list != null)
                        Recipes.AddRange(list);
                }
                catch { }
            }
            EnsureTerrainBlockRecipes();
        }

        private void EnsureTerrainBlockRecipes()
        {
            // Receita inicial da Tocha: 1 madeira + 1 carvão vegetal!
            CraftingRecipe torchRec = Recipes.Find(r => r.OutputItemId == "item_tocha");
            if (torchRec != null)
            {
                torchRec.Name = "Tocha Artesanal";
                torchRec.RequiredLevel = 1;
                torchRec.Ingredients = new List<RecipeIngredient>
                {
                    new RecipeIngredient { ItemId = "madeira", Quantity = 1 },
                    new RecipeIngredient { ItemId = "carvao_vegetal", Quantity = 1 }
                };
            }
            else
            {
                AddIfMissing("rec_tocha", "Tocha Artesanal", "Sobrevivência", "item_tocha", 1, "Artesanato", 1,
                    new RecipeIngredient { ItemId = "madeira", Quantity = 1 },
                    new RecipeIngredient { ItemId = "carvao_vegetal", Quantity = 1 });
            }

            AddIfMissing("rec_tool_facao", "Facão Amazônico", "Sobrevivência", "tool_facao", 1, "Artesanato", 1,
                new RecipeIngredient { ItemId = "madeira", Quantity = 2 }, new RecipeIngredient { ItemId = "pedra", Quantity = 2 }, new RecipeIngredient { ItemId = "fibra", Quantity = 2 });
            AddIfMissing("rec_tool_facao_reforcado", "Facão Reforçado", "Sobrevivência", "tool_facao_reforcado", 1, "Forja", 2,
                new RecipeIngredient { ItemId = "madeira", Quantity = 2 }, new RecipeIngredient { ItemId = "minerio_cobre", Quantity = 3 }, new RecipeIngredient { ItemId = "carvao_mineral", Quantity = 2 });
            AddIfMissing("rec_tool_facao_avancado", "Facão de Obsidiana", "Sobrevivência", "tool_facao_avancado", 1, "Forja", 4,
                new RecipeIngredient { ItemId = "madeira", Quantity = 2 }, new RecipeIngredient { ItemId = "obsidiana", Quantity = 3 }, new RecipeIngredient { ItemId = "carvao_mineral", Quantity = 3 });
            AddIfMissing("rec_tool_lanca_madeira", "Lança de Madeira", "Sobrevivência", "tool_lanca_madeira", 1, "Artesanato", 1,
                new RecipeIngredient { ItemId = "madeira", Quantity = 4 }, new RecipeIngredient { ItemId = "fibra", Quantity = 2 });
            AddIfMissing("rec_tool_lanca_reforcada", "Lança Reforçada", "Sobrevivência", "tool_lanca_reforcada", 1, "Forja", 2,
                new RecipeIngredient { ItemId = "madeira", Quantity = 4 }, new RecipeIngredient { ItemId = "minerio_cobre", Quantity = 2 }, new RecipeIngredient { ItemId = "fibra", Quantity = 2 });
            AddIfMissing("rec_tool_lanca_avancada", "Lança de Obsidiana", "Sobrevivência", "tool_lanca_avancada", 1, "Forja", 4,
                new RecipeIngredient { ItemId = "madeira", Quantity = 4 }, new RecipeIngredient { ItemId = "obsidiana", Quantity = 2 }, new RecipeIngredient { ItemId = "carvao_mineral", Quantity = 2 });
            AddIfMissing("rec_tool_arco_avancado", "Arco de Obsidiana", "Sobrevivência", "tool_arco_avancado", 1, "Forja", 4,
                new RecipeIngredient { ItemId = "madeira", Quantity = 4 }, new RecipeIngredient { ItemId = "obsidiana", Quantity = 2 }, new RecipeIngredient { ItemId = "pele", Quantity = 2 });
            AddIfMissing("rec_item_flecha_reforcada", "Flecha Reforçada", "Sobrevivência", "item_flecha_reforcada", 4, "Forja", 2,
                new RecipeIngredient { ItemId = "madeira", Quantity = 2 }, new RecipeIngredient { ItemId = "minerio_cobre", Quantity = 1 }, new RecipeIngredient { ItemId = "pena", Quantity = 2 });
            AddIfMissing("rec_item_flecha_avancada", "Flecha de Obsidiana", "Sobrevivência", "item_flecha_avancada", 4, "Forja", 4,
                new RecipeIngredient { ItemId = "madeira", Quantity = 2 }, new RecipeIngredient { ItemId = "obsidiana", Quantity = 1 }, new RecipeIngredient { ItemId = "pena", Quantity = 2 });
            AddIfMissing("rec_poste_tocha", "Poste de Tocha", "Decoração", "item_poste_tocha", 1, "Carpintaria", 1,
                new RecipeIngredient { ItemId = "madeira", Quantity = 4 }, new RecipeIngredient { ItemId = "fibra", Quantity = 2 });
            // Receitas culinárias ensinadas progressivamente por Lanita (A Cozinheira)
            AddIfMissing("rec_caldo_mandioca", "Caldo de Mandioca Amazônico", "Culinária", "caldo_mandioca", 1, "Culinária", 1,
                new RecipeIngredient { ItemId = "mandioca", Quantity = 1 }, new RecipeIngredient { ItemId = "cebolinha", Quantity = 1 });
            AddIfMissing("rec_moqueca_amazonica", "Moqueca Amazônica", "Culinária", "moqueca_amazonica", 1, "Culinária", 2,
                new RecipeIngredient { ItemId = "carne", Quantity = 1 }, new RecipeIngredient { ItemId = "tomate", Quantity = 1 }, new RecipeIngredient { ItemId = "pimentao", Quantity = 1 });
            AddIfMissing("rec_bolo_milho_lanita", "Bolo de Milho da Lanita", "Culinária", "bolo_milho_lanita", 1, "Culinária", 2,
                new RecipeIngredient { ItemId = "milho", Quantity = 2 }, new RecipeIngredient { ItemId = "cana_acucar", Quantity = 1 });
            AddIfMissing("rec_suco_maracuja_especial", "Suco Cremoso de Maracujá", "Culinária", "suco_maracuja_especial", 1, "Culinária", 3,
                new RecipeIngredient { ItemId = "maracuja", Quantity = 2 }, new RecipeIngredient { ItemId = "cana_acucar", Quantity = 1 });

            // Postes de iluminação elétrica passam a exigir fabricação avançada (Forja Nível 5 + Barras de Ferro/Ouro)
            CraftingRecipe electricPost = Recipes.Find(r => r.OutputItemId == "item_poste");
            if (electricPost != null)
            {
                electricPost.Name = "Poste de Iluminação Elétrica";
                electricPost.RequiredSkill = "Forja";
                electricPost.RequiredLevel = 5;
                electricPost.Ingredients = new List<RecipeIngredient>
                {
                    new RecipeIngredient { ItemId = "minerio_ferro", Quantity = 4 },
                    new RecipeIngredient { ItemId = "minerio_ouro", Quantity = 2 },
                    new RecipeIngredient { ItemId = "pedra", Quantity = 4 }
                };
            }
            else
            {
                AddIfMissing("rec_poste_eletrico", "Poste de Iluminação Elétrica", "Decoração", "item_poste", 1, "Forja", 5,
                    new RecipeIngredient { ItemId = "minerio_ferro", Quantity = 4 },
                    new RecipeIngredient { ItemId = "minerio_ouro", Quantity = 2 },
                    new RecipeIngredient { ItemId = "pedra", Quantity = 4 });
            }
            AddIfMissing("rec_armadilha_laco", "Armadilha de Laço", "Pecuária", "item_armadilha_laco", 1, "Pecuária", 1,
                new RecipeIngredient { ItemId = "madeira", Quantity = 3 }, new RecipeIngredient { ItemId = "fibra", Quantity = 4 }, new RecipeIngredient { ItemId = "cipo", Quantity = 2 });
            AddIfMissing("rec_bloco_grama", "Bloco de Grama Natural", "Construção", "mod_bloco_grama", 2, "Carpintaria", 1,
                new RecipeIngredient { ItemId = "fibra", Quantity = 2 }, new RecipeIngredient { ItemId = "argila", Quantity = 1 });
            AddIfMissing("rec_bloco_terra", "Bloco de Terra Batida", "Construção", "mod_bloco_terra", 2, "Alvenaria", 1,
                new RecipeIngredient { ItemId = "argila", Quantity = 2 });
            AddIfMissing("rec_bloco_areia", "Bloco de Areia Fina", "Construção", "mod_bloco_areia", 2, "Alvenaria", 1,
                new RecipeIngredient { ItemId = "areia", Quantity = 2 });
            AddIfMissing("rec_bloco_pedra", "Bloco de Pedra Lavrada", "Construção", "mod_bloco_pedra", 2, "Alvenaria", 1,
                new RecipeIngredient { ItemId = "pedra", Quantity = 2 });
            AddIfMissing("rec_bloco_agua", "Bloco de Água Cristalina", "Construção", "mod_bloco_agua", 1, "Alvenaria", 1,
                new RecipeIngredient { ItemId = "pedra", Quantity = 1 }, new RecipeIngredient { ItemId = "areia", Quantity = 1 });
        }

        private void AddIfMissing(string id, string name, string cat, string outId, int outQty, string skill, int reqLvl, params RecipeIngredient[] ings)
        {
            if (Recipes.Exists(r => string.Equals(r.Id, id, StringComparison.OrdinalIgnoreCase))) return;
            CraftingRecipe rec = new CraftingRecipe
            {
                Id = id, Name = name, Category = cat, OutputItemId = outId, OutputQuantity = outQty,
                RequiredSkill = skill, RequiredLevel = reqLvl, Ingredients = new List<RecipeIngredient>(ings)
            };
            Recipes.Add(rec);
        }

        public List<CraftingRecipe> GetByCategory(string category)
        {
            List<CraftingRecipe> res = new List<CraftingRecipe>();
            for (int i = 0; i < Recipes.Count; i++)
            {
                if (string.Equals(Recipes[i].Category, category, StringComparison.OrdinalIgnoreCase))
                    res.Add(Recipes[i]);
            }
            return res;
        }

        public bool IsUnlockedBySkill(CraftingRecipe recipe, SkillSystem skills)
        {
            if (recipe == null) return false;
            if (skills == null || skills.MasterUnlockActivated || UnlockedRecipeIds.Contains(recipe.Id))
                return true;
            int reqLvl = Math.Max(1, recipe.RequiredLevel);
            int curLvl = skills.GetLevelByName(recipe.RequiredSkill);
            return curLvl >= reqLvl;
        }

        public RecipeCraftState EvaluateState(CraftingRecipe recipe, InventorySystem inv, SkillSystem skills, bool hasRequiredStation = true)
        {
            if (!IsUnlockedBySkill(recipe, skills))
                return RecipeCraftState.LockedBySkillLevel;
            if (!string.IsNullOrEmpty(recipe.RequiredStation) && !hasRequiredStation && (skills == null || !skills.MasterUnlockActivated))
                return RecipeCraftState.LockedByWorkstation;
            if (GetMaxCraftableMaterialsOnly(recipe, inv) <= 0)
                return RecipeCraftState.UnlockedMissingMaterials;
            return RecipeCraftState.UnlockedAndCraftable;
        }

        public int GetMaxCraftableMaterialsOnly(CraftingRecipe recipe, InventorySystem inv)
        {
            if (recipe == null || inv == null || recipe.Ingredients == null || recipe.Ingredients.Count == 0)
                return 0;

            int maxTimes = int.MaxValue;
            for (int i = 0; i < recipe.Ingredients.Count; i++)
            {
                RecipeIngredient ing = recipe.Ingredients[i];
                if (ing.Quantity <= 0) continue;
                int have = inv.GetItemCount(ing.ItemId);
                int times = have / ing.Quantity;
                if (times < maxTimes) maxTimes = times;
            }
            return maxTimes == int.MaxValue ? 0 : maxTimes;
        }

        public int GetMaxCraftable(CraftingRecipe recipe, InventorySystem inv, SkillSystem skills = null)
        {
            if (!IsUnlockedBySkill(recipe, skills)) return 0;
            return GetMaxCraftableMaterialsOnly(recipe, inv);
        }

        public List<CraftingRecipe> GetCraftableRecipes(InventorySystem inv, SkillSystem skills, string category = null)
        {
            List<CraftingRecipe> res = new List<CraftingRecipe>();
            if (inv == null) return res;
            for (int i = 0; i < Recipes.Count; i++)
            {
                CraftingRecipe r = Recipes[i];
                if (!string.IsNullOrEmpty(category) && !string.Equals(category, "Todas", StringComparison.OrdinalIgnoreCase) &&
                    !string.Equals(r.Category, category, StringComparison.OrdinalIgnoreCase))
                    continue;
                if (IsUnlockedBySkill(r, skills) && GetMaxCraftableMaterialsOnly(r, inv) >= 1)
                    res.Add(r);
            }
            return res;
        }

        /// <summary>
        /// Simulates consuming ingredients and verifies whether the full output quantity can fit in the 10-slot backpack
        /// respecting MaxStack and non-stackable rules, without mutating the real inventory.
        /// </summary>
        public bool CanFitCraftOutput(CraftingRecipe recipe, InventorySystem inv, int times)
        {
            if (recipe == null || inv == null || times <= 0) return false;
            ItemDefinition outDef = inv.GetItemDef(recipe.OutputItemId);
            if (outDef == null) return false;

            // Clone slots so we accurately account for ingredient slots freed by crafting!
            InventorySlot[] sim = new InventorySlot[InventorySystem.TotalSlots];
            for (int i = 0; i < InventorySystem.TotalSlots; i++)
                sim[i] = inv.Slots[i].Clone();

            // Simulate ingredient removal
            for (int i = 0; i < recipe.Ingredients.Count; i++)
            {
                RecipeIngredient ing = recipe.Ingredients[i];
                int need = ing.Quantity * times;
                for (int s = 0; s < sim.Length && need > 0; s++)
                {
                    if (!sim[s].IsEmpty() && string.Equals(sim[s].ItemId, ing.ItemId, StringComparison.OrdinalIgnoreCase))
                    {
                        int take = Math.Min(need, sim[s].Quantity);
                        sim[s].Quantity -= take;
                        need -= take;
                        if (sim[s].Quantity <= 0) sim[s].Clear();
                    }
                }
                if (need > 0) return false;
            }

            // Simulate adding full output quantity
            int remaining = Math.Max(1, recipe.OutputQuantity) * times;
            int maxStack = outDef.Stackable ? Math.Max(1, outDef.MaxStack) : 1;

            if (outDef.Stackable)
            {
                for (int s = 0; s < sim.Length && remaining > 0; s++)
                {
                    if (!sim[s].IsEmpty() && string.Equals(sim[s].ItemId, recipe.OutputItemId, StringComparison.OrdinalIgnoreCase) && sim[s].Quantity < maxStack)
                    {
                        int add = Math.Min(remaining, maxStack - sim[s].Quantity);
                        sim[s].Quantity += add;
                        remaining -= add;
                    }
                }
            }
            for (int s = 0; s < sim.Length && remaining > 0; s++)
            {
                if (sim[s].IsEmpty())
                {
                    int add = Math.Min(remaining, maxStack);
                    sim[s].ItemId = recipe.OutputItemId;
                    sim[s].Quantity = add;
                    remaining -= add;
                }
            }
            return remaining <= 0;
        }

        public bool CanCraft(CraftingRecipe recipe, InventorySystem inv, int times = 1, SkillSystem skills = null)
        {
            if (!IsUnlockedBySkill(recipe, skills)) return false;
            return times > 0 && GetMaxCraftableMaterialsOnly(recipe, inv) >= times && CanFitCraftOutput(recipe, inv, times);
        }

        public bool Craft(CraftingRecipe recipe, InventorySystem inv, int times, out string message, SkillSystem skills = null, bool adminInfiniteMode = false, Action<string, int> adminVaultOverflow = null)
        {
            message = "";
            if (recipe == null || inv == null || times <= 0)
            {
                message = "Receita inválida.";
                return false;
            }

            int totalOut = Math.Max(1, recipe.OutputQuantity) * times;

            // Exclusive Admin Save Infinite Crafting: zero ingredients required/consumed, never blocked by full backpack!
            if (adminInfiniteMode)
            {
                if (inv.CanFitItem(recipe.OutputItemId, totalOut))
                {
                    inv.AddItem(recipe.OutputItemId, totalOut);
                    message = string.Format("[ADMIN] Fabricado gratuitamente: {0}x {1}!", totalOut, recipe.Name);
                }
                else if (adminVaultOverflow != null)
                {
                    adminVaultOverflow(recipe.OutputItemId, totalOut);
                    message = string.Format("[ADMIN] Mochila cheia -> {0}x {1} enviado ao Depósito Admin [F9]!", totalOut, recipe.Name);
                }
                else
                {
                    message = string.Format("[ADMIN] {0}x {1} pronto!", totalOut, recipe.Name);
                }
                UnlockedRecipeIds.Add(recipe.Id);
                return true;
            }

            if (!IsUnlockedBySkill(recipe, skills))
            {
                message = string.Format("Receita bloqueada! Exige {0} Nível {1}.", recipe.RequiredSkill, recipe.RequiredLevel);
                return false;
            }

            if (GetMaxCraftableMaterialsOnly(recipe, inv) < times)
            {
                message = "Materiais insuficientes para fabricar " + recipe.Name + "!";
                return false;
            }

            // Mandatory space check BEFORE consuming any ingredients (no partial crafting, no lost items!)
            if (!CanFitCraftOutput(recipe, inv, times))
            {
                message = "Inventário cheio! Libere espaço na mochila antes de fabricar " + recipe.Name + ".";
                return false;
            }

            for (int i = 0; i < recipe.Ingredients.Count; i++)
            {
                RecipeIngredient ing = recipe.Ingredients[i];
                inv.RemoveItem(ing.ItemId, ing.Quantity * times);
            }

            inv.AddItem(recipe.OutputItemId, totalOut);
            UnlockedRecipeIds.Add(recipe.Id);
            message = string.Format("Fabricado: {0}x {1}!", totalOut, recipe.Name);
            return true;
        }

        public bool CraftById(string recipeId, InventorySystem inv, int times, out string message, SkillSystem skills = null, bool adminInfiniteMode = false, Action<string, int> adminVaultOverflow = null)
        {
            CraftingRecipe rec = Recipes.Find(r => string.Equals(r.Id, recipeId, StringComparison.OrdinalIgnoreCase));
            return Craft(rec, inv, times, out message, skills, adminInfiniteMode, adminVaultOverflow);
        }
    }
}
