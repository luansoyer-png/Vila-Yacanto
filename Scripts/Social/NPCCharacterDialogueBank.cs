using System;
using System.Collections.Generic;
using VilaYacanto.Festivals;
using VilaYacanto.NPCs;
using VilaYacanto.Story;
using VilaYacanto.Time;

namespace VilaYacanto.Social
{
    /// <summary>
    /// Contexto cronológico, climático e narrativo compartilhado apenas como leitura
    /// pelos bancos individuais de cada personagem.
    /// </summary>
    public class DialogueBuildContext
    {
        public NPCData Npc;
        public NPCProfile Profile;
        public NPCMemoryRecord Memory;
        public TimeSystem Time;
        public string Biome;
        public StoryManager Story;
        public BrazilianFestivalsSystem Festivals;
        public Season Season;
        public int Day;
        public int Year;
        public int TotalDays;
        public int Hearts;
        public float Hour24;
        public bool IsRain;
        public bool IsNight;
        public bool HasTemple;
        public bool HasBoat;
        public bool HasP32;
        public FestivalDefinition ActiveFestival;
        public FestivalDefinition EveFestival;
        public FestivalDefinition SoonFestival;
        public int SoonFestivalDaysLeft;
        public FestivalDefinition RecentPastFestival;
        public int RecentPastFestivalStartDay;
        public int SoonFestivalStartDay;
    }

    /// <summary>
    /// Bancos de diálogos, opções de resposta, histórias e interações 100% EXCLUSIVOS
    /// de cada um dos 7 NPCs principais de Vila Yacanto.
    /// Nenhum texto ou opção é compartilhado entre personagens diferentes.
    /// </summary>
    public static class NPCCharacterDialogueBank
    {
        public static bool TryBuildPrincipalCandidates(DialogueBuildContext ctx, List<SocialConversationNode> list)
        {
            if (ctx == null || ctx.Npc == null) return false;
            switch (ctx.Npc.Id)
            {
                case "NPC_11_Antonio": BuildAntonio(ctx, list); return true;
                case "NPC_LR_Lanita":  BuildLanita(ctx, list);  return true;
                case "NPC_LR_Luan":    BuildLuan(ctx, list);    return true;
                case "NPC_LR_Ytalo":   BuildYtalo(ctx, list);   return true;
                case "NPC_LR_Elisa":   BuildElisa(ctx, list);   return true;
                case "NPC_LR_Wagner":  BuildWagner(ctx, list);  return true;
                case "NPC_LR_Danilo":  BuildDanilo(ctx, list);  return true;
                default: return false;
            }
        }

        // =====================================================================
        // 1. SEU ANTÔNIO — O ACAMPADOR (Experiente, calmo, observador, protetor)
        // =====================================================================
        private static void BuildAntonio(DialogueBuildContext c, List<SocialConversationNode> list)
        {
            // 1) Chegada (Dia 1 / Dias 2-3)
            if (c.TotalDays == 1)
            {
                list.Add(N("ant_day1", DialogueCategory.Cronologia, DialogueInfoValidity.Temporaria, "Queda do P-32",
                    "Respire fundo, rapaz. O estrondo da queda do P-32 ecoou até a beira do meu acampamento — foi sorte eu estar por perto. Pode usar minha barraca até recuperar o prumo.",
                    O("Obrigado por me encontrar na mata, Seu Antônio.", "Não precisa agradecer. Quem vive no mato aprende que ninguém sobrevive sozinho.", 12, "ant_grato_resgate", null, "ant_barraca_intro"),
                    O("O que devo fazer primeiro para passar a noite em segurança?", "Acenda uma fogueira firme antes do crepúsculo e não avance na mata fechada sem tocha.", 10, "ant_prudente_d1", "item_fogueira", "ant_tecnica_fogueira"),
                    O("Você conhece bem a vila mais adiante?", "Conheço cada morador de Vila Yacanto. Quando firmar o passo, siga a trilha leste e apresente-se.", 8, "ant_curioso_vila", null)));
            }
            else if (c.TotalDays <= 3)
            {
                list.Add(N("ant_day2_3", DialogueCategory.Cronologia, DialogueInfoValidity.Temporaria, "Adaptação no Acampamento",
                    "Já amanheceu melhor depois daqueles primeiros sustos? Reparei que você está pegando o jeito do acampamento perto dos destroços.",
                    O("A barraca e a fogueira salvaram minhas noites.", "Fico sossegado em ouvir isso. Mantenha sempre sílex seco guardado longe da umidade.", 12, "ant_adaptando", "silex"),
                    O("Pode me ensinar como aproveitar melhor o terreno da queda?", "A terra escura ali em volta é fértil como poucas no vale — plante cedo que a colheita responde rápido.", 10, "ant_solo", null, "ant_segredo_solo"),
                    O("Ainda estou aprendendo os barulhos da mata.", "Ouvido atento salva pele. Quando os pássaros calam de repente, é sinal de bicho ou chuva forte.", 8, "ant_atento_mata", null)));
            }

            // 2) Festivais (Voz do Acampador)
            if (c.ActiveFestival != null)
            {
                list.Add(N("ant_fest_now_" + c.ActiveFestival.Key + "_A" + c.Year, DialogueCategory.FestivalTemporal, DialogueInfoValidity.Temporaria, c.ActiveFestival.Name,
                    c.Festivals.GetNpcFestivalDialogue(c.Npc, c.ActiveFestival, false),
                    O("Até o senhor deixou a barraca hoje para vir à praça?", "Um velho mateiro também aprecia boa música, fogueira acesa e prosa tranquila com os vizinhos.", 10, "ant_festa_praca", null),
                    O("O clima vai segurar firme durante toda a celebração?", "Pelo vento alto nas copas, o tempo colabora — aproveite " + string.Join(" e ", c.ActiveFestival.Activities) + ".", 10, "ant_festa_clima", null),
                    O("Vou dar uma volta nas barracas e já volto para um café.", "Vá lá, companheiro. Se sentir cheiro de café passado na brasa, sabe onde me achar.", 8, "ant_festa_cafe", "cafe")));
            }
            else if (c.EveFestival != null)
            {
                list.Add(N("ant_fest_eve_" + c.EveFestival.Key + "_A" + c.Year, DialogueCategory.FestivalTemporal, DialogueInfoValidity.Temporaria, "Véspera: " + c.EveFestival.Name,
                    string.Format("Amanhã cedo a vila inteira acorda para o(a) {0} às {1:00}h. Já separei lenha seca e meu cantil para não perder o começo na {2}.", c.EveFestival.Name, (int)c.EveFestival.StartHour, c.EveFestival.Location),
                    O("O senhor ajuda a acender as tochas da praça?", "Eu e o Seu Bento sempre conferimos cada braseiro antes da festa abrir.", 10, "ant_vespera_tocha", null),
                    O("O que o senhor mais gosta nessa festa?", "Ver a comunidade reunida sem pressa — " + string.Join(", ", c.EveFestival.Activities) + " animam qualquer temporada.", 10, "ant_vespera_gosto", null),
                    O("Vou deixar minhas ferramentas prontas hoje para curtir amanhã.", "Cabeça organizada! Nos encontramos cedo na praça.", 6, "ant_vespera_org", null)));
            }
            else if (c.SoonFestival != null)
            {
                list.Add(N("ant_fest_soon_" + c.SoonFestival.Key + "_A" + c.Year, DialogueCategory.FestivalTemporal, DialogueInfoValidity.Temporaria, "Rumo ao " + c.SoonFestival.Name,
                    string.Format("Pelos meus cálculos de lua, faltam {0} dias para o(a) {1} no Dia {2}. Já dá para sentir o movimento de preparativos na trilha da vila.", c.SoonFestivalDaysLeft, c.SoonFestival.Name, c.SoonFestivalStartDay),
                    O("Como costumam celebrar esse dia por aqui?", c.SoonFestival.Description + " Vale separar o dia inteiro para participar.", 10, "ant_soon_desc", null),
                    O("O senhor costuma acampar mais perto da vila nessa semana?", "Sim, aproximo o acampamento para ajudar a carregar madeira e montar as barracas.", 8, "ant_soon_ajuda", null),
                    O("Vou anotar a data para não estar longe na mata.", "Faça bem! Nada pior do que perder festa boa preso numa trilha distante.", 6, "ant_soon_anotar", null)));
            }
            else if (c.RecentPastFestival != null)
            {
                list.Add(N("ant_fest_past_" + c.RecentPastFestival.Key + "_A" + c.Year, DialogueCategory.FestivalTemporal, DialogueInfoValidity.Temporaria, "Depois do " + c.RecentPastFestival.Name,
                    string.Format("O(a) {0} do Dia {1} deixou um silêncio gostoso no vale depois de tanta cantoria. Já voltei para a rotina da minha barraca e da fogueira.", c.RecentPastFestival.Name, c.RecentPastFestivalStartDay),
                    O("Gostei muito de ver o senhor aproveitando a comemoração.", "A gente passa semanas no mato, mas celebrar com Vila Yacanto renova o ânimo.", 10, "ant_past_bom", null),
                    O("A mata ficou mais calma depois da festa?", "Os bichos voltam devagar quando a música silencia. Agora é hora de retomar o trabalho.", 8, "ant_past_mata", null),
                    O("Já vou me preparar para as próximas colheitas.", "Siga firme! Qualquer mudança no tempo, passe na minha barraca.", 6, "ant_past_segue", null)));
            }

            // 3) Marcos reais do jogador
            if (c.HasP32)
            {
                list.Add(N("ant_ach_p32", DialogueCategory.EventosMundo, DialogueInfoValidity.RelacionadaAoJogador, "P-32 Restaurado",
                    "Quem diria... no dia em que te encontrei entre os destroços do P-32, jamais imaginei ver aquela aeronave inteira outra vez. Você conquistou o respeito desta floresta.",
                    O("Sem sua ajuda no primeiro dia, eu não teria chegado aqui.", "Você que teve coragem de caminhar cada trilha. Eu só te apontei o norte.", 14, "ant_p32_grato", null),
                    O("Mesmo com o avião pronto, quero ficar mais em Vila Yacanto.", "E faz muito bem! A barraca e o café coado na brasa continuam te esperando.", 12, "ant_p32_fica", "cafe"),
                    O("Os dez altares guardavam um poder que eu não imaginava.", "Os antigos sabiam respeitar a mata. Você provou ter o mesmo coração.", 10, "ant_p32_altares", null), true));
            }
            else if (c.HasBoat)
            {
                list.Add(N("ant_ach_boat", DialogueCategory.EventosMundo, DialogueInfoValidity.RelacionadaAoJogador, "Barco da Praia",
                    "Soube que você recuperou o velho barco na enseada! Cuidado com a virada do vento no fim da tarde quando cruzar para a Ilha Ancestral.",
                    O("Tem alguma dica de acampamento para a Ilha Ancestral?", "Leve tocha reserva e comida pronta — lá não há abrigo montado esperando por você.", 12, "ant_barco_dica", null),
                    O("O Ytalo quase pulou no mar de tanta empolgação.", "Aquele menino tem água salgada nos sonhos! Fico feliz por ele.", 10, "ant_barco_ytalo", null),
                    O("Vou navegar com atenção redobrada.", "É assim que um mateiro experiente volta sempre inteiro para casa.", 8, "ant_barco_cuidado", null), true));
            }
            else if (c.HasTemple)
            {
                list.Add(N("ant_ach_temple", DialogueCategory.EventosMundo, DialogueInfoValidity.RelacionadaAoJogador, "Templo na Mata Oeste",
                    "Então os rumores eram verdade... você atravessou a mata oeste e encontrou o Templo de pedra. Eu sempre sentia um arrepio diferente quando acampava perto daquela divisa.",
                    O("Encontrei dez altares antigos e a própria Iara apareceu lá.", "A Iara? Então aquele lugar não é ruína comum — trate cada altar com respeito.", 12, "ant_templo_iara", null),
                    O("A floresta antes do templo é mais densa que as outras.", "Por isso nunca levei novatos para lá. Mantenha a lanterna acesa e o passo firme.", 10, "ant_templo_densa", null),
                    O("Vou estudar cada altar com calma ao longo das estações.", "Paciência vence pressa na mata. Se precisar de lenha ou carvão, conte comigo.", 8, "ant_templo_calma", null), true));
            }

            // 4) Mudança de estação / Semana 1 / Mês 1+
            if (c.Day == 1 && c.TotalDays > 28)
            {
                list.Add(N("ant_season_" + c.Year + "_" + c.Season, DialogueCategory.ClimaEEstacao, DialogueInfoValidity.Sazonal, "Virada de Estação",
                    string.Format("O cheiro do vento mudou durante a madrugada — chegou o(a) {0}. Quem acampa no vale ajusta logo a barraca e os suprimentos para o novo clima.", c.Season),
                    O("O que muda na sobrevivência durante o(a) " + c.Season + "?", "O ritmo das chuvas e dos bichos noturnos muda bastante. Reforce seu estoque de sílex e comida quente.", 12, "ant_est_sobrev", "silex"),
                    O("O senhor costuma mudar o acampamento de lugar?", "Mudo apenas a posição da lona contra o vento dominante — a vista da serra continua perfeita.", 10, "ant_est_lona", null),
                    O("Vou reorganizar minha fazenda para essa estação.", "Ótimo plano. Começar o primeiro dia preparado poupa muito esforço depois.", 8, "ant_est_fazenda", null)));
            }
            else if (c.TotalDays >= 4 && c.TotalDays <= 10)
            {
                list.Add(N("ant_week1", DialogueCategory.Cronologia, DialogueInfoValidity.Temporaria, "Primeira Semana na Mata",
                    "Já fechou quase uma semana desde o acidente e você já caminha pela trilha sem tropeçar nas raízes. Está virando mateiro rápido!",
                    O("Suas orientações sobre a fogueira fizeram toda a diferença.", "Fogo controlado é meio caminho andado para dormir em paz na serra.", 10, "ant_w1_fogo", null),
                    O("O senhor notou algo diferente nas redondezas esses dias?", "O Seu Bento andou revisando os postes da vila cedo — sinal de que quer todas as noites bem iluminadas.", 10, "ant_w1_bento", null),
                    O("Ainda quero explorar todas as florestas ao redor.", "Vá uma de cada vez e marque sempre o caminho de volta antes do pôr do sol.", 8, "ant_w1_explorar", null)));
            }
            else if (c.TotalDays >= 21)
            {
                list.Add(N("ant_month1", DialogueCategory.Cronologia, DialogueInfoValidity.RelacionadaAoJogador, "Parceiro de Trilha",
                    "Olhando você passar com a mochila firme e o olhar sereno, nem parece o sobrevivente perdido que encontrei no primeiro dia. O vale já te reconhece como morador.",
                    O("Vila Yacanto virou um lugar especial para mim.", "A mata percebe quem cuida dela com respeito — e devolve em dobro.", 12, "ant_m1_especial", null),
                    O("Ainda tenho muito a aprender sobre sobrevivência com o senhor.", "Enquanto houver brasa e café no bule, nunca falta assunto para ensinar.", 10, "ant_m1_aprender", "cafe"),
                    O("Vamos seguir cuidando deste vale juntos.", "Combinado, companheiro! Firma o passo que ainda há muitas trilhas pela frente.", 8, "ant_m1_juntos", null)));
            }

            // 5) Memória de presente amado
            if (!string.IsNullOrEmpty(c.Memory.LastGiftItemName) && c.Memory.LastGiftClassification == (int)GiftClassification.Ama)
            {
                list.Add(N("ant_mem_gift_" + c.Memory.LastGiftItemName, DialogueCategory.MemoriaAnterior, DialogueInfoValidity.RelacionadaAoJogador, "Presente no Acampamento",
                    string.Format("Aquele(a) {0} que você me trouxe ainda está rendendo boas horas lá na barraca! Presente útil assim aquece o coração de qualquer acampador.", c.Memory.LastGiftItemName),
                    O("Que bom que serviu bem no seu acampamento!", "Serviu demais! Você tem bom olho para o que realmente importa na mata.", 12, "ant_mg_bom", null),
                    O("Que outro suprimento faz falta na sua barraca?", "Café forte para as manhãs frias e sílex seco para nunca perder a faísca da fogueira.", 10, "ant_mg_pista", "cafe"),
                    O("Quando encontrar mais, trago para o senhor.", "Não precisa se incomodar, só sua visita para prosear já vale ouro.", 8, "ant_mg_trago", null)));
            }

            // 6) Interações Exclusivas + Histórias + Evolução por Amizade do Seu Antônio
            list.Add(N("ant_int_camp_tech", DialogueCategory.DicaSobrevivencia, DialogueInfoValidity.Permanente, "Técnica de Acampamento",
                "Quer aprender um truque velho de acampamento? Quando a lenha queima até virar brasa limpa na fogueira, você consegue retirar carvão vegetal de primeira sem gastar a mina.",
                O("Quero aprender essa técnica de fogueira e carvão!", "Anotado na prática: mantenha a fogueira alimentada com madeira seca e recolha o carvão assim que o fogo assentar!", 14, "ant_tec_carvao", "item_fogueira", "ant_tecnica_acampamento"),
                O("Isso também ajuda a afastar criaturas à noite?", "Na fazenda e na vila, a luz firme afasta os bichos; já na floresta densa, ela te dá visão para reagir a tempo.", 10, "ant_tec_luz", null),
                O("Vou testar isso na próxima vez que acender a fogueira.", "Depois me diga como saiu a brasa — fogo bom não faz fumaça à toa.", 8, "ant_tec_testar", null), false, "ant_tecnica_acampamento"));

            list.Add(N("ant_climate_watch", DialogueCategory.ClimaEEstacao, DialogueInfoValidity.Sazonal, "Leitura do Clima",
                c.IsRain
                    ? "Escute o som da chuva batendo nas folhas largas: quando cai assim constante, as nascentes enchem e alguns peixes raros sobem perto das margens."
                    : (c.IsNight
                        ? "Repare na brisa fria depois que o sol baixa. Noite clara na serra pede casaco, tocha acesa e ouvido atento aos estalos de galho."
                        : "Olhe a altura das nuvens sobre a serra hoje: céu firme assim é convite para cortar lenha, cuidar da roça e caminhar longe sem surpresas."),
                O("Como o senhor prevê a virada do tempo só olhando a mata?", "Observo a direção das formigas, o cheiro da terra molhada e o voo baixo das andorinhas.", 12, "ant_clima_sinais", null),
                O("O clima muda o comportamento dos animais da floresta?", "Muda inteiro! Na chuva eles buscam abrigo; na noite seca saem para rondar as trilhas.", 10, "ant_clima_bichos", null),
                O("Obrigado pela previsão, vou planejar meu dia assim.", "Quem respeita o tempo da natureza nunca perde a viagem.", 8, "ant_clima_plano", null)));

            if (c.Hearts >= 2)
            {
                list.Add(N("ant_story_expedition_1", DialogueCategory.HistoriaPessoal, DialogueInfoValidity.Desbloqueavel, "Expedição da Serra Alta",
                    "Já que a gente tem boa prosa, vou te contar uma: há vinte anos atravessei a Serra Alta só com um facão, um bule amassado e um pedaço de sílex. Passei três noites guiado só pelas estrelas.",
                    O("Como o senhor não perdeu o rumo naquela serra?", "Segui o curso das águas correndo para o vale — todo riacho acaba encontrando morada humana.", 14, "ant_exp_rumo", null),
                    O("O senhor já encontrou sinais antigos naquela expedição?", "Achei marcos de pedra cobertos de musgo que ninguém nunca mapeou. Foi ali que entendi o quanto esta terra é antiga.", 12, "ant_exp_marcos", null),
                    O("Um dia quero fazer uma travessia assim com a mesma calma.", "Com a cabeça que você tem, vai tirar de letra — só leve café reforçado!", 10, "ant_exp_calma", "cafe"), true, "ant_historia_serra", 2));
            }

            if (c.Hearts >= 4)
            {
                list.Add(N("ant_confid_caipora", DialogueCategory.HistoriaPessoal, DialogueInfoValidity.Desbloqueavel, "Confidência do Mateiro",
                    "Vou abrir algo que só confio a amigos de verdade: numa noite de lua cheia, vi um brilho verde-esmeralda correndo entre as árvores sem quebrar um único graveto. Desde então, nunca corto árvore jovem sem necessidade.",
                    O("O senhor acredita que era a Caipora protegendo a mata?", "Não tenho a menor dúvida. Quem anda com respeito na floresta sente a proteção dela no peito.", 16, "ant_conf_caipora", null, "ant_confidencia_mata"),
                    O("O senhor já contou isso para o Wagner ou o Luan?", "Para poucos! O Luan ia sair correndo com mapa na mão e o Wagner ia querer medir a luz com lupa.", 12, "ant_conf_risada", null),
                    O("Vou guardar esse respeito sempre que entrar na floresta.", "Eu sabia que podia confiar em você, companheiro. A mata está em boas mãos.", 12, "ant_conf_respeito", null), true, "ant_confidencia_mata", 4));
            }

            list.Add(N("ant_gossip_luan_bento", DialogueCategory.FofocaDaVila, DialogueInfoValidity.Permanente, "Conversa de Acampamento",
                "Ontem o Luan apareceu na minha fogueira tentando me convencer de que acender fogo com graveto verde faz menos fumaça. Dei tanta risada que quase derrubei o café!",
                O("Ele realmente tentou acender fogueira com madeira verde?", "Tentou! No fim acabou tomando meu café coado enquanto eu mostrava como escolher galho seco.", 10, "ant_gof_luan", "cafe"),
                O("O pessoal da vila costuma visitar muito o seu acampamento?", "O Seu Bento vem conferir madeira e a Lanita às vezes manda um prato quente quando o tempo esfria.", 10, "ant_gof_visitas", null),
                O("Acho que preciso aprender essa seleção de lenha também.", "Fácil: galho seco estala limpo quando dobra; se envergar mole, deixe secar mais uns dias.", 8, "ant_gof_lenha", null)));
        }

        // =====================================================================
        // 2. LANITA — A COZINHEIRA (Alegre, acolhedora, apaixonada por receitas)
        // =====================================================================
        private static void BuildLanita(DialogueBuildContext c, List<SocialConversationNode> list)
        {
            if (c.TotalDays == 1)
            {
                list.Add(N("lan_day1", DialogueCategory.Cronologia, DialogueInfoValidity.Temporaria, "Boas-Vindas na Cozinha",
                    "Ai, então você é o sobrevivente do avião P-32! Que susto enorme, né?! Vem cá, quando estiver com fome passa na minha cozinha — comida quentinha cura qualquer cansaço!",
                    O("Obrigado pelo carinho, Lanita! Ainda estou me situando.", "Relaxa! Vila Yacanto abraça quem chega. Logo você vai conhecer cada cantinho daqui!", 12, "lan_d1_carinho", null),
                    O("Que tipos de pratos você prepara por aqui?", "Tudo com gosto de casa e tempero amazônico: caldo de mandioca, moqueca, bolo de milho e sucos fresquinhos!", 12, "lan_d1_pratos", "cacau"),
                    O("Assim que colher ingredientes novos, vou trazer para você ver.", "Aiii, vou adorar! Fruta fresca e raiz colhida na hora são minha paixão!", 10, "lan_d1_colheita", null)));
            }
            else if (c.TotalDays <= 3)
            {
                list.Add(N("lan_day2_3", DialogueCategory.Cronologia, DialogueInfoValidity.Temporaria, "Primeiros Temperos",
                    "Oi!! Como foram suas primeiras noites por aqui? Se a barriga roncar depois de limpar o terreno, lembra que cozinhar recupera muito mais energia do que comer ingrediente cru!",
                    O("Você pode me ensinar uma receita fácil para começar?", "Claro! Começa juntando mandioca e tempero fresco — um bom caldo devolve o fôlego na hora!", 12, "lan_d2_receita", null, "lan_dica_caldo"),
                    O("Quais ingredientes da primavera você mais procura?", "Morango docinho, abacaxi e cacau me deixam inspirada na hora para inventar sobremesa!", 12, "lan_d2_ingred", "abacaxi"),
                    O("Estou pegando o jeito da vila aos poucos.", "E está indo super bem! Qualquer coisa, me chama lá perto das panelas!", 8, "lan_d2_jeito", null)));
            }

            if (c.ActiveFestival != null)
            {
                list.Add(N("lan_fest_during_" + c.ActiveFestival.Key + "_A" + c.Year, DialogueCategory.FestivalTemporal, DialogueInfoValidity.Temporaria, c.ActiveFestival.Name,
                    c.Festivals.GetNpcFestivalDialogue(c.Npc, c.ActiveFestival, false),
                    O("O cheiro da sua barraca está tomando conta da praça inteira!", "Hihi, passei a madrugada provando o tempero! Quero todo mundo repetindo o prato hoje!", 12, "lan_fn_cheiro", null),
                    O("Qual prato especial você recomenda provar nesta festa?", "Não sai sem experimentar as delícias típicas de " + c.ActiveFestival.Name + " e curtir " + string.Join(", ", c.ActiveFestival.Activities) + "!", 10, "lan_fn_prato", null),
                    O("Vou aproveitar a festa e depois passo para elogiar a receita!", "Combinaaaado! Se gostar, depois eu te passo o segredo do tempero!", 8, "lan_fn_elogio", null)));
            }
            else if (c.EveFestival != null)
            {
                list.Add(N("lan_fest_eve_" + c.EveFestival.Key + "_A" + c.Year, DialogueCategory.FestivalTemporal, DialogueInfoValidity.Temporaria, "Véspera: " + c.EveFestival.Name,
                    string.Format("Amanhã é dia de {0} às {1:00}h na {2} e minha cozinha já está uma loucura deliciosa! Tenho três panelas no fogo preparando os quitutes!", c.EveFestival.Name, (int)c.EveFestival.StartHour, c.EveFestival.Location),
                    O("Precisa de ajuda para provar os temperos antes de amanhã?", "Haha, provador oficial eu nunca recuso! Amanhã vai ter mesa farta para a vila inteira!", 12, "lan_fe_provar", null),
                    O("Você e a Dona Rosa dividem as receitas das festas?", "A gente troca ideia o tempo todo! Ela cuida dos assados tradicionais no forno a lenha e eu capricho nos molhos e doces.", 10, "lan_fe_rosa", null),
                    O("Vou chegar cedo amanhã para não perder nada!", "Isso mesmo! Chega com apetite porque a praça vai estar linda!", 8, "lan_fe_cedo", null)));
            }
            else if (c.SoonFestival != null)
            {
                list.Add(N("lan_fest_soon_" + c.SoonFestival.Key + "_A" + c.Year, DialogueCategory.FestivalTemporal, DialogueInfoValidity.Temporaria, "Cardápio do " + c.SoonFestival.Name,
                    string.Format("Faltam {0} dias para o(a) {1} (Dia {2}) e eu já estou montando a lista de compras da cozinha! Adoro quando a praça fica cheia de música e comida boa!", c.SoonFestivalDaysLeft, c.SoonFestival.Name, c.SoonFestivalStartDay),
                    O("O que torna essa festividade tão especial na vila?", c.SoonFestival.Description + " E claro, a comida une todo mundo!", 10, "lan_fs_esp", null),
                    O("Posso trazer ingredientes da fazenda para ajudar no cardápio?", "Se aparecer com fruta madura ou peixe fresquinho, eu faço festa antes mesmo do festival começar!", 12, "lan_fs_ing", "morango"),
                    O("Já marquei no calendário para não perder o dia.", "Perfeito! Prepara o sorriso e o estômago!", 6, "lan_fs_cal", null)));
            }
            else if (c.RecentPastFestival != null)
            {
                list.Add(N("lan_fest_after_" + c.RecentPastFestival.Key + "_A" + c.Year, DialogueCategory.FestivalTemporal, DialogueInfoValidity.Temporaria, "Rescaldo do " + c.RecentPastFestival.Name,
                    string.Format("Nossa, o(a) {0} do Dia {1} foi um sucesso! Não sobrou nem farelo nas travessas — o Danilo repetiu o prato três vezes!", c.RecentPastFestival.Name, c.RecentPastFestivalStartDay),
                    O("Sua comida foi o ponto alto da celebração!", "Awn, obrigada!! Ver todo mundo feliz comendo junto é a melhor recompensa!", 12, "lan_fp_elogio", null),
                    O("Agora é hora de descansar da correria das panelas?", "Que nada! Já estou anotando ideias de sobremesas novas para a próxima estação!", 10, "lan_fp_prox", null),
                    O("Fiquei feliz de celebrar junto com a vila.", "E você já faz parte da nossa mesa! Até a próxima festa!", 8, "lan_fp_mesa", null)));
            }

            if (c.HasP32)
            {
                list.Add(N("lan_ach_p32", DialogueCategory.EventosMundo, DialogueInfoValidity.RelacionadaAoJogador, "Banquete pelo P-32",
                    "Eu chorei de emoção quando vi o avião P-32 brilhando restaurado lá na fazenda! Merece um banquete amazônico inteiro — só me promete que não vai sumir sem dar um abraço!",
                    O("Não vou embora de Vila Yacanto, aqui virou minha casa.", "EBA!! Então já vou colocar um bolo de milho especial no forno para comemorar!", 14, "lan_p32_fica", "bolo_milho_lanita"),
                    O("Se eu viajar, ainda volto para comer sua moqueca!", "Haha, trato feito! Minha cozinha sempre vai ter um lugar reservado para você!", 12, "lan_p32_moqueca", null),
                    O("Obrigada por cada receita e conversa nessa jornada.", "Eu que agradeço por trazer tanta alegria para a nossa vila!", 10, "lan_p32_obg", null), true));
            }
            else if (c.HasBoat)
            {
                list.Add(N("lan_ach_boat", DialogueCategory.EventosMundo, DialogueInfoValidity.RelacionadaAoJogador, "Comida para o Mar",
                    "Menino, soube que o barco da praia voltou a navegar! Se você trouxer peixe do mar ou tempero diferente da Ilha Ancestral, eu testo uma receita inédita na hora!",
                    O("Vou levar comida sua na mochila para a travessia!", "Leva mesmo! Navegar de barriga vazia dá enjoo — prepara um caldo quente antes de sair!", 12, "lan_boat_mochila", null),
                    O("Se eu pescar algo raro por lá, trago para sua cozinha.", "Uhuuul! Peixe fresco do mar com ervas do vale vai ficar dos deuses!", 12, "lan_boat_peixe", null),
                    O("O Ytalo está sonhando alto com esse barco.", "Ele passou aqui rindo de orelha a orelha! Que bonito ver o sonho dele chegando perto!", 10, "lan_boat_ytalo", null), true));
            }
            else if (c.HasTemple)
            {
                list.Add(N("lan_ach_temple", DialogueCategory.EventosMundo, DialogueInfoValidity.RelacionadaAoJogador, "Templo na Floresta",
                    "A vila inteira está comentando que você descobriu um templo antigo depois da floresta oeste! Me diz: não vai esquecer de comer direito enquanto explora aquelas ruínas, né?",
                    O("Os altares pedem pratos e colheitas de todas as estações!", "Sério?! Então minha cozinha vai ser sua maior aliada nessa missão! Conta comigo!", 14, "lan_temp_altares", null),
                    O("Estou levando suas receitas para aguentar as trilhas longas.", "Aí sim! Energia alta e tempero bom para enfrentar qualquer mistério!", 10, "lan_temp_energia", null),
                    O("Vou explorar com calma, sem pular nenhuma refeição.", "Promessa de honra, hein! Quero você inteiro e forte!", 8, "lan_temp_calma", null), true));
            }

            if (c.Day == 1 && c.TotalDays > 28)
            {
                list.Add(N("lan_season_" + c.Year + "_" + c.Season, DialogueCategory.ClimaEEstacao, DialogueInfoValidity.Sazonal, "Cardápio de " + c.Season,
                    string.Format("Chegou o(a) {0} e eu já troquei todo o cardápio da cozinha! Cada estação traz frutas e raízes com um perfume totalmente diferente.", c.Season),
                    O("Qual prato combina melhor com o(a) " + c.Season + "?", "Combina com ingredientes colhidos agora e um bom peixe do rio — dá um salto de energia na hora!", 12, "lan_est_prato", null),
                    O("Vai testar alguma sobremesa nova nesta estação?", "Estou sonhando com uma torta de cacau e frutas da época — se achar cacau fresco, me avisa!", 12, "lan_est_cacau", "cacau"),
                    O("Vou plantar sementes novas hoje para abastecer a despensa.", "Maravilha! Colheita variada é o segredo de uma cozinha feliz!", 8, "lan_est_plantar", null)));
            }
            else if (c.TotalDays >= 4 && c.TotalDays <= 10)
            {
                list.Add(N("lan_week1", DialogueCategory.Cronologia, DialogueInfoValidity.Temporaria, "Primeira Semana na Vila",
                    "Olha só, já faz quase uma semana que você chegou e todo mundo na praça já fala de você com carinho! Já provou alguma receita caseira na sua fogueira?",
                    O("Estou começando a testar pratos com o que colho.", "Amei!! Quanto mais a gente conversar, mais receitas tradicionais da Amazônia vou te ensinar!", 12, "lan_w1_testar", null),
                    O("Que novidade está rolando entre os moradores essa semana?", "O Ytalo passou correndo jurando que viu um peixe maior que a ponte — quase derrubou minha cesta de tomates!", 10, "lan_w1_ytalo", null),
                    O("Obrigado pela acolhida, Lanita!", "Imagina! Minha porta está sempre aberta para um café e uma boa conversa!", 8, "lan_w1_obg", null)));
            }
            else if (c.TotalDays >= 21)
            {
                list.Add(N("lan_month1", DialogueCategory.Cronologia, DialogueInfoValidity.RelacionadaAoJogador, "Mesa de Família",
                    "Sabe o que eu percebi hoje? Você já faz parte do dia a dia de Vila Yacanto! Quando passo pela praça e não te vejo, já fico pensando se está ocupado na roça ou na mata.",
                    O("Sinto que encontrei amigos de verdade por aqui.", "Encontrou sim!! E com direito a receita secreta e bolo quentinho!", 14, "lan_m1_amigos", "bolo_milho_lanita"),
                    O("Suas comidas me deram energia nos dias mais difíceis.", "Fico toda boba ouvindo isso! Cozinhar para quem a gente gosta tem outro sabor.", 12, "lan_m1_energia", null),
                    O("Ainda quero aprender todos os pratos do seu caderno.", "Pode deixar que ainda tenho vários segredos culinários guardados para você!", 10, "lan_m1_caderno", null)));
            }

            if (!string.IsNullOrEmpty(c.Memory.LastGiftItemName) && c.Memory.LastGiftClassification == (int)GiftClassification.Ama)
            {
                list.Add(N("lan_mem_gift_" + c.Memory.LastGiftItemName, DialogueCategory.MemoriaAnterior, DialogueInfoValidity.RelacionadaAoJogador, "Ingrediente Favorito",
                    string.Format("Ai, ainda estou suspirando por aquele(a) {0} que você me deu! Usei com tanto carinho que a cozinha inteira ficou perfumada!", c.Memory.LastGiftItemName),
                    O("Fiquei super feliz que tenha servido para uma receita!", "Serviu e rendeu elogio até do Prefeito Dom Ramiro!", 12, "lan_mg_feliz", null),
                    O("Que outro ingrediente faz seus olhos brilharem?", "Cacau puro, morango maduro e abacaxi docinho — com esses três eu faço milagre!", 10, "lan_mg_pista", "cacau"),
                    O("Quando colher mais na fazenda, separo os melhores para você.", "Você é um amor! Já vou preparar um prato especial em troca!", 8, "lan_mg_separo", null)));
            }

            // Interações exclusivas da Lanita
            list.Add(N("lan_int_recipe_lesson", DialogueCategory.Profissao, DialogueInfoValidity.Permanente, "Aula de Culinária",
                "Estava testando um refogado de mandioca com ervas da Amazônia e lembrei de você! Quer aprender o ponto exato para a comida render muito mais energia na mochila?",
                O("Quero! Me ensina seus segredos de cozinha, Lanita!", "O truque é nunca apressar o fogo baixo e combinar raiz com erva fresca — anotei a técnica para suas próximas receitas!", 14, "lan_aula_sim", "cacau", "lan_aula_culinaria"),
                O("Precisa de algum ingrediente específico hoje?", "Se você encontrar cacau, abacaxi ou tomate maduro, traz aqui na minha bancada que a gente cria algo especial!", 12, "lan_aula_ing", "abacaxi", "lan_pedido_ingredientes"),
                O("Confesso que sou melhor comendo do que cozinhando!", "Haha, ótimo! Toda cozinheira precisa de um degustador sincero e animado!", 10, "lan_aula_comer", null), false, "lan_aula_culinaria"));

            list.Add(N("lan_gossip_village", DialogueCategory.FofocaDaVila, DialogueInfoValidity.Permanente, "Papo de Cozinha",
                "Você acredita que ontem o Danilo veio aqui perguntar quantas calorias tem meu Caldo de Mandioca? Acabou comendo duas tigelas inteiras antes mesmo de eu terminar de responder!",
                O("O Danilo leva o treino a sério até na hora do almoço!", "Leva! Mas quando sente o cheiro da moqueca, até a postura de lutador derrete!", 12, "lan_gof_danilo", null),
                O("Quem mais aparece na sua cozinha atrás de comida?", "O Wagner vem pedir ervas para estudar e o Luan aparece sempre que volta de uma trilha comprida!", 10, "lan_gof_clientes", null),
                O("Com esse tempero, não dá para culpar ninguém!", "Hihi, obrigada! Cozinha cheia é sinal de vila feliz!", 8, "lan_gof_tempero", null)));

            if (c.Hearts >= 2)
            {
                list.Add(N("lan_story_grandma", DialogueCategory.HistoriaPessoal, DialogueInfoValidity.Desbloqueavel, "Caderno da Avó",
                    "Quero te contar uma coisa bem minha: aprendi a cozinhar olhando minha avó mexer panela de barro cantando baixinho. Cada receita que eu te ensino tem uma anotação dela na margem do meu caderno.",
                    O("Que história linda, Lanita! Obrigado por compartilhar.", "Fico emocionada de passar essas receitas adiante para alguém que valoriza a terra.", 14, "lan_hist_avo", null, "lan_caderno_avo"),
                    O("Qual era a receita favorita da sua avó?", "Moqueca amazônica feita sem pressa em dia de chuva, com toda a família sentada em volta da mesa.", 12, "lan_hist_moqueca", "moqueca_amazonica"),
                    O("Vou guardar cada receita sua com o mesmo cuidado.", "Saber disso me enche de orgulho! Vamos continuar cozinhando muitas histórias!", 12, "lan_hist_cuidado", null), true, "lan_caderno_avo", 2));
            }

            if (c.Hearts >= 4)
            {
                list.Add(N("lan_confid_dream", DialogueCategory.HistoriaPessoal, DialogueInfoValidity.Desbloqueavel, "Sonho da Taberna",
                    "Posso te contar um segredo que ainda nem contei para o Dom Ramiro? Meu maior sonho é um dia abrir um cantinho de culinária amazônica na praça onde viajantes de longe provem os sabores de Vila Yacanto.",
                    O("Vai ser o lugar mais famoso de toda a região!", "Aiii, você sempre me dá coragem! E o primeiro prato do cardápio vai ter o seu nome!", 16, "lan_conf_apoio", null, "lan_sonho_restaurante"),
                    O("Eu posso fornecer as melhores colheitas da fazenda para você!", "Fechado!! Parceria oficial entre a melhor fazenda e a cozinha mais animada do vale!", 14, "lan_conf_parceria", "morango"),
                    O("Você já faz a vila inteira feliz com o que cozinha hoje.", "Obrigada por acreditar em mim assim, de coração mesmo!", 12, "lan_conf_coracao", null), true, "lan_sonho_restaurante", 4));
            }
        }

        // =====================================================================
        // 3. LUAN — O MOCHILEIRO (Aventureiro, mapas, viagens, exploração)
        // =====================================================================
        private static void BuildLuan(DialogueBuildContext c, List<SocialConversationNode> list)
        {
            if (c.TotalDays == 1)
            {
                list.Add(N("lua_day1", DialogueCategory.Cronologia, DialogueInfoValidity.Temporaria, "Chegada de Viajante",
                    "E aí! Você é o sobrevivente do avião P-32, né? Cara, já vi muita chegada maluca nas minhas viagens, mas cair de avião no meio de um vale secreto ganha de todas!",
                    O("Foi um pouso bem mais agitado do que eu planejava.", "Imagino! Mas relaxa — Vila Yacanto tem o melhor pessoal do mapa e trilhas incríveis para explorar.", 12, "lua_d1_pouso", null),
                    O("Você conhece os caminhos ao redor da fazenda?", "Mapeio tudo por aqui! Há cinco florestas ligadas ao vale, além da praia e da mina na serra.", 12, "lua_d1_mapas", null, "lua_mapa_inicial"),
                    O("Alguma dica de mochileiro para o primeiro dia?", "Leve só o essencial, guarde espaço na mochila para raridades e nunca subestime o cair da noite!", 10, "lua_d1_dica", null)));
            }
            else if (c.TotalDays <= 3)
            {
                list.Add(N("lua_day2_3", DialogueCategory.Cronologia, DialogueInfoValidity.Temporaria, "Primeiras Trilhas",
                    "Fala, explorador! Já deu para esticar as pernas fora da fazenda nesses primeiros dias? Estou rabiscando umas rotas novas no meu caderno de campo.",
                    O("Já comecei a reconhecer o caminho até a vila.", "Show! Quando estiver com mais fôlego, testa as trilhas das florestas ao norte e a oeste.", 10, "lua_d2_vila", null),
                    O("Que itens raros costumam aparecer nas trilhas daqui?", "Obsidiana, sílex e flores que só abrem à noite — se achar algo diferente, me mostra!", 12, "lua_d2_raros", "obsidiana"),
                    O("Ainda estou organizando minhas ferramentas básicas.", "Faz certo! Mochileiro experiente prepara o equipamento antes de encarar estrada longa.", 8, "lua_d2_ferr", null)));
            }

            if (c.ActiveFestival != null)
            {
                list.Add(N("lua_fest_now_" + c.ActiveFestival.Key + "_A" + c.Year, DialogueCategory.FestivalTemporal, DialogueInfoValidity.Temporaria, c.ActiveFestival.Name,
                    c.Festivals.GetNpcFestivalDialogue(c.Npc, c.ActiveFestival, false),
                    O("Você já viu uma festa parecida nas suas viagens pelo Brasil?", "Vi várias, mas o clima acolhedor de " + c.ActiveFestival.Name + " aqui em Vila Yacanto é único!", 12, "lua_fn_viagens", null),
                    O("Qual atividade da praça você vai encarar primeiro?", "Quero rodar tudo: " + string.Join(", ", c.ActiveFestival.Activities) + " — e ainda anotar tudo no meu diário!", 10, "lua_fn_ativ", null),
                    O("Boa festa, Luan! Depois a gente compara anotações.", "Fechou, parceiro! Aproveita cada canto da praça!", 8, "lua_fn_tchau", null)));
            }
            else if (c.EveFestival != null)
            {
                list.Add(N("lua_fest_eve_" + c.EveFestival.Key + "_A" + c.Year, DialogueCategory.FestivalTemporal, DialogueInfoValidity.Temporaria, "Véspera: " + c.EveFestival.Name,
                    string.Format("Amanhã eu deixo a mochila encostada: começa o(a) {0} às {1:00}h na {2}! Nada de sumir na trilha amanhã, hein!", c.EveFestival.Name, (int)c.EveFestival.StartHour, c.EveFestival.Location),
                    O("Até o mochileiro tira folga para a festa da vila?", "Com certeza! Viajar é ótimo, mas celebrar com os amigos aqui não tem preço!", 10, "lua_fe_folga", null),
                    O("O que não posso perder amanhã?", "Fica de olho em " + string.Join(" e ", c.EveFestival.Activities) + " — a praça inteira muda de cara!", 10, "lua_fe_ativ", null),
                    O("Te vejo na praça amanhã!", "Bora! Vou estar lá cedo registrando tudo no meu caderno!", 6, "lua_fe_vejo", null)));
            }
            else if (c.SoonFestival != null)
            {
                list.Add(N("lua_fest_soon_" + c.SoonFestival.Key + "_A" + c.Year, DialogueCategory.FestivalTemporal, DialogueInfoValidity.Temporaria, "Roteiro: " + c.SoonFestival.Name,
                    string.Format("Já marquei no meu mapa de viagem: daqui a {0} dias rola o(a) {1} (Dia {2})! É uma das tradições mais legais que conheci por aqui.", c.SoonFestivalDaysLeft, c.SoonFestival.Name, c.SoonFestivalStartDay),
                    O("Como é essa tradição aqui em Vila Yacanto?", c.SoonFestival.Description + " Vale muito a pena estar na vila nesse dia!", 10, "lua_fs_trad", null),
                    O("Você volta de todas as trilhas antes do festival?", "Sempre! Não perco uma festa de Vila Yacanto por nada.", 8, "lua_fs_volta", null),
                    O("Vou planejar minhas expedições para estar livre no Dia " + c.SoonFestivalStartDay + ".", "Boa estratégia de explorador! Nos vemos lá!", 6, "lua_fs_plan", null)));
            }
            else if (c.RecentPastFestival != null)
            {
                list.Add(N("lua_fest_past_" + c.RecentPastFestival.Key + "_A" + c.Year, DialogueCategory.FestivalTemporal, DialogueInfoValidity.Temporaria, "Diário pós-" + c.RecentPastFestival.Name,
                    string.Format("Anotei três páginas inteiras no meu diário sobre o(a) {0} do Dia {1}! Que energia absurda a vila teve naquele dia!", c.RecentPastFestival.Name, c.RecentPastFestivalStartDay),
                    O("Foi incrível participar junto com todo mundo!", "Demais! Agora que a praça acalmou, já bateu vontade de desbravar trilha nova!", 10, "lua_fp_incrivel", null),
                    O("Você desenha os festivais no seu caderno de viagem?", "Faço uns rascunhos rápidos — não chegam perto dos da Elisa, mas guardam a memória!", 10, "lua_fp_caderno", null),
                    O("Bora voltar para as expedições então!", "Bora! Mochila pronta e bússola na mão!", 6, "lua_fp_bora", null)));
            }

            if (c.HasP32)
            {
                list.Add(N("lua_ach_p32", DialogueCategory.EventosMundo, DialogueInfoValidity.RelacionadaAoJogador, "Asas do P-32",
                    "CARA!! Você realmente reconstruiu o avião P-32!! Eu já vi barco, trem e jipe no meio do mato, mas ver um avião renascer num vale amazônico é história para a vida inteira!",
                    O("Se eu levantar voo um dia, te levo para mapear o vale lá de cima!", "FECHADO!! Imagina a vista aérea da Floresta do Templo e da Ilha Ancestral!", 16, "lua_p32_voo", null),
                    O("Ainda quero explorar cada canto a pé antes de qualquer viagem.", "Esse é o espírito! Quem caminha na terra conhece segredos que o céu não mostra.", 12, "lua_p32_ape", null),
                    O("Obrigado pelas dicas de trilha desde o começo, Luan.", "Tamo junto, parceiro! Melhor dupla de exploradores de Vila Yacanto!", 10, "lua_p32_obg", null), true));
            }
            else if (c.HasBoat)
            {
                list.Add(N("lua_ach_boat", DialogueCategory.EventosMundo, DialogueInfoValidity.RelacionadaAoJogador, "Rota Marítima",
                    "NÃO CREIO! Você colocou o barco da praia para navegar até a Ilha Ancestral?! Meu caderno de mapas acabou de ganhar uma página inteira de oceano!",
                    O("Quero mapear a Ilha Ancestral — alguma dica de exploração?", "Percorre primeiro toda a linha da praia para marcar pontos de retorno antes de entrar no centro da ilha.", 12, "lua_boat_dica", null),
                    O("Encontrei recursos por lá que não existem no continente.", "Se trouxer alguma pedra rara ou essência de lá, eu piro só de analisar!", 12, "lua_boat_raro", "obsidiana"),
                    O("Vou anotar tudo que descobrir para você atualizar seus mapas.", "Valeu demais!! Essa parceria de exploração é imbatível!", 10, "lua_boat_mapas", null), true));
            }
            else if (c.HasTemple)
            {
                list.Add(N("lua_ach_temple", DialogueCategory.EventosMundo, DialogueInfoValidity.RelacionadaAoJogador, "Mapa do Templo Asteca",
                    "NÃO ACREDITO! Você achou mesmo a Floresta Antiga e o Templo Asteca depois da mata oeste?! Meu mapa de viagens acaba de ganhar o maior capítulo da minha vida!",
                    O("Tem dez altares antigos lá dentro esperando oferendas das estações.", "Dez altares?! Isso explica as lendas antigas que eu ouvia nas pousadas do norte!", 14, "lua_temp_altares", null),
                    O("A entrada é monumental e cheia de energia estranha.", "Eu sabia que aquela trilha oeste escondia algo gigantesco! Vai com preparo dobrado!", 12, "lua_temp_energia", null),
                    O("Posso te ajudar a marcar o caminho seguro no seu caderno.", "Por favor!! Um mapa seguro até o templo vale mais que ouro!", 12, "lua_temp_mapa", null), true));
            }

            if (c.Day == 1 && c.TotalDays > 28)
            {
                list.Add(N("lua_season_" + c.Year + "_" + c.Season, DialogueCategory.ClimaEEstacao, DialogueInfoValidity.Sazonal, "Trilhas de " + c.Season,
                    string.Format("Virada para o(a) {0}! Nas viagens eu aprendi que mudar a estação muda totalmente a cara das trilhas, das flores e dos atalhos na floresta.", c.Season),
                    O("Quais caminhos você recomenda explorar primeiro no(a) " + c.Season + "?", "Dá uma passada na floresta oeste e na praia — cada estação revela itens diferentes pelo chão!", 12, "lua_est_cam", null),
                    O("Você costuma mudar o que carrega na mochila?", "Sim! Na chuva reforço capa e tocha; no sol forte levo cantil cheio e fruta fresca!", 10, "lua_est_moch", null),
                    O("Bora desbravar essa nova temporada!", "É isso aí! Pé na trilha e olho vivo!", 8, "lua_est_bora", null)));
            }
            else if (c.TotalDays >= 4 && c.TotalDays <= 10)
            {
                list.Add(N("lua_week1", DialogueCategory.Cronologia, DialogueInfoValidity.Temporaria, "Ritmo de Estrada",
                    "Uma semana em Vila Yacanto e você já anda pelo vale como se tivesse nascido aqui! Já achou algum atalho secreto entre as florestas?",
                    O("Estou descobrindo as ligações entre a vila, a praia e as matas.", "Quando você conecta todos os caminhos na cabeça, o mapa inteiro ganha vida!", 10, "lua_w1_caminhos", null),
                    O("Qual foi o lugar mais curioso que você viu por aqui?", "Ouvi o Wagner e a Elisa falando de flores que só abrem sob a lua — estou louco para achar uma!", 12, "lua_w1_flores", "flor_lua_noturna"),
                    O("Ainda tenho muito terreno para mapear.", "Vai sem pressa! O melhor da viagem é o que aparece no meio do caminho.", 8, "lua_w1_mapear", null)));
            }
            else if (c.TotalDays >= 21)
            {
                list.Add(N("lua_month1", DialogueCategory.Cronologia, DialogueInfoValidity.RelacionadaAoJogador, "Raízes no Vale",
                    "Engraçado, né? Eu cheguei de passagem, você caiu do céu literalmente, e agora nós dois conhecemos cada pedra de Vila Yacanto como se fosse nossa casa.",
                    O("Você ainda pensa em voltar para a estrada um dia?", "A estrada sempre chama, mas agora sei que sempre vou ter um porto seguro para voltar aqui.", 12, "lua_m1_estrada", null),
                    O("Você é o melhor guia que eu poderia ter encontrado.", "Valeu, parceiro! Mas hoje em dia você já descobre lugares que nem eu tinha mapeado!", 12, "lua_m1_guia", null),
                    O("Ainda há muitos segredos escondidos neste vale.", "E nós vamos desbravar cada um deles!", 10, "lua_m1_segredos", null)));
            }

            if (!string.IsNullOrEmpty(c.Memory.LastGiftItemName) && c.Memory.LastGiftClassification == (int)GiftClassification.Ama)
            {
                list.Add(N("lua_mem_gift_" + c.Memory.LastGiftItemName, DialogueCategory.MemoriaAnterior, DialogueInfoValidity.RelacionadaAoJogador, "Relíquia na Mochila",
                    string.Format("Cara, aquele(a) {0} que você me deu virou o xodó da minha mochila! Toda vez que paro para descansar na trilha eu dou uma olhada nele!", c.Memory.LastGiftItemName),
                    O("Sabia que um explorador ia dar valor a isso!", "Acertou em cheio! Você conhece gosto de viajante como ninguém.", 12, "lua_mg_valor", null),
                    O("Que outro item de expedição você procura?", "Obsidiana, essência espiritual e um bom café antes de sair cedo pela trilha!", 10, "lua_mg_pista", "obsidiana"),
                    O("Se achar mais raridades nas expedições, te mostro!", "Combinado! Adoro catalogar achados novos!", 8, "lua_mg_mais", null)));
            }

            // Interações Exclusivas do Luan
            list.Add(N("lua_int_map_share", DialogueCategory.Interesses, DialogueInfoValidity.Permanente, "Mapa de Exploração",
                "Estava comparando minhas anotações das cinco florestas ao redor do vale. Quer que eu te passe os pontos de referência para nunca se perder nas trilhas mais distantes?",
                O("Quero sim! Compartilha suas notas de mapa comigo!", "Anota aí: ao norte a mata fecha mais rápido, ao sul corre a água até a praia e além da mata oeste existem pedras antigas que quase ninguém alcança!", 14, "lua_mapa_sim", "obsidiana", "lua_mapa_florestas"),
                O("Você está procurando algum item raro de regiões distantes?", "Se você cruzar com Obsidiana ou uma Flor-da-Lua Noturna nas expedições, traz para mim que eu registro a localização exata!", 12, "lua_item_distante", "flor_lua_noturna", "lua_pedido_raridade"),
                O("Prefiro descobrir os caminhos no susto, sem spoiler!", "Haha, espírito raiz de aventureiro! Boa sorte lá fora!", 8, "lua_sem_spoiler", null), false, "lua_mapa_florestas"));

            if (c.Hearts >= 2)
            {
                list.Add(N("lua_story_north_trip", DialogueCategory.HistoriaPessoal, DialogueInfoValidity.Desbloqueavel, "Viagem pelo Rio Negro",
                    "Te conto uma das minhas melhores viagens: uma vez peguei carona num barco de madeira por quatro dias seguidos no norte, dormindo em rede sob um céu que parecia salpicado de poeira dourada.",
                    O("O que te fez parar justamente em Vila Yacanto?", "Vim seguindo a história de um vale escondido onde o solo nunca empobrece. Cheguei e nunca mais quis sair.", 14, "lua_hist_parar", null, "lua_historia_viagem"),
                    O("Você sente falta daquela liberdade de acordar em outro lugar?", "Às vezes bate saudade, mas explorar as matas daqui com amigos de verdade é outra aventura.", 12, "lua_hist_liberd", null),
                    O("Essa história dá vontade de sair explorando agora mesmo!", "Então enche o cantil e bora! O mundo recompensa quem caminha!", 10, "lua_hist_vontade", "cafe"), true, "lua_historia_viagem", 2));
            }

            if (c.Hearts >= 4)
            {
                list.Add(N("lua_confid_compass", DialogueCategory.HistoriaPessoal, DialogueInfoValidity.Desbloqueavel, "Bússola Desregulada",
                    "Segredo entre exploradores: toda vez que eu me aproximo das florestas antigas a oeste, a agulha da minha bússola gira devagar em círculo, como se a própria terra puxasse o norte para lá.",
                    O("Será que é a magia antiga do vale interferindo?", "Tenho certeza! Eu nunca contei para não acharem que é papo de viajante, mas você já sentiu essa energia, né?", 16, "lua_conf_magia", null, "lua_segredo_bussola"),
                    O("Mostra isso para o Wagner, ele ia ficar maluco analisando!", "Boa ideia! Se juntar ciência dele com mapa meu, a gente decifra esse vale inteiro!", 12, "lua_conf_wagner", null),
                    O("Bom saber — então lá o melhor guia é a observação da mata.", "Exatamente! Árvores, sol e marcas no chão nunca mentem.", 12, "lua_conf_guia", null), true, "lua_segredo_bussola", 4));
            }
        }

        // =====================================================================
        // 4. YTALO — O GAROTO PESCADOR (Brincalhão, sonhador, pesca e Boto)
        // =====================================================================
        private static void BuildYtalo(DialogueBuildContext c, List<SocialConversationNode> list)
        {
            if (c.TotalDays == 1)
            {
                list.Add(N("yta_day1", DialogueCategory.Cronologia, DialogueInfoValidity.Temporaria, "Encontro na Beira do Rio",
                    "EI!! Você é o cara que caiu do avião P-32?! Que doideira!! Se você sobreviveu a isso, aposto que aguenta segurar um Pirarucu gigante na vara de pesca!",
                    O("Acabei de chegar, mas topo aprender a pescar depois!", "ISSO AÍ! Quando pegar sua vara, corre pro rio que eu te mostro onde os peixões se escondem!", 12, "yta_d1_pescar", "peixe_pirarucu"),
                    O("Os rios daqui têm tantos peixes assim?", "Tem peixe de manhã, de noite, na chuva e em cada estação! Eu conheço quase todos pelo nome!", 12, "yta_d1_rios", null),
                    O("Você mora aqui na beira da água?", "Quase! Todo mundo sabe que eu sou filho do Boto — o rio é meu quintal!", 10, "yta_d1_boto", null)));
            }
            else if (c.TotalDays <= 3)
            {
                list.Add(N("yta_day2_3", DialogueCategory.Cronologia, DialogueInfoValidity.Temporaria, "Primeiras Pescarias",
                    "E aí!! Já jogou a linha no rio nesses primeiros dias? Hoje a água tá com aquela cor boa que faz peixe curioso morder rápido!",
                    O("Ainda estou pegando o jeito do tempo da fisgada.", "Truque do mestre Ytalo: quando a boia afundar de vez, puxa firme sem hesitar!", 12, "yta_d2_fisgada", null, "yta_tecnica_fisgada"),
                    O("Qual peixe mais legal eu posso achar na Primavera?", "Fica de olho na Piraputanga e no Tucunaré — e se chover, corre pra água que aparece surpresa!", 12, "yta_d2_primavera", null),
                    O("Logo vou passar um dia inteiro pescando contigo!", "Fechado!! Vamos apostar quem puxa o maior!", 10, "yta_d2_aposta", null)));
            }

            if (c.ActiveFestival != null)
            {
                list.Add(N("yta_fest_now_" + c.ActiveFestival.Key + "_A" + c.Year, DialogueCategory.FestivalTemporal, DialogueInfoValidity.Temporaria, c.ActiveFestival.Name,
                    c.Festivals.GetNpcFestivalDialogue(c.Npc, c.ActiveFestival, false),
                    O("Você largou a vara de pesca hoje para curtir a festa?", "Laguei só um pouquinho! Mas já tô de olho em " + string.Join(" e ", c.ActiveFestival.Activities) + "!", 12, "yta_fn_vara", null),
                    O("Aposta que ainda vai contar história de pescador hoje?", "Haha, história de pescador não — fatos reais do rio! Vem curtir a praça!", 10, "yta_fn_hist", null),
                    O("Boa diversão, Ytalo! Depois vamos pro rio!", "Combinado! Hoje é dia de festa e comida boa da Lanita!", 8, "yta_fn_div", null)));
            }
            else if (c.EveFestival != null)
            {
                list.Add(N("yta_fest_eve_" + c.EveFestival.Key + "_A" + c.Year, DialogueCategory.FestivalTemporal, DialogueInfoValidity.Temporaria, "Véspera: " + c.EveFestival.Name,
                    string.Format("Amanhã é {0} às {1:00}h lá na {2}! Nem vou conseguir dormir direito de tanta animação — até os peixes parecem estar pulando mais hoje!", c.EveFestival.Name, (int)c.EveFestival.StartHour, c.EveFestival.Location),
                    O("O que você mais quer fazer amanhã na festa?", "Quero participar de " + string.Join(", ", c.EveFestival.Activities) + " e comer todos os doces da praça!", 10, "yta_fe_fazer", null),
                    O("Será que o Velho Mateus também vai para a praça?", "Vai sim! Ele finge que é sério, mas adora contar causo do mar no meio da festa!", 10, "yta_fe_mateus", null),
                    O("Te encontro amanhã cedo lá!", "Pode apostar! Quem chegar por último paga um peixe assado!", 8, "yta_fe_aposta", null)));
            }
            else if (c.SoonFestival != null)
            {
                list.Add(N("yta_fest_soon_" + c.SoonFestival.Key + "_A" + c.Year, DialogueCategory.FestivalTemporal, DialogueInfoValidity.Temporaria, "Contagem: " + c.SoonFestival.Name,
                    string.Format("Faltam só {0} dias pro(a) {1} no Dia {2}! Tô até treinando umas histórias novas do Boto pra contar na praça!", c.SoonFestivalDaysLeft, c.SoonFestival.Name, c.SoonFestivalStartDay),
                    O("Como é esse festival aqui na vila?", c.SoonFestival.Description + " Todo mundo se junta e esquece o cansaço!", 10, "yta_fs_como", null),
                    O("Você pesca algum peixe especial para a festa?", "Tento sempre pegar um Dourado bem bonito para deixar a Lanita de boca aberta!", 10, "yta_fs_peixe", "peixe_dourado"),
                    O("Vou estar lá no Dia " + c.SoonFestivalStartDay + " sem falta!", "Demorou! Vai ser épico!", 6, "yta_fs_la", null)));
            }
            else if (c.RecentPastFestival != null)
            {
                list.Add(N("yta_fest_past_" + c.RecentPastFestival.Key + "_A" + c.Year, DialogueCategory.FestivalTemporal, DialogueInfoValidity.Temporaria, "Pós-" + c.RecentPastFestival.Name,
                    string.Format("O(a) {0} do Dia {1} foi bom demais!! Ri tanto que quase perdi o fôlego — agora já tô de volta na margem vendo se os peixes sentiram minha falta!", c.RecentPastFestival.Name, c.RecentPastFestivalStartDay),
                    O("Você animou a praça inteira naquele dia!", "Hehe, missão cumprida! Festa parada não combina com Vila Yacanto!", 10, "yta_fp_animou", null),
                    O("Os peixes voltaram a morder bem hoje?", "Tão mordendo que é uma beleza! Bora jogar a linha!", 10, "yta_fp_morder", null),
                    O("Até a próxima celebração, pescador!", "Até lá! E se pegar um peixão, me mostra primeiro!", 6, "yta_fp_ate", null)));
            }

            if (c.HasP32)
            {
                list.Add(N("yta_ach_p32", DialogueCategory.EventosMundo, DialogueInfoValidity.RelacionadaAoJogador, "Avião no Céu",
                    "CARAMBA!! O avião P-32 inteiro de novo!! Se você voar por cima do oceano algum dia, olha pra baixo e vê se o mar é mesmo infinito igual o Velho Mateus diz!",
                    O("Quando eu voar, te conto cada detalhe do oceano!", "Combinado!! E me traz uma concha lá do outro lado do mundo!", 14, "yta_p32_mar", "concha"),
                    O("Ainda temos muitos peixes gigantes para pescar aqui antes!", "Aí sim! Pirarucu, Piraíba e tudo que existir nesses rios!", 12, "yta_p32_peixe", "peixe_pirarucu"),
                    O("Você foi o melhor parceiro de pescaria dessa aventura!", "E vou continuar sendo! Tamo junto, capitão!", 10, "yta_p32_parceiro", null), true));
            }
            else if (c.HasBoat)
            {
                list.Add(N("yta_ach_boat", DialogueCategory.EventosMundo, DialogueInfoValidity.RelacionadaAoJogador, "Barco Restaurado",
                    "EI!! Você viu o barco da praia totalmente restaurado?! Agora dá para navegar até a Ilha Ancestral — estou quase realizando meu sonho de conhecer o mar de verdade!",
                    O("Vou te levar para ver as águas da Ilha Ancestral!", "SÉRIO?! Eu juro que não vou pular no mar antes da hora... quer dizer, talvez eu pule!", 14, "yta_boat_levar", "concha"),
                    O("Os peixes de lá são diferentes dos do rio?", "Dizem que em água salgada e na ilha aparecem peixes enormes que ninguém nunca pescou aqui!", 12, "yta_boat_peixe", null),
                    O("Foi resultado de muita pescaria nas quatro estações.", "Você provou que tem paciência de pescador lendário!", 10, "yta_boat_est", null), true));
            }
            else if (c.HasTemple)
            {
                list.Add(N("yta_ach_temple", DialogueCategory.EventosMundo, DialogueInfoValidity.RelacionadaAoJogador, "Templo das Águas",
                    "Ouvi falar que você achou um templo escondido lá na mata oeste! Tem rio passando perto de lá ou só pedra antiga cheia de mistério?",
                    O("Um dos altares lá dentro pede peixes raros de todas as estações!", "O QUÊ?! Um altar de pesca?! Pode contar comigo para te dar todas as dicas de clima e horário!", 14, "yta_temp_altar", null),
                    O("A Iara apareceu na entrada e falou sobre o equilíbrio do vale.", "A Iara?! Eu SEMPRE disse que as lendas das águas são reais! Meu pai Boto deve conhecer ela!", 12, "yta_temp_iara", null),
                    O("Vou precisar melhorar ainda mais minha pescaria.", "Bora treinar na margem então! Peixe nenhum vai escapar de você!", 10, "yta_temp_treinar", null), true));
            }

            if (c.Day == 1 && c.TotalDays > 28)
            {
                list.Add(N("yta_season_change_" + c.Year + "_" + c.Season, DialogueCategory.ClimaEEstacao, DialogueInfoValidity.Sazonal, "Peixes de " + c.Season,
                    string.Format("Virou pro(a) {0}!! Sabe o que isso significa?! Os cardumes mudam todinhos nos rios e na praia — hora de caçar espécies novas!", c.Season),
                    O("Qual peixe raro aparece mais no(a) " + c.Season + "?", "Testa pescar na chuva e depois que escurece — é quando os peixes mais raros da estação sobem!", 12, "yta_est_raro", null),
                    O("Você já pegou algum diferente hoje de manhã?", "Quase puxei um bichão ali perto da ponte, mas ele deu um salto e escapou rindo da minha cara!", 10, "yta_est_escapou", null),
                    O("Vou pegar minha vara e correr para a margem!", "Bora! Se fisgar um gigante, grita que eu vou ver!", 8, "yta_est_correr", null)));
            }
            else if (c.TotalDays >= 4 && c.TotalDays <= 10)
            {
                list.Add(N("yta_week1", DialogueCategory.Cronologia, DialogueInfoValidity.Temporaria, "Semana no Rio",
                    "Já faz quase uma semana que você chegou e já tô te vendo passar perto da ponte todo dia! A água daqui vicia, não vicia?",
                    O("Pescar ajuda muito a relaxar e conseguir comida.", "E ainda rende um dinheirão e ótimas receitas com a Lanita!", 10, "yta_w1_relax", null),
                    O("Você passa o dia inteiro na beira do rio?", "Quase todo dia! Só saio pra comer ou pra ouvir o Velho Mateus contar histórias do mar.", 10, "yta_w1_dia", "concha"),
                    O("Ainda vou pescar um peixe maior que o seu recorde!", "HAHAHA, duvido! Mas quero ver você tentar!", 10, "yta_w1_recorde", null)));
            }
            else if (c.TotalDays >= 21)
            {
                list.Add(N("yta_month1", DialogueCategory.Cronologia, DialogueInfoValidity.RelacionadaAoJogador, "Dupla de Pescadores",
                    "Faz um tempão que você tá em Vila Yacanto e eu já te considero meu parceiro oficial de pescaria! Até os peixes já conhecem o barulho da sua boia!",
                    O("Aprendi boa parte dos meus truques de rio com você.", "Hehe, mestre Ytalo sempre forma campeões!", 12, "yta_m1_truques", null),
                    O("Quando a gente vai realizar seu sonho de ver o mar aberto?", "Logo! Cada concha que eu guardo me deixa mais perto desse dia!", 12, "yta_m1_mar", "concha"),
                    O("Bora continuar batendo recordes nas águas do vale!", "É isso aí! Vara na mão e olho na água!", 10, "yta_m1_recorde", null)));
            }

            if (!string.IsNullOrEmpty(c.Memory.LastGiftItemName) && c.Memory.LastGiftClassification == (int)GiftClassification.Ama)
            {
                list.Add(N("yta_mem_gift_" + c.Memory.LastGiftItemName, DialogueCategory.MemoriaAnterior, DialogueInfoValidity.RelacionadaAoJogador, "Troféu de Pescaria",
                    string.Format("Cara, eu ainda tô mostrando aquele(a) {0} que você me deu pra todo mundo na ponte! Nunca ganhei presente tão maneiro!", c.Memory.LastGiftItemName),
                    O("Fico feliz que tenha curtido tanto!", "Curti demais! Você sabe escolher presente de pescador raiz!", 12, "yta_mg_curti", null),
                    O("Qual outro peixe ou lembrança você sonha em ganhar?", "Um Pirarucu gigante ou uma concha bonita da praia que dê pra escutar o som do mar!", 10, "yta_mg_pista", "peixe_pirarucu"),
                    O("Na próxima pescaria boa eu separo outro pra você.", "Oba!! Já vou preparar o lugar de honra!", 8, "yta_mg_prox", null)));
            }

            // Interações Exclusivas do Ytalo (com o exemplo exato do pedido!)
            list.Add(N("yta_int_big_fish", DialogueCategory.Profissao, DialogueInfoValidity.Permanente, "Desafio do Peixe Grande",
                "Hoje o rio está diferente. Aposto que tem peixe grande escondido lá no fundo!",
                O("Que tipo de peixe você acha que está por lá?", "Se chover ou cair a noite, pode subir Surubim-da-Cheia ou até Pirarucu! Fica atento no brilho da água!", 14, "yta_des_tipo", "peixe_pirarucu", "yta_desafio_pesca"),
                O("Você já conseguiu pescar algum grande?", "Uma vez segurei um tão pesado que quase fui puxado pra dentro do rio — tenho certeza que era amigo do meu pai Boto!", 12, "yta_des_ja", null),
                O("Vou aproveitar para dar uma olhada no rio.", "Vai lá! Se fisgar um grandão, traz aqui pra eu medir com meus próprios olhos!", 10, "yta_des_olhada", null), false, "yta_desafio_pesca"));

            if (c.Hearts >= 2)
            {
                list.Add(N("yta_story_boto", DialogueCategory.HistoriaPessoal, DialogueInfoValidity.Desbloqueavel, "A Lenda do Boto",
                    "Vou te contar uma coisa séria sem rir: todo fim de tarde quando o rio fica rosado, eu juro que vejo um vulto nadando devagar perto da ponte. Por isso eu acredito que sou filho do Boto.",
                    O("Acho bonito você carregar essa ligação com o rio.", "Valeu por não tirar sarro! Muita gente ri, mas quem escuta o rio entende.", 14, "yta_boto_respeito", null, "yta_historia_boto"),
                    O("O Boto já te ajudou a achar algum cardume raro?", "Várias vezes! Quando a água faz redemoinho sem vento, eu jogo a linha ali e sempre vem peixe bom!", 12, "yta_boto_ajuda", "peixe_dourado"),
                    O("Vou prestar atenção na ponte no fim da tarde também.", "Presta mesmo! Se vir o brilho na água, dá um aceno por mim!", 10, "yta_boto_ponte", null), true, "yta_historia_boto", 2));
            }

            if (c.Hearts >= 4)
            {
                list.Add(N("yta_confid_ocean", DialogueCategory.HistoriaPessoal, DialogueInfoValidity.Desbloqueavel, "Sonho do Mar Infinito",
                    "Posso te confessar um segredo de melhor amigo? Eu guardo todas as conchas que acho dentro de uma caixinha debaixo da cama. Antes de dormir eu encosto uma no ouvido pra imaginar o barulho do mar infinito.",
                    O("Um dia você ainda vai ver esse mar com seus próprios olhos!", "Promete que quando eu for, você vai junto pescar na primeira onda?", 16, "yta_conf_promessa", "concha", "yta_confidencia_mar"),
                    O("Que lindo, Ytalo! Nunca perca esse jeito sonhador.", "Com um amigo igual você me incentivando, não perco nunca!", 14, "yta_conf_sonho", null),
                    O("Vou procurar as conchas mais bonitas da praia para sua coleção.", "Sério?! Você é o melhor parceiro que existe em Vila Yacanto!", 12, "yta_conf_concha", "concha"), true, "yta_confidencia_mar", 4));
            }
        }

        // =====================================================================
        // 5. ELISA — A TATUADORA (Artística, serena, pigmentos, respeito cultural)
        // =====================================================================
        private static void BuildElisa(DialogueBuildContext c, List<SocialConversationNode> list)
        {
            if (c.TotalDays == 1)
            {
                list.Add(N("eli_day1", DialogueCategory.Cronologia, DialogueInfoValidity.Temporaria, "Primeiro Olhar",
                    "Você é o sobrevivente do P-32... fico aliviada de ver que está de pé. Quando a poeira baixar, passe pelo meu estúdio — às vezes observar arte e silêncio acalma a mente.",
                    O("Obrigado, Elisa. Você trabalha com tatuagens e desenhos?", "Sim. Estudo traços botânicos e padrões amazônicos aprendidos com artistas locais, sempre com respeito às origens.", 12, "eli_d1_arte", null),
                    O("Você usa pigmentos da própria floresta?", "Carvão fino, argila, açaí e flores raras me inspiram nos estudos de cor e textura.", 12, "eli_d1_pigmento", "flor_lua_noturna"),
                    O("Vou visitar seu estúdio assim que me organizar.", "Sem pressa. As portas ficam abertas para quem aprecia detalhes.", 8, "eli_d1_visita", null)));
            }
            else if (c.TotalDays <= 3)
            {
                list.Add(N("eli_day2_3", DialogueCategory.Cronologia, DialogueInfoValidity.Temporaria, "Cores do Vale",
                    "Já começou a notar como a luz da manhã muda as cores das folhas por aqui? Nos primeiros dias a gente só corre, mas o vale recompensa quem desacelera e observa.",
                    O("As árvores e flores daqui têm tons muito diferentes.", "Cada estação troca toda a paleta da floresta. Guardo rascunhos de todas elas.", 12, "eli_d2_tons", null),
                    O("Que materiais naturais você mais usa no seu trabalho?", "Carvão vegetal bem fino, argila limpa e frutos escuros como açaí e jabuticaba.", 12, "eli_d2_mat", "argila"),
                    O("Estou tentando prestar mais atenção nos detalhes ao redor.", "Esse olhar atento vai te ajudar tanto na arte quanto na sobrevivência.", 8, "eli_d2_atento", null)));
            }

            if (c.ActiveFestival != null)
            {
                list.Add(N("eli_fest_now_" + c.ActiveFestival.Key + "_A" + c.Year, DialogueCategory.FestivalTemporal, DialogueInfoValidity.Temporaria, c.ActiveFestival.Name,
                    c.Festivals.GetNpcFestivalDialogue(c.Npc, c.ActiveFestival, false),
                    O("Você ajudou a criar os enfeites e bandeiras da praça?", "Desenhei vários padrões novos para as faixas! Adoro ver cores vivas dançando ao vento.", 12, "eli_fn_enfeite", null),
                    O("Está desenhando as pessoas aproveitando a festa?", "Sim, fiz alguns esboços rápidos durante " + string.Join(" e ", c.ActiveFestival.Activities) + ".", 10, "eli_fn_esboco", null),
                    O("A praça ficou uma verdadeira obra de arte hoje.", "Obrigada! Quando a vila inteira participa, a beleza se multiplica.", 8, "eli_fn_obra", null)));
            }
            else if (c.EveFestival != null)
            {
                list.Add(N("eli_fest_eve_" + c.EveFestival.Key + "_A" + c.Year, DialogueCategory.FestivalTemporal, DialogueInfoValidity.Temporaria, "Véspera: " + c.EveFestival.Name,
                    string.Format("Amanhã às {0:00}h começa o(a) {1} na {2}. Passei a tarde finalizando as pinturas e os últimos detalhes coloridos das barracas.", (int)c.EveFestival.StartHour, c.EveFestival.Name, c.EveFestival.Location),
                    O("Que paleta de cores você escolheu para esta festa?", "Tons naturais que conversam com a estação e destacam a música e a alegria da vila.", 10, "eli_fe_paleta", null),
                    O("O Tiago do ateliê também ajudou na decoração?", "Ajudou muito! As peças de argila dele combinam perfeitamente com meus desenhos.", 10, "eli_fe_tiago", "argila"),
                    O("Mal posso esperar para ver tudo pronto amanhã.", "Vai ficar encantador. Nos encontramos na praça!", 6, "eli_fe_pronto", null)));
            }
            else if (c.SoonFestival != null)
            {
                list.Add(N("eli_fest_soon_" + c.SoonFestival.Key + "_A" + c.Year, DialogueCategory.FestivalTemporal, DialogueInfoValidity.Temporaria, "Esboços: " + c.SoonFestival.Name,
                    string.Format("Faltam {0} dias para o(a) {1} (Dia {2}) e meu caderno já está cheio de estudos para os painéis da praça.", c.SoonFestivalDaysLeft, c.SoonFestival.Name, c.SoonFestivalStartDay),
                    O("O que te inspira visualmente nesse festival?", c.SoonFestival.Description + " É um prato cheio para qualquer artista.", 10, "eli_fs_insp", null),
                    O("Se eu encontrar pigmentos naturais, posso trazer antes da festa?", "Seria maravilhoso! Açaí, carvão fino ou flores raras sempre rendem traços lindos.", 12, "eli_fs_pigm", "acai"),
                    O("Vou reservar o Dia " + c.SoonFestivalStartDay + " para prestigiar seu trabalho.", "Vou adorar ver você por lá apreciando tudo de perto.", 6, "eli_fs_prest", null)));
            }
            else if (c.RecentPastFestival != null)
            {
                list.Add(N("eli_fest_past_" + c.RecentPastFestival.Key + "_A" + c.Year, DialogueCategory.FestivalTemporal, DialogueInfoValidity.Temporaria, "Memórias de " + c.RecentPastFestival.Name,
                    string.Format("O(a) {0} do Dia {1} me rendeu tantos rascunhos bonitos que vou levar semanas passando tudo a limpo no estúdio.", c.RecentPastFestival.Name, c.RecentPastFestivalStartDay),
                    O("As cores da praça naquele dia ficaram inesquecíveis.", "Ficaram mesmo — até o entardecer combinou com as lanternas.", 10, "eli_fp_cores", null),
                    O("Algum desenho novo de tatuagem nasceu dessa festa?", "Sim! Um motivo de folhas e movimento inspirado nas danças da praça.", 12, "eli_fp_tat", null),
                    O("Bom trabalho no estúdio, Elisa!", "Obrigada! Passe lá quando quiser ver os novos estudos.", 6, "eli_fp_bom", null)));
            }

            if (c.HasP32)
            {
                list.Add(N("eli_ach_p32", DialogueCategory.EventosMundo, DialogueInfoValidity.RelacionadaAoJogador, "Luz sobre o P-32",
                    "A luz que envolveu o avião P-32 naquela restauração tinha um tom esmeralda e dourado que jamais consegui reproduzir com tinta. Foi o momento mais bonito que presenciei aqui.",
                    O("Você conseguiu desenhar aquela cena no seu caderno?", "Fiz um estudo de memória logo depois. Quero eternizar a história de quem restaurou o equilíbrio do vale.", 14, "eli_p32_desenho", null),
                    O("Essa jornada me ensinou a enxergar a beleza da floresta.", "E a floresta devolveu essa beleza em forma de milagre para você.", 12, "eli_p32_beleza", null),
                    O("Obrigado pela sua amizade serena durante todo esse tempo.", "Sempre estarei aqui no estúdio quando quiser respirar e conversar.", 10, "eli_p32_obg", null), true));
            }
            else if (c.HasBoat)
            {
                list.Add(N("eli_ach_boat", DialogueCategory.EventosMundo, DialogueInfoValidity.RelacionadaAoJogador, "Horizonte da Ilha",
                    "Soube que o barco da praia voltou ao mar! Se você encontrar plantas costeiras ou padrões esculpidos na Ilha Ancestral, adoraria ouvir sua descrição.",
                    O("Vou observar as cores e flores de lá para te descrever.", "Obrigada! Cada detalhe novo amplia o horizonte da minha arte.", 12, "eli_boat_desc", null),
                    O("Se achar pigmentos ou flores raras na ilha, trago para você.", "Você tem um olhar muito generoso. Vou guardar com todo cuidado.", 12, "eli_boat_trago", "flor_lua_noturna"),
                    O("O mar ao redor da ilha tem um azul diferente do rio.", "Só de ouvir você dizer isso já imagino a mistura de tons no papel.", 10, "eli_boat_azul", null), true));
            }
            else if (c.HasTemple)
            {
                list.Add(N("eli_ach_temple", DialogueCategory.EventosMundo, DialogueInfoValidity.RelacionadaAoJogador, "Entalhes do Templo",
                    "Me contaram que você chegou ao Templo antigo além da floresta oeste. Os relevos gravados na pedra de lá devem carregar séculos de história artística...",
                    O("Os dez altares têm símbolos ligados à terra, água e estações.", "Que harmonia... arte antiga sempre falava da relação entre as pessoas e a natureza.", 14, "eli_temp_simb", null),
                    O("Eu nunca copiaria aqueles símbolos sem entender o significado.", "Esse é exatamente o respeito que defendo no meu ofício. Fico feliz que pense assim.", 12, "eli_temp_resp", null),
                    O("Quando desvendar tudo lá, te conto a história completa.", "Vou ouvir com toda a atenção no meu estúdio.", 10, "eli_temp_hist", null), true));
            }

            if (c.Day == 1 && c.TotalDays > 28)
            {
                list.Add(N("eli_season_" + c.Year + "_" + c.Season, DialogueCategory.ClimaEEstacao, DialogueInfoValidity.Sazonal, "Paleta de " + c.Season,
                    string.Format("A entrada do(a) {0} mudou completamente o tom das sombras na vila. Troquei os pigmentos da minha bancada para acompanhar a nova luz.", c.Season),
                    O("Quais cores representam o(a) " + c.Season + " para você?", "Cada estação tem sua própria assinatura nas folhas e nas flores — basta caminhar devagar para perceber.", 12, "eli_est_cores", null),
                    O("Está preparando desenhos novos para esta temporada?", "Sim, inspirados nas plantas que só desabrocham nesse período do ano.", 10, "eli_est_des", "flor_lua_noturna"),
                    O("Gosto do jeito como você enxerga a mudança do tempo.", "Obrigada. A natureza é a melhor professora de composição que existe.", 8, "eli_est_jeito", null)));
            }
            else if (c.TotalDays >= 4 && c.TotalDays <= 10)
            {
                list.Add(N("eli_week1", DialogueCategory.Cronologia, DialogueInfoValidity.Temporaria, "Primeiros Rascunhos",
                    "Esta primeira semana passou rápido, não foi? Notei que seu passo pela vila já está bem mais sereno do que no dia em que chegou.",
                    O("As conversas com os moradores têm me ajudado muito.", "Vila Yacanto tem um ritmo próprio. Quando a gente respeita esse ritmo, tudo flui.", 10, "eli_w1_ritmo", null),
                    O("Você anda desenhando algo novo essa semana?", "Estava estudando as nervuras das folhas de mandioca e os desenhos das asas das borboletas.", 10, "eli_w1_folhas", null),
                    O("Quando puder, quero conhecer seus estilos de tatuagem.", "Será um prazer te mostrar meu portfólio e explicar a origem de cada traço.", 10, "eli_w1_tat", null)));
            }
            else if (c.TotalDays >= 21)
            {
                list.Add(N("eli_month1", DialogueCategory.Cronologia, DialogueInfoValidity.RelacionadaAoJogador, "Retrato do Vale",
                    "Você já faz parte da paisagem viva de Vila Yacanto. Outro dia me peguei desenhando a praça e percebi que incluí você conversando perto das árvores sem nem pensar.",
                    O("Fico honrado de aparecer nos seus desenhos, Elisa.", "Você trouxe uma energia de renovação que mudou o olhar de toda a vila.", 12, "eli_m1_honra", null),
                    O("Adoraria ver esse caderno um dia.", "Quando quiser, sente-se no estúdio comigo e folheamos juntos.", 12, "eli_m1_ver", null),
                    O("Obrigado por tornar este lugar ainda mais acolhedor.", "A arte só ganha sentido quando é compartilhada com quem a sente.", 10, "eli_m1_obg", null)));
            }

            if (!string.IsNullOrEmpty(c.Memory.LastGiftItemName) && c.Memory.LastGiftClassification == (int)GiftClassification.Ama)
            {
                list.Add(N("eli_mem_gift_" + c.Memory.LastGiftItemName, DialogueCategory.MemoriaAnterior, DialogueInfoValidity.RelacionadaAoJogador, "Inspiração Guardada",
                    string.Format("Aquele(a) {0} que você me trouxe ainda está na minha mesa de referência! Tirei três estudos de traço só observando aquela textura.", c.Memory.LastGiftItemName),
                    O("Fico feliz que tenha inspirado sua arte!", "Inspirou profundamente. Poucas pessoas percebem a delicadeza desses materiais.", 12, "eli_mg_insp", null),
                    O("Que outros elementos naturais você busca para o estúdio?", "Flores-da-Lua Noturnas, carvão vegetal fino, argila limpa e açaí — são tesouros para pigmentação.", 10, "eli_mg_pista", "flor_lua_noturna"),
                    O("Sempre que encontrar algo raro na mata, lembro de você.", "Seu cuidado significa muito para mim.", 8, "eli_mg_lembro", null)));
            }

            // Interações Exclusivas da Elisa
            list.Add(N("eli_int_tattoo_portfolio", DialogueCategory.Interesses, DialogueInfoValidity.Permanente, "Estilos de Tatuagem",
                "Separei meus estudos de tatuagem botânica e geométrica na bancada. Se quiser, posso te apresentar os estilos disponíveis e explicar como preparo os pigmentos naturais.",
                O("Quero conhecer seus estilos e desbloquear um desenho cosmético!", "Perfeito! Apresentei meus traços inspirados em folhas do vale e ondas do rio — quando quiser aplicar no estúdio, já está liberado para você!", 14, "eli_tat_estilo", "flor_lua_noturna", "eli_portfolio_tatuagem"),
                O("Você precisa de pigmentos naturais para novas tintas?", "Se encontrar carvão vegetal, argila ou açaí fresco, traz para mim — esses materiais elevam a qualidade de cada estudo!", 12, "eli_tat_pigm", "carvao_vegetal", "eli_pedido_pigmentos"),
                O("Admiro o respeito cultural que você coloca em cada traço.", "Arte nunca deve apagar a história de quem a criou. Fico muito feliz que você enxergue isso.", 12, "eli_tat_respeito", null), false, "eli_portfolio_tatuagem"));

            if (c.Hearts >= 2)
            {
                list.Add(N("eli_story_mentor", DialogueCategory.HistoriaPessoal, DialogueInfoValidity.Desbloqueavel, "Aprendizado com Artistas",
                    "Quero dividir uma memória minha: antes de abrir o estúdio aqui, passei dois anos apenas ouvindo e desenhando ao lado de mestres artesãos da floresta. Aprendi que a mão só acerta o traço quando o coração escuta primeiro.",
                    O("Isso explica por que seus desenhos têm tanta calma.", "A pressa deixa o traço rígido. A escuta deixa a linha viva.", 14, "eli_hist_calma", null, "eli_historia_mestres"),
                    O("Você ainda troca cartas ou estudos com esses artistas?", "Sempre que o Zé Viajante passa pela rota, mando cadernos de rascunho e recebo novas referências.", 12, "eli_hist_ze", null),
                    O("Obrigado por confiar sua trajetória a mim.", "É raro encontrar alguém que ouve sem julgar. Gosto muito das nossas conversas.", 12, "eli_hist_obg", null), true, "eli_historia_mestres", 2));
            }

            if (c.Hearts >= 4)
            {
                list.Add(N("eli_confid_night_flower", DialogueCategory.HistoriaPessoal, DialogueInfoValidity.Desbloqueavel, "O Traço da Lua",
                    "Vou te contar um segredo do meu estúdio: estou criando meu desenho mais pessoal — um mural inspirado na Flor-da-Lua Noturna que só desabrocha sob o silêncio da floresta. Quero que você seja a primeira pessoa a vê-lo pronto.",
                    O("Vai ser uma honra ver essa obra antes de todos, Elisa.", "Então guardo esse convite só para nós dois quando a última linha secar.", 16, "eli_conf_honra", "flor_lua_noturna", "eli_confidencia_mural"),
                    O("A Flor-da-Lua tem mesmo um brilho que parece vivo.", "E você soube enxergar esse brilho sem destruí-lo. Por isso confio tanto em você.", 14, "eli_conf_brilho", null),
                    O("Posso te ajudar buscando pigmentos finos para finalizar.", "Sua presença no estúdio já traz a tranquilidade que eu precisava.", 12, "eli_conf_ajuda", "argila"), true, "eli_confidencia_mural", 4));
            }
        }

        // =====================================================================
        // 6. WAGNER — O BIÓLOGO (Pesquisador, didático, fauna, flora, ciência)
        // =====================================================================
        private static void BuildWagner(DialogueBuildContext c, List<SocialConversationNode> list)
        {
            if (c.TotalDays == 1)
            {
                list.Add(N("wag_day1", DialogueCategory.Cronologia, DialogueInfoValidity.Temporaria, "Boas-Vindas Científicas",
                    "Ah! Você é o sobrevivente do avião P-32! Que alívio vê-lo bem! Sou Wagner, biólogo pesquisador aqui do vale — quando se recuperar, adoraria conversar sobre a fauna e a flora únicas desta região.",
                    O("Prazer, Wagner! O que há de tão especial neste ecossistema?", "A combinação de solo fértil, rios piscosos e microclimas florestais cria espécies que não existem em nenhum outro lugar!", 12, "wag_d1_eco", null),
                    O("Posso ajudar trazendo amostras enquanto exploro?", "Seria uma contribuição científica extraordinária! Plantas noturnas e peixes raros são prioridade no meu inventário!", 12, "wag_d1_amostras", "flor_lua_noturna"),
                    O("Vou observar com cuidado a natureza ao redor da fazenda.", "Excelente atitude! Observar sem degradar é a primeira regra de todo bom naturalista.", 10, "wag_d1_obs", null)));
            }
            else if (c.TotalDays <= 3)
            {
                list.Add(N("wag_day2_3", DialogueCategory.Cronologia, DialogueInfoValidity.Temporaria, "Primeiras Observações",
                    "Olá! Como estão sendo seus primeiros dias observando a biodiversidade de Vila Yacanto? Já notou como a fauna muda completamente quando o sol se põe?",
                    O("Sim, à noite aparecem criaturas mais agressivas na mata.", "Exatamente! Na fazenda e na vila a iluminação inibe essas espécies, mas na floresta densa a luz apenas melhora sua visibilidade.", 12, "wag_d2_noite", null, "wag_nota_noturna"),
                    O("Quais plantas daqui você está catalogando agora?", "Estou focado nas ervas aromáticas e nas flores bioluminescentes que só abrem à noite!", 12, "wag_d2_plantas", "flor_lua_noturna"),
                    O("Estou começando a cultivar minhas primeiras sementes.", "Ótimo! O solo perto da sua clareira tem índices minerais fascinantes.", 8, "wag_d2_solo", null)));
            }

            if (c.ActiveFestival != null)
            {
                list.Add(N("wag_fest_now_" + c.ActiveFestival.Key + "_A" + c.Year, DialogueCategory.FestivalTemporal, DialogueInfoValidity.Temporaria, c.ActiveFestival.Name,
                    c.Festivals.GetNpcFestivalDialogue(c.Npc, c.ActiveFestival, false),
                    O("Até o biólogo fechou o caderno de campo hoje?", "Haha, fechei quase todo! Mas confesso que estou observando o comportamento social da vila durante " + string.Join(" e ", c.ActiveFestival.Activities) + "!", 12, "wag_fn_social", null),
                    O("Você estudou alguma planta ou comida típica dessa festa?", "Sim! A riqueza botânica da culinária tradicional brasileira merece um livro inteiro!", 10, "wag_fn_bot", null),
                    O("Aproveite o descanso, Wagner! Amanhã voltamos às pesquisas.", "Combinado! Ciência também precisa de celebração!", 8, "wag_fn_desc", null)));
            }
            else if (c.EveFestival != null)
            {
                list.Add(N("wag_fest_eve_" + c.EveFestival.Key + "_A" + c.Year, DialogueCategory.FestivalTemporal, DialogueInfoValidity.Temporaria, "Véspera: " + c.EveFestival.Name,
                    string.Format("Amanhã às {0:00}h teremos o(a) {1} na {2}. Já organizei minhas amostras hoje para poder participar sem deixar nenhum frasco fora do lugar.", (int)c.EveFestival.StartHour, c.EveFestival.Name, c.EveFestival.Location),
                    O("Os festivais da vila seguem o ciclo das estações, não é?", "Precisamente! Cada celebração dialoga com colheitas, chuvas e ciclos naturais do ano.", 10, "wag_fe_ciclo", null),
                    O("Você vai participar de alguma atividade na praça?", "Com certeza — " + string.Join(", ", c.EveFestival.Activities) + " prometem ser muito interessantes!", 10, "wag_fe_ativ", null),
                    O("Nos vemos amanhã na praça, Wagner!", "Até amanhã! Será um ótimo intervalo nas coletas de campo.", 6, "wag_fe_ate", null)));
            }
            else if (c.SoonFestival != null)
            {
                list.Add(N("wag_fest_soon_" + c.SoonFestival.Key + "_A" + c.Year, DialogueCategory.FestivalTemporal, DialogueInfoValidity.Temporaria, "Agenda: " + c.SoonFestival.Name,
                    string.Format("Anotei no meu cronograma: em {0} dias acontece o(a) {1} (Dia {2}). É curioso como a vila inteira entra em sincronia nessa semana.", c.SoonFestivalDaysLeft, c.SoonFestival.Name, c.SoonFestivalStartDay),
                    O("Qual é o foco desse evento aqui no vale?", c.SoonFestival.Description + " Uma demonstração admirável de cultura local.", 10, "wag_fs_foco", null),
                    O("Isso altera sua rotina de expedições científicas?", "Antecipo minhas medições na mata para poder comparecer à praça tranquilo.", 8, "wag_fs_rotina", null),
                    O("Vou encerrar minhas coletas antes do Dia " + c.SoonFestivalStartDay + ".", "Excelente planejamento! Nos vemos na celebração.", 6, "wag_fs_plan", null)));
            }
            else if (c.RecentPastFestival != null)
            {
                list.Add(N("wag_fest_past_" + c.RecentPastFestival.Key + "_A" + c.Year, DialogueCategory.FestivalTemporal, DialogueInfoValidity.Temporaria, "Pós-" + c.RecentPastFestival.Name,
                    string.Format("O(a) {0} do Dia {1} foi revigorante! Voltei hoje cedo para os meus cadernos de biologia com a mente descansada e cheia de novas hipóteses.", c.RecentPastFestival.Name, c.RecentPastFestivalStartDay),
                    O("Foi ótimo ver você relaxando fora do laboratório.", "Confesso que eu precisava! Agora estou pronto para novas coletas de campo.", 10, "wag_fp_relax", null),
                    O("Já tem alguma pesquisa nova planejada para esta semana?", "Sim! Quero comparar os peixes coletados em dias de sol com os de dias chuvosos.", 12, "wag_fp_pesq", "peixe_arowana"),
                    O("Se encontrar espécies raras, trago para sua enciclopédia.", "Agradeço imensamente! Cada registro faz diferença.", 8, "wag_fp_reg", null)));
            }

            if (c.HasP32)
            {
                list.Add(N("wag_ach_p32", DialogueCategory.EventosMundo, DialogueInfoValidity.RelacionadaAoJogador, "Fenômeno do P-32",
                    "Fascinante!! As leituras atmosféricas na hora em que o avião P-32 foi restaurado desafiam qualquer manual de física que já li! Você presenciou uma simbiose real entre o vale e sua jornada.",
                    O("Acho que a natureza de Vila Yacanto guarda segredos além dos livros.", "Concordo plenamente! Um verdadeiro cientista reconhece quando está diante de algo maior.", 14, "wag_p32_alem", null),
                    O("Vou continuar te ajudando a catalogar a fauna e a flora daqui.", "Maravilhoso! Nossa enciclopédia natural será a mais completa da história!", 12, "wag_p32_cat", null),
                    O("Obrigado por cada explicação científica no caminho, Wagner.", "O prazer foi todo meu! Você tem mente de grande pesquisador.", 10, "wag_p32_obg", null), true));
            }
            else if (c.HasBoat)
            {
                list.Add(N("wag_ach_boat", DialogueCategory.EventosMundo, DialogueInfoValidity.RelacionadaAoJogador, "Ecossistema Insular",
                    "Extraordinário!! O barco da praia está operacional! A Ilha Ancestral é um ecossistema isolado — isso significa evolução própria, espécies endêmicas e tesouros biológicos intactos!",
                    O("Quer que eu colete registros das espécies da Ilha Ancestral?", "POR FAVOR!! Anote tudo que vir — flora, conchas e peixes marinhos são ouro científico!", 14, "wag_boat_reg", "concha"),
                    O("Há algum cuidado ambiental ao explorar uma ilha isolada?", "Não deixe resíduos e evite remover exemplares em excesso. Preservação em primeiro lugar!", 12, "wag_boat_pres", null),
                    O("Vou trazer novidades científicas da minha próxima travessia!", "Estarei esperando com a lupa e o caderno abertos!", 10, "wag_boat_nov", null), true));
            }
            else if (c.HasTemple)
            {
                list.Add(N("wag_ach_temple", DialogueCategory.EventosMundo, DialogueInfoValidity.RelacionadaAoJogador, "Microclima do Templo",
                    "Incrível!! Você alcançou o Templo antigo na floresta oeste! Percebi há meses que a vegetação naquela direção cresce com densidade anômala — agora entendo o porquê!",
                    O("Há plantas e essências naquela mata que não vi em outro lugar.", "Se conseguir uma amostra de Flor-da-Lua ou Essência Espiritual de lá, revolucionaremos meus estudos!", 14, "wag_temp_amostra", "essencia_espiritual"),
                    O("Os dez altares parecem ligar todas as estações do ecossistema.", "Uma arquitetura construída em torno dos ciclos ecológicos anuais! Brilhante!", 12, "wag_temp_ciclos", null),
                    O("Vou registrar tudo com cuidado para discutirmos depois.", "Perfeito! Sua colaboração em campo é inestimável.", 10, "wag_temp_reg", null), true));
            }

            if (c.Day == 1 && c.TotalDays > 28)
            {
                list.Add(N("wag_season_" + c.Year + "_" + c.Season, DialogueCategory.ClimaEEstacao, DialogueInfoValidity.Sazonal, "Ciclo de " + c.Season,
                    string.Format("Início do(a) {0}! Este é o momento mais rico para estudos de campo: migração de peixes, floração sazonal e alteração na umidade do solo!", c.Season),
                    O("Quais espécies devo observar primeiro no(a) " + c.Season + "?", "Acompanhe as culturas sazonais e os peixes que só surgem nesta janela climática — anote tudo no seu diário!", 12, "wag_est_esp", "peixe_arowana"),
                    O("Como o solo reage à mudança de estação aqui no vale?", "A microbiota se renova muito rápido; por isso as sementes certas da estação germinam com tanto vigor.", 10, "wag_est_solo", null),
                    O("Vou sair a campo para registrar as novidades da temporada.", "Ótima coleta! Qualquer espécie incomum, traga para identificarmos!", 8, "wag_est_campo", null)));
            }
            else if (c.TotalDays >= 4 && c.TotalDays <= 10)
            {
                list.Add(N("wag_week1", DialogueCategory.Cronologia, DialogueInfoValidity.Temporaria, "Inventário Inicial",
                    "Em menos de uma semana você já percorreu mais biomas do que muitos visitantes em meses! Está montando um bom registro das plantas e peixes do vale?",
                    O("Sim, estou descobrindo recursos novos a cada saída.", "Excelente! Se quiser identificar alguma espécie rara, basta trazer aqui para minha bancada.", 12, "wag_w1_ident", null),
                    O("Qual espécie você considera mais difícil de encontrar aqui?", "A Flor-da-Lua Noturna e peixes que exigem combinação de chuva e horário noturno!", 12, "wag_w1_dificil", "flor_lua_noturna"),
                    O("Ainda estou focando em estabilizar minha rotina diária.", "Muito sensato. Um método organizado garante resultados duradouros.", 8, "wag_w1_rotina", null)));
            }
            else if (c.TotalDays >= 21)
            {
                list.Add(N("wag_month1", DialogueCategory.Cronologia, DialogueInfoValidity.RelacionadaAoJogador, "Colega de Pesquisa",
                    "Olhando nossas anotações acumuladas desde que você chegou, percebo que não te vejo mais apenas como um visitante — você se tornou meu melhor parceiro de pesquisa de campo!",
                    O("Adoro aprender ciência na prática com você, Wagner.", "E eu aprendo muito com sua coragem de explorar áreas onde eu nem cheguei!", 12, "wag_m1_pratica", null),
                    O("Nossa enciclopédia do vale já cresceu bastante, né?", "Cresceu demais! Ainda vamos descobrir espécies que ninguém catalogou!", 12, "wag_m1_enc", "peixe_arowana"),
                    O("Seguimos preservando e estudando Vila Yacanto.", "Ciência e preservação caminhando lado a lado — nada melhor!", 10, "wag_m1_pres", null)));
            }

            if (!string.IsNullOrEmpty(c.Memory.LastGiftItemName) && c.Memory.LastGiftClassification == (int)GiftClassification.Ama)
            {
                list.Add(N("wag_mem_gift_" + c.Memory.LastGiftItemName, DialogueCategory.MemoriaAnterior, DialogueInfoValidity.RelacionadaAoJogador, "Amostra Catalogada",
                    string.Format("Ainda estou analisando aquele exemplar de {0} que você me entregou! Os padrões celulares sob a lupa são absolutamente fascinantes!", c.Memory.LastGiftItemName),
                    O("Que descoberta você fez com essa amostra?", "Confirmou que a biodiversidade do vale tem propriedades regenerativas únicas!", 12, "wag_mg_desc", null),
                    O("Que outro exemplar seria valioso para sua pesquisa?", "Flores-da-Lua Noturnas, Aruanãs raros e Madeira Ancestral são peças-chave nos meus estudos!", 10, "wag_mg_pista", "peixe_arowana"),
                    O("Assim que coletar novos exemplares raros, trago para você.", "Muito obrigado! A ciência do vale agradece!", 8, "wag_mg_trago", null)));
            }

            // Interações Exclusivas do Wagner
            list.Add(N("wag_int_field_research", DialogueCategory.Profissao, DialogueInfoValidity.Permanente, "Pesquisa de Campo",
                "Estou montando um levantamento comparativo da fauna noturna e da flora aquática de Vila Yacanto. Quer participar dessa pesquisa de campo comigo?",
                O("Topo! Que registros de animais e plantas você precisa?", "Observe flores bioluminescentes à noite e peixes de chuva — cada amostra que você trouxer entra diretamente nas minhas notas de campo!", 14, "wag_pesq_topo", "flor_lua_noturna", "wag_pesquisa_campo"),
                O("Pode me ajudar a identificar as espécies mais raras do rio?", "Aruanã, Surubim-da-Cheia e Mandi-da-Lua respondem à temperatura e luminosidade — observe clima e hora antes de lançar a isca!", 12, "wag_pesq_ident", "peixe_arowana", "wag_identificacao_especies"),
                O("Prefiro só observar sem interferir muito no ambiente.", "Admirável postura conservacionista! A observação silenciosa já produz ótimos dados.", 10, "wag_pesq_obs", null), false, "wag_pesquisa_campo"));

            if (c.Hearts >= 2)
            {
                list.Add(N("wag_story_thesis", DialogueCategory.HistoriaPessoal, DialogueInfoValidity.Desbloqueavel, "Por que Fiquei no Vale",
                    "Vou te contar uma história pessoal: cheguei a Vila Yacanto para fazer um relatório universitário de três meses. Quando vi uma Flor-da-Lua abrir sob o orvalho na minha segunda semana, rasguei a passagem de volta.",
                    O("A beleza científica daqui realmente prende a gente.", "Não foi só a ciência — foi perceber que aqui as pessoas vivem em harmonia com a floresta.", 14, "wag_hist_beleza", null, "wag_historia_tese"),
                    O("Você ainda publica suas descobertas fora daqui?", "Envio apenas o que não coloca o vale em risco. Alguns lugares precisam ser protegidos do turismo predatório.", 12, "wag_hist_prot", null),
                    O("Que bom que você ficou, Wagner!", "Ficar aqui foi a decisão mais acertada da minha vida — e conhecer você provou isso.", 12, "wag_hist_bom", null), true, "wag_historia_tese", 2));
            }

            if (c.Hearts >= 4)
            {
                list.Add(N("wag_confid_energy", DialogueCategory.HistoriaPessoal, DialogueInfoValidity.Desbloqueavel, "Hipótese Confidencial",
                    "Confidência de pesquisador para amigo de confiança: minhas medições mostram que o solo fértil da sua fazenda e as luzes noturnas da floresta compartilham a mesma assinatura biológica. O vale inteiro está conectado como um organismo vivo.",
                    O("Isso explica por que tudo aqui reage ao cuidado do jogador!", "Exatamente! Quando você planta, respeita os ciclos e protege a mata, o próprio vale responde!", 16, "wag_conf_vivo", null, "wag_confidencia_organismo"),
                    O("Parece que ciência e as lendas da Caipora falam da mesma coisa.", "Brilhante síntese! O que os antigos chamavam de magia da mata, eu vejo como equilíbrio perfeito.", 14, "wag_conf_sintese", null),
                    O("Vou guardar essa descoberta entre nós dois.", "Obrigado pela discrição. Só confio essas anotações a quem ama este lugar.", 12, "wag_conf_discr", null), true, "wag_confidencia_organismo", 4));
            }
        }

        // =====================================================================
        // 7. DANILO — O LUTADOR (Disciplinado, treino, combate, equipamentos)
        // =====================================================================
        private static void BuildDanilo(DialogueBuildContext c, List<SocialConversationNode> list)
        {
            if (c.TotalDays == 1)
            {
                list.Add(N("dan_day1", DialogueCategory.Cronologia, DialogueInfoValidity.Temporaria, "Avaliação de Postura",
                    "Então você sobreviveu à queda do avião P-32... boa resistência física! Sou Danilo. Quando recuperar o fôlego, apareça para treinar — a floresta à noite não perdoa quem baixa a guarda.",
                    O("Quero aprender a me defender antes de encarar a mata à noite.", "Decisão inteligente! Postura firme, esquiva no tempo certo e arma bem conservada salvam vidas.", 12, "dan_d1_defesa", null, "dan_intro_treino"),
                    O("Que armas você recomenda para um iniciante?", "Comece com um bom facão para corte rápido e evolua para lança quando quiser manter distância.", 12, "dan_d1_armas", null),
                    O("Por enquanto só quero descansar e me recuperar da queda.", "Descanso também faz parte do preparo. Quando estiver pronto, sabe onde me achar.", 8, "dan_d1_desc", null)));
            }
            else if (c.TotalDays <= 3)
            {
                list.Add(N("dan_day2_3", DialogueCategory.Cronologia, DialogueInfoValidity.Temporaria, "Ritmo de Preparo",
                    "E aí, já está sentindo o corpo mais firme depois dos primeiros dias de trabalho pesado? Cortar lenha e limpar terreno já conta como aquecimento!",
                    O("Meu equipamento ainda é simples, mas estou dando conta.", "Acompanhe sempre a durabilidade do facão e da lança — arma gasta falha na pior hora.", 12, "dan_d2_equip", null),
                    O("O que você come para manter a força nos treinos?", "Proteína de qualidade! Assado Amazônico e peixe bem preparado dão vigor de verdade.", 12, "dan_d2_dieta", "assado_amazonico"),
                    O("Logo vou te chamar para uma sessão de treino séria.", "Gosto dessa determinação! Estarei pronto!", 10, "dan_d2_treino", null)));
            }

            if (c.ActiveFestival != null)
            {
                list.Add(N("dan_fest_now_" + c.ActiveFestival.Key + "_A" + c.Year, DialogueCategory.FestivalTemporal, DialogueInfoValidity.Temporaria, c.ActiveFestival.Name,
                    c.Festivals.GetNpcFestivalDialogue(c.Npc, c.ActiveFestival, false),
                    O("Você treinou cedo antes de vir para a festa, né?", "Haha, me pegou! Fiz minha corrida matinal e vim direto aproveitar " + string.Join(" e ", c.ActiveFestival.Activities) + "!", 12, "dan_fn_corrida", null),
                    O("A comida da Lanita hoje está liberada fora da dieta?", "Dia de festa na vila é dia de repor energia sem culpa! Já garanti meu prato!", 10, "dan_fn_comida", null),
                    O("Bom descanso hoje, Danilo!", "Valeu, guerreiro! Aproveita a comemoração!", 8, "dan_fn_desc", null)));
            }
            else if (c.EveFestival != null)
            {
                list.Add(N("dan_fest_eve_" + c.EveFestival.Key + "_A" + c.Year, DialogueCategory.FestivalTemporal, DialogueInfoValidity.Temporaria, "Véspera: " + c.EveFestival.Name,
                    string.Format("Amanhã às {0:00}h começa o(a) {1} na {2}. Treinei dobrado hoje para amanhã curtir o evento com a mente limpa!", (int)c.EveFestival.StartHour, c.EveFestival.Name, c.EveFestival.Location),
                    O("Tem alguma competição ou gincana amanhã?", "Vai ter " + string.Join(", ", c.EveFestival.Activities) + " — adoro ver a vila inteira em movimento!", 10, "dan_fe_comp", null),
                    O("Você ajuda a carregar as estruturas pesadas da praça?", "Claro! Carregar banco e barraca com o Bastião é o melhor treino de força da semana!", 10, "dan_fe_forca", null),
                    O("Te vejo na praça amanhã!", "Fechado! Chega com energia alta!", 6, "dan_fe_vejo", null)));
            }
            else if (c.SoonFestival != null)
            {
                list.Add(N("dan_fest_soon_" + c.SoonFestival.Key + "_A" + c.Year, DialogueCategory.FestivalTemporal, DialogueInfoValidity.Temporaria, "Preparo: " + c.SoonFestival.Name,
                    string.Format("Faltam {0} dias para o(a) {1} (Dia {2})! Estou ajustando meu cronograma de treino para participar do começo ao fim.", c.SoonFestivalDaysLeft, c.SoonFestival.Name, c.SoonFestivalStartDay),
                    O("Como é o clima da vila nesse festival?", c.SoonFestival.Description + " Vale a pena dar uma pausa na batalha para celebrar.", 10, "dan_fs_clima", null),
                    O("Até nos dias de festa você mantém a disciplina?", "Disciplina é saber a hora de treinar forte e a hora de celebrar com quem luta ao seu lado.", 12, "dan_fs_disc", null),
                    O("Vou deixar tudo pronto antes do Dia " + c.SoonFestivalStartDay + ".", "Boa! Organização é meio caminho para a vitória!", 6, "dan_fs_org", null)));
            }
            else if (c.RecentPastFestival != null)
            {
                list.Add(N("dan_fest_past_" + c.RecentPastFestival.Key + "_A" + c.Year, DialogueCategory.FestivalTemporal, DialogueInfoValidity.Temporaria, "Volta ao Treino",
                    string.Format("O(a) {0} do Dia {1} foi excelente! Recarreguei as baterias com a galera e hoje cedo já voltei firme para o treino de esquiva e resistência.", c.RecentPastFestival.Name, c.RecentPastFestivalStartDay),
                    O("A Lanita contou que você repetiu o prato três vezes!", "Haha! Preciso manter a massa muscular em dia, ué — e a comida dela é imbatível!", 12, "dan_fp_lanita", null),
                    O("Vamos fazer uma sessão de combate hoje?", "Bora! Corpo descansado absorve técnica duas vezes mais rápido!", 10, "dan_fp_sessao", null),
                    O("Foco total de novo, Danilo!", "Sempre! Disciplina não tira férias!", 8, "dan_fp_foco", null)));
            }

            if (c.HasP32)
            {
                list.Add(N("dan_ach_p32", DialogueCategory.EventosMundo, DialogueInfoValidity.RelacionadaAoJogador, "Vitória Completa",
                    "Bato continência para você! Sobreviveu à queda, dominou as florestas, venceu os desafios e reconstruiu o P-32. Essa é a disciplina de um campeão de verdade!",
                    O("Seus treinos me deram segurança para encarar as noites na mata.", "Você que suou e não desistiu nos momentos difíceis. Tenho orgulho de ter treinado contigo!", 14, "dan_p32_orgulho", null),
                    O("Ainda podemos fazer um treino pesado sempre que quiser!", "Fechado! Nunca vamos deixar a guarda cair!", 12, "dan_p32_treino", null),
                    O("Obrigado pela força desde o primeiro dia, Danilo.", "Tamo junto, parceiro! Vila Yacanto tem sorte de ter você!", 10, "dan_p32_obg", null), true));
            }
            else if (c.HasBoat)
            {
                list.Add(N("dan_ach_boat", DialogueCategory.EventosMundo, DialogueInfoValidity.RelacionadaAoJogador, "Expedição Naval",
                    "Barco restaurado e rota aberta para a Ilha Ancestral! Leve armamento reforçado e comida nutritiva — território desconhecido exige reflexo afiado.",
                    O("Que técnica você recomenda para lugares desconhecidos?", "Mantenha espaço para recuar, leia o movimento do inimigo antes de golpear e nunca lute sem vigor.", 12, "dan_boat_tec", null),
                    O("Estou levando equipamentos de ferro e obsidiana.", "Aí sim! Material resistente faz diferença quando o combate aperta!", 12, "dan_boat_obs", "obsidiana"),
                    O("Vou voltar inteiro e mais forte da ilha.", "Não espero nada menos de você! Boa travessia!", 10, "dan_boat_voltar", null), true));
            }
            else if (c.HasTemple)
            {
                list.Add(N("dan_ach_temple", DialogueCategory.EventosMundo, DialogueInfoValidity.RelacionadaAoJogador, "Fronteira do Templo",
                    "Você atravessou a mata oeste e chegou ao Templo antigo! Aquela floresta tem as criaturas mais agressivas do vale — bom sinal de que seu treino está dando resultado!",
                    O("Suas técnicas de esquiva me salvaram lá dentro.", "Excelente! Quem controla a distância controla o combate!", 14, "dan_temp_esq", null),
                    O("Quero reforçar ainda mais meu equipamento antes de voltar lá.", "Procure ferro, obsidiana e passe na forja do Bastião — equipamento top aumenta muito sua margem de erro.", 12, "dan_temp_forja", "obsidiana"),
                    O("Vou continuar treinando até dominar toda a floresta oeste.", "Essa é a mentalidade! Disciplina vence qualquer obstáculo!", 10, "dan_temp_ment", null), true));
            }

            if (c.Day == 1 && c.TotalDays > 28)
            {
                list.Add(N("dan_season_" + c.Year + "_" + c.Season, DialogueCategory.ClimaEEstacao, DialogueInfoValidity.Sazonal, "Treino de " + c.Season,
                    string.Format("Nova estação: {0}! Hora de subir a intensidade do treino e revisar cada lâmina e escudo antes de sair para a floresta.", c.Season),
                    O("O que você muda no seu treino durante o(a) " + c.Season + "?", "Adapto o ritmo de corrida ao clima e reforço a resistência para aguentar expedições mais longas!", 12, "dan_est_ritmo", null),
                    O("Você consegue avaliar como está meu equipamento atual?", "Sempre mantenha facão e lança afiados e, assim que puder, evolua para materiais mais resistentes como ferro e obsidiana.", 12, "dan_est_aval", "obsidiana", "dan_avaliacao_equip"),
                    O("Vamos fazer desta a nossa estação mais forte!", "É assim que se fala! Foco e constância!", 8, "dan_est_forte", null)));
            }
            else if (c.TotalDays >= 4 && c.TotalDays <= 10)
            {
                list.Add(N("dan_week1", DialogueCategory.Cronologia, DialogueInfoValidity.Temporaria, "Primeira Semana de Treino",
                    "Uma semana inteira no vale e já noto diferença na sua postura! Menos hesitação e passo bem mais firme.",
                    O("Já enfrentei algumas criaturas à noite na borda da mata.", "Boa! Lembre-se: atacar sem ritmo gasta energia rápido; combine golpe preciso com esquiva!", 12, "dan_w1_combate", null),
                    O("Você treina sozinho todo dia aqui na vila?", "Todo santo dia ao nascer do sol! Se quiser se juntar a mim, vai evoluir rápido.", 10, "dan_w1_juntar", null),
                    O("Ainda quero melhorar muito meu preparo físico.", "Consistência diária vence talento preguiçoso. Continue assim!", 8, "dan_w1_consist", null)));
            }
            else if (c.TotalDays >= 21)
            {
                list.Add(N("dan_month1", DialogueCategory.Cronologia, DialogueInfoValidity.RelacionadaAoJogador, "Parceiro de Sparring",
                    "Olhando sua evolução desde o primeiro dia, posso dizer sem exagero: hoje você aguenta o ritmo de qualquer expedição em Vila Yacanto. Ganhou meu respeito total.",
                    O("Treinar com você me deixou muito mais confiante.", "Confiança vem de preparo real, não de sorte. Você fez por merecer!", 12, "dan_m1_conf", null),
                    O("Qual é o próximo nível de técnica que posso aprender?", "Esquiva Amazônica combinada com contra-ataque de lança — exige foco, mas é imbatível!", 12, "dan_m1_prox", null, "dan_tecnica_esquiva"),
                    O("Vamos seguir evoluindo juntos, Danilo!", "Sempre! O teto de hoje é o piso de amanhã!", 10, "dan_m1_evol", null)));
            }

            if (!string.IsNullOrEmpty(c.Memory.LastGiftItemName) && c.Memory.LastGiftClassification == (int)GiftClassification.Ama)
            {
                list.Add(N("dan_mem_gift_" + c.Memory.LastGiftItemName, DialogueCategory.MemoriaAnterior, DialogueInfoValidity.RelacionadaAoJogador, "Combustível de Treino",
                    string.Format("Aquele(a) {0} que você me deu deu um gás absurdo no meu treino! Presente de quem entende performance de verdade!", c.Memory.LastGiftItemName),
                    O("Sabia que ia te ajudar a render mais!", "Rendeu o dobro! Obrigado mesmo pela moral!", 12, "dan_mg_rend", null),
                    O("O que mais você curte receber para os treinos?", "Assado Amazônico bem reforçado ou minérios firmes como ferro e obsidiana para testar equipamentos!", 10, "dan_mg_pista", "assado_amazonico"),
                    O("Quando preparar mais ou minerar, passo aqui!", "Tamo junto! Vai ser muito bem aproveitado!", 8, "dan_mg_passo", null)));
            }

            // Interações Exclusivas do Danilo
            list.Add(N("dan_int_combat_drill", DialogueCategory.Profissao, DialogueInfoValidity.Permanente, "Desafio de Combate",
                "Estou montando um circuito de esquiva e postura para enfrentar criaturas rápidas da mata fechada. Topa testar seus reflexos e revisar seu equipamento agora?",
                O("Topo o desafio! Me ensina sua técnica de defesa e esquiva!", "Base firme, joelhos soltos e giro lateral assim que o inimigo telegrafar o bote — técnica de Esquiva Amazônica registrada no seu treino!", 14, "dan_des_esquiva", "obsidiana", "dan_desafio_combate"),
                O("Quero que você avalie a evolução do meu equipamento.", "Sempre busque atualizar sua lâmina na forja do Bastião e carregue Assado Amazônico para manter vigor máximo em batalhas longas!", 12, "dan_des_equip", "assado_amazonico", "dan_avaliacao_equip"),
                O("Hoje vou poupar energia para trabalhar na fazenda.", "Justo! Saber dosar o esforço físico evita lesões. Treinamos amanhã!", 8, "dan_des_poupar", null), false, "dan_desafio_combate"));

            if (c.Hearts >= 2)
            {
                list.Add(N("dan_story_why_yacanto", DialogueCategory.HistoriaPessoal, DialogueInfoValidity.Desbloqueavel, "Origem da Disciplina",
                    "Pouca gente sabe por que eu vim parar aqui: nas grandes arenas eu vencia lutas, mas vivia ansioso e sem paz. Vim para Vila Yacanto estudar técnicas tradicionais de defesa amazônica e encontrei equilíbrio.",
                    O("A disciplina aqui tem um propósito mais tranquilo, né?", "Totalmente! Lutar para proteger a vila e os amigos vale muito mais do que qualquer troféu.", 14, "dan_hist_prop", null, "dan_historia_arena"),
                    O("Você ainda sente falta das competições antigas?", "Às vezes da adrenalina, mas enfrentar uma noite fechada na floresta dá muito mais desafio real!", 12, "dan_hist_adren", null),
                    O("Admiro sua honestidade, Danilo.", "Entre parceiros de treino não existe máscara. Valeu por ouvir!", 12, "dan_hist_honest", null), true, "dan_historia_arena", 2));
            }

            if (c.Hearts >= 4)
            {
                list.Add(N("dan_confid_guardian", DialogueCategory.HistoriaPessoal, DialogueInfoValidity.Desbloqueavel, "Pacto de Proteção",
                    "Vou te falar algo sério que só divido com quem confio de costas viradas: eu patrulho a borda da floresta toda noite antes de dormir para garantir que nenhuma criatura ameace as casas da vila.",
                    O("Se precisar de reforço nessas rondas, pode contar comigo!", "Com você cobrindo o flanco, Vila Yacanto pode dormir em paz absoluta!", 16, "dan_conf_ronda", null, "dan_confidencia_guardiao"),
                    O("Você faz isso em silêncio sem pedir crédito a ninguém.", "Quem protege de verdade não precisa de aplauso — só quer ver a praça segura ao amanhecer.", 14, "dan_conf_silencio", null),
                    O("O Seu Bento e o Seu Antônio sabem que podem contar contigo.", "A gente se entende no olhar. Agora você também faz parte dessa linha de frente.", 12, "dan_conf_equipe", null), true, "dan_confidencia_guardiao", 4));
            }
        }

        // Helpers compactos para criar nós e opções com clareza
        internal static SocialConversationNode N(
            string id, DialogueCategory cat, DialogueInfoValidity validity, string topic, string line,
            SocialDialogueOption o1, SocialDialogueOption o2, SocialDialogueOption o3,
            bool isOneTimeStory = false, string exclusiveInteractionId = null, int minHearts = 0)
        {
            return new SocialConversationNode
            {
                DialogueId = id,
                Category = cat,
                Validity = validity,
                Topic = topic,
                NpcLine = line,
                IsOneTimeStory = isOneTimeStory,
                ExclusiveInteractionId = exclusiveInteractionId,
                MinHearts = minHearts,
                Options = new[] { o1, o2, o3 }
            };
        }

        internal static SocialDialogueOption O(
            string label, string reply, int delta, string prefTag, string hintId, string unlockedInteractionId = null)
        {
            return new SocialDialogueOption
            {
                Label = label,
                NpcReply = reply,
                FriendshipDelta = delta,
                PlayerPreferenceTag = prefTag,
                RevealHintItemId = hintId,
                UnlockedInteractionId = unlockedInteractionId
            };
        }
    }
}
