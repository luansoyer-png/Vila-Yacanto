using System;
using System.Collections.Generic;
using System.Drawing;

namespace VilaYacanto.Animals
{
    public enum AnimalSpecies
    {
        Coelho,
        Galinha,
        Pato,
        Paca,
        Jacare
    }

    public enum AnimalOwnershipState
    {
        Wild = 0,
        Captured = 1,
        Domesticated = 2
    }

    public enum AnimalSex
    {
        Female = 0,
        Male = 1
    }

    public enum AnimalState
    {
        Parado,
        Caminhando,
        Alimentando,
        Descansando,
        Alertado,
        Fugindo,
        Escondido,
        Nadando,
        Dormindo,
        Morto
    }

    [Serializable]
    public class AnimalLootDrop
    {
        public string ItemId { get; set; }
        public int Quantity { get; set; }
    }

    [Serializable]
    public class AnimalData
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string CustomName { get; set; }
        public AnimalSpecies Species { get; set; }
        public string Biome { get; set; }
        public float X { get; set; }
        public float Y { get; set; }
        public float HomeX { get; set; }
        public float HomeY { get; set; }
        public float TargetX { get; set; }
        public float TargetY { get; set; }
        public float MoveSpeed { get; set; }
        public int Facing { get; set; } // 0=Down, 1=Up, 2=Left, 3=Right
        public AnimalState State { get; set; }
        public float StateTimer { get; set; }
        public float AnimPhase { get; set; }
        public int Friendship { get; set; } // 0..1000
        public int Hunger { get; set; }     // 0..100
        public bool FedToday { get; set; }
        public bool PettedToday { get; set; }
        public bool HasProductReady { get; set; }
        public string ProductItemId { get; set; }
        public bool CanSwim { get; set; }
        public bool IsSkittish { get; set; }
        public string SpriteKey { get; set; }
        public string ColorVariant { get; set; }
        public bool IsWildControlled { get; set; }
        public float InteractionAnimTimer { get; set; }

        public int Affection
        {
            get { return Math.Max(0, Math.Min(100, Friendship / 10)); }
            set { Friendship = Math.Max(0, Math.Min(1000, value * 10)); }
        }

        // Combat, Hunting, Health & Flee AI Properties
        public int HP { get; set; }
        public int MaxHP { get; set; }
        public int Resistance { get; set; }
        public float DetectionRadius { get; set; }
        public float FleeSpeedMultiplier { get; set; }
        public float AlertTimer { get; set; }
        public float HitFlashTimer { get; set; }
        public bool IsWounded { get; set; }
        public bool IsDying { get; set; }
        public float DeathAnimProgress { get; set; }
        public float CorpseRemainTimer { get; set; }
        public bool IsDeadAndRemoved { get; set; }
        public bool DropsGenerated { get; set; }
        public float WingFlapPhase { get; set; }
        public float ZigZagTimer { get; set; }
        public int ZigZagSign { get; set; }
        public float WaterSplashTimer { get; set; }
        public bool WasInWaterLastFrame { get; set; }

        // Egg Laying Production Cycle Properties
        public float EggLayTimerHours { get; set; }
        public float EggLayRequiredHours { get; set; }

        // Domestication, Capture, Calling, Breeding & Offspring Growth (persisted in Save/Load)
        public AnimalOwnershipState OwnershipState { get; set; }
        public AnimalSex Sex { get; set; }
        public bool IsTrappedInSnare { get; set; }
        public bool IsBaby { get; set; }
        public int GrowthDays { get; set; }
        public int GrowthRequiredDays { get; set; }
        public bool IsPregnant { get; set; }
        public int PregnancyDaysRemaining { get; set; }
        public int BreedingCooldownDays { get; set; }
        public int DomesticationAttempts { get; set; }
        public float DomesticationCooldownTimer { get; set; }
        public string CapturedDateLabel { get; set; }
        public string DomesticatedDateLabel { get; set; }
        public string LastFedDayKey { get; set; }
        public bool IsFollowingPlayerCall { get; set; }
        public float FollowCallTimer { get; set; }
        public float AttackCooldown { get; set; }
        public bool IsSubmerged { get; set; }

        [NonSerialized] internal Queue<Point> GridPath = new Queue<Point>();
        [NonSerialized] internal Point ActiveWaypoint = new Point(int.MinValue, int.MinValue);

        public void EnsureGridPath()
        {
            if (GridPath == null) GridPath = new Queue<Point>();
        }

        public bool IsAtTileCenter(float epsilon = 0.001f)
        {
            return Math.Abs(X - (float)Math.Round(X)) <= epsilon
                && Math.Abs(Y - (float)Math.Round(Y)) <= epsilon;
        }
        public float EggLayAnimTimer { get; set; }
        public bool HasWaterAccessToday { get; set; }

        public AnimalData()
        {
            MaxHP = 20;
            HP = 20;
            Resistance = 0;
            DetectionRadius = 3.5f;
            FleeSpeedMultiplier = 1.95f;
            ZigZagSign = 1;
            EggLayRequiredHours = 12f;
            HasWaterAccessToday = true;
        }

        public string GetDisplayName()
        {
            return !string.IsNullOrEmpty(CustomName) ? CustomName : Name;
        }

        public int GetHearts()
        {
            return Math.Max(0, Math.Min(10, Friendship / 100));
        }

        public string GetSpeciesName()
        {
            switch (Species)
            {
                case AnimalSpecies.Galinha: return "Galinha Caipira";
                case AnimalSpecies.Pato: return "Pato do Córrego";
                case AnimalSpecies.Coelho: return "Coelho Silvestre";
                case AnimalSpecies.Paca: return "Paca Amazônica";
                default: return Species.ToString();
            }
        }

        public string GetStateName()
        {
            switch (State)
            {
                case AnimalState.Parado: return "Parado / Observando";
                case AnimalState.Caminhando: return "Caminhando";
                case AnimalState.Alimentando: return "Alimentando-se";
                case AnimalState.Descansando: return "Descansando";
                case AnimalState.Alertado: return "Alertado (!)";
                case AnimalState.Fugindo: return "Fugindo!";
                case AnimalState.Escondido: return "Escondido na Vegetação";
                case AnimalState.Nadando: return "Nadando no Córrego";
                case AnimalState.Dormindo: return "Dormindo (Zzz)";
                case AnimalState.Morto: return "Abatido";
                default: return State.ToString();
            }
        }

        public static string GetDefaultSpriteKeyForSpecies(AnimalSpecies species)
        {
            switch (species)
            {
                case AnimalSpecies.Pato: return "Animals/Patos/pato_real.png";
                case AnimalSpecies.Galinha: return "Animals/Galinhas/galinha_branca.png";
                case AnimalSpecies.Paca: return "Animals/Pacas/paca_pintada.png";
                case AnimalSpecies.Jacare: return "Animals/Jacares/jacare.png";
                default: return "Animals/Coelhos/coelho_branco.png";
            }
        }

        public void NormalizeSpriteKey()
        {
            if (GrowthRequiredDays <= 0) GrowthRequiredDays = 5;
            if (string.IsNullOrEmpty(SpriteKey))
            {
                SpriteKey = GetDefaultSpriteKeyForSpecies(Species);
                return;
            }
            string norm = SpriteKey.Replace('\\', '/').TrimStart('/');
            if (string.Equals(norm, "Animals/Pacas/paca_floresta.png", StringComparison.OrdinalIgnoreCase))
                norm = "Animals/Pacas/paca_nativa.png";

            // Ensure species folder matches valid assets on disk (fixes legacy/corrupted duck or animal keys)
            if (Species == AnimalSpecies.Pato && !norm.StartsWith("Animals/Patos/", StringComparison.OrdinalIgnoreCase))
                norm = "Animals/Patos/pato_real.png";
            else if (Species == AnimalSpecies.Galinha && !norm.StartsWith("Animals/Galinhas/", StringComparison.OrdinalIgnoreCase))
                norm = "Animals/Galinhas/galinha_branca.png";
            else if (Species == AnimalSpecies.Coelho && !norm.StartsWith("Animals/Coelhos/", StringComparison.OrdinalIgnoreCase))
                norm = "Animals/Coelhos/coelho_branco.png";
            else if (Species == AnimalSpecies.Paca && !norm.StartsWith("Animals/Pacas/", StringComparison.OrdinalIgnoreCase))
                norm = "Animals/Pacas/paca_pintada.png";
            else if (Species == AnimalSpecies.Jacare && !norm.StartsWith("Animals/Jacares/", StringComparison.OrdinalIgnoreCase))
                norm = "Animals/Jacares/jacare.png";

            SpriteKey = norm;
        }

        public string GetSpeciesLabel()
        {
            return GetSpeciesName();
        }

        public string GetOwnershipStatusLabel()
        {
            if (IsBaby) return "Filhote (" + GrowthDays + "/" + Math.Max(1, GrowthRequiredDays) + " dias)";
            if (IsPregnant) return "Gestante (" + PregnancyDaysRemaining + "d)";
            if (IsTrappedInSnare) return "Capturado (Armadilha)";
            if (OwnershipState == AnimalOwnershipState.Domesticated) return FedToday ? "Domesticado • Alimentado" : "Domesticado";
            if (OwnershipState == AnimalOwnershipState.Captured) return "Capturado (Acaricie para domesticar)";
            return "Selvagem";
        }

        public string GetCurrentAnimationSpriteKey(float elapsedSeconds)
        {
            NormalizeSpriteKey();
            return BuildAnimationSpriteKeyFromBase(SpriteKey, elapsedSeconds);
        }

        public string GetSpeciesFallbackAnimationSpriteKey(float elapsedSeconds)
        {
            return BuildAnimationSpriteKeyFromBase(GetDefaultSpriteKeyForSpecies(Species), elapsedSeconds);
        }

        private string BuildAnimationSpriteKeyFromBase(string baseSpritePath, float elapsedSeconds)
        {
            if (string.IsNullOrEmpty(baseSpritePath))
                return baseSpritePath;

            string baseKey = baseSpritePath.EndsWith(".png", StringComparison.OrdinalIgnoreCase)
                ? baseSpritePath.Substring(0, baseSpritePath.Length - 4)
                : baseSpritePath;

            string suffix = "_idle";
            int frame2 = (((int)Math.Floor(AnimPhase * 0.65f)) & 1);
            int runFrame2 = (((int)Math.Floor((Species == AnimalSpecies.Galinha ? WingFlapPhase : AnimPhase) * 0.85f)) & 1);
            int swimFrame2 = (((int)Math.Floor((AnimPhase + elapsedSeconds * 3.2f) * 0.7f)) & 1);

            switch (State)
            {
                case AnimalState.Caminhando:
                    suffix = frame2 == 0 ? "_walk_0" : "_walk_1";
                    break;
                case AnimalState.Fugindo:
                    suffix = runFrame2 == 0 ? "_run_0" : "_run_1";
                    break;
                case AnimalState.Alimentando:
                    suffix = (((int)Math.Floor(AnimPhase * 0.8f)) & 1) == 0 ? "_eat" : "_idle";
                    break;
                case AnimalState.Descansando:
                case AnimalState.Dormindo:
                case AnimalState.Escondido:
                    suffix = "_rest";
                    break;
                case AnimalState.Nadando:
                    suffix = swimFrame2 == 0 ? "_swim_0" : "_swim_1";
                    break;
                case AnimalState.Alertado:
                case AnimalState.Parado:
                default:
                    if (InteractionAnimTimer > 0f)
                        suffix = (((int)Math.Floor(InteractionAnimTimer * 10f)) & 1) == 0 ? "_run_0" : "_idle";
                    else
                        suffix = "_idle";
                    break;
            }

            return baseKey + suffix + ".png";
        }

        public void FaceToward(float targetX, float targetY)
        {
            float dx = targetX - X;
            float dy = targetY - Y;
            if (Math.Abs(dx) >= Math.Abs(dy))
                Facing = dx < 0f ? 2 : 3;
            else
                Facing = dy < 0f ? 1 : 0;
        }

        public int ApplyArrowDamage(int rawDamage, float sourceX, float sourceY)
        {
            if (IsDying || IsDeadAndRemoved || HP <= 0)
                return 0;

            int finalDmg = Math.Max(1, rawDamage - Resistance);
            HP = Math.Max(0, HP - finalDmg);
            HitFlashTimer = 0.38f;
            IsWounded = (HP > 0 && HP < MaxHP);

            if (HP <= 0)
            {
                IsDying = true;
                State = AnimalState.Morto;
                DeathAnimProgress = 0.01f;
                CorpseRemainTimer = 1.15f;
            }
            else
            {
                // Immediately flee away from the attacker/arrow impact!
                State = AnimalState.Fugindo;
                StateTimer = 2.6f;
                AlertTimer = 0f;
                float fdx = X - sourceX;
                float fdy = Y - sourceY;
                float len = (float)Math.Sqrt(fdx * fdx + fdy * fdy);
                if (len < 0.01f) { fdx = 1f; fdy = 0f; len = 1f; }
                TargetX = X + (fdx / len) * 5.0f;
                TargetY = Y + (fdy / len) * 5.0f;
            }

            return finalDmg;
        }

        public List<AnimalLootDrop> GenerateHuntingDropsOnce()
        {
            List<AnimalLootDrop> drops = new List<AnimalLootDrop>();
            if (DropsGenerated)
                return drops;

            DropsGenerated = true;
            switch (Species)
            {
                case AnimalSpecies.Galinha:
                    drops.Add(new AnimalLootDrop { ItemId = "carne", Quantity = 1 });
                    drops.Add(new AnimalLootDrop { ItemId = "pena", Quantity = 2 });
                    drops.Add(new AnimalLootDrop { ItemId = "osso", Quantity = 1 });
                    break;
                case AnimalSpecies.Pato:
                    drops.Add(new AnimalLootDrop { ItemId = "carne", Quantity = 1 });
                    drops.Add(new AnimalLootDrop { ItemId = "pena", Quantity = 2 });
                    drops.Add(new AnimalLootDrop { ItemId = "osso", Quantity = 1 });
                    break;
                case AnimalSpecies.Coelho:
                    drops.Add(new AnimalLootDrop { ItemId = "carne", Quantity = 1 });
                    drops.Add(new AnimalLootDrop { ItemId = "pele", Quantity = 1 });
                    drops.Add(new AnimalLootDrop { ItemId = "osso", Quantity = 1 });
                    break;
                case AnimalSpecies.Paca:
                    drops.Add(new AnimalLootDrop { ItemId = "carne", Quantity = 2 });
                    drops.Add(new AnimalLootDrop { ItemId = "pele", Quantity = 1 });
                    drops.Add(new AnimalLootDrop { ItemId = "osso", Quantity = 1 });
                    break;
            }
            return drops;
        }
    }
}
