using System;
using System.Collections.Generic;
using VilaYacanto.Inventory;
using VilaYacanto.NPCs;

namespace VilaYacanto.Social
{
    public enum NPCCategory
    {
        Principal = 0,
        Secundario = 1
    }

    public enum GiftClassification
    {
        Ama = 0,
        Gosta = 1,
        Indiferente = 2,
        Odeia = 3
    }

    public enum GiftReactionAnim
    {
        None = 0,
        HappySpecial = 1,   // Ama
        WarmSmile = 2,      // Gosta
        NeutralNod = 3,     // Indiferente
        DispleasedShake = 4 // Odeia
    }

    public class NPCGiftPreferences
    {
        public List<string> LovesIds { get; set; }
        public List<string> LikesIds { get; set; }
        public List<string> NeutralIds { get; set; }
        public List<string> HatesIds { get; set; }

        // Palavras-chave/tags de categoria para suportar itens futuros automaticamente sem reprogramação!
        public List<string> LovesKeywords { get; set; }
        public List<string> LikesKeywords { get; set; }
        public List<string> HatesKeywords { get; set; }

        // Pistas de gosto reveladas gradualmente em conversas (ItemId -> frase-pista)
        public Dictionary<string, string> DiscoveryHints { get; set; }

        public NPCGiftPreferences()
        {
            LovesIds = new List<string>();
            LikesIds = new List<string>();
            NeutralIds = new List<string>();
            HatesIds = new List<string>();
            LovesKeywords = new List<string>();
            LikesKeywords = new List<string>();
            HatesKeywords = new List<string>();
            DiscoveryHints = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        }

        public GiftClassification Evaluate(string itemId, ItemDefinition def)
        {
            if (string.IsNullOrEmpty(itemId)) return GiftClassification.Indiferente;
            string lowId = itemId.ToLowerInvariant();
            string lowName = (def != null && !string.IsNullOrEmpty(def.Name)) ? def.Name.ToLowerInvariant() : "";
            string lowDesc = (def != null && !string.IsNullOrEmpty(def.Description)) ? def.Description.ToLowerInvariant() : "";

            // 1. Checagem exata por ID (prioridade máxima)
            if (ContainsCI(HatesIds, itemId)) return GiftClassification.Odeia;
            if (ContainsCI(LovesIds, itemId)) return GiftClassification.Ama;
            if (ContainsCI(LikesIds, itemId)) return GiftClassification.Gosta;
            if (ContainsCI(NeutralIds, itemId)) return GiftClassification.Indiferente;

            // 2. Palavras-chave universais de itens odiados (lixo, estragado, queimado, contaminado)
            if (lowId.Contains("lixo") || lowId.Contains("estragad") || lowId.Contains("queimad") || lowId.Contains("polui")
                || lowName.Contains("lixo") || lowName.Contains("estragad") || lowName.Contains("queimad") || lowName.Contains("quebrad"))
                return GiftClassification.Odeia;

            // 3. Palavras-chave configuráveis do NPC (aceita itens futuros automaticamente!)
            if (MatchesAnyKeyword(HatesKeywords, lowId, lowName, lowDesc)) return GiftClassification.Odeia;
            if (MatchesAnyKeyword(LovesKeywords, lowId, lowName, lowDesc)) return GiftClassification.Ama;
            if (MatchesAnyKeyword(LikesKeywords, lowId, lowName, lowDesc)) return GiftClassification.Gosta;

            // Padrão seguro obrigatório: itens desconhecidos são INDIFERENTES (nunca odiados por padrão!)
            return GiftClassification.Indiferente;
        }

        private static bool ContainsCI(List<string> list, string value)
        {
            if (list == null) return false;
            for (int i = 0; i < list.Count; i++)
                if (string.Equals(list[i], value, StringComparison.OrdinalIgnoreCase)) return true;
            return false;
        }

        private static bool MatchesAnyKeyword(List<string> keywords, string id, string name, string desc)
        {
            if (keywords == null) return false;
            for (int i = 0; i < keywords.Count; i++)
            {
                string kw = keywords[i].ToLowerInvariant();
                if (string.IsNullOrEmpty(kw)) continue;
                if (id.Contains(kw) || name.Contains(kw) || desc.Contains(kw)) return true;
            }
            return false;
        }
    }

    public class NPCProfile
    {
        public string NpcId { get; set; }
        public string Name { get; set; }
        public string Profession { get; set; }
        public NPCCategory Category { get; set; }
        public string PersonalitySummary { get; set; }
        public string SpeechStyle { get; set; }
        public string Bio { get; set; }
        public string PortraitKey { get; set; }
        public string SpriteKey { get; set; }
        public NPCGiftPreferences GiftPreferences { get; set; }
        public string LoveReactionLine { get; set; }
        public string LikeReactionLine { get; set; }
        public string NeutralReactionLine { get; set; }
        public string HateReactionLine { get; set; }
        public string AlreadyGiftedTodayLine { get; set; }

        public NPCProfile()
        {
            GiftPreferences = new NPCGiftPreferences();
            LoveReactionLine = "Nossa, eu simplesmente AMO isso! Muito obrigado por lembrar de mim!";
            LikeReactionLine = "Que ótimo presente! Gostei muito, obrigado!";
            NeutralReactionLine = "Ah, obrigado pelo gesto. Vou guardar com cuidado.";
            HateReactionLine = "Hmm... desculpe a sinceridade, mas eu realmente não gosto disso.";
            AlreadyGiftedTodayLine = "Você já me deu um presente hoje! Podemos conversar à vontade, mas guarde esse presente para amanhã.";
        }
    }

    /// <summary>
    /// Repositório central de perfis e preferências individuais de TODOS os NPCs de Vila Yacanto
    /// (7 Principais + 10 Secundários + cadastro aberto para novos habitantes futuros).
    /// </summary>
    public static class NPCProfileRegistry
    {
        private static readonly Dictionary<string, NPCProfile> Profiles = new Dictionary<string, NPCProfile>(StringComparer.OrdinalIgnoreCase);

        static NPCProfileRegistry()
        {
            RegisterDefaults();
        }

        public static void RegisterProfile(NPCProfile profile)
        {
            if (profile == null || string.IsNullOrEmpty(profile.NpcId)) return;
            if (profile.GiftPreferences == null) profile.GiftPreferences = new NPCGiftPreferences();
            Profiles[profile.NpcId] = profile;
        }

        public static NPCProfile GetOrCreateProfile(NPCData npc)
        {
            if (npc == null) return null;
            NPCProfile p;
            if (Profiles.TryGetValue(npc.Id, out p)) return p;

            // Fallback automático seguro para qualquer novo NPC cadastrado futuramente sem reprogramação!
            p = new NPCProfile
            {
                NpcId = npc.Id,
                Name = string.IsNullOrEmpty(npc.Name) ? npc.Id : npc.Name,
                Profession = string.IsNullOrEmpty(npc.Title) ? "Morador de Vila Yacanto" : npc.Title,
                Category = NPCCategory.Secundario,
                PersonalitySummary = string.IsNullOrEmpty(npc.Personality) ? "Amigável e curioso" : npc.Personality,
                SpeechStyle = "Cordial e natural",
                Bio = "Morador de Vila Yacanto com rotina e preferências próprias.",
                PortraitKey = npc.PortraitPath ?? npc.SpritePath ?? "",
                SpriteKey = npc.SpritePath ?? "",
                GiftPreferences = new NPCGiftPreferences
                {
                    LovesIds = new List<string> { "cafe", "bolo_milho_lanita" },
                    LikesKeywords = new List<string> { "fruta", "peixe", "assado" },
                    DiscoveryHints = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
                    {
                        { "cafe", "Nada melhor do que um café passado na hora para animar o dia!" }
                    }
                }
            };
            Profiles[npc.Id] = p;
            return p;
        }

        public static NPCProfile GetById(string npcId)
        {
            if (string.IsNullOrEmpty(npcId)) return null;
            NPCProfile p;
            return Profiles.TryGetValue(npcId, out p) ? p : null;
        }

        public static List<NPCProfile> GetAllRegistered()
        {
            return new List<NPCProfile>(Profiles.Values);
        }

        private static void RegisterDefaults()
        {
            // =================================================================
            // 7 NPCs PRINCIPAIS
            // =================================================================
            RegisterProfile(new NPCProfile
            {
                NpcId = "NPC_11_Antonio", Name = "Seu Antônio", Profession = "O Acampador", Category = NPCCategory.Principal,
                PersonalitySummary = "Experiente, tranquilo, sábio e prestativo", SpeechStyle = "Calmo, acolhedor e experiente na mata",
                Bio = "Acampador veterano que encontrou o protagonista após a queda do P-32 e conhece cada trilha do vale.",
                PortraitKey = "NPC_11_Antonio/antonio_portrait.png", SpriteKey = "NPC_11_Antonio/antonio_idle.png",
                LoveReactionLine = "Ô maravilha! Isso aqui é ouro puro pra quem vive no acampamento! Obrigado de coração!",
                LikeReactionLine = "Muito bem escolhido, companheiro! Vai ser útil demais por aqui.",
                NeutralReactionLine = "Agradeço o gesto, amigo. Sempre bom manter a mochila abastecida.",
                HateReactionLine = "Eita... isso aí não serve pro mato não, meu jovem. Melhor descartar longe da barraca.",
                GiftPreferences = new NPCGiftPreferences
                {
                    LovesIds = new List<string> { "cafe", "crop_cafe", "item_fogueira", "silex", "item_tocha", "peixe_tambaqui", "carne_assada" },
                    LikesIds = new List<string> { "madeira", "manga", "abacaxi", "caldo_mandioca", "assado_amazonico", "omelete_caipira" },
                    NeutralIds = new List<string> { "pedra", "minerio_cobre" },
                    LovesKeywords = new List<string> { "acamp", "fogueira", "café", "cafe", "assad" },
                    LikesKeywords = new List<string> { "madeira", "fruta", "caldo", "bolo" },
                    DiscoveryHints = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
                    {
                        { "cafe", "Não há nada que renove minhas forças pela manhã como um bom café!" },
                        { "item_fogueira", "Quem dorme na mata aprende a dar valor a uma boa fogueira e um sílex seco." }
                    }
                }
            });

            RegisterProfile(new NPCProfile
            {
                NpcId = "NPC_LR_Lanita", Name = "Lanita", Profession = "A Cozinheira", Category = NPCCategory.Principal,
                PersonalitySummary = "Alegre, acolhedora, apaixonada por culinária", SpeechStyle = "Animada, calorosa e criativa",
                Bio = "Cozinheira talentosa apaixonada pelos ingredientes brasileiros e receitas amazônicas.",
                LoveReactionLine = "AI MEU DEUS, EU AMO ISSO! Já estou imaginando a receita incrível que vou preparar hoje!",
                LikeReactionLine = "Que delícia de ingrediente! Vai ficar maravilhoso na minha cozinha!",
                NeutralReactionLine = "Obrigada por lembrar de mim! Não uso muito na cozinha, mas guardo com carinho.",
                HateReactionLine = "Credo! Se eu colocar isso perto das minhas panelas estraga o almoço inteiro!",
                GiftPreferences = new NPCGiftPreferences
                {
                    LovesIds = new List<string> { "cacau", "crop_cacau", "morango", "crop_morango", "abacaxi", "crop_abacaxi", "moqueca_amazonica", "caldo_mandioca", "bolo_milho_lanita", "suco_maracuja_especial" },
                    LikesIds = new List<string> { "cafe", "tomate", "mandioca", "milho", "manga", "maracuja", "peixe_tilapia", "peixe_tambaqui" },
                    NeutralIds = new List<string> { "pedra", "madeira", "minerio_ferro" },
                    LovesKeywords = new List<string> { "cacau", "morango", "abacaxi", "moqueca", "bolo", "caldo" },
                    LikesKeywords = new List<string> { "peixe", "tomate", "fruta", "milho", "mandioca", "café" },
                    DiscoveryHints = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
                    {
                        { "cacau", "Eu adoro cozinhar com cacau! É um dos meus ingredientes favoritos." },
                        { "abacaxi", "Um abacaxi bem docinho transforma qualquer receita simples em festa!" }
                    }
                }
            });

            RegisterProfile(new NPCProfile
            {
                NpcId = "NPC_LR_Luan", Name = "Luan", Profession = "O Mochileiro", Category = NPCCategory.Principal,
                PersonalitySummary = "Aventureiro, curioso e descontraído", SpeechStyle = "Leve, entusiasmado com viagens e trilhas",
                Bio = "Mochileiro que percorreu o Brasil inteiro e se encantou pelos mistérios de Vila Yacanto.",
                LoveReactionLine = "CARAMBA! Isso é item de explorador de verdade! Valeu demais, parceiro!",
                LikeReactionLine = "Show demais! Vai direto pra minha mochila de trilha!",
                NeutralReactionLine = "Valeu pelo presente! Simples, mas toda lembrança conta na estrada.",
                HateReactionLine = "Pô, carregar peso morto ou coisa estragada na mochila não rola, né!",
                GiftPreferences = new NPCGiftPreferences
                {
                    LovesIds = new List<string> { "flor_lua_noturna", "essencia_espiritual", "obsidiana", "silex", "bolsa_couro" },
                    LikesIds = new List<string> { "cafe", "abacaxi", "manga", "peixe_dourado", "peixe_tucunare", "cipo", "fibra" },
                    LovesKeywords = new List<string> { "mapa", "bússola", "relíquia", "essência", "cantil", "bolsa" },
                    LikesKeywords = new List<string> { "café", "peixe", "fruta", "cipó" },
                    DiscoveryHints = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
                    {
                        { "obsidiana", "Sempre fico fascinado por pedras raras e objetos misteriosos achados em expedições!" },
                        { "cafe", "Um bom café antes de pegar a estrada não tem preço." }
                    }
                }
            });

            RegisterProfile(new NPCProfile
            {
                NpcId = "NPC_LR_Ytalo", Name = "Ytalo", Profession = "O Garoto Pescador", Category = NPCCategory.Principal,
                PersonalitySummary = "Brincalhão, sonhador e apaixonado por pesca", SpeechStyle = "Divertido, cheio de lendas do rio e do mar",
                Bio = "Garoto pescador que afirma ser filho do Boto e sonha um dia ver o mar infinito.",
                LoveReactionLine = "UAUUU!! QUE PEIXÃO INCRÍVEL!! Até meu pai Boto ia aplaudir essa pescaria!",
                LikeReactionLine = "Maneiro demais! Obrigado, isso deixa qualquer pescaria melhor!",
                NeutralReactionLine = "Hehe, valeu! Não morde anzol, mas eu aceito!",
                HateReactionLine = "Eca! Lixo no rio deixa o Boto furioso e espanta todos os peixes!",
                GiftPreferences = new NPCGiftPreferences
                {
                    LovesIds = new List<string> { "peixe_pirarucu", "peixe_piraiba", "peixe_dourado", "peixe_surubim_chuva", "peixe_arowana", "peixe_jau", "peixe_garoupa", "peixe_mandi_lua" },
                    LikesIds = new List<string> { "peixe_tilapia", "peixe_pacu", "peixe_lambari", "peixe_tambaqui", "concha", "manga", "coco" },
                    NeutralIds = new List<string> { "madeira", "pedra" },
                    LovesKeywords = new List<string> { "pirarucu", "piraíba", "dourado", "surubim", "aruanã", "garoupa", "isca" },
                    LikesKeywords = new List<string> { "peixe", "concha", "fruta" },
                    DiscoveryHints = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
                    {
                        { "peixe_pirarucu", "Se tem uma coisa que eu amo é peixe grande e raro! Um dia ainda vou pescar um Pirarucu gigante!" },
                        { "concha", "Adoro conchas da praia — quando encosto no ouvido, parece que escuto o mar me chamando." }
                    }
                }
            });

            RegisterProfile(new NPCProfile
            {
                NpcId = "NPC_LR_Elisa", Name = "Elisa", Profession = "A Tatuadora", Category = NPCCategory.Principal,
                PersonalitySummary = "Criativa, observadora, serena e respeitosa", SpeechStyle = "Tranquila, artística e atenta aos detalhes",
                Bio = "Tatuadora que estudou padrões amazônicos em contato com artistas locais, valorizando a arte com respeito.",
                LoveReactionLine = "Que beleza rara... essas cores e formas vão inspirar meus próximos traços! Muito obrigada.",
                LikeReactionLine = "Que delicadeza! Adoro elementos naturais assim no meu estúdio.",
                NeutralReactionLine = "Obrigada pelo cuidado. Guardo no meu caderno de referências.",
                HateReactionLine = "Prefiro manter meu estúdio livre de sujeira e descaso com a natureza.",
                GiftPreferences = new NPCGiftPreferences
                {
                    LovesIds = new List<string> { "flor_lua_noturna", "essencia_espiritual", "carvao_vegetal", "argila", "acai", "crop_acai", "jabuticaba" },
                    LikesIds = new List<string> { "hortela", "camomila", "alecrim", "maracuja", "cipo", "fibra" },
                    NeutralIds = new List<string> { "minerio_ferro", "madeira" },
                    LovesKeywords = new List<string> { "flor", "pigment", "argila", "carvão", "açaí", "essência" },
                    LikesKeywords = new List<string> { "erva", "fruta", "planta", "folha" },
                    DiscoveryHints = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
                    {
                        { "flor_lua_noturna", "Flores raras e pigmentos naturais como carvão fino e açaí são minha maior inspiração artística." },
                        { "argila", "A textura da argila e dos elementos da mata me ajuda a estudar padrões geométricos." }
                    }
                }
            });

            RegisterProfile(new NPCProfile
            {
                NpcId = "NPC_LR_Wagner", Name = "Wagner", Profession = "O Biólogo", Category = NPCCategory.Principal,
                PersonalitySummary = "Estudioso, curioso, paciente e dedicado", SpeechStyle = "Didático, empolgado com ciência e biodiversidade",
                Bio = "Biólogo pesquisador da fauna, flora e ecossistemas únicos de Vila Yacanto.",
                LoveReactionLine = "FASCINANTE!! Que amostra extraordinária para os meus estudos de campo! Muito obrigado!",
                LikeReactionLine = "Excelente exemplar! Vou catalogar imediatamente nas minhas anotações.",
                NeutralReactionLine = "Obrigado! Embora comum, todo registro contribui para o inventário local.",
                HateReactionLine = "Que tristeza... poluição e lixo degradam ecossistemas inteiros. Não posso aceitar isso.",
                GiftPreferences = new NPCGiftPreferences
                {
                    LovesIds = new List<string> { "flor_lua_noturna", "essencia_espiritual", "peixe_arowana", "peixe_mandi_lua", "peixe_surubim_chuva", "madeira_ancestral" },
                    LikesIds = new List<string> { "concha", "pena", "peixe_piraputanga", "peixe_tucunare", "camomila", "gengibre" },
                    LovesKeywords = new List<string> { "flor-da-lua", "essência", "amostra", "ancestral", "raro" },
                    LikesKeywords = new List<string> { "semente", "peixe", "fruta", "concha", "erva" },
                    DiscoveryHints = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
                    {
                        { "flor_lua_noturna", "Tenho uma curiosidade enorme sobre as plantas raras que só florescem à noite na floresta!" },
                        { "peixe_arowana", "Espécies raras de rios amazônicos revelam muito sobre a saúde das nossas águas." }
                    }
                }
            });

            RegisterProfile(new NPCProfile
            {
                NpcId = "NPC_LR_Danilo", Name = "Danilo", Profession = "O Lutador", Category = NPCCategory.Principal,
                PersonalitySummary = "Disciplinado, competitivo e determinado", SpeechStyle = "Direto, focado em treino e superação",
                Bio = "Lutador que veio estudar técnicas de defesa amazônicas e treina diariamente na vila.",
                LoveReactionLine = "ISSO SIM! Combustível e material de guerreiro! Agora o treino vai render em dobro!",
                LikeReactionLine = "Boa! Proteína e material firme nunca sobram para quem treina pesado.",
                NeutralReactionLine = "Valeu, parceiro. Não uso no treino, mas respeito o gesto.",
                HateReactionLine = "Comida estragada ou coisa quebrada? Isso só atrapalha o rendimento!",
                GiftPreferences = new NPCGiftPreferences
                {
                    LovesIds = new List<string> { "assado_amazonico", "carne_assada", "moqueca_amazonica", "obsidiana", "minerio_ferro", "minerio_celeste" },
                    LikesIds = new List<string> { "carne", "omelete_caipira", "caldo_mandioca", "peixe_dourado", "peixe_tucunare", "osso", "pele" },
                    LovesKeywords = new List<string> { "assado", "obsidiana", "ferro", "celeste", "moqueca" },
                    LikesKeywords = new List<string> { "carne", "peixe", "minério", "osso", "couro" },
                    DiscoveryHints = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
                    {
                        { "assado_amazonico", "Depois de uma sessão pesada com facão e lança, nada supera um prato bem nutritivo como Assado Amazônico!" },
                        { "obsidiana", "Materiais resistentes como ferro e obsidiana deixam qualquer equipamento de treino impecável." }
                    }
                }
            });

            // =================================================================
            // 10 NPCs SECUNDÁRIOS (Cada um com preferências, fala e personalidade próprias!)
            // =================================================================
            RegisterSecondary("NPC_01_Ferreiro", "Bastião", "Ferreiro de Yacanto", "Trabalhador, leal e orgulhoso do seu ofício",
                new[] { "minerio_ouro", "minerio_ferro", "carvao_mineral", "obsidiana" },
                new[] { "minerio_cobre", "carvao_vegetal", "carne_assada", "cafe" },
                "Ferro bom e carvão forte! Você entende o valor de uma bigorna!",
                "minerio_ferro", "Minério de ferro e carvão mineral são a alma da minha forja!");

            RegisterSecondary("NPC_02_Prefeito", "Dom Ramiro", "Prefeito de Vila Yacanto", "Orgulhoso da vila, gentil e diplomático",
                new[] { "cafe", "bolo_milho_lanita", "moqueca_amazonica", "minerio_ouro" },
                new[] { "abacaxi", "cacau", "peixe_dourado", "suco_maracuja_especial" },
                "Esplêndido! Um presente digno da hospitalidade de Vila Yacanto!",
                "cafe", "Um bom café especial enquanto reviso os registros da cidade faz meu dia!");

            RegisterSecondary("NPC_03_Vendedora", "Helena", "Armazém & Sementes", "Simpática, organizada e ótima comerciante",
                new[] { "morango", "cacau", "flor_lua_noturna", "suco_maracuja_especial" },
                new[] { "tomate", "abobora", "cenoura", "cafe", "manga" },
                "Que lindo! Você sempre traz as melhores novidades para o meu armazém!",
                "morango", "Adoro frutas fresquinhas como morango e cacau — dão um perfume maravilhoso à loja!");

            RegisterSecondary("NPC_04_Pescador", "Velho Mateus", "Mestre Pescador", "Calmo, sábio e cheio de histórias do mar",
                new[] { "peixe_garoupa", "peixe_robalo", "robalo", "peixe_pirarucu", "peixe_pescada" },
                new[] { "peixe_tainha", "peixe_corvina", "concha", "cafe", "caldo_mandioca" },
                "Ah, rapaz... que exemplar nobre! O mar sorri para quem tem paciência.",
                "robalo", "Um Robalo ou uma Garoupa fresca fazem meus olhos brilharem como nos velhos tempos.");

            RegisterSecondary("NPC_05_Mineiro", "Gael", "Explorador da Mina", "Corajoso, prático e apaixonado por cristais",
                new[] { "obsidiana", "minerio_celeste", "silex", "minerio_ouro" },
                new[] { "carvao_mineral", "minerio_ferro", "pedra", "carne_assada", "item_tocha" },
                "Caramba! Olha o brilho dessa pedra! Valeu demais!",
                "obsidiana", "Obsidiana e sílex são as joias mais incríveis que se pode achar sob a serra!");

            RegisterSecondary("NPC_06_Agricultora", "Clara", "Agricultora do Vale", "Alegre, dedicada e amante do solo fértil",
                new[] { "abobora", "mandioca", "milho", "tomate", "morango" },
                new[] { "cenoura", "feijao", "alface", "bolo_milho_lanita", "cafe" },
                "Olha só a qualidade dessa colheita! Você tem mãos abençoadas para a terra!",
                "abobora", "Ver uma abóbora graúda ou uma mandioca bem cuidada enche meu coração de orgulho!");

            RegisterSecondary("NPC_07_Carpinteiro", "Seu Bento", "Mestre Carpinteiro", "Sério, caprichoso e protetor das luzes da vila",
                new[] { "madeira_ipe_amarelo", "madeira_pau_brasil", "madeira_ancestral", "madeira_mogno" },
                new[] { "madeira", "item_tocha", "carvao_vegetal", "cafe", "caldo_mandioca" },
                "Madeira de primeira linha! Com isso dá para construir obras que duram gerações!",
                "madeira_ipe_amarelo", "Não há nada que eu admire mais do que uma tora firme de Ipê ou Mogno.");

            RegisterSecondary("NPC_08_Cozinheira", "Dona Rosa", "Cozinheira da Vila", "Carinhosa, animada e generosa",
                new[] { "milho", "mandioca", "cacau", "ovo_comum", "ovo_pato" },
                new[] { "tomate", "abobora", "peixe_tilapia", "manga", "maracuja" },
                "Ai, meu bem! Com isso faço um banquete para a praça inteira!",
                "milho", "Milho fresquinho e ovos caipiras nunca podem faltar no meu fogão a lenha!");

            RegisterSecondary("NPC_09_Artesao", "Tiago", "Artesão de Yacanto", "Criativo, sonhador e detalhista",
                new[] { "argila", "concha", "pena", "flor_lua_noturna" },
                new[] { "cipo", "fibra", "madeira_cedro", "madeira_ipe_amarelo", "pele" },
                "Incrível! A textura e a cor disso são pura inspiração para o meu ateliê!",
                "argila", "Argila boa, conchas e penas naturais dão vida às minhas esculturas!");

            RegisterSecondary("NPC_10_Comerciante", "Zé Viajante", "Comerciante Ambulante", "Falante, aventureiro e bom de negócio",
                new[] { "minerio_ouro", "peixe_pirarucu", "essencia_espiritual", "obsidiana" },
                new[] { "cafe", "cacau", "abacaxi", "pele", "concha" },
                "Opa!! Mercadoria raríssima! Você tem olho de ouro, meu amigo!",
                "cacau", "Raridades da floresta, ouro e cacau fino sempre fazem sucesso nas minhas rotas!");
        }

        private static void RegisterSecondary(
            string id, string name, string prof, string personality,
            string[] loves, string[] likes, string loveLine, string hintItemId, string hintText)
        {
            NPCGiftPreferences prefs = new NPCGiftPreferences
            {
                LovesIds = new List<string>(loves),
                LikesIds = new List<string>(likes)
            };
            prefs.DiscoveryHints[hintItemId] = hintText;

            RegisterProfile(new NPCProfile
            {
                NpcId = id,
                Name = name,
                Profession = prof,
                Category = NPCCategory.Secundario,
                PersonalitySummary = personality,
                SpeechStyle = personality,
                Bio = name + " atua como " + prof + " em Vila Yacanto.",
                LoveReactionLine = loveLine,
                GiftPreferences = prefs
            });
        }
    }
}
