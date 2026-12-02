using System;
using System.Collections.Generic;
using System.Drawing;
using VilaYacanto.Crafting;
using VilaYacanto.Resources;
using VilaYacanto.Time;
using VilaYacanto.World;

namespace VilaYacanto.Combat
{
    public enum NocturnalCreatureType
    {
        SaciPerere = 0,
        Slime = 1,
        Anaconda = 2,
        Fantasma = 3
    }

    public enum CreatureAnimState
    {
        Idle = 0,
        Move = 1,
        Jump = 2,
        Fall = 3,
        PrepareAttack = 4,
        Attack = 5,
        Bite = 6,
        Teleport = 7,
        Hurt = 8,
        Dead = 9
    }

    public struct LightProtectionZone
    {
        public float TileX;
        public float TileY;
        public float RadiusTiles;
    }

    public class NocturnalCreature
    {
        public string Id;
        public NocturnalCreatureType Type;
        public string Biome;
        public string VariantKey; // e.g., "slime_verde_sheet.png", "slime_roxo_sheet.png", "slime_azul_sheet.png"
        public float X;
        public float Y;
        public float Vx;
        public float Vy;
        public float HomeX;
        public float HomeY;
        public float HitboxRadius;
        public int HP;
        public int MaxHP;
        public int ContactDamage;
        public float MoveSpeed;
        public bool FacingLeft;
        public bool IgnoresObstacles;
        public bool IsCamouflaged;
        public CreatureAnimState AnimState;
        public float AnimTimer;
        public float StateTimer;
        public float AttackCooldown;
        public float TeleportCooldown;
        public float HurtFlashTimer;
        public float JumpHeight;
        public float JumpVelocityZ;
        public bool IsDead;
        public float DeathTimer;
        public bool ReadyToRemove;

        public string GetSpriteSheetKey()
        {
            switch (Type)
            {
                case NocturnalCreatureType.SaciPerere: return "Creatures/saci_sheet.png";
                case NocturnalCreatureType.Slime: return "Creatures/" + (string.IsNullOrEmpty(VariantKey) ? "slime_verde_sheet.png" : VariantKey);
                case NocturnalCreatureType.Anaconda: return "Creatures/anaconda_sheet.png";
                case NocturnalCreatureType.Fantasma: return "Creatures/fantasma_sheet.png";
                default: return "Creatures/slime_verde_sheet.png";
            }
        }

        public int GetSheetFrameWidth() { return Type == NocturnalCreatureType.Anaconda ? 64 : 48; }
        public int GetSheetFrameHeight() { return 48; }

        public int GetSheetRow()
        {
            switch (Type)
            {
                case NocturnalCreatureType.SaciPerere:
                    switch (AnimState)
                    {
                        case CreatureAnimState.Idle: return 0;
                        case CreatureAnimState.Move: return 1;
                        case CreatureAnimState.Jump:
                        case CreatureAnimState.Fall: return 2;
                        case CreatureAnimState.PrepareAttack: return 3;
                        case CreatureAnimState.Attack: return 4;
                        case CreatureAnimState.Teleport: return 5;
                        case CreatureAnimState.Hurt: return 6;
                        case CreatureAnimState.Dead: return 7;
                        default: return 0;
                    }
                case NocturnalCreatureType.Slime:
                    switch (AnimState)
                    {
                        case CreatureAnimState.Idle:
                        case CreatureAnimState.Move: return 0;
                        case CreatureAnimState.Jump: return 1;
                        case CreatureAnimState.Fall: return 2;
                        case CreatureAnimState.PrepareAttack:
                        case CreatureAnimState.Attack: return 3;
                        case CreatureAnimState.Hurt: return 4;
                        case CreatureAnimState.Dead: return 5;
                        default: return 0;
                    }
                case NocturnalCreatureType.Anaconda:
                    switch (AnimState)
                    {
                        case CreatureAnimState.Idle:
                        case CreatureAnimState.Move: return 0;
                        case CreatureAnimState.PrepareAttack: return 1;
                        case CreatureAnimState.Attack: return 2;
                        case CreatureAnimState.Bite: return 3;
                        case CreatureAnimState.Hurt: return 4;
                        case CreatureAnimState.Dead: return 5;
                        default: return 0;
                    }
                case NocturnalCreatureType.Fantasma:
                    switch (AnimState)
                    {
                        case CreatureAnimState.Idle: return 0;
                        case CreatureAnimState.Move:
                        case CreatureAnimState.Teleport: return 1;
                        case CreatureAnimState.PrepareAttack: return 2;
                        case CreatureAnimState.Attack: return 3;
                        case CreatureAnimState.Hurt: return 4;
                        case CreatureAnimState.Dead: return 5;
                        default: return 0;
                    }
                default: return 0;
            }
        }

        public int GetSheetCol()
        {
            if (IsDead)
            {
                int idx = (int)(DeathTimer * 4.5f);
                return Math.Max(0, Math.Min(3, idx));
            }
            return ((int)(AnimTimer * 7.5f)) % 4;
        }
    }

    public class CreatureProjectile
    {
        public bool IsWhirlwind; // true = Saci Whirlwind (3 rows x 4 cols), false = Ghost Orb (1 row x 4 cols)
        public string Biome;
        public float X;
        public float Y;
        public float Vx;
        public float Vy;
        public float Radius;
        public int Damage;
        public float Life;
        public float MaxLife;
        public float AnimTimer;

        public int GetWhirlwindRow()
        {
            float elapsed = MaxLife - Life;
            if (elapsed < 0.35f) return 0; // Formação
            if (Life < 0.45f) return 2;    // Dissipação
            return 1;                      // Deslocamento
        }
    }

    /// <summary>
    /// Sistema completo das 4 criaturas noturnas (Saci-Pererê, Slimes, Anacondas, Fantasmas),
    /// geração controlada por horário/bioma, projéteis especiais e regra de proteção por iluminação
    /// (ativa na Fazenda, desativada na Floresta).
    /// </summary>
    public class NocturnalCreatureSystem
    {
        public const int MaxSimultaneousForestNight = 7;
        public const int MaxSimultaneousFarmNight = 2;
        public const int MaxSimultaneousForestDay = 1;
        public const float MinSpawnDistFromPlayer = 8.5f;

        public static bool IsForestBiome(string biome)
        {
            return !string.IsNullOrEmpty(biome) && biome.StartsWith("Floresta", StringComparison.OrdinalIgnoreCase);
        }

        public List<NocturnalCreature> Creatures { get; private set; }
        public List<CreatureProjectile> Projectiles { get; private set; }

        private readonly Random _rng = new Random();
        private float _spawnTimer = 2.0f;
        private int _nextId = 1;

        public NocturnalCreatureSystem()
        {
            Creatures = new List<NocturnalCreature>();
            Projectiles = new List<CreatureProjectile>();
        }

        public void ResetForNewGame()
        {
            Creatures.Clear();
            Projectiles.Clear();
            _spawnTimer = 2.5f;
        }

        public static bool IsNightTime(TimeSystem time)
        {
            if (time == null) return false;
            float h = time.GetNormalizedHour24();
            return h >= 18.0f || h < 6.0f;
        }

        /// <summary>
        /// Regra oficial de iluminação:
        /// - NA CIDADE (Vila) e NA FAZENDA: áreas iluminadas protegem contra criaturas hostis.
        /// - NAS FLORESTAS (todas as 5): iluminação ajuda na visibilidade, mas NÃO bloqueia criaturas!
        /// </summary>
        public static bool DoesLightProtectInBiome(string biome)
        {
            return string.Equals(biome, "Fazenda", StringComparison.OrdinalIgnoreCase)
                || string.Equals(biome, "Vila", StringComparison.OrdinalIgnoreCase);
        }

        public static List<LightProtectionZone> CollectActiveLightZones(
            string biome,
            MasonryAndPlacementSystem placed,
            float playerX,
            float playerY,
            bool playerHoldingTorch)
        {
            List<LightProtectionZone> zones = new List<LightProtectionZone>();
            if (placed != null && placed.PlacedObjects != null)
            {
                for (int i = 0; i < placed.PlacedObjects.Count; i++)
                {
                    PlacedObject po = placed.PlacedObjects[i];
                    if (!string.Equals(po.Biome, biome, StringComparison.OrdinalIgnoreCase)) continue;
                    if (po.StationType == ProductionStationType.Campfire && po.IsLit)
                        zones.Add(new LightProtectionZone { TileX = po.TileX, TileY = po.TileY, RadiusTiles = 4.6f });
                    else if (po.ItemId == "item_poste_tocha")
                        zones.Add(new LightProtectionZone { TileX = po.TileX, TileY = po.TileY, RadiusTiles = 3.6f });
                    else if (po.ItemId == "item_tocha")
                        zones.Add(new LightProtectionZone { TileX = po.TileX, TileY = po.TileY, RadiusTiles = 2.9f });
                    else if (po.ItemId == "item_poste" || po.ItemId == "item_luminaria")
                        zones.Add(new LightProtectionZone { TileX = po.TileX, TileY = po.TileY, RadiusTiles = 3.8f });
                }
            }
            if (playerHoldingTorch)
            {
                zones.Add(new LightProtectionZone { TileX = playerX, TileY = playerY, RadiusTiles = 2.6f });
            }
            return zones;
        }

        public static bool IsInsideLightProtection(string biome, float x, float y, List<LightProtectionZone> lightZones, out LightProtectionZone blockingZone)
        {
            blockingZone = default(LightProtectionZone);
            if (!DoesLightProtectInBiome(biome) || lightZones == null || lightZones.Count == 0)
                return false;

            for (int i = 0; i < lightZones.Count; i++)
            {
                LightProtectionZone z = lightZones[i];
                float dx = x - z.TileX;
                float dy = y - z.TileY;
                if (dx * dx + dy * dy <= z.RadiusTiles * z.RadiusTiles)
                {
                    blockingZone = z;
                    return true;
                }
            }
            return false;
        }

        public NocturnalCreature SpawnCreature(NocturnalCreatureType type, string biome, float x, float y)
        {
            NocturnalCreature c = new NocturnalCreature
            {
                Id = "nc_" + (_nextId++),
                Type = type,
                Biome = biome,
                X = x,
                Y = y,
                HomeX = x,
                HomeY = y,
                AnimState = CreatureAnimState.Idle,
                StateTimer = 1.0f,
                AttackCooldown = 1.4f,
                TeleportCooldown = 4.5f
            };

            switch (type)
            {
                case NocturnalCreatureType.SaciPerere:
                    c.MaxHP = 45; c.HP = 45; c.ContactDamage = 9; c.MoveSpeed = 3.35f; c.HitboxRadius = 0.45f;
                    break;
                case NocturnalCreatureType.Slime:
                    string[] slimeVars = { "slime_verde_sheet.png", "slime_roxo_sheet.png", "slime_azul_sheet.png" };
                    c.VariantKey = slimeVars[_rng.Next(slimeVars.Length)];
                    c.MaxHP = 35; c.HP = 35; c.ContactDamage = 8; c.MoveSpeed = 2.10f; c.HitboxRadius = 0.44f;
                    break;
                case NocturnalCreatureType.Anaconda:
                    c.MaxHP = 60; c.HP = 60; c.ContactDamage = 13; c.MoveSpeed = 2.45f; c.HitboxRadius = 0.60f;
                    c.IsCamouflaged = true;
                    break;
                case NocturnalCreatureType.Fantasma:
                    c.MaxHP = 40; c.HP = 40; c.ContactDamage = 10; c.MoveSpeed = 1.85f; c.HitboxRadius = 0.48f;
                    c.IgnoresObstacles = true;
                    break;
            }

            Creatures.Add(c);
            return c;
        }

        public bool DamageCreature(
            NocturnalCreature c,
            int damage,
            float srcX,
            float srcY,
            out bool killed,
            float knockbackTiles = 0.70f,
            WorldManager world = null,
            ResourceSystem resources = null)
        {
            killed = false;
            if (c == null || c.IsDead || damage <= 0) return false;
            c.HP = Math.Max(0, c.HP - damage);
            c.HurtFlashTimer = 0.28f;
            c.IsCamouflaged = false;

            // Recuo seguro em pequenos passos: nunca joga inimigos para dentro de paredes/obstáculos nem acumula força exagerada!
            float clampedKb = Math.Max(0f, Math.Min(1.25f, knockbackTiles));
            if (clampedKb > 0.01f)
            {
                float dx = c.X - srcX, dy = c.Y - srcY;
                float len = (float)Math.Sqrt(dx * dx + dy * dy);
                if (len < 0.01f) { dx = 1f; dy = 0f; len = 1f; }
                float step = clampedKb / 4f;
                for (int s = 0; s < 4; s++)
                {
                    float nx = c.X + (dx / len) * step;
                    float ny = c.Y + (dy / len) * step;
                    if (c.IgnoresObstacles || IsValidWalkPos(c, nx, ny, world, resources))
                    {
                        c.X = nx;
                        c.Y = ny;
                    }
                    else break;
                }
            }

            // Interrompe ataque/velocidade em andamento durante a reação ao golpe
            c.Vx = 0f;
            c.Vy = 0f;

            if (c.HP <= 0)
            {
                c.IsDead = true;
                c.AnimState = CreatureAnimState.Dead;
                c.DeathTimer = 0f;
                killed = true;
            }
            else
            {
                c.AnimState = CreatureAnimState.Hurt;
                c.StateTimer = 0.30f;
            }
            return true;
        }

        public void Update(
            float dt,
            string currentBiome,
            float playerX,
            float playerY,
            TimeSystem time,
            WorldManager world,
            ResourceSystem resources,
            List<LightProtectionZone> lightZones,
            Action<int, float, float, string> onPlayerHit)
        {
            bool isNight = IsNightTime(time);

            // 1. Spawning controlado por horário, bioma, distância segura e limite de desempenho
            UpdateSpawning(dt, currentBiome, playerX, playerY, isNight, world, resources, lightZones);

            // 2. Atualiza criaturas ativas no bioma atual
            for (int i = Creatures.Count - 1; i >= 0; i--)
            {
                NocturnalCreature c = Creatures[i];
                if (!string.Equals(c.Biome, currentBiome, StringComparison.OrdinalIgnoreCase)) continue;

                c.AnimTimer += dt;
                if (c.HurtFlashTimer > 0f) c.HurtFlashTimer = Math.Max(0f, c.HurtFlashTimer - dt);
                if (c.AttackCooldown > 0f) c.AttackCooldown = Math.Max(0f, c.AttackCooldown - dt);
                if (c.TeleportCooldown > 0f) c.TeleportCooldown = Math.Max(0f, c.TeleportCooldown - dt);

                if (c.IsDead)
                {
                    c.DeathTimer += dt;
                    if (c.DeathTimer >= 0.90f)
                        Creatures.RemoveAt(i);
                    continue;
                }

                // Ao amanhecer, criaturas noturnas da fazenda e fantasmas dissipam suavemente
                if (!isNight && (c.Type == NocturnalCreatureType.Fantasma || c.Type == NocturnalCreatureType.SaciPerere || string.Equals(c.Biome, "Fazenda", StringComparison.OrdinalIgnoreCase)))
                {
                    c.IsDead = true;
                    c.AnimState = CreatureAnimState.Dead;
                    c.DeathTimer = 0f;
                    continue;
                }

                if (c.AnimState == CreatureAnimState.Hurt)
                {
                    c.StateTimer -= dt;
                    if (c.StateTimer <= 0f) c.AnimState = CreatureAnimState.Idle;
                    continue;
                }

                // REGRA DE PROTEÇÃO POR ILUMINAÇÃO NA FAZENDA:
                // Se uma fonte de luz foi ativada enquanto a criatura está dentro da área protegida, ela sai imediatamente!
                LightProtectionZone activeLight;
                if (IsInsideLightProtection(currentBiome, c.X, c.Y, lightZones, out activeLight))
                {
                    float ex = c.X - activeLight.TileX;
                    float ey = c.Y - activeLight.TileY;
                    float elen = (float)Math.Sqrt(ex * ex + ey * ey);
                    if (elen < 0.01f) { ex = 1f; ey = 0f; elen = 1f; }
                    float nxDir = ex / elen, nyDir = ey / elen;
                    float stepDist = c.MoveSpeed * 1.45f * dt;
                    float prevX = c.X, prevY = c.Y;
                    TryMoveCreature(c, nxDir * stepDist, nyDir * stepDist, world, resources, null);
                    // Se bloqueado por obstáculo na direção direta, desliza tangencialmente ou recua para sair da luz
                    if (Math.Abs(c.X - prevX) < 0.0001f && Math.Abs(c.Y - prevY) < 0.0001f)
                        TryMoveCreature(c, -nyDir * stepDist, nxDir * stepDist, world, resources, null);
                    if (Math.Abs(c.X - prevX) < 0.0001f && Math.Abs(c.Y - prevY) < 0.0001f)
                        TryMoveCreature(c, nyDir * stepDist, -nxDir * stepDist, world, resources, null);
                    if (Math.Abs(c.X - prevX) < 0.0001f && Math.Abs(c.Y - prevY) < 0.0001f)
                    {
                        // Garantia final: nunca ficar preso dentro da luz na fazenda
                        c.X += nxDir * stepDist;
                        c.Y += nyDir * stepDist;
                    }
                    c.AnimState = CreatureAnimState.Move;
                    c.FacingLeft = ex < 0f;
                    continue;
                }

                float dx = playerX - c.X;
                float dy = playerY - c.Y;
                float dist = (float)Math.Sqrt(dx * dx + dy * dy);
                c.FacingLeft = dx < 0f;

                // REGRA PRINCIPAL DE PROTEÇÃO:
                // Se o protagonista estiver dentro de uma área iluminada (Fazenda ou Cidade),
                // a criatura interrompe imediatamente a perseguição, NÃO ataca e recua para a escuridão!
                LightProtectionZone playerLightZone;
                if (IsInsideLightProtection(currentBiome, playerX, playerY, lightZones, out playerLightZone))
                {
                    float rx = c.X - playerLightZone.TileX;
                    float ry = c.Y - playerLightZone.TileY;
                    float rlen = (float)Math.Sqrt(rx * rx + ry * ry);
                    if (rlen < 0.01f) { rx = 1f; ry = 0f; rlen = 1f; }
                    if (rlen < playerLightZone.RadiusTiles + 5.0f)
                    {
                        TryMoveCreature(c, (rx / rlen) * c.MoveSpeed * 1.15f * dt, (ry / rlen) * c.MoveSpeed * 1.15f * dt, world, resources, null);
                        c.AnimState = CreatureAnimState.Move;
                        c.FacingLeft = rx < 0f;
                    }
                    else
                    {
                        c.AnimState = CreatureAnimState.Idle;
                    }
                    continue;
                }

                switch (c.Type)
                {
                    case NocturnalCreatureType.SaciPerere:
                        UpdateSaciAI(c, dt, dx, dy, dist, playerX, playerY, world, resources, lightZones, onPlayerHit);
                        break;
                    case NocturnalCreatureType.Slime:
                        UpdateSlimeAI(c, dt, dx, dy, dist, world, resources, lightZones, onPlayerHit);
                        break;
                    case NocturnalCreatureType.Anaconda:
                        UpdateAnacondaAI(c, dt, dx, dy, dist, world, resources, lightZones, onPlayerHit);
                        break;
                    case NocturnalCreatureType.Fantasma:
                        UpdateFantasmaAI(c, dt, dx, dy, dist, playerX, playerY, world, resources, lightZones, onPlayerHit);
                        break;
                }
            }

            // 3. Atualiza projéteis especiais (Redemoinhos do Saci e Orbes do Fantasma)
            for (int p = Projectiles.Count - 1; p >= 0; p--)
            {
                CreatureProjectile pr = Projectiles[p];
                if (!string.Equals(pr.Biome, currentBiome, StringComparison.OrdinalIgnoreCase)) continue;
                pr.AnimTimer += dt;
                pr.Life -= dt;
                pr.X += pr.Vx * dt;
                pr.Y += pr.Vy * dt;

                // Na Fazenda, projéteis sobrenaturais dissipam ao atingir área iluminada!
                LightProtectionZone pz;
                if (IsInsideLightProtection(currentBiome, pr.X, pr.Y, lightZones, out pz))
                {
                    Projectiles.RemoveAt(p);
                    continue;
                }

                float pdx = playerX - pr.X, pdy = playerY - pr.Y;
                if (pdx * pdx + pdy * pdy <= (pr.Radius + 0.42f) * (pr.Radius + 0.42f))
                {
                    if (onPlayerHit != null)
                        onPlayerHit(pr.Damage, pr.X, pr.Y, pr.IsWhirlwind ? "Redemoinho do Saci!" : "Energia Fantasmagórica!");
                    Projectiles.RemoveAt(p);
                    continue;
                }

                if (pr.Life <= 0f)
                    Projectiles.RemoveAt(p);
            }
        }

        private void UpdateSaciAI(NocturnalCreature c, float dt, float dx, float dy, float dist, float playerX, float playerY,
            WorldManager world, ResourceSystem resources, List<LightProtectionZone> lightZones, Action<int, float, float, string> onPlayerHit)
        {
            if (c.AnimState == CreatureAnimState.PrepareAttack)
            {
                c.StateTimer -= dt;
                if (c.StateTimer <= 0f)
                {
                    c.AnimState = CreatureAnimState.Attack;
                    c.StateTimer = 0.45f;
                    c.AttackCooldown = 3.2f;
                    float len = Math.Max(0.01f, dist);
                    Projectiles.Add(new CreatureProjectile
                    {
                        IsWhirlwind = true,
                        Biome = c.Biome,
                        X = c.X,
                        Y = c.Y,
                        Vx = (dx / len) * 4.4f,
                        Vy = (dy / len) * 4.4f,
                        Radius = 0.55f,
                        Damage = 11,
                        Life = 2.6f,
                        MaxLife = 2.6f
                    });
                }
                return;
            }
            if (c.AnimState == CreatureAnimState.Attack || c.AnimState == CreatureAnimState.Teleport)
            {
                c.StateTimer -= dt;
                if (c.StateTimer <= 0f) c.AnimState = CreatureAnimState.Idle;
                return;
            }

            // Teletransporte travesso próximo ao jogador (respeitando proteção de luz na fazenda!)
            if (dist < 11f && dist > 2.2f && c.TeleportCooldown <= 0f)
            {
                double ang = _rng.NextDouble() * Math.PI * 2.0;
                float tx = playerX + (float)Math.Cos(ang) * 3.6f;
                float ty = playerY + (float)Math.Sin(ang) * 3.6f;
                LightProtectionZone lz;
                if (IsValidWalkPos(c, tx, ty, world, resources) && !IsInsideLightProtection(c.Biome, tx, ty, lightZones, out lz))
                {
                    c.X = tx; c.Y = ty;
                    c.AnimState = CreatureAnimState.Teleport;
                    c.StateTimer = 0.45f;
                    c.TeleportCooldown = 6.5f;
                    return;
                }
            }

            // Lança redemoinho à média distância
            if (dist <= 7.5f && dist >= 2.2f && c.AttackCooldown <= 0f)
            {
                c.AnimState = CreatureAnimState.PrepareAttack;
                c.StateTimer = 0.50f;
                return;
            }

            // Alterna aproximação e recuo rápido
            if (dist < 9.5f)
            {
                float dir = dist < 2.4f ? -1f : 1f;
                float len = Math.Max(0.01f, dist);
                float mx = (dx / len) * dir * c.MoveSpeed * dt;
                float my = (dy / len) * dir * c.MoveSpeed * dt;
                TryMoveCreature(c, mx, my, world, resources, lightZones);
                c.AnimState = (dist > 4.5f && ((int)(c.AnimTimer * 2) % 3 == 0)) ? CreatureAnimState.Jump : CreatureAnimState.Move;
            }
            else
            {
                c.AnimState = CreatureAnimState.Idle;
            }

            if (dist <= c.HitboxRadius + 0.42f && onPlayerHit != null)
                onPlayerHit(c.ContactDamage, c.X, c.Y, "Saci-Pererê!");
        }

        private void UpdateSlimeAI(NocturnalCreature c, float dt, float dx, float dy, float dist,
            WorldManager world, ResourceSystem resources, List<LightProtectionZone> lightZones, Action<int, float, float, string> onPlayerHit)
        {
            if (c.JumpHeight > 0f || c.JumpVelocityZ > 0f)
            {
                c.JumpHeight += c.JumpVelocityZ * dt;
                c.JumpVelocityZ -= 18f * dt;
                TryMoveCreature(c, c.Vx * dt, c.Vy * dt, world, resources, lightZones);
                c.AnimState = c.JumpVelocityZ >= 0f ? CreatureAnimState.Jump : CreatureAnimState.Fall;
                if (c.JumpHeight <= 0f)
                {
                    c.JumpHeight = 0f;
                    c.JumpVelocityZ = 0f;
                    c.Vx = 0f; c.Vy = 0f;
                    c.AnimState = CreatureAnimState.Idle;
                    c.AttackCooldown = 1.45f;
                }
            }
            else if (dist <= 7.5f && c.AttackCooldown <= 0f)
            {
                float len = Math.Max(0.01f, dist);
                c.Vx = (dx / len) * (c.MoveSpeed * 2.15f);
                c.Vy = (dy / len) * (c.MoveSpeed * 2.15f);
                c.JumpVelocityZ = 6.8f;
                c.JumpHeight = 0.05f;
                c.AnimState = CreatureAnimState.Jump;
            }
            else
            {
                c.AnimState = CreatureAnimState.Idle;
            }

            if (dist <= c.HitboxRadius + 0.40f && onPlayerHit != null)
                onPlayerHit(c.ContactDamage, c.X, c.Y, "Slime!");
        }

        private void UpdateAnacondaAI(NocturnalCreature c, float dt, float dx, float dy, float dist,
            WorldManager world, ResourceSystem resources, List<LightProtectionZone> lightZones, Action<int, float, float, string> onPlayerHit)
        {
            if (dist > 6.5f)
            {
                c.IsCamouflaged = true;
                c.AnimState = CreatureAnimState.Idle;
                return;
            }

            c.IsCamouflaged = false;

            if (c.AnimState == CreatureAnimState.PrepareAttack)
            {
                c.StateTimer -= dt;
                if (c.StateTimer <= 0f)
                {
                    c.AnimState = CreatureAnimState.Attack; // Bote!
                    c.StateTimer = 0.35f;
                    float len = Math.Max(0.01f, dist);
                    c.Vx = (dx / len) * 6.5f;
                    c.Vy = (dy / len) * 6.5f;
                }
                return;
            }
            if (c.AnimState == CreatureAnimState.Attack)
            {
                TryMoveCreature(c, c.Vx * dt, c.Vy * dt, world, resources, lightZones);
                c.StateTimer -= dt;
                if (dist <= c.HitboxRadius + 0.55f)
                {
                    c.AnimState = CreatureAnimState.Bite;
                    c.StateTimer = 0.35f;
                    c.AttackCooldown = 2.0f;
                    if (onPlayerHit != null) onPlayerHit(c.ContactDamage, c.X, c.Y, "Mordida de Anaconda!");
                }
                else if (c.StateTimer <= 0f)
                {
                    c.AnimState = CreatureAnimState.Idle;
                    c.AttackCooldown = 1.6f;
                }
                return;
            }
            if (c.AnimState == CreatureAnimState.Bite)
            {
                c.StateTimer -= dt;
                if (c.StateTimer <= 0f) c.AnimState = CreatureAnimState.Idle;
                return;
            }

            if (dist <= 2.8f && c.AttackCooldown <= 0f)
            {
                c.AnimState = CreatureAnimState.PrepareAttack;
                c.StateTimer = 0.42f;
                return;
            }

            // Persegue por curta distância perto do seu território
            float homeDist = (float)Math.Sqrt((c.X - c.HomeX) * (c.X - c.HomeX) + (c.Y - c.HomeY) * (c.Y - c.HomeY));
            if (dist < 6.0f && homeDist < 9.0f)
            {
                float len = Math.Max(0.01f, dist);
                TryMoveCreature(c, (dx / len) * c.MoveSpeed * dt, (dy / len) * c.MoveSpeed * dt, world, resources, lightZones);
                c.AnimState = CreatureAnimState.Move;
            }
            else
            {
                c.AnimState = CreatureAnimState.Idle;
            }
        }

        private void UpdateFantasmaAI(NocturnalCreature c, float dt, float dx, float dy, float dist, float playerX, float playerY,
            WorldManager world, ResourceSystem resources, List<LightProtectionZone> lightZones, Action<int, float, float, string> onPlayerHit)
        {
            if (c.AnimState == CreatureAnimState.PrepareAttack)
            {
                c.StateTimer -= dt;
                if (c.StateTimer <= 0f)
                {
                    c.AnimState = CreatureAnimState.Attack;
                    c.StateTimer = 0.40f;
                    c.AttackCooldown = 3.4f;
                    float len = Math.Max(0.01f, dist);
                    Projectiles.Add(new CreatureProjectile
                    {
                        IsWhirlwind = false,
                        Biome = c.Biome,
                        X = c.X,
                        Y = c.Y,
                        Vx = (dx / len) * 3.9f,
                        Vy = (dy / len) * 3.9f,
                        Radius = 0.42f,
                        Damage = 10,
                        Life = 2.8f,
                        MaxLife = 2.8f
                    });
                }
                return;
            }
            if (c.AnimState == CreatureAnimState.Attack)
            {
                c.StateTimer -= dt;
                if (c.StateTimer <= 0f) c.AnimState = CreatureAnimState.Idle;
                return;
            }

            // Reaparecer em posição próxima
            if (dist > 6.0f && dist < 13.0f && c.TeleportCooldown <= 0f)
            {
                double ang = _rng.NextDouble() * Math.PI * 2.0;
                float tx = playerX + (float)Math.Cos(ang) * 4.5f;
                float ty = playerY + (float)Math.Sin(ang) * 4.5f;
                LightProtectionZone lz;
                if (!IsInsideLightProtection(c.Biome, tx, ty, lightZones, out lz))
                {
                    c.X = tx; c.Y = ty;
                    c.TeleportCooldown = 7.5f;
                    c.AnimState = CreatureAnimState.Move;
                    return;
                }
            }

            if (dist <= 7.2f && dist >= 2.0f && c.AttackCooldown <= 0f)
            {
                c.AnimState = CreatureAnimState.PrepareAttack;
                c.StateTimer = 0.55f;
                return;
            }

            if (dist < 10.5f)
            {
                float len = Math.Max(0.01f, dist);
                TryMoveCreature(c, (dx / len) * c.MoveSpeed * dt, (dy / len) * c.MoveSpeed * dt, world, resources, lightZones);
                c.AnimState = CreatureAnimState.Move;
            }
            else
            {
                c.AnimState = CreatureAnimState.Idle;
            }

            if (dist <= c.HitboxRadius + 0.42f && onPlayerHit != null)
                onPlayerHit(c.ContactDamage, c.X, c.Y, "Fantasma!");
        }

        private void TryMoveCreature(NocturnalCreature c, float mx, float my, WorldManager world, ResourceSystem resources, List<LightProtectionZone> lightZones)
        {
            float nx = c.X + mx;
            float ny = c.Y + my;

            // Bloqueio por iluminação na Fazenda (na Floresta lightZones não protege!)
            LightProtectionZone lz;
            if (lightZones != null && IsInsideLightProtection(c.Biome, nx, ny, lightZones, out lz))
                return;

            if (c.IgnoresObstacles || IsValidWalkPos(c, nx, ny, world, resources))
            {
                int w = world != null ? world.GetBiomeWidth(c.Biome) : 60;
                int h = world != null ? world.GetBiomeHeight(c.Biome) : 45;
                c.X = Math.Max(2f, Math.Min(w - 3f, nx));
                c.Y = Math.Max(2f, Math.Min(h - 3f, ny));
            }
        }

        private bool IsValidWalkPos(NocturnalCreature c, float x, float y, WorldManager world, ResourceSystem resources)
        {
            if (world == null) return true;
            int tx = (int)Math.Round(x), ty = (int)Math.Round(y);
            int w = world.GetBiomeWidth(c.Biome), h = world.GetBiomeHeight(c.Biome);
            if (tx < 2 || ty < 2 || tx >= w - 2 || ty >= h - 2) return false;
            if (c.IgnoresObstacles) return true;
            if (c.Type == NocturnalCreatureType.Anaconda && world.IsWaterTile(c.Biome, tx, ty)) return true;
            if (world.IsTileBlocked(c.Biome, tx, ty)) return false;
            if (resources != null && resources.GetNodeAt(c.Biome, tx, ty) != null) return false;
            return true;
        }

        public bool FarmProtectedByCaipora { get; set; }

        public void PurgeHostilesInFarm()
        {
            FarmProtectedByCaipora = true;
            for (int i = Creatures.Count - 1; i >= 0; i--)
            {
                if (string.Equals(Creatures[i].Biome, "Fazenda", StringComparison.OrdinalIgnoreCase))
                    Creatures.RemoveAt(i);
            }
        }

        private void UpdateSpawning(float dt, string biome, float playerX, float playerY, bool isNight,
            WorldManager world, ResourceSystem resources, List<LightProtectionZone> lightZones)
        {
            bool isForest = IsForestBiome(biome) || string.Equals(biome, "Floresta_Templo", StringComparison.OrdinalIgnoreCase);
            bool isFarm = string.Equals(biome, "Fazenda", StringComparison.OrdinalIgnoreCase);
            if (isFarm && FarmProtectedByCaipora)
                return; // Altar 6 concluído: Fazenda protegida permanentemente pela Caipora!
            if (!isForest && !isFarm)
                return;

            _spawnTimer -= dt;
            if (_spawnTimer > 0f) return;
            // Fazenda tem spawn raro (18s) e cap baixo (2); Florestas mantêm alta atividade noturna (4.5s, cap 7)!
            _spawnTimer = isForest ? (isNight ? 4.5f : 14.0f) : 18.0f;

            int activeInBiome = 0;
            for (int i = 0; i < Creatures.Count; i++)
                if (!Creatures[i].IsDead && string.Equals(Creatures[i].Biome, biome, StringComparison.OrdinalIgnoreCase))
                    activeInBiome++;

            int cap = isForest
                ? (isNight ? MaxSimultaneousForestNight : MaxSimultaneousForestDay)
                : (isNight ? MaxSimultaneousFarmNight : 0);

            if (activeInBiome >= cap || world == null) return;

            NocturnalCreatureType chosen;
            if (!isNight)
            {
                chosen = NocturnalCreatureType.Anaconda; // Rara e escondida durante o dia na floresta
            }
            else if (isForest)
            {
                int roll = _rng.Next(4);
                chosen = (NocturnalCreatureType)roll; // Saci, Slime, Anaconda, Fantasma
            }
            else
            {
                // Fazenda à noite: spawn raro nas bordas escuras (nunca em áreas iluminadas ou perto da cama/início!)
                NocturnalCreatureType[] farmPool = { NocturnalCreatureType.Slime, NocturnalCreatureType.Fantasma, NocturnalCreatureType.SaciPerere };
                chosen = farmPool[_rng.Next(farmPool.Length)];
            }

            int bw = world.GetBiomeWidth(biome);
            int bh = world.GetBiomeHeight(biome);
            for (int tries = 0; tries < 18; tries++)
            {
                int sx = _rng.Next(4, Math.Max(5, bw - 4));
                int sy = _rng.Next(4, Math.Max(5, bh - 4));
                // Na Fazenda, evita spawn próximo à cama / ponto inicial (x < 22 && y < 14)
                if (isFarm && sx < 22 && sy < 14) continue;
                float d = (float)Math.Sqrt((sx - playerX) * (sx - playerX) + (sy - playerY) * (sy - playerY));
                if (d < MinSpawnDistFromPlayer || d > 22f) continue;

                LightProtectionZone lz;
                if (IsInsideLightProtection(biome, sx, sy, lightZones, out lz)) continue;

                bool ok = (chosen == NocturnalCreatureType.Fantasma)
                    || (!world.IsTileBlocked(biome, sx, sy) && (resources == null || resources.GetNodeAt(biome, sx, sy) == null));
                if (!ok) continue;

                SpawnCreature(chosen, biome, sx, sy);
                break;
            }
        }
    }
}
