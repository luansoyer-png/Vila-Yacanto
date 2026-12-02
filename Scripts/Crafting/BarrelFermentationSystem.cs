using System;
using System.Collections.Generic;
using VilaYacanto.Animals;
using VilaYacanto.Inventory;
using VilaYacanto.World;

namespace VilaYacanto.Crafting
{
    public class BarrelRecipeDef
    {
        public string Id { get; set; }
        public string OutputItemId { get; set; }
        public string OutputName { get; set; }
        public string IngredientItemId { get; set; }
        public int IngredientQty { get; set; }
        public int DurationDays { get; set; }
        public int ReferenceIngredientTotalValue { get; set; }
        public int OutputSellPrice { get; set; } // Strictly 5x ReferenceIngredientTotalValue!
        public string Description { get; set; }
    }

    public static class BarrelFermentationSystem
    {
        public const int StandardFermentationDays = 5;
        public const int ValueMultiplier = 5;

        public static readonly List<BarrelRecipeDef> Recipes = new List<BarrelRecipeDef>
        {
            // Formula: OutputSellPrice = 5 * (IngredientBaseSellPrice * IngredientQty)
            new BarrelRecipeDef
            {
                Id = "barrel_suco_manga", OutputItemId = "suco_manga", OutputName = "Suco de Manga Artesanal",
                IngredientItemId = "manga", IngredientQty = 2, DurationDays = StandardFermentationDays,
                ReferenceIngredientTotalValue = 90, OutputSellPrice = 450,
                Description = "2x Manga (90G) fermentadas por 5 dias -> 450G (5x)."
            },
            new BarrelRecipeDef
            {
                Id = "barrel_suco_jabuticaba", OutputItemId = "suco_jabuticaba", OutputName = "Suco de Jabuticaba",
                IngredientItemId = "jabuticaba", IngredientQty = 2, DurationDays = StandardFermentationDays,
                ReferenceIngredientTotalValue = 80, OutputSellPrice = 400,
                Description = "2x Jabuticaba (80G) maceradas por 5 dias -> 400G (5x)."
            },
            new BarrelRecipeDef
            {
                Id = "barrel_agua_coco", OutputItemId = "agua_coco_artesanal", OutputName = "Água de Coco Envelhecida",
                IngredientItemId = "coco", IngredientQty = 2, DurationDays = StandardFermentationDays,
                ReferenceIngredientTotalValue = 100, OutputSellPrice = 500,
                Description = "2x Coco (100G) maturados no barril por 5 dias -> 500G (5x)."
            },
            new BarrelRecipeDef
            {
                Id = "barrel_vinho_jabuticaba", OutputItemId = "vinho_jabuticaba", OutputName = "Vinho de Jabuticaba",
                IngredientItemId = "jabuticaba", IngredientQty = 3, DurationDays = StandardFermentationDays,
                ReferenceIngredientTotalValue = 120, OutputSellPrice = 600,
                Description = "3x Jabuticaba (120G) fermentadas em vinho por 5 dias -> 600G (5x)."
            },
            new BarrelRecipeDef
            {
                Id = "barrel_vinho_manga", OutputItemId = "vinho_manga", OutputName = "Vinho de Manga Amazônico",
                IngredientItemId = "manga", IngredientQty = 3, DurationDays = StandardFermentationDays,
                ReferenceIngredientTotalValue = 135, OutputSellPrice = 675,
                Description = "3x Manga (135G) fermentadas em vinho fino por 5 dias -> 675G (5x)."
            },
            new BarrelRecipeDef
            {
                Id = "barrel_suco_tomate", OutputItemId = "suco_tomate", OutputName = "Suco de Tomate Serrano",
                IngredientItemId = "tomate", IngredientQty = 2, DurationDays = StandardFermentationDays,
                ReferenceIngredientTotalValue = 240, OutputSellPrice = 1200,
                Description = "2x Tomate Serrano (240G) curados por 5 dias -> 1200G (5x)."
            },
            new BarrelRecipeDef
            {
                Id = "barrel_fermentado_milho", OutputItemId = "fermentado_milho", OutputName = "Fermentado de Milho Dourado",
                IngredientItemId = "milho", IngredientQty = 2, DurationDays = StandardFermentationDays,
                ReferenceIngredientTotalValue = 330, OutputSellPrice = 1650,
                Description = "2x Milho Dourado (330G) fermentados por 5 dias -> 1650G (5x)."
            }
        };

        public static BarrelRecipeDef GetRecipe(string recipeId)
        {
            for (int i = 0; i < Recipes.Count; i++)
                if (string.Equals(Recipes[i].Id, recipeId, StringComparison.OrdinalIgnoreCase))
                    return Recipes[i];
            return null;
        }

        public static bool IsBarrelBusy(PlacedObject barrel)
        {
            return barrel != null && !string.IsNullOrEmpty(barrel.FermentOutputItemId);
        }

        public static int GetDaysRemaining(PlacedObject barrel, int currentTotalDay)
        {
            if (!IsBarrelBusy(barrel)) return 0;
            int dur = barrel.FermentDurationDays > 0 ? barrel.FermentDurationDays : StandardFermentationDays;
            int elapsed = Math.Max(0, currentTotalDay - barrel.FermentStartTotalDay);
            return Math.Max(0, dur - elapsed);
        }

        public static bool IsBarrelReady(PlacedObject barrel, int currentTotalDay)
        {
            if (!IsBarrelBusy(barrel)) return false;
            return GetDaysRemaining(barrel, currentTotalDay) == 0;
        }

        public static bool TryStartFermentation(PlacedObject barrel, BarrelRecipeDef recipe, InventorySystem inv, int currentTotalDay, out string msg)
        {
            msg = "";
            if (barrel == null || recipe == null || inv == null) { msg = "Barril inválido."; return false; }
            if (IsBarrelBusy(barrel))
            {
                int rem = GetDaysRemaining(barrel, currentTotalDay);
                msg = rem == 0 ? "Este barril já tem um produto pronto! Retire-o antes de iniciar outra produção."
                    : string.Format("Barril ocupado! Faltam {0} dia(s) para concluir a produção atual.", rem);
                return false;
            }
            if (inv.GetItemCount(recipe.IngredientItemId) < recipe.IngredientQty)
            {
                ItemDefinition iDef = inv.GetItemDef(recipe.IngredientItemId);
                msg = string.Format("Ingredientes insuficientes! Exige {0}x {1}.", recipe.IngredientQty, iDef != null ? iDef.Name : recipe.IngredientItemId);
                return false;
            }

            inv.RemoveItem(recipe.IngredientItemId, recipe.IngredientQty);
            barrel.FermentRecipeId = recipe.Id;
            barrel.FermentOutputItemId = recipe.OutputItemId;
            barrel.FermentStartTotalDay = currentTotalDay;
            barrel.FermentDurationDays = recipe.DurationDays;
            barrel.FermentReady = false;
            msg = string.Format("Produção iniciada: {0}! Ficará pronta em {1} dias de jogo.", recipe.OutputName, recipe.DurationDays);
            return true;
        }

        public static bool TryCollectFermentedProduct(PlacedObject barrel, InventorySystem inv, int currentTotalDay, out string collectedItemId, out string msg)
        {
            collectedItemId = "";
            msg = "";
            if (!IsBarrelBusy(barrel) || inv == null)
            {
                msg = "Nenhum produto em produção neste barril.";
                return false;
            }
            int rem = GetDaysRemaining(barrel, currentTotalDay);
            if (rem > 0)
            {
                msg = string.Format("Produção em andamento! Faltam {0} dia(s) para ficar pronta.", rem);
                return false;
            }
            if (!inv.CanFitItem(barrel.FermentOutputItemId, 1))
            {
                msg = "Mochila cheia (20/20 espaços)! Libere espaço antes de retirar o produto do barril.";
                return false;
            }

            collectedItemId = barrel.FermentOutputItemId;
            inv.AddItem(collectedItemId, 1);
            ItemDefinition outDef = inv.GetItemDef(collectedItemId);
            // Clear barrel state immediately so it can NEVER be collected twice!
            barrel.FermentRecipeId = "";
            barrel.FermentOutputItemId = "";
            barrel.FermentStartTotalDay = 0;
            barrel.FermentReady = false;
            msg = string.Format("Você retirou 1x {0} (Valor: {1} Ouro)!", outDef != null ? outDef.Name : collectedItemId, outDef != null ? outDef.SellPrice : 0);
            return true;
        }
    }

    public static class SnareTrapSystem
    {
        public const float CaptureRadiusTiles = 2.15f;
        public const float MinArmDelaySeconds = 2.5f;

        public static bool IsCapturableSpecies(AnimalSpecies sp)
        {
            // Only small/medium compatible species — NEVER large predators like Jacaré!
            return sp == AnimalSpecies.Coelho || sp == AnimalSpecies.Galinha || sp == AnimalSpecies.Pato || sp == AnimalSpecies.Paca;
        }

        public static float GetCaptureChancePerSecond(AnimalSpecies sp)
        {
            switch (sp)
            {
                case AnimalSpecies.Coelho: return 0.32f;
                case AnimalSpecies.Galinha: return 0.35f;
                case AnimalSpecies.Pato: return 0.28f;
                case AnimalSpecies.Paca: return 0.22f;
                default: return 0f;
            }
        }

        public static bool UpdateTraps(float dt, string currentBiome, List<PlacedObject> placedObjects, AnimalManager animals, Random rng, out string captureNotification)
        {
            captureNotification = "";
            if (placedObjects == null || animals == null || animals.Animals == null) return false;
            bool anyCaptured = false;

            for (int i = 0; i < placedObjects.Count; i++)
            {
                PlacedObject trap = placedObjects[i];
                if (trap.ItemId != "item_armadilha_laco") continue;
                if (!string.Equals(trap.Biome, currentBiome, StringComparison.OrdinalIgnoreCase)) continue;
                if (!string.IsNullOrEmpty(trap.TrapCapturedAnimalId)) continue; // Already occupied!

                trap.TrapArmedSeconds += dt;
                if (trap.TrapArmedSeconds < MinArmDelaySeconds) continue; // Never instant capture on placement!

                for (int a = 0; a < animals.Animals.Count; a++)
                {
                    AnimalData anim = animals.Animals[a];
                    if (anim.IsDeadAndRemoved || anim.IsDying) continue;
                    if (anim.OwnershipState != AnimalOwnershipState.Wild) continue; // Only wild animals get trapped
                    if (!string.Equals(anim.Biome, currentBiome, StringComparison.OrdinalIgnoreCase)) continue;
                    if (!IsCapturableSpecies(anim.Species)) continue;

                    float dx = anim.X - trap.TileX;
                    float dy = anim.Y - trap.TileY;
                    float dist = (float)Math.Sqrt(dx * dx + dy * dy);
                    if (dist <= CaptureRadiusTiles)
                    {
                        float prob = GetCaptureChancePerSecond(anim.Species) * dt;
                        if (rng.NextDouble() < prob)
                        {
                            // Real capture! Bind this real AnimalData entity into the trap (no duplication!)
                            trap.TrapCapturedAnimalId = anim.Id;
                            trap.TrapCapturedSpecies = anim.Species.ToString();
                            trap.TrapCapturedName = anim.GetDisplayName();
                            anim.X = trap.TileX;
                            anim.Y = trap.TileY;
                            anim.IsTrappedInSnare = true;
                            anim.OwnershipState = AnimalOwnershipState.Captured;
                            anim.State = AnimalState.Parado;
                            captureNotification = string.Format("Armadilha ativada! {0} ({1}) foi capturado(a)!", anim.GetDisplayName(), anim.GetSpeciesLabel());
                            anyCaptured = true;
                            break;
                        }
                    }
                }
            }
            return anyCaptured;
        }

        public static bool TryRetrieveCapturedAnimal(PlacedObject trap, AnimalManager animals, string currentDateLabel, out AnimalData retrieved, out string msg)
        {
            retrieved = null;
            msg = "";
            if (trap == null || trap.ItemId != "item_armadilha_laco") return false;
            if (string.IsNullOrEmpty(trap.TrapCapturedAnimalId))
            {
                msg = "Armadilha armada e vazia — aguardando um animal compatível entrar na área de captura.";
                return false;
            }

            if (animals != null && animals.Animals != null)
            {
                for (int i = 0; i < animals.Animals.Count; i++)
                {
                    if (string.Equals(animals.Animals[i].Id, trap.TrapCapturedAnimalId, StringComparison.OrdinalIgnoreCase))
                    {
                        retrieved = animals.Animals[i];
                        break;
                    }
                }
            }

            // Reset trap cleanly to empty FIRST so duplicate retrieval is impossible!
            string capName = trap.TrapCapturedName ?? "Animal";
            trap.TrapCapturedAnimalId = "";
            trap.TrapCapturedSpecies = "";
            trap.TrapCapturedName = "";
            trap.TrapArmedSeconds = 0f;

            if (retrieved != null)
            {
                retrieved.IsTrappedInSnare = false;
                retrieved.OwnershipState = AnimalOwnershipState.Captured;
                retrieved.CapturedDateLabel = currentDateLabel ?? "";
                retrieved.X = trap.TileX + 1;
                retrieved.Y = trap.TileY;
                retrieved.HomeX = retrieved.X;
                retrieved.HomeY = retrieved.Y;
                retrieved.TargetX = retrieved.X;
                retrieved.TargetY = retrieved.Y;
                msg = string.Format("Você retirou {0} da armadilha! Interaja com [E] para acariciar e tentar domesticar.", retrieved.GetDisplayName());
                return true;
            }

            msg = capName + " escapou da armadilha. A armadilha voltou ao estado vazio.";
            return false;
        }
    }
}
