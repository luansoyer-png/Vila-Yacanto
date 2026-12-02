using System;
using System.Collections.Generic;
using VilaYacanto.Inventory;
using VilaYacanto.Time;

namespace VilaYacanto.Fishing
{
    public enum FishingPhase
    {
        Idle,
        Casting,
        WaitingForBite,
        Biting,
        Reeling,
        CaughtCelebration
    }

    public class FishingController
    {
        public static bool CheatMasterAnglerUnlocked;
        public FishingPhase Phase { get; private set; }
        public int BobberTileX { get; private set; }
        public int BobberTileY { get; private set; }
        public float PhaseTimer { get; private set; }
        public FishSpeciesDef HookedFish { get; private set; }
        public float HookedWeightKg { get; private set; }
        public bool LastWasNewDiscovery { get; private set; }
        public bool LastWasNewRecord { get; private set; }

        // Mini-game reeling bar (0..1)
        public float MarkerPos { get; private set; }
        public float MarkerDir { get; private set; }
        public float GreenZoneCenter { get; private set; }
        public float GreenZoneHalfWidth { get; private set; }
        public int HitsRequired { get; private set; }
        public int HitsLanded { get; private set; }

        private readonly Random _rng = new Random();

        public bool IsActive { get { return Phase != FishingPhase.Idle; } }

        public void StartCast(int waterTileX, int waterTileY, string biome, TimeSystem time, FishCatalog catalog)
        {
            BobberTileX = waterTileX;
            BobberTileY = waterTileY;
            Phase = FishingPhase.Casting;
            PhaseTimer = 0.35f;
            HookedFish = SelectFishForEnvironment(biome, time, catalog);
            if (HookedFish != null)
            {
                float w = HookedFish.MinWeightKg + (float)_rng.NextDouble() * (HookedFish.MaxWeightKg - HookedFish.MinWeightKg);
                HookedWeightKg = (float)Math.Round(w, 2);
            }
        }

        public void Cancel()
        {
            Phase = FishingPhase.Idle;
            HookedFish = null;
        }

        public FishSpeciesDef SelectFishForEnvironment(string biome, TimeSystem time, FishCatalog catalog)
        {
            bool isSaltwater = string.Equals(biome, "Praia", StringComparison.OrdinalIgnoreCase)
                            || string.Equals(biome, "Ilha_Ancestral", StringComparison.OrdinalIgnoreCase);
            float h = time != null ? time.GetNormalizedHour24() : 12f;
            bool isNight = (h >= 18.5f || h < 6.0f);
            bool isRain = (time != null && time.Weather == WeatherType.Chuvoso);
            Season curSeason = time != null ? time.CurrentSeason : Season.Primavera;
            int level = catalog != null ? catalog.FishingLevel : 1;

            List<FishSpeciesDef> pool = new List<FishSpeciesDef>();
            List<double> weights = new List<double>();
            double totalWeight = 0.0;

            foreach (FishSpeciesDef f in FishDatabase.AllSpecies)
            {
                // Strict habitat filter: never catch saltwater fish in freshwater rivers!
                if (isSaltwater)
                {
                    if (f.WaterType != FishWaterType.AguaSalgada && f.WaterType != FishWaterType.Estuarino)
                        continue;
                }
                else
                {
                    if (f.WaterType != FishWaterType.AguaDoce)
                        continue;
                }

                // Filtro rigoroso de Estação + Clima (Sol/Chuva) + Horário (Dia/Noite), liberado pelo cheat PESCADOR!
                if (!CheatMasterAnglerUnlocked && !f.IsAvailableIn(curSeason, isRain, isNight))
                    continue;

                double w = 10.0;
                switch (f.Rarity)
                {
                    case FishRarity.Comum: w = 52.0; break;
                    case FishRarity.Incomum: w = 28.0 + level * 1.5; break;
                    case FishRarity.Raro: w = 14.0 + level * 2.0; break;
                    case FishRarity.MuitoRaro: w = 5.0 + level * 1.5; break;
                }

                // Biome habitat affinities
                if (biome == "Fazenda" && (f.Id == "peixe_lambari" || f.Id == "peixe_tilapia" || f.Id == "peixe_traira" || f.Id == "peixe_piau")) w *= 1.6;
                if (biome == "Vila" && (f.Id == "peixe_dourado" || f.Id == "peixe_tucunare" || f.Id == "peixe_tambaqui" || f.Id == "peixe_pirarucu")) w *= 1.6;
                if (biome == "Montanha" && (f.Id == "peixe_piraputanga" || f.Id == "peixe_matrinxa" || f.Id == "peixe_jundia" || f.Id == "peixe_jau")) w *= 1.8;
                if ((biome == "Floresta_Templo" || biome == "Floresta") && (f.Id == "peixe_arowana" || f.Id == "peixe_surubim_chuva" || f.Id == "peixe_apapa" || f.Id == "peixe_mandi_lua")) w *= 1.9;

                if (f.PrefersNight && isNight) w *= 1.6;
                if (f.PrefersRain && isRain) w *= 1.5;

                pool.Add(f);
                weights.Add(w);
                totalWeight += w;
            }

            if (pool.Count == 0)
            {
                // Fallback seguro caso combinação extrema em bioma de água salgada não tenha peixe específico
                for (int i = 0; i < FishDatabase.AllSpecies.Count; i++)
                {
                    FishSpeciesDef f = FishDatabase.AllSpecies[i];
                    if (isSaltwater ? (f.WaterType != FishWaterType.AguaDoce) : (f.WaterType == FishWaterType.AguaDoce))
                        return f;
                }
                return FishDatabase.AllSpecies[0];
            }

            double roll = _rng.NextDouble() * totalWeight;
            double acc = 0.0;
            for (int i = 0; i < pool.Count; i++)
            {
                acc += weights[i];
                if (roll <= acc) return pool[i];
            }
            return pool[pool.Count - 1];
        }

        public void Update(float dt)
        {
            if (Phase == FishingPhase.Idle) return;

            if (Phase == FishingPhase.Casting)
            {
                PhaseTimer -= dt;
                if (PhaseTimer <= 0f)
                {
                    Phase = FishingPhase.WaitingForBite;
                    PhaseTimer = 1.4f + (float)_rng.NextDouble() * 2.0f;
                }
            }
            else if (Phase == FishingPhase.WaitingForBite)
            {
                PhaseTimer -= dt;
                if (PhaseTimer <= 0f)
                {
                    Phase = FishingPhase.Biting;
                    PhaseTimer = 1.65f; // Reaction window
                }
            }
            else if (Phase == FishingPhase.Biting)
            {
                PhaseTimer -= dt;
                if (PhaseTimer <= 0f)
                {
                    // Missed bite
                    Phase = FishingPhase.Idle;
                    HookedFish = null;
                }
            }
            else if (Phase == FishingPhase.Reeling)
            {
                int diff = HookedFish != null ? HookedFish.Difficulty : 3;
                float speed = 0.95f + diff * 0.14f;
                MarkerPos += MarkerDir * speed * dt;
                if (MarkerPos >= 1f) { MarkerPos = 1f; MarkerDir = -1f; }
                else if (MarkerPos <= 0f) { MarkerPos = 0f; MarkerDir = 1f; }

                PhaseTimer -= dt;
                if (PhaseTimer <= 0f)
                {
                    Phase = FishingPhase.Idle;
                    HookedFish = null;
                }
            }
            else if (Phase == FishingPhase.CaughtCelebration)
            {
                PhaseTimer -= dt;
                if (PhaseTimer <= 0f)
                    Phase = FishingPhase.Idle;
            }
        }

        /// <summary>
        /// Called when player presses Space / Left Click during fishing.
        /// Returns status message if an event occurred.
        /// </summary>
        public string HandleActionInput(InventorySystem inv, FishInventory fishInv, FishCatalog catalog, out bool caughtNow)
        {
            caughtNow = false;
            if (Phase == FishingPhase.WaitingForBite)
            {
                Cancel();
                return "Puxou cedo demais! Aguarde o peixe morder (!).";
            }
            if (Phase == FishingPhase.Biting)
            {
                Phase = FishingPhase.Reeling;
                int diff = HookedFish != null ? HookedFish.Difficulty : 3;
                MarkerPos = 0.05f;
                MarkerDir = 1f;
                GreenZoneCenter = 0.35f + (float)_rng.NextDouble() * 0.30f;
                GreenZoneHalfWidth = Math.Max(0.11f, 0.24f - diff * 0.013f);
                HitsRequired = diff >= 7 ? 2 : 1;
                HitsLanded = 0;
                PhaseTimer = 7.0f;
                return "Peixe fisgado! Aperte [Espaço] quando o cursor passar na faixa verde!";
            }
            if (Phase == FishingPhase.Reeling)
            {
                if (Math.Abs(MarkerPos - GreenZoneCenter) <= GreenZoneHalfWidth)
                {
                    HitsLanded++;
                    if (HitsLanded >= HitsRequired)
                    {
                        caughtNow = true;
                        bool isNewRec;
                        LastWasNewDiscovery = catalog.RecordCatch(HookedFish.Id, HookedWeightKg, out isNewRec);
                        LastWasNewRecord = isNewRec;
                        fishInv.AddCaughtFish(inv, HookedFish, HookedWeightKg);
                        Phase = FishingPhase.CaughtCelebration;
                        PhaseTimer = 2.4f;
                        string badge = LastWasNewDiscovery ? " [NOVO NO CATÁLOGO!]" : (isNewRec ? " [RECORDE DE PESO!]" : "");
                        return string.Format("Pescou {0} ({1:F2} kg • {2})!{3}",
                            HookedFish.Name, HookedWeightKg, HookedFish.GetRarityName(), badge);
                    }
                    else
                    {
                        GreenZoneCenter = 0.25f + (float)_rng.NextDouble() * 0.50f;
                        return "Boa! Puxe mais uma vez na faixa verde para trazer o peixe!";
                    }
                }
                else
                {
                    Cancel();
                    return "A linha escapou! Tente novamente quando o cursor cruzar a zona verde.";
                }
            }
            if (Phase == FishingPhase.CaughtCelebration)
            {
                Phase = FishingPhase.Idle;
            }
            return null;
        }
    }
}
