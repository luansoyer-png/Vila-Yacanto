using System;
using System.Collections.Generic;
using VilaYacanto.Festivals;
using VilaYacanto.NPCs;
using VilaYacanto.Story;
using VilaYacanto.Time;

namespace VilaYacanto.Social
{
    /// <summary>
    /// Bancos de diálogos, opções de resposta, histórias e interações 100% EXCLUSIVOS
    /// para todos os 10 NPCs secundários de Vila Yacanto + fallback individualizado para novos NPCs futuros.
    /// Nenhum morador secundário é cópia dos personagens principais ou de outro morador!
    /// </summary>
    public static class NPCSecondaryDialogueBank
    {
        private static SocialConversationNode N(
            string id, DialogueCategory cat, DialogueInfoValidity validity, string topic, string line,
            SocialDialogueOption o1, SocialDialogueOption o2, SocialDialogueOption o3,
            bool isOneTimeStory = false, string exclusiveInteractionId = null, int minHearts = 0)
        {
            return NPCCharacterDialogueBank.N(id, cat, validity, topic, line, o1, o2, o3, isOneTimeStory, exclusiveInteractionId, minHearts);
        }

        private static SocialDialogueOption O(
            string label, string reply, int delta, string prefTag, string hintId, string unlockedInteractionId = null)
        {
            return NPCCharacterDialogueBank.O(label, reply, delta, prefTag, hintId, unlockedInteractionId);
        }

        public static void BuildSecondaryCandidates(DialogueBuildContext c, List<SocialConversationNode> list)
        {
            if (c == null || c.Npc == null) return;
            switch (c.Npc.Id)
            {
                case "NPC_01_Ferreiro":     BuildBastiao(c, list);     return;
                case "NPC_02_Prefeito":     BuildDomRamiro(c, list);   return;
                case "NPC_03_Vendedora":    BuildHelena(c, list);      return;
                case "NPC_04_Pescador":     BuildVelhoMateus(c, list); return;
                case "NPC_05_Mineiro":      BuildGael(c, list);        return;
                case "NPC_06_Agricultora":  BuildClara(c, list);       return;
                case "NPC_07_Carpinteiro":  BuildSeuBento(c, list);    return;
                case "NPC_08_Cozinheira":   BuildDonaRosa(c, list);    return;
                case "NPC_09_Artesao":      BuildTiago(c, list);       return;
                case "NPC_10_Comerciante":  BuildZeViajante(c, list);  return;
                default:                    BuildDynamicNpc(c, list);  return;
            }
        }

        // Helper para adicionar blocos de festival individualizados por voz de cada secundário
        private static void AddTailoredFestival(
            DialogueBuildContext c, List<SocialConversationNode> list, string pfx,
            string duringOpt1, string duringRep1, string duringOpt2, string duringRep2, string duringOpt3, string duringRep3,
            string eveLineFmt, string eveOpt1, string eveRep1, string eveOpt2, string eveRep2, string eveOpt3, string eveRep3,
            string soonLineFmt, string soonOpt1, string soonOpt2, string soonRep2, string soonOpt3, string soonRep3,
            string pastLineFmt, string pastOpt1, string pastRep1, string pastOpt2, string pastRep2, string pastOpt3, string pastRep3)
        {
            if (c.ActiveFestival != null)
            {
                list.Add(N(pfx + "_fn_" + c.ActiveFestival.Key + "_A" + c.Year, DialogueCategory.FestivalTemporal, DialogueInfoValidity.Temporaria, c.ActiveFestival.Name,
                    c.Festivals.GetNpcFestivalDialogue(c.Npc, c.ActiveFestival, false),
                    O(duringOpt1, duringRep1, 10, pfx + "_fn1", null),
                    O(duringOpt2, duringRep2, 10, pfx + "_fn2", null),
                    O(duringOpt3, duringRep3, 8, pfx + "_fn3", null)));
            }
            else if (c.EveFestival != null)
            {
                list.Add(N(pfx + "_fe_" + c.EveFestival.Key + "_A" + c.Year, DialogueCategory.FestivalTemporal, DialogueInfoValidity.Temporaria, "Véspera: " + c.EveFestival.Name,
                    string.Format(eveLineFmt, c.EveFestival.Name, (int)c.EveFestival.StartHour, c.EveFestival.Location),
                    O(eveOpt1, eveRep1, 10, pfx + "_fe1", null),
                    O(eveOpt2, eveRep2, 10, pfx + "_fe2", null),
                    O(eveOpt3, eveRep3, 6, pfx + "_fe3", null)));
            }
            else if (c.SoonFestival != null)
            {
                list.Add(N(pfx + "_fs_" + c.SoonFestival.Key + "_A" + c.Year, DialogueCategory.FestivalTemporal, DialogueInfoValidity.Temporaria, "Preparo: " + c.SoonFestival.Name,
                    string.Format(soonLineFmt, c.SoonFestivalDaysLeft, c.SoonFestival.Name, c.SoonFestivalStartDay),
                    O(soonOpt1, c.SoonFestival.Description, 10, pfx + "_fs1", null),
                    O(soonOpt2, soonRep2, 8, pfx + "_fs2", null),
                    O(soonOpt3, soonRep3, 6, pfx + "_fs3", null)));
            }
            else if (c.RecentPastFestival != null)
            {
                list.Add(N(pfx + "_fp_" + c.RecentPastFestival.Key + "_A" + c.Year, DialogueCategory.FestivalTemporal, DialogueInfoValidity.Temporaria, "Pós-" + c.RecentPastFestival.Name,
                    string.Format(pastLineFmt, c.RecentPastFestival.Name, c.RecentPastFestivalStartDay),
                    O(pastOpt1, pastRep1, 10, pfx + "_fp1", null),
                    O(pastOpt2, pastRep2, 8, pfx + "_fp2", null),
                    O(pastOpt3, pastRep3, 6, pfx + "_fp3", null)));
            }
        }

        // =====================================================================
        // 1. BASTIÃO — FERREIRO (Forte, direto, orgulhoso da bigorna e do aço)
        // =====================================================================
        private static void BuildBastiao(DialogueBuildContext c, List<SocialConversationNode> list)
        {
            if (c.TotalDays == 1)
                list.Add(N("bas_d1", DialogueCategory.Cronologia, DialogueInfoValidity.Temporaria, "Bigorna de Yacanto",
                    "Então você escapou da queda daquele avião P-32! Tem ferro nas veias! Sou Bastião — quando precisar afiar machado ou reforçar ferramenta, minha forja fica acesa o dia todo.",
                    O("Vou precisar de ferramentas firmes para limpar o terreno.", "Traga cobre, ferro e carvão que eu forjo lâmina para aguentar décadas!", 12, "bas_d1_ferr", "minerio_ferro"),
                    O("Você consegue trabalhar com minérios raros da serra?", "Me traga ouro ou obsidiana da mina do Gael que eu te mostro o que é tempera de mestre!", 12, "bas_d1_raro", "obsidiana"),
                    O("Prazer, Bastião! Passo na sua forja em breve.", "As brasas ficam te esperando, parceiro!", 8, "bas_d1_praz", null)));
            else if (c.TotalDays <= 3)
                list.Add(N("bas_d2_3", DialogueCategory.Cronologia, DialogueInfoValidity.Temporaria, "Primeiros Golpes",
                    "Já sentiu o peso do machado e da enxada nesses primeiros dias? Ferramenta bem cuidada poupa metade do suor na fazenda.",
                    O("Como faço para melhorar minhas ferramentas mais rápido?", "Explore a mina na serra atrás de minério de cobre e ferro, depois traga aqui na bigorna!", 12, "bas_d2_melh", "minerio_ferro"),
                    O("O calor da forja não cansa o dia inteiro?", "Que nada! O barulho do martelo no aço é música para os meus ouvidos!", 10, "bas_d2_calor", null),
                    O("Vou minerar uns blocos e já volto aqui.", "Isso aí! Minério bom vira ferramenta eterna!", 8, "bas_d2_min", null)));

            AddTailoredFestival(c, list, "bas",
                "Você desligou a forja hoje para curtir a praça?", "Só em dia de festa de Vila Yacanto eu largo o martelo! Hoje é dia de celebrar!",
                "O Danilo pediu sua ajuda para montar as barracas?", "Carregamos as vigas pesadas juntos em dez minutos — aquecimento bom!",
                "Aproveite a folga, Bastião!", "Valeu! Amanhã o aço volta a cantar na bigorna!",
                "Amanhã às {1:00}h começa o(a) {0} na {2}! Já apaguei o fogo da forja mais cedo para não chegar cheio de fuligem.",
                "Você forjou algum enfeite ou suporte para a festa?", "Fiz os suportes de ferro das lanternas da praça — aguentam até vendaval!",
                "Vai descansar os braços amanhã?", "Descansar comendo um bom assado na praça!",
                "Nos vemos amanhã cedo, ferreiro!", "Combinado! Chega firme!",
                "Faltam {0} dias para o(a) {1} no Dia {2}. Quem precisar de ferramenta reforçada antes da festa, traga os minérios logo!",
                "O que acontece nessa comemoração?",
                "Você também participa das brincadeiras?", "Se tiver prova de força ou música boa, eu tô dentro!",
                "Vou deixar minhas encomendas em dia antes da festa.", "Cabeça no lugar! Te espero na forja!",
                "O(a) {0} do Dia {1} foi ótimo para descansar o braço! Hoje cedo já acendi o carvão de novo.",
                "Ficou legal ver você fora da oficina naquele dia.", "De vez em quando até o ferreiro precisa tomar ar fresco!",
                "Já tem muita encomenda acumulada hoje?", "O Gael trouxe minério novo e o Danilo quer revisar a lança — dia cheio!",
                "Bom trabalho na bigorna, Bastião!", "Valeu! Sempre que precisar de aço firme, chama!");

            if (c.HasP32)
                list.Add(N("bas_p32", DialogueCategory.EventosMundo, DialogueInfoValidity.RelacionadaAoJogador, "Metal do P-32",
                    "Ver a fuselagem do P-32 inteira de novo me deixou de queixo caído! Nem com dez forjas eu faria um acabamento daqueles!",
                    O("Suas ferramentas me ajudaram a coletar tudo até aqui.", "Então um pedaço da minha bigorna também voou nessa história! Orgulho puro!", 14, "bas_p32_ferr", null),
                    O("O metal daquele avião brilha como nunca.", "É obra de magia da mata junto com seu suor!", 10, "bas_p32_brilho", null),
                    O("Obrigado por cada melhoria na forja, Bastião.", "Quando quiser forjar algo lendário, minha bigorna é sua!", 10, "bas_p32_obg", null), true));
            else if (c.HasBoat)
                list.Add(N("bas_boat", DialogueCategory.EventosMundo, DialogueInfoValidity.RelacionadaAoJogador, "Âncora do Barco",
                    "Soube que o barco da praia voltou a navegar! Se a âncora ou as ferragens precisarem de reforço contra a maresia, é só trazer na minha oficina!",
                    O("A maresia enferruja rápido as ferramentas?", "Ferro comum sofre; por isso sempre recomendo evoluir para ligas mais puras!", 12, "bas_boat_mar", "minerio_ferro"),
                    O("Vou procurar minérios diferentes na Ilha Ancestral.", "Se achar metal raro lá fora, quero ser o primeiro a testar na bigorna!", 12, "bas_boat_min", "minerio_ouro"),
                    O("Obrigado pela oferta, Bastião!", "Bons ventos e casco firme!", 8, "bas_boat_obg", null), true));
            else if (c.HasTemple)
                list.Add(N("bas_temple", DialogueCategory.EventosMundo, DialogueInfoValidity.RelacionadaAoJogador, "Pedras do Templo",
                    "Dizem que você achou um templo antigo depois da floresta oeste! Me diga: as ferramentas que forjei estão aguentando o tranco por lá?",
                    O("Estão firmes, mas quero melhorar ainda mais meu equipamento.", "Traga ferro, ouro e obsidiana que eu elevo sua lâmina a outro patamar!", 12, "bas_temp_melh", "obsidiana"),
                    O("Os entalhes nas pedras do templo são de impressionar qualquer artesão.", "Os antigos sabiam trabalhar pedra e metal com maestria.", 10, "bas_temp_ent", null),
                    O("Vou passar na forja antes da próxima expedição.", "Passa mesmo! Nunca entre em ruína antiga com lâmina cega!", 8, "bas_temp_forja", null), true));

            if (c.Day == 1 && c.TotalDays > 28)
                list.Add(N("bas_est_" + c.Year + "_" + c.Season, DialogueCategory.ClimaEEstacao, DialogueInfoValidity.Sazonal, "Forja no " + c.Season,
                    string.Format("Chegou o(a) {0}! Na mudança de estação eu sempre limpo a chaminé da forja e separo carvão de primeira.", c.Season),
                    O("Qual minério rende melhor para aprimorar ferramentas agora?", "Ferro e carvão mineral são o feijão com arroz da forja — nunca sobram!", 12, "bas_e_min", "minerio_ferro"),
                    O("O clima muda o tempo de têmpera do aço?", "Muda! No frio a água gela mais rápido e pede mão mais precisa na pinça.", 10, "bas_e_temp", null),
                    O("Vou encher a mochila na mina esta semana.", "Boa mineração! Traga o resultado na bigorna!", 8, "bas_e_mina", null)));
            else if (c.TotalDays >= 4 && c.TotalDays <= 10)
                list.Add(N("bas_w1", DialogueCategory.Cronologia, DialogueInfoValidity.Temporaria, "Ritmo da Forja",
                    "Primeira semana firme na vila e você já tá com calo nas mãos de trabalhar! Gosto de ver quem não tem medo de serviço pesado.",
                    O("Logo vou trazer minério para melhorar minhas ferramentas.", "Pode trazer! Quanto melhor a ferramenta, menos energia você gasta por golpe.", 12, "bas_w1_ferr", "minerio_ferro"),
                    O("Quem mais costuma encomendar serviço aqui?", "O Seu Bento pede pregos forjados à mão e o Danilo sempre vem testar o fio da lança.", 10, "bas_w1_cli", null),
                    O("Vamos seguir firme no trabalho!", "É assim que se constrói respeito em Vila Yacanto!", 8, "bas_w1_firme", null)));
            else if (c.TotalDays >= 21)
                list.Add(N("bas_m1", DialogueCategory.Cronologia, DialogueInfoValidity.RelacionadaAoJogador, "Cliente de Honra",
                    "Você já virou freguês de casa aqui na ferraria! Pouca gente cuida tão bem das ferramentas quanto você.",
                    O("Seu trabalho na bigorna faz toda a diferença na minha rotina.", "Valeu! Aço bom nas mãos certas move montanhas!", 12, "bas_m1_aço", null),
                    O("Qual foi a obra mais difícil que você já forjou?", "Uma lâmina de obsidiana temperada sob chuva fina — quase perdi a sobrancelha, mas saiu perfeita!", 12, "bas_m1_obra", "obsidiana"),
                    O("Seguimos juntos, mestre ferreiro!", "Sempre às ordens! Minha forja nunca fecha para amigo!", 8, "bas_m1_seg", null)));

            list.Add(N("bas_int_forge", DialogueCategory.Profissao, DialogueInfoValidity.Permanente, "Segredo da Têmpera",
                "Olha o brilho dessa brasa: quer saber o segredo de uma lâmina que não perde o fio fácil na floresta?",
                O("Me ensina a cuidar melhor das minhas armas e picaretas!", "Sempre mantenha carvão mineral por perto e nunca force ferramenta gasta em rocha dura — traga na forja antes que quebre!", 14, "bas_int_ens", "carvao_mineral", "bas_segredo_forja"),
                O("Você e o Gael trabalham muito em parceria?", "Ele desce nas galerias fundas e me traz os melhores veios de ferro e ouro da serra!", 10, "bas_int_gael", "minerio_ouro"),
                O("Vou trazer mais minérios para testarmos na bigorna.", "Traga! Aço quente é a alma dessa oficina!", 8, "bas_int_traz", null), false, "bas_segredo_forja"));

            list.Add(N("bas_daily_sparks", DialogueCategory.Cotidiano, DialogueInfoValidity.Permanente, "Rotina da Ferraria",
                "Passei a manhã inteira batendo pregos reforçados para as pontes do vale. O cheiro de ferro quente ainda tá impregnado no meu avental!",
                O("Você nunca cansa do barulho do martelo, Bastião?", "Quando o aço responde no ritmo certo, até o cansaço some dos braços!", 10, "bas_day_mart", null),
                O("Quais metais são seus favoritos de trabalhar?", "Ferro puro e ouro da mina — cada um pede um calor diferente na brasa!", 10, "bas_day_met", "minerio_ferro"),
                O("Vou te deixar voltar para a bigorna.", "Valeu! Aparece quando quiser melhorar o fio do machado!", 6, "bas_day_deix", null)));

            if (c.Hearts >= 3)
                list.Add(N("bas_story_anvil", DialogueCategory.HistoriaPessoal, DialogueInfoValidity.Desbloqueavel, "A Bigorna do Pai",
                    "Te conto uma coisa que poucos reparam: esta bigorna veio de carroça com meu pai quando Vila Yacanto tinha só cinco casas. Cada marca nela conta a história de uma família daqui.",
                    O("Você carrega o legado inteiro da vila nas mãos, Bastião.", "E pretendo deixar essa chama acesa por muitas gerações ainda.", 14, "bas_st_legado", null, "bas_historia_bigorna"),
                    O("Dá para sentir o peso da história só de ouvir o martelo.", "Aço bom nunca esquece quem o moldou. Obrigado por valorizar meu ofício.", 12, "bas_st_peso", null),
                    O("Fico feliz de fazer parte dessa história agora.", "E já deixou sua marca na vila, companheiro!", 10, "bas_st_parte", null), true, "bas_historia_bigorna", 3));
        }

        // =====================================================================
        // 2. DOM RAMIRO — PREFEITO (Diplomático, orgulhoso da história da vila)
        // =====================================================================
        private static void BuildDomRamiro(DialogueBuildContext c, List<SocialConversationNode> list)
        {
            if (c.TotalDays == 1)
                list.Add(N("ram_d1", DialogueCategory.Cronologia, DialogueInfoValidity.Temporaria, "Recepção Oficial",
                    "Seja oficialmente bem-vindo a Vila Yacanto! Sou o Prefeito Dom Ramiro. Soubemos da queda do avião P-32 e toda a nossa administração está à disposição para que você se estabeleça em paz.",
                    O("Obrigado pela recepção, Prefeito Dom Ramiro.", "A hospitalidade é o maior tesouro de Vila Yacanto. Sinta-se em casa entre nós!", 12, "ram_d1_obg", null),
                    O("Como funciona o calendário de eventos da vila?", "Realizamos oito grandes festividades brasileiras ao longo do ano — duas por estação na Praça Central!", 12, "ram_d1_cal", null),
                    O("Pretendo contribuir com o crescimento da comunidade.", "Palavras nobres! A terra que você ocupa tem grande potencial para abastecer todo o vale.", 10, "ram_d1_cont", null)));
            else if (c.TotalDays <= 3)
                list.Add(N("ram_d2_3", DialogueCategory.Cronologia, DialogueInfoValidity.Temporaria, "Primeiras Impressões",
                    "Bom vê-lo circulando pela praça nesses primeiros dias! Os moradores já comentam com entusiasmo sobre sua disposição para reconstruir sua vida aqui.",
                    O("Todos os moradores têm sido muito prestativos.", "Nosso maior orgulho é a união da comunidade. Cultive boas amizades!", 10, "ram_d2_uniao", null),
                    O("O que o senhor mais aprecia na rotina de prefeito?", "Tomar um bom café especial cedo enquanto confiro os registros históricos e a organização da praça.", 12, "ram_d2_cafe", "cafe"),
                    O("Vou continuar conhecendo cada comércio da vila.", "Excelente! A Helena no armazém e o Bastião na forja serão ótimos aliados.", 8, "ram_d2_com", null)));

            AddTailoredFestival(c, list, "ram",
                "A organização da praça hoje está impecável, Prefeito!", "Muito obrigado! Quando cada morador colabora, Vila Yacanto brilha como nenhuma outra cidade!",
                "O senhor vai fazer discurso de abertura?", "Um discurso breve — o verdadeiro espetáculo é a alegria do nosso povo!",
                "Parabéns pela festividade, Dom Ramiro!", "Divirta-se com toda a comunidade!",
                "Amanhã às {1:00}h abriremos oficialmente o(a) {0} na {2}! Já assinei todos os preparativos para receber cada morador.",
                "Tudo pronto na prefeitura para amanhã?", "Cada detalhe verificado: música, barracas, segurança e iluminação!",
                "Os moradores parecem bem animados com o evento.", "Nossas tradições renovam o espírito de união da vila a cada estação!",
                "Estarei presente sem falta amanhã!", "Sua presença abrilhantará ainda mais nossa celebração!",
                "Faltam exatamente {0} dias para o(a) {1}, agendado para o Dia {2}. Já emitimos o comunicado oficial na Praça Central!",
                "Qual é a tradição por trás dessa festa?",
                "A prefeitura precisa de algum apoio nos preparativos?", "Apenas sua participação entusiasta já é o melhor apoio!",
                "Já anotei a data no meu caderno.", "Esplêndido! Contamos com você!",
                "O(a) {0} do Dia {1} ficará registrado com louvor nos arquivos de Vila Yacanto! Que participação memorável!",
                "A vila inteira se divertiu muito naquele dia.", "É exatamente esse espírito que torna nosso vale tão especial!",
                "E a limpeza da praça foi feita bem rápido.", "Nossa equipe e o Seu Bento deixam tudo impecável logo ao amanhecer.",
                "Até o próximo evento oficial, Prefeito!", "Até breve, caro cidadão!");

            if (c.HasP32)
                list.Add(N("ram_p32", DialogueCategory.EventosMundo, DialogueInfoValidity.RelacionadaAoJogador, "Cidadão Honorário",
                    "Histórico!! A restauração do avião P-32 será registrada em letras douradas no livro oficial de Vila Yacanto! Declaro você cidadão honorário eterno do nosso vale!",
                    O("É uma honra enorme receber esse reconhecimento, Prefeito!", "Honra é nossa por tê-lo entre nós! Vila Yacanto sempre será seu lar!", 14, "ram_p32_honra", null),
                    O("Tudo isso só foi possível com o apoio da vila inteira.", "Modéstia digna de um grande líder! Obrigado por tudo que fez!", 12, "ram_p32_vila", null),
                    O("Continuarei cuidando do vale com o mesmo carinho.", "Nossa cidade floresce em suas mãos!", 10, "ram_p32_cuid", null), true));
            else if (c.HasBoat)
                list.Add(N("ram_boat", DialogueCategory.EventosMundo, DialogueInfoValidity.RelacionadaAoJogador, "Porto Reaberto",
                    "Notícia esplêndida! A recuperação do barco da praia reabre a ligação marítima com a Ilha Ancestral — um marco nos arquivos de Vila Yacanto!",
                    O("Havia registros antigos sobre a Ilha Ancestral na prefeitura?", "Apenas cartas antigas mencionando terras intocadas além da baía. Explore com responsabilidade!", 12, "ram_boat_arq", null),
                    O("A vila toda ficou curiosa com a travessia.", "Nossa história se expande graças à sua iniciativa!", 10, "ram_boat_cur", null),
                    O("Vou manter o senhor informado das novidades da ilha.", "Agradeço! Vou reservar uma página especial nos registros!", 8, "ram_boat_inf", null), true));
            else if (c.HasTemple)
                list.Add(N("ram_temple", DialogueCategory.EventosMundo, DialogueInfoValidity.RelacionadaAoJogador, "Patrimônio Antigo",
                    "Recebi relatos de que você localizou um templo monumental além da floresta oeste! Os arquivos mais velhos da prefeitura citavam ruínas anteriores à fundação da vila!",
                    O("O local tem dez altares ligados às estações do vale.", "Fascinante! Peço que preserve aquele patrimônio com o máximo respeito!", 12, "ram_temp_pres", null),
                    O("Por que ninguém ia até lá antes?", "A mata fechada e as lendas da floresta mantinham todos na segurança das trilhas conhecidas.", 10, "ram_temp_medo", null),
                    O("Estou investigando tudo com cautela, Prefeito.", "Confio plenamente no seu bom senso!", 8, "ram_temp_caut", null), true));

            if (c.Day == 1 && c.TotalDays > 28)
                list.Add(N("ram_est_" + c.Year + "_" + c.Season, DialogueCategory.ClimaEEstacao, DialogueInfoValidity.Sazonal, "Abertura de " + c.Season,
                    string.Format("Desejo a você um próspero(a) {0}! A prefeitura já atualizou o calendário cívico e as previsões de colheita da nova estação.", c.Season),
                    O("Como anda a economia do vale nesta estação?", "Com suas entregas no armazém e o movimento da praça, a vila nunca esteve tão próspera!", 12, "ram_e_econ", null),
                    O("Quais cuidados a vila toma nessa época do ano?", "Revisamos estradas, pontes e iluminação com o Seu Bento para garantir conforto a todos.", 10, "ram_e_cuid", null),
                    O("Obrigado, Prefeito! Vamos fazer uma ótima estação!", "Sucesso em seus empreendimentos!", 8, "ram_e_obg", null)));
            else if (c.TotalDays >= 4 && c.TotalDays <= 10)
                list.Add(N("ram_w1", DialogueCategory.Cronologia, DialogueInfoValidity.Temporaria, "Balanço da Semana",
                    "Esta primeira semana foi muito positiva: notei que você já se integrou às rotinas comerciais e sociais de Vila Yacanto.",
                    O("A vila é muito bem cuidada e organizada.", "É fruto do esforço diário de cada morador — cada um cumpre seu papel com orgulho.", 10, "ram_w1_org", null),
                    O("O senhor guarda livros sobre a fundação de Vila Yacanto?", "Guardo sim! Um dia lhe conto como os primeiros colonos escolheram este vale abençoado.", 12, "ram_w1_fund", "cafe"),
                    O("Sigo trabalhando firme na fazenda.", "Excelente! Prosperidade para sua lavoura!", 8, "ram_w1_lav", null)));
            else if (c.TotalDays >= 21)
                list.Add(N("ram_m1", DialogueCategory.Cronologia, DialogueInfoValidity.RelacionadaAoJogador, "Pilar da Comunidade",
                    "Posso afirmar com serenidade: sua chegada trouxe um sopro de renovação a Vila Yacanto. Todos os setores da vila sentiram o impacto positivo do seu trabalho.",
                    O("Fico muito grato pela confiança, Dom Ramiro.", "Confiança se conquista com atitudes, e as suas são exemplares.", 12, "ram_m1_grato", null),
                    O("O senhor tem algum projeto novo para a praça?", "Quero ampliar o acervo histórico e incentivar ainda mais a culinária da Lanita e da Dona Rosa!", 12, "ram_m1_proj", "bolo_milho_lanita"),
                    O("Conte comigo para ajudar a vila no que precisar.", "Muito obrigado! Vila Yacanto agradece!", 10, "ram_m1_conte", null)));

            list.Add(N("ram_int_archives", DialogueCategory.HistoriaPessoal, DialogueInfoValidity.Permanente, "Arquivos da Cidade",
                "Estava folheando o livro de atas de 1948 da prefeitura. Você tem interesse em conhecer a história oficial da fundação de Vila Yacanto?",
                O("Sim! Conte como Vila Yacanto foi fundada.", "Nossos fundadores seguiram o curso do rio principal e encontraram um vale cercado por florestas férteis — e juraram nunca destruir a mata que os alimentava.", 14, "ram_arq_sim", "cafe", "ram_historia_fundacao"),
                O("Os arquivos falam sobre fenômenos misteriosos na mata?", "Há notas antigas sobre luzes noturnas e guardiões da floresta que sempre protegeram quem respeita a terra.", 12, "ram_arq_mist", null),
                O("Deixo a leitura histórica para depois, Prefeito.", "Sem problemas! Os livros estarão sempre abertos para sua consulta.", 6, "ram_arq_dep", null), false, "ram_historia_fundacao"));

            list.Add(N("ram_daily_plaza", DialogueCategory.Cotidiano, DialogueInfoValidity.Permanente, "Inspeção da Praça",
                "Acabei de fazer minha caminhada matinal pela Praça Central para cumprimentar cada comerciante. Uma vila bem cuidada começa na atenção aos pequenos detalhes.",
                O("Qual lugar de Vila Yacanto o senhor mais admira?", "O coreto central no fim de tarde, quando o sol bate nas árvores e os moradores se reúnem para conversar.", 10, "ram_day_cor", null),
                O("O senhor aceita sugestões de melhorias para a vila?", "Sempre! A administração escuta cada cidadão — principalmente quem trabalha duro na terra.", 10, "ram_day_sug", "cafe"),
                O("Bom expediente hoje, Dom Ramiro.", "Muito obrigado! Que seu dia seja muito produtivo!", 6, "ram_day_exp", null)));
        }

        // =====================================================================
        // 3. HELENA — VENDEDORA DO ARMAZÉM (Simpática, organizada, comércio/sementes)
        // =====================================================================
        private static void BuildHelena(DialogueBuildContext c, List<SocialConversationNode> list)
        {
            if (c.TotalDays == 1)
                list.Add(N("hel_d1", DialogueCategory.Cronologia, DialogueInfoValidity.Temporaria, "Balcão do Armazém",
                    "Oi!! Você é o sobrevivente do avião P-32, né? Sou a Helena, dona do Armazém & Sementes! Se precisar de sementes fresquinhas ou vender o que colher, meu balcão está sempre aberto!",
                    O("Quais sementes você recomenda para começar hoje?", "Na Primavera, aposte em cultivos rápidos como alface e cenoura para fazer girar suas primeiras moedas!", 12, "hel_d1_sem", null),
                    O("Você compra peixes e frutas também?", "Compro colheitas, frutas e produtos do vale pelo melhor preço justo da praça!", 10, "hel_d1_comp", "morango"),
                    O("Obrigado, Helena! Já vou dar uma olhada nas prateleiras.", "Fique à vontade! Tudo organizadinho por estação!", 8, "hel_d1_prat", null)));
            else if (c.TotalDays <= 3)
                list.Add(N("hel_day2_3", DialogueCategory.Cronologia, DialogueInfoValidity.Temporaria, "Estoque Fresquinho",
                    "Bom dia!! Já começou a plantar suas primeiras fileiras? Lembra que aqui no armazém eu renovo o estoque de sementes conforme o calendário das estações!",
                    O("Qual fruta ou cultivo vende melhor no seu armazém?", "Morangos e cacau sempre têm procura altíssima — e deixam a loja inteira cheirosa!", 12, "hel_d2_mor", "morango"),
                    O("Como você consegue manter tudo tão organizado?", "Caderninho de estoque todo fim de tarde e muito carinho pelos clientes!", 10, "hel_d2_org", null),
                    O("Vou trazer minhas primeiras colheitas em breve.", "Eba! Vou separar a melhor prateleira para seus produtos!", 8, "hel_d2_colh", null)));

            AddTailoredFestival(c, list, "hel",
                "Você fechou o armazém para curtir a festa com a gente?", "Fechei sim! Hoje não tem conta nem balcão — só música e alegria na praça!",
                "As frutas da sua barraca estão lindas hoje!", "Separei as mais docinhas da semana só para o festival!",
                "Boa festa, Helena!", "Obrigada! Aproveita muito!",
                "Amanhã às {1:00}h começa o(a) {0} na {2}! Se precisar de sementes ou suprimentos, passe hoje no balcão antes de eu fechar para a festa!",
                "O movimento na loja aumenta na véspera das festas?", "Aumenta demais! A Lanita e a Dona Rosa quase esvaziam minha despensa de ingredientes!",
                "Vai curtir bastante amanhã?", "Com certeza! Adoro ver a praça toda enfeitada!",
                "Vou garantir minhas compras hoje mesmo.", "Ótimo! Atendimento VIP para você!",
                "Faltam {0} dias para o(a) {1} no Dia {2}! Já estou separando fitas e cestas para a minha barraca!",
                "Como é esse festival aqui em Vila Yacanto?",
                "Você vende itens especiais durante as festas?", "Sempre levo uma seleção caprichada de frutas e lembrancinhas para animar a praça!",
                "Já marquei o Dia " + c.SoonFestivalStartDay + " na minha agenda!", "Perfeito! Te vejo lá!",
                "Depois do(a) {0} do Dia {1}, voltei hoje cedo para reorganizar todas as prateleiras do armazém!",
                "A festa movimentou bastante a vila, né?", "Demais! Todo mundo saiu com sorriso no rosto e energia renovada!",
                "Já chegaram sementes novas no balcão?", "Sempre tenho estoque fresquinho esperando sua visita!",
                "Boas vendas hoje, Helena!", "Obrigada!! Boas colheitas para você!");

            if (c.HasP32)
                list.Add(N("hel_p32", DialogueCategory.EventosMundo, DialogueInfoValidity.RelacionadaAoJogador, "Melhor Parceiro da Loja",
                    "Que emoção ver o avião P-32 restaurado!! Olha, se você resolver abrir rota aérea, vê se traz sementes exóticas para o meu armazém, hein!",
                    O("Combinado! Meu fornecimento de colheitas continua firme aqui!", "Aiii, que alívio! Você é o melhor produtor que já abasteceu Vila Yacanto!", 14, "hel_p32_forn", null),
                    O("Suas sementes foram a base de toda a minha fazenda.", "Fico toda orgulhosa de ter feito parte da sua conquista!", 12, "hel_p32_base", null),
                    O("Obrigado pela parceria desde o primeiro dia, Helena!", "Parceria para a vida toda!", 10, "hel_p32_obg", null), true));
            else if (c.HasBoat)
                list.Add(N("hel_boat", DialogueCategory.EventosMundo, DialogueInfoValidity.RelacionadaAoJogador, "Comércio da Ilha",
                    "Soube que você colocou o barco para navegar até a Ilha Ancestral! Se achar sementes ou frutas raras por lá, traz aqui que o armazém valoriza muito!",
                    O("Vou olhar se há cultivos novos na ilha.", "Se encontrar, vai ser a maior novidade da nossa vitrine!", 12, "hel_boat_nov", null),
                    O("O Zé Viajante já ficou de olho nas novidades também?", "Haha, aquele lá fareja mercadoria rara de longe!", 10, "hel_boat_ze", null),
                    O("Pode deixar que te trago notícias de lá.", "Boa travessia e ótimos achados!", 8, "hel_boat_not", null), true));
            else if (c.HasTemple)
                list.Add(N("hel_temple", DialogueCategory.EventosMundo, DialogueInfoValidity.RelacionadaAoJogador, "Pedidos dos Altares",
                    "A vila inteira comentou sobre o templo antigo que você achou na mata oeste! Se precisar de sementes de alguma estação específica para cumprir seus objetivos lá, me avise!",
                    O("Vou precisar mesmo cultivar plantas de todas as estações!", "Então conta com o meu estoque! Tenho sementes selecionadas o ano inteiro!", 12, "hel_temp_est", null),
                    O("Sua loja facilita muito planejar cada colheita.", "É para isso que estou aqui: ajudar você a prosperar!", 10, "hel_temp_plan", null),
                    O("Obrigado pela força, Helena!", "Boa sorte nos mistérios do templo!", 8, "hel_temp_obg", null), true));

            if (c.Day == 1 && c.TotalDays > 28)
                list.Add(N("hel_est_" + c.Year + "_" + c.Season, DialogueCategory.ClimaEEstacao, DialogueInfoValidity.Sazonal, "Vitrine de " + c.Season,
                    string.Format("Acabei de trocar toda a vitrine para o(a) {0}! Chegaram sementes fresquinhas perfeitas para o clima desta estação!", c.Season),
                    O("Quais sementes são destaque agora no(a) " + c.Season + "?", "Passe no balcão que eu te mostro as de maior rendimento e as favoritas para receitas!", 12, "hel_e_dest", "morango"),
                    O("As plantas da estação passada resistem?", "A maioria murcha na virada — por isso vale renovar os canteiros logo no Dia 1!", 10, "hel_e_murch", null),
                    O("Já vou passar na loja para renovar meu estoque!", "Te espero no balcão!", 8, "hel_e_est", null)));
            else if (c.TotalDays >= 4 && c.TotalDays <= 10)
                list.Add(N("hel_w1", DialogueCategory.Cronologia, DialogueInfoValidity.Temporaria, "Primeiras Vendas",
                    "Sua primeira semana já movimentou bem o armazém! Dá gosto ver sementes boas saindo das prateleiras para virar colheita bonita.",
                    O("Estou aprendendo a equilibrar gastos e lucros.", "Dica de comerciante: reinvista parte do primeiro lucro em sementes de ciclo múltiplo!", 12, "hel_w1_lucro", null),
                    O("A Clara costuma trocar dicas de plantio com você?", "Sim! Ela entende do solo como ninguém e sempre me avisa quais mudas estão mais fortes.", 10, "hel_w1_clara", null),
                    O("Vou continuar abastecendo a fazenda aqui.", "Cliente fiel sempre tem o melhor atendimento!", 8, "hel_w1_fiel", null)));
            else if (c.TotalDays >= 21)
                list.Add(N("hel_month1", DialogueCategory.Cronologia, DialogueInfoValidity.RelacionadaAoJogador, "Vitrine Próspera",
                    "Sabe, desde que você começou a fornecer seus produtos para o armazém, até gente das redondezas pergunta pela qualidade das colheitas de Vila Yacanto!",
                    O("É um trabalho em equipe entre a fazenda e a sua loja!", "Com certeza! Você produz com capricho e eu apresento com orgulho!", 12, "hel_m1_eq", null),
                    O("Tem algum item que você adora ver chegar no balcão?", "Morango fresquinho, cacau fino e suco de maracujá — alegram meu dia na hora!", 10, "hel_m1_item", "morango"),
                    O("Vamos continuar crescendo juntos, Helena!", "Sucesso garantido para nós dois!", 8, "hel_m1_cresc", null)));

            list.Add(N("hel_int_market", DialogueCategory.Profissao, DialogueInfoValidity.Permanente, "Dica de Mercado",
                "Estava fechando o caixa e reparei nos preços da semana. Quer uma dica rápida de comerciante para multiplicar suas moedas na fazenda?",
                O("Quero sim! O que dá mais retorno no armazém?", "Diversifique entre culturas rápidas para caixa imediato e frutas nobres como morango e cacau para lucro alto!", 14, "hel_int_ret", "cacau", "hel_dica_mercado"),
                O("Você tem planos de ampliar o armazém um dia?", "Sonho em montar uma seção só de artesanato do Tiago e temperos da Lanita!", 10, "hel_int_ampl", null),
                O("Vou aplicar essa estratégia na próxima colheita.", "Depois me conta como o bolso sentiu a diferença!", 8, "hel_int_estr", null), false, "hel_dica_mercado"));

            list.Add(N("hel_daily_shelves", DialogueCategory.Cotidiano, DialogueInfoValidity.Permanente, "Prateleiras do Armazém",
                "Acabei de arrumar os potes de sementes por ordem de cor e aroma! Quando a loja está cheirosa de fruta madura, até os clientes sorriem mais.",
                O("Você mesma seleciona cada pacote de semente?", "Seleciono sim! Só coloco no balcão o que eu mesma plantaria no meu quintal!", 10, "hel_day_sel", "morango"),
                O("Quem mais aparece para bater papo no seu balcão?", "A Clara vem cedo buscar novidade e a Lanita passa sempre atrás de cacau e morango!", 10, "hel_day_papo", null),
                O("Boas vendas na loja hoje, Helena!", "Obrigada!! Aparece sempre que precisar!", 6, "hel_day_vend", null)));
        }

        // =====================================================================
        // 4. VELHO MATEUS — MESTRE PESCADOR (Sábio, sereno, histórias do mar — distinto do Ytalo!)
        // =====================================================================
        private static void BuildVelhoMateus(DialogueBuildContext c, List<SocialConversationNode> list)
        {
            if (c.TotalDays == 1)
                list.Add(N("mat_d1", DialogueCategory.Cronologia, DialogueInfoValidity.Temporaria, "Conselho do Velho Lobo do Mar",
                    "Então o céu trouxe um náufrago diferente hoje... ouvi falar do avião P-32. Sou o Velho Mateus. Quem respeita o vento e a maré sempre encontra caminho de volta.",
                    O("O senhor já navegou muito longe daqui, Velho Mateus?", "Cruzei baías e costas por quarenta anos antes de ancorar minha calma em Vila Yacanto.", 12, "mat_d1_nav", null),
                    O("Que conselho o senhor dá para pescar nestas águas?", "Paciência. Peixe nobre como Robalo e Garoupa nunca morde linha agitada.", 12, "mat_d1_cons", "robalo"),
                    O("Prazer em conhecê-lo, mestre pescador.", "Quando quiser ouvir o silêncio da água, sente-se ali no píer comigo.", 8, "mat_d1_praz", null)));
            else if (c.TotalDays <= 3)
                list.Add(N("mat_d2_3", DialogueCategory.Cronologia, DialogueInfoValidity.Temporaria, "Leitura da Maré",
                    "Nos primeiros dias a gente tem pressa de tudo, mas a água ensina outro tempo. Já reparou na diferença entre a correnteza do rio e as ondas da praia?",
                    O("Os peixes da praia são totalmente diferentes dos do rio, né?", "Cada água tem seus moradores: na costa moram Robalo, Tainha, Corvina e Garoupa.", 12, "mat_d2_costa", "robalo"),
                    O("O Ytalo sempre comenta sobre suas histórias do mar.", "Aquele garoto tem alma de marinheiro! Me alegra ver a chama do oceano nos olhos dele.", 10, "mat_d2_ytalo", null),
                    O("Vou praticar a paciência na beira da água.", "Esse é o segredo que nenhum livro ensina.", 8, "mat_d2_pac", null)));

            AddTailoredFestival(c, list, "mat",
                "Bom ver o senhor na praça em dia de festa!", "Um velho marinheiro sabe a hora de recolher a rede e brindar com os vizinhos.",
                "Já contou algum causo do mar para o pessoal hoje?", "Já contei três! O Ytalo ouviu todos de boca aberta!",
                "Aproveite a celebração, Velho Mateus!", "Igualmente, rapaz! Ventos favoráveis para você!",
                "Amanhã às {1:00}h começa o(a) {0} na {2}. Já deixei minhas redes secando bem esticadas para não trabalhar na festa.",
                "O senhor gosta da movimentação dos festivais?", "Gosto de ver a juventude rindo — lembra os portos festivos da minha mocidade.",
                "Vai provar os peixes assados da festa?", "Se tiver peixe fresco na brasa, serei o primeiro da fila!",
                "Nos encontramos amanhã na praça, mestre!", "Estarei lá, firme como âncora!",
                "Faltam {0} dias para o(a) {1} no Dia {2}. Até a brisa da praia muda de cheiro quando a vila se prepara para festejar.",
                "O que se celebra nesse dia por aqui?",
                "O senhor ajuda a fornecer peixes para a festa?", "Sempre separo os melhores exemplares da semana para as panelas da Dona Rosa.",
                "Vou estar presente no Dia " + c.SoonFestivalStartDay + ".", "Ótimo! Prosa boa garantida!",
                "Depois do(a) {0} do Dia {1}, voltei cedo para o píer. A calmaria da manhã depois da festa tem um sabor especial.",
                "O senhor se divertiu bastante na praça?", "Demais! Meu coração de velho pescador ficou quentinho.",
                "A maré está boa para pescaria hoje?", "Água serena e limpa — convite perfeito para jogar a linha!",
                "Boa pescaria hoje, Velho Mateus!", "Águas calmas para você também!");

            if (c.HasP32)
                list.Add(N("mat_p32", DialogueCategory.EventosMundo, DialogueInfoValidity.RelacionadaAoJogador, "Horizonte Livre",
                    "Vi o avião P-32 restaurado brilhando sob o sol... você venceu uma tempestade e tanto desde que chegou aqui. Que seus ventos sejam sempre favoráveis!",
                    O("Suas lições de paciência me ajudaram em cada etapa.", "Paciência move mares e montanhas. Você se provou um grande capitão!", 14, "mat_p32_pac", null),
                    O("Ainda vou pescar muito ao seu lado no píer.", "Meu banco de madeira no píer sempre terá espaço para você.", 12, "mat_p32_pier", null),
                    O("Obrigado pela sabedoria, Velho Mateus.", "Saúde e águas mansas para toda a sua jornada!", 10, "mat_p32_obg", null), true));
            else if (c.HasBoat)
                list.Add(N("mat_boat", DialogueCategory.EventosMundo, DialogueInfoValidity.RelacionadaAoJogador, "O Casco Renascido",
                    "Ah, meu jovem... ver aquele barco abandonado na praia voltar às águas encheu meus olhos de lágrima. Há anos eu sonhava em ver alguém cruzar novamente até a Ilha Ancestral!",
                    O("O senhor já navegou até a Ilha Ancestral antigamente?", "Uma única vez, quando era moço. As águas lá são cristalinas e guardam peixes que não existem na costa.", 14, "mat_boat_ant", "robalo"),
                    O("Tem alguma orientação de navegação para mim?", "Observe o horizonte antes de partir e respeite a virada da maré no fim da tarde.", 12, "mat_boat_nav", null),
                    O("O barco está em boas mãos, mestre.", "Disso eu não tenho a menor dúvida! Boa travessia!", 10, "mat_boat_maos", null), true));
            else if (c.HasTemple)
                list.Add(N("mat_temple", DialogueCategory.EventosMundo, DialogueInfoValidity.RelacionadaAoJogador, "Lendas do Interior",
                    "Então você achou o templo escondido nas matas do oeste... os antigos pescadores falavam de pedras erguidas antes mesmo de a primeira canoa tocar este rio.",
                    O("Um dos altares pede peixes das quatro estações.", "Então o templo honra o ciclo completo das águas! Pesque com calma em cada clima.", 12, "mat_temp_ciclo", null),
                    O("As lendas da água aqui são muito fortes.", "Quem vive perto dos rios e do mar aprende a respeitar o que não se explica.", 10, "mat_temp_lenda", null),
                    O("Vou honrar cada etapa dessa busca.", "Que a maré boa guie seus passos!", 8, "mat_temp_honra", null), true));

            if (c.Day == 1 && c.TotalDays > 28)
                list.Add(N("mat_est_" + c.Year + "_" + c.Season, DialogueCategory.ClimaEEstacao, DialogueInfoValidity.Sazonal, "Marés de " + c.Season,
                    string.Format("Virou para o(a) {0}. A temperatura da água muda e os cardumes costeiros trocam de rota — hora de testar iscas e horários diferentes.", c.Season),
                    O("Qual peixe de mar vale mais a pena buscar agora?", "Fique atento ao Robalo e à Garoupa nas horas calmas — são joias da nossa enseada.", 12, "mat_e_peixe", "robalo"),
                    O("Como o senhor sabe quando o cardume mudou?", "Pelo voo das gaivotas e pelo cheiro do vento que sopra da baía.", 10, "mat_e_vento", null),
                    O("Vou lançar a linha na praia ainda hoje!", "Que o anzol volte pesado, rapaz!", 8, "mat_e_linha", null)));
            else if (c.TotalDays >= 4 && c.TotalDays <= 10)
                list.Add(N("mat_w1", DialogueCategory.Cronologia, DialogueInfoValidity.Temporaria, "Primeira Semana no Píer",
                    "Uma semana já se foi e vejo que você aprendeu a caminhar sem afobação. Quem respeita o tempo das coisas colhe melhor e pesca maior.",
                    O("Qual foi o maior peixe que o senhor já puxou?", "Uma Garoupa tão forte que levou meia hora de braço firme até subir à tona!", 12, "mat_w1_gar", "peixe_garoupa"),
                    O("O senhor prefere pescar no rio ou na praia?", "O rio é calmo para pensar, mas o mar aberto sempre guarda um mistério maior.", 10, "mat_w1_mar", null),
                    O("Obrigado pela prosa tranquila, Velho Mateus.", "Volte sempre que quiser descansar a cabeça perto da água.", 8, "mat_w1_prosa", null)));
            else if (c.TotalDays >= 21)
                list.Add(N("mat_m1", DialogueCategory.Cronologia, DialogueInfoValidity.RelacionadaAoJogador, "Respeito de Marinheiro",
                    "Já faz tempo que te observo no píer e nas trilhas. Você ganhou mão firme de pescador veterano — o mar e o rio já te reconhecem.",
                    O("Aprendi muito ouvindo sua experiência, mestre.", "Passar o ofício adiante é o que mantém a memória do mar viva.", 12, "mat_m1_exp", null),
                    O("O senhor ainda guarda saudades dos navios antigos?", "Guardo boas lembranças, mas a paz de Vila Yacanto é o melhor porto onde já ancorei.", 12, "mat_m1_porto", null),
                    O("Seguimos firmes nas águas do vale!", "Sempre com respeito às ondas!", 10, "mat_m1_firm", null)));

            list.Add(N("mat_int_sea_lore", DialogueCategory.HistoriaPessoal, DialogueInfoValidity.Permanente, "Sabedoria do Píer",
                "Sente-se um instante aqui perto das tábuas do píer. Quer saber como diferenciar um peixe de passagem de um peixe que mora nas pedras fundas?",
                O("Quero aprender essa leitura da água com o senhor!", "Peixe de pedra morde devagar e puxa para baixo; peixe de correnteza dispara de lado. Ajuste o ritmo da puxada e não perderá nenhum!", 14, "mat_int_leit", "robalo", "mat_leitura_mares"),
                O("O senhor ensina esses truques para o Ytalo também?", "Ensino! Mas ele fica tão empolgado que às vezes puxa a vara antes mesmo de o peixe olhar a isca!", 10, "mat_int_ytalo", null),
                O("Vou testar essa técnica na minha próxima pescaria.", "Faça o teste e me conte o resultado ao entardecer.", 8, "mat_int_test", null), false, "mat_leitura_mares"));

            list.Add(N("mat_daily_nets", DialogueCategory.Cotidiano, DialogueInfoValidity.Permanente, "Reparo de Redes",
                "Estava remendando uma malha antiga da minha rede enquanto escutava as ondas na enseada. Nó bem dado segura até tempestade no mar.",
                O("O senhor mesmo tece as próprias redes de pesca?", "Desde os quinze anos! Cada nó tem a medida exata para deixar os peixes pequenos crescerem.", 10, "mat_day_nos", null),
                O("Que peixe da costa o senhor mais aprecia pescar?", "Um bom Robalo ou Garoupa em manhã de maré mansa não tem igual!", 10, "mat_day_rob", "robalo"),
                O("Vou deixar o senhor curtir a brisa da água.", "Bons ventos para você, rapaz!", 6, "mat_day_bris", null)));
        }

        // =====================================================================
        // 5. GAEL — MINEIRO (Corajoso, prático, fascinado por cristais e cavernas)
        // =====================================================================
        private static void BuildGael(DialogueBuildContext c, List<SocialConversationNode> list)
        {
            if (c.TotalDays == 1)
                list.Add(N("gae_d1", DialogueCategory.Cronologia, DialogueInfoValidity.Temporaria, "Acesso à Mina",
                    "Opa! Você é o sobrevivente do P-32! Sou Gael, explorador da mina na serra. Se precisar de pedra, cobre ou ferro pra começar sua vida aqui, sobe lá que a caverna tá cheia de veio bom!",
                    O("A mina da serra é segura para explorar no começo?", "Os primeiros níveis são tranquilos — só leve picareta firme, comida e tocha para enxergar os veios!", 12, "gae_d1_seg", null),
                    O("Que minérios raros existem lá no fundo?", "Quanto mais fundo você desce, mais aparecem ouro, obsidiana e até minério celeste!", 12, "gae_d1_raro", "obsidiana"),
                    O("Valeu, Gael! Assim que me ajeitar vou conhecer a mina.", "Bora! Só cuidado com a cabeça nas galerias baixas!", 8, "gae_d1_valeu", null)));
            else if (c.TotalDays <= 3)
                list.Add(N("gae_d2_3", DialogueCategory.Cronologia, DialogueInfoValidity.Temporaria, "Primeiras Escavações",
                    "E aí, já deu umas picaretadas boas nesses primeiros dias? A rocha daqui parece dura, mas esconde umas joias incríveis!",
                    O("Qual é o melhor jeito de achar sílex e carvão?", "Quebre as rochas escuras logo na entrada da serra — sílex e carvão saem direto dali!", 12, "gae_d2_silex", "silex"),
                    O("Você não tem medo de trabalhar no escuro da caverna?", "Com lanterna no capacete e o brilho dos cristais na parede, lá dentro parece um céu estrelado!", 10, "gae_d2_escuro", null),
                    O("Vou levar comida e descer mais fundo em breve.", "Boa! Mineiro prevenido sempre volta de mochila cheia!", 8, "gae_d2_descer", null)));

            AddTailoredFestival(c, list, "gae",
                "Conseguiu sair do fundo da mina para a festa hoje?", "Saí cedo e até tirei a poeira de pedra da bota! Hoje é dia de aproveitar a praça!",
                "Está curtindo o movimento ao ar livre?", "Demais! Sol, música e comida boa recarregam qualquer explorador!",
                "Boa festa, Gael!", "Valeu! Amanhã a picareta volta à ativa!",
                "Amanhã às {1:00}h começa o(a) {0} na {2}. Já escorei todas as vigas da galeria hoje pra ficar tranquilo na festa!",
                "Você deixou a mina fechada para o feriado?", "Deixei tudo seguro! O Bastião já tá com minério suficiente pra semana inteira.",
                "O que você mais curte nos festivais?", "Música alta, risada e mesa farta sem poeira de rocha!",
                "Nos vemos na praça amanhã!", "Fechou! Sem capacete amanhã, haha!",
                "Faltam {0} dias para o(a) {1} (Dia {2}). Quero bater minha meta de extração antes da festa começar!",
                "Como é essa festa aqui na vila?",
                "Se eu achar algum cristal bonito, serve de enfeite?", "Com certeza! A Elisa e o Tiago adoram pedras brilhantes!",
                "Vou encerrar minhas escavações antes do Dia " + c.SoonFestivalStartDay + ".", "Planejamento de mestre! Nos vemos lá!",
                "O(a) {0} do Dia {1} foi bom demais! Voltei hoje pra mina com energia dobrada pra quebrar rocha!",
                "Bom te ver fora das cavernas de vez em quando.", "Faz bem tomar sol e conversar com a galera!",
                "Achou algum veio novo hoje?", "Acho que descobri uma fenda com brilho de obsidiana — vou conferir já já!",
                "Boa mineração hoje, Gael!", "Valeu! Se descer lá, chama!");

            if (c.HasP32)
                list.Add(N("gae_p32", DialogueCategory.EventosMundo, DialogueInfoValidity.RelacionadaAoJogador, "Brilho do P-32",
                    "CARAMBA!! O avião P-32 restaurado brilha mais que veio de ouro puro!! Você mandou bem demais nessa jornada!",
                    O("Os minérios da sua serra foram essenciais para chegar aqui.", "Fico amarradão em saber que a mina ajudou a fazer história!", 14, "gae_p32_min", null),
                    O("Se precisar de ajuda nas galerias fundas, ainda tô por aqui!", "Parceria fechada! Ninguém quebra rocha igual você!", 12, "gae_p32_parc", "obsidiana"),
                    O("Valeu pela parceria, Gael!", "Tamo junto, minerador campeão!", 10, "gae_p32_obg", null), true));
            else if (c.HasBoat)
                list.Add(N("gae_boat", DialogueCategory.EventosMundo, DialogueInfoValidity.RelacionadaAoJogador, "Rochas da Ilha",
                    "Soube que o barco da praia tá navegando até a Ilha Ancestral! Me diz: existem formações rochosas ou minérios raros por lá?",
                    O("Vou prestar atenção nas pedras da ilha e te conto!", "Se achar obsidiana ou minério celeste lá, me traz uma amostra pra eu examinar!", 12, "gae_boat_am", "obsidiana"),
                    O("Levo minha picareta reforçada em toda travessia.", "Mineiro raiz nunca sai sem a picareta na cintura!", 10, "gae_boat_pic", null),
                    O("Depois te passo o relatório geológico da ilha!", "Show!! Vou ficar aguardando!", 8, "gae_boat_rel", null), true));
            else if (c.HasTemple)
                list.Add(N("gae_temple", DialogueCategory.EventosMundo, DialogueInfoValidity.RelacionadaAoJogador, "Alvenaria do Templo",
                    "Cara, ouvi dizer que você encontrou um templo de pedra gigante depois da mata oeste! Que tipo de rocha os antigos usaram para erguer aquilo?!",
                    O("São blocos imensos esculpidos com precisão impressionante.", "Isso me deixa louco de curiosidade! Um dia quero analisar a geologia daquela floresta!", 12, "gae_temp_geo", null),
                    O("Um dos altares pede minérios raros da nossa serra.", "Então passa na mina comigo que a gente garante ouro, ferro e obsidiana pra você!", 12, "gae_temp_alt", "obsidiana"),
                    O("Vou explorar tudo com segurança por lá.", "Leva tocha extra e olha bem onde pisa!", 8, "gae_temp_seg", null), true));

            if (c.Day == 1 && c.TotalDays > 28)
                list.Add(N("gae_est_" + c.Year + "_" + c.Season, DialogueCategory.ClimaEEstacao, DialogueInfoValidity.Sazonal, "Mina no " + c.Season,
                    string.Format("Entrou o(a) {0}! Lá dentro da mina a temperatura quase não muda, então é o melhor refúgio quando o tempo vira lá fora!", c.Season),
                    O("Vale a pena minerar bastante em dias de chuva?", "É a melhor hora! Enquanto a chuva rega a fazenda de graça, você enche a mochila de minério!", 12, "gae_e_chuva", null),
                    O("Algum veio especial apareceu nessa temporada?", "Sempre aparecem boas veias de ferro e sílex nos corredores laterais!", 10, "gae_e_veio", "silex"),
                    O("Vou dar uma passada na mina esta semana.", "Te espero na entrada da galeria!", 8, "gae_e_pass", null)));
            else if (c.TotalDays >= 4 && c.TotalDays <= 10)
                list.Add(N("gae_w1", DialogueCategory.Cronologia, DialogueInfoValidity.Temporaria, "Primeira Semana na Serra",
                    "Já faz quase uma semana que você tá aqui e já pegou jeito com a picareta! Logo vai estar trazendo ouro pro Bastião forjar!",
                    O("A mina tem mais segredos quanto mais a gente explora.", "Com certeza! Cada camada nova traz pedras mais valiosas.", 10, "gae_w1_cam", "minerio_ouro"),
                    O("Você mora perto da entrada da serra?", "Fico quase o tempo todo por lá — adoro o silêncio das rochas e o eco da picareta.", 10, "gae_w1_mora", null),
                    O("Vou reforçar minha mochila antes de descer mais.", "Dica boa: leva comida quente pra aguentar quebrar bastante pedra!", 8, "gae_w1_moch", null)));
            else if (c.TotalDays >= 21)
                list.Add(N("gae_m1", DialogueCategory.Cronologia, DialogueInfoValidity.RelacionadaAoJogador, "Parceiro de Mina",
                    "Olha, poucos aguentam o ritmo das galerias fundas como você! Já te considero meu parceiro oficial de escavação aqui em Vila Yacanto!",
                    O("Gosto da adrenalina de achar um cristal raro!", "Não tem sensação melhor do que bater a picareta e ver o brilho de obsidiana aparecer!", 12, "gae_m1_obs", "obsidiana"),
                    O("Você já encontrou algo inexplicável lá embaixo?", "Uma vez achei uma pedra que vibrava fraquinho no escuro — o Wagner quase caiu pra trás quando viu!", 12, "gae_m1_inex", null),
                    O("Bora continuar explorando a serra!", "Picareta afiada e lanterna cheia!", 10, "gae_m1_bora", null)));

            list.Add(N("gae_int_veins", DialogueCategory.Profissao, DialogueInfoValidity.Permanente, "Leitura de Veios",
                "Quer uma dica de mineiro para gastar menos energia na caverna? Nem toda pedra vale o golpe da picareta!",
                O("Me ensina a reconhecer os veios mais ricos!", "Procure rachaduras com reflexo metálico ou brilho escuro — ali costumam concentrar ferro, ouro e obsidiana!", 14, "gae_int_rich", "obsidiana", "gae_leitura_veios"),
                O("O Bastião usa tudo o que você extrai?", "Quase tudo! O que sobra eu troco com o Zé Viajante ou guardo na minha coleção de cristais.", 10, "gae_int_bas", null),
                O("Vou observar melhor as rochas na próxima descida.", "Vai ver como sua mochila enche duas vezes mais rápido!", 8, "gae_int_obs", null), false, "gae_leitura_veios"));

            list.Add(N("gae_daily_lantern", DialogueCategory.Cotidiano, DialogueInfoValidity.Permanente, "Lanterna da Serra",
                "Troquei o pavio da minha lanterna agora há pouco — lá no fundo da serra, luz boa vale mais do que picareta nova!",
                O("Você guarda uma coleção de pedras brilhantes em casa?", "Tenho uma prateleira inteira só com quartzo, sílex e fragmentos de obsidiana!", 10, "gae_day_col", "obsidiana"),
                O("A caverna faz muito eco quando você trabalha?", "Às vezes parece até que a serra responde às batidas do martelo!", 10, "gae_day_eco", null),
                O("Boa sorte nas galerias hoje, Gael!", "Valeu! Cuidado com os desníveis se descer lá!", 6, "gae_day_boa", null)));
        }

        // =====================================================================
        // 6. CLARA — AGRICULTORA (Alegre, dedicada, amante do solo fértil)
        // =====================================================================
        private static void BuildClara(DialogueBuildContext c, List<SocialConversationNode> list)
        {
            if (c.TotalDays == 1)
                list.Add(N("cla_d1", DialogueCategory.Cronologia, DialogueInfoValidity.Temporaria, "Solo da Fazenda",
                    "Oi!! Você é o sobrevivente do avião P-32! Sou Clara, agricultora do vale. Já viu a cor da terra lá onde você está acampado? É um dos solos mais férteis que já vi na vida!",
                    O("O Seu Antônio também comentou que aquela terra é especial!", "Ele tem razão! Regando direitinho todo dia, suas mudas vão brotar fortes e saudáveis!", 12, "cla_d1_solo", null),
                    O("O que você recomenda plantar primeiro na Primavera?", "Comece com cultivos rápidos e misture com mandioca ou tomate para garantir comida e moedas!", 12, "cla_d1_prim", "abobora"),
                    O("Obrigado pelas dicas, Clara! Vou cuidar bem da roça.", "Qualquer dúvida sobre plantio, pode me chamar nos canteiros!", 8, "cla_d1_obg", null)));
            else if (c.TotalDays <= 3)
                list.Add(N("cla_d2_3", DialogueCategory.Cronologia, DialogueInfoValidity.Temporaria, "Primeiros Brotos",
                    "Bom dia!! Já deu uma olhada nos seus canteiros hoje cedo? Nada dá mais alegria do que ver o primeiro broto verdinho rompendo a terra!",
                    O("Estou regando todos os dias sem falhar.", "Isso mesmo! Em dia de chuva a natureza faz o serviço por você e sobra tempo para explorar!", 12, "cla_d2_rega", null),
                    O("Qual é a sua colheita favorita de cuidar?", "Amo abóboras graúdas e mandiocas firmes — dão um orgulho enorme na hora de colher!", 12, "cla_d2_abob", "abobora"),
                    O("Ainda estou expandindo o espaço da horta.", "Cresça aos poucos para não cansar demais — horta bem cuidada vale mais que roça abandonada!", 8, "cla_d2_exp", null)));

            AddTailoredFestival(c, list, "cla",
                "Deixou o regador de lado hoje para festejar?", "Deixei! Até a terra precisa de um dia de música e comemoração!",
                "As flores e frutas da praça vieram dos seus canteiros?", "Boa parte sim! Caprichei na adubação o mês inteiro para esse dia!",
                "Aproveite a festa, Clara!", "Obrigada!! Vamos celebrar a fartura do vale!",
                "Amanhã às {1:00}h começa o(a) {0} na {2}! Já deixei minhas mudas bem regadas hoje para curtir a festa sem preocupação!",
                "Você ajuda a enfeitar a praça com plantas?", "Adoro montar arranjos com folhas verdes e flores frescas para as barracas!",
                "Vai descansar bem amanhã?", "Vou dançar, comer e prosear com todo mundo!",
                "Te vejo amanhã na praça!", "Combinado! Chega com sorriso no rosto!",
                "Faltam {0} dias para o(a) {1} no Dia {2}! Tô torcendo para minhas abóboras madurarem bem a tempo da festa!",
                "Qual é a beleza desse festival?",
                "Você troca sementes com outros moradores na festa?", "Sempre! A Helena e eu vivemos trocando dicas sobre novas variedades!",
                "Vou organizar minhas colheitas antes do Dia " + c.SoonFestivalStartDay + ".", "Ótimo! Assim aproveita tranquilo!",
                "O(a) {0} do Dia {1} foi lindo demais! Hoje cedinho já voltei de bota na lama pra cuidar das mudas!",
                "O clima da festa renovou o ânimo de todo mundo.", "Renovou! Parece até que as plantas acordaram mais bonitas hoje!",
                "Como estão seus canteiros essa semana?", "Crescendo a todo vapor! A terra de Vila Yacanto é abençoada!",
                "Boas colheitas hoje, Clara!", "Para você também! Muita fartura!");

            if (c.HasP32)
                list.Add(N("cla_p32", DialogueCategory.EventosMundo, DialogueInfoValidity.RelacionadaAoJogador, "Colheita Histórica",
                    "Você reconstruiu o P-32 e ainda transformou sua fazenda num jardim produtivo! Eu sabia desde o primeiro dia que você tinha mãos abençoadas para a terra!",
                    O("Suas orientações de plantio me ensinaram muito, Clara!", "Fico emocionada! Ver sua roça tão bonita me enche de alegria!", 14, "cla_p32_ens", null),
                    O("Não vou abandonar meus canteiros aqui em Vila Yacanto.", "Eba!! O vale continua contando com as melhores colheitas!", 12, "cla_p32_fica", null),
                    O("Obrigado pela amizade desde o começo!", "Sempre juntas na lida da terra!", 10, "cla_p32_obg", null), true));
            else if (c.HasBoat)
                list.Add(N("cla_boat", DialogueCategory.EventosMundo, DialogueInfoValidity.RelacionadaAoJogador, "Mudas da Ilha",
                    "Soube que o barco da praia já navega até a Ilha Ancestral! Se encontrar alguma planta ou raiz diferente por lá, me conta como é o solo de lá!",
                    O("Vou observar a vegetação da ilha para você!", "Adoro saber como cada planta se adapta perto do mar!", 12, "cla_boat_veg", null),
                    O("Acho que nada supera a fertilidade aqui do vale.", "Nisso eu concordo de olhos fechados! A nossa terra é única!", 10, "cla_boat_fert", null),
                    O("Volto com novidades agrícolas da travessia!", "Boa viagem e boas descobertas!", 8, "cla_boat_nov", null), true));
            else if (c.HasTemple)
                list.Add(N("cla_temple", DialogueCategory.EventosMundo, DialogueInfoValidity.RelacionadaAoJogador, "Colheitas para o Templo",
                    "Me contaram que você descobriu o templo antigo na floresta oeste! Se os altares pedirem colheitas das quatro estações, capriche no planejamento de cada safra!",
                    O("Preciso mesmo cultivar produtos raros de cada estação.", "Plante logo no Dia 1 de cada virada para dar tempo de colher com folga!", 12, "cla_temp_dia1", "abobora"),
                    O("O solo da minha fazenda ajuda muito na velocidade.", "Aquele terreno perto do P-32 é um verdadeiro presente da natureza!", 10, "cla_temp_solo", null),
                    O("Obrigado pelo apoio, Clara!", "Torcendo muito pelas suas safras!", 8, "cla_temp_obg", null), true));

            if (c.Day == 1 && c.TotalDays > 28)
                list.Add(N("cla_est_" + c.Year + "_" + c.Season, DialogueCategory.ClimaEEstacao, DialogueInfoValidity.Sazonal, "Safra de " + c.Season,
                    string.Format("Dia 1 do(a) {0} — o dia mais importante para quem vive da terra! Já preparou os canteiros para as novas sementes da estação?", c.Season),
                    O("Qual é o maior cuidado na troca de estação?", "Limpe os canteiros cedo, passe na Helena e plante logo para aproveitar todos os 28 dias!", 12, "cla_e_cuid", "abobora"),
                    O("Você usa algum adubo especial nessa virada?", "Resto de folha seca e terra revolvida com calma fazem milagres!", 10, "cla_e_adub", null),
                    O("Vou correr para plantar tudo hoje mesmo!", "Isso aí! Safra abençoada para nós!", 8, "cla_e_corr", null)));
            else if (c.TotalDays >= 4 && c.TotalDays <= 10)
                list.Add(N("cla_w1", DialogueCategory.Cronologia, DialogueInfoValidity.Temporaria, "Semana de Plantio",
                    "Já quase uma semana de lida e seus canteiros estão ficando bem alinhados! Você tem jeito natural para agricultura!",
                    O("Estou gostando muito de ver as plantas crescendo dia a dia.", "Não existe terapia melhor no mundo do que cuidar da terra!", 10, "cla_w1_gost", null),
                    O("Qual cultura você acha mais recompensadora?", "Abóbora, mandioca e milho — alimentam a vila inteira e nunca decepcionam!", 12, "cla_w1_cult", "abobora"),
                    O("Vou continuar ampliando a horta aos poucos.", "Firme e constante! Vai ter colheita de sobra!", 8, "cla_w1_ampl", null)));
            else if (c.TotalDays >= 21)
                list.Add(N("cla_m1", DialogueCategory.Cronologia, DialogueInfoValidity.RelacionadaAoJogador, "Orgulho Rural",
                    "Quando passo perto da sua fazenda hoje e vejo tudo verdinho e produtivo, dá um orgulho danado! Você deu vida nova àquelas terras!",
                    O("Aprender com você fez minha colheita render muito mais.", "A gente aprende junto a cada chuva e cada sol!", 12, "cla_m1_apr", null),
                    O("Vamos trocar receitas de adubo e manejo?", "Com certeza! Agricultores unidos deixam o vale inteiro mais forte!", 10, "cla_m1_troc", null),
                    O("Obrigado por sempre incentivar meu trabalho, Clara!", "Que nunca falte chuva mansa e sol bom para nós!", 8, "cla_m1_obg", null)));

            list.Add(N("cla_int_soil", DialogueCategory.Profissao, DialogueInfoValidity.Permanente, "Manejo do Solo",
                "Estava testando a umidade da terra nos meus canteiros. Quer saber como organizar seus cultivos para colher sem parar o mês inteiro?",
                O("Quero aprender esse escalonamento de plantio!", "Combine sementes de colheita contínua como tomate e milho com cultivos de alto valor — assim sua fazenda produz toda semana!", 14, "cla_int_esc", "abobora", "cla_manejo_solo"),
                O("A Dona Rosa compra seus legumes diretamente?", "Sempre! Ela faz questão de escolher as abóboras e espigas mais bonitas de manhã cedo.", 10, "cla_int_rosa", null),
                O("Vou organizar minha próxima safra desse jeito.", "Vai ver a diferença na cesta de colheita!", 8, "cla_int_org", null), false, "cla_manejo_solo"));

            list.Add(N("cla_daily_watering", DialogueCategory.Cotidiano, DialogueInfoValidity.Permanente, "Rega da Manhã",
                "Adoro regar as mudas logo que o sol nasce, antes de o vento esquentar — a terra absorve cada gotinha com calma!",
                O("Você conversa com as suas plantas enquanto rega?", "Haha, converso sim! E pode acreditar: as abóboras crescem o dobro quando recebem elogio!", 10, "cla_day_conv", "abobora"),
                O("O Wagner já veio analisar a terra dos seus canteiros?", "Já veio com lupa e tudo! Disse que nosso vale tem nutrientes que não existem em lugar nenhum!", 10, "cla_day_wag", null),
                O("Vou voltar para cuidar da minha horta também.", "Ótima colheita hoje!", 6, "cla_day_volt", null)));
        }

        // =====================================================================
        // 7. SEU BENTO — CARPINTEIRO (Sério, caprichoso, guardião das luzes da vila)
        // =====================================================================
        private static void BuildSeuBento(DialogueBuildContext c, List<SocialConversationNode> list)
        {
            if (c.TotalDays == 1)
                list.Add(N("ben_d1", DialogueCategory.Cronologia, DialogueInfoValidity.Temporaria, "Oficina de Carpintaria",
                    "Boa tarde. Ouvi sobre a queda do avião P-32 — ainda bem que saiu inteiro. Sou Seu Bento, carpinteiro da vila. Cuido das construções e dos postes que iluminam nossas ruas à noite.",
                    O("O senhor mesmo acende os postes da vila toda noite?", "Cada um deles. Vila iluminada mantém a paz e afasta criaturas noturnas das casas.", 12, "ben_d1_post", null),
                    O("Que tipos de madeira são mais valorizados na sua oficina?", "Ipê Amarelo, Mogno e Pau-Brasil — madeiras firmes que atravessam gerações sem empenar.", 12, "ben_d1_mad", "madeira_ipe_amarelo"),
                    O("Prazer, Seu Bento. Vou respeitar bem o trabalho da vila.", "Gosto de gente educada e caprichosa. Precisando de carpintaria, procure minha bancada.", 8, "ben_d1_praz", null)));
            else if (c.TotalDays <= 3)
                list.Add(N("ben_d2_3", DialogueCategory.Cronologia, DialogueInfoValidity.Temporaria, "Estrutura e Abrigo",
                    "Nesses primeiros dias, trate de garantir abrigo firme e boa iluminação ao redor da sua fazenda. Obra mal feita dá retrabalho no primeiro temporal.",
                    O("Como escolho madeira boa para construir na fazenda?", "Madeira comum resolve o básico; para obras duradouras, busque toras nobres nas florestas.", 12, "ben_d2_mad", "madeira_ipe_amarelo"),
                    O("O senhor faz móveis e cercas sob medida?", "Faço tudo com encaixe limpo — nada de tábua torta ou prego mal batido!", 10, "ben_d2_mov", null),
                    O("Vou caprichar nas minhas construções, Seu Bento.", "Assim que se fala. Serviço caprichado dura a vida inteira.", 8, "ben_d2_cap", null)));

            AddTailoredFestival(c, list, "ben",
                "Os palcos e barracas ficaram impecáveis hoje, Seu Bento!", "Cada junta conferida no esquadro! Pode dançar em cima que não range uma tábua!",
                "O senhor também vai aproveitar a música na praça?", "Vou ficar ali perto dos postes conferindo a luz e ouvindo uma boa moda!",
                "Parabéns pela estrutura da festa!", "Obrigado! Bom divertimento para você!",
                "Amanhã às {1:00}h abre o(a) {0} na {2}. Passei a semana inteira montando as barracas e reforçando os postes de iluminação.",
                "Deu muito trabalho montar a praça para amanhã?", "Trabalho honesto e bem planejado! O Bastião me ajudou com as ferragens.",
                "A vila fica ainda mais bonita iluminada em dia de festa.", "Uma luz firme na praça aquece o coração de qualquer morador.",
                "Amanhã estarei lá prestigiando seu trabalho!", "Muito bem. Até amanhã na praça!",
                "Faltam {0} dias para o(a) {1} no Dia {2}. Já comecei a serrar as tábuas novas das barracas para nada ficar de última hora.",
                "Qual é a tradição dessa festa?",
                "O senhor precisa de madeira extra para os preparativos?", "Se encontrar toras firmes de Ipê ou madeira seca, sempre têm ótimo destino na oficina!",
                "Estarei na praça no Dia " + c.SoonFestivalStartDay + ".", "Certo. Vai encontrar tudo no prumo!",
                "Encerrado o(a) {0} do Dia {1}, já desmontei as barracas e guardei cada tábua seca para o próximo ano.",
                "Que agilidade para reorganizar a praça!", "Ordem e cuidado evitam desperdício de madeira boa.",
                "O senhor conseguiu descansar um pouco na festa?", "Consegui sim — tomei um caldo quente da Dona Rosa e dei boas risadas.",
                "Bom serviço na carpintaria hoje, Seu Bento!", "Obrigado. Bom trabalho para você também!");

            if (c.HasP32)
                list.Add(N("ben_p32", DialogueCategory.EventosMundo, DialogueInfoValidity.RelacionadaAoJogador, "Obra de Arte",
                    "Passei perto da fazenda e vi o avião P-32 restaurado. Como carpinteiro, entendo de estrutura — aquilo ali é trabalho de perfeição absoluta. Meus parabéns.",
                    O("Vindo de alguém exigente como o senhor, é o maior elogio!", "Eu só elogio o que realmente merece. Você fez um serviço impecável!", 14, "ben_p32_el", null),
                    O("Aprendi a ter paciência e capricho observando a vila.", "Capricho nunca sai de moda. Vila Yacanto se orgulha de você.", 12, "ben_p32_cap", null),
                    O("Obrigado por manter nossa vila segura e iluminada, Seu Bento.", "Cumprirei esse dever enquanto tiver força nos braços!", 10, "ben_p32_obg", null), true));
            else if (c.HasBoat)
                list.Add(N("ben_boat", DialogueCategory.EventosMundo, DialogueInfoValidity.RelacionadaAoJogador, "Madeira do Casco",
                    "Fui até a praia conferir o barco restaurado! As tábuas do casco estão vedadas com perfeição — nem uma gota de água entra ali!",
                    O("O senhor aprova a estrutura para navegar até a ilha?", "Aprovo com nota dez! Madeira ancestral bem tratada aguenta qualquer maré.", 12, "ben_boat_apr", "madeira_ancestral"),
                    O("Se precisar de algum reparo no píer, eu ajudo com a madeira.", "Boa iniciativa! Manutenção preventiva evita dor de cabeça.", 10, "ben_boat_pier", null),
                    O("Obrigado pela inspeção, Seu Bento!", "Navegue firme e volte sempre em segurança!", 8, "ben_boat_obg", null), true));
            else if (c.HasTemple)
                list.Add(N("ben_temple", DialogueCategory.EventosMundo, DialogueInfoValidity.RelacionadaAoJogador, "Arquitetura Antiga",
                    "Ouvi falar da estrutura monumental que você encontrou na floresta oeste. Como construtor, fico admirado com obras que resistem a séculos de chuva e raiz.",
                    O("Há madeiras antigas muito resistentes naquela floresta.", "Se encontrar Madeira Ancestral, trate como relíquia — não existe igual para carpintaria fina!", 12, "ben_temp_mad", "madeira_ancestral"),
                    O("O alinhamento das escadas e dos altares é impressionante.", "Quem ergueu aquilo dominava o esquadro e o respeito pela natureza.", 10, "ben_temp_esq", null),
                    O("Vou observar cada detalhe com cuidado lá.", "Faça isso! Sempre há o que aprender com os mestres antigos.", 8, "ben_temp_obs", null), true));

            if (c.Day == 1 && c.TotalDays > 28)
                list.Add(N("ben_est_" + c.Year + "_" + c.Season, DialogueCategory.ClimaEEstacao, DialogueInfoValidity.Sazonal, "Manutenção de " + c.Season,
                    string.Format("Chegou o(a) {0}. Todo primeiro dia de estação eu reviso os telhados, cercas e lanternas da vila para o tempo não pegar ninguém desprevenido.", c.Season),
                    O("Alguma dica para proteger minhas construções nessa estação?", "Mantenha tochas acesas ao redor da fazenda e revise seus estoques de madeira seca.", 12, "ben_e_prot", null),
                    O("O senhor trabalha sozinho na carpintaria?", "Trabalho no meu ritmo, mas sempre troco boas toras com o Seu Antônio e ferragens com o Bastião.", 10, "ben_e_parc", null),
                    O("Vou revisar minha fazenda hoje mesmo.", "Prevenção é sinal de sabedoria.", 8, "ben_e_rev", null)));
            else if (c.TotalDays >= 4 && c.TotalDays <= 10)
                list.Add(N("ben_w1", DialogueCategory.Cronologia, DialogueInfoValidity.Temporaria, "Luzes da Primeira Semana",
                    "Uma semana se passou e noto que você já respeita o cair da noite por aqui. Acender as luzes cedo mantém a vila inteira em paz.",
                    O("O Seu Antônio elogiou muito o cuidado do senhor com os postes.", "Antônio é homem de boa palavra. Ele protege a mata, eu protejo as ruas.", 12, "ben_w1_ant", null),
                    O("Qual madeira o senhor mais gosta de trabalhar?", "Ipê Amarelo — duro na serra, mas fica com acabamento de ouro!", 12, "ben_w1_ipe", "madeira_ipe_amarelo"),
                    O("Obrigado por zelar pela segurança da vila.", "É meu dever e meu orgulho.", 8, "ben_w1_obg", null)));
            else if (c.TotalDays >= 21)
                list.Add(N("ben_m1", DialogueCategory.Cronologia, DialogueInfoValidity.RelacionadaAoJogador, "Respeito do Carpinteiro",
                    "Não sou homem de muitos discursos, mas quero dizer uma coisa: você tem capricho no que faz. Vila Yacanto ficou mais forte com você aqui.",
                    O("Fico honrado com suas palavras, Seu Bento.", "Falo apenas a verdade que vejo todo dia na minha ronda.", 12, "ben_m1_honra", null),
                    O("Se precisar de madeira nobre para a vila, pode pedir.", "Agradeço! Uma tora firme de Ipê ou Mogno sempre é bem-vinda na bancada.", 10, "ben_m1_mad", "madeira_ipe_amarelo"),
                    O("Seguimos mantendo o vale firme e iluminado!", "Com certeza. Conte sempre com a minha oficina.", 8, "ben_m1_seg", null)));

            list.Add(N("ben_int_woodcraft", DialogueCategory.Profissao, DialogueInfoValidity.Permanente, "Escolha de Madeira",
                "Passe a mão nessa tábua aplainada. Quer saber como escolher a melhor madeira antes de erguer cercas ou ampliar sua morada?",
                O("Quero aprender seus critérios de carpintaria, Seu Bento!", "Observe os veios retos e evite madeira úmida; para obras nobres, guarde sempre Ipê Amarelo, Mogno e Pau-Brasil!", 14, "ben_int_crit", "madeira_ipe_amarelo", "ben_criterio_madeira"),
                O("Por que o senhor faz tanta questão de acender os postes pessoalmente?", "Porque cada chama acesa lembra aos moradores que ninguém está sozinho quando a noite cai.", 12, "ben_int_luz", null),
                O("Vou aplicar esse cuidado nas minhas construções.", "Muito bem. Obra firme é obra tranquila.", 8, "ben_int_apl", null), false, "ben_criterio_madeira"));

            list.Add(N("ben_daily_sawdust", DialogueCategory.Cotidiano, DialogueInfoValidity.Permanente, "Cheiro de Serragem",
                "Nada traz mais sossego do que varrer serragem fresca de Ipê depois de terminar uma porta no esquadro certo.",
                O("O senhor guarda ferramentas antigas de carpintaria?", "Meu formão principal tem mais de trinta anos e ainda corta madeira como manteiga!", 10, "ben_day_form", null),
                O("O Tiago aproveita as aparas da sua oficina?", "Cada pedacinho de cedro que sobra vira base para as esculturas dele — nada vai pro lixo.", 10, "ben_day_tiag", "madeira_ipe_amarelo"),
                O("Bom trabalho na bancada hoje, Seu Bento.", "Obrigado. Siga com capricho nas suas tarefas.", 6, "ben_day_bom", null)));
        }

        // =====================================================================
        // 8. DONA ROSA — COZINHEIRA DA VILA (Maternal, fogão a lenha, tradicional — distinta da Lanita!)
        // =====================================================================
        private static void BuildDonaRosa(DialogueBuildContext c, List<SocialConversationNode> list)
        {
            if (c.TotalDays == 1)
                list.Add(N("ros_d1", DialogueCategory.Cronologia, DialogueInfoValidity.Temporaria, "Fogão a Lenha",
                    "Ô meu bem, então você é quem sobreviveu àquele susto do avião P-32! Venha cá, sou a Dona Rosa — enquanto a Lanita inventa delícias amazônicas novas, eu mantenho aceso o fogão a lenha com comida de vó!",
                    O("Que acolhimento gostoso, Dona Rosa! Obrigado!", "Imagina, filho! Barriga vazia não pensa direito — sempre tem broa e café quentinho aqui!", 12, "ros_d1_acolh", null),
                    O("O que a senhora costuma assar no fogão a lenha?", "Bolo de fubá, milho assado, pão caseiro com ovo caipira e caldo grosso para noite fria!", 12, "ros_d1_forno", "milho"),
                    O("Assim que tiver milho e ovos na fazenda, passo aqui.", "Ai que maravilha! Ovo caipira fresco faz qualquer massa crescer linda!", 10, "ros_d1_ovos", "ovo_comum")));
            else if (c.TotalDays <= 3)
                list.Add(N("ros_d2_3", DialogueCategory.Cronologia, DialogueInfoValidity.Temporaria, "Cuidado de Vó",
                    "Já tomou café da manhã direito hoje, meu bem? Nesses primeiros dias você trabalha tanto que esquece de cuidar da alimentação!",
                    O("Estou me virando bem, mas sinto falta de um prato caseiro.", "Pois passe sempre por aqui! Uma tigela quente devolve a força num instante!", 12, "ros_d2_prato", null),
                    O("A senhora e a Lanita trocam muitas receitas?", "Troco demais! Eu ensino os segredos do forno a lenha e ela me mostra temperos novos da floresta!", 10, "ros_d2_lanita", null),
                    O("Prometo não pular nenhuma refeição, Dona Rosa!", "Isso mesmo! Quero ver você forte e corado!", 8, "ros_d2_prom", null)));

            AddTailoredFestival(c, list, "ros",
                "O cheiro das suas broas está irresistível na praça hoje!", "Tirei do forno cedinho, meu bem! Pegue um pedaço bem quentinho!",
                "A vila inteira se reúne em volta da sua mesa na festa!", "Não há felicidade maior do que ver todo mundo comendo e rindo junto!",
                "Boa festa, Dona Rosa!", "Para você também, querido! Aproveite cada minutinho!",
                "Amanhã às {1:00}h começa o(a) {0} na {2} e meu fogão a lenha não apagou desde ontem! Estou assando fornadas para a vila inteira!",
                "Posso ajudar a carregar as travessas amanhã?", "Ai que gentileza! O Bastião e você são meus ajudantes de ouro!",
                "Qual quitute tradicional não pode faltar amanhã?", "Bolo de milho quentinho e caldo temperado — tradição pura de Vila Yacanto!",
                "Vou passar cedo na sua barraca amanhã!", "Guardo o primeiro pedaço para você!",
                "Faltam {0} dias para o(a) {1} no Dia {2}! Já estou separando os ovos caipiras e o milho mais docinho!",
                "Como a vila celebra esse dia?",
                "Se eu colher milho ou mandioca, posso trazer para a senhora?", "Pode trazer, meu bem! Quanto mais fresco, mais gostosa fica a festa!",
                "Nos vemos sem falta no Dia " + c.SoonFestivalStartDay + "!", "Vou esperar você com a mesa posta!",
                "Ai que festa abençoada foi o(a) {0} do Dia {1}! Até o Seu Bento repetiu minha broa duas vezes!",
                "A comida da senhora une a vila inteira!", "Cozinhar com carinho é meu jeito de abraçar cada morador!",
                "Hoje a senhora vai descansar um pouco do forno?", "Vou só fazer um café coado e prosear na varanda!",
                "Bom descanso, Dona Rosa!", "Obrigada, querido! Volte sempre!");

            if (c.HasP32)
                list.Add(N("ros_p32", DialogueCategory.EventosMundo, DialogueInfoValidity.RelacionadaAoJogador, "Alegria de Mãe",
                    "Meu coração quase explodiu de alegria quando vi o avião P-32 restaurado! Você venceu tanta coisa desde que chegou... mas saiba que sempre terá prato quente esperando aqui!",
                    O("A senhora me fez sentir em família desde o primeiro dia.", "E você é da família de Vila Yacanto agora, meu bem!", 14, "ros_p32_fam", null),
                    O("Não vou embora sem comer mais uma fornada de broa!", "Haha, então já vou acender a lenha agora mesmo!", 12, "ros_p32_broa", "milho"),
                    O("Muito obrigado por todo o carinho, Dona Rosa!", "Deus abençoe seus caminhos sempre!", 10, "ros_p32_obg", null), true));
            else if (c.HasBoat)
                list.Add(N("ros_boat", DialogueCategory.EventosMundo, DialogueInfoValidity.RelacionadaAoJogador, "Marmita de Viagem",
                    "Soube que você vai cruzar o mar no barco restaurado até a Ilha Ancestral! Leve comida bem embrulhada, viu? Vento do mar abre um apetite danado!",
                    O("Pode deixar, vou levar suprimentos quentinhos!", "Isso mesmo! Assim eu fico tranquila enquanto você navega!", 12, "ros_boat_sup", null),
                    O("O Velho Mateus me deu ótimas dicas de maré.", "Ele entende do mar como eu entendo do forno! Ouça os conselhos dele!", 10, "ros_boat_mat", null),
                    O("Volto logo para contar o que vi na ilha!", "Vá com cuidado e volte em paz!", 8, "ros_boat_volt", null), true));
            else if (c.HasTemple)
                list.Add(N("ros_temple", DialogueCategory.EventosMundo, DialogueInfoValidity.RelacionadaAoJogador, "Lendas da Roça",
                    "Então aquelas histórias que os antigos contavam sobre um templo depois da mata oeste eram verdadeiras! Cuide-se bem por lá, meu bem — lugar antigo pede respeito.",
                    O("Os altares pedem colheitas e pratos tradicionais do vale.", "Se precisar de dicas de comida caseira bem feita, meu fogão está às ordens!", 12, "ros_temp_prat", null),
                    O("Estou sempre preparado e bem alimentado antes de ir.", "Assim fico sossegada! Força e sabedoria para você!", 10, "ros_temp_prep", null),
                    O("Obrigado pela preocupação, Dona Rosa!", "Sempre estarei torcendo por você!", 8, "ros_temp_obg", null), true));

            if (c.Day == 1 && c.TotalDays > 28)
                list.Add(N("ros_est_" + c.Year + "_" + c.Season, DialogueCategory.ClimaEEstacao, DialogueInfoValidity.Sazonal, "Fornada de " + c.Season,
                    string.Format("Bem-vindo ao(à) {0}, querido! Quando a estação vira, eu limpo o forno a lenha e preparo as receitas que aquecem ou refrescam conforme o tempo.", c.Season),
                    O("O que a senhora recomenda cozinhar no(a) " + c.Season + "?", "Aproveite o milho, a mandioca e os ovos fresquinhos — comida simples e nutritiva nunca falha!", 12, "ros_e_rec", "milho"),
                    O("A Clara já passou trazendo colheitas da nova estação?", "Passou cedinho! Aquela moça tem mão de fada para a horta!", 10, "ros_e_clara", null),
                    O("Vou passar sempre para sentir o cheiro do seu forno!", "As portas estão sempre abertas!", 8, "ros_e_forno", null)));
            else if (c.TotalDays >= 4 && c.TotalDays <= 10)
                list.Add(N("ros_w1", DialogueCategory.Cronologia, DialogueInfoValidity.Temporaria, "Primeira Semana Caseira",
                    "Já faz quase uma semana que você chegou e já parece bem mais descansado! A comida da roça e o ar puro do vale fazem milagre, né?",
                    O("O clima acolhedor daqui me conquistou rápido.", "Aqui ninguém passa aperto sozinho — todo mundo reparte o que tem.", 10, "ros_w1_acolh", null),
                    O("A senhora sempre cozinha para os trabalhadores da vila?", "Sempre! Seu Bento e Bastião passam todo fim de tarde atrás de um café com broa.", 10, "ros_w1_trab", null),
                    O("Obrigado por cuidar tão bem de todo mundo!", "Cuidar dos outros é o que mantém meu coração jovem!", 8, "ros_w1_obg", null)));
            else if (c.TotalDays >= 21)
                list.Add(N("ros_m1", DialogueCategory.Cronologia, DialogueInfoValidity.RelacionadaAoJogador, "Aconchego da Vila",
                    "Faz tanto tempo que te vejo passar pela minha janela que já sei até o horário que você volta da fazenda! Você já é de casa, meu bem!",
                    O("Adoro parar para prosear com a senhora, Dona Rosa.", "E eu adoro ouvir suas novidades enquanto mexo a panela!", 12, "ros_m1_pros", null),
                    O("Qual ingrediente faz a senhora mais feliz de receber?", "Milho colhido na hora, mandioca macia e ovos caipiras — com isso faço festa!", 10, "ros_m1_ing", "milho"),
                    O("Que nunca falte lenha boa no seu fogão!", "Amém, meu bem! E saúde para nós todos!", 8, "ros_m1_lenha", null)));

            list.Add(N("ros_int_woodstove", DialogueCategory.Profissao, DialogueInfoValidity.Permanente, "Segredo do Fogão a Lenha",
                "Sente o cheirinho dessa massa assando devagar? Quer saber o segredo da comida tradicional que sustenta o dia inteiro na roça?",
                O("Quero aprender com a senhora, Dona Rosa!", "Paciência no fogo brando e ingredientes da própria terra: milho, mandioca e ovo fresco dão um vigor que nenhuma pressa substitui!", 14, "ros_int_seg", "milho", "ros_segredo_forno"),
                O("A senhora já pensou em escrever um livro de receitas?", "Minhas receitas moram na minha cabeça e nas mãos de quem senta comigo para aprender!", 10, "ros_int_livro", null),
                O("Vou trazer ingredientes fresquinhos da fazenda para a senhora!", "Vou adorar, meu bem! Muito obrigada!", 8, "ros_int_traz", null), false, "ros_segredo_forno"));

            list.Add(N("ros_daily_porch", DialogueCategory.Cotidiano, DialogueInfoValidity.Permanente, "Café na Varanda",
                "Passei um café novo enquanto o pão crescia na tigela. Gosto de ficar olhando o movimento manso da vila pela janela da cozinha.",
                O("A senhora sempre sabe de tudo o que acontece na praça!", "Haha, quem fica na janela com bule de café vê cada sorriso e cada correria do Ytalo!", 10, "ros_day_jan", null),
                O("Qual pão ou bolo a senhora vai assar hoje?", "Broa de milho macia com ovo caipira — se sobrar um pedaço, guardo para você!", 10, "ros_day_broa", "milho"),
                O("Obrigado pela simpatia, Dona Rosa!", "Vá com Deus, meu bem! Volte sempre!", 6, "ros_day_obg", null)));
        }

        // =====================================================================
        // 9. TIAGO — ARTESÃO (Criativo, sonhador, cerâmica/argila/conchas — distinto da Elisa!)
        // =====================================================================
        private static void BuildTiago(DialogueBuildContext c, List<SocialConversationNode> list)
        {
            if (c.TotalDays == 1)
                list.Add(N("tia_d1", DialogueCategory.Cronologia, DialogueInfoValidity.Temporaria, "Ateliê de Cerâmica",
                    "Oi! Então você é o sobrevivente do P-32! Sou Tiago, artesão aqui da vila — moldo vasos de argila, esculturas de madeira e peças com conchas e penas da região.",
                    O("Que trabalho legal! Você cria peças decorativas para a vila?", "Sim! Faço cerâmica utilitária, esculturas e adereços para as casas e festivais!", 12, "tia_d1_pecas", null),
                    O("Que materiais você mais procura na natureza?", "Argila boa da margem do rio, conchas inteiras da praia e penas caídas na floresta!", 12, "tia_d1_mat", "argila"),
                    O("Vou visitar seu ateliê quando estiver mais instalado.", "Aparece lá! O torno de cerâmica tá quase sempre girando!", 8, "tia_d1_vis", null)));
            else if (c.TotalDays <= 3)
                list.Add(N("tia_d2_3", DialogueCategory.Cronologia, DialogueInfoValidity.Temporaria, "Mãos na Argila",
                    "E aí, como estão os primeiros dias? Se achar argila ou conchas bonitas andando pelo vale, não joga fora — nas mãos certas vira obra de arte!",
                    O("Você e a Elisa trabalham juntos em projetos artísticos?", "Bastante! Ela domina desenho e pigmento, eu cuido da cerâmica e das esculturas — a gente se complementa!", 12, "tia_d2_elisa", null),
                    O("É difícil modelar vasos de argila?", "O segredo é centralizar o barro com calma; se apressar a mão, o vaso entorta na hora!", 10, "tia_d2_barro", "argila"),
                    O("Vou guardar as conchas e argila que encontrar.", "Valeu demais! Depois te mostro o que criei com elas!", 8, "tia_d2_guard", "concha")));

            AddTailoredFestival(c, list, "tia",
                "Suas esculturas e vasos deixaram a praça linda hoje!", "Haha, valeu! Passei a semana queimando cerâmica para cada barraca ter uma peça única!",
                "Você também vai participar das atividades da festa?", "Vou sim! Adoro observar o movimento das pessoas para esculpir novas poses!",
                "Parabéns pelo artesanato, Tiago!", "Obrigadão! Curte muito a festa!",
                "Amanhã às {1:00}h começa o(a) {0} na {2}! Acabei de tirar do forno as últimas luminárias de barro para enfeitar a praça!",
                "Luminárias de barro devem ficar lindas à noite!", "A luz das velas atravessando os recortes na argila cria desenhos incríveis no chão!",
                "Você e a Elisa combinaram a decoração juntos?", "Combinamos tudo! Vai ser a praça mais bonita do ano!",
                "Vou chegar cedo para ver suas peças amanhã!", "Te espero lá! Vai ficar demais!",
                "Faltam {0} dias para o(a) {1} no Dia {2}! Meu ateliê tá cheio de barro fresco secando para a exposição da praça!",
                "Como costuma ser essa comemoração?",
                "Se eu achar argila ou penas, ajudo no seu prazo?", "Ajuda demais!! Quanto mais material natural, mais criativas ficam as peças!",
                "Vou prestigiar seu trabalho no Dia " + c.SoonFestivalStartDay + "!", "Show! Muito obrigado pelo apoio!",
                "O(a) {0} do Dia {1} me deu ideias para dez esculturas novas! Já voltei para o torno cheio de inspiração!",
                "Todo mundo elogiou suas peças na praça!", "Que alegria ouvir isso! Trabalhar com as mãos vale cada segundo!",
                "O que você vai esculpir agora?", "Quero tentar uma peça inspirada nas águas do rio e nas aves do vale!",
                "Boa criação no ateliê, Tiago!", "Valeu!! Aparece lá quando quiser!");

            if (c.HasP32)
                list.Add(N("tia_p32", DialogueCategory.EventosMundo, DialogueInfoValidity.RelacionadaAoJogador, "Miniatura do P-32",
                    "Cara, eu esculpi uma miniatura em madeira e argila do seu avião P-32 restaurado! Nunca pensei que ia homenagear uma história tão épica aqui na vila!",
                    O("Sério?! Quero muito ver essa escultura!", "Ficou com cada detalhe das asas! É uma lembrança eterna da sua jornada!", 14, "tia_p32_ver", null),
                    O("Você transforma momentos da vila em arte viva, Tiago.", "A arte existe para não deixar as grandes histórias caírem no esquecimento!", 12, "tia_p32_arte", null),
                    O("Obrigado por essa homenagem incrível!", "Você merece, amigo!", 10, "tia_p32_obg", null), true));
            else if (c.HasBoat)
                list.Add(N("tia_boat", DialogueCategory.EventosMundo, DialogueInfoValidity.RelacionadaAoJogador, "Conchas da Ilha",
                    "Soube que o barco da praia tá indo até a Ilha Ancestral! Se encontrar conchas raras ou madeira moldada pelo mar por lá, traz pro ateliê que vira escultura!",
                    O("Vou procurar conchas bonitas na areia da ilha!", "Conchas intactas dão um acabamento maravilhoso nos meus mosaicos!", 12, "tia_boat_conc", "concha"),
                    O("Você já esculpiu algum barco em miniatura?", "Já fiz um para o Velho Mateus — ele guardou na prateleira principal da casa dele!", 10, "tia_boat_mat", null),
                    O("Volto com novidades artísticas da ilha!", "Boa travessia e olho atento na areia!", 8, "tia_boat_nov", null), true));
            else if (c.HasTemple)
                list.Add(N("tia_temple", DialogueCategory.EventosMundo, DialogueInfoValidity.RelacionadaAoJogador, "Esculturas Antigas",
                    "Você descobriu mesmo um templo esculpido na mata oeste?! Como artesão, só de imaginar aqueles relevos de pedra antigos já me arrepio todo!",
                    O("Os altares têm figuras esculpidas em pedra com enorme detalhe.", "Quanta técnica sem nenhuma ferramenta moderna... uma aula de escultura!", 12, "tia_temp_esc", null),
                    O("Você consegue criar peças inspiradas na natureza daqui?", "Sim! Sempre busco harmonia entre o barro, a madeira e as formas da floresta.", 10, "tia_temp_harm", "argila"),
                    O("Vou continuar explorando e depois te descrevo mais detalhes.", "Vou ouvir tudo com bloco de esboços na mão!", 8, "tia_temp_det", null), true));

            if (c.Day == 1 && c.TotalDays > 28)
                list.Add(N("tia_est_" + c.Year + "_" + c.Season, DialogueCategory.ClimaEEstacao, DialogueInfoValidity.Sazonal, "Coleção de " + c.Season,
                    string.Format("Virou pro(a) {0}! Cada estação eu lanço uma série nova de cerâmicas com as texturas das folhas e sementes que caem no vale!", c.Season),
                    O("Como você passa a textura das folhas para o barro?", "Pressiono a folha fresca na argila úmida antes da queima — fica um relevo perfeito!", 12, "tia_e_text", "argila"),
                    O("A Helena expõe suas peças no armazém?", "Às vezes! E o Zé Viajante adora levar meus vasos para mostrar em outras vilas!", 10, "tia_e_hel", null),
                    O("Sucesso na nova coleção, Tiago!", "Valeu!! Passa no ateliê pra conferir!", 8, "tia_e_suc", null)));
            else if (c.TotalDays >= 4 && c.TotalDays <= 10)
                list.Add(N("tia_w1", DialogueCategory.Cronologia, DialogueInfoValidity.Temporaria, "Semana no Ateliê",
                    "Primeira semana passando rápido, né? Eu adoro ver gente nova circulando pela praça — traz ideias frescas pro meu ateliê!",
                    O("Qual material você mais gosta de moldar?", "Argila fina da beira do rio combinada com conchas e fibras naturais!", 12, "tia_w1_arg", "argila"),
                    O("Você aprendeu cerâmica sozinho?", "Comecei brincando com barro quando criança e nunca mais parei de aperfeiçoar o forno!", 10, "tia_w1_apr", null),
                    O("Bom trabalho nas suas peças hoje!", "Valeu! Mãos no barro e mente criativa!", 8, "tia_w1_bom", null)));
            else if (c.TotalDays >= 21)
                list.Add(N("tia_m1", DialogueCategory.Cronologia, DialogueInfoValidity.RelacionadaAoJogador, "Amigo do Ateliê",
                    "Sabe, desde que você se estabeleceu aqui, meu ateliê ficou bem mais movimentado. Gosto demais quando você passa para conversar sobre texturas e achados do vale!",
                    O("Admiro a dedicação que você coloca em cada peça.", "Quando a gente ama o que faz, cada detalhe importa!", 12, "tia_m1_ded", null),
                    O("Ainda quero decorar minha casa com suas cerâmicas!", "Pode deixar que faço um vaso exclusivo sob medida para você!", 12, "tia_m1_vaso", "argila"),
                    O("Seguimos criando coisas boas por aqui, Tiago!", "Sempre! O vale é nossa maior inspiração!", 8, "tia_m1_seg", null)));

            list.Add(N("tia_int_clay", DialogueCategory.Profissao, DialogueInfoValidity.Permanente, "Oficina de Argila",
                "Olha a maciez dessa argila que colhi cedo! Quer saber como reconhecer materiais naturais de primeira para artesanato?",
                O("Quero sim! Me conta o que observar na coleta!", "Argila boa molda sem rachar; conchas inteiras sem trinca e penas firmes rendem peças que duram gerações!", 14, "tia_int_col", "argila", "tia_tecnica_argila"),
                O("Você usa madeira do Seu Bento nas bases das esculturas?", "Uso as sobras de cedro e ipê que ele separa pra mim — nada se desperdiça aqui!", 10, "tia_int_bento", null),
                O("Vou ficar de olho nesses materiais nas minhas caminhadas.", "Show! Qualquer achado bonito, traz pro ateliê!", 8, "tia_int_olho", null), false, "tia_tecnica_argila"));

            list.Add(N("tia_daily_kiln", DialogueCategory.Cotidiano, DialogueInfoValidity.Permanente, "Forno de Cerâmica",
                "Acabei de abrir o forno de barro e nenhum vaso rachou na queima! Dia assim deixa qualquer artesão sorrindo à toa!",
                O("Quanto tempo leva para queimar uma peça de cerâmica?", "Horas de fogo controlado — se esfriar rápido demais, a argila estala toda!", 10, "tia_day_queim", "argila"),
                O("O que você gosta de esculpir nos momentos livres?", "Pássaros da floresta e conchas espirais inspiradas na praia da enseada!", 10, "tia_day_esc", "concha"),
                O("Parabéns pelas peças novas, Tiago!", "Valeu!! Depois passa no ateliê pra escolher uma!", 6, "tia_day_par", null)));
        }

        // =====================================================================
        // 10. ZÉ VIAJANTE — COMERCIANTE AMBULANTE (Falante, rotas, raridades)
        // =====================================================================
        private static void BuildZeViajante(DialogueBuildContext c, List<SocialConversationNode> list)
        {
            if (c.TotalDays == 1)
                list.Add(N("ze_d1", DialogueCategory.Cronologia, DialogueInfoValidity.Temporaria, "Rota do Comerciante",
                    "Opa, opa!! Então você é a grande notícia da semana — o sobrevivente do avião P-32! Sou o Zé Viajante! Rodo estradas e feiras atrás de mercadorias raras e boas histórias!",
                    O("Você traz itens de fora de Vila Yacanto?", "Trago novidades, curiosidades e compro raridades que ninguém mais encontra fácil!", 12, "ze_d1_nov", null),
                    O("O que faz mais sucesso nas suas rotas comerciais?", "Ouro da serra, cacau fino, peixes gigantes e essências misteriosas da floresta!", 12, "ze_d1_suc", "cacau"),
                    O("Prazer, Zé! Quando achar algo raro, falo com você.", "Negócio fechado! Olho vivo nas trilhas!", 8, "ze_d1_neg", null)));
            else if (c.TotalDays <= 3)
                list.Add(N("ze_d2_3", DialogueCategory.Cronologia, DialogueInfoValidity.Temporaria, "Faro para Negócios",
                    "E aí, companheiro! Já descobriu o que vale ouro por estas bandas nesses primeiros dias? Quem observa bem a floresta e o rio nunca fica de bolso vazio!",
                    O("Você concorre com o armazém da Helena?", "Que nada! A Helena cuida das sementes e do dia a dia; eu foco em curiosidades e rotas distantes!", 10, "ze_d2_hel", null),
                    O("Qual foi o item mais maluco que já passou pela sua carroça?", "Uma pedra que brilhava no escuro vinda do norte — vendi em cinco minutos na feira seguinte!", 12, "ze_d2_mal", "obsidiana"),
                    O("Vou ficar de olho em raridades para negociarmos.", "É assim que se pensa! Boas trocas vêm aí!", 8, "ze_d2_rar", null)));

            AddTailoredFestival(c, list, "ze",
                "Você não perde uma festa da vila para fazer negócios, né?", "Haha, hoje nem tô cobrando nada — vim mesmo é curtir a música e a fartura da praça!",
                "Já encontrou alguma novidade boa pelas barracas?", "Os vasos do Tiago e os doces da Lanita fariam fila em qualquer cidade grande!",
                "Boa festa, Zé Viajante!", "Valeu, patrão! Saúde e prosperidade!",
                "Amanhã às {1:00}h começa o(a) {0} na {2}! Atrasei minha saída na estrada só para não perder essa comemoração!",
                "As festas de Vila Yacanto são famosas fora daqui?", "Quem conhece não esquece! Tem uma alegria verdadeira que cidade grande perdeu!",
                "Vai contar novidades das estradas amanhã?", "Vou sim! Tenho causo novo de três vilarejos diferentes!",
                "Te encontro na praça amanhã, Zé!", "Combinado! Chega lá pra gente prosear!",
                "Faltam {0} dias para o(a) {1} no Dia {2}! Já ajustei meu roteiro de viagem para estar estacionado aqui na praça!",
                "Como é o movimento nesse festival?",
                "Você traz alguma mercadoria temática para a festa?", "Sempre separo umas curiosidades especiais para animar o pessoal!",
                "Nos vemos no Dia " + c.SoonFestivalStartDay + "!", "Fechadíssimo! Até lá!",
                "O(a) {0} do Dia {1} foi espetacular! Agora já tô arrumando as malas e conferindo o estoque para as próximas rotas!",
                "Já vai pegar a estrada de novo?", "Só umas voltas curtas — sempre volto para Vila Yacanto porque aqui tem o melhor pessoal!",
                "Conseguiu boas trocas durante a semana?", "Ótimas! E o astral da festa deu sorte nos negócios!",
                "Boas viagens e bons negócios, Zé!", "Valeu!! Se achar raridade, guarda pra mim!");

            if (c.HasP32)
                list.Add(N("ze_p32", DialogueCategory.EventosMundo, DialogueInfoValidity.RelacionadaAoJogador, "Lenda das Estradas",
                    "OPA!! Você restaurou o avião P-32!! Sabe o que isso significa? A história de Vila Yacanto e do piloto que venceu a floresta vai correr todas as estradas do país!",
                    O("Só não conta onde ficam todos os segredos da mata, hein!", "Haha, boca fechada nos segredos! Só conto a parte épica da sua conquista!", 14, "ze_p32_segr", null),
                    O("Foi bom ter um comerciante animado por perto nessa jornada.", "O prazer foi todo meu! Você é cliente cinco estrelas!", 12, "ze_p32_cli", null),
                    O("Bons ventos nas suas rotas, Zé!", "E bons voos para você, lenda!", 10, "ze_p32_obg", null), true));
            else if (c.HasBoat)
                list.Add(N("ze_boat", DialogueCategory.EventosMundo, DialogueInfoValidity.RelacionadaAoJogador, "Rota da Ilha",
                    "OUVI DIZER que o barco da praia tá navegando pra Ilha Ancestral!! Rapaz, mercadoria de ilha isolada tem valor incalculável nas minhas rotas!",
                    O("Se eu encontrar raridades por lá, te mostro primeiro!", "ISSO SIM é parceria comercial de respeito! Olho aberto em tudo que brilhar!", 12, "ze_boat_prim", "minerio_ouro"),
                    O("Primeiro vou explorar pensando na preservação da ilha.", "Certíssimo! O Wagner ia me puxar a orelha se eu falasse diferente!", 10, "ze_boat_pres", null),
                    O("Depois te conto as novidades de lá!", "Fico no aguardo! Boa navegação!", 8, "ze_boat_not", null), true));
            else if (c.HasTemple)
                list.Add(N("ze_temple", DialogueCategory.EventosMundo, DialogueInfoValidity.RelacionadaAoJogador, "Rumores do Templo",
                    "Então as histórias de estrada sobre um templo escondido além da floresta oeste eram reais?! Você tem mais faro para descobertas do que eu para negócios!",
                    O("O templo não é lugar de comércio, é um santuário antigo.", "Respeito total! Nem tudo no mundo tem preço — algumas coisas têm história!", 12, "ze_temp_sant", null),
                    O("Os altares pedem recursos de todas as estações do vale.", "Olha aí! Se precisar trocar informação sobre onde achar raridades, fala comigo!", 10, "ze_temp_info", "cacau"),
                    O("Vou investigar cada altar com respeito.", "Boa sorte nessa missão gigante!", 8, "ze_temp_resp", null), true));

            if (c.Day == 1 && c.TotalDays > 28)
                list.Add(N("ze_est_" + c.Year + "_" + c.Season, DialogueCategory.ClimaEEstacao, DialogueInfoValidity.Sazonal, "Cotação de " + c.Season,
                    string.Format("Chegou o(a) {0} e a demanda nas estradas já mudou! Todo início de estação eu renovo minha lista de curiosidades procuradas.", c.Season),
                    O("O que está mais valorizado nesta temporada?", "Cacau fino, ouro da mina e peixes raros da estação — sempre chamam atenção!", 12, "ze_e_val", "cacau"),
                    O("As estradas ficam boas para viajar nesse clima?", "A gente dá um jeito! Comerciante experiente conhece cada atalho seco!", 10, "ze_e_estr", null),
                    O("Boas rotas neste(a) " + c.Season + ", Zé!", "Igualmente! Bolso cheio e aventura boa!", 8, "ze_e_boas", null)));
            else if (c.TotalDays >= 4 && c.TotalDays <= 10)
                list.Add(N("ze_w1", DialogueCategory.Cronologia, DialogueInfoValidity.Temporaria, "Primeira Semana de Trocas",
                    "Uma semana aqui e já vi que você tem tino para administrar recursos! Sabe guardar o que precisa e negociar o que sobra.",
                    O("Você já conheceu o Luan nas suas viagens?", "Opa! Eu e o Luan já cruzamos estrada lá no norte antes mesmo de ele estacionar aqui!", 12, "ze_w1_luan", null),
                    O("Qual mercadoria você nunca recusa?", "Cacau de primeira, obsidiana e qualquer raridade que conte uma história!", 12, "ze_w1_merc", "cacau"),
                    O("Vamos fazer ótimos negócios ainda, Zé!", "Com certeza! Parceria de sucesso!", 8, "ze_w1_parc", null)));
            else if (c.TotalDays >= 21)
                list.Add(N("ze_m1", DialogueCategory.Cronologia, DialogueInfoValidity.RelacionadaAoJogador, "Sócio de Confiança",
                    "Já rodei muita vila por esse Brasil, mas poucas vezes encontrei alguém tão confiável quanto você. Se quiser expandir seus negócios, minha carroça tá sempre à disposição!",
                    O("Gosto das histórias que você traz de fora do vale.", "E eu gosto de levar o nome bom de Vila Yacanto por onde passo!", 12, "ze_m1_hist", null),
                    O("Você nunca pensa em abrir loja fixa aqui?", "E perder o vento da estrada? Haha, metade do meu coração é daqui e a outra metade é da poeira do caminho!", 12, "ze_m1_estr", null),
                    O("Sempre bom te encontrar na praça, Zé!", "Igualmente, meu amigo! Boas descobertas!", 8, "ze_m1_bom", null)));

            list.Add(N("ze_int_trade", DialogueCategory.Profissao, DialogueInfoValidity.Permanente, "Segredo das Rotas",
                "Chega mais perto que vou te dar uma dica de viajante rodado: quer saber o que mais valoriza uma mercadoria quando você explora lugares distantes?",
                O("Me conta esse segredo comercial, Zé!", "Raridade e estação certa! Peixes de chuva, flores noturnas e cacau puro valem muito mais do que itens comuns — nunca desperdice!", 14, "ze_int_seg", "cacau", "ze_segredo_rotas"),
                O("Você traz encomendas para a Elisa e o Wagner também?", "Sempre! Trago cadernos de desenho pra ela e frascos de vidro pro laboratório dele!", 10, "ze_int_enc", null),
                O("Anotado! Vou valorizar cada achado raro!", "Isso aí! Olho de águia nos negócios!", 8, "ze_int_anot", null), false, "ze_segredo_rotas"));

            list.Add(N("ze_daily_cart", DialogueCategory.Cotidiano, DialogueInfoValidity.Permanente, "Carroça Organizada",
                "Passei a manhã engraxando as rodas da carroça e conferindo meu caderno de trocas. Comerciante esperto nunca deixa a carga balançar na estrada!",
                O("Qual foi a cidade mais longe que você já visitou?", "Já fui até portos do litoral trocando cacau da serra por especiarias e tecidos coloridos!", 10, "ze_day_cid", "cacau"),
                O("Você sempre volta para Vila Yacanto no fim das viagens?", "Sempre! Não existe praça mais acolhedora nem café melhor no mapa inteiro!", 10, "ze_day_volt", null),
                O("Bons negócios hoje, Zé Viajante!", "Valeu, campeão! Se achar raridade, passa na carroça!", 6, "ze_day_bom", null)));
        }

        // =====================================================================
        // FALLBACK INDIVIDUALIZADO PARA NOVOS NPCs CADASTRADOS DINAMICAMENTE
        // =====================================================================
        private static void BuildDynamicNpc(DialogueBuildContext c, List<SocialConversationNode> list)
        {
            string id = c.Npc.Id;
            string name = (c.Profile != null && !string.IsNullOrEmpty(c.Profile.Name)) ? c.Profile.Name : (c.Npc.Name ?? id);
            string prof = (c.Profile != null && !string.IsNullOrEmpty(c.Profile.Profession)) ? c.Profile.Profession : (c.Npc.Title ?? "Morador");
            string pers = (c.Profile != null && !string.IsNullOrEmpty(c.Profile.PersonalitySummary)) ? c.Profile.PersonalitySummary : "Amigável";
            string hintId = null;
            string hintLine = "Aprecio lembranças simples ligadas ao meu trabalho como " + prof + ".";
            if (c.Profile != null && c.Profile.GiftPreferences != null && c.Profile.GiftPreferences.DiscoveryHints != null)
            {
                foreach (var kv in c.Profile.GiftPreferences.DiscoveryHints) { hintId = kv.Key; hintLine = kv.Value; break; }
            }

            if (c.TotalDays == 1)
            {
                list.Add(N(id + "_dyn_d1", DialogueCategory.Cronologia, DialogueInfoValidity.Temporaria, "Apresentação de " + name,
                    string.Format("Prazer em conhecê-lo! Sou {0}, atuo como {1} aqui em Vila Yacanto. Todos comentaram sobre sua chegada no avião P-32 — desejo que se recupere bem!", name, prof),
                    O("Prazer, " + name + "! Como é seu trabalho como " + prof + "?", "É um ofício dedicado e " + pers.ToLowerInvariant() + " — sempre há algo interessante para fazer no vale!", 12, id + "_d1_prof", null),
                    O("O que você mais aprecia receber por aqui?", hintLine, 12, id + "_d1_gosto", hintId),
                    O("Obrigado pelas boas-vindas, " + name + "!", "Sempre que passar por perto, pare para conversar comigo!", 8, id + "_d1_obg", null)));
            }

            list.Add(N(id + "_dyn_prof_" + c.Season, DialogueCategory.Profissao, DialogueInfoValidity.Sazonal, "Rotina de " + prof,
                string.Format("Neste(a) {0}, meu trabalho como {1} ganha um ritmo diferente aqui em Vila Yacanto. Você também sente a mudança da estação na sua rotina?", c.Season, prof),
                O("Sim! O que muda para você como " + prof + " agora?", "As matérias-primas e o clima alteram cada detalhe do meu serviço em " + c.Season + "!", 12, id + "_prof_muda", null),
                O("Tem algum item que você gostaria de receber hoje?", hintLine, 12, id + "_prof_hint", hintId),
                O("Bom trabalho para você, " + name + "!", "Muito obrigado! Desejo ótimas colheitas e expedições!", 8, id + "_prof_bom", null)));

            list.Add(N(id + "_dyn_pers", DialogueCategory.Interesses, DialogueInfoValidity.Permanente, "História de " + name,
                string.Format("As pessoas dizem que tenho um jeito {0}. Como {1}, aprendi a valorizar cada conversa tranquila nesta vila.", pers.ToLowerInvariant(), prof),
                O("Como você começou nessa profissão de " + prof + "?", "Foi observando o dia a dia de Vila Yacanto e encontrando um jeito próprio de contribuir com a comunidade.", 12, id + "_pers_com", null),
                O("Você gosta de participar dos festivais da praça?", "Adoro! Cada estação traz duas festas que reúnem todos nós!", 10, id + "_pers_fest", null),
                O("Gosto muito de conversar com você, " + name + "!", "O sentimento é recíproco! Volte sempre!", 8, id + "_pers_gost", null)));
        }
    }
}
