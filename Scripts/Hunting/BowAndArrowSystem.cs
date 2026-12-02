using System;
using System.Collections.Generic;
using VilaYacanto.Animals;
using VilaYacanto.Combat;
using VilaYacanto.Inventory;
using VilaYacanto.Resources;
using VilaYacanto.World;

namespace VilaYacanto.Hunting
{
    [Serializable]
    public class ArrowProjectile
    {
        public string Biome { get; set; }
        public float X { get; set; }
        public float Y { get; set; }
        public float DirX { get; set; }
        public float DirY { get; set; }
        public float SpeedTilesPerSec { get; set; }
        public float DistanceTraveled { get; set; }
        public float MaxRangeTiles { get; set; }
        public int Damage { get; set; }
        public float AngleRad { get; set; }
        public bool IsActive { get; set; }
    }

    [Serializable]
    public class GroundedArrow
    {
        public string Biome { get; set; }
        public float X { get; set; }
        public float Y { get; set; }
        public float AngleRad { get; set; }
        public float RemainingLifeSeconds { get; set; }
    }

    [Serializable]
    public class DroppedHuntingItem
    {
        public string Biome { get; set; }
        public string ItemId { get; set; }
        public int Quantity { get; set; }
        public float X { get; set; }
        public float Y { get; set; }
        public float BobPhase { get; set; }
    }

    public class BowHitResult
    {
        public AnimalData HitAnimal { get; set; }
        public NocturnalCreature HitCreature { get; set; }
        public int DamageApplied { get; set; }
        public bool KilledAnimal { get; set; }
        public bool KilledCreature { get; set; }
        public bool HitObstacle { get; set; }
        public float ImpactX { get; set; }
        public float ImpactY { get; set; }
    }

    public class BowAndArrowSystem
    {
        public bool IsDrawingBow { get; private set; }
        public float BowChargeProgress { get; private set; } // 0..1
        public float AimAngleRad { get; private set; }
        public string ActiveBowItemId { get; private set; }

        public List<ArrowProjectile> ActiveProjectiles { get; private set; }
        public List<GroundedArrow> GroundedArrows { get; private set; }
        public List<DroppedHuntingItem> DroppedLoot { get; private set; }

        public BowAndArrowSystem()
        {
            ActiveProjectiles = new List<ArrowProjectile>();
            GroundedArrows = new List<GroundedArrow>();
            DroppedLoot = new List<DroppedHuntingItem>();
        }

        public static bool IsBowItem(string itemId)
        {
            return string.Equals(itemId, "tool_arco_simples", StringComparison.OrdinalIgnoreCase)
                || string.Equals(itemId, "tool_arco_reforcado", StringComparison.OrdinalIgnoreCase)
                || string.Equals(itemId, "tool_arco_avancado", StringComparison.OrdinalIgnoreCase);
        }

        public static string PickBestArrowId(InventorySystem inv)
        {
            if (inv == null) return null;
            if (inv.GetItemCount("item_flecha_avancada") > 0) return "item_flecha_avancada";
            if (inv.GetItemCount("item_flecha_reforcada") > 0) return "item_flecha_reforcada";
            if (inv.GetItemCount("item_flecha") > 0) return "item_flecha";
            return null;
        }

        public static int GetTotalArrowCount(InventorySystem inv)
        {
            if (inv == null) return 0;
            return inv.GetItemCount("item_flecha") + inv.GetItemCount("item_flecha_reforcada") + inv.GetItemCount("item_flecha_avancada");
        }

        public bool StartDrawingBow(string bowItemId, InventorySystem inv, float playerX, float playerY, float targetWorldX, float targetWorldY, out string statusMsg)
        {
            if (!IsBowItem(bowItemId))
            {
                statusMsg = "";
                return false;
            }

            if (!InventorySlot.InfiniteDurabilityActive && GetTotalArrowCount(inv) <= 0)
            {
                IsDrawingBow = false;
                BowChargeProgress = 0f;
                statusMsg = "Sem flechas na mochila! Fabrique Flechas de Caça [C] antes de disparar o arco.";
                return false;
            }
            // Verifica se o arco equipado está quebrado (durabilidade == 0)!
            InventorySlot selBow = inv.GetSelectedSlot();
            if (selBow != null && IsBowItem(selBow.ItemId) && selBow.IsBroken())
            {
                IsDrawingBow = false;
                BowChargeProgress = 0f;
                statusMsg = "Seu arco está quebrado (0 durabilidade)! Repare na Forja ou fabrique um novo.";
                return false;
            }

            ActiveBowItemId = bowItemId;
            IsDrawingBow = true;
            BowChargeProgress = 0.15f;
            UpdateAimDirection(playerX, playerY, targetWorldX, targetWorldY);
            statusMsg = "Puxando a corda do arco... Mire com o mouse e solte para disparar!";
            return true;
        }

        public void UpdateAimDirection(float playerX, float playerY, float targetWorldX, float targetWorldY)
        {
            float dx = targetWorldX - playerX;
            float dy = targetWorldY - playerY;
            if (Math.Abs(dx) < 0.001f && Math.Abs(dy) < 0.001f)
                dx = 1f;
            AimAngleRad = (float)Math.Atan2(dy, dx);
        }

        public void UpdateBowCharge(float dt)
        {
            if (!IsDrawingBow) return;
            float chargeRate = string.Equals(ActiveBowItemId, "tool_arco_reforcado", StringComparison.OrdinalIgnoreCase) ? 1.85f : 1.45f;
            BowChargeProgress = Math.Min(1.0f, BowChargeProgress + dt * chargeRate);
        }

        public void CancelBowDraw()
        {
            IsDrawingBow = false;
            BowChargeProgress = 0f;
        }

        /// <summary>
        /// Single-tap mobile bow shot: aims directly along the real vector from player to target,
        /// consumes 1 arrow, and launches a genuine ArrowProjectile (real trajectory & collision, zero auto-homing!).
        /// </summary>
        public float FireCooldownRemaining { get; private set; }
        public const float DefaultFireCooldown = 0.36f;

        public static float GetMaxRangeForBow(string bowItemId)
        {
            if (string.Equals(bowItemId, "tool_arco_avancado", StringComparison.OrdinalIgnoreCase)) return 14.0f;
            return string.Equals(bowItemId, "tool_arco_reforcado", StringComparison.OrdinalIgnoreCase) ? 12.0f : 9.0f;
        }

        public bool IsTargetWithinRange(string bowItemId, float playerX, float playerY, float targetX, float targetY)
        {
            float dx = targetX - playerX;
            float dy = targetY - playerY;
            float maxR = GetMaxRangeForBow(bowItemId);
            return (dx * dx + dy * dy) <= maxR * maxR;
        }

        public ArrowProjectile FireTapShotAtTarget(
            string bowItemId,
            string biome,
            float playerX,
            float playerY,
            float targetWorldX,
            float targetWorldY,
            InventorySystem inv,
            out string statusMsg)
        {
            if (FireCooldownRemaining > 0f)
            {
                statusMsg = "Preparando a próxima flecha...";
                return null;
            }
            if (!IsTargetWithinRange(bowItemId, playerX, playerY, targetWorldX, targetWorldY))
            {
                statusMsg = "Alvo fora do alcance do arco! Aproxime-se um pouco mais.";
                return null;
            }
            if (!StartDrawingBow(bowItemId, inv, playerX, playerY, targetWorldX, targetWorldY, out statusMsg))
                return null;
            // Precisão máxima para disparos diretos no alvo selecionado
            BowChargeProgress = 1.0f;
            return ReleaseBowAndShoot(biome, playerX, playerY, targetWorldX, targetWorldY, inv, out statusMsg);
        }

        public ArrowProjectile ReleaseBowAndShoot(
            string biome,
            float playerX,
            float playerY,
            float targetWorldX,
            float targetWorldY,
            InventorySystem inv,
            out string statusMsg)
        {
            if (!IsDrawingBow)
            {
                statusMsg = "";
                return null;
            }

            UpdateAimDirection(playerX, playerY, targetWorldX, targetWorldY);
            float charge = Math.Max(0.25f, BowChargeProgress);
            string bowId = ActiveBowItemId;
            IsDrawingBow = false;
            BowChargeProgress = 0f;

            string arrowId = PickBestArrowId(inv);
            if (string.IsNullOrEmpty(arrowId))
            {
                if (InventorySlot.InfiniteDurabilityActive)
                    arrowId = "item_flecha";
                else
                {
                    statusMsg = "Sem flechas na mochila!";
                    return null;
                }
            }

            // Consome 1 durabilidade do arco equipado (se quebrado, impede disparo!)
            InventorySlot selBow = inv.GetSelectedSlot();
            if (selBow != null && IsBowItem(selBow.ItemId))
            {
                if (selBow.IsBroken())
                {
                    statusMsg = "Seu arco está quebrado (0 durabilidade)! Repare na Forja ou substitua.";
                    return null;
                }
                selBow.ConsumeDurability(1);
            }

            // Consume 1 arrow per shot (exceto quando o cheat INFINITO está ativo!)
            if (!InventorySlot.InfiniteDurabilityActive)
                inv.RemoveItem(arrowId, 1);

            bool isAdvanced = string.Equals(bowId, "tool_arco_avancado", StringComparison.OrdinalIgnoreCase);
            bool isReinforced = string.Equals(bowId, "tool_arco_reforcado", StringComparison.OrdinalIgnoreCase);
            float baseSpeed = isAdvanced ? 20.5f : (isReinforced ? 17.5f : 13.5f);
            float baseRange = isAdvanced ? 14.0f : (isReinforced ? 11.5f : 8.5f);
            int arrowBonus = arrowId == "item_flecha_avancada" ? 8 : (arrowId == "item_flecha_reforcada" ? 4 : 0);
            int baseDamage = (isAdvanced ? 22 : (isReinforced ? 16 : 10)) + arrowBonus;

            float dirX = (float)Math.Cos(AimAngleRad);
            float dirY = (float)Math.Sin(AimAngleRad);

            ArrowProjectile proj = new ArrowProjectile
            {
                Biome = biome,
                X = playerX + dirX * 0.45f,
                Y = playerY + dirY * 0.45f,
                DirX = dirX,
                DirY = dirY,
                SpeedTilesPerSec = baseSpeed * (0.65f + 0.35f * charge),
                DistanceTraveled = 0f,
                MaxRangeTiles = baseRange * (0.60f + 0.40f * charge),
                Damage = Math.Max(4, (int)Math.Round(baseDamage * (0.55f + 0.45f * charge))),
                AngleRad = AimAngleRad,
                IsActive = true
            };

            ActiveProjectiles.Add(proj);
            FireCooldownRemaining = DefaultFireCooldown;
            statusMsg = string.Format("Flecha disparada! ({0} flechas restantes na mochila)", inv.GetItemCount("item_flecha"));
            return proj;
        }

        public List<BowHitResult> UpdateProjectilesAndLoot(
            float dt,
            string currentBiome,
            WorldManager world,
            ResourceSystem resources,
            AnimalManager animals,
            Func<int, int, bool> isWallOrBuildingBlocked,
            NocturnalCreatureSystem creatures = null)
        {
            if (FireCooldownRemaining > 0f)
                FireCooldownRemaining = Math.Max(0f, FireCooldownRemaining - dt);

            List<BowHitResult> hits = new List<BowHitResult>();

            // 1. Update flying arrows with sub-stepping for accurate collision against trees, walls & animals
            for (int i = ActiveProjectiles.Count - 1; i >= 0; i--)
            {
                ArrowProjectile p = ActiveProjectiles[i];
                if (!p.IsActive)
                {
                    ActiveProjectiles.RemoveAt(i);
                    continue;
                }

                float totalStep = p.SpeedTilesPerSec * dt;
                int subSteps = Math.Max(1, (int)Math.Ceiling(totalStep / 0.22f));
                float subDist = totalStep / subSteps;

                for (int s = 0; s < subSteps; s++)
                {
                    p.X += p.DirX * subDist;
                    p.Y += p.DirY * subDist;
                    p.DistanceTraveled += subDist;

                    int tx = (int)Math.Round(p.X);
                    int ty = (int)Math.Round(p.Y);

                    // Check map bounds
                    if (tx < 0 || ty < 0 || tx >= world.GetBiomeWidth(p.Biome) || ty >= world.GetBiomeHeight(p.Biome))
                    {
                        p.IsActive = false;
                        break;
                    }

                    // Check obstacle collision (trees, rocks, walls, buildings — arrows NEVER pass through obstacles!)
                    bool hitTreeOrRock = false;
                    if (resources != null)
                    {
                        ResourceNode rn = resources.GetNodeAt(p.Biome, tx, ty);
                        if (rn != null && (rn.NodeType == ResourceNodeType.Tree || rn.NodeType == ResourceNodeType.Rock || rn.NodeType == ResourceNodeType.CopperRock))
                            hitTreeOrRock = true;
                    }
                    bool hitWall = (isWallOrBuildingBlocked != null && isWallOrBuildingBlocked(tx, ty))
                                || (!world.IsWaterTile(p.Biome, tx, ty) && world.IsTileBlocked(p.Biome, tx, ty));

                    if (hitTreeOrRock || hitWall)
                    {
                        p.IsActive = false;
                        // Spawn recoverable unbroken arrow stuck at the obstacle impact point!
                        if (!world.IsWaterTile(p.Biome, (int)Math.Round(p.X - p.DirX * 0.25f), (int)Math.Round(p.Y - p.DirY * 0.25f)))
                        {
                            GroundedArrows.Add(new GroundedArrow
                            {
                                Biome = p.Biome,
                                X = p.X - p.DirX * 0.25f,
                                Y = p.Y - p.DirY * 0.25f,
                                AngleRad = p.AngleRad,
                                RemainingLifeSeconds = 120f
                            });
                        }
                        hits.Add(new BowHitResult
                        {
                            HitObstacle = true,
                            ImpactX = p.X,
                            ImpactY = p.Y
                        });
                        break;
                    }

                    // Check animal hit collision
                    if (animals != null)
                    {
                        AnimalData hitAnimal = FindHitAnimal(p, animals);
                        if (hitAnimal != null)
                        {
                            int dmg = hitAnimal.ApplyArrowDamage(p.Damage, p.X - p.DirX, p.Y - p.DirY);
                            p.IsActive = false;
                            hits.Add(new BowHitResult
                            {
                                HitAnimal = hitAnimal,
                                DamageApplied = dmg,
                                KilledAnimal = (hitAnimal.HP <= 0 || hitAnimal.IsDying),
                                ImpactX = hitAnimal.X,
                                ImpactY = hitAnimal.Y
                            });
                            break;
                        }
                    }

                    // Check nocturnal creature hit collision (accurate hitbox + knockback + reaction!)
                    if (creatures != null)
                    {
                        NocturnalCreature hitCreature = FindHitCreature(p, creatures);
                        if (hitCreature != null)
                        {
                            bool killed;
                            creatures.DamageCreature(hitCreature, p.Damage, p.X - p.DirX, p.Y - p.DirY, out killed, 0.75f, world, resources);
                            p.IsActive = false;
                            hits.Add(new BowHitResult
                            {
                                HitCreature = hitCreature,
                                DamageApplied = p.Damage,
                                KilledCreature = killed,
                                ImpactX = hitCreature.X,
                                ImpactY = hitCreature.Y
                            });
                            break;
                        }
                    }

                    // Check max range reached -> arrow lands on ground and can be recovered if not in deep water!
                    if (p.DistanceTraveled >= p.MaxRangeTiles)
                    {
                        p.IsActive = false;
                        if (!world.IsWaterTile(p.Biome, tx, ty))
                        {
                            GroundedArrows.Add(new GroundedArrow
                            {
                                Biome = p.Biome,
                                X = p.X,
                                Y = p.Y,
                                AngleRad = p.AngleRad,
                                RemainingLifeSeconds = 120f
                            });
                        }
                        break;
                    }
                }

                if (!p.IsActive)
                    ActiveProjectiles.RemoveAt(i);
            }

            // 2. Check animals that finished their death animation -> generate species-specific loot drops once!
            if (animals != null)
            {
                for (int i = 0; i < animals.Animals.Count; i++)
                {
                    AnimalData a = animals.Animals[i];
                    if (a.IsDying && a.DeathAnimProgress >= 0.95f && !a.DropsGenerated)
                    {
                        List<AnimalLootDrop> drops = a.GenerateHuntingDropsOnce();
                        for (int d = 0; d < drops.Count; d++)
                        {
                            float offsetX = (d - (drops.Count - 1) * 0.5f) * 0.35f;
                            DroppedLoot.Add(new DroppedHuntingItem
                            {
                                Biome = a.Biome,
                                ItemId = drops[d].ItemId,
                                Quantity = drops[d].Quantity,
                                X = a.X + offsetX,
                                Y = a.Y + (d % 2 == 0 ? 0.12f : -0.12f),
                                BobPhase = d * 1.1f
                            });
                        }
                    }
                }
            }

            // 3. Update grounded arrows and loot bob phase
            for (int i = GroundedArrows.Count - 1; i >= 0; i--)
            {
                GroundedArrows[i].RemainingLifeSeconds -= dt;
                if (GroundedArrows[i].RemainingLifeSeconds <= 0f)
                    GroundedArrows.RemoveAt(i);
            }
            for (int i = 0; i < DroppedLoot.Count; i++)
            {
                DroppedLoot[i].BobPhase += dt * 3.5f;
            }

            return hits;
        }

        private static AnimalData FindHitAnimal(ArrowProjectile p, AnimalManager animals)
        {
            for (int i = 0; i < animals.Animals.Count; i++)
            {
                AnimalData a = animals.Animals[i];
                if (a.IsDying || a.IsDeadAndRemoved || a.HP <= 0) continue;
                if (!string.Equals(a.Biome, p.Biome, StringComparison.OrdinalIgnoreCase)) continue;

                float dx = a.X - p.X;
                float dy = a.Y - p.Y;
                if (dx * dx + dy * dy <= 0.88f * 0.88f)
                    return a;
            }
            return null;
        }

        private static NocturnalCreature FindHitCreature(ArrowProjectile p, NocturnalCreatureSystem creatures)
        {
            for (int i = 0; i < creatures.Creatures.Count; i++)
            {
                NocturnalCreature nc = creatures.Creatures[i];
                if (nc == null || nc.IsDead || nc.HP <= 0) continue;
                if (!string.Equals(nc.Biome, p.Biome, StringComparison.OrdinalIgnoreCase)) continue;

                float dx = nc.X - p.X;
                float dy = nc.Y - p.Y;
                if (dx * dx + dy * dy <= 0.90f * 0.90f)
                    return nc;
            }
            return null;
        }

        public bool TryCollectNearbyArrowsAndLoot(
            string currentBiome,
            float playerX,
            float playerY,
            InventorySystem inv,
            out string statusMsg)
        {
            statusMsg = "";
            bool collectedAny = false;
            List<string> collectedLabels = new List<string>();

            // 1. Recover grounded unbroken arrows within 1.55 tiles (strictly respecting the 10-slot backpack limit!)
            for (int i = GroundedArrows.Count - 1; i >= 0; i--)
            {
                GroundedArrow ga = GroundedArrows[i];
                if (!string.Equals(ga.Biome, currentBiome, StringComparison.OrdinalIgnoreCase)) continue;
                float dx = ga.X - playerX;
                float dy = ga.Y - playerY;
                if (dx * dx + dy * dy <= 1.55f * 1.55f)
                {
                    if (!inv.CanFitItem("item_flecha", 1))
                    {
                        statusMsg = "Mochila cheia (20/20 espaços)! Não foi possível recuperar a flecha do chão.";
                        continue;
                    }
                    inv.AddItem("item_flecha", 1);
                    GroundedArrows.RemoveAt(i);
                    collectedAny = true;
                    collectedLabels.Add("+1 Flecha recuperada");
                }
            }

            // 2. Collect hunting loot drops within 1.65 tiles (strictly respecting the 10-slot backpack limit!)
            for (int i = DroppedLoot.Count - 1; i >= 0; i--)
            {
                DroppedHuntingItem dl = DroppedLoot[i];
                if (!string.Equals(dl.Biome, currentBiome, StringComparison.OrdinalIgnoreCase)) continue;
                float dx = dl.X - playerX;
                float dy = dl.Y - playerY;
                if (dx * dx + dy * dy <= 1.65f * 1.65f)
                {
                    if (!inv.CanFitItem(dl.ItemId, dl.Quantity))
                    {
                        ItemDefinition fullDef = inv.GetItemDef(dl.ItemId);
                        statusMsg = string.Format("Mochila cheia (20/20 espaços)! Não foi possível coletar {0}.",
                            fullDef != null ? fullDef.Name : dl.ItemId);
                        continue;
                    }
                    inv.AddItem(dl.ItemId, dl.Quantity);
                    ItemDefinition def = inv.GetItemDef(dl.ItemId);
                    collectedLabels.Add(string.Format("+{0} {1}", dl.Quantity, def != null ? def.Name : dl.ItemId));
                    DroppedLoot.RemoveAt(i);
                    collectedAny = true;
                }
            }

            if (collectedAny)
                statusMsg = "Coletado: " + string.Join(", ", collectedLabels.ToArray());

            return collectedAny;
        }
    }
}
