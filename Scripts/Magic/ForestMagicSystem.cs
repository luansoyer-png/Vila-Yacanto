using System;
using System.Collections.Generic;
using VilaYacanto.Combat;
using VilaYacanto.NPCs;
using VilaYacanto.Resources;
using VilaYacanto.Story;
using VilaYacanto.World;

namespace VilaYacanto.Magic
{
    public class MagicPowerDefinition
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string IconKey { get; set; }
        public float CastDuration { get; set; }
        public float RangeTiles { get; set; }
        public int Damage { get; set; }
        public float KnockbackTiles { get; set; }
        public int EnergyCost { get; set; }
        public float CooldownSeconds { get; set; }
        public string UnlockRuleText { get; set; }
        public string RestrictionText { get; set; }
        public bool IsImplemented { get; set; }
    }

    public enum MagicCastFailureReason
    {
        None = 0,
        NotUnlocked = 1,
        NearNpc = 2,
        OnCooldown = 3,
        NotEnoughEnergy = 4,
        AlreadyCasting = 5,
        InvalidPower = 6
    }

    public class MagicCastResult
    {
        public bool Success { get; set; }
        public MagicCastFailureReason FailureReason { get; set; }
        public string Message { get; set; }
    }

    public class ActiveWindVortex
    {
        public string PowerId { get; set; }
        public string Biome { get; set; }
        public float X { get; set; }
        public float Y { get; set; }
        public float DirX { get; set; }
        public float DirY { get; set; }
        public float SpeedTilesPerSec { get; set; }
        public float DistanceTraveled { get; set; }
        public float MaxRangeTiles { get; set; }
        public int Damage { get; set; }
        public float KnockbackTiles { get; set; }
        public float HitRadiusTiles { get; set; }
        public float SpinPhase { get; set; }
        public float LifeTimer { get; set; }
        public bool Expired { get; set; }
        public HashSet<string> HitCreatureIds { get; private set; }

        public ActiveWindVortex()
        {
            HitCreatureIds = new HashSet<string>();
        }
    }

    public struct MagicParticle
    {
        public float X;
        public float Y;
        public float Vx;
        public float Vy;
        public float Life;
        public float MaxLife;
        public float Size;
        public int Kind; // 0 = leaf/emerald wind, 1 = cyan spirit wisp
    }

    /// <summary>
    /// Sistema expansível de Magia da Floresta de Vila Yacanto.
    /// - Desbloqueado exclusivamente por exploração noturna (encontro com Iara).
    /// - Primeiro poder jogável: Vendaval (redemoinho esmeralda-turquesa controlado pelo jogador).
    /// - Regra obrigatória de segurança: bloqueia conjuração perto de NPCs sem gastar energia nem recarga.
    /// </summary>
    public class ForestMagicSystem
    {
        public const string PowerVendavalId = "magic_vendaval";
        public const float NpcSafetyRadiusTiles = 4.5f;
        public const float DefaultMaxMagicEnergy = 100f;
        public const float MagicRegenPerSecond = 5.5f;
        public const string NpcBlockedMessage = "Não é seguro utilizar magia perto dos moradores.";

        public List<MagicPowerDefinition> Catalog { get; private set; }
        public List<ActiveWindVortex> ActiveVortices { get; private set; }
        public List<MagicParticle> Particles { get; private set; }

        public float MagicEnergy { get; set; }
        public float MaxMagicEnergy { get; set; }
        public string SelectedPowerId { get; set; }
        public float CastAnimTimer { get; private set; }
        public float CastAnimDuration { get; private set; }
        public bool IsCasting { get { return CastAnimTimer > 0f; } }

        private readonly Dictionary<string, float> _cooldowns = new Dictionary<string, float>();
        private readonly Random _rng = new Random();

        public ForestMagicSystem()
        {
            MaxMagicEnergy = DefaultMaxMagicEnergy;
            MagicEnergy = DefaultMaxMagicEnergy;
            SelectedPowerId = PowerVendavalId;
            ActiveVortices = new List<ActiveWindVortex>();
            Particles = new List<MagicParticle>();
            Catalog = new List<MagicPowerDefinition>();
            BuildCatalog();
        }

        private void BuildCatalog()
        {
            Catalog.Clear();
            Catalog.Add(new MagicPowerDefinition
            {
                Id = PowerVendavalId,
                Name = "Vendaval",
                Description = "Concentra o sopro ancestral da floresta em um redemoinho verde-esmeralda na direção escolhida. Causa dano moderado e empurra criaturas hostis para trás.",
                IconKey = "Magic/icone_vendaval.png",
                CastDuration = 0.22f,
                RangeTiles = 6.8f,
                Damage = 22,
                KnockbackTiles = 1.20f,
                EnergyCost = 25,
                CooldownSeconds = 2.6f,
                UnlockRuleText = "Encontre o espírito de Iara durante a noite em uma das florestas de Vila Yacanto.",
                RestrictionText = "Não pode ser conjurado perto de moradores (raio de segurança de 4,5 blocos).",
                IsImplemented = true
            });

            // Espaços futuros bloqueados (estrutura expansível sem poderes fictícios ativos)
            for (int slot = 2; slot <= 4; slot++)
            {
                Catalog.Add(new MagicPowerDefinition
                {
                    Id = "magic_slot_locked_" + slot,
                    Name = "Espaço de Magia Bloqueado",
                    Description = "Espaço reservado para futuros poderes espirituais da floresta amazônica, descobertos ao longo da jornada de Tupã.",
                    IconKey = "",
                    CastDuration = 0f,
                    RangeTiles = 0f,
                    Damage = 0,
                    KnockbackTiles = 0f,
                    EnergyCost = 0,
                    CooldownSeconds = 0f,
                    UnlockRuleText = "Será revelado em capítulos futuros da linha de missões dos espíritos.",
                    RestrictionText = "Bloqueado.",
                    IsImplemented = false
                });
            }
        }

        public MagicPowerDefinition GetPowerDef(string powerId)
        {
            if (string.IsNullOrEmpty(powerId)) return null;
            for (int i = 0; i < Catalog.Count; i++)
                if (Catalog[i].Id == powerId) return Catalog[i];
            return null;
        }

        public bool IsPowerUnlocked(StoryManager story, string powerId)
        {
            if (story == null || story.Progress == null || string.IsNullOrEmpty(powerId)) return false;
            if (!story.Progress.MagicUnlocked) return false;
            return story.Progress.UnlockedMagicPowers != null && story.Progress.UnlockedMagicPowers.Contains(powerId);
        }

        public bool HasAnyUnlockedPower(StoryManager story)
        {
            return story != null && story.Progress != null && story.Progress.MagicUnlocked
                && story.Progress.UnlockedMagicPowers != null && story.Progress.UnlockedMagicPowers.Count > 0;
        }

        public bool UnlockPower(StoryManager story, string powerId)
        {
            if (story == null || story.Progress == null) return false;
            MagicPowerDefinition def = GetPowerDef(powerId);
            if (def == null || !def.IsImplemented) return false;
            if (story.Progress.UnlockedMagicPowers == null)
                story.Progress.UnlockedMagicPowers = new List<string>();
            story.Progress.MagicUnlocked = true;
            if (!story.Progress.UnlockedMagicPowers.Contains(powerId))
            {
                story.Progress.UnlockedMagicPowers.Add(powerId);
                SelectedPowerId = powerId;
                return true;
            }
            return false;
        }

        public float GetCooldownRemaining(string powerId)
        {
            if (string.IsNullOrEmpty(powerId)) return 0f;
            float cd;
            return _cooldowns.TryGetValue(powerId, out cd) ? Math.Max(0f, cd) : 0f;
        }

        public void RestoreFullMagicEnergy()
        {
            MagicEnergy = MaxMagicEnergy;
        }

        public void SyncFromStory(StoryManager story)
        {
            if (story == null || story.Progress == null) return;
            if (story.Progress.MaxMagicEnergy > 0)
                MaxMagicEnergy = story.Progress.MaxMagicEnergy;
            MagicEnergy = Math.Max(0f, Math.Min(MaxMagicEnergy, story.Progress.SavedMagicEnergy));
            if (!string.IsNullOrEmpty(story.Progress.SelectedMagicPowerId))
                SelectedPowerId = story.Progress.SelectedMagicPowerId;
        }

        public void SaveToStory(StoryManager story)
        {
            if (story == null || story.Progress == null) return;
            story.Progress.MaxMagicEnergy = (int)Math.Round(MaxMagicEnergy);
            story.Progress.SavedMagicEnergy = (int)Math.Round(MagicEnergy);
            story.Progress.SelectedMagicPowerId = SelectedPowerId ?? PowerVendavalId;
        }

        /// <summary>
        /// Verifica no momento exato da conjuração se existe qualquer NPC amigável dentro do raio de segurança.
        /// </summary>
        public bool IsAnyNpcWithinSafetyRadius(string biome, float playerX, float playerY, NPCSystem npcs, out NPCData nearestNpc)
        {
            nearestNpc = null;
            if (npcs == null || npcs.Villagers == null || string.IsNullOrEmpty(biome)) return false;

            float r2 = NpcSafetyRadiusTiles * NpcSafetyRadiusTiles;
            float bestD2 = float.MaxValue;
            for (int i = 0; i < npcs.Villagers.Count; i++)
            {
                NPCData n = npcs.Villagers[i];
                if (n == null || !string.Equals(n.Biome, biome, StringComparison.OrdinalIgnoreCase)) continue;
                float dx = n.X - playerX;
                float dy = n.Y - playerY;
                float d2 = dx * dx + dy * dy;
                if (d2 <= r2 && d2 < bestD2)
                {
                    bestD2 = d2;
                    nearestNpc = n;
                }
            }
            return nearestNpc != null;
        }

        /// <summary>
        /// Tenta conjurar um poder mágico na direção (dirX, dirY).
        /// Regra obrigatória: se houver NPC próximo, cancela imediatamente SEM consumir energia nem iniciar recarga.
        /// </summary>
        public MagicCastResult TryCastPower(
            string powerId,
            string currentBiome,
            float playerX,
            float playerY,
            float dirX,
            float dirY,
            StoryManager story,
            NPCSystem npcs)
        {
            MagicPowerDefinition def = GetPowerDef(powerId);
            if (def == null || !def.IsImplemented)
                return new MagicCastResult { Success = false, FailureReason = MagicCastFailureReason.InvalidPower, Message = "Poder mágico indisponível." };

            if (!IsPowerUnlocked(story, powerId))
                return new MagicCastResult { Success = false, FailureReason = MagicCastFailureReason.NotUnlocked, Message = "Você ainda não aprendeu esta magia da floresta." };

            // Regra obrigatória: verificar proximidade de NPCs ANTES de consumir energia ou iniciar recarga!
            NPCData blockingNpc;
            if (IsAnyNpcWithinSafetyRadius(currentBiome, playerX, playerY, npcs, out blockingNpc))
            {
                return new MagicCastResult
                {
                    Success = false,
                    FailureReason = MagicCastFailureReason.NearNpc,
                    Message = NpcBlockedMessage
                };
            }

            if (IsCasting)
                return new MagicCastResult { Success = false, FailureReason = MagicCastFailureReason.AlreadyCasting, Message = "" };

            float cd = GetCooldownRemaining(powerId);
            if (cd > 0.01f)
            {
                return new MagicCastResult
                {
                    Success = false,
                    FailureReason = MagicCastFailureReason.OnCooldown,
                    Message = string.Format("{0} recarregando ({1:0.0}s)...", def.Name, cd)
                };
            }

            if (MagicEnergy < def.EnergyCost)
            {
                return new MagicCastResult
                {
                    Success = false,
                    FailureReason = MagicCastFailureReason.NotEnoughEnergy,
                    Message = string.Format("Energia mágica insuficiente ({0}/{1}).", (int)MagicEnergy, def.EnergyCost)
                };
            }

            // Normaliza direção
            float len = (float)Math.Sqrt(dirX * dirX + dirY * dirY);
            if (len < 0.01f) { dirX = 0f; dirY = 1f; len = 1f; }
            dirX /= len;
            dirY /= len;

            // Consome energia e inicia recarga + animação de conjuração
            MagicEnergy = Math.Max(0f, MagicEnergy - def.EnergyCost);
            _cooldowns[powerId] = def.CooldownSeconds;
            CastAnimDuration = def.CastDuration;
            CastAnimTimer = def.CastDuration;

            if (powerId == PowerVendavalId)
            {
                ActiveWindVortex vortex = new ActiveWindVortex
                {
                    PowerId = def.Id,
                    Biome = currentBiome,
                    X = playerX + dirX * 0.65f,
                    Y = playerY + dirY * 0.65f,
                    DirX = dirX,
                    DirY = dirY,
                    SpeedTilesPerSec = 7.8f,
                    DistanceTraveled = 0f,
                    MaxRangeTiles = def.RangeTiles,
                    Damage = def.Damage,
                    KnockbackTiles = def.KnockbackTiles,
                    HitRadiusTiles = 1.05f,
                    SpinPhase = 0f,
                    LifeTimer = 0f,
                    Expired = false
                };
                ActiveVortices.Add(vortex);

                // Partículas iniciais de conjuração
                for (int p = 0; p < 10; p++)
                {
                    double ang = _rng.NextDouble() * Math.PI * 2.0;
                    float spd = 1.2f + (float)_rng.NextDouble() * 1.8f;
                    Particles.Add(new MagicParticle
                    {
                        X = playerX + dirX * 0.4f,
                        Y = playerY + dirY * 0.4f,
                        Vx = (float)Math.Cos(ang) * spd,
                        Vy = (float)Math.Sin(ang) * spd,
                        Life = 0.42f,
                        MaxLife = 0.42f,
                        Size = 3.5f + (float)_rng.NextDouble() * 2.5f,
                        Kind = (p % 2)
                    });
                }
            }

            if (story != null && story.Progress != null)
            {
                story.Progress.VendavalCastCount++;
                SaveToStory(story);
            }

            return new MagicCastResult
            {
                Success = true,
                FailureReason = MagicCastFailureReason.None,
                Message = "Vendaval conjurado!"
            };
        }

        public void Update(
            float dt,
            string currentBiome,
            WorldManager world,
            ResourceSystem resources,
            NocturnalCreatureSystem creatures,
            Action<NocturnalCreature, int, bool> onCreatureHit)
        {
            if (dt <= 0f) return;

            if (CastAnimTimer > 0f)
                CastAnimTimer = Math.Max(0f, CastAnimTimer - dt);

            // Regenera energia mágica suavemente
            if (MagicEnergy < MaxMagicEnergy && !IsCasting)
                MagicEnergy = Math.Min(MaxMagicEnergy, MagicEnergy + MagicRegenPerSecond * dt);

            // Atualiza recargas
            if (_cooldowns.Count > 0)
            {
                List<string> keys = new List<string>(_cooldowns.Keys);
                for (int i = 0; i < keys.Count; i++)
                {
                    string k = keys[i];
                    float rem = _cooldowns[k] - dt;
                    if (rem <= 0f) _cooldowns.Remove(k);
                    else _cooldowns[k] = rem;
                }
            }

            // Atualiza redemoinhos ativos (respeitando obstáculos, colisões e alcance; nunca fere NPCs!)
            for (int i = ActiveVortices.Count - 1; i >= 0; i--)
            {
                ActiveWindVortex v = ActiveVortices[i];
                if (v.Expired || !string.Equals(v.Biome, currentBiome, StringComparison.OrdinalIgnoreCase))
                {
                    ActiveVortices.RemoveAt(i);
                    continue;
                }

                float step = v.SpeedTilesPerSec * dt;
                float nx = v.X + v.DirX * step;
                float ny = v.Y + v.DirY * step;
                v.SpinPhase += dt * 16.5f;
                v.LifeTimer += dt;

                int tx = (int)Math.Round(nx);
                int ty = (int)Math.Round(ny);

                // Verifica colisão com obstáculos sólidos (paredes, construções, rochas, árvores)
                bool hitObstacle = false;
                if (world != null)
                {
                    int bw = world.GetBiomeWidth(v.Biome);
                    int bh = world.GetBiomeHeight(v.Biome);
                    if (tx < 1 || ty < 1 || tx >= bw - 1 || ty >= bh - 1)
                        hitObstacle = true;
                    else if (world.IsTileBlocked(v.Biome, tx, ty) && !world.IsWaterTile(v.Biome, tx, ty))
                        hitObstacle = true;
                }
                if (!hitObstacle && resources != null)
                {
                    ResourceNode rn = resources.GetNodeAt(v.Biome, tx, ty);
                    if (rn != null && rn.NodeType != ResourceNodeType.SeaShell && rn.NodeType != ResourceNodeType.Bush)
                        hitObstacle = true;
                }

                if (hitObstacle)
                {
                    SpawnBurstParticles(v.X, v.Y, 7);
                    ActiveVortices.RemoveAt(i);
                    continue;
                }

                v.X = nx;
                v.Y = ny;
                v.DistanceTraveled += step;

                // Partículas de vento/folhas acompanhando o redemoinho
                if (_rng.NextDouble() < 0.65)
                {
                    double a = v.SpinPhase + _rng.NextDouble() * 1.5;
                    Particles.Add(new MagicParticle
                    {
                        X = v.X + (float)Math.Cos(a) * 0.35f,
                        Y = v.Y + (float)Math.Sin(a) * 0.35f,
                        Vx = -v.DirX * 0.8f + (float)Math.Cos(a) * 0.9f,
                        Vy = -v.DirY * 0.8f + (float)Math.Sin(a) * 0.9f,
                        Life = 0.34f,
                        MaxLife = 0.34f,
                        Size = 3.0f + (float)_rng.NextDouble() * 2.2f,
                        Kind = (_rng.Next(2))
                    });
                }

                // Colisão com criaturas hostis (dano moderado + empurrão na direção do vento)
                if (creatures != null && creatures.Creatures != null)
                {
                    for (int ci = 0; ci < creatures.Creatures.Count; ci++)
                    {
                        NocturnalCreature nc = creatures.Creatures[ci];
                        if (nc == null || nc.IsDead) continue;
                        if (!string.Equals(nc.Biome, v.Biome, StringComparison.OrdinalIgnoreCase)) continue;
                        if (v.HitCreatureIds.Contains(nc.Id)) continue;

                        float dx = nc.X - v.X;
                        float dy = nc.Y - v.Y;
                        float hitR = v.HitRadiusTiles + nc.HitboxRadius;
                        if (dx * dx + dy * dy <= hitR * hitR)
                        {
                            v.HitCreatureIds.Add(nc.Id);
                            bool killed;
                            // Empurra a criatura para trás a partir da origem contrária à direção do vento
                            float pushSrcX = nc.X - v.DirX;
                            float pushSrcY = nc.Y - v.DirY;
                            if (creatures.DamageCreature(nc, v.Damage, pushSrcX, pushSrcY, out killed, v.KnockbackTiles, world, resources))
                            {
                                SpawnBurstParticles(nc.X, nc.Y, 6);
                                if (onCreatureHit != null)
                                    onCreatureHit(nc, v.Damage, killed);
                            }
                        }
                    }
                }

                if (v.DistanceTraveled >= v.MaxRangeTiles)
                {
                    SpawnBurstParticles(v.X, v.Y, 6);
                    ActiveVortices.RemoveAt(i);
                }
            }

            // Atualiza partículas mágicas
            for (int p = Particles.Count - 1; p >= 0; p--)
            {
                MagicParticle mp = Particles[p];
                mp.Life -= dt;
                if (mp.Life <= 0f)
                {
                    Particles.RemoveAt(p);
                    continue;
                }
                mp.X += mp.Vx * dt;
                mp.Y += mp.Vy * dt;
                Particles[p] = mp;
            }
        }

        private void SpawnBurstParticles(float x, float y, int count)
        {
            for (int i = 0; i < count; i++)
            {
                double ang = _rng.NextDouble() * Math.PI * 2.0;
                float spd = 0.8f + (float)_rng.NextDouble() * 1.6f;
                Particles.Add(new MagicParticle
                {
                    X = x,
                    Y = y,
                    Vx = (float)Math.Cos(ang) * spd,
                    Vy = (float)Math.Sin(ang) * spd,
                    Life = 0.36f,
                    MaxLife = 0.36f,
                    Size = 3f + (float)_rng.NextDouble() * 2f,
                    Kind = i % 2
                });
            }
        }
    }
}
