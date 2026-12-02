using System;
using System.Collections.Generic;
using VilaYacanto.Story;
using VilaYacanto.Time;

namespace VilaYacanto.Social
{
    [Serializable]
    public class DiscoveredPreferenceEntry
    {
        public string ItemId { get; set; }
        public string ItemName { get; set; }
        public int Classification { get; set; } // GiftClassification
        public string Source { get; set; } // "Presente" ou "Conversa"
    }

    [Serializable]
    public class GiftHistoryEntry
    {
        public string ItemId { get; set; }
        public string ItemName { get; set; }
        public int Classification { get; set; }
        public string DayKey { get; set; }
    }

    /// <summary>
    /// Memória individual e persistente de cada NPC de Vila Yacanto (salva dentro de StoryProgressData -> GameSaveData).
    /// </summary>
    [Serializable]
    public class NPCMemoryRecord
    {
        public string NpcId { get; set; }
        public bool HasMet { get; set; }
        public int TotalConversations { get; set; }
        public string LastTalkDayKey { get; set; }
        public int TalkFriendshipGainedToday { get; set; }
        public string LastGiftDayKey { get; set; }
        public string LastGiftItemName { get; set; }
        public int LastGiftClassification { get; set; } // -1 = nenhum
        public List<string> RecentDialogueIds { get; set; }
        public List<string> DiscussedTopics { get; set; }
        public List<string> RecentTopics { get; set; }
        public List<string> RecentOptionLabels { get; set; }
        public List<string> ToldStoryIds { get; set; }
        public List<string> UnlockedInteractions { get; set; }
        public string LastDialogueId { get; set; }
        public List<string> PlayerPreferencesNoted { get; set; }
        public List<GiftHistoryEntry> ReceivedGifts { get; set; }
        public List<string> LovedGiftsReceived { get; set; }
        public List<string> HatedGiftsReceived { get; set; }
        public List<DiscoveredPreferenceEntry> DiscoveredPreferences { get; set; }
        public List<string> CompletedMissions { get; set; }
        public List<string> WitnessedEvents { get; set; }
        public List<string> Promises { get; set; }

        public NPCMemoryRecord()
        {
            LastGiftClassification = -1;
            RecentDialogueIds = new List<string>();
            DiscussedTopics = new List<string>();
            RecentTopics = new List<string>();
            RecentOptionLabels = new List<string>();
            ToldStoryIds = new List<string>();
            UnlockedInteractions = new List<string>();
            PlayerPreferencesNoted = new List<string>();
            ReceivedGifts = new List<GiftHistoryEntry>();
            LovedGiftsReceived = new List<string>();
            HatedGiftsReceived = new List<string>();
            DiscoveredPreferences = new List<DiscoveredPreferenceEntry>();
            CompletedMissions = new List<string>();
            WitnessedEvents = new List<string>();
            Promises = new List<string>();
        }
    }

    public static class NPCMemoryManager
    {
        public const int MaxRecentDialogueHistory = 14;
        public const int MaxRecentTopicHistory = 6;
        public const int MaxRecentOptionHistory = 12;

        public static string BuildDayKey(TimeSystem time)
        {
            if (time == null) return "A1-Primavera-D1";
            return string.Format("A{0}-{1}-D{2}", time.Year, time.CurrentSeason, time.Day);
        }

        public static NPCMemoryRecord GetOrCreate(StoryManager story, string npcId)
        {
            if (story == null || story.Progress == null || string.IsNullOrEmpty(npcId))
                return new NPCMemoryRecord { NpcId = npcId ?? "" };

            if (story.Progress.NpcMemories == null)
                story.Progress.NpcMemories = new List<NPCMemoryRecord>();

            for (int i = 0; i < story.Progress.NpcMemories.Count; i++)
            {
                if (string.Equals(story.Progress.NpcMemories[i].NpcId, npcId, StringComparison.OrdinalIgnoreCase))
                {
                    EnsureLists(story.Progress.NpcMemories[i]);
                    return story.Progress.NpcMemories[i];
                }
            }

            NPCMemoryRecord rec = new NPCMemoryRecord { NpcId = npcId };
            story.Progress.NpcMemories.Add(rec);
            return rec;
        }

        private static void EnsureLists(NPCMemoryRecord r)
        {
            if (r.RecentDialogueIds == null) r.RecentDialogueIds = new List<string>();
            if (r.DiscussedTopics == null) r.DiscussedTopics = new List<string>();
            if (r.RecentTopics == null) r.RecentTopics = new List<string>();
            if (r.RecentOptionLabels == null) r.RecentOptionLabels = new List<string>();
            if (r.ToldStoryIds == null) r.ToldStoryIds = new List<string>();
            if (r.UnlockedInteractions == null) r.UnlockedInteractions = new List<string>();
            if (r.PlayerPreferencesNoted == null) r.PlayerPreferencesNoted = new List<string>();
            if (r.ReceivedGifts == null) r.ReceivedGifts = new List<GiftHistoryEntry>();
            if (r.LovedGiftsReceived == null) r.LovedGiftsReceived = new List<string>();
            if (r.HatedGiftsReceived == null) r.HatedGiftsReceived = new List<string>();
            if (r.DiscoveredPreferences == null) r.DiscoveredPreferences = new List<DiscoveredPreferenceEntry>();
            if (r.CompletedMissions == null) r.CompletedMissions = new List<string>();
            if (r.WitnessedEvents == null) r.WitnessedEvents = new List<string>();
            if (r.Promises == null) r.Promises = new List<string>();
        }

        public static void RecordDialogueShown(NPCMemoryRecord mem, string dialogueId, string topic, bool isOneTimeStory = false, SocialDialogueOption[] options = null)
        {
            if (mem == null) return;
            EnsureLists(mem);
            mem.HasMet = true;
            mem.TotalConversations++;
            if (!string.IsNullOrEmpty(dialogueId))
            {
                mem.LastDialogueId = dialogueId;
                mem.RecentDialogueIds.Remove(dialogueId);
                mem.RecentDialogueIds.Add(dialogueId);
                while (mem.RecentDialogueIds.Count > MaxRecentDialogueHistory)
                    mem.RecentDialogueIds.RemoveAt(0);
                if (isOneTimeStory && !mem.ToldStoryIds.Contains(dialogueId))
                    mem.ToldStoryIds.Add(dialogueId);
            }
            if (!string.IsNullOrEmpty(topic))
            {
                if (!mem.DiscussedTopics.Contains(topic))
                    mem.DiscussedTopics.Add(topic);
                mem.RecentTopics.Remove(topic);
                mem.RecentTopics.Add(topic);
                while (mem.RecentTopics.Count > MaxRecentTopicHistory)
                    mem.RecentTopics.RemoveAt(0);
            }
            if (options != null)
            {
                for (int i = 0; i < options.Length; i++)
                {
                    if (options[i] != null && !string.IsNullOrEmpty(options[i].Label))
                    {
                        mem.RecentOptionLabels.Remove(options[i].Label);
                        mem.RecentOptionLabels.Add(options[i].Label);
                        while (mem.RecentOptionLabels.Count > MaxRecentOptionHistory)
                            mem.RecentOptionLabels.RemoveAt(0);
                    }
                }
            }
        }

        public static bool HasToldStory(NPCMemoryRecord mem, string dialogueId)
        {
            return mem != null && mem.ToldStoryIds != null && mem.ToldStoryIds.Contains(dialogueId);
        }

        public static void RecordInteractionUnlocked(NPCMemoryRecord mem, string interactionId)
        {
            if (mem == null || string.IsNullOrEmpty(interactionId)) return;
            EnsureLists(mem);
            if (!mem.UnlockedInteractions.Contains(interactionId))
                mem.UnlockedInteractions.Add(interactionId);
        }

        public static bool HasUnlockedInteraction(NPCMemoryRecord mem, string interactionId)
        {
            return mem != null && mem.UnlockedInteractions != null && mem.UnlockedInteractions.Contains(interactionId);
        }

        public static void RecordDiscoveredPreference(NPCMemoryRecord mem, string itemId, string itemName, GiftClassification cls, string source)
        {
            if (mem == null || string.IsNullOrEmpty(itemId)) return;
            EnsureLists(mem);
            for (int i = 0; i < mem.DiscoveredPreferences.Count; i++)
            {
                if (string.Equals(mem.DiscoveredPreferences[i].ItemId, itemId, StringComparison.OrdinalIgnoreCase))
                    return;
            }
            mem.DiscoveredPreferences.Add(new DiscoveredPreferenceEntry
            {
                ItemId = itemId,
                ItemName = string.IsNullOrEmpty(itemName) ? itemId : itemName,
                Classification = (int)cls,
                Source = source
            });
        }
    }
}
