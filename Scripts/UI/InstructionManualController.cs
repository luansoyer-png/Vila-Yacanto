using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using VilaYacanto.Crafting;
using VilaYacanto.Farming;
using VilaYacanto.Inventory;
using VilaYacanto.Story;
using VilaYacanto.Time;

namespace VilaYacanto.UI
{
    public enum ManualCategory
    {
        PrimeirosPassos = 0,
        Controles = 1,
        Agricultura = 2,
        Irrigacao = 3,
        Construcao = 4,
        Ferramentas = 5,
        CombateCriaturas = 6,
        CicloDiaNoite = 7,
        ComercioNPCs = 8,
        ExploracaoMapa = 9,
        Inventario = 10
    }

    public class ManualContext
    {
        public StoryManager Story { get; set; }
        public InventorySystem Inventory { get; set; }
        public CraftingSystem Crafting { get; set; }
        public Func<string, Image> GetSprite { get; set; }
        public bool IsAndroidPlatform { get; set; }
    }

    public class ManualEntry
    {
        public ManualCategory Category { get; set; }
        public string Title { get; set; }
        public string Keywords { get; set; }
        public string Body { get; set; }
        public string SpriteKey { get; set; }
        public bool IsLocked { get; set; }
    }

    /// <summary>
    /// Manual de Instruções interativo de Vila Yacanto (PC e Android):
    /// - 11 categorias navegáveis por abas laterais + rolagem.
    /// - Campo de pesquisa em tempo real por palavras-chave (Plantar, Irrigação, Arco, Semente, Mina, Forja, Criaturas...).
    /// - Detecção automática de plataforma (PC vs Android) na seção Controles.
    /// - Descoberta progressiva para Criaturas, Regiões, Receitas e Ferramentas.
    /// - Ilustração explicativa da irrigação por valas e mapa ilustrado das regiões descobertas.
    /// </summary>
    public class InstructionManualController
    {
        public bool IsOpen { get; set; }
        public ManualCategory ActiveCategory { get; set; }
        public string SearchQuery { get; set; }
        public bool SearchInputFocused { get; set; }
        public int ScrollOffsetY { get; set; }
        public int SelectedCropSeasonFilter { get; set; } // 0=Primavera, 1=Verão, 2=Outono, 3=Inverno

        private static readonly string[] CategoryNames =
        {
            "Primeiros Passos",
            "Controles",
            "Agricultura (60)",
            "Irrigação",
            "Construção",
            "Ferramentas",
            "Combate & Criaturas",
            "Dia e Noite",
            "Comércio & NPCs",
            "Mapa & Exploração",
            "Inventário"
        };

        private static readonly string[] QuickSearchTags =
        {
            "Plantar", "Irrigação", "Arco", "Semente", "Mina", "Forja", "Criaturas"
        };

        public InstructionManualController()
        {
            IsOpen = false;
            ActiveCategory = ManualCategory.PrimeirosPassos;
            SearchQuery = "";
            SearchInputFocused = false;
            ScrollOffsetY = 0;
            SelectedCropSeasonFilter = 0;
        }

        public void Open()
        {
            IsOpen = true;
            ScrollOffsetY = 0;
            SearchInputFocused = false;
        }

        public void Close()
        {
            IsOpen = false;
            SearchInputFocused = false;
        }

        public static string GetCategoryName(ManualCategory cat)
        {
            int idx = (int)cat;
            return (idx >= 0 && idx < CategoryNames.Length) ? CategoryNames[idx] : cat.ToString();
        }

        public List<ManualEntry> BuildEntriesForCategory(ManualCategory cat, ManualContext ctx)
        {
            List<ManualEntry> list = new List<ManualEntry>();
            bool isAndroid = ctx != null && ctx.IsAndroidPlatform;
            StoryManager story = ctx != null ? ctx.Story : null;
            InventorySystem inv = ctx != null ? ctx.Inventory : null;
            CraftingSystem craft = ctx != null ? ctx.Crafting : null;

            switch (cat)
            {
                case ManualCategory.PrimeirosPassos:
                    list.Add(new ManualEntry { Category = cat, Title = "A Queda do Avião P-32", Keywords = "historia aviao inicio p-32 amnesia despertar", Body = "Você desperta sem memória próximo aos destroços do avião P-32 na Fazenda. Siga a trilha a leste para conhecer os moradores de Vila Yacanto." });
                    list.Add(new ManualEntry { Category = cat, Title = "Conversando com os Moradores", Keywords = "npc moradores conversar vila apresentacao", Body = "Aproxime-se de cada morador e interaja para conversar. Eles reagem ao acidente, se apresentam e entregam ferramentas essenciais." });
                    list.Add(new ManualEntry { Category = cat, Title = "Barraca de Seu Antônio", Keywords = "antonio barraca dormir abrigo solo fertil", Body = "Seu Antônio explica a história do acampamento e o solo fértil próximo aos destroços. Utilize o abrigo para descansar, salvar o dia e recuperar energia." });
                    list.Add(new ManualEntry { Category = cat, Title = "Primeira Plantação e Salvamento", Keywords = "plantar primeiro cultivo salvar continuar jogo", Body = "Use a Enxada para arar a terra na Fazenda, plante sementes, regue com o Regador (ou construa valas de irrigação) e salve pelo Menu de Pausa ou ao dormir." });
                    break;

                case ManualCategory.Controles:
                    if (isAndroid)
                    {
                        list.Add(new ManualEntry { Category = cat, Title = "Controles Android — Movimentação Click Point", Keywords = "android toque click point andar destino mover", Body = "Toque em qualquer ponto do terreno para caminhar automaticamente até o destino. O personagem contorna obstáculos de forma inteligente." });
                        list.Add(new ManualEntry { Category = cat, Title = "Interação, Ferramentas e Combate (Android)", Keywords = "android ferramentas atacar arco cesto cantil", Body = "Selecione ferramentas na barra inferior. Toque em plantas, árvores, NPCs ou criaturas para interagir ou atacar. Com o Arco equipado, toque diretamente no alvo para disparar com precisão." });
                        list.Add(new ManualEntry { Category = cat, Title = "Zoom por Pinça e Inventário (Android)", Keywords = "android zoom pinca inventario organizar hud", Body = "Use o gesto de pinça com dois dedos para aproximar ou afastar a câmera. Toque no botão TAB para abrir o inventário e no ícone de olho para ocultar/mostrar o painel de Vida e Tempo." });
                    }
                    else
                    {
                        list.Add(new ManualEntry { Category = cat, Title = "Controles PC — Teclado e Mouse", Keywords = "pc teclado wasd setas mouse movimentacao", Body = "Mova o personagem exclusivamente pelo teclado (W/A/S/D ou Setas). Use o mouse para mirar ferramentas, clicar em alvos com o arco e interagir com menus." });
                        list.Add(new ManualEntry { Category = cat, Title = "Ferramentas, Interação e Combate (PC)", Keywords = "pc ferramentas arco ataque espaco e clicar", Body = "Teclas 1 a 0 (ou roda do mouse) selecionam ferramentas. Clique esquerdo ou Espaço usa a ferramenta equipada; tecla E interage com NPCs, portas, lojas e objetos." });
                        list.Add(new ManualEntry { Category = cat, Title = "Inventário, Menus e HUD (PC)", Keywords = "pc inventario tab esc pausa zoom hud", Body = "TAB abre o Painel Principal (Inventário, Crafting, Mapa, Habilidades). ESC abre o Menu de Pausa. Roda do mouse ajusta o zoom e o botão de olho oculta/mostra Vida e Tempo." });
                    }
                    break;

                case ManualCategory.Agricultura:
                    list.Add(new ManualEntry { Category = cat, Title = "Como Plantar, Regar e Colher", Keywords = "plantar enxada semente regar crescer colher vender", Body = "1) Are a terra com a Enxada. 2) Compre sementes na Loja da Vila. 3) Plante respeitando a estação. 4) Mantenha o solo úmido diariamente (Regador ou Valas de Irrigação). 5) Colha e venda na Caixa de Remessas ou na Loja." });
                    list.Add(new ManualEntry { Category = cat, Title = "Culturas Especiais e Permanentes", Keywords = "cafe cacau cana mandioca soja permanente facao", Body = "Café e Cacau são plantas permanentes de ciclo longo com colheitas periódicas. Cana-de-açúcar cresce em touceiras, colhe-se com Facão e rebrota. Mandioca é colhida no subsolo com a Enxada. Soja rende vagens em colheita única." });
                    Season filterSeason = (Season)Math.Max(0, Math.Min(3, SelectedCropSeasonFilter));
                    List<CropDefinition> seasonCrops = CropCatalog.GetByPrimarySeason(filterSeason);
                    for (int i = 0; i < seasonCrops.Count; i++)
                    {
                        CropDefinition c = seasonCrops[i];
                        string extra = c.IsPermanent ? " [Permanente]" : (c.Regrows ? " [Rebrota]" : "");
                        if (!string.IsNullOrEmpty(c.RequiredHarvestTool))
                            extra += c.RequiredHarvestTool == "tool_facao" ? " [Colher c/ Facão]" : " [Colher c/ Enxada]";
                        list.Add(new ManualEntry
                        {
                            Category = cat,
                            Title = string.Format("{0}{1} — {2}G", c.Name, extra, c.HarvestSellPrice),
                            Keywords = "semente plantar cultura " + c.Name + " " + c.GetSeasonsDisplay() + " " + c.CropId,
                            Body = string.Format("Estações: {0} | Crescimento: {1} dias | Semente: {2}G | Colheita: {3}-{4} un. | {5}",
                                c.GetSeasonsDisplay(), c.DaysToGrow, c.SeedBuyPrice, c.YieldMin, c.YieldMax, c.Description),
                            SpriteKey = c.ItemSpriteKey
                        });
                    }
                    break;

                case ManualCategory.Irrigacao:
                    list.Add(new ManualEntry { Category = cat, Title = "Construção de Valas com a Enxada", Keywords = "irrigacao vala enxada cavar canal rio lago", Body = "Com a Enxada equipada na Fazenda, clique com o botão direito (PC) ou use a Enxada em solo já arado vazio para cavar uma vala. Conecte uma extremidade diretamente ao córrego/rio para encher todo o canal." });
                    list.Add(new ManualEntry { Category = cat, Title = "Distribuição Automática (1 Vala = 1 Plantação/Dia)", Keywords = "irrigacao automatica agua adjacente ramificacao", Body = "Cada quadrado de vala com água irriga automaticamente 1 quadrado adjacente de plantação (cima, baixo, esquerda ou direita) por dia. A água é renovada toda manhã e não se esgota enquanto conectada à fonte." });
                    list.Add(new ManualEntry { Category = cat, Title = "Ramificações e Indicador Visual", Keywords = "irrigacao ramificacao obstaculo umido", Body = "Você pode criar curvas, cruzamentos e ramificações. Valas sem conexão à água ficam secas e não irrigam. A água não atravessa obstáculos; plantações irrigadas exibem indicador azul de umidade." });
                    break;

                case ManualCategory.Construcao:
                    list.Add(new ManualEntry { Category = cat, Title = "Menu de Construção e Fabricação", Keywords = "construcao fabricar crafting receitas niveis", Body = "Pressione TAB (ou botão de Crafting) para fabricar ferramentas, armas, postes de tocha, fogueiras e estruturas da fazenda. Suba suas habilidades para desbloquear novas receitas." });
                    list.Add(new ManualEntry { Category = cat, Title = "Iluminação e Proteção da Fazenda", Keywords = "tocha poste fogueira iluminacao protecao", Body = "Postes de Tocha (Nível 1) e Fogueiras protegem sua fazenda contra criaturas noturnas. Postes Elétricos avançados são desbloqueados no Nível 5 da Forja." });
                    int unlockedCount = (craft != null && craft.UnlockedRecipeIds != null) ? craft.UnlockedRecipeIds.Count : 0;
                    list.Add(new ManualEntry { Category = cat, Title = string.Format("Receitas Desbloqueadas ({0})", unlockedCount), Keywords = "receitas desbloqueadas progresso", Body = unlockedCount > 0 ? "Você já desbloqueou " + unlockedCount + " receitas! Continue evoluindo Agricultura, Forja, Coleta e Carpintaria para liberar novas construções." : "Explore, colete recursos e fale com os moradores para desbloquear novas receitas." });
                    break;

                case ManualCategory.Ferramentas:
                    AddToolEntry(list, inv, "tool_machado", "Machado", "Corta árvores e tocos para obter madeira e frutas.", "Tools/machado.png");
                    AddToolEntry(list, inv, "tool_picareta", "Picareta", "Quebra pedras e extrai minérios de cobre, ferro e ouro.", "Tools/picareta.png");
                    AddToolEntry(list, inv, "tool_enxada", "Enxada", "Ara a terra para plantio, cava valas de irrigação e colhe Mandioca.", "Tools/enxada.png");
                    AddToolEntry(list, inv, "tool_facao", "Facão Amazônico", "Arma corpo a corpo rápida e ferramenta ideal para colher Cana-de-açúcar.", "Tools/facao.png");
                    AddToolEntry(list, inv, "tool_regador", "Regador", "Encha em rios, córregos ou valas cheias para regar manualmente suas plantações.", "Tools/regador.png");
                    AddToolEntry(list, inv, "item_cesto", "Cesto de Fibras", "Coleta produtos agrícolas maduros, frutas e recursos do chão com segurança e sem duplicação.", "Furniture/cesto.png");
                    AddToolEntry(list, inv, "item_cantil_couro", "Cantil de Couro", "Encha próximo a rios, córregos ou valas com água (até 4 doses) e beba para restaurar sede.", "Furniture/cantil_couro_cheio.png");
                    AddToolEntry(list, inv, "tool_arco_simples", "Arco e Flechas", "Dispara flechas com precisão no alvo selecionado dentro do alcance. Requer flechas na mochila.", "Hunting/arco_simples.png");
                    AddToolEntry(list, inv, "tool_lanca_madeira", "Lança de Madeira", "Arma de longo alcance corpo a corpo (Nível 1 de fabricação) com ótimo recuo defensivo.", "Tools/lanca_madeira.png");
                    break;

                case ManualCategory.CombateCriaturas:
                    list.Add(new ManualEntry { Category = cat, Title = "Combate com Arco e Armas Corpo a Corpo", Keywords = "combate arco flechas mira ataque automatico recuo morte", Body = "Com o Arco, clique diretamente no animal ou criatura dentro do alcance para mirar no centro do alvo. Armas corpo a corpo possuem recuo seguro e suporte a ataque automático configurável. Se sua vida zerar, você é resgatado e acorda na vila." });
                    AddCreatureEntry(list, story, "SaciPerere", "Saci-Pererê", "Criatura veloz das florestas noturnas que se move em redemoinhos e ataca em investidas rápidas.", "Creatures/saci_perere.png");
                    AddCreatureEntry(list, story, "Slime", "Slime da Mata", "Criatura gelatinosa saltitante encontrada em florestas e áreas úmidas à noite.", "Creatures/slime.png");
                    AddCreatureEntry(list, story, "Anaconda", "Anaconda Gigante", "Serpente poderosa que patrulha regiões densas da floresta noturna.", "Creatures/anaconda.png");
                    AddCreatureEntry(list, story, "Fantasma", "Fantasma das Sombras", "Aparição noturna silenciosa que evita áreas bem iluminadas por tochas e fogueiras.", "Creatures/fantasma.png");
                    break;

                case ManualCategory.CicloDiaNoite:
                    list.Add(new ManualEntry { Category = cat, Title = "Horários, Comércio e Rotinas", Keywords = "dia noite horario loja comercio rotina moradores", Body = "O tempo avança continuamente das 06:00 às 02:00. Lojas e a Forja funcionam em horário comercial (08:00 às 18:00), com vendedores atrás do balcão. À noite os moradores retornam para casa." });
                    list.Add(new ManualEntry { Category = cat, Title = "Segurança Noturna: Cidade, Fazenda e Floresta", Keywords = "noite perigo iluminacao tocha fogueira protecao", Body = "A Cidade é bem iluminada por tochas e fogueiras, sendo segura à noite. Na Fazenda, instale tochas e fogueiras para criar zonas protegidas. Nas Florestas, criaturas noturnas são muito ativas." });
                    break;

                case ManualCategory.ComercioNPCs:
                    list.Add(new ManualEntry { Category = cat, Title = "Lojas, Ferraria e Forja", Keywords = "comercio loja comprar vender forja ferraria npc balcao", Body = "Entre nas lojas entre 08:00 e 18:00 e fale com o comerciante atrás do balcão para comprar sementes, ferramentas ou armas. Na Ferraria, use a Forja para aprimorar equipamentos e fundir minérios." });
                    list.Add(new ManualEntry { Category = cat, Title = "Moradores Especiais de Vila Yacanto", Keywords = "antonio lanita luan ytalo elisa wagner danilo receitas tatuagem treino biologia pesca", Body = "Seu Antônio (Acampamento), Lanita (ensina receitas culinárias), Luan (Mochileiro), Ytalo (Pescador & Sonho do Mar), Elisa (Tatuagens cosméticas), Wagner (Biólogo & Enciclopédia) e Danilo (Treinamento de Combate)." });
                    int recTaught = (story != null && story.Progress != null && story.Progress.TaughtCulinaryRecipes != null) ? story.Progress.TaughtCulinaryRecipes.Count : 0;
                    int techLearned = (story != null && story.Progress != null && story.Progress.UnlockedCombatTechniques != null) ? story.Progress.UnlockedCombatTechniques.Count : 0;
                    int bioNotes = (story != null && story.Progress != null && story.Progress.WagnerFieldNotes != null) ? story.Progress.WagnerFieldNotes.Count : 0;
                    list.Add(new ManualEntry { Category = cat, Title = string.Format("Aprendizados com Moradores (Receitas: {0} | Técnicas: {1} | Notas Bio: {2})", recTaught, techLearned, bioNotes), Keywords = "aprendizado receitas lanita danilo wagner elisa progresso", Body = "Converse frequentemente com os moradores para aprender receitas com Lanita, técnicas de combate com Danilo, catalogar espécies com Wagner e desbloquear tatuagens cosméticas com Elisa." });
                    list.Add(new ManualEntry { Category = cat, Title = "Caixa de Remessas e Amizade", Keywords = "caixa remessas vender colheita amizade presente missao", Body = "Deposite colheitas, peixes e recursos na Caixa de Remessas para receber o pagamento automaticamente na manhã seguinte. Conversar diariamente aumenta a amizade e desbloqueia recompensas." });
                    break;

                case ManualCategory.ExploracaoMapa:
                    AddRegionEntry(list, story, "Fazenda", "Fazenda Recanto do Vale", "Sua base agrícola com solo fértil ao redor do P-32, córrego para irrigação e acessos às matas.");
                    AddRegionEntry(list, story, "Vila", "Cidade de Vila Yacanto", "Centro seguro e iluminado com 10 casas, Armazém, Prefeitura, Forja e praça central.");
                    AddRegionEntry(list, story, "Floresta", "Florestas de Yacanto (5 Regiões)", "Ricas em madeira, fibras, frutas e fauna. Cuidado com criaturas noturnas!");
                    AddRegionEntry(list, story, "Praia", "Praia & Píer de Yacanto", "Píer completo sobre o mar para pesca, conchas e Loja de Pesca.");
                    AddRegionEntry(list, story, "Montanha", "Serras de Yacanto (Montanha)", "Região serrana atualmente bloqueada por uma grande rocha ao norte da Vila.");
                    AddRegionEntry(list, story, "Mina", "Mina Subterrânea", "Cavernas profundas com cobre, ferro e ouro (acesso bloqueado por pedra gigante).");
                    break;

                case ManualCategory.Inventario:
                    list.Add(new ManualEntry { Category = cat, Title = "Mochila, Barra Rápida e Baús", Keywords = "inventario mochila bau container arrastar equipar", Body = "Abra o inventário com TAB para organizar recursos e arrastar itens entre os slots da mochila e a barra rápida inferior. Construa baús na fazenda para armazenar grandes colheitas." });
                    list.Add(new ManualEntry { Category = cat, Title = "Cesto e Cantil no Dia a Dia", Keywords = "cesto cantil agua coleta capacidade", Body = "Mantenha o Cantil abastecido perto de rios ou valas com água (vazio, parcial ou cheio até 4/4). Use o Cesto para colher produtos agrícolas e frutas diretamente para a mochila." });
                    break;
            }
            return list;
        }

        private static void AddToolEntry(List<ManualEntry> list, InventorySystem inv, string itemId, string name, string body, string spriteKey)
        {
            bool owned = inv != null && inv.GetItemCount(itemId) > 0;
            list.Add(new ManualEntry
            {
                Category = ManualCategory.Ferramentas,
                Title = owned ? name + " [Adquirida]" : name + " [Ainda não adquirida]",
                Keywords = "ferramenta equipamento " + name + " " + itemId,
                Body = owned ? body : "Instruções detalhadas serão liberadas assim que você adquirir esta ferramenta na vila ou na fabricação.",
                SpriteKey = spriteKey,
                IsLocked = !owned
            });
        }

        private static void AddCreatureEntry(List<ManualEntry> list, StoryManager story, string id, string name, string body, string spriteKey)
        {
            bool found = story != null && story.IsCreatureDiscovered(id);
            list.Add(new ManualEntry
            {
                Category = ManualCategory.CombateCriaturas,
                Title = found ? name : "Criatura Desconhecida (???)",
                Keywords = found ? ("criatura combate monstro " + name + " " + id) : "criatura desconhecida bloqueada",
                Body = found ? body : "Encontre esta criatura durante suas explorações noturnas para registrar seus hábitos na enciclopédia.",
                SpriteKey = found ? spriteKey : null,
                IsLocked = !found
            });
        }

        private static void AddRegionEntry(List<ManualEntry> list, StoryManager story, string biomeId, string name, string body)
        {
            bool visited = story == null || story.Progress == null || story.Progress.DiscoveredBiomes == null
                || story.Progress.DiscoveredBiomes.Contains(biomeId) || biomeId == "Fazenda";
            list.Add(new ManualEntry
            {
                Category = ManualCategory.ExploracaoMapa,
                Title = visited ? name + " [Descoberta]" : "Região Inexplorada (???)",
                Keywords = visited ? ("mapa regiao exploracao " + name + " " + biomeId) : "mapa regiao inexplorada",
                Body = visited ? body : "Explore novos caminhos a partir da Fazenda e da Vila para revelar esta região no mapa.",
                IsLocked = !visited
            });
        }

        public List<ManualEntry> SearchAll(string query, ManualContext ctx)
        {
            List<ManualEntry> results = new List<ManualEntry>();
            if (string.IsNullOrWhiteSpace(query)) return results;
            string q = query.Trim().ToLowerInvariant();

            foreach (ManualCategory cat in Enum.GetValues(typeof(ManualCategory)))
            {
                if (cat == ManualCategory.Agricultura)
                {
                    int savedSeason = SelectedCropSeasonFilter;
                    for (int s = 0; s < 4; s++)
                    {
                        SelectedCropSeasonFilter = s;
                        List<ManualEntry> entries = BuildEntriesForCategory(cat, ctx);
                        for (int i = 0; i < entries.Count; i++)
                        {
                            ManualEntry e = entries[i];
                            if (Matches(e, q) && !ContainsTitle(results, e.Title))
                                results.Add(e);
                        }
                    }
                    SelectedCropSeasonFilter = savedSeason;
                }
                else
                {
                    List<ManualEntry> entries = BuildEntriesForCategory(cat, ctx);
                    for (int i = 0; i < entries.Count; i++)
                        if (Matches(entries[i], q)) results.Add(entries[i]);
                }
            }
            return results;
        }

        private static bool Matches(ManualEntry e, string q)
        {
            if (e == null) return false;
            return (e.Title != null && e.Title.ToLowerInvariant().Contains(q))
                || (e.Keywords != null && e.Keywords.ToLowerInvariant().Contains(q))
                || (e.Body != null && e.Body.ToLowerInvariant().Contains(q));
        }

        private static bool ContainsTitle(List<ManualEntry> list, string title)
        {
            for (int i = 0; i < list.Count; i++)
                if (string.Equals(list[i].Title, title, StringComparison.OrdinalIgnoreCase)) return true;
            return false;
        }

        public void HandleKeyPress(char keyChar)
        {
            if (!IsOpen || !SearchInputFocused) return;
            if (keyChar == '\b')
            {
                if (SearchQuery.Length > 0) SearchQuery = SearchQuery.Substring(0, SearchQuery.Length - 1);
                ScrollOffsetY = 0;
            }
            else if (keyChar >= 32 && SearchQuery.Length < 32)
            {
                SearchQuery += keyChar;
                ScrollOffsetY = 0;
            }
        }

        public void HandleScroll(int delta)
        {
            if (!IsOpen) return;
            ScrollOffsetY = Math.Max(0, ScrollOffsetY - delta / 3);
        }

        public bool HandleClick(Point pt, int w, int h, ManualContext ctx)
        {
            if (!IsOpen) return false;

            int pad = Math.Min(24, w / 28);
            Rectangle box = new Rectangle(pad, pad, w - pad * 2, h - pad * 2);

            // Botão Voltar / Fechar
            Rectangle closeBtn = new Rectangle(box.Right - 118, box.Y + 12, 104, 34);
            if (closeBtn.Contains(pt))
            {
                Close();
                return true;
            }

            // Campo de Pesquisa
            Rectangle searchBox = new Rectangle(box.X + 210, box.Y + 56, Math.Max(180, box.Width - 340), 32);
            Rectangle clearBtn = new Rectangle(searchBox.Right + 8, box.Y + 56, 78, 32);
            if (searchBox.Contains(pt))
            {
                SearchInputFocused = true;
                return true;
            }
            if (clearBtn.Contains(pt))
            {
                SearchQuery = "";
                SearchInputFocused = false;
                ScrollOffsetY = 0;
                return true;
            }
            SearchInputFocused = false;

            // Tags rápidas de busca (ótimo para toque no Android e clique rápido no PC!)
            int tagX = box.X + 210;
            int tagY = box.Y + 94;
            for (int t = 0; t < QuickSearchTags.Length; t++)
            {
                int tw = 74;
                if (tagX + tw > box.Right - 14) break;
                Rectangle tr = new Rectangle(tagX, tagY, tw, 24);
                if (tr.Contains(pt))
                {
                    SearchQuery = QuickSearchTags[t];
                    ScrollOffsetY = 0;
                    return true;
                }
                tagX += tw + 6;
            }

            // Abas laterais das 11 categorias
            int sideY = box.Y + 58;
            int sideH = Math.Max(28, Math.Min(38, (box.Height - 76) / CategoryNames.Length - 2));
            for (int i = 0; i < CategoryNames.Length; i++)
            {
                Rectangle tabR = new Rectangle(box.X + 12, sideY + i * (sideH + 2), 186, sideH);
                if (tabR.Contains(pt))
                {
                    ActiveCategory = (ManualCategory)i;
                    SearchQuery = "";
                    ScrollOffsetY = 0;
                    return true;
                }
            }

            // Filtro de estação na aba Agricultura
            if (string.IsNullOrWhiteSpace(SearchQuery) && ActiveCategory == ManualCategory.Agricultura)
            {
                for (int s = 0; s < 4; s++)
                {
                    Rectangle sr = new Rectangle(box.X + 210 + s * 108, box.Y + 126, 102, 28);
                    if (sr.Contains(pt))
                    {
                        SelectedCropSeasonFilter = s;
                        ScrollOffsetY = 0;
                        return true;
                    }
                }
            }

            // Botões de rolagem (Subir / Descer — essenciais no Android!)
            Rectangle upBtn = new Rectangle(box.Right - 46, box.Y + 128, 34, 34);
            Rectangle dnBtn = new Rectangle(box.Right - 46, box.Bottom - 48, 34, 34);
            if (upBtn.Contains(pt)) { ScrollOffsetY = Math.Max(0, ScrollOffsetY - 120); return true; }
            if (dnBtn.Contains(pt)) { ScrollOffsetY += 120; return true; }

            // Clique em resultado da busca navega direto para a categoria correspondente!
            if (!string.IsNullOrWhiteSpace(SearchQuery))
            {
                List<ManualEntry> res = SearchAll(SearchQuery, ctx);
                int contentTop = box.Y + 128;
                for (int i = 0; i < res.Count; i++)
                {
                    Rectangle card = new Rectangle(box.X + 210, contentTop + i * 74 - ScrollOffsetY, box.Width - 268, 68);
                    if (card.Contains(pt))
                    {
                        ActiveCategory = res[i].Category;
                        SearchQuery = "";
                        ScrollOffsetY = 0;
                        return true;
                    }
                }
            }

            return true;
        }

        public void Draw(Graphics g, int w, int h, ManualContext ctx)
        {
            if (!IsOpen) return;

            using (Brush shade = new SolidBrush(Color.FromArgb(190, 8, 12, 18)))
                g.FillRectangle(shade, 0, 0, w, h);

            int pad = Math.Min(24, w / 28);
            Rectangle box = new Rectangle(pad, pad, w - pad * 2, h - pad * 2);
            PixelArtTheme.DrawWoodPanel(g, box);

            using (Font titleF = new Font("Segoe UI", 14.5f, FontStyle.Bold))
            using (Font tabF = new Font("Segoe UI", 9.0f, FontStyle.Bold))
            using (Font cardTitleF = new Font("Segoe UI", 10.0f, FontStyle.Bold))
            using (Font bodyF = new Font("Segoe UI", 8.6f, FontStyle.Regular))
            using (Font smallF = new Font("Segoe UI", 7.8f, FontStyle.Bold))
            {
                g.DrawString("MANUAL DE INSTRUÇÕES — VILA YACANTO", titleF, Brushes.Gold, box.X + 16, box.Y + 14);
                MainMenuController.DrawMenuButton(g, new Rectangle(box.Right - 118, box.Y + 12, 104, 34), "VOLTAR", Color.Firebrick, tabF);

                // Campo de pesquisa
                Rectangle searchBox = new Rectangle(box.X + 210, box.Y + 56, Math.Max(180, box.Width - 340), 32);
                using (Brush sbBg = new SolidBrush(SearchInputFocused ? Color.FromArgb(245, 42, 34, 24) : Color.FromArgb(230, 30, 24, 18)))
                using (Pen sbPen = new Pen(SearchInputFocused ? Color.Gold : Color.SaddleBrown, 2f))
                {
                    g.FillRectangle(sbBg, searchBox);
                    g.DrawRectangle(sbPen, searchBox);
                }
                string placeholder = string.IsNullOrEmpty(SearchQuery)
                    ? "Pesquisar (ex: Plantar, Irrigação, Arco, Semente, Mina, Forja, Criaturas)..."
                    : SearchQuery + (SearchInputFocused ? "|" : "");
                g.DrawString(placeholder, bodyF, string.IsNullOrEmpty(SearchQuery) ? Brushes.Silver : Brushes.White, searchBox.X + 8, searchBox.Y + 8);
                MainMenuController.DrawMenuButton(g, new Rectangle(searchBox.Right + 8, box.Y + 56, 78, 32), "LIMPAR", Color.DimGray, smallF);

                // Tags rápidas
                int tagX = box.X + 210;
                int tagY = box.Y + 94;
                for (int t = 0; t < QuickSearchTags.Length; t++)
                {
                    int tw = 74;
                    if (tagX + tw > box.Right - 14) break;
                    Rectangle tr = new Rectangle(tagX, tagY, tw, 24);
                    bool activeTag = string.Equals(SearchQuery, QuickSearchTags[t], StringComparison.OrdinalIgnoreCase);
                    MainMenuController.DrawMenuButton(g, tr, QuickSearchTags[t], activeTag ? Color.DarkGoldenrod : Color.FromArgb(62, 50, 38), smallF);
                    tagX += tw + 6;
                }

                // Abas laterais
                int sideY = box.Y + 58;
                int sideH = Math.Max(28, Math.Min(38, (box.Height - 76) / CategoryNames.Length - 2));
                for (int i = 0; i < CategoryNames.Length; i++)
                {
                    Rectangle tabR = new Rectangle(box.X + 12, sideY + i * (sideH + 2), 186, sideH);
                    bool sel = string.IsNullOrWhiteSpace(SearchQuery) && (int)ActiveCategory == i;
                    MainMenuController.DrawMenuButton(g, tabR, CategoryNames[i], sel ? Color.SeaGreen : Color.FromArgb(68, 48, 32), smallF);
                }

                // Filtro de estações na aba Agricultura
                int contentTop = box.Y + 126;
                if (string.IsNullOrWhiteSpace(SearchQuery) && ActiveCategory == ManualCategory.Agricultura)
                {
                    string[] sNames = { "Primavera", "Verão", "Outono", "Inverno" };
                    Color[] sCols = { Color.ForestGreen, Color.DarkOrange, Color.Sienna, Color.SteelBlue };
                    for (int s = 0; s < 4; s++)
                    {
                        Rectangle sr = new Rectangle(box.X + 210 + s * 108, box.Y + 126, 102, 28);
                        MainMenuController.DrawMenuButton(g, sr, sNames[s], SelectedCropSeasonFilter == s ? sCols[s] : Color.FromArgb(56, 46, 36), smallF);
                    }
                    contentTop = box.Y + 162;
                }

                // Área rolável de conteúdo
                Rectangle contentRect = new Rectangle(box.X + 208, contentTop, box.Width - 262, box.Bottom - contentTop - 16);
                GraphicsState st = g.Save();
                g.SetClip(contentRect);

                List<ManualEntry> entries = string.IsNullOrWhiteSpace(SearchQuery)
                    ? BuildEntriesForCategory(ActiveCategory, ctx)
                    : SearchAll(SearchQuery, ctx);

                int curY = contentTop - ScrollOffsetY;

                // Ilustração explicativa na aba Irrigação
                if (string.IsNullOrWhiteSpace(SearchQuery) && ActiveCategory == ManualCategory.Irrigacao)
                {
                    DrawIrrigationDiagram(g, new Rectangle(contentRect.X + 4, curY, contentRect.Width - 8, 92), smallF);
                    curY += 100;
                }
                // Mapa ilustrado das regiões descobertas na aba Exploração
                if (string.IsNullOrWhiteSpace(SearchQuery) && ActiveCategory == ManualCategory.ExploracaoMapa)
                {
                    DrawDiscoveredRegionsMap(g, new Rectangle(contentRect.X + 4, curY, contentRect.Width - 8, 104), ctx, smallF);
                    curY += 112;
                }

                if (entries.Count == 0)
                {
                    g.DrawString("Nenhum assunto encontrado para \"" + SearchQuery + "\".", cardTitleF, Brushes.Khaki, contentRect.X + 12, contentRect.Y + 18);
                }
                else
                {
                    for (int i = 0; i < entries.Count; i++)
                    {
                        ManualEntry e = entries[i];
                        Rectangle card = new Rectangle(contentRect.X + 4, curY, contentRect.Width - 8, 68);
                        curY += 74;
                        if (card.Bottom < contentRect.Top || card.Top > contentRect.Bottom) continue;

                        using (Brush cBg = new SolidBrush(e.IsLocked ? Color.FromArgb(200, 32, 30, 36) : Color.FromArgb(220, 48, 36, 26)))
                        using (Pen cPen = new Pen(e.IsLocked ? Color.DimGray : Color.Peru, 1.4f))
                        {
                            g.FillRectangle(cBg, card);
                            g.DrawRectangle(cPen, card);
                        }

                        int textX = card.X + 10;
                        if (!string.IsNullOrEmpty(e.SpriteKey) && ctx != null && ctx.GetSprite != null)
                        {
                            Image spr = ctx.GetSprite(e.SpriteKey);
                            if (spr != null)
                            {
                                g.DrawImage(spr, new Rectangle(card.X + 8, card.Y + 14, 40, 40));
                                textX = card.X + 56;
                            }
                        }

                        string titleTxt = string.IsNullOrWhiteSpace(SearchQuery)
                            ? e.Title
                            : string.Format("[{0}] {1}", GetCategoryName(e.Category), e.Title);
                        g.DrawString(titleTxt, cardTitleF, e.IsLocked ? Brushes.Silver : Brushes.Gold, textX, card.Y + 6);
                        g.DrawString(e.Body, bodyF, e.IsLocked ? Brushes.Gray : Brushes.Wheat, new RectangleF(textX, card.Y + 26, card.Right - textX - 8, 40));
                    }
                }

                g.Restore(st);

                // Botões de rolagem
                MainMenuController.DrawMenuButton(g, new Rectangle(box.Right - 46, box.Y + 128, 34, 34), "▲", Color.SaddleBrown, smallF);
                MainMenuController.DrawMenuButton(g, new Rectangle(box.Right - 46, box.Bottom - 48, 34, 34), "▼", Color.SaddleBrown, smallF);
            }
        }

        private static void DrawIrrigationDiagram(Graphics g, Rectangle r, Font f)
        {
            using (Brush bg = new SolidBrush(Color.FromArgb(220, 34, 46, 32)))
            using (Pen bd = new Pen(Color.MediumAquamarine, 1.5f))
            {
                g.FillRectangle(bg, r);
                g.DrawRectangle(bd, r);
            }
            g.DrawString("Esquema: Rio → Vala com Água → Irrigação Automática (1 quadrado de água = 1 plantação adjacente/dia)", f, Brushes.LightCyan, r.X + 8, r.Y + 6);
            int gx = r.X + 18, gy = r.Y + 28;
            // Rio
            g.FillRectangle(Brushes.DodgerBlue, gx, gy, 42, 48);
            g.DrawString("RIO", f, Brushes.White, gx + 8, gy + 18);
            // 4 quadrados de vala + 4 plantações irrigadas acima/abaixo
            for (int i = 0; i < 4; i++)
            {
                int dx = gx + 46 + i * 44;
                g.FillRectangle(Brushes.DeepSkyBlue, dx, gy + 14, 40, 20);
                g.DrawRectangle(Pens.SaddleBrown, dx, gy + 14, 40, 20);
                g.FillRectangle(Brushes.ForestGreen, dx + 6, gy - 4, 28, 14);
                g.DrawString("✓", f, Brushes.Cyan, dx + 15, gy - 4);
                g.DrawString("Vala " + (i + 1), f, Brushes.White, dx + 2, gy + 38);
            }
        }

        private static void DrawDiscoveredRegionsMap(Graphics g, Rectangle r, ManualContext ctx, Font f)
        {
            using (Brush bg = new SolidBrush(Color.FromArgb(220, 30, 38, 30)))
            using (Pen bd = new Pen(Color.Goldenrod, 1.5f))
            {
                g.FillRectangle(bg, r);
                g.DrawRectangle(bd, r);
            }
            StoryManager st = ctx != null ? ctx.Story : null;
            Func<string, bool> vis = b => st == null || st.Progress == null || st.Progress.DiscoveredBiomes == null
                || st.Progress.DiscoveredBiomes.Contains(b) || b == "Fazenda";

            DrawMapNode(g, new Rectangle(r.X + 16,  r.Y + 38, 86, 26), vis("Floresta") ? "Floresta O." : "???", vis("Floresta"), f);
            DrawMapNode(g, new Rectangle(r.X + 114, r.Y + 38, 86, 26), "Fazenda", true, f);
            DrawMapNode(g, new Rectangle(r.X + 212, r.Y + 38, 96, 26), vis("Vila") ? "Vila Yacanto" : "???", vis("Vila"), f);
            DrawMapNode(g, new Rectangle(r.X + 320, r.Y + 38, 90, 26), vis("Floresta_Leste") ? "Floresta L." : "???", vis("Floresta_Leste"), f);
            DrawMapNode(g, new Rectangle(r.X + 212, r.Y + 8,  96, 24), vis("Montanha") ? "Montanha" : "Rocha (Blq)", vis("Montanha"), f);
            DrawMapNode(g, new Rectangle(r.X + 212, r.Y + 70, 96, 24), vis("Praia") ? "Praia" : "???", vis("Praia"), f);
        }

        private static void DrawMapNode(Graphics g, Rectangle r, string label, bool unlocked, Font f)
        {
            using (Brush b = new SolidBrush(unlocked ? Color.DarkOliveGreen : Color.DimGray))
            {
                g.FillRectangle(b, r);
                g.DrawRectangle(Pens.Gold, r);
                g.DrawString(label, f, unlocked ? Brushes.White : Brushes.LightGray, r.X + 6, r.Y + 5);
            }
        }
    }
}
