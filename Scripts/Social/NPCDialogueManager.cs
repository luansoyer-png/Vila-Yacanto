using System;
using System.Collections.Generic;
using VilaYacanto.Festivals;
using VilaYacanto.Inventory;
using VilaYacanto.NPCs;
using VilaYacanto.Story;
using VilaYacanto.Time;

namespace VilaYacanto.Social
{
    public enum DialogueCategory
    {
        Cumprimentos = 0,
        Cotidiano = 1,
        HistoriaPessoal = 2,
        Profissao = 3,
        Interesses = 4,
        VilaEMoradores = 5,
        ClimaEEstacao = 6,
        MemoriaAnterior = 7,
        DescobertaGosto = 8,
        EventosMundo = 9,
        Cronologia = 10,
        FestivalTemporal = 11,
        FofocaDaVila = 12,
        DicaSobrevivencia = 13
    }

    public enum DialogueInfoValidity
    {
        Permanente = 0,
        Sazonal = 1,
        Temporaria = 2,
        Desbloqueavel = 3,
        RelacionadaAoJogador = 4
    }

    public class SocialDialogueOption
    {
        public string Label { get; set; }
        public string NpcReply { get; set; }
        public int FriendshipDelta { get; set; }
        public string PlayerPreferenceTag { get; set; }
        public string RevealHintItemId { get; set; }
        public string UnlockedInteractionId { get; set; }
    }

    public class SocialConversationNode
    {
        public string DialogueId { get; set; }
        public DialogueCategory Category { get; set; }
        public DialogueInfoValidity Validity { get; set; }
        public string Topic { get; set; }
        public string NpcLine { get; set; }
        public bool IsOneTimeStory { get; set; }
        public string ExclusiveInteractionId { get; set; }
        public int MinHearts { get; set; }
        public SocialDialogueOption[] Options { get; set; } // Sempre exatamente 3 opções!
    }

    public class SocialReplyOutcome
    {
        public string ReplyText { get; set; }
        public int FriendshipApplied { get; set; }
        public string DiscoveredHintItemName { get; set; }
        public string UnlockedInteractionId { get; set; }
        public GiftReactionAnim ReactionAnim { get; set; }
    }

    /// <summary>
    /// Motor Central de Conversação 100% Local em C# com Bancos Exclusivos por Personagem,
    /// Controle Anti-Repetição (falas, assuntos, histórias únicas e opções), Consciência Cronológica,
    /// Validade Temporal de Festivais e Evolução por Amizade.
    /// </summary>
    public class NPCDialogueManager
    {
        public const int MaxTalkFriendshipPerDay = 20;

        public static int GetTotalDaysElapsed(TimeSystem time)
        {
            if (time == null) return 1;
            int seasonIndex = (int)time.CurrentSeason; // 0..3
            return Math.Max(1, (Math.Max(1, time.Year) - 1) * 112 + seasonIndex * 28 + Math.Max(1, time.Day));
        }

        public SocialConversationNode StartConversation(
            NPCData npc,
            TimeSystem time,
            string currentBiome,
            StoryManager story,
            InventorySystem inv,
            BrazilianFestivalsSystem festivals = null)
        {
            if (npc == null) return null;
            NPCProfile profile = NPCProfileRegistry.GetOrCreateProfile(npc);
            NPCMemoryRecord mem = NPCMemoryManager.GetOrCreate(story, npc.Id);

            DialogueBuildContext ctx = BuildContext(npc, profile, mem, time, currentBiome, story, festivals);
            List<SocialConversationNode> allCandidates = BuildCharacterCandidates(ctx);

            // 1. Filtra histórias únicas já contadas (nunca repete história antiga como novidade!) e requisitos de amizade
            List<SocialConversationNode> eligible = new List<SocialConversationNode>();
            for (int i = 0; i < allCandidates.Count; i++)
            {
                SocialConversationNode n = allCandidates[i];
                if (n == null || n.Options == null || n.Options.Length < 3) continue;
                if (n.MinHearts > ctx.Hearts) continue;
                if (n.IsOneTimeStory && NPCMemoryManager.HasToldStory(mem, n.DialogueId)) continue;
                eligible.Add(n);
            }

            if (eligible.Count == 0 && allCandidates.Count > 0)
            {
                // Fallback de segurança caso todas as histórias únicas tenham sido esgotadas
                for (int i = 0; i < allCandidates.Count; i++)
                {
                    if (allCandidates[i] != null && !allCandidates[i].IsOneTimeStory && allCandidates[i].MinHearts <= ctx.Hearts)
                        eligible.Add(allCandidates[i]);
                }
                if (eligible.Count == 0) eligible.Add(allCandidates[0]);
            }

            // 2. Seleção inteligente anti-repetição (prioridade narrativa preservada, mas evita repetir fala/assunto/opção)
            SocialConversationNode chosen = SelectBestNonRepeating(eligible, mem);

            if (chosen != null)
            {
                NPCMemoryManager.RecordDialogueShown(mem, chosen.DialogueId, chosen.Topic, chosen.IsOneTimeStory, chosen.Options);
            }
            return chosen;
        }

        public SocialReplyOutcome ChooseOption(
            NPCData npc,
            SocialConversationNode node,
            int optionIndex,
            StoryManager story,
            TimeSystem time,
            InventorySystem inv)
        {
            if (npc == null || node == null || node.Options == null || optionIndex < 0 || optionIndex >= node.Options.Length)
                return new SocialReplyOutcome { ReplyText = "Obrigado pela conversa!", ReactionAnim = GiftReactionAnim.NeutralNod };

            SocialDialogueOption opt = node.Options[optionIndex];
            NPCMemoryRecord mem = NPCMemoryManager.GetOrCreate(story, npc.Id);
            string today = NPCMemoryManager.BuildDayKey(time);

            if (!string.Equals(mem.LastTalkDayKey, today, StringComparison.OrdinalIgnoreCase))
            {
                mem.LastTalkDayKey = today;
                mem.TalkFriendshipGainedToday = 0;
            }

            int applied = 0;
            if (opt.FriendshipDelta > 0)
            {
                int allowed = Math.Max(0, MaxTalkFriendshipPerDay - mem.TalkFriendshipGainedToday);
                applied = Math.Min(opt.FriendshipDelta, allowed);
                if (applied > 0)
                {
                    npc.FriendshipPoints = Math.Min(1000, npc.FriendshipPoints + applied);
                    mem.TalkFriendshipGainedToday += applied;
                }
            }
            else if (opt.FriendshipDelta < 0)
            {
                applied = opt.FriendshipDelta;
                npc.FriendshipPoints = Math.Max(0, npc.FriendshipPoints + applied);
            }

            if (!string.IsNullOrEmpty(opt.PlayerPreferenceTag) && !mem.PlayerPreferencesNoted.Contains(opt.PlayerPreferenceTag))
                mem.PlayerPreferencesNoted.Add(opt.PlayerPreferenceTag);

            string discoveredName = null;
            if (!string.IsNullOrEmpty(opt.RevealHintItemId))
            {
                ItemDefinition def = inv != null ? inv.GetItemDef(opt.RevealHintItemId) : null;
                discoveredName = def != null ? def.Name : opt.RevealHintItemId;
                NPCMemoryManager.RecordDiscoveredPreference(mem, opt.RevealHintItemId, discoveredName, GiftClassification.Ama, "Conversa");
            }

            string unlockedInteraction = null;
            if (!string.IsNullOrEmpty(opt.UnlockedInteractionId))
            {
                NPCMemoryManager.RecordInteractionUnlocked(mem, opt.UnlockedInteractionId);
                unlockedInteraction = opt.UnlockedInteractionId;
            }

            GiftReactionAnim anim = applied > 0 ? GiftReactionAnim.WarmSmile
                : (applied < 0 ? GiftReactionAnim.DispleasedShake : GiftReactionAnim.NeutralNod);

            return new SocialReplyOutcome
            {
                ReplyText = string.Format("{0}: \"{1}\"", npc.Name, opt.NpcReply),
                FriendshipApplied = applied,
                DiscoveredHintItemName = discoveredName,
                UnlockedInteractionId = unlockedInteraction,
                ReactionAnim = anim
            };
        }

        /// <summary>
        /// Exposto para auditoria e testes de unicidade: retorna todos os candidatos construídos para o NPC no contexto atual.
        /// </summary>
        public List<SocialConversationNode> GetCandidatesForAudit(
            NPCData npc,
            TimeSystem time,
            string currentBiome,
            StoryManager story,
            BrazilianFestivalsSystem festivals = null)
        {
            if (npc == null) return new List<SocialConversationNode>();
            NPCProfile profile = NPCProfileRegistry.GetOrCreateProfile(npc);
            NPCMemoryRecord mem = NPCMemoryManager.GetOrCreate(story, npc.Id);
            DialogueBuildContext ctx = BuildContext(npc, profile, mem, time, currentBiome, story, festivals);
            return BuildCharacterCandidates(ctx);
        }

        private static DialogueBuildContext BuildContext(
            NPCData npc,
            NPCProfile profile,
            NPCMemoryRecord mem,
            TimeSystem time,
            string biome,
            StoryManager story,
            BrazilianFestivalsSystem festivals)
        {
            float h = time != null ? time.GetNormalizedHour24() : 12f;
            Season season = time != null ? time.CurrentSeason : Season.Primavera;
            int day = time != null ? time.Day : 1;
            int year = time != null ? time.Year : 1;
            StoryProgressData p = story != null ? story.Progress : null;

            DialogueBuildContext ctx = new DialogueBuildContext
            {
                Npc = npc,
                Profile = profile,
                Memory = mem,
                Time = time,
                Biome = biome ?? "",
                Story = story,
                Festivals = festivals,
                Season = season,
                Day = day,
                Year = year,
                TotalDays = GetTotalDaysElapsed(time),
                Hearts = npc.GetHearts(),
                Hour24 = h,
                IsRain = time != null && time.Weather == WeatherType.Chuvoso,
                IsNight = h >= 18.5f || h < 6f,
                HasP32 = p != null && p.PlaneP32Restored,
                HasBoat = p != null && p.BoatRestored,
                HasTemple = p != null && (p.TempleDiscovered || (p.DiscoveredBiomes != null && p.DiscoveredBiomes.Contains("Floresta_Templo")))
            };

            if (festivals != null && time != null)
            {
                List<FestivalDefinition> seasonFests = festivals.GetFestivalsForSeason(season);
                for (int i = 0; i < seasonFests.Count; i++)
                {
                    FestivalDefinition fd = seasonFests[i];
                    int startDay = BrazilianFestivalsSystem.GetStartDayForYear(fd, year);
                    int endDay = startDay + Math.Max(1, fd.DurationDays) - 1;

                    if (day >= startDay && day <= endDay && ctx.ActiveFestival == null)
                    {
                        ctx.ActiveFestival = fd;
                    }
                    else if (day == startDay - 1 && ctx.EveFestival == null)
                    {
                        ctx.EveFestival = fd;
                    }
                    else if (startDay - day >= 2 && startDay - day <= 5 && ctx.SoonFestival == null)
                    {
                        ctx.SoonFestival = fd;
                        ctx.SoonFestivalDaysLeft = startDay - day;
                        ctx.SoonFestivalStartDay = startDay;
                    }
                    else if (day - endDay >= 1 && day - endDay <= 3 && ctx.RecentPastFestival == null)
                    {
                        ctx.RecentPastFestival = fd;
                        ctx.RecentPastFestivalStartDay = startDay;
                    }
                }
            }

            return ctx;
        }

        private static List<SocialConversationNode> BuildCharacterCandidates(DialogueBuildContext ctx)
        {
            List<SocialConversationNode> list = new List<SocialConversationNode>();
            if (!NPCCharacterDialogueBank.TryBuildPrincipalCandidates(ctx, list))
            {
                NPCSecondaryDialogueBank.BuildSecondaryCandidates(ctx, list);
            }
            return list;
        }

        private static SocialConversationNode SelectBestNonRepeating(List<SocialConversationNode> eligible, NPCMemoryRecord mem)
        {
            if (eligible == null || eligible.Count == 0) return null;
            if (mem == null) return eligible[0];

            // Passo 1: Primeira escolha ideal — não visto recentemente E assunto não abordado recentemente
            for (int i = 0; i < eligible.Count; i++)
            {
                SocialConversationNode n = eligible[i];
                if (!mem.RecentDialogueIds.Contains(n.DialogueId) && !mem.RecentTopics.Contains(n.Topic))
                    return n;
            }

            // Passo 2: Não visto recentemente (mesmo que tópico parecido já tenha aparecido antes)
            for (int i = 0; i < eligible.Count; i++)
            {
                SocialConversationNode n = eligible[i];
                if (!mem.RecentDialogueIds.Contains(n.DialogueId))
                    return n;
            }

            // Passo 3: Todos os candidatos atuais já foram vistos — escolhe o mais antigo que NÃO seja o imediatamente anterior!
            SocialConversationNode best = null;
            int bestRecencyRank = int.MaxValue;
            for (int i = 0; i < eligible.Count; i++)
            {
                SocialConversationNode n = eligible[i];
                if (eligible.Count > 1 && string.Equals(n.DialogueId, mem.LastDialogueId, StringComparison.OrdinalIgnoreCase))
                    continue;
                int rank = mem.RecentDialogueIds.IndexOf(n.DialogueId);
                if (rank < 0) rank = -1;
                if (rank < bestRecencyRank)
                {
                    bestRecencyRank = rank;
                    best = n;
                }
            }
            return best ?? eligible[0];
        }
    }
}
