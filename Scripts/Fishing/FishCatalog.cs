using System;
using System.Collections.Generic;

namespace VilaYacanto.Fishing
{
    [Serializable]
    public class FishCatalogEntry
    {
        public string FishId { get; set; }
        public int TimesCaught { get; set; }
        public float MaxWeightKg { get; set; }
    }

    public class FishCatalog
    {
        public Dictionary<string, FishCatalogEntry> Entries { get; private set; }
        public int FishingLevel { get; set; }
        public int FishingXP { get; set; }

        public FishCatalog()
        {
            Entries = new Dictionary<string, FishCatalogEntry>(StringComparer.OrdinalIgnoreCase);
            FishingLevel = 1;
            FishingXP = 0;
        }

        public bool RecordCatch(string fishId, float weightKg, out bool isNewRecord)
        {
            isNewRecord = false;
            FishCatalogEntry entry;
            bool isNewDiscovery = false;
            if (!Entries.TryGetValue(fishId, out entry))
            {
                entry = new FishCatalogEntry { FishId = fishId, TimesCaught = 0, MaxWeightKg = 0f };
                Entries[fishId] = entry;
                isNewDiscovery = true;
            }
            entry.TimesCaught++;
            if (weightKg > entry.MaxWeightKg)
            {
                entry.MaxWeightKg = weightKg;
                isNewRecord = true;
            }

            FishingXP += 15 + (isNewDiscovery ? 25 : 0);
            int nextReq = FishingLevel * 100;
            if (FishingXP >= nextReq)
            {
                FishingXP -= nextReq;
                FishingLevel++;
            }
            return isNewDiscovery;
        }

        public bool IsDiscovered(string fishId)
        {
            FishCatalogEntry e;
            return Entries.TryGetValue(fishId, out e) && e.TimesCaught > 0;
        }

        public int GetDiscoveredCount()
        {
            int c = 0;
            foreach (var kv in Entries)
                if (kv.Value.TimesCaught > 0) c++;
            return c;
        }

        public List<FishCatalogEntry> ExportEntries()
        {
            return new List<FishCatalogEntry>(Entries.Values);
        }

        public void ImportEntries(List<FishCatalogEntry> list, int level, int xp)
        {
            Entries.Clear();
            if (list != null)
            {
                for (int i = 0; i < list.Count; i++)
                    if (list[i] != null && !string.IsNullOrEmpty(list[i].FishId))
                        Entries[list[i].FishId] = list[i];
            }
            FishingLevel = Math.Max(1, level);
            FishingXP = Math.Max(0, xp);
        }
    }
}
