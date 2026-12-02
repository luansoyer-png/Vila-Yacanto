using System;
using System.Collections.Generic;
using VilaYacanto.Inventory;
using VilaYacanto.Resources;
using VilaYacanto.Time;
using VilaYacanto.World;

namespace VilaYacanto.Animals
{
    public class AnimalManager
    {
        public List<AnimalData> Animals { get; set; }

        public AnimalManager()
        {
            Animals = new List<AnimalData>();
            SpawnDefaultAnimals();
        }

        public void InitializeFarmAnimals(WorldManager world = null, ResourceSystem resources = null)
        {
            SpawnDefaultAnimals();
            if (world != null)
                AlignAllAnimalsToGrid(world, resources);
        }

        public void ProcessNewDay()
        {
            OnNewDay();
        }

        public void SpawnDefaultAnimals()
        {
            Animals.Clear();

            // 1. Galinhas (Chicken coop pasture on East-Central Fazenda) — Lay Ovo de Galinha (ovo_comum)
            Animals.Add(new AnimalData
            {
                Id = "anim_galinha_1", Name = "Carijó", Species = AnimalSpecies.Galinha, Biome = "Fazenda",
                X = 28f, Y = 11f, HomeX = 28f, HomeY = 11f, MoveSpeed = 1.75f,
                State = AnimalState.Alimentando, StateTimer = 2f,
                Friendship = 240, Hunger = 85, FedToday = true,
                HasProductReady = true, ProductItemId = "ovo_comum",
                CanSwim = false, IsSkittish = true, SpriteKey = "Animals/Galinhas/galinha_branca.png", ColorVariant = "Branca",
                MaxHP = 18, HP = 18, Resistance = 0, DetectionRadius = 3.2f, FleeSpeedMultiplier = 2.05f,
                EggLayRequiredHours = 12f, EggLayTimerHours = 6f
            });
            Animals.Add(new AnimalData
            {
                Id = "anim_galinha_2", Name = "Pintadinha", Species = AnimalSpecies.Galinha, Biome = "Fazenda",
                X = 30.5f, Y = 12.2f, HomeX = 30f, HomeY = 12f, MoveSpeed = 1.75f,
                State = AnimalState.Caminhando, TargetX = 29f, TargetY = 13f, StateTimer = 3f,
                Friendship = 180, Hunger = 80, FedToday = true,
                HasProductReady = false, ProductItemId = "ovo_comum",
                CanSwim = false, IsSkittish = true, SpriteKey = "Animals/Galinhas/galinha_caipira.png", ColorVariant = "Carijó",
                MaxHP = 18, HP = 18, Resistance = 0, DetectionRadius = 3.2f, FleeSpeedMultiplier = 2.05f,
                EggLayRequiredHours = 12f, EggLayTimerHours = 8f
            });

            // 2. Patos (Swim in the Fazenda Creek & waddle along the wet banks!) — Lay Ovo de Pato (ovo_pato)
            Animals.Add(new AnimalData
            {
                Id = "anim_pato_1", Name = "Quá-Quá", Species = AnimalSpecies.Pato, Biome = "Fazenda",
                X = 31.0f, Y = 14f, HomeX = 31.0f, HomeY = 15f, MoveSpeed = 1.85f,
                State = AnimalState.Nadando, TargetX = 39f, TargetY = 17f, StateTimer = 4f,
                Friendship = 220, Hunger = 90, FedToday = true,
                HasProductReady = true, ProductItemId = "ovo_pato",
                CanSwim = true, IsSkittish = true, SpriteKey = "Animals/Patos/pato_real.png", ColorVariant = "Verde-Real",
                MaxHP = 22, HP = 22, Resistance = 1, DetectionRadius = 3.4f, FleeSpeedMultiplier = 2.0f,
                EggLayRequiredHours = 14f, EggLayTimerHours = 7f, HasWaterAccessToday = true, WasInWaterLastFrame = true
            });
            Animals.Add(new AnimalData
            {
                Id = "anim_pato_2", Name = "Bico-Dourado", Species = AnimalSpecies.Pato, Biome = "Fazenda",
                X = 34.5f, Y = 22f, HomeX = 35f, HomeY = 21f, MoveSpeed = 1.85f,
                State = AnimalState.Caminhando, TargetX = 36f, TargetY = 20f, StateTimer = 3f,
                Friendship = 150, Hunger = 75, FedToday = true,
                HasProductReady = false, ProductItemId = "ovo_pato",
                CanSwim = true, IsSkittish = true, SpriteKey = "Animals/Patos/pato_branco.png", ColorVariant = "Branco",
                MaxHP = 22, HP = 22, Resistance = 1, DetectionRadius = 3.4f, FleeSpeedMultiplier = 2.0f,
                EggLayRequiredHours = 14f, EggLayTimerHours = 9f, HasWaterAccessToday = true
            });

            // 3. Coelhos (Hop quickly through the western/southern meadows, Vila green edges & Dense Amazonian Forest!)
            Animals.Add(new AnimalData
            {
                Id = "anim_floresta_coelho_1", Name = "Saltador da Mata", Species = AnimalSpecies.Coelho, Biome = "Floresta",
                X = 35f, Y = 18f, HomeX = 35f, HomeY = 18f, MoveSpeed = 2.4f,
                State = AnimalState.Caminhando, TargetX = 37f, TargetY = 17f, StateTimer = 2.5f,
                Friendship = 0, Hunger = 85, CanSwim = false, IsSkittish = true,
                SpriteKey = "Animals/Coelhos/coelho_marrom.png", ColorVariant = "Silvestre",
                MaxHP = 15, HP = 15, Resistance = 0, DetectionRadius = 5.0f, FleeSpeedMultiplier = 2.25f
            });
            Animals.Add(new AnimalData
            {
                Id = "anim_floresta_coelho_2", Name = "Orelhinha", Species = AnimalSpecies.Coelho, Biome = "Floresta",
                X = 14f, Y = 17f, HomeX = 14f, HomeY = 17f, MoveSpeed = 2.4f,
                State = AnimalState.Alimentando, StateTimer = 3.0f,
                Friendship = 0, Hunger = 80, CanSwim = false, IsSkittish = true,
                SpriteKey = "Animals/Coelhos/coelho_cinza.png", ColorVariant = "Cinza",
                MaxHP = 15, HP = 15, Resistance = 0, DetectionRadius = 5.0f, FleeSpeedMultiplier = 2.25f
            });
            Animals.Add(new AnimalData
            {
                Id = "anim_floresta_paca_1", Name = "Paca Amazônica", Species = AnimalSpecies.Paca, Biome = "Floresta",
                X = 28f, Y = 19f, HomeX = 28f, HomeY = 19f, MoveSpeed = 2.15f,
                State = AnimalState.Caminhando, TargetX = 26f, TargetY = 18f, StateTimer = 3.0f,
                Friendship = 0, Hunger = 90, CanSwim = true, IsSkittish = true,
                SpriteKey = "Animals/Pacas/paca_nativa.png", ColorVariant = "Amazônica",
                MaxHP = 28, HP = 28, Resistance = 1, DetectionRadius = 5.2f, FleeSpeedMultiplier = 2.10f
            });
            Animals.Add(new AnimalData
            {
                Id = "anim_floresta_paca_2", Name = "Pintada do Igarapé", Species = AnimalSpecies.Paca, Biome = "Floresta",
                X = 16f, Y = 20f, HomeX = 16f, HomeY = 20f, MoveSpeed = 2.15f,
                State = AnimalState.Descansando, StateTimer = 3.5f,
                Friendship = 0, Hunger = 85, CanSwim = true, IsSkittish = true,
                SpriteKey = "Animals/Pacas/paca_pintada.png", ColorVariant = "Pintada",
                MaxHP = 28, HP = 28, Resistance = 1, DetectionRadius = 5.2f, FleeSpeedMultiplier = 2.10f
            });
            Animals.Add(new AnimalData
            {
                Id = "anim_floresta_pato_1", Name = "Marreco do Igarapé", Species = AnimalSpecies.Pato, Biome = "Floresta",
                X = 24f, Y = 14f, HomeX = 24f, HomeY = 14f, MoveSpeed = 1.90f,
                State = AnimalState.Nadando, TargetX = 24f, TargetY = 16f, StateTimer = 4.0f,
                Friendship = 0, Hunger = 85, CanSwim = true, IsSkittish = true,
                SpriteKey = "Animals/Patos/pato_silvestre.png", ColorVariant = "Silvestre",
                MaxHP = 22, HP = 22, Resistance = 1, DetectionRadius = 4.5f, FleeSpeedMultiplier = 2.0f, HasWaterAccessToday = true
            });

            // Fauna Silvestre Amazônica independente na Floresta Antiga do Templo Asteca ("Floresta_Templo")
            EnsureTempleForestAnimals();

            Animals.Add(new AnimalData
            {
                Id = "anim_coelho_1", Name = "Algodão", Species = AnimalSpecies.Coelho, Biome = "Fazenda",
                X = 11f, Y = 23f, HomeX = 12f, HomeY = 23f, MoveSpeed = 2.65f,
                State = AnimalState.Caminhando, TargetX = 14f, TargetY = 24f, StateTimer = 2.5f,
                Friendship = 120, Hunger = 70, FedToday = false,
                HasProductReady = false, ProductItemId = null,
                CanSwim = false, IsSkittish = true, IsWildControlled = true, SpriteKey = "Animals/Coelhos/coelho_branco.png", ColorVariant = "Branco",
                MaxHP = 15, HP = 15, Resistance = 0, DetectionRadius = 4.2f, FleeSpeedMultiplier = 2.25f
            });
            Animals.Add(new AnimalData
            {
                Id = "anim_coelho_2", Name = "Canela", Species = AnimalSpecies.Coelho, Biome = "Vila",
                X = 18f, Y = 33f, HomeX = 18f, HomeY = 33f, MoveSpeed = 2.65f,
                State = AnimalState.Alimentando, StateTimer = 2f,
                Friendship = 140, Hunger = 80, FedToday = false,
                HasProductReady = false, ProductItemId = null,
                CanSwim = false, IsSkittish = true, IsWildControlled = true, SpriteKey = "Animals/Coelhos/coelho_marrom.png", ColorVariant = "Canela",
                MaxHP = 15, HP = 15, Resistance = 0, DetectionRadius = 4.2f, FleeSpeedMultiplier = 2.25f
            });

            // 4. Pacas (Typical Brazilian nocturnal/crepuscular rodent near woods & mountain streams!)
            Animals.Add(new AnimalData
            {
                Id = "anim_paca_1", Name = "Paca-da-Mata", Species = AnimalSpecies.Paca, Biome = "Fazenda",
                X = 41f, Y = 28f, HomeX = 41f, HomeY = 28f, MoveSpeed = 2.45f,
                State = AnimalState.Parado, StateTimer = 3f,
                Friendship = 90, Hunger = 75, FedToday = false,
                HasProductReady = false, ProductItemId = null,
                CanSwim = true, IsSkittish = true, IsWildControlled = true, SpriteKey = "Animals/Pacas/paca_pintada.png", ColorVariant = "Pintada",
                MaxHP = 30, HP = 30, Resistance = 2, DetectionRadius = 5.0f, FleeSpeedMultiplier = 2.15f
            });
            Animals.Add(new AnimalData
            {
                Id = "anim_paca_2", Name = "Paca-Serrana", Species = AnimalSpecies.Paca, Biome = "Montanha",
                X = 17f, Y = 18f, HomeX = 17f, HomeY = 18f, MoveSpeed = 2.45f,
                State = AnimalState.Caminhando, TargetX = 19f, TargetY = 19f, StateTimer = 3f,
                Friendship = 100, Hunger = 80, FedToday = false,
                HasProductReady = false, ProductItemId = null,
                CanSwim = true, IsSkittish = true, IsWildControlled = true, SpriteKey = "Animals/Pacas/paca_pintada.png", ColorVariant = "Pintada",
                MaxHP = 30, HP = 30, Resistance = 2, DetectionRadius = 5.0f, FleeSpeedMultiplier = 2.15f
            });

            // 5. Jacarés Amazônicos (Predadores aquáticos territoriais em rios, lagos e igarapés!)
            Animals.Add(new AnimalData
            {
                Id = "anim_jacare_fazenda", Name = "Jacaré do Córrego", Species = AnimalSpecies.Jacare, Biome = "Fazenda",
                X = 36f, Y = 21f, HomeX = 36f, HomeY = 21f, MoveSpeed = 1.65f,
                State = AnimalState.Nadando, TargetX = 36f, TargetY = 24f, StateTimer = 4.0f,
                CanSwim = true, IsSkittish = false, IsWildControlled = true, IsSubmerged = true,
                SpriteKey = "Animals/Jacares/jacare.png", ColorVariant = "Amazônico",
                MaxHP = 55, HP = 55, Resistance = 3, DetectionRadius = 4.2f, FleeSpeedMultiplier = 1.45f
            });
            Animals.Add(new AnimalData
            {
                Id = "anim_jacare_floresta", Name = "Jacaré-Açu da Mata", Species = AnimalSpecies.Jacare, Biome = "Floresta",
                X = 25f, Y = 17f, HomeX = 25f, HomeY = 17f, MoveSpeed = 1.85f,
                State = AnimalState.Nadando, TargetX = 25f, TargetY = 21f, StateTimer = 4.0f,
                CanSwim = true, IsSkittish = false, IsWildControlled = true, IsSubmerged = true,
                SpriteKey = "Animals/Jacares/jacare.png", ColorVariant = "Açu",
                MaxHP = 65, HP = 65, Resistance = 4, DetectionRadius = 4.8f, FleeSpeedMultiplier = 1.55f
            });
            Animals.Add(new AnimalData
            {
                Id = "anim_jacare_vila", Name = "Jacaré do Rio Yacanto", Species = AnimalSpecies.Jacare, Biome = "Vila",
                X = 82f, Y = 36f, HomeX = 82f, HomeY = 36f, MoveSpeed = 1.60f,
                State = AnimalState.Nadando, TargetX = 82f, TargetY = 42f, StateTimer = 4.5f,
                CanSwim = true, IsSkittish = false, IsWildControlled = true, IsSubmerged = true,
                SpriteKey = "Animals/Jacares/jacare.png", ColorVariant = "Rio",
                MaxHP = 55, HP = 55, Resistance = 3, DetectionRadius = 4.0f, FleeSpeedMultiplier = 1.40f
            });

            // Assign balanced Male/Female sexes, default growth rules & exact tile-center alignment!
            for (int i = 0; i < Animals.Count; i++)
            {
                Animals[i].Sex = (i % 2 == 0) ? AnimalSex.Female : AnimalSex.Male;
                Animals[i].GrowthRequiredDays = 5;
                Animals[i].OwnershipState = AnimalOwnershipState.Wild;
                AnimalAI.SnapToTileCenter(Animals[i]);
                Animals[i].HomeX = Animals[i].X;
                Animals[i].HomeY = Animals[i].Y;
            }
        }

        public void AlignAllAnimalsToGrid(WorldManager world, ResourceSystem resources)
        {
            if (Animals == null) return;
            for (int i = 0; i < Animals.Count; i++)
            {
                AnimalData a = Animals[i];
                if (a == null || a.IsDeadAndRemoved) continue;
                bool invalidTile = world != null && !AnimalAI.IsValidAnimalTile(a, (int)Math.Round(a.X), (int)Math.Round(a.Y), world, resources);
                if (invalidTile || a.IsTrappedInSnare || a.State == AnimalState.Parado || a.State == AnimalState.Alimentando
                    || a.State == AnimalState.Descansando || a.State == AnimalState.Dormindo || a.State == AnimalState.Escondido)
                {
                    AnimalAI.SnapToNearestValidTileCenter(a, world, resources);
                }
            }
        }

        private readonly Random _lifeRng = new Random();

        public static bool IsCompatibleVegetable(string itemId)
        {
            if (string.IsNullOrEmpty(itemId)) return false;
            return itemId == "nabo" || itemId == "tomate" || itemId == "milho" || itemId == "abobora"
                || itemId == "manga" || itemId == "jabuticaba" || itemId == "coco";
        }

        public static float GetDomesticationChance(AnimalSpecies sp, int pecuariaLevel)
        {
            float baseChance = sp == AnimalSpecies.Galinha ? 0.42f
                : (sp == AnimalSpecies.Pato ? 0.36f
                : (sp == AnimalSpecies.Coelho ? 0.30f : 0.20f)); // Paca is harder!
            return Math.Min(0.95f, baseChance + Math.Max(1, pecuariaLevel) * 0.055f);
        }

        public static float GetBreedingSuccessChance(int pecuariaLevel)
        {
            return Math.Min(0.85f, 0.20f + Math.Max(1, pecuariaLevel) * 0.065f);
        }

        public bool TryPetOrDomesticate(AnimalData a, int pecuariaLevel, string currentDateLabel, out bool domesticatedNow, out bool awardXp, out string msg)
        {
            domesticatedNow = false;
            awardXp = false;
            msg = "";
            if (a == null || a.IsDeadAndRemoved) return false;
            if (a.Species == AnimalSpecies.Jacare)
            {
                msg = "Jacaré Amazônico é um predador selvagem e não pode ser domesticado!";
                return false;
            }
            if (a.OwnershipState == AnimalOwnershipState.Captured)
            {
                if (a.DomesticationCooldownTimer > 0f)
                {
                    msg = string.Format("{0} ainda está se acalmando. Aguarde {1:F0}s para acariciar novamente.", a.GetDisplayName(), Math.Ceiling(a.DomesticationCooldownTimer));
                    return false;
                }
                a.InteractionAnimTimer = 0.85f;
                a.DomesticationAttempts++;
                float chance = GetDomesticationChance(a.Species, pecuariaLevel);
                if (_lifeRng.NextDouble() < chance)
                {
                    a.OwnershipState = AnimalOwnershipState.Domesticated;
                    a.DomesticatedDateLabel = currentDateLabel ?? "";
                    a.Friendship = Math.Max(a.Friendship, 250);
                    a.IsSkittish = false;
                    domesticatedNow = true;
                    awardXp = true;
                    msg = string.Format("Sucesso! {0} ({1}) foi domesticado(a) e agora pertence a você!", a.GetDisplayName(), a.GetSpeciesLabel());
                    return true;
                }
                else
                {
                    a.DomesticationCooldownTimer = 3.5f;
                    a.Friendship = Math.Min(1000, a.Friendship + 30);
                    msg = string.Format("Você acariciou {0}, mas ainda está arisco(a) (Chance atual: {1:F0}%). Tente novamente em instantes!", a.GetDisplayName(), chance * 100f);
                    return true;
                }
            }

            a.InteractionAnimTimer = 0.7f;
            a.Friendship = Math.Min(1000, a.Friendship + 40);
            if (!a.PettedToday) { a.PettedToday = true; awardXp = true; }
            msg = string.Format("Você acariciou {0}! (Afeto: {1}%)", a.GetDisplayName(), a.Affection);
            return true;
        }

        public bool CallDomesticatedAnimals(string currentBiome, float playerX, float playerY, string heldItemId, out int calledCount, out string msg)
        {
            calledCount = 0;
            msg = "";
            if (!IsCompatibleVegetable(heldItemId))
            {
                msg = "Segure um vegetal ou fruta compatível (Nabo, Tomate, Milho, Abóbora, Manga, Jabuticaba, Coco) para chamar animais domesticados!";
                return false;
            }
            for (int i = 0; i < Animals.Count; i++)
            {
                AnimalData a = Animals[i];
                if (a.IsDeadAndRemoved || a.IsTrappedInSnare) continue;
                if (a.OwnershipState != AnimalOwnershipState.Domesticated) continue;
                if (!string.Equals(a.Biome, currentBiome, StringComparison.OrdinalIgnoreCase)) continue;

                float dx = playerX - a.X;
                float dy = playerY - a.Y;
                if (dx * dx + dy * dy <= 24f * 24f)
                {
                    a.IsFollowingPlayerCall = true;
                    a.FollowCallTimer = 9.0f;
                    a.TargetX = playerX;
                    a.TargetY = playerY;
                    a.State = AnimalState.Caminhando;
                    calledCount++;
                }
            }
            msg = calledCount > 0
                ? string.Format("Você chamou {0} animal(is) domesticado(s) com o alimento!", calledCount)
                : "Nenhum animal domesticado próximo neste mapa para responder ao chamado.";
            return calledCount > 0;
        }

        public bool TryFeedDomesticatedAnimal(AnimalData a, InventorySystem inv, string foodItemId, string currentDayKey, int pecuariaLevel, out bool pregnancyStarted, out bool awardXp, out string msg)
        {
            pregnancyStarted = false;
            awardXp = false;
            msg = "";
            if (a == null || inv == null || a.IsDeadAndRemoved) return false;
            if (!IsCompatibleVegetable(foodItemId))
            {
                msg = "Segure um vegetal ou fruta compatível para alimentar o animal.";
                return false;
            }
            if (inv.GetItemCount(foodItemId) <= 0)
            {
                msg = "Você não possui este alimento na mochila.";
                return false;
            }

            inv.RemoveItem(foodItemId, 1);
            a.Hunger = 100;
            a.State = AnimalState.Alimentando;
            a.StateTimer = 2.0f;
            a.InteractionAnimTimer = 0.75f;
            a.Friendship = Math.Min(1000, a.Friendship + 65);
            if (!string.Equals(a.LastFedDayKey, currentDayKey, StringComparison.OrdinalIgnoreCase))
            {
                a.LastFedDayKey = currentDayKey ?? "";
                a.FedToday = true;
                awardXp = true;
            }

            // Check breeding attempt if domesticated adult with nearby opposite-sex same-species domesticated mate!
            if (a.OwnershipState == AnimalOwnershipState.Domesticated && !a.IsBaby && !a.IsPregnant && a.BreedingCooldownDays <= 0)
            {
                AnimalData mate = FindCompatibleBreedingMate(a);
                if (mate != null)
                {
                    float breedChance = GetBreedingSuccessChance(pecuariaLevel);
                    if (_lifeRng.NextDouble() < breedChance)
                    {
                        AnimalData mother = (a.Sex == AnimalSex.Female) ? a : mate;
                        mother.IsPregnant = true;
                        mother.PregnancyDaysRemaining = 3;
                        mother.BreedingCooldownDays = 6;
                        mate.BreedingCooldownDays = 4;
                        pregnancyStarted = true;
                        awardXp = true;
                        msg = string.Format("Você alimentou {0}! Sucesso na reprodução: {1} está gestante (filhote nasce em 3 dias)!", a.GetDisplayName(), mother.GetDisplayName());
                        return true;
                    }
                    else
                    {
                        a.BreedingCooldownDays = 1;
                    }
                }
            }

            ItemDefinition fDef = inv.GetItemDef(foodItemId);
            msg = string.Format("Você alimentou {0} com {1}! (Fome: 100%)", a.GetDisplayName(), fDef != null ? fDef.Name : foodItemId);
            return true;
        }

        private AnimalData FindCompatibleBreedingMate(AnimalData a)
        {
            for (int i = 0; i < Animals.Count; i++)
            {
                AnimalData other = Animals[i];
                if (other == a || other.IsDeadAndRemoved || other.IsBaby || other.IsTrappedInSnare) continue;
                if (other.OwnershipState != AnimalOwnershipState.Domesticated) continue;
                if (other.Species != a.Species) continue;
                if (other.Sex == a.Sex) continue;
                if (other.IsPregnant || other.BreedingCooldownDays > 0) continue;
                if (!string.Equals(other.Biome, a.Biome, StringComparison.OrdinalIgnoreCase)) continue;
                float dx = other.X - a.X;
                float dy = other.Y - a.Y;
                if (dx * dx + dy * dy <= 7.5f * 7.5f) return other;
            }
            return null;
        }

        public void AdvanceDailyAnimalLifecycle(string currentDateLabel, out List<string> notifications)
        {
            notifications = new List<string>();
            List<AnimalData> newborns = new List<AnimalData>();

            for (int i = 0; i < Animals.Count; i++)
            {
                AnimalData a = Animals[i];
                if (a.IsDeadAndRemoved) continue;
                a.FedToday = false;
                a.PettedToday = false;
                if (a.BreedingCooldownDays > 0) a.BreedingCooldownDays--;

                if (a.IsBaby)
                {
                    a.GrowthDays++;
                    int req = a.GrowthRequiredDays > 0 ? a.GrowthRequiredDays : 5;
                    if (a.GrowthDays >= req)
                    {
                        a.IsBaby = false;
                        notifications.Add(string.Format("{0} ({1}) cresceu e atingiu a fase adulta!", a.GetDisplayName(), a.GetSpeciesLabel()));
                    }
                }

                if (a.IsPregnant)
                {
                    a.PregnancyDaysRemaining--;
                    if (a.PregnancyDaysRemaining <= 0)
                    {
                        a.IsPregnant = false;
                        int bx = (int)Math.Round(a.X) + 1;
                        int by = (int)Math.Round(a.Y);
                        AnimalData baby = new AnimalData
                        {
                            Id = "baby_" + a.Species.ToString().ToLowerInvariant() + "_" + Guid.NewGuid().ToString("N").Substring(0, 6),
                            Name = "Filhote de " + a.GetDisplayName(),
                            Species = a.Species,
                            Biome = a.Biome,
                            X = bx,
                            Y = by,
                            HomeX = (int)Math.Round(a.HomeX),
                            HomeY = (int)Math.Round(a.HomeY),
                            MoveSpeed = a.MoveSpeed * 0.85f,
                            State = AnimalState.Parado,
                            StateTimer = 2.0f,
                            CanSwim = a.CanSwim,
                            IsSkittish = false,
                            SpriteKey = a.SpriteKey,
                            ColorVariant = a.ColorVariant,
                            MaxHP = Math.Max(10, a.MaxHP / 2),
                            HP = Math.Max(10, a.MaxHP / 2),
                            OwnershipState = AnimalOwnershipState.Domesticated,
                            Sex = _lifeRng.Next(2) == 0 ? AnimalSex.Female : AnimalSex.Male,
                            IsBaby = true,
                            GrowthDays = 0,
                            GrowthRequiredDays = 5,
                            DomesticatedDateLabel = currentDateLabel ?? "",
                            Friendship = 250,
                            Hunger = 90
                        };
                        newborns.Add(baby);
                        notifications.Add(string.Format("Nascimento! {0} deu à luz um filhote de {1}!", a.GetDisplayName(), a.GetSpeciesLabel()));
                    }
                }
            }

            if (newborns.Count > 0)
                Animals.AddRange(newborns);
        }

        public void NormalizeAllAnimalSprites()
        {
            if (Animals == null) return;
            for (int i = 0; i < Animals.Count; i++)
                if (Animals[i] != null) Animals[i].NormalizeSpriteKey();
        }

        public void UpdateAll(
            float dt,
            float playerX,
            float playerY,
            float playerSpeed,
            string currentBiome,
            TimeSystem time,
            WorldManager world,
            ResourceSystem resources)
        {
            int dummyDmg; bool dummySnap;
            UpdateAll(dt, playerX, playerY, playerSpeed, currentBiome, time, world, resources, out dummyDmg, out dummySnap);
        }

        public void UpdateAll(
            float dt,
            float playerX,
            float playerY,
            float playerSpeed,
            string currentBiome,
            TimeSystem time,
            WorldManager world,
            ResourceSystem resources,
            out int jacareDamageToPlayer,
            out bool playJacareSnap)
        {
            jacareDamageToPlayer = 0;
            playJacareSnap = false;
            for (int i = 0; i < Animals.Count; i++)
            {
                AnimalData a = Animals[i];
                if (a.DomesticationCooldownTimer > 0f) a.DomesticationCooldownTimer = Math.Max(0f, a.DomesticationCooldownTimer - dt);
                if (a.AttackCooldown > 0f) a.AttackCooldown = Math.Max(0f, a.AttackCooldown - dt);
                if (a.IsTrappedInSnare)
                {
                    a.State = AnimalState.Parado;
                    a.AnimPhase += dt * 2f;
                    continue;
                }

                // Territorial Aquatic Jacare AI (grid-aligned aquatic tiles, dives, attacks player in threat range!)
                if (a.Species == AnimalSpecies.Jacare && !a.IsDeadAndRemoved && !a.IsDying)
                {
                    if (!string.Equals(a.Biome, currentBiome, StringComparison.OrdinalIgnoreCase)) continue;
                    a.AnimPhase += dt * 3f;
                    if (a.HitFlashTimer > 0f) a.HitFlashTimer = Math.Max(0f, a.HitFlashTimer - dt);
                    float dx = playerX - a.X;
                    float dy = playerY - a.Y;
                    float dist = (float)Math.Sqrt(dx * dx + dy * dy);
                    if (dist <= a.DetectionRadius)
                    {
                        a.IsSubmerged = false;
                        a.Facing = dx < 0f ? 2 : 3;
                        if (dist <= 1.35f && a.AttackCooldown <= 0f)
                        {
                            a.AttackCooldown = 1.65f;
                            a.State = AnimalState.Alimentando;
                            jacareDamageToPlayer += 14;
                            playJacareSnap = true;
                        }
                        else
                        {
                            a.State = AnimalState.Nadando;
                            if (a.ActiveWaypoint.X == int.MinValue && a.GridPath.Count == 0)
                                AnimalAI.SetGridDestination(a, (int)Math.Round(playerX), (int)Math.Round(playerY), world, resources);
                            AnimalAI.StepAlongGridPath(a, dt, a.MoveSpeed * 1.35f, world, resources, false);
                        }
                    }
                    else
                    {
                        a.StateTimer -= dt;
                        bool moving = (a.ActiveWaypoint.X != int.MinValue || a.GridPath.Count > 0);
                        if (moving)
                        {
                            a.State = AnimalState.Nadando;
                            if (!AnimalAI.StepAlongGridPath(a, dt, a.MoveSpeed * 0.65f, world, resources, a.StateTimer <= 0f))
                            {
                                AnimalAI.SnapToTileCenter(a);
                                a.IsSubmerged = true;
                                a.State = AnimalState.Descansando;
                                a.StateTimer = 3.0f + (float)_lifeRng.NextDouble() * 3.0f;
                            }
                        }
                        else if (a.StateTimer <= 0f)
                        {
                            a.IsSubmerged = false;
                            int hx = (int)Math.Round(a.HomeX);
                            int hy = (int)Math.Round(a.HomeY);
                            bool set = false;
                            for (int at = 0; at < 8 && !set; at++)
                                set = AnimalAI.SetGridDestination(a, hx + _lifeRng.Next(-3, 4), hy + _lifeRng.Next(-3, 4), world, resources);
                            a.State = set ? AnimalState.Nadando : AnimalState.Descansando;
                            a.StateTimer = 4.0f;
                        }
                        else
                        {
                            if (!a.IsAtTileCenter()) AnimalAI.SnapToTileCenter(a);
                            a.State = AnimalState.Descansando;
                        }
                    }
                    continue;
                }

                // Domesticated animal responding to player vegetable call (A* tile-center navigation, zero teleporting!)
                if (a.IsFollowingPlayerCall && string.Equals(a.Biome, currentBiome, StringComparison.OrdinalIgnoreCase))
                {
                    a.FollowCallTimer -= dt;
                    int ptx = (int)Math.Round(playerX);
                    int pty = (int)Math.Round(playerY);
                    float dist = (float)Math.Sqrt((ptx - a.X) * (ptx - a.X) + (pty - a.Y) * (pty - a.Y));
                    if ((dist <= 1.2f && a.IsAtTileCenter()) || a.FollowCallTimer <= 0f)
                    {
                        if (!a.IsAtTileCenter() && a.ActiveWaypoint.X != int.MinValue)
                            AnimalAI.StepAlongGridPath(a, dt, a.MoveSpeed * 1.15f, world, resources, true);
                        else
                        {
                            AnimalAI.SnapToTileCenter(a);
                            a.IsFollowingPlayerCall = false;
                            a.State = AnimalState.Parado;
                        }
                    }
                    else
                    {
                        if (a.ActiveWaypoint.X == int.MinValue && a.GridPath.Count == 0)
                        {
                            // Target an open adjacent tile center next to the player
                            int[,] adj = { { 1, 0 }, { -1, 0 }, { 0, 1 }, { 0, -1 }, { 0, 0 } };
                            bool routed = false;
                            for (int k = 0; k < adj.GetLength(0) && !routed; k++)
                                routed = AnimalAI.SetGridDestination(a, ptx + adj[k, 0], pty + adj[k, 1], world, resources);
                            if (!routed) { AnimalAI.SnapToTileCenter(a); a.IsFollowingPlayerCall = false; a.State = AnimalState.Parado; continue; }
                        }
                        a.State = AnimalState.Caminhando;
                        if (!AnimalAI.StepAlongGridPath(a, dt, a.MoveSpeed * 1.15f, world, resources, false))
                        {
                            AnimalAI.SnapToTileCenter(a);
                            a.IsFollowingPlayerCall = false;
                            a.State = AnimalState.Parado;
                        }
                    }
                    continue;
                }

                AnimalAI.UpdateAnimal(a, dt, playerX, playerY, playerSpeed, currentBiome, time, world, resources);
            }
        }

        public void AdvanceEggProductionHours(float deltaHours, WorldManager world)
        {
            if (deltaHours <= 0f) return;
            for (int i = 0; i < Animals.Count; i++)
            {
                AnimalData a = Animals[i];
                if (a.IsDying || a.IsDeadAndRemoved || a.HP <= 0) continue;
                if (a.Species != AnimalSpecies.Galinha && a.Species != AnimalSpecies.Pato) continue;
                if (string.IsNullOrEmpty(a.ProductItemId) || a.HasProductReady) continue;

                // Egg production requires animal to be fed (Hunger >= 45), healthy (!IsWounded), and for ducks water access
                if (a.Hunger < 45 || a.IsWounded) continue;
                if (a.Species == AnimalSpecies.Pato && !a.HasWaterAccessToday) continue;

                float req = a.EggLayRequiredHours > 1f ? a.EggLayRequiredHours : (a.Species == AnimalSpecies.Galinha ? 12f : 14f);
                a.EggLayTimerHours += deltaHours;
                if (a.EggLayTimerHours >= req)
                {
                    a.EggLayTimerHours = 0f;
                    a.HasProductReady = true;
                    a.EggLayAnimTimer = 1.4f;
                }
            }
        }

        public void OnNewDay()
        {
            foreach (AnimalData a in Animals)
            {
                if (a.IsDying || a.IsDeadAndRemoved || a.HP <= 0) continue;

                if (a.Species == AnimalSpecies.Galinha || a.Species == AnimalSpecies.Pato)
                {
                    if ((a.FedToday || a.Hunger >= 50) && !a.IsWounded)
                    {
                        a.HasProductReady = true;
                        a.EggLayTimerHours = 0f;
                        a.EggLayAnimTimer = 1.2f;
                    }
                }
                a.FedToday = false;
                a.PettedToday = false;
                a.Hunger = Math.Max(30, a.Hunger - 20);
            }
        }

        public AnimalData GetAnimalNear(string biome, float tx, float ty)
        {
            AnimalData best = null;
            float bestDist = 1.65f;
            foreach (AnimalData a in Animals)
            {
                if (a.IsDying || a.IsDeadAndRemoved || a.HP <= 0) continue;
                if (!string.Equals(a.Biome, biome, StringComparison.OrdinalIgnoreCase)) continue;
                float dx = a.X - tx;
                float dy = a.Y - ty;
                float d = (float)Math.Sqrt(dx * dx + dy * dy);
                if (d <= bestDist)
                {
                    bestDist = d;
                    best = a;
                }
            }
            return best;
        }

        public string InteractWithAnimal(AnimalData a, InventorySystem inv, out string soundToPlay)
        {
            soundToPlay = "harvest_pop.wav";
            if (a == null || a.IsDying || a.IsDeadAndRemoved)
                return "";

            a.InteractionAnimTimer = 0.6f;

            // 1. Collect Egg if ready (strictly respecting the 10-slot backpack capacity!)
            if (a.HasProductReady && !string.IsNullOrEmpty(a.ProductItemId))
            {
                ItemDefinition def = inv.GetItemDef(a.ProductItemId);
                string eggName = def != null ? def.Name : a.ProductItemId;
                if (!inv.CanFitItem(a.ProductItemId, 1))
                {
                    soundToPlay = "menu_click.wav";
                    return string.Format("Mochila cheia (20/20 espaços)! Libere espaço antes de coletar {0} de {1}.", eggName, a.GetDisplayName());
                }

                inv.AddItem(a.ProductItemId, 1);
                a.HasProductReady = false;
                a.Friendship = Math.Min(1000, a.Friendship + 35);
                soundToPlay = "coin_chime.wav";
                return string.Format("Você coletou 1x {0} fresco de {1}! (+Amizade)", eggName, a.GetDisplayName());
            }

            // 2. Feed if player is holding corn, turnip, fiber or tomato
            InventorySlot hand = inv.GetSelectedSlot();
            if (!hand.IsEmpty() && (hand.ItemId == "milho" || hand.ItemId == "nabo" || hand.ItemId == "fibra" || hand.ItemId == "tomate"))
            {
                inv.RemoveItem(hand.ItemId, 1);
                a.FedToday = true;
                a.Hunger = 100;
                if (a.IsWounded && a.HP < a.MaxHP)
                {
                    a.HP = Math.Min(a.MaxHP, a.HP + 6);
                    a.IsWounded = a.HP < a.MaxHP;
                }
                a.Friendship = Math.Min(1000, a.Friendship + 55);
                a.State = AnimalState.Alimentando;
                a.StateTimer = 2.5f;
                return string.Format("Você alimentou {0}! Ele está muito feliz e bem nutrido (+1 Coração).", a.GetDisplayName());
            }

            // 3. Pet / Carinho
            if (!a.PettedToday)
            {
                a.PettedToday = true;
                a.FedToday = true;
                a.Hunger = Math.Min(100, a.Hunger + 25);
                a.Friendship = Math.Min(1000, a.Friendship + 30);
                return string.Format("Você fez carinho em {0} ({1}♥). Alimente com milho ou fibra para produzir ovos!",
                    a.GetDisplayName(), a.GetHearts());
            }

            return string.Format("{0} ({1}♥) está aproveitando o dia na {2}.", a.GetDisplayName(), a.GetHearts(), a.Biome);
        }

        public void RenameAnimal(AnimalData a, string newName)
        {
            if (a == null || string.IsNullOrWhiteSpace(newName)) return;
            a.CustomName = newName.Trim();
        }

        /// <summary>
        /// Garante que a Floresta Antiga do Templo Asteca ("Floresta_Templo") possua fauna silvestre rica
        /// tanto em partidas novas quanto ao carregar saves antigos!
        /// </summary>
        public void EnsureTempleForestAnimals()
        {
            int count = 0;
            for (int i = 0; i < Animals.Count; i++)
                if (string.Equals(Animals[i].Biome, "Floresta_Templo", StringComparison.OrdinalIgnoreCase))
                    count++;
            if (count >= 5) return;

            Animals.Add(new AnimalData
            {
                Id = "anim_templo_paca_1", Name = "Paca da Mata Antiga", Species = AnimalSpecies.Paca, Biome = "Floresta_Templo",
                X = 10f, Y = 18f, HomeX = 10f, HomeY = 18f, MoveSpeed = 2.10f,
                State = AnimalState.Caminhando, TargetX = 13f, TargetY = 19f, StateTimer = 3.0f,
                Friendship = 0, Hunger = 88, CanSwim = true, IsSkittish = true,
                SpriteKey = "Animals/Pacas/paca_nativa.png", ColorVariant = "Amazônica",
                MaxHP = 28, HP = 28, Resistance = 1, DetectionRadius = 5.0f, FleeSpeedMultiplier = 2.05f
            });
            Animals.Add(new AnimalData
            {
                Id = "anim_templo_paca_2", Name = "Cutia das Ruínas", Species = AnimalSpecies.Paca, Biome = "Floresta_Templo",
                X = 30f, Y = 16f, HomeX = 30f, HomeY = 16f, MoveSpeed = 2.15f,
                State = AnimalState.Alimentando, TargetX = 28f, TargetY = 18f, StateTimer = 3.2f,
                Friendship = 0, Hunger = 85, CanSwim = true, IsSkittish = true,
                SpriteKey = "Animals/Pacas/paca_pintada.png", ColorVariant = "Pintada",
                MaxHP = 28, HP = 28, Resistance = 1, DetectionRadius = 5.0f, FleeSpeedMultiplier = 2.10f
            });
            Animals.Add(new AnimalData
            {
                Id = "anim_templo_coelho_1", Name = "Saltador do Templo", Species = AnimalSpecies.Coelho, Biome = "Floresta_Templo",
                X = 15f, Y = 17f, HomeX = 15f, HomeY = 17f, MoveSpeed = 2.40f,
                State = AnimalState.Caminhando, TargetX = 18f, TargetY = 18f, StateTimer = 2.6f,
                Friendship = 0, Hunger = 82, CanSwim = false, IsSkittish = true,
                SpriteKey = "Animals/Coelhos/coelho_marrom.png", ColorVariant = "Silvestre",
                MaxHP = 15, HP = 15, Resistance = 0, DetectionRadius = 4.8f, FleeSpeedMultiplier = 2.20f
            });
            Animals.Add(new AnimalData
            {
                Id = "anim_templo_coelho_2", Name = "Coelho da Trilha", Species = AnimalSpecies.Coelho, Biome = "Floresta_Templo",
                X = 26f, Y = 19f, HomeX = 26f, HomeY = 19f, MoveSpeed = 2.35f,
                State = AnimalState.Descansando, StateTimer = 3.0f,
                Friendship = 0, Hunger = 80, CanSwim = false, IsSkittish = true,
                SpriteKey = "Animals/Coelhos/coelho_cinza.png", ColorVariant = "Cinza",
                MaxHP = 15, HP = 15, Resistance = 0, DetectionRadius = 4.8f, FleeSpeedMultiplier = 2.20f
            });
            Animals.Add(new AnimalData
            {
                Id = "anim_templo_pato_1", Name = "Marreco das Pedras", Species = AnimalSpecies.Pato, Biome = "Floresta_Templo",
                X = 35f, Y = 18f, HomeX = 35f, HomeY = 18f, MoveSpeed = 1.90f,
                State = AnimalState.Nadando, TargetX = 35f, TargetY = 15f, StateTimer = 3.8f,
                Friendship = 0, Hunger = 85, CanSwim = true, IsSkittish = true,
                SpriteKey = "Animals/Patos/pato_silvestre.png", ColorVariant = "Silvestre",
                MaxHP = 22, HP = 22, Resistance = 1, DetectionRadius = 4.5f, FleeSpeedMultiplier = 2.0f, HasWaterAccessToday = true
            });
            Animals.Add(new AnimalData
            {
                Id = "anim_templo_paca_3", Name = "Paca do Bosque Sul", Species = AnimalSpecies.Paca, Biome = "Floresta_Templo",
                X = 18f, Y = 24f, HomeX = 18f, HomeY = 24f, MoveSpeed = 2.15f,
                State = AnimalState.Caminhando, TargetX = 22f, TargetY = 25f, StateTimer = 3.4f,
                Friendship = 0, Hunger = 86, CanSwim = true, IsSkittish = true,
                SpriteKey = "Animals/Pacas/paca_nativa.png", ColorVariant = "Amazônica",
                MaxHP = 28, HP = 28, Resistance = 1, DetectionRadius = 5.0f, FleeSpeedMultiplier = 2.05f
            });
            Animals.Add(new AnimalData
            {
                Id = "anim_templo_coelho_3", Name = "Coelho da Clareira", Species = AnimalSpecies.Coelho, Biome = "Floresta_Templo",
                X = 28f, Y = 12f, HomeX = 28f, HomeY = 12f, MoveSpeed = 2.40f,
                State = AnimalState.Caminhando, TargetX = 31f, TargetY = 13f, StateTimer = 2.8f,
                Friendship = 0, Hunger = 84, CanSwim = false, IsSkittish = true,
                SpriteKey = "Animals/Coelhos/coelho_marrom.png", ColorVariant = "Silvestre",
                MaxHP = 15, HP = 15, Resistance = 0, DetectionRadius = 4.8f, FleeSpeedMultiplier = 2.20f
            });
        }
    }
}
