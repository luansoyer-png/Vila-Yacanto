using System;

namespace VilaYacanto.Player
{
    public enum FacingDirection
    {
        Down = 0,
        Up = 1,
        Left = 2,
        Right = 3
    }

    [Serializable]
    public class PlayerController
    {
        public string SelectedCharacterId { get; set; }
        public string Name { get; set; }
        public string FarmName { get; set; }
        public float X { get; set; }
        public float Y { get; set; }
        public FacingDirection Facing { get; set; }
        public int Energy { get; set; }
        public int MaxEnergy { get; set; }
        public int Health { get; set; }
        public int MaxHealth { get; set; }
        public int Hunger { get; set; }
        public int MaxHunger { get; set; }
        public int Thirst { get; set; }
        public int MaxThirst { get; set; }
        public int CanteenWater { get; set; }
        public const int MaxCanteenWater = 4;
        public int Gold { get; set; }
        public const int MaxPlayerLevel = 30;
        public int PlayerLevel { get; set; }
        public int PlayerXP { get; set; }
        public float MoveSpeed { get; set; }
        public float ToolSwingTimer { get; set; }
        public CharacterAppearance Appearance { get; set; }

        [NonSerialized] private float _hungerDrainAccum = 0f;
        [NonSerialized] private float _thirstDrainAccum = 0f;
        [NonSerialized] private float _healthDrainAccum = 0f;

        // Combat Hurt Reaction, Invulnerability & Impact Knockback
        [NonSerialized] public float InvulnerabilityTimer = 0f;
        [NonSerialized] public float HurtFlashTimer = 0f;
        [NonSerialized] public float KnockbackVx = 0f;
        [NonSerialized] public float KnockbackVy = 0f;
        [NonSerialized] public float KnockbackTimer = 0f;

        public void UpdateCombatReactionTimers(float dt)
        {
            if (InvulnerabilityTimer > 0f) InvulnerabilityTimer = Math.Max(0f, InvulnerabilityTimer - dt);
            if (HurtFlashTimer > 0f) HurtFlashTimer = Math.Max(0f, HurtFlashTimer - dt);
            if (KnockbackTimer > 0f) KnockbackTimer = Math.Max(0f, KnockbackTimer - dt);
        }

        // Cheats ativos (não salvos aqui; sincronizados a partir de StoryProgressData.Cheats)
        [NonSerialized] public bool CheatInvincibleActive = false;
        [NonSerialized] public bool CheatInfiniteActive = false;

        /// <summary>
        /// Aplica dano ao protagonista respeitando o intervalo de invulnerabilidade (evita spam de som/dano por contato).
        /// Retorna true somente quando o dano foi efetivamente aplicado.
        /// </summary>
        public bool TryApplyDamage(int rawDamage, float sourceX, float sourceY, out int appliedDamage)
        {
            appliedDamage = 0;
            if (CheatInvincibleActive || CheatInfiniteActive)
                return false;
            if (rawDamage <= 0 || InvulnerabilityTimer > 0f || Health <= 0)
                return false;

            appliedDamage = Math.Min(Health, rawDamage);
            Health = Math.Max(0, Health - appliedDamage);
            InvulnerabilityTimer = 0.95f;
            HurtFlashTimer = 0.28f;

            float dx = X - sourceX;
            float dy = Y - sourceY;
            float len = (float)Math.Sqrt(dx * dx + dy * dy);
            if (len < 0.01f) { dx = 0f; dy = 1f; len = 1f; }
            KnockbackVx = (dx / len) * 5.2f;
            KnockbackVy = (dy / len) * 5.2f;
            KnockbackTimer = 0.16f;
            return true;
        }

        // Mouse-Aimed Action Area & Line-of-Sight State
        [NonSerialized] public bool UseMouseTargeting = false;
        [NonSerialized] public int MouseTargetTileX = 10;
        [NonSerialized] public int MouseTargetTileY = 12;
        [NonSerialized] public float MouseWorldPixelX = 400f;
        [NonSerialized] public float MouseWorldPixelY = 480f;
        [NonSerialized] public float MaxActionRangeTiles = 2.45f;
        [NonSerialized] public bool IsMouseTargetInRange = true;
        [NonSerialized] public bool IsMouseTargetBlockedByObstacle = false;

        public PlayerController()
        {
            SelectedCharacterId = "char_lanita";
            Name = "Lanita";
            FarmName = "Yacanto";
            X = 10.0f;
            Y = 11.5f;
            Facing = FacingDirection.Down;
            MaxEnergy = 120;
            Energy = 120;
            MaxHealth = 100;
            Health = 100;
            MaxHunger = 100;
            Hunger = 100;
            MaxThirst = 100;
            Thirst = 100;
            Gold = 500;
            PlayerLevel = 1;
            PlayerXP = 0;
            MoveSpeed = 3.30f; // Natural walking speed by default (Shift enables optional sprint!)
            ToolSwingTimer = 0f;
            MaxActionRangeTiles = 2.45f;
            Appearance = CharacterAppearance.CreateDefault();
        }

        public int GetTileX()
        {
            return (int)Math.Round(X);
        }

        public int GetTileY()
        {
            return (int)Math.Round(Y);
        }

        public static int GetXpRequiredForLevel(int level)
        {
            if (level <= 1) return 0;
            if (level > MaxPlayerLevel) level = MaxPlayerLevel;
            int n = level - 1;
            return n * 120 + n * n * 18;
        }

        public static int CalculatePlayerLevelForXP(int xp)
        {
            int lvl = 1;
            for (int l = 2; l <= MaxPlayerLevel; l++)
            {
                if (xp >= GetXpRequiredForLevel(l)) lvl = l;
                else break;
            }
            return lvl;
        }

        public float GetPlayerLevelProgress01()
        {
            if (PlayerLevel >= MaxPlayerLevel) return 1f;
            int curBase = GetXpRequiredForLevel(PlayerLevel);
            int nextReq = GetXpRequiredForLevel(PlayerLevel + 1);
            int span = Math.Max(1, nextReq - curBase);
            return Math.Max(0f, Math.Min(1f, (PlayerXP - curBase) / (float)span));
        }

        public string GetPlayerTitle()
        {
            if (PlayerLevel >= 30) return "Guardião Lendário de Vila Yacanto";
            if (PlayerLevel >= 24) return "Mestre Pioneiro da Amazônia";
            if (PlayerLevel >= 18) return "Grande Construtor do Vale";
            if (PlayerLevel >= 12) return "Artesão & Explorador Experiente";
            if (PlayerLevel >= 6) return "Aventureiro de Vila Yacanto";
            return "Sobrevivente do Vale";
        }

        public bool GainPlayerXP(int amount, out int newLevel, out string levelUpBanner)
        {
            levelUpBanner = "";
            if (PlayerLevel < 1) PlayerLevel = 1;
            newLevel = PlayerLevel;
            if (amount <= 0) return false;

            int oldLevel = PlayerLevel;
            int maxXp = GetXpRequiredForLevel(MaxPlayerLevel);
            PlayerXP = Math.Min(maxXp, Math.Max(0, PlayerXP + amount));
            PlayerLevel = CalculatePlayerLevelForXP(PlayerXP);
            newLevel = PlayerLevel;

            if (newLevel > oldLevel)
            {
                int bonusEnergy = ((newLevel / 3) - (oldLevel / 3)) * 5;
                int bonusHealth = ((newLevel / 5) - (oldLevel / 5)) * 5;
                if (bonusEnergy > 0) { MaxEnergy += bonusEnergy; Energy = Math.Min(MaxEnergy, Energy + bonusEnergy); }
                if (bonusHealth > 0) { MaxHealth += bonusHealth; Health = Math.Min(MaxHealth, Health + bonusHealth); }
                levelUpBanner = string.Format("NÍVEL DE PERSONAGEM {0}/{1}! ({2})", newLevel, MaxPlayerLevel, GetPlayerTitle());
                return true;
            }
            return false;
        }

        /// <summary>
        /// Converts screen mouse coordinates (already transformed through camera & zoom) into world tile coordinates
        /// and evaluates range + 2D line-of-sight raycast so walls/buildings block interaction behind them.
        /// </summary>
        public void UpdateMouseTarget(float worldPixelX, float worldPixelY, int tileSize, Func<int, int, bool> isWallOrBuildingObstacle)
        {
            UseMouseTargeting = true;
            MouseWorldPixelX = worldPixelX;
            MouseWorldPixelY = worldPixelY;
            MouseTargetTileX = (int)Math.Floor(worldPixelX / Math.Max(1, tileSize));
            MouseTargetTileY = (int)Math.Floor(worldPixelY / Math.Max(1, tileSize));
            EvaluateTargetValidity(MouseTargetTileX, MouseTargetTileY, isWallOrBuildingObstacle);
        }

        public bool EvaluateTargetValidity(int targetX, int targetY, Func<int, int, bool> isWallOrBuildingObstacle)
        {
            if (MaxActionRangeTiles <= 0f) MaxActionRangeTiles = 2.45f;
            float dx = targetX - X;
            float dy = targetY - Y;
            float dist = (float)Math.Sqrt(dx * dx + dy * dy);
            IsMouseTargetInRange = (dist <= MaxActionRangeTiles);
            IsMouseTargetBlockedByObstacle = false;

            if (isWallOrBuildingObstacle != null)
            {
                int sx = GetTileX();
                int sy = GetTileY();
                int steps = Math.Max(Math.Abs(targetX - sx), Math.Abs(targetY - sy));
                // Raycast intermediate tiles between player and target (excluding player tile & target tile itself)
                for (int s = 1; s < steps; s++)
                {
                    int rx = (int)Math.Round(sx + (targetX - sx) * (s / (float)steps));
                    int ry = (int)Math.Round(sy + (targetY - sy) * (s / (float)steps));
                    if ((rx != sx || ry != sy) && (rx != targetX || ry != targetY))
                    {
                        if (isWallOrBuildingObstacle(rx, ry))
                        {
                            IsMouseTargetBlockedByObstacle = true;
                            break;
                        }
                    }
                }
            }
            return IsMouseTargetInRange && !IsMouseTargetBlockedByObstacle;
        }

        public void FaceTowardTile(int targetX, int targetY)
        {
            float dx = targetX - X;
            float dy = targetY - Y;
            if (Math.Abs(dx) < 0.05f && Math.Abs(dy) < 0.05f) return;
            if (Math.Abs(dx) >= Math.Abs(dy))
                Facing = dx < 0f ? FacingDirection.Left : FacingDirection.Right;
            else
                Facing = dy < 0f ? FacingDirection.Up : FacingDirection.Down;
        }

        public void GetTargetTile(out int tx, out int ty)
        {
            if (UseMouseTargeting)
            {
                tx = MouseTargetTileX;
                ty = MouseTargetTileY;
                return;
            }

            tx = GetTileX();
            ty = GetTileY();
            switch (Facing)
            {
                case FacingDirection.Down: ty += 1; break;
                case FacingDirection.Up: ty -= 1; break;
                case FacingDirection.Left: tx -= 1; break;
                case FacingDirection.Right: tx += 1; break;
            }
        }

        public bool ConsumeEnergy(int amount)
        {
            if (CheatInfiniteActive)
            {
                Energy = MaxEnergy;
                return true;
            }
            if (Energy < amount) return false;
            Energy = Math.Max(0, Energy - amount);
            // Physical effort also slightly increases hunger and thirst in the survival system
            _hungerDrainAccum += amount * 0.35f;
            if (_hungerDrainAccum >= 1f)
            {
                int hd = (int)_hungerDrainAccum;
                _hungerDrainAccum -= hd;
                Hunger = Math.Max(0, Hunger - hd);
            }
            _thirstDrainAccum += amount * 0.45f;
            if (_thirstDrainAccum >= 1f)
            {
                int td = (int)_thirstDrainAccum;
                _thirstDrainAccum -= td;
                Thirst = Math.Max(0, Thirst - td);
            }
            return true;
        }

        public void UpdateSurvivalNeeds(float deltaHours, bool isMoving, bool isHotWeather)
        {
            if (CheatInfiniteActive)
            {
                Health = MaxHealth;
                Energy = MaxEnergy;
                Hunger = MaxHunger;
                Thirst = MaxThirst;
                return;
            }
            if (deltaHours <= 0f || deltaHours > 6f) return;
            if (MaxHealth <= 0) MaxHealth = 100;
            if (MaxHunger <= 0) MaxHunger = 100;
            if (MaxThirst <= 0) MaxThirst = 100;

            float moveMult = isMoving ? 1.35f : 1.0f;
            float heatMult = isHotWeather ? 1.25f : 1.0f;

            _hungerDrainAccum += deltaHours * 3.2f * moveMult;
            if (_hungerDrainAccum >= 1f)
            {
                int hd = (int)_hungerDrainAccum;
                _hungerDrainAccum -= hd;
                Hunger = Math.Max(0, Hunger - hd);
            }

            _thirstDrainAccum += deltaHours * 4.2f * moveMult * heatMult;
            if (_thirstDrainAccum >= 1f)
            {
                int td = (int)_thirstDrainAccum;
                _thirstDrainAccum -= td;
                Thirst = Math.Max(0, Thirst - td);
            }

            // If starving or dehydrated, health gradually drops; if well-fed and hydrated, health slowly regenerates!
            if (Hunger <= 0 || Thirst <= 0)
            {
                _healthDrainAccum += deltaHours * 5.0f;
                if (_healthDrainAccum >= 1f)
                {
                    int hLoss = (int)_healthDrainAccum;
                    _healthDrainAccum -= hLoss;
                    Health = Math.Max(1, Health - hLoss);
                }
            }
            else if (Hunger >= 70 && Thirst >= 70 && Health < MaxHealth)
            {
                _healthDrainAccum += deltaHours * 3.0f;
                if (_healthDrainAccum >= 1f)
                {
                    int hGain = (int)_healthDrainAccum;
                    _healthDrainAccum -= hGain;
                    Health = Math.Min(MaxHealth, Health + hGain);
                }
            }
        }

        public void ConsumeFoodAndDrink(int energyGain, int hungerGain, int thirstGain, int healthGain = 8)
        {
            if (MaxHealth <= 0) MaxHealth = 100;
            if (MaxHunger <= 0) MaxHunger = 100;
            if (MaxThirst <= 0) MaxThirst = 100;

            Energy = Math.Min(MaxEnergy, Energy + Math.Max(0, energyGain));
            Hunger = Math.Min(MaxHunger, Hunger + Math.Max(0, hungerGain));
            Thirst = Math.Min(MaxThirst, Thirst + Math.Max(0, thirstGain));
            Health = Math.Min(MaxHealth, Health + Math.Max(0, healthGain));
        }

        public void DrinkFreshWater(int thirstAmount = 45)
        {
            if (MaxThirst <= 0) MaxThirst = 100;
            Thirst = Math.Min(MaxThirst, Thirst + thirstAmount);
            Energy = Math.Min(MaxEnergy, Energy + 6);
        }

        public string GetCanteenStateLabel()
        {
            if (CanteenWater <= 0) return "Vazio";
            if (CanteenWater >= MaxCanteenWater) return "Cheio";
            return "Parcial";
        }

        public bool TryRefillCanteen(out string msg)
        {
            if (CanteenWater >= MaxCanteenWater)
            {
                CanteenWater = MaxCanteenWater;
                msg = string.Format("Cantil de Couro já está cheio ({0}/{1} doses).", CanteenWater, MaxCanteenWater);
                return false;
            }
            CanteenWater = MaxCanteenWater;
            msg = string.Format("Cantil de Couro cheio com água fresca ({0}/{1} doses)!", CanteenWater, MaxCanteenWater);
            return true;
        }

        public bool TryDrinkFromCanteen(out string msg)
        {
            if (CanteenWater <= 0)
            {
                CanteenWater = 0;
                msg = "Cantil de Couro vazio (0/4)! Aproxime-se de um rio ou córrego para encher.";
                return false;
            }
            CanteenWater = Math.Max(0, CanteenWater - 1);
            DrinkFreshWater(35);
            msg = string.Format("Bebeu do Cantil de Couro (+35 Sede | Restam {0}/{1} doses).", CanteenWater, MaxCanteenWater);
            return true;
        }

        public void RestoreFullEnergy()
        {
            if (MaxHealth <= 0) MaxHealth = 100;
            if (MaxHunger <= 0) MaxHunger = 100;
            if (MaxThirst <= 0) MaxThirst = 100;
            Energy = MaxEnergy;
            Health = MaxHealth;
            Hunger = Math.Max(Hunger, 85);
            Thirst = Math.Max(Thirst, 90);
        }

        public void ResetSurvivalStats()
        {
            MaxEnergy = 120;
            Energy = 120;
            MaxHealth = 100;
            Health = 100;
            MaxHunger = 100;
            Hunger = 100;
            MaxThirst = 100;
            Thirst = 100;
            CanteenWater = 0;
            _hungerDrainAccum = 0f;
            _thirstDrainAccum = 0f;
            _healthDrainAccum = 0f;
        }
    }
}
