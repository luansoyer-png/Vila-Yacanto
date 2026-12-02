using System;
using System.Collections.Generic;
using VilaYacanto.Resources;
using VilaYacanto.World;

namespace VilaYacanto.Animals
{
    public enum ToucanFlightState
    {
        Flying = 0,
        Landing = 1,
        Perching = 2,
        TakingOff = 3
    }

    public class FlyingToucan
    {
        public string Id { get; set; }
        public string Biome { get; set; }
        public float X { get; set; }
        public float Y { get; set; }
        public float Altitude { get; set; } // Visual height in pixels above ground (aerial layer, zero ground collision!)
        public float TargetX { get; set; }
        public float TargetY { get; set; }
        public float Speed { get; set; }
        public float StateTimer { get; set; }
        public float WingPhase { get; set; }
        public float CallCooldown { get; set; }
        public bool FacingLeft { get; set; }
        public ToucanFlightState State { get; set; }

        public string GetSpriteKey()
        {
            if (State == ToucanFlightState.Perching) return "Animals/Tucanos/tucano_perch.png";
            if (State == ToucanFlightState.TakingOff) return "Animals/Tucanos/tucano_takeoff.png";
            int frame = ((int)Math.Floor(WingPhase * 7.5f)) & 1;
            return frame == 0 ? "Animals/Tucanos/tucano_fly_0.png" : "Animals/Tucanos/tucano_fly_1.png";
        }
    }

    public enum JaguarPhase
    {
        Inactive = 0,
        Warning = 1,
        Stalking = 2,
        Chasing = 3,
        Attacking = 4,
        Fleeing = 5
    }

    [Serializable]
    public class JaguarEventState
    {
        public bool IsActive { get; set; }
        public string Biome { get; set; }
        public float X { get; set; }
        public float Y { get; set; }
        public int Facing { get; set; } // 2=Left, 3=Right
        public int HP { get; set; }
        public int MaxHP { get; set; }
        public int Phase { get; set; } // JaguarPhase
        public float PhaseTimer { get; set; }
        public float AttackCooldown { get; set; }
        public float AnimPhase { get; set; }
        public float HitFlashTimer { get; set; }
        public int LastEventTotalDay { get; set; }
        public int LastCheckedTotalDay { get; set; }
        public int MinCooldownDays { get; set; }
        public float SpawnChancePerEligibleDay { get; set; }

        public JaguarEventState()
        {
            IsActive = false;
            Biome = "Floresta";
            MaxHP = 65;
            HP = 65;
            Phase = (int)JaguarPhase.Inactive;
            LastEventTotalDay = -10;
            LastCheckedTotalDay = -1;
            MinCooldownDays = 3; // Never consecutive days!
            SpawnChancePerEligibleDay = 0.24f; // Rare & uncommon controlled probability
        }

        public string GetSpriteKey()
        {
            JaguarPhase p = (JaguarPhase)Phase;
            if (p == JaguarPhase.Attacking) return "Animals/Oncas/onca_attack.png";
            if (p == JaguarPhase.Chasing || p == JaguarPhase.Fleeing)
                return (((int)Math.Floor(AnimPhase * 9f)) & 1) == 0 ? "Animals/Oncas/onca_run_0.png" : "Animals/Oncas/onca_run_1.png";
            if (p == JaguarPhase.Stalking)
                return (((int)Math.Floor(AnimPhase * 4.5f)) & 1) == 0 ? "Animals/Oncas/onca_walk_0.png" : "Animals/Oncas/onca_walk_1.png";
            return "Animals/Oncas/onca_idle.png";
        }
    }

    public class AmazonianWildlifeSystem
    {
        public List<FlyingToucan> Toucans { get; private set; }
        public JaguarEventState Jaguar { get; set; }
        private readonly Random _rng = new Random();

        public AmazonianWildlifeSystem()
        {
            Toucans = new List<FlyingToucan>();
            Jaguar = new JaguarEventState();
            SeedToucans();
        }

        public void ResetForNewGame()
        {
            Jaguar = new JaguarEventState();
            SeedToucans();
        }

        public void SeedToucans()
        {
            Toucans.Clear();
            string[] biomes = { "Floresta", "Floresta", "Floresta_Templo", "Floresta_Templo", "Fazenda", "Vila" };
            for (int i = 0; i < biomes.Length; i++)
            {
                Toucans.Add(new FlyingToucan
                {
                    Id = "tucano_" + (i + 1),
                    Biome = biomes[i],
                    X = 8f + _rng.Next(6, 36),
                    Y = 6f + _rng.Next(4, 24),
                    Altitude = 56f + (float)_rng.NextDouble() * 34f,
                    TargetX = 12f + _rng.Next(4, 38),
                    TargetY = 8f + _rng.Next(4, 26),
                    Speed = 3.2f + (float)_rng.NextDouble() * 1.6f,
                    State = ToucanFlightState.Flying,
                    StateTimer = 3f + (float)_rng.NextDouble() * 5f,
                    CallCooldown = 7f + (float)_rng.NextDouble() * 14f
                });
            }
        }

        public bool UpdateToucans(float dt, string currentBiome, ResourceSystem resources, out bool playToucanCall)
        {
            playToucanCall = false;
            bool anyInBiome = false;
            for (int i = 0; i < Toucans.Count; i++)
            {
                FlyingToucan t = Toucans[i];
                if (!string.Equals(t.Biome, currentBiome, StringComparison.OrdinalIgnoreCase)) continue;
                anyInBiome = true;
                t.WingPhase += dt;
                t.StateTimer -= dt;
                t.CallCooldown -= dt;

                if (t.CallCooldown <= 0f)
                {
                    t.CallCooldown = 11f + (float)_rng.NextDouble() * 19f; // Non-predictable ambient interval
                    playToucanCall = true;
                }

                if (t.State == ToucanFlightState.Flying)
                {
                    float dx = t.TargetX - t.X;
                    float dy = t.TargetY - t.Y;
                    float dist = (float)Math.Sqrt(dx * dx + dy * dy);
                    if (dist < 0.7f || t.StateTimer <= 0f)
                    {
                        // Occasionally perch on a tree canopy in the current biome!
                        ResourceNode perchTree = PickRandomTree(resources, currentBiome);
                        if (perchTree != null && _rng.NextDouble() < 0.48)
                        {
                            t.TargetX = perchTree.X + 0.5f;
                            t.TargetY = perchTree.Y - 0.6f;
                            t.State = ToucanFlightState.Landing;
                            t.StateTimer = 2.5f;
                        }
                        else
                        {
                            t.TargetX = 4f + (float)_rng.NextDouble() * 44f;
                            t.TargetY = 4f + (float)_rng.NextDouble() * 28f;
                            t.StateTimer = 4f + (float)_rng.NextDouble() * 6f;
                        }
                    }
                    else
                    {
                        float vx = (dx / dist) * t.Speed;
                        float vy = (dy / dist) * t.Speed;
                        t.X += vx * dt;
                        t.Y += vy * dt;
                        t.FacingLeft = vx < -0.05f;
                        t.Altitude = 56f + (float)Math.Sin(t.WingPhase * 2.2f) * 8f;
                    }
                }
                else if (t.State == ToucanFlightState.Landing)
                {
                    float dx = t.TargetX - t.X;
                    float dy = t.TargetY - t.Y;
                    float dist = (float)Math.Sqrt(dx * dx + dy * dy);
                    if (dist < 0.35f || t.StateTimer <= 0f)
                    {
                        t.X = t.TargetX;
                        t.Y = t.TargetY;
                        t.Altitude = 36f;
                        t.State = ToucanFlightState.Perching;
                        t.StateTimer = 4.5f + (float)_rng.NextDouble() * 7.5f;
                    }
                    else
                    {
                        t.X += (dx / dist) * t.Speed * 0.75f * dt;
                        t.Y += (dy / dist) * t.Speed * 0.75f * dt;
                        t.FacingLeft = dx < 0f;
                        t.Altitude = Math.Max(36f, t.Altitude - 14f * dt);
                    }
                }
                else if (t.State == ToucanFlightState.Perching)
                {
                    if (t.StateTimer <= 0f)
                    {
                        t.State = ToucanFlightState.TakingOff;
                        t.StateTimer = 1.1f;
                        t.TargetX = 4f + (float)_rng.NextDouble() * 44f;
                        t.TargetY = 4f + (float)_rng.NextDouble() * 28f;
                    }
                }
                else if (t.State == ToucanFlightState.TakingOff)
                {
                    t.Altitude = Math.Min(64f, t.Altitude + 26f * dt);
                    t.X += (t.FacingLeft ? -1.8f : 1.8f) * dt;
                    t.Y -= 0.8f * dt;
                    if (t.StateTimer <= 0f)
                    {
                        t.State = ToucanFlightState.Flying;
                        t.StateTimer = 5f + (float)_rng.NextDouble() * 5f;
                    }
                }
            }
            return anyInBiome;
        }

        private ResourceNode PickRandomTree(ResourceSystem resources, string biome)
        {
            if (resources == null || resources.Nodes == null || resources.Nodes.Count == 0) return null;
            List<ResourceNode> candidates = new List<ResourceNode>();
            for (int i = 0; i < resources.Nodes.Count; i++)
            {
                ResourceNode n = resources.Nodes[i];
                if (n.NodeType == ResourceNodeType.Tree && string.Equals(n.Biome, biome, StringComparison.OrdinalIgnoreCase))
                    candidates.Add(n);
            }
            return candidates.Count > 0 ? candidates[_rng.Next(candidates.Count)] : null;
        }

        // =====================================================================
        // RARE JAGUAR (ONÇA-PINTADA) WORLD EVENT
        // =====================================================================
        public bool TryTriggerRareJaguarEvent(string currentBiome, int totalDay, float playerX, float playerY, out string warningMessage, bool forceTriggerForTest = false)
        {
            warningMessage = "";
            if (Jaguar == null) Jaguar = new JaguarEventState();
            if (Jaguar.IsActive) return false;
            bool isTempleForest = string.Equals(currentBiome, "Floresta_Templo", StringComparison.OrdinalIgnoreCase);
            bool isOtherForest = (currentBiome != null && currentBiome.StartsWith("Floresta", StringComparison.OrdinalIgnoreCase))
                              || string.Equals(currentBiome, "Montanha", StringComparison.OrdinalIgnoreCase);
            if (!isTempleForest && !isOtherForest)
                return false;

            if (!forceTriggerForTest)
            {
                if (isTempleForest)
                {
                    // Na Floresta Antiga do Templo Asteca a Onça-Pintada é guardiã frequente (aparece muito mais que nas outras florestas!)
                    if (totalDay <= Jaguar.LastCheckedTotalDay && Jaguar.LastEventTotalDay == totalDay) return false;
                    Jaguar.LastCheckedTotalDay = totalDay;
                    if (_rng.NextDouble() > 0.72) return false;
                }
                else
                {
                    if (totalDay <= Jaguar.LastCheckedTotalDay) return false;
                    Jaguar.LastCheckedTotalDay = totalDay;
                    if (totalDay - Jaguar.LastEventTotalDay < Jaguar.MinCooldownDays) return false;
                    if (_rng.NextDouble() > Jaguar.SpawnChancePerEligibleDay) return false;
                }
            }

            // Spawn at a fair distance on an exact tile center (9-12 tiles away) so player ALWAYS has reaction time!
            float angle = (float)(_rng.NextDouble() * Math.PI * 2.0);
            float sx = (float)Math.Round(Math.Max(4f, Math.Min(46f, playerX + (float)Math.Cos(angle) * 10.5f)));
            float sy = (float)Math.Round(Math.Max(4f, Math.Min(28f, playerY + (float)Math.Sin(angle) * 9.5f)));

            Jaguar.IsActive = true;
            Jaguar.Biome = currentBiome;
            Jaguar.X = sx;
            Jaguar.Y = sy;
            Jaguar.HP = Jaguar.MaxHP;
            Jaguar.Phase = (int)JaguarPhase.Warning;
            Jaguar.PhaseTimer = 3.2f; // 3.2 seconds warning roar before stalking/chasing!
            Jaguar.AttackCooldown = 0f;
            Jaguar.LastEventTotalDay = totalDay;

            warningMessage = "⚠ RUGIDO NA MATA! Uma Onça-Pintada rara apareceu na região — prepare seu Facão/Arco ou recue!";
            return true;
        }

        public bool UpdateJaguar(float dt, string currentBiome, float playerX, float playerY, WorldManager world, out int damageToPlayer, out bool playRoar, out string statusMsg)
        {
            damageToPlayer = 0;
            playRoar = false;
            statusMsg = "";
            if (Jaguar == null || !Jaguar.IsActive) return false;
            if (!string.Equals(Jaguar.Biome, currentBiome, StringComparison.OrdinalIgnoreCase))
            {
                // Player escaped to another biome -> event ends cleanly!
                Jaguar.IsActive = false;
                Jaguar.Phase = (int)JaguarPhase.Inactive;
                return false;
            }

            Jaguar.AnimPhase += dt;
            if (Jaguar.HitFlashTimer > 0f) Jaguar.HitFlashTimer = Math.Max(0f, Jaguar.HitFlashTimer - dt);
            if (Jaguar.AttackCooldown > 0f) Jaguar.AttackCooldown = Math.Max(0f, Jaguar.AttackCooldown - dt);
            Jaguar.PhaseTimer -= dt;

            float dx = playerX - Jaguar.X;
            float dy = playerY - Jaguar.Y;
            float dist = (float)Math.Sqrt(dx * dx + dy * dy);
            JaguarPhase phase = (JaguarPhase)Jaguar.Phase;

            if (phase == JaguarPhase.Warning)
            {
                Jaguar.Facing = dx < 0f ? 2 : 3;
                if (Jaguar.PhaseTimer <= 0f)
                {
                    Jaguar.Phase = (int)JaguarPhase.Stalking;
                    Jaguar.PhaseTimer = 4.5f;
                }
            }
            else if (phase == JaguarPhase.Stalking)
            {
                MoveJaguarStep(dt, dx, dy, dist, 1.95f, world);
                if (dist < 7.5f || Jaguar.PhaseTimer <= 0f)
                {
                    Jaguar.Phase = (int)JaguarPhase.Chasing;
                    Jaguar.PhaseTimer = 14.0f;
                    playRoar = true;
                }
            }
            else if (phase == JaguarPhase.Chasing || phase == JaguarPhase.Attacking)
            {
                if (dist <= 1.25f && Jaguar.AttackCooldown <= 0f)
                {
                    Jaguar.Phase = (int)JaguarPhase.Attacking;
                    Jaguar.AttackCooldown = 1.55f;
                    damageToPlayer = 18;
                    playRoar = true;
                    statusMsg = "A Onça-Pintada atacou você! (-18 Vida)";
                }
                else
                {
                    if (Jaguar.AttackCooldown < 1.1f) Jaguar.Phase = (int)JaguarPhase.Chasing;
                    MoveJaguarStep(dt, dx, dy, dist, 3.35f, world);
                }

                if (Jaguar.PhaseTimer <= 0f || dist > 18f)
                {
                    Jaguar.Phase = (int)JaguarPhase.Fleeing;
                    Jaguar.PhaseTimer = 4.0f;
                    statusMsg = "A Onça-Pintada recuou para o interior da floresta.";
                }
            }
            else if (phase == JaguarPhase.Fleeing)
            {
                MoveJaguarStep(dt, -dx, -dy, Math.Max(0.1f, dist), 4.2f, world);
                if (Jaguar.PhaseTimer <= 0f)
                {
                    Jaguar.IsActive = false;
                    Jaguar.Phase = (int)JaguarPhase.Inactive;
                }
            }
            return Jaguar.IsActive;
        }

        private void MoveJaguarStep(float dt, float dx, float dy, float dist, float speed, WorldManager world)
        {
            if (dist < 0.05f) return;
            float nx = Jaguar.X + (dx / dist) * speed * dt;
            float ny = Jaguar.Y + (dy / dist) * speed * dt;
            Jaguar.Facing = dx < 0f ? 2 : 3;
            int tx = (int)Math.Round(nx);
            int ty = (int)Math.Round(ny);
            if (world == null || (!world.IsTileBlocked(Jaguar.Biome, tx, ty) && !world.IsWaterTile(Jaguar.Biome, tx, ty)))
            {
                Jaguar.X = nx;
                Jaguar.Y = ny;
            }
        }

        public bool DamageJaguar(int amount, out bool fledOrDefeated, out string msg)
        {
            fledOrDefeated = false;
            msg = "";
            if (Jaguar == null || !Jaguar.IsActive) return false;
            Jaguar.HP = Math.Max(0, Jaguar.HP - Math.Max(1, amount));
            Jaguar.HitFlashTimer = 0.35f;
            if (Jaguar.HP <= Jaguar.MaxHP * 0.35f)
            {
                Jaguar.Phase = (int)JaguarPhase.Fleeing;
                Jaguar.PhaseTimer = 3.5f;
                fledOrDefeated = true;
                msg = Jaguar.HP <= 0
                    ? "Você afugentou a Onça-Pintada com sucesso e protegeu a região!"
                    : "A Onça-Pintada ficou ferida e fugiu para a mata!";
            }
            else
            {
                msg = string.Format("Você atingiu a Onça-Pintada! (-{0} HP • {1}/{2})", amount, Jaguar.HP, Jaguar.MaxHP);
            }
            return true;
        }
    }
}
