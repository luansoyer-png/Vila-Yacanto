using System;
using System.Collections.Generic;

namespace VilaYacanto.Inventory
{
    public enum ItemCategory
    {
        Tool,
        Seed,
        Crop,
        Resource,
        Fish,
        Placeable
    }

    [Serializable]
    public class ItemDefinition
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public ItemCategory Category { get; set; }
        public int BuyPrice { get; set; }
        public int SellPrice { get; set; }
        public int EnergyRestore { get; set; }
        public string SpriteKey { get; set; }
        public bool Stackable { get; set; }
        public int MaxStack { get; set; }

        public ItemDefinition()
        {
            MaxStack = 99;
        }
    }

    [Serializable]
    public class InventorySlot
    {
        public string ItemId { get; set; }
        public int Quantity { get; set; }
        public int ToolLevel { get; set; } // 1=Normal, 2=Cobre, 3=Ferro, 4=Ouro
        public int Durability { get; set; }
        public int MaxDurability { get; set; }

        public bool IsEmpty()
        {
            return string.IsNullOrEmpty(ItemId) || Quantity <= 0;
        }

        public bool HasDurability()
        {
            return MaxDurability > 0;
        }

        public bool IsBroken()
        {
            return MaxDurability > 0 && Durability <= 0;
        }

        public static bool InfiniteDurabilityActive;

        public bool ConsumeDurability(int amount = 1)
        {
            if (InfiniteDurabilityActive)
            {
                if (MaxDurability > 0) Durability = MaxDurability;
                return true;
            }
            if (MaxDurability <= 0) return true;
            if (Durability <= 0) return false;
            Durability = Math.Max(0, Durability - Math.Max(1, amount));
            return true;
        }

        public void RepairFull()
        {
            if (MaxDurability > 0) Durability = MaxDurability;
        }

        public void Clear()
        {
            ItemId = null;
            Quantity = 0;
            ToolLevel = 0;
            Durability = 0;
            MaxDurability = 0;
        }

        public InventorySlot Clone()
        {
            return new InventorySlot
            {
                ItemId = ItemId,
                Quantity = Quantity,
                ToolLevel = ToolLevel,
                Durability = Durability,
                MaxDurability = MaxDurability
            };
        }
    }

    public class InventorySystem
    {
        // Mochila com exatamente 20 espaços (10 primeiros vinculados à barra rápida + 10 espaços adicionais na mochila!)
        public const int TotalSlots = 20;
        public const int HotbarSize = 10;
        public const int DefaultMaxStack = 99;

        public InventorySlot[] Slots { get; set; }
        public int SelectedHotbarIndex { get; set; }
        public int WateringCanWater { get; set; }
        public int MaxWateringCanWater { get; set; }
        public string LastFullBackpackMessage { get; set; }

        public Dictionary<string, ItemDefinition> Catalog { get; private set; }

        public InventorySystem()
        {
            Slots = new InventorySlot[TotalSlots];
            for (int i = 0; i < TotalSlots; i++)
                Slots[i] = new InventorySlot();

            SelectedHotbarIndex = 0;
            MaxWateringCanWater = 40;
            WateringCanWater = 40;
            LastFullBackpackMessage = "";

            InitCatalog();
            // Novo jogo começa com a mochila vazia; Antônio entrega as 4 ferramentas iniciais!
        }

        private void InitCatalog()
        {
            Catalog = new Dictionary<string, ItemDefinition>(StringComparer.OrdinalIgnoreCase);

            // Tools (MaxStack = 1, never stackable!)
            Register("tool_enxada", "Enxada Básica", "Ara a terra da fazenda para plantio.", ItemCategory.Tool, 0, 0, 0, "UI_HUD/icone_enxada.png", false);
            Register("tool_regador", "Regador Básico", "Rega as sementes plantadas. Encha na água.", ItemCategory.Tool, 0, 0, 0, "UI_HUD/icone_regador.png", false);
            Register("tool_machado", "Machado Básico", "Corta árvores, tocos e galhos para obter madeira.", ItemCategory.Tool, 0, 0, 0, "UI_HUD/icone_machado.png", false);
            Register("tool_picareta", "Picareta Básica", "Quebra rochas e extrai minérios na mina.", ItemCategory.Tool, 0, 0, 0, "UI_HUD/icone_picareta.png", false);
            Register("tool_vara_pesca", "Vara de Pesca", "Pesca peixes na Praia, rio ou lagoa.", ItemCategory.Tool, 120, 0, 0, "UI_HUD/icone_vara_pesca.png", false);
            Register("isca_natural", "Isca Natural", "Isca fresca vendida na Loja de Pesca da Praia para atrair peixes.", ItemCategory.Resource, 15, 6, 0, "Fishing/isca_natural.png", true);
            Register("isca_especial", "Isca Especial Amazônica", "Isca artesanal brilhante para atrair peixes raros da região.", ItemCategory.Resource, 45, 18, 0, "Fishing/isca_especial.png", true);
            Register("anzol_reforcado", "Anzol Reforçado", "Anzol de aço com farpa ideal para fisgar grandes peixes.", ItemCategory.Resource, 90, 35, 0, "Fishing/anzol_reforcado.png", true);
            Register("tool_arco_simples", "Arco Simples", "Arco básico artesanal (Durabilidade: 50). Dispara flechas com precisão!", ItemCategory.Tool, 0, 45, 0, "Hunting/arco_simples.png", false);
            Register("tool_arco_reforcado", "Arco Reforçado", "Arco reforçado de Ipê e couro (Durabilidade: 100). Maior alcance e dano!", ItemCategory.Tool, 0, 110, 0, "Hunting/arco_reforcado.png", false);
            Register("tool_arco_avancado", "Arco de Obsidiana", "Arco avançado com detalhes de obsidiana e ouro (Durabilidade: 180). Máxima precisão e dano!", ItemCategory.Tool, 0, 240, 0, "Hunting/arco_avancado.png", false);
            Register("tool_facao", "Facão Amazônico", "Facão básico (Durabilidade: 45). Corta arbustos, colhe cana e defende em combate.", ItemCategory.Tool, 220, 95, 0, "UI_HUD/icone_facao.png", false);
            Register("tool_facao_reforcado", "Facão Reforçado", "Facão reforçado de aço e cobre (Durabilidade: 90). Mais resistente e poderoso!", ItemCategory.Tool, 0, 180, 0, "Tools/facao_reforcado.png", false);
            Register("tool_facao_avancado", "Facão de Obsidiana", "Facão avançado com fio vulcânico (Durabilidade: 160). Altíssimo dano e durabilidade!", ItemCategory.Tool, 0, 320, 0, "Tools/facao_avancado.png", false);
            Register("tool_lanca_madeira", "Lança de Madeira", "Lança básica artesanal (Durabilidade: 40). Alcance estendido em combate.", ItemCategory.Tool, 0, 55, 0, "Tools/lanca_madeira.png", false);
            Register("tool_lanca_reforcada", "Lança Reforçada", "Lança com ponta de ferro forjado (Durabilidade: 85). Maior dano e resistência!", ItemCategory.Tool, 0, 145, 0, "Tools/lanca_reforcada.png", false);
            Register("tool_lanca_avancada", "Lança de Obsidiana", "Lança avançada com lâmina vulcânica (Durabilidade: 150). Máximo alcance e poder!", ItemCategory.Tool, 0, 290, 0, "Tools/lanca_avancada.png", false);
            Register("item_flecha_reforcada", "Flecha Reforçada", "Flecha com ponta metálica (Durabilidade: 2 usos). Maior dano e chance de recuperação!", ItemCategory.Resource, 24, 12, 0, "Hunting/flecha_reforcada.png", true);
            Register("item_flecha_avancada", "Flecha de Obsidiana", "Flecha avançada vulcânica (Durabilidade: 3 usos). Máximo dano contra criaturas!", ItemCategory.Resource, 45, 22, 0, "Hunting/flecha_avancada.png", true);
            Register("carvao_vegetal", "Carvão Vegetal", "Produzido ao queimar madeira na fogueira. Essencial para fabricar tochas!", ItemCategory.Resource, 20, 10, 0, "Materials/carvao_vegetal.png", true);
            Register("carvao_mineral", "Carvão Mineral", "Minério escuro extraído de veios de rocha com picareta. Usado em forja e receitas avançadas.", ItemCategory.Resource, 35, 18, 0, "Materials/carvao_mineral.png", true);
            Register("silex", "Sílex", "Pedra afiada (15% ao quebrar rochas). Utilizada para acender tochas e fogueiras!", ItemCategory.Resource, 25, 12, 0, "Materials/silex.png", true);
            Register("obsidiana", "Obsidiana", "Rocha vulcânica rara e brilhante (5% ao quebrar pedras). Usada em armas avançadas!", ItemCategory.Resource, 140, 75, 0, "Materials/obsidiana.png", true);

            // Artisan Juices & Wines (5-day Barrel Fermentation — exact 5x reference ingredient value!)
            Register("suco_manga", "Suco de Manga Artesanal", "Suco encorpado fermentado no barril por 5 dias. Vale 5x os ingredientes!", ItemCategory.Crop, 0, 450, 68, "Drinks/suco_manga.png", true);
            Register("suco_jabuticaba", "Suco de Jabuticaba", "Suco artesanal de jabuticaba maturado no barril por 5 dias.", ItemCategory.Crop, 0, 400, 64, "Drinks/suco_jabuticaba.png", true);
            Register("agua_coco_artesanal", "Água de Coco Envelhecida", "Bebida tropical clarificada em barril por 5 dias.", ItemCategory.Crop, 0, 500, 72, "Drinks/agua_coco_artesanal.png", true);
            Register("vinho_jabuticaba", "Vinho de Jabuticaba", "Vinho artesanal fino produzido no barril em 5 dias.", ItemCategory.Crop, 0, 600, 82, "Drinks/vinho_jabuticaba.png", true);
            Register("vinho_manga", "Vinho de Manga Amazônico", "Vinho aromático de manga fermentado em barril por 5 dias.", ItemCategory.Crop, 0, 675, 86, "Drinks/vinho_manga.png", true);
            Register("suco_tomate", "Suco de Tomate Serrano", "Suco curado de tomates serranos em barril por 5 dias.", ItemCategory.Crop, 0, 1200, 90, "Drinks/suco_tomate.png", true);
            Register("fermentado_milho", "Fermentado de Milho Dourado", "Bebida artesanal de milho dourado maturada por 5 dias.", ItemCategory.Crop, 0, 1650, 95, "Drinks/fermentado_milho.png", true);
            Register("item_armadilha_laco", "Armadilha de Laço", "Posicione no chão para capturar animais compatíveis (Coelho, Galinha, Pato, Paca).", ItemCategory.Placeable, 0, 42, 0, "Props/armadilha_vazia.png", true);

            // Bow Ammunition & Hunting / Animal Drops
            Register("item_flecha", "Flecha de Caça", "Munição para arco (madeira, pedra, pena e fibra). Empilhável na mochila.", ItemCategory.Resource, 12, 5, 0, "Hunting/flecha_item.png", true);
            Register("pena", "Pena de Ave", "Pena leve obtida de aves da região. Usada para fabricar flechas e artesanato.", ItemCategory.Resource, 18, 9, 0, "Hunting/pena.png", true);
            Register("carne", "Carne de Caça", "Carne fresca obtida na caça. Pode ser consumida, cozida ou vendida.", ItemCategory.Crop, 0, 65, 48, "Hunting/carne.png", true);
            Register("osso", "Osso Animal", "Osso resistente utilizado em ferramentas, amuletos e artesanato.", ItemCategory.Resource, 0, 22, 0, "Hunting/osso.png", true);
            Register("pele", "Pele / Couro", "Couro animal obtido de coelhos e pacas para arcos reforçados e bolsas.", ItemCategory.Resource, 0, 75, 0, "Hunting/pele.png", true);
            Register("assado_amazonico", "Assado Amazônico", "Carne assada na brasa com ervas da floresta. Restaura muita energia!", ItemCategory.Crop, 0, 160, 95, "Hunting/carne.png", true);
            Register("omelete_caipira", "Omelete Caipira", "Omelete nutritiva preparada com ovos frescos da fazenda.", ItemCategory.Crop, 0, 140, 78, "Hunting/ovo_galinha.png", true);
            Register("bolsa_couro", "Aljava e Bolsa de Couro", "Peça de couro costurada com fibras vegetais e detalhes em osso.", ItemCategory.Resource, 0, 210, 0, "Hunting/bolsa_couro.png", true);
            Register("carne_assada", "Carne Assada na Brasa", "Carne dourada assada na fogueira. Restaura bastante fome, energia e vida!", ItemCategory.Crop, 0, 135, 65, "Furniture/carne_assada.png", true);
            // Receitas culinárias ensinadas por Lanita (A Cozinheira)
            Register("caldo_mandioca", "Caldo de Mandioca Amazônico", "Receita ensinada por Lanita. Restaura muita energia e aquece nos dias de chuva!", ItemCategory.Crop, 0, 155, 72, "Crops/mandioca_item.png", true);
            Register("moqueca_amazonica", "Moqueca Amazônica", "Prato tradicional ensinado por Lanita com tomate e pimentão.", ItemCategory.Crop, 0, 220, 88, "Hunting/carne.png", true);
            Register("bolo_milho_lanita", "Bolo de Milho da Lanita", "Bolo fofinho de milho adoçado com cana-de-açúcar.", ItemCategory.Crop, 0, 185, 76, "Crops/milho_item.png", true);
            Register("suco_maracuja_especial", "Suco Cremoso de Maracujá", "Bebida refrescante ensinada por Lanita que restaura energia e sede.", ItemCategory.Crop, 0, 175, 64, "Crops/maracuja_item.png", true);
            Register("item_cantil_couro", "Cantil de Couro", "Armazena até 4 doses de água fresca. Encha próximo a rios/córregos e beba para recuperar sede!", ItemCategory.Tool, 0, 85, 0, "Furniture/cantil_couro.png", false);

            // 60 Culturas Brasileiras (15 por Estação: Primavera, Verão, Outono e Inverno) — Sementes e Colheitas
            for (int ci = 0; ci < VilaYacanto.Farming.CropCatalog.All.Count; ci++)
            {
                VilaYacanto.Farming.CropDefinition cd = VilaYacanto.Farming.CropCatalog.All[ci];
                string seedDesc = string.Format("{0} | Época: {1} ({2} dias).", cd.Description, cd.GetSeasonsDisplay(), cd.DaysToGrow);
                Register(cd.SeedId, cd.SeedName, seedDesc, ItemCategory.Seed, cd.SeedBuyPrice, Math.Max(4, cd.SeedBuyPrice / 2), 0, cd.SeedSpriteKey, true);
                Register(cd.CropId, cd.Name, cd.Description, ItemCategory.Crop, 0, cd.HarvestSellPrice, cd.EnergyRestore, cd.ItemSpriteKey, true);
            }
            Register("manga", "Manga Madura", "Fruta doce colhida de mangueiras da fazenda.", ItemCategory.Crop, 0, 45, 35, "Recursos_Flora/manga.png", true);
            Register("jabuticaba", "Jabuticaba Doce", "Frutinhas escuras típicas do Brasil.", ItemCategory.Crop, 0, 40, 30, "Recursos_Flora/jabuticaba.png", true);
            Register("coco", "Coco Fresco", "Coco tropical refrescante colhido de coqueiros.", ItemCategory.Crop, 0, 50, 40, "Recursos_Flora/coco.png", true);

            // Resources & Minerals
            Register("madeira", "Madeira", "Tronco de madeira para construção e venda.", ItemCategory.Resource, 25, 10, 0, "Recursos_Madeira/item_madeira.png", true);
            Register("fibra", "Fibra Vegetal", "Fibras naturais coletadas de arbustos silvestres.", ItemCategory.Resource, 15, 8, 0, "Recursos_Flora/fibra.png", true);
            Register("pedra", "Pedra", "Rocha bruta extraída com picareta.", ItemCategory.Resource, 25, 10, 0, "Recursos_Pedra/rocha_comum.png", true);
            Register("minerio_cobre", "Minério de Cobre", "Minério avermelhado usado pelo Ferreiro Bastião.", ItemCategory.Resource, 90, 40, 0, "Recursos_Pedra/minerio_cobre.png", true);
            Register("minerio_ferro", "Minério de Ferro", "Minério resistente das profundezas da mina.", ItemCategory.Resource, 160, 75, 0, "Recursos_Pedra/minerio_ferro.png", true);
            Register("minerio_ouro", "Minério de Ouro", "Metal precioso e raro da mina de Yacanto.", ItemCategory.Resource, 320, 150, 0, "Recursos_Pedra/minerio_ouro.png", true);
            Register("concha", "Concha Marinha", "Concha coletada na areia da Praia de Yacanto.", ItemCategory.Resource, 0, 50, 15, "Bioma_Praia/concha.png", true);

            // Amazonian & Masonry Construction Materials
            Register("argila", "Argila Amazônica", "Argila úmida coletada próxima a córregos e margens.", ItemCategory.Resource, 15, 8, 0, "Materials/argila.png", true);
            Register("barro", "Barro Preparado", "Barro misturado com água e fibras para alvenaria.", ItemCategory.Resource, 25, 12, 0, "Materials/barro.png", true);
            Register("tijolo_cru", "Tijolo de Barro Cru", "Tijolo moldado e seco ao sol, pronto para o forno.", ItemCategory.Resource, 30, 15, 0, "Materials/tijolo_cru.png", true);
            Register("tijolo_queimado", "Tijolo Queimado", "Tijolo resistente cozido no forno de alvenaria.", ItemCategory.Resource, 55, 28, 0, "Materials/tijolo_queimado.png", true);
            Register("areia", "Areia de Rio", "Areia fina utilizada em argamassa e acabamentos.", ItemCategory.Resource, 12, 6, 0, "Materials/areia.png", true);
            Register("cal", "Cal Artesanal", "Cal queimada para reboco e fortalecimento de paredes.", ItemCategory.Resource, 40, 20, 0, "Materials/cal.png", true);
            Register("tabua", "Tábua de Madeira", "Tábua serrada na carpintaria para pisos e paredes.", ItemCategory.Resource, 28, 14, 0, "Materials/tabua.png", true);
            Register("viga", "Viga Estrutural", "Viga robusta de madeira amazônica para pilares e telhado.", ItemCategory.Resource, 50, 25, 0, "Materials/viga.png", true);
            Register("palha", "Palha de Palmeira", "Folhas secas de palmeira para cobertura tropical.", ItemCategory.Resource, 14, 7, 0, "Materials/palha.png", true);
            Register("telha_palha", "Cobertura de Palha", "Módulo trançado de palha resistente à chuva amazônica.", ItemCategory.Resource, 42, 20, 0, "Materials/telha_palha.png", true);
            Register("cipo", "Cipó Amazônico", "Cipó flexível da floresta usado em amarrações estruturais.", ItemCategory.Resource, 18, 9, 0, "Materials/cipo.png", true);

            // 6 Brazilian Tree Species Woods
            Register("madeira_ipe_amarelo", "Madeira de Ipê-Amarelo", "Madeira resistente de tons quentes dourados.", ItemCategory.Resource, 35, 16, 0, "Materials/madeira_ipe_amarelo.png", true);
            Register("madeira_ipe_roxo", "Madeira de Ipê-Roxo", "Madeira densa de tons escuros e avermelhados.", ItemCategory.Resource, 45, 22, 0, "Materials/madeira_ipe_roxo.png", true);
            Register("madeira_mangueira", "Madeira de Mangueira", "Madeira regional de tons médios e textura natural.", ItemCategory.Resource, 30, 14, 0, "Materials/madeira_mangueira.png", true);
            Register("madeira_jabuticabeira", "Madeira de Jabuticabeira", "Madeira escura de textura compacta e firme.", ItemCategory.Resource, 40, 18, 0, "Materials/madeira_jabuticabeira.png", true);
            Register("madeira_coqueiro", "Madeira de Coqueiro", "Madeira fibrosa com aparência tropical.", ItemCategory.Resource, 32, 15, 0, "Materials/madeira_coqueiro.png", true);
            Register("madeira_pau_brasil", "Madeira Reaproveitada de Pau-Brasil", "Madeira nobre avermelhada intensa obtida sem cortar árvores protegidas.", ItemCategory.Resource, 65, 30, 0, "Materials/madeira_pau_brasil.png", true);

            // 48 Species-Specific Modular Building Blocks
            string[,] woodSpecies =
            {
                { "ipe_amarelo", "Ipê-Amarelo" },
                { "ipe_roxo", "Ipê-Roxo" },
                { "mangueira", "Mangueira" },
                { "jabuticabeira", "Jabuticabeira" },
                { "coqueiro", "Coqueiro" },
                { "pau_brasil", "Pau-Brasil" }
            };
            for (int s = 0; s < woodSpecies.GetLength(0); s++)
            {
                string sid = woodSpecies[s, 0];
                string sname = woodSpecies[s, 1];
                Register("mod_piso_" + sid, "Chão de " + sname, "Piso modular de madeira de " + sname + ".", ItemCategory.Placeable, 0, 18, 0, "Modular/mod_piso_" + sid + ".png", true);
                Register("mod_parede_" + sid, "Parede de " + sname, "Parede modular completa de " + sname + ".", ItemCategory.Placeable, 0, 22, 0, "Modular/mod_parede_" + sid + ".png", true);
                Register("mod_parede_porta_" + sid, "Vão de Porta (" + sname + ")", "Parede com abertura para porta em " + sname + ".", ItemCategory.Placeable, 0, 22, 0, "Modular/mod_parede_porta_" + sid + ".png", true);
                Register("mod_parede_janela_" + sid, "Vão de Janela (" + sname + ")", "Parede com abertura para janela em " + sname + ".", ItemCategory.Placeable, 0, 22, 0, "Modular/mod_parede_janela_" + sid + ".png", true);
                Register("mod_porta_" + sid, "Porta de " + sname, "Porta funcional (abre e fecha) em " + sname + ".", ItemCategory.Placeable, 0, 28, 0, "Modular/mod_porta_" + sid + ".png", true);
                Register("mod_janela_" + sid, "Janela de " + sname, "Janela modular em madeira de " + sname + ".", ItemCategory.Placeable, 0, 22, 0, "Modular/mod_janela_" + sid + ".png", true);
                Register("mod_telhado_" + sid, "Telhado de " + sname, "Telhado principal em madeira de " + sname + ".", ItemCategory.Placeable, 0, 22, 0, "Modular/mod_telhado_" + sid + ".png", true);
                Register("mod_telhado_incl_" + sid, "Cumeeira / Inclinado (" + sname + ")", "Telhado inclinado e cumeeira em " + sname + ".", ItemCategory.Placeable, 0, 22, 0, "Modular/mod_telhado_incl_" + sid + ".png", true);
            }

            // Craftable Placeable Objects
            Register("item_barril", "Barril de Madeira", "Coloque no mundo ([Espaço]) para armazenar 12 itens.", ItemCategory.Placeable, 0, 45, 0, "Props/barrel.png", true);
            Register("item_bau", "Baú de Madeira", "Baú funcional com 12 slots de armazenamento.", ItemCategory.Placeable, 0, 50, 0, "Casa_Player/bau_vendas.png", true);
            Register("item_caixa", "Caixa de Armazenamento", "Caixote funcional para estocar recursos.", ItemCategory.Placeable, 0, 25, 0, "Props/crate.png", true);
            Register("item_cesto", "Cesto de Fibras", "Cesto artesanal trançado para guardar itens.", ItemCategory.Placeable, 0, 22, 0, "Props/cesto_fibras.png", true);
            Register("item_prateleira", "Prateleira / Armário", "Armário de madeira para organizar objetos.", ItemCategory.Placeable, 0, 45, 0, "Interior/bookshelf.png", true);
            Register("item_cama", "Cama Simples", "Cama amazônica para mobiliar sua residência.", ItemCategory.Placeable, 0, 75, 0, "Casa_Player/cama.png", true);
            Register("item_mesa", "Mesa de Madeira", "Mesa artesanal para sua casa.", ItemCategory.Placeable, 0, 48, 0, "Interior/table.png", true);
            Register("item_cadeira", "Cadeira de Madeira", "Cadeira rústica de madeira e fibras.", ItemCategory.Placeable, 0, 28, 0, "Interior/chair.png", true);
            Register("item_banco", "Banco de Madeira", "Banco rural para pátios e varandas.", ItemCategory.Placeable, 0, 32, 0, "Props/bench.png", true);
            Register("item_bancada_crafting", "Bancada de Crafting", "Posicione e interaja ([E]) para fabricar objetos.", ItemCategory.Placeable, 0, 60, 0, "Interior/workbench.png", true);
            Register("item_cerca", "Cerca de Madeira", "Cerca rural para delimitar áreas da propriedade.", ItemCategory.Placeable, 0, 12, 0, "Props/fence_h.png", true);
            Register("item_portao", "Portão de Madeira", "Portão atravessável para cercados.", ItemCategory.Placeable, 0, 24, 0, "Props/gate.png", true);
            Register("item_poste", "Poste de Iluminação", "Ilumina sua propriedade durante a noite.", ItemCategory.Placeable, 0, 30, 0, "Bioma_Vila/poste_luz.png", true);
            Register("item_placa", "Placa de Madeira", "Placa decorativa rural.", ItemCategory.Placeable, 0, 16, 0, "Props/street_sign.png", true);
            Register("item_galinheiro", "Galinheiro Amazônico", "Abrigo rural para criação de aves.", ItemCategory.Placeable, 0, 95, 0, "Construction/galinheiro.png", true);
            Register("item_abrigo_animais", "Abrigo para Animais", "Cobertura de palha protegendo animais.", ItemCategory.Placeable, 0, 85, 0, "Construction/abrigo_animais.png", true);
            Register("item_deposito", "Depósito de Ferramentas", "Pequeno galpão de armazenamento rural.", ItemCategory.Placeable, 0, 90, 0, "Construction/deposito.png", true);
            Register("item_tocha", "Tocha Amazônica", "Ilumina o ambiente ao redor à noite.", ItemCategory.Placeable, 0, 14, 0, "Props/torch.png", true);
            Register("item_poste_tocha", "Poste de Tocha", "Poste rústico de madeira com tocha no topo. Ilumina caminhos, plantações e protege a fazenda à noite.", ItemCategory.Placeable, 0, 32, 0, "Furniture/poste_tocha.png", true);
            Register("item_luminaria", "Luminária de Canto", "Luminária aconchegante para interiores.", ItemCategory.Placeable, 0, 28, 0, "Interior/lamp.png", true);
            Register("item_caixa_plantio", "Caixa de Plantio", "Canteiro elevado de madeira.", ItemCategory.Placeable, 0, 30, 0, "Props/mini_garden.png", true);
            Register("item_composteira", "Composteira Orgânica", "Transforma folhas e fibras em adubo.", ItemCategory.Placeable, 0, 35, 0, "Props/composteira.png", true);
            Register("item_secador", "Secador Simples", "Seca folhas e palha ao ar livre.", ItemCategory.Placeable, 0, 28, 0, "Props/secador.png", true);

            // New Craftable Rural Furniture (moveis reference) & Interactive Campfire
            Register("item_fogueira", "Fogueira de Acampamento", "Ilumina à noite e permite assar carnes cruas em Carne Assada ([E]).", ItemCategory.Placeable, 0, 45, 0, "Furniture/fogueira_0.png", true);
            Register("item_cama_rural", "Cama Rural de Madeira", "Cama artesanal com colcha xadrez vermelha e estrutura de madeira.", ItemCategory.Placeable, 0, 95, 0, "Furniture/cama_rural.png", true);
            Register("item_mesa_madeira", "Mesa de Jantar Rural", "Mesa robusta de madeira com toalha xadrez artesanal.", ItemCategory.Placeable, 0, 65, 0, "Furniture/mesa_madeira.png", true);
            Register("item_mesa_pequena", "Mesa Pequena de Apoio", "Mesinha quadrada de madeira para cantos e varandas.", ItemCategory.Placeable, 0, 38, 0, "Furniture/mesa_pequena.png", true);
            Register("item_cadeira_madeira", "Cadeira de Madeira Maciça", "Cadeira artesanal com encosto torneado.", ItemCategory.Placeable, 0, 32, 0, "Furniture/cadeira_madeira.png", true);
            Register("item_banco_madeira", "Banco Rústico de Madeira", "Banco longo de madeira ideal para salas e pátios.", ItemCategory.Placeable, 0, 40, 0, "Furniture/banco_madeira.png", true);
            Register("item_armario_madeira", "Armário de Madeira", "Armário amplo com portas duplas e 12 espaços de armazenamento.", ItemCategory.Placeable, 0, 88, 0, "Furniture/armario_madeira.png", true);
            Register("item_estante_livros", "Estante de Livros", "Estante de madeira repleta de livros e anotações.", ItemCategory.Placeable, 0, 72, 0, "Furniture/estante_livros.png", true);
            Register("item_bau_madeira", "Baú Reforçado de Madeira", "Baú de madeira com ferragens escuras e 12 espaços.", ItemCategory.Placeable, 0, 68, 0, "Furniture/bau_madeira.png", true);
            Register("item_prateleira_parede", "Prateleira de Parede", "Prateleira artesanal de madeira para utensílios e decoração.", ItemCategory.Placeable, 0, 34, 0, "Furniture/prateleira_parede.png", true);
            Register("item_bancada_trabalho", "Bancada de Trabalho", "Bancada robusta de madeira com ferramentas. Interaja ([E]) para fabricar!", ItemCategory.Placeable, 0, 78, 0, "Furniture/bancada_trabalho.png", true);
            Register("item_bancada_cozinha", "Bancada de Cozinha", "Balcão rural de madeira para preparo de alimentos.", ItemCategory.Placeable, 0, 74, 0, "Furniture/bancada_cozinha.png", true);
            Register("item_bancada_artesanato", "Bancada de Artesanato", "Mesa de artesão com ferramentas finas. Interaja ([E]) para fabricar!", ItemCategory.Placeable, 0, 76, 0, "Furniture/bancada_artesanato.png", true);
            Register("item_sofa_couro", "Sofá de Couro", "Sofá confortável estofado em couro rústico.", ItemCategory.Placeable, 0, 110, 0, "Furniture/sofa_couro.png", true);
            Register("item_vaso_planta", "Vaso de Planta", "Vaso de barro artesanal com folhagem tropical.", ItemCategory.Placeable, 0, 26, 0, "Furniture/vaso_planta.png", true);
            Register("item_tapete_artesanal", "Tapete Artesanal", "Tapete tecido com bordas rústicas (caminhável).", ItemCategory.Placeable, 0, 30, 0, "Furniture/tapete_artesanal.png", true);

            // Masonry & Carpentry Production Stations
            Register("station_barro", "Área de Preparação do Barro", "Misture argila + água para fazer Barro Preparado.", ItemCategory.Placeable, 0, 50, 0, "Construction/station_barro.png", true);
            Register("station_molde", "Molde de Tijolos", "Molda barro em Tijolos Crus que secam ao sol.", ItemCategory.Placeable, 0, 55, 0, "Construction/station_molde_dry.png", true);
            Register("station_forno", "Forno de Queima", "Queima Tijolos Crus com madeira em Tijolos Queimados.", ItemCategory.Placeable, 0, 85, 0, "Construction/station_forno_idle.png", true);
            Register("station_carpintaria", "Bancada de Carpintaria", "Produz tábuas, vigas e coberturas de palha.", ItemCategory.Placeable, 0, 65, 0, "Construction/station_carpintaria.png", true);

            // Tinkerlands-Style Modular Building Pieces (Reference Red-Wood / Brick Pixel Art Standard)
            Register("mod_fundacao_madeira", "Fundação de Madeira", "Base elevada de madeira avermelhada para sustentar pisos e paredes.", ItemCategory.Placeable, 0, 15, 0, "Modular/mod_fundacao_madeira.png", true);
            Register("mod_fundacao_pedra", "Fundação de Pedra", "Base sólida de alvenaria e pedra.", ItemCategory.Placeable, 0, 18, 0, "Modular/mod_fundacao_pedra.png", true);
            Register("mod_fundacao_tijolos", "Fundação de Tijolos", "Base reforçada de tijolos artesanais.", ItemCategory.Placeable, 0, 22, 0, "Modular/mod_fundacao_tijolos.png", true);
            Register("mod_piso_madeira", "Piso de Madeira", "Piso interno de tábuas de madeira escura.", ItemCategory.Placeable, 0, 14, 0, "Modular/mod_piso_madeira.png", true);
            Register("mod_piso_madeira_reforcada", "Piso de Madeira Reforçada", "Tábuas escuras reforçadas com pinos de acabamento.", ItemCategory.Placeable, 0, 20, 0, "Modular/mod_piso_madeira_reforcada.png", true);
            Register("mod_piso_tijolos", "Piso de Tijolos", "Piso modular de tijolos artesanais assentados.", ItemCategory.Placeable, 0, 22, 0, "Modular/mod_piso_tijolos.png", true);
            Register("mod_piso_pedra", "Piso de Pedra", "Lajotas de pedra resistentes.", ItemCategory.Placeable, 0, 16, 0, "Modular/mod_piso_pedra.png", true);
            Register("mod_piso_barro", "Piso de Barro Compactado", "Piso tradicional amazônico de barro batido.", ItemCategory.Placeable, 0, 12, 0, "Modular/mod_piso_barro.png", true);
            Register("mod_escada", "Escada de Acesso", "Degraus de madeira avermelhada para entrada ou varanda.", ItemCategory.Placeable, 0, 16, 0, "Modular/mod_escada.png", true);
            Register("mod_varanda", "Deck de Varanda", "Piso de varanda em madeira com acabamento frontal.", ItemCategory.Placeable, 0, 15, 0, "Modular/mod_varanda.png", true);
            Register("mod_parede_madeira", "Parede de Madeira Avermelhada", "Parede modular de madeira avermelhada com contornos definidos.", ItemCategory.Placeable, 0, 18, 0, "Modular/mod_parede_madeira.png", true);
            Register("mod_parede_tabuas", "Parede de Madeira Reforçada", "Parede modular de tábuas serradas reforçadas.", ItemCategory.Placeable, 0, 20, 0, "Modular/mod_parede_tabuas.png", true);
            Register("mod_parede_barro", "Parede de Barro", "Parede artesanal de taipa e barro.", ItemCategory.Placeable, 0, 20, 0, "Modular/mod_parede_barro.png", true);
            Register("mod_parede_tijolo", "Parede de Tijolos Artesanais", "Parede de tijolos artesanais queimados com rejunte escuro.", ItemCategory.Placeable, 0, 28, 0, "Modular/mod_parede_tijolo.png", true);
            Register("mod_parede_decorativa", "Parede de Madeira Decorativa", "Parede de madeira avermelhada com detalhes entalhados.", ItemCategory.Placeable, 0, 26, 0, "Modular/mod_parede_decorativa.png", true);
            Register("mod_parede_janela", "Parede com Abertura de Janela", "Parede modular com vão para encaixar janelas.", ItemCategory.Placeable, 0, 20, 0, "Modular/mod_parede_janela.png", true);
            Register("mod_parede_porta", "Parede com Abertura de Porta", "Parede modular com portal estrutural para instalar portas.", ItemCategory.Placeable, 0, 22, 0, "Modular/mod_parede_porta.png", true);
            Register("mod_pilar_madeira", "Pilar de Madeira", "Coluna estrutural de madeira avermelhada para cantos.", ItemCategory.Placeable, 0, 16, 0, "Modular/mod_pilar_madeira.png", true);
            Register("mod_coluna_pedra", "Coluna de Pedra", "Pilar reforçado de pedra para fachadas e varandas.", ItemCategory.Placeable, 0, 20, 0, "Modular/mod_coluna_pedra.png", true);
            Register("mod_cerca_madeira", "Cerca Modular de Madeira", "Cerca de madeira avermelhada alinhada à grade modular.", ItemCategory.Placeable, 0, 14, 0, "Modular/mod_cerca_madeira.png", true);
            Register("mod_moldura_madeira", "Moldura de Madeira", "Acabamento de moldura em madeira para paredes e fachadas.", ItemCategory.Placeable, 0, 16, 0, "Modular/mod_moldura_madeira.png", true);
            Register("mod_decoracao_madeira", "Elemento Decorativo de Madeira", "Ornamento entalhado de madeira para fachadas e interiores.", ItemCategory.Placeable, 0, 18, 0, "Modular/mod_decoracao_madeira.png", true);
            Register("mod_porta_simples", "Porta Simples de Madeira", "Porta de madeira integrada à parede (abre ao atravessar!).", ItemCategory.Placeable, 0, 24, 0, "Modular/mod_porta_simples.png", true);
            Register("mod_porta_reforcada", "Porta Reforçada", "Porta robusta de madeira avermelhada com ferragens.", ItemCategory.Placeable, 0, 32, 0, "Modular/mod_porta_reforcada.png", true);
            Register("mod_janela_madeira", "Janela Pequena", "Janela pequena com moldura de madeira integrada à parede.", ItemCategory.Placeable, 0, 18, 0, "Modular/mod_janela_madeira.png", true);
            Register("mod_janela_grande", "Janela Grande", "Janela ampla com moldura de madeira e travessa central.", ItemCategory.Placeable, 0, 24, 0, "Modular/mod_janela_grande.png", true);
            Register("mod_janela_veneziana", "Janela com Moldura de Madeira", "Janela detalhada com venezianas e moldura de madeira.", ItemCategory.Placeable, 0, 22, 0, "Modular/mod_janela_veneziana.png", true);
            Register("mod_viga_horizontal", "Viga Horizontal", "Viga superior de sustentação de telhado.", ItemCategory.Placeable, 0, 18, 0, "Modular/mod_viga_horizontal.png", true);
            Register("mod_viga_sustentacao", "Viga de Sustentação", "Treliça estrutural para telhados.", ItemCategory.Placeable, 0, 22, 0, "Modular/mod_viga_sustentacao.png", true);
            Register("mod_telhado_palha", "Telhado de Palha", "Cobertura de palha trançada (oculta ao entrar na casa!).", ItemCategory.Placeable, 0, 16, 0, "Modular/mod_telhado_palha.png", true);
            Register("mod_telhado_madeira", "Telhado de Madeira Avermelhada", "Telhado vermelho-terracota de tábuas definidas.", ItemCategory.Placeable, 0, 18, 0, "Modular/mod_telhado_madeira.png", true);
            Register("mod_telhado_tabuas", "Telhado de Tábuas", "Cobertura modular de tábuas verticais em tons de terracota.", ItemCategory.Placeable, 0, 20, 0, "Modular/mod_telhado_tabuas.png", true);
            Register("mod_telhado_telhas", "Telhado de Barro", "Cobertura modular de telhas de barro artesanais.", ItemCategory.Placeable, 0, 24, 0, "Modular/mod_telhado_telhas.png", true);
            Register("mod_telhado_horizontal", "Telhado Horizontal", "Peça modular de telhado com tábuas horizontais.", ItemCategory.Placeable, 0, 20, 0, "Modular/mod_telhado_horizontal.png", true);
            Register("mod_telhado_vertical", "Telhado Vertical", "Peça modular de telhado com tábuas verticais.", ItemCategory.Placeable, 0, 20, 0, "Modular/mod_telhado_vertical.png", true);
            Register("mod_telhado_inclinado", "Acabamento de Beiral", "Beiral inclinado de telhado com sombra frontal.", ItemCategory.Placeable, 0, 16, 0, "Modular/mod_telhado_inclinado.png", true);
            Register("mod_telhado_canto", "Cantos e Junções de Telhado", "Acabamento modular de canto e junção de telhado.", ItemCategory.Placeable, 0, 18, 0, "Modular/mod_telhado_canto.png", true);

            // Craftable Natural Terrain Blocks (unified with the rio.jpg pixel-art world palette)
            Register("mod_bloco_grama", "Bloco de Grama Natural", "Bloco de grama exuberante com tufos em pixel art.", ItemCategory.Placeable, 0, 8, 0, "Modular/mod_bloco_grama.png", true);
            Register("mod_bloco_terra", "Bloco de Terra Batida", "Bloco de terra compactada com pedriscos naturais.", ItemCategory.Placeable, 0, 8, 0, "Modular/mod_bloco_terra.png", true);
            Register("mod_bloco_areia", "Bloco de Areia Fina", "Bloco de areia dourada costeira com ondulações.", ItemCategory.Placeable, 0, 8, 0, "Modular/mod_bloco_areia.png", true);
            Register("mod_bloco_pedra", "Bloco de Pedra Lavrada", "Bloco de pedra artesanal estilo ponte antiga.", ItemCategory.Placeable, 0, 14, 0, "Modular/mod_bloco_pedra.png", true);
            Register("mod_bloco_agua", "Bloco de Água Cristalina", "Bloco decorativo de água azul-turquesa com brilhos.", ItemCategory.Placeable, 0, 12, 0, "Modular/mod_bloco_agua.png", true);

            // Admin World-Object Items (Trees, Rocks, Lamps & Decorative Props picked up or placed back by Admin!)
            Register("admin_tree_IpeAmarelo", "Árvore: Ipê Amarelo", "Muda adulta de Ipê Amarelo pronta para replantio em qualquer bioma.", ItemCategory.Placeable, 0, 0, 0, "Arvores_Brasileiras/ipe_amarelo.png", true);
            Register("admin_tree_IpeRoxo", "Árvore: Ipê Roxo", "Muda adulta de Ipê Roxo pronta para replantio em qualquer bioma.", ItemCategory.Placeable, 0, 0, 0, "Arvores_Brasileiras/ipe_roxo.png", true);
            Register("admin_tree_Mangueira", "Árvore: Mangueira", "Muda adulta de Mangueira pronta para replantio em qualquer bioma.", ItemCategory.Placeable, 0, 0, 0, "Arvores_Brasileiras/mangueira.png", true);
            Register("admin_tree_Jabuticabeira", "Árvore: Jabuticabeira", "Muda adulta de Jabuticabeira pronta para replantio em qualquer bioma.", ItemCategory.Placeable, 0, 0, 0, "Arvores_Brasileiras/jabuticabeira.png", true);
            Register("admin_tree_Coqueiro", "Árvore: Coqueiro", "Muda adulta de Coqueiro pronta para replantio em qualquer bioma.", ItemCategory.Placeable, 0, 0, 0, "Arvores_Brasileiras/coqueiro.png", true);
            Register("admin_tree_PauBrasil", "Árvore: Pau-Brasil", "Muda adulta de Pau-Brasil pronta para replantio em qualquer bioma.", ItemCategory.Placeable, 0, 0, 0, "Arvores_Brasileiras/pau_brasil.png", true);
            Register("admin_rock_comum", "Rocha Natural", "Pedra de cenário recolhida para reposicionamento.", ItemCategory.Placeable, 0, 0, 0, "Recursos_Pedra/rocha_comum.png", true);
            Register("admin_prop_Lamp", "Poste de Iluminação", "Poste de luz recolhido do mapa (emite luz quente à noite).", ItemCategory.Placeable, 0, 0, 0, "Furniture/poste_luz.png", true);
            Register("admin_prop_Bench", "Banco de Praça", "Banco de madeira recolhido do cenário.", ItemCategory.Placeable, 0, 0, 0, "Furniture/banco_madeira.png", true);
            Register("admin_prop_Barrel", "Barril de Cenário", "Barril de madeira recolhido do cenário.", ItemCategory.Placeable, 0, 0, 0, "Furniture/barril.png", true);
            Register("admin_prop_Crate", "Caixa de Cenário", "Caixa de madeira recolhida do cenário.", ItemCategory.Placeable, 0, 0, 0, "Furniture/caixa_armazenamento.png", true);
            Register("admin_prop_FlowerBed", "Canteiro de Flores", "Canteiro florido recolhido do cenário.", ItemCategory.Placeable, 0, 0, 0, "Furniture/vaso_planta.png", true);
            Register("admin_prop_Wildflowers", "Flores Silvestres", "Tufo de flores silvestres recolhido do cenário.", ItemCategory.Placeable, 0, 0, 0, "Furniture/vaso_planta.png", true);
            Register("admin_prop_FenceH", "Cerca Horizontal", "Segmento de cerca recolhido do cenário.", ItemCategory.Placeable, 0, 0, 0, "Modular/mod_cerca_madeira.png", true);
            Register("admin_prop_FenceV", "Cerca Vertical", "Segmento de cerca vertical recolhido do cenário.", ItemCategory.Placeable, 0, 0, 0, "Modular/mod_cerca_madeira.png", true);
            Register("admin_prop_FallenLog", "Tronco Caído", "Tronco decorativo recolhido do cenário.", ItemCategory.Placeable, 0, 0, 0, "Recursos_Madeira/tronco_madeira.png", true);
            Register("admin_prop_Mushroom", "Cogumelo Silvestre", "Cogumelo decorativo recolhido do cenário.", ItemCategory.Placeable, 0, 0, 0, "Furniture/vaso_planta.png", true);
            Register("admin_prop_Generic", "Objeto Decorativo", "Objeto decorativo recolhido do mapa para reposicionamento.", ItemCategory.Placeable, 0, 0, 0, "Furniture/caixa_armazenamento.png", true);

            FishInventory.RegisterAllFishAndAnimalProducts(this);

            // Itens especiais da Floresta do Templo, Caipora e Dez Altares (v3.0.0)
            Register("flor_lua_noturna",  "Flor-da-Lua Noturna",     "Flor bioluminescente rara colhida apenas durante a noite na Floresta do Templo.", ItemCategory.Resource, 0, 140, 15, "Temple/flor_lua_noturna.png", true);
            Register("essencia_espiritual","Essência Espiritual",    "Fragmento luminoso de energia deixado por espíritos guardiões da mata.", ItemCategory.Resource, 0, 220, 0, "Temple/essencia_espiritual.png", true);
            Register("selo_caipora",      "Selo da Caipora",         "Relíquia espiritual concedida pela Caipora ao provar respeito pela natureza.", ItemCategory.Resource, 0, 0, 0, "Temple/selo_caipora.png", true);
            Register("madeira_ancestral", "Madeira Ancestral",       "Madeira milenar perfumada das árvores gigantes da Floresta do Templo.", ItemCategory.Resource, 0, 120, 0, "Recursos_Madeira/madeira.png", true);
            Register("minerio_celeste",   "Minério Celeste",         "Minério raro de brilho azulado encontrado nas camadas profundas após o Altar 4.", ItemCategory.Resource, 0, 260, 0, "Recursos_Pedra/minerio_ouro.png", true);

            for (int a = 1; a <= 9; a++)
            {
                Register("reliquia_altar_" + a,
                    "Relíquia do Altar " + a,
                    "Símbolo sagrado concedido pela restauração do Altar " + a + " no Templo Asteca. Necessário no Altar 10.",
                    ItemCategory.Resource, 0, 0, 0, "Temple/reliquia_altar.png", true);
            }

            // Itens, comidas típicas e recompensas das 8 Festividades Brasileiras (v3.2.0)
            Register("coroa_flores",           "Coroa de Flores",          "Recompensa do Festival das Flores da Primavera.", ItemCategory.Resource, 0, 180, 0, "Festivals/coroa_flores.png", true);
            Register("vaso_floral_raro",       "Vaso Floral Raro",         "Vaso decorativo especial do Festival das Flores.", ItemCategory.Placeable, 0, 220, 0, "Furniture/vaso_planta.png", true);
            Register("cesta_pascoa",           "Cesta de Páscoa",          "Cesta recheada de chocolates artesanais da Lanita.", ItemCategory.Crop, 0, 210, 65, "Festivals/cesta_pascoa.png", true);
            Register("chocolate_artesanal",    "Chocolate Artesanal",      "Doce de cacau amazônico preparado na Páscoa.", ItemCategory.Crop, 0, 140, 45, "Festivals/cesta_pascoa.png", true);
            Register("mascara_carnaval",       "Máscara de Carnaval",      "Máscara festiva colorida do Carnaval de Vila Yacanto.", ItemCategory.Resource, 0, 190, 0, "Festivals/mascara_carnaval.png", true);
            Register("tamborim_decorativo",    "Tamborim Decorativo",      "Instrumento de percussão do bloco de Carnaval.", ItemCategory.Resource, 0, 200, 0, "Festivals/mascara_carnaval.png", true);
            Register("trofeu_pesca_verao",     "Troféu de Pesca do Rio",   "Troféu comemorativo da Festa de Verão e do Rio.", ItemCategory.Resource, 0, 260, 0, "Festivals/trofeu_festivo.png", true);
            Register("isca_dourada",           "Isca Dourada",             "Isca especial premiada no Torneio de Pesca.", ItemCategory.Resource, 0, 150, 0, "Festivals/trofeu_festivo.png", true);
            Register("trofeu_colheita",        "Troféu da Maior Colheita", "Premiação do Festival da Colheita de Outono.", ItemCategory.Resource, 0, 280, 0, "Festivals/trofeu_festivo.png", true);
            Register("semente_rara_outono",    "Semente Rara do Outono",   "Semente especial obtida no Festival da Colheita.", ItemCategory.Seed, 0, 120, 0, "Plantacoes/semente_abobora.png", true);
            Register("mascara_folclorica",     "Máscara Folclórica",       "Peça artística da Noite do Folclore Brasileiro.", ItemCategory.Resource, 0, 220, 0, "Festivals/mascara_folclorica.png", true);
            Register("livro_lendas_yacanto",   "Livro de Lendas do Vale",  "Coletânea respeitosa de histórias do folclore brasileiro.", ItemCategory.Resource, 0, 240, 0, "Festivals/mascara_folclorica.png", true);
            Register("chapeu_palha_junino",    "Chapéu de Palha Junino",   "Traje típico da Festa Junina de Vila Yacanto.", ItemCategory.Resource, 0, 180, 0, "Festivals/chapeu_junino.png", true);
            Register("bandeirinhas_decorativas","Bandeirinhas Juninas",    "Decoração colorida de São João para sua fazenda.", ItemCategory.Placeable, 0, 160, 0, "Festivals/chapeu_junino.png", true);
            Register("pamonha_junina",         "Pamonha Quentinha",        "Comida típica de milho da Festa Junina (+55 energia).", ItemCategory.Crop, 40, 25, 55, "Festivals/comida_junina.png", true);
            Register("canjica_junina",         "Canjica Cremosa",          "Doce típico junino preparado pela Lanita (+50 energia).", ItemCategory.Crop, 38, 22, 50, "Festivals/comida_junina.png", true);
            Register("pacoca_junina",          "Paçoca de Amendoim",       "Clássico doce junino brasileiro (+35 energia).", ItemCategory.Crop, 25, 15, 35, "Festivals/comida_junina.png", true);
            Register("quentao_sem_alcool",     "Quentão Sem Álcool",       "Bebida quente de gengibre e especiarias da Festa Junina (+45 energia).", ItemCategory.Crop, 35, 20, 45, "Festivals/comida_junina.png", true);
            Register("presente_natal_vila",    "Presente de Natal da Vila","Presente comunitário especial do Natal de Vila Yacanto.", ItemCategory.Resource, 0, 300, 0, "Festivals/presente_natal.png", true);
            Register("lanterna_ano_novo",      "Lanterna de Ano Novo",     "Lembrança dourada e branca do Réveillon da Vila.", ItemCategory.Placeable, 0, 280, 0, "Festivals/presente_natal.png", true);
        }

        private void Register(string id, string name, string desc, ItemCategory cat, int buy, int sell, int energy, string sprite, bool stackable)
        {
            bool isTool = (cat == ItemCategory.Tool);
            Catalog[id] = new ItemDefinition
            {
                Id = id,
                Name = name,
                Description = desc,
                Category = cat,
                BuyPrice = buy,
                SellPrice = sell,
                EnergyRestore = energy,
                SpriteKey = sprite,
                Stackable = !isTool && stackable,
                MaxStack = (!isTool && stackable) ? DefaultMaxStack : 1
            };
        }

        public void ClearAllSlots()
        {
            for (int i = 0; i < TotalSlots; i++)
                Slots[i].Clear();
            WateringCanWater = MaxWateringCanWater;
            LastFullBackpackMessage = "";
        }

        public void CycleHotbarSlot(int direction)
        {
            // direction > 0 (scroll up): next slot; direction < 0 (scroll down): previous slot
            if (direction > 0)
                SelectedHotbarIndex = (SelectedHotbarIndex + 1) % HotbarSize;
            else if (direction < 0)
                SelectedHotbarIndex = (SelectedHotbarIndex - 1 + HotbarSize) % HotbarSize;
        }

        public bool SplitStack(int slotIndex, out int targetSlotIndex)
        {
            targetSlotIndex = -1;
            if (slotIndex < 0 || slotIndex >= TotalSlots) return false;
            InventorySlot src = Slots[slotIndex];
            if (src.IsEmpty() || src.Quantity <= 1) return false;
            ItemDefinition def = GetItemDef(src.ItemId);
            if (def == null || !def.Stackable) return false;

            for (int i = 0; i < TotalSlots; i++)
            {
                if (Slots[i].IsEmpty())
                {
                    int half = src.Quantity / 2;
                    if (half <= 0) return false;
                    src.Quantity -= half;
                    Slots[i].ItemId = src.ItemId;
                    Slots[i].Quantity = half;
                    Slots[i].ToolLevel = src.ToolLevel;
                    targetSlotIndex = i;
                    return true;
                }
            }
            LastFullBackpackMessage = "Mochila cheia (20/20 espaços)! Libere um espaço vazio para dividir a pilha.";
            return false;
        }

        /// <summary>
        /// Legacy compatibility method: clears slots so new games start with an empty 20-slot backpack until villagers deliver tools!
        /// </summary>
        public void GiveStarterKit()
        {
            ClearAllSlots();
        }

        public int GetUsedSlotCount()
        {
            int used = 0;
            for (int i = 0; i < TotalSlots; i++)
                if (!Slots[i].IsEmpty()) used++;
            return used;
        }

        public InventorySlot GetSelectedSlot()
        {
            if (SelectedHotbarIndex < 0 || SelectedHotbarIndex >= TotalSlots)
                SelectedHotbarIndex = 0;
            return Slots[SelectedHotbarIndex];
        }

        public ItemDefinition GetItemDef(string itemId)
        {
            if (string.IsNullOrEmpty(itemId)) return null;
            ItemDefinition def;
            return Catalog.TryGetValue(itemId, out def) ? def : null;
        }

        public static int GetDefaultMaxDurability(string itemId)
        {
            if (string.IsNullOrEmpty(itemId)) return 0;
            switch (itemId.ToLowerInvariant())
            {
                case "tool_facao":            return 45;
                case "tool_facao_reforcado":  return 90;
                case "tool_facao_avancado":   return 160;
                case "tool_lanca_madeira":    return 40;
                case "tool_lanca_reforcada":  return 85;
                case "tool_lanca_avancada":   return 150;
                case "tool_arco_simples":     return 50;
                case "tool_arco_reforcado":   return 100;
                case "tool_arco_avancado":    return 180;
                case "item_flecha":           return 1;
                case "item_flecha_reforcada": return 2;
                case "item_flecha_avancada":  return 3;
                default: return 0;
            }
        }

        public bool CanFitItem(string itemId, int count = 1)
        {
            if (string.IsNullOrEmpty(itemId) || count <= 0) return false;
            ItemDefinition def = GetItemDef(itemId);
            if (def == null) return false;

            int remaining = count;
            int maxStack = def.Stackable ? Math.Max(1, def.MaxStack) : 1;

            if (def.Stackable)
            {
                for (int i = 0; i < TotalSlots; i++)
                {
                    if (!Slots[i].IsEmpty() && string.Equals(Slots[i].ItemId, itemId, StringComparison.OrdinalIgnoreCase))
                    {
                        int space = Math.Max(0, maxStack - Slots[i].Quantity);
                        remaining -= space;
                        if (remaining <= 0) return true;
                    }
                }
            }

            for (int i = 0; i < TotalSlots; i++)
            {
                if (Slots[i].IsEmpty())
                {
                    remaining -= maxStack;
                    if (remaining <= 0) return true;
                }
            }

            return remaining <= 0;
        }

        public bool AddItem(string itemId, int count = 1)
        {
            if (string.IsNullOrEmpty(itemId) || count <= 0) return false;
            ItemDefinition def = GetItemDef(itemId);
            if (def == null) return false;

            if (!CanFitItem(itemId, count))
            {
                LastFullBackpackMessage = "Mochila cheia (20/20 espaços)! Organize ou guarde itens antes de coletar mais.";
                return false;
            }

            int remaining = count;
            int maxStack = def.Stackable ? Math.Max(1, def.MaxStack) : 1;

            if (def.Stackable)
            {
                for (int i = 0; i < TotalSlots && remaining > 0; i++)
                {
                    if (!Slots[i].IsEmpty() && string.Equals(Slots[i].ItemId, itemId, StringComparison.OrdinalIgnoreCase) && Slots[i].Quantity < maxStack)
                    {
                        int add = Math.Min(remaining, maxStack - Slots[i].Quantity);
                        Slots[i].Quantity += add;
                        remaining -= add;
                    }
                }
            }

            for (int i = 0; i < TotalSlots && remaining > 0; i++)
            {
                if (Slots[i].IsEmpty())
                {
                    int add = Math.Min(remaining, maxStack);
                    Slots[i].ItemId = itemId;
                    Slots[i].Quantity = add;
                    Slots[i].ToolLevel = (def.Category == ItemCategory.Tool) ? 1 : 0;
                    int defDur = GetDefaultMaxDurability(itemId);
                    Slots[i].MaxDurability = defDur;
                    Slots[i].Durability = defDur;
                    remaining -= add;
                }
            }

            return remaining == 0;
        }

        /// <summary>
        /// Moves, stacks (respecting MaxStack=99), or swaps items between two backpack slots (0..9) via mouse drag-and-drop!
        /// </summary>
        public bool MoveOrSwapOrStackSlots(int fromIdx, int toIdx)
        {
            if (fromIdx < 0 || fromIdx >= TotalSlots) return false;
            // Dropping outside the backpack cancels movement without losing the item!
            if (toIdx < 0 || toIdx >= TotalSlots || fromIdx == toIdx) return false;

            InventorySlot src = Slots[fromIdx];
            if (src.IsEmpty()) return false;
            InventorySlot dst = Slots[toIdx];

            // 1. Target slot is empty -> move item to empty slot
            if (dst.IsEmpty())
            {
                dst.ItemId = src.ItemId;
                dst.Quantity = src.Quantity;
                dst.ToolLevel = src.ToolLevel;
                src.Clear();
                return true;
            }

            // 2. Target slot has the same item -> stack up to MaxStack (if stackable, never tools!)
            ItemDefinition def = GetItemDef(src.ItemId);
            if (def != null && def.Stackable && def.Category != ItemCategory.Tool &&
                string.Equals(src.ItemId, dst.ItemId, StringComparison.OrdinalIgnoreCase))
            {
                int maxStack = Math.Max(1, def.MaxStack);
                if (dst.Quantity < maxStack)
                {
                    int transfer = Math.Min(src.Quantity, maxStack - dst.Quantity);
                    dst.Quantity += transfer;
                    src.Quantity -= transfer;
                    if (src.Quantity <= 0) src.Clear();
                    return true;
                }
            }

            // 3. Target slot has a different item (or full stack / tool) -> swap positions!
            string tmpId = dst.ItemId;
            int tmpQty = dst.Quantity;
            int tmpLvl = dst.ToolLevel;

            dst.ItemId = src.ItemId;
            dst.Quantity = src.Quantity;
            dst.ToolLevel = src.ToolLevel;

            src.ItemId = tmpId;
            src.Quantity = tmpQty;
            src.ToolLevel = tmpLvl;
            return true;
        }

        public bool RemoveItem(string itemId, int count = 1)
        {
            if (GetItemCount(itemId) < count) return false;
            int rem = count;
            for (int i = TotalSlots - 1; i >= 0 && rem > 0; i--)
            {
                if (!Slots[i].IsEmpty() && string.Equals(Slots[i].ItemId, itemId, StringComparison.OrdinalIgnoreCase))
                {
                    int take = Math.Min(rem, Slots[i].Quantity);
                    Slots[i].Quantity -= take;
                    rem -= take;
                    if (Slots[i].Quantity <= 0)
                        Slots[i].Clear();
                }
            }
            return true;
        }

        public int GetItemCount(string itemId)
        {
            int total = 0;
            for (int i = 0; i < TotalSlots; i++)
            {
                if (!Slots[i].IsEmpty() && string.Equals(Slots[i].ItemId, itemId, StringComparison.OrdinalIgnoreCase))
                    total += Slots[i].Quantity;
            }
            return total;
        }

        public string GetToolTierName(int level)
        {
            switch (level)
            {
                case 2: return "de Cobre";
                case 3: return "de Ferro";
                case 4: return "de Ouro";
                default: return "Básica";
            }
        }
    }
}
