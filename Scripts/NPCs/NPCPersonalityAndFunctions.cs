using System;
using System.Collections.Generic;
using VilaYacanto.Crafting;
using VilaYacanto.Inventory;
using VilaYacanto.Story;
using VilaYacanto.Time;

namespace VilaYacanto.NPCs
{
    public class NPCInteractionOutcome
    {
        public string DialogueText { get; set; }
        public string BannerNotification { get; set; }
        public string UnlockedRecipeId { get; set; }
        public string UnlockedTattooId { get; set; }
        public string UnlockedCombatTechnique { get; set; }
        public string FieldNoteAdded { get; set; }
        public int BonusFriendship { get; set; }
        public int BonusCombatXP { get; set; }
    }

    /// <summary>
    /// Motor de Personalidade, História, Memória e Funções Únicas dos 7 NPCs principais de Vila Yacanto:
    /// Seu Antônio (Acampador), Lanita (Cozinheira), Luan (Mochileiro), Ytalo (Garoto Pescador),
    /// Elisa (Tatuadora), Wagner (Biólogo) e Danilo (Lutador).
    /// </summary>
    public static class NPCPersonalityAndFunctions
    {
        public static readonly string[] AntonioActiveEncounterLines =
        {
            "Seu Antônio: Ei! Espere aí! Graças a Deus encontrei você! Está ferido? Consegue se levantar direito?",
            "Seu Antônio: Eu estava acampando ali na mata quando ouvi o estrondo da queda do avião P-32. Levei um baita susto e corri para me proteger, mas depois voltei para procurar sobreviventes.",
            "Seu Antônio: Percebo que você está bem desorientado... bateu a cabeça e não lembra do passado, não é? Calma, respire fundo.",
            "Seu Antônio: Conheço esta região como a palma da mão. Pode usar a minha barraca ali adiante para descansar sempre que precisar — e repare que a terra ao redor dos destroços é extraordinariamente fértil!",
            "Seu Antônio: Quando recuperar o fôlego, siga a trilha para leste até Vila Yacanto. E sempre que quiser aprender sobre acampamento, fogueiras e sobrevivência na mata, pode contar comigo."
        };

        public static string GetAntonioEncounterFullDialogue()
        {
            return string.Join("\n\n", AntonioActiveEncounterLines);
        }

        private static void EnsureStoryLists(StoryProgressData p)
        {
            if (p == null) return;
            if (p.NpcMemoryFlags == null) p.NpcMemoryFlags = new List<string>();
            if (p.TaughtCulinaryRecipes == null) p.TaughtCulinaryRecipes = new List<string>();
            if (p.UnlockedTattoos == null) p.UnlockedTattoos = new List<string>();
            if (p.WagnerFieldNotes == null) p.WagnerFieldNotes = new List<string>();
            if (p.UnlockedCombatTechniques == null) p.UnlockedCombatTechniques = new List<string>();
        }

        private static bool HasMemory(StoryProgressData p, string flag)
        {
            return p != null && p.NpcMemoryFlags != null && p.NpcMemoryFlags.Contains(flag);
        }

        private static void Remember(StoryProgressData p, string flag)
        {
            if (p == null) return;
            EnsureStoryLists(p);
            if (!p.NpcMemoryFlags.Contains(flag)) p.NpcMemoryFlags.Add(flag);
        }

        public static bool IsFeaturedCharacterNpc(string npcId)
        {
            if (string.IsNullOrEmpty(npcId)) return false;
            return npcId == "NPC_11_Antonio"
                || npcId == "NPC_LR_Lanita"
                || npcId == "NPC_LR_Luan"
                || npcId == "NPC_LR_Ytalo"
                || npcId == "NPC_LR_Elisa"
                || npcId == "NPC_LR_Wagner"
                || npcId == "NPC_LR_Danilo";
        }

        /// <summary>
        /// Constrói diálogo vivo, não-repetitivo e com memória + executa a função real de cada NPC
        /// (ensinar receitas, catalogar biologia, sessões de treino, tatuagens cosméticas, histórias e pesca).
        /// </summary>
        public static NPCInteractionOutcome BuildContextualInteraction(
            NPCData npc,
            TimeSystem time,
            string currentBiome,
            StoryManager story,
            InventorySystem inv,
            CraftingSystem crafting)
        {
            if (npc == null) return null;
            StoryProgressData prog = story != null ? story.Progress : null;
            EnsureStoryLists(prog);

            float h = time != null ? time.GetNormalizedHour24() : 12f;
            bool isRain = time != null && time.Weather == WeatherType.Chuvoso;
            bool isMorning = h >= 6f && h < 11.5f;
            bool isNight = h >= 18.5f || h < 6f;
            int hearts = npc.GetHearts();

            InventorySlot held = inv != null ? inv.GetSelectedSlot() : null;
            string heldId = (held != null && !held.IsEmpty()) ? held.ItemId : "";

            switch (npc.Id)
            {
                case "NPC_11_Antonio":
                    return InteractAntonio(npc, prog, currentBiome, isMorning, isNight, isRain, hearts);
                case "NPC_LR_Lanita":
                    return InteractLanita(npc, prog, isMorning, isNight, isRain, hearts, heldId, crafting);
                case "NPC_LR_Luan":
                    return InteractLuan(npc, prog, currentBiome, isMorning, isNight, isRain, hearts);
                case "NPC_LR_Ytalo":
                    return InteractYtalo(npc, prog, currentBiome, isMorning, isNight, isRain, hearts);
                case "NPC_LR_Elisa":
                    return InteractElisa(npc, prog, isMorning, isNight, isRain, hearts);
                case "NPC_LR_Wagner":
                    return InteractWagner(npc, prog, isMorning, isNight, isRain, hearts, heldId);
                case "NPC_LR_Danilo":
                    return InteractDanilo(npc, prog, isMorning, isNight, isRain, hearts, heldId);
                default:
                    return null;
            }
        }

        private static NPCInteractionOutcome InteractAntonio(NPCData npc, StoryProgressData prog, string biome, bool morning, bool night, bool rain, int hearts)
        {
            var res = new NPCInteractionOutcome { BonusFriendship = 15 };
            if (prog != null && !prog.AntonioActiveEncounterCompleted)
            {
                prog.AntonioActiveEncounterCompleted = true;
                prog.AntonioMet = true;
                prog.AntonioTentUnlocked = true;
                Remember(prog, "antonio_intro_done");
                res.DialogueText = GetAntonioEncounterFullDialogue();
                res.BannerNotification = "Seu Antônio liberou sua barraca para descanso e compartilhou o segredo do solo fértil!";
                return res;
            }
            if (rain)
                res.DialogueText = "Chuva fechada na mata! Sempre mantenha um pouco de sílex seco e madeira guardada para reacender a fogueira quando o tempo abrir.";
            else if (night)
                res.DialogueText = "À noite a floresta muda de ritmo. Perto da minha fogueira e das tochas da vila você fica protegido — não se arrisque no escuro sem preparo.";
            else if (!HasMemory(prog, "antonio_soil_tip"))
            {
                Remember(prog, "antonio_soil_tip");
                res.DialogueText = "Já reparou naquela terra escura perto dos destroços do P-32? Eu acampo aqui há anos e nunca vi solo tão fértil — suas plantações crescem o dobro ali!";
            }
            else if (hearts >= 4 && !HasMemory(prog, "antonio_luan_comment"))
            {
                Remember(prog, "antonio_luan_comment");
                res.DialogueText = "O Luan vive passando pelo meu acampamento para trocar histórias de estrada. Garoto esperto, mas ainda precisa aprender a escolher lenha seca de verdade!";
            }
            else if (morning)
                res.DialogueText = "Bom dia! Já conferi o entorno da barraca cedo. Se precisar descansar ou preparar carvão vegetal na fogueira, fique à vontade.";
            else
                res.DialogueText = "Cada trilha ao redor da fazenda guarda recursos diferentes. Observe bem os sinais da mata e nunca subestime o cair da noite.";
            return res;
        }

        private static NPCInteractionOutcome InteractLanita(NPCData npc, StoryProgressData prog, bool morning, bool night, bool rain, int hearts, string heldId, CraftingSystem crafting)
        {
            var res = new NPCInteractionOutcome { BonusFriendship = 20 };

            // Reação especial quando o jogador traz ingredientes amazônicos interessantes!
            if (!string.IsNullOrEmpty(heldId) && (heldId == "mandioca" || heldId == "maracuja" || heldId == "cafe" || heldId == "cacau" || heldId == "tomate" || heldId == "milho"))
            {
                res.DialogueText = string.Format("Uau, você trouxe {0} fresquinho(a)! O aroma está incrível! Ingredientes da região fazem toda a diferença nas minhas receitas amazônicas.", heldId.Replace('_', ' '));
                res.BonusFriendship = 35;
                return res;
            }

            // Sistema progressivo de aprendizado de receitas culinárias (desbloqueia no Crafting e no Manual!)
            string[,] recipesByHearts =
            {
                { "rec_caldo_mandioca",       "0", "Caldo de Mandioca Amazônico", "Mandioca + Cebolinha" },
                { "rec_moqueca_amazonica",    "1", "Moqueca Amazônica",           "Carne/Peixe + Tomate + Pimentão" },
                { "rec_bolo_milho_lanita",    "2", "Bolo de Milho da Lanita",     "Milho + Cana-de-açúcar" },
                { "rec_suco_maracuja_especial","3","Suco Cremoso de Maracujá",    "Maracujá + Cana-de-açúcar" }
            };
            for (int i = 0; i < recipesByHearts.GetLength(0); i++)
            {
                string rId = recipesByHearts[i, 0];
                int reqH = int.Parse(recipesByHearts[i, 1]);
                string rName = recipesByHearts[i, 2];
                string rIngs = recipesByHearts[i, 3];
                if (hearts >= reqH && prog != null && !prog.TaughtCulinaryRecipes.Contains(rId))
                {
                    prog.TaughtCulinaryRecipes.Add(rId);
                    if (crafting != null && !crafting.UnlockedRecipeIds.Contains(rId))
                        crafting.UnlockedRecipeIds.Add(rId);
                    res.UnlockedRecipeId = rId;
                    res.BannerNotification = "Nova receita aprendida com Lanita: " + rName + "!";
                    res.DialogueText = string.Format("Que alegria ver você por aqui! Quero te ensinar uma receita especial: {0} ({1}). Já anotei no seu livro de receitas e no Manual!", rName, rIngs);
                    return res;
                }
            }

            if (rain)
                res.DialogueText = "Com essa chuva lá fora, nada melhor que o cheiro de caldo quente saindo da panela! Às vezes até o Wagner aparece aqui procurando ervas aromáticas.";
            else if (night)
                res.DialogueText = "Estou fechando a cozinha por hoje, mas amanhã cedo já vou testar um tempero novo com coentro e pimenta da roça!";
            else if (morning)
                res.DialogueText = "Bom dia! Acordei cedo separando frutas, raízes e ervas frescas. Se colher algo diferente na fazenda, venha me mostrar!";
            else
                res.DialogueText = "A cozinha é o coração de Vila Yacanto! Quanto mais a gente cozinha juntos e troca ingredientes, mais receitas tradicionais posso te ensinar.";
            return res;
        }

        private static NPCInteractionOutcome InteractLuan(NPCData npc, StoryProgressData prog, string biome, bool morning, bool night, bool rain, int hearts)
        {
            var res = new NPCInteractionOutcome { BonusFriendship = 18 };
            string[] stories =
            {
                "Cheguei a Vila Yacanto de mochila nas costas achando que ficaria só uns dias... mas a energia daqui e a amizade do pessoal me fizeram ficar!",
                "Já cruzei estradas de serra, vilarejos ribeirinhos e matas fechadas. Uma regra de ouro de mochileiro: organize bem a mochila e nunca saia sem cantil cheio.",
                "Conversei ontem com o Danilo sobre técnicas de resistência na floresta e com o Seu Antônio sobre acampamento. Cada morador aqui tem uma história incrível.",
                "Em uma das minhas viagens pelo norte, aprendi truques de amarração para carregar mais suprimentos sem cansar. Em breve quero te ensinar essas técnicas de mochila!"
            };
            int idx = prog != null ? prog.LuanStoriesHeard : 0;
            if (idx < stories.Length)
            {
                if (prog != null) prog.LuanStoriesHeard++;
                res.DialogueText = stories[idx];
                return res;
            }
            if (rain)
                res.DialogueText = "Chuva tropical não assusta mochileiro! Só cuidado com a lama nas trilhas das florestas novas ao redor da vila.";
            else if (night)
                res.DialogueText = "Adoro ver a vila iluminada à noite. Dá vontade de sentar perto de uma fogueira e trocar histórias de viagem até tarde.";
            else if (morning)
                res.DialogueText = "Bom dia, viajante! Já conferiu os caminhos abertos para as florestas ao norte e a leste? Sempre encontro lugares novos por lá.";
            else
                res.DialogueText = "Viajar me ensinou muito, mas criar raízes em Vila Yacanto foi a melhor aventura que eu não planejei!";
            return res;
        }

        private static NPCInteractionOutcome InteractYtalo(NPCData npc, StoryProgressData prog, string biome, bool morning, bool night, bool rain, int hearts)
        {
            var res = new NPCInteractionOutcome { BonusFriendship = 20 };

            // História gradual do sonho de Ytalo de conhecer o mar (sem concluir imediatamente!)
            if (prog != null && prog.YtaloSeaDreamStage == 0)
            {
                prog.YtaloSeaDreamStage = 1;
                res.DialogueText = "Ei, você também gosta de pescar? Eu passo quase todo dia na beira do rio! Um dia eu ainda vou viajar até o litoral para ver o mar de perto — dizem que não dá nem pra enxergar a outra margem!";
                res.BannerNotification = "História de Ytalo iniciada: O Sonho do Mar (Etapa 1).";
                return res;
            }
            if (prog != null && prog.YtaloSeaDreamStage == 1 && hearts >= 3)
            {
                prog.YtaloSeaDreamStage = 2;
                res.DialogueText = "Sabe por que eu me dou tão bem com os rios? Minha mãe ria quando eu dizia isso, mas eu tenho certeza de que sou filho do Boto! Às vezes, no fim da tarde, juro que vejo um vulto nadando perto da ponte...";
                return res;
            }
            if (prog != null && prog.YtaloSeaDreamStage == 2 && hearts >= 5)
            {
                prog.YtaloSeaDreamStage = 3;
                res.DialogueText = "Guardei até um mapa antigo da costa que o Luan me mostrou! Ainda preciso aprender muito com o Velho Mateus antes de encarar o mar, mas se você encontrar peixes raros por aí, me conta tudo!";
                return res;
            }

            if (rain)
                res.DialogueText = "Chuva na água faz os peixes subirem para comer insetos! É o melhor horário para lançar a vara de pesca perto da ponte!";
            else if (night)
                res.DialogueText = "À noite o rio fica calmo e misterioso... dizem que é nessa hora que o Boto passeia pelas águas. Mas eu já estou voltando pra casa antes que fique tarde!";
            else if (morning)
                res.DialogueText = "Bom dia! Dica de pescador: fique de olho na boia e puxe firme assim que a água espirrar. Assim nenhum peixe escapa!";
            else
                res.DialogueText = "Quando o vento sopra forte, eu fecho os olhos e imagino o barulho das ondas do mar. Você acha que os peixes de lá são maiores que o Pirarucu?";
            return res;
        }

        private static NPCInteractionOutcome InteractElisa(NPCData npc, StoryProgressData prog, bool morning, bool night, bool rain, int hearts)
        {
            var res = new NPCInteractionOutcome { BonusFriendship = 20 };

            // Tatuagens cosméticas inspiradas em padrões gráficos e naturais (puramente visuais, sem bônus de combate!)
            string[,] tattoos =
            {
                { "tatuagem_ondas_rio",  "0", "Ondas do Rio",     "linhas fluidas inspiradas no movimento calmo das águas do vale" },
                { "tatuagem_folha_ipe",  "2", "Folha de Ipê",     "traços geométricos leves que celebram a flora de Vila Yacanto" },
                { "tatuagem_tracos_serra","4","Traços da Serra",  "padrões simétricos que aprendi observando artistas das comunidades locais" }
            };
            for (int i = 0; i < tattoos.GetLength(0); i++)
            {
                string tId = tattoos[i, 0];
                int reqH = int.Parse(tattoos[i, 1]);
                string tName = tattoos[i, 2];
                string tDesc = tattoos[i, 3];
                if (hearts >= reqH && prog != null && !prog.UnlockedTattoos.Contains(tId))
                {
                    prog.UnlockedTattoos.Add(tId);
                    prog.AppliedTattooId = tId;
                    res.UnlockedTattooId = tId;
                    res.BannerNotification = "Tatuagem cosmética desbloqueada e aplicada por Elisa: " + tName + "!";
                    res.DialogueText = string.Format("Aprendi estes desenhos com artistas das comunidades da região, sempre respeitando suas origens. Para mim, tatuagem é memória e identidade. Desbloqueei o padrão '{0}' — {1}!", tName, tDesc);
                    return res;
                }
            }

            if (rain)
                res.DialogueText = "A luz suave dos dias de chuva é perfeita para desenhar novos esboços no meu estúdio com calma.";
            else if (night)
                res.DialogueText = "Já guardei meus materiais por hoje. À noite gosto de observar as formas das sombras projetadas pelas tochas da vila.";
            else if (morning)
                res.DialogueText = "Bom dia! Meu espaço de tatuagem está aberto. Se quiser conversar sobre arte, memória ou novos traços, é sempre bem-vindo(a).";
            else
                res.DialogueText = "Cada desenho carrega uma fase da nossa história. Conforme você explorar o vale e fortalecer laços aqui, vou criando novos padrões para compartilhar.";
            return res;
        }

        private static NPCInteractionOutcome InteractWagner(NPCData npc, StoryProgressData prog, bool morning, bool night, bool rain, int hearts, string heldId)
        {
            var res = new NPCInteractionOutcome { BonusFriendship = 20 };

            // Comenta sobre espécies ou criaturas descobertas e registra notas de campo na enciclopédia!
            if (prog != null && prog.DiscoveredCreatures != null)
            {
                for (int i = 0; i < prog.DiscoveredCreatures.Count; i++)
                {
                    string cr = prog.DiscoveredCreatures[i];
                    string noteKey = "bio_creature_" + cr;
                    if (!prog.WagnerFieldNotes.Contains(noteKey))
                    {
                        prog.WagnerFieldNotes.Add(noteKey);
                        res.FieldNoteAdded = noteKey;
                        res.BannerNotification = "Wagner registrou estudo biológico sobre: " + cr + "!";
                        res.DialogueText = string.Format("Fascinante! Você encontrou um(a) {0}! Registrei suas observações na nossa enciclopédia — entender o comportamento da fauna noturna é essencial para proteger a vila.", cr);
                        return res;
                    }
                }
            }
            if (!string.IsNullOrEmpty(heldId) && (heldId == "obsidiana" || heldId == "silex" || heldId == "cafe" || heldId == "cacau" || heldId == "madeira_pau_brasil"))
            {
                string noteKey = "bio_sample_" + heldId;
                if (prog != null && !prog.WagnerFieldNotes.Contains(noteKey))
                {
                    prog.WagnerFieldNotes.Add(noteKey);
                    res.FieldNoteAdded = noteKey;
                    res.BannerNotification = "Wagner catalogou amostra natural: " + heldId + "!";
                }
                res.DialogueText = string.Format("Espere — isso na sua mão é {0}! Que espécime incrível para minhas anotações ecológicas. Continue me trazendo descobertas das florestas e da fazenda!", heldId.Replace('_', ' '));
                return res;
            }

            if (rain)
                res.DialogueText = "A chuva amazônica desperta anfíbios, fungos e insetos que ficam escondidos no sol forte. Um laboratório natural a céu aberto!";
            else if (night)
                res.DialogueText = "Os ecossistemas noturnos são fascinantes, mas perigosos. Se cruzar com alguma criatura nova à noite, venha me relatar depois para atualizarmos a enciclopédia!";
            else if (morning)
                res.DialogueText = "Bom dia! Estava analisando a flora perto das trilhas. O solo fértil que o Seu Antônio mencionou perto da queda do avião merece um estudo profundo.";
            else
                res.DialogueText = "Quanto mais espécies, árvores e criaturas você observar pelo mapa, mais completa ficará nossa enciclopédia de Vila Yacanto!";
            return res;
        }

        private static NPCInteractionOutcome InteractDanilo(NPCData npc, StoryProgressData prog, bool morning, bool night, bool rain, int hearts, string heldId)
        {
            var res = new NPCInteractionOutcome { BonusFriendship = 20 };

            // Progressão gradual de treinamento de combate (nunca desbloqueia tudo de uma vez!)
            if (prog != null)
            {
                if (prog.DaniloTrainingStage == 0)
                {
                    prog.DaniloTrainingStage = 1;
                    if (!prog.UnlockedCombatTechniques.Contains("Treino com Facão"))
                        prog.UnlockedCombatTechniques.Add("Treino com Facão");
                    res.UnlockedCombatTechnique = "Treino com Facão";
                    res.BonusCombatXP = 35;
                    res.BannerNotification = "Danilo ensinou: Treino com Facão (+35 XP)!";
                    res.DialogueText = "Vejo disciplina no seu olhar! Vim para a Amazônia estudar técnicas de luta e adaptação ao terreno. Vamos começar pelo básico: postura firme e golpes curtos com o Facão para controlar a distância!";
                    return res;
                }
                if (prog.DaniloTrainingStage == 1 && hearts >= 3)
                {
                    prog.DaniloTrainingStage = 2;
                    if (!prog.UnlockedCombatTechniques.Contains("Treino com Lança"))
                        prog.UnlockedCombatTechniques.Add("Treino com Lança");
                    res.UnlockedCombatTechnique = "Treino com Lança";
                    res.BonusCombatXP = 50;
                    res.BannerNotification = "Danilo ensinou: Treino com Lança (+50 XP)!";
                    res.DialogueText = "Você evoluiu bem! Hora da próxima etapa: Treino com Lança. Use o alcance estendido para manter criaturas noturnas recuadas sem desperdiçar a durabilidade da arma!";
                    return res;
                }
                if (prog.DaniloTrainingStage == 2 && hearts >= 5)
                {
                    prog.DaniloTrainingStage = 3;
                    if (!prog.UnlockedCombatTechniques.Contains("Esquiva Amazônica"))
                        prog.UnlockedCombatTechniques.Add("Esquiva Amazônica");
                    res.UnlockedCombatTechnique = "Esquiva Amazônica";
                    res.BonusCombatXP = 70;
                    res.BannerNotification = "Danilo ensinou: Esquiva Amazônica (+70 XP)!";
                    res.DialogueText = "Excelente dedicação! Hoje vamos trabalhar Esquiva e leitura de movimento — na floresta, sobrevive quem se move com leveza antes do golpe chegar.";
                    return res;
                }
            }

            if (rain)
                res.DialogueText = "Treinar na chuva melhora o equilíbrio e a resistência. Terreno escorregadio exige passos firmes!";
            else if (night)
                res.DialogueText = "Encerrando o treino do dia. Se for sair para as florestas agora, verifique a durabilidade do seu facão, lança e arco antes!";
            else if (morning)
                res.DialogueText = "Bom dia! Já fiz minha série matinal de aquecimento. Volte sempre para praticarmos novas técnicas de defesa e ataque.";
            else
                res.DialogueText = "Cada técnica leva tempo e prática. Continue treinando e fortalecendo nossa parceria — ainda tenho muito combate e defesa para te ensinar!";
            return res;
        }
    }
}
