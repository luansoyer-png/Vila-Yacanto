# Relatório de Auditoria e Padronização Gráfica — Vila Yacanto

## 1. Resumo Quantitativo da Auditoria

- **Referência Visual Oficial:** `Assets/Sprites/Props/barrel.png` (`61×84` px, preservado intacto)
- **Sprites PNG Auditados Inicialmente:** `263` arquivos em `26` subpastas de `Assets/Sprites/`
- **Total de Sprites Após Padronização:** `286` arquivos (`+23` novos sprites pixel art criados para eliminar objetos vetoriais/retangulares em interiores e exteriores)
- **Sprites Já Conformes (Preservados Intactos):** `249` arquivos, incluindo:
  - `Props/barrel.png` e os 11 props 16-bit originais (`crate`, `bench`, `boat`, `crystal`, `fallen_log`, `flowerbed`, `mailbox`, `market_cart`, `minecart`, `mushroom`, `street_sign`)
  - Todos os 11 ícones de ferramentas e HUD em `UI_HUD/`
  - Todas as árvores de referência (`Recursos_Madeira/`) e flora (`Recursos_Flora/`)
  - Todos os 6 personagens jogáveis do Lanita Run (`PlayableCharacters/`, 48 sprites preservados)
  - Todos os 12 sprites de animais (`Animals/`) e 20 peixes brasileiros (`Fish/`)
  - Todas as construções coloniais de Vila Yacanto (`Bioma_Vila/`, `NPC_01`–`NPC_04`) e destroços do avião P-32 (`CrashSite/`)
  - Todas as 20 fases/itens de plantações maduras (`Plantacoes/*_estagio_*.png`, `*_maduro.png`, `*_item.png`)

## 2. Problemas Encontrados e Corrigidos

### A. Objetos de Interiores (10 Casas dos NPCs + Casa do Jogador)
- **Problema:** Em `UIManager.cs` (`DrawInteriorFurnitureLayer`), mesas, escrivaninhas, estantes, bancadas, fogões a lenha, luminárias, vasos de plantas, quadros, redes, barris e caixas eram desenhados como retângulos/elipses vetoriais lisos (`FillRectangle`/`FillEllipse`). Além disso, `Casa_Player/cama.png`, `tapete.png` e `bau_vendas.png` eram blocos planos de 2–3 cores sem sombreamento nem contorno.
- **Correção:**
  - Recriados em pixel art 16-bit padrão `barrel.png`: `Casa_Player/cama.png`, `Casa_Player/tapete.png`, `Casa_Player/bau_vendas.png`.
  - Criada pasta `Assets/Sprites/Interior/` com 9 móveis dedicados: `table.png`, `desk.png`, `bookshelf.png`, `workbench.png`, `stove.png` (fogão a lenha com brasas), `lamp.png`, `plant.png`, `painting.png`, `net_rack.png`.
  - Barris e caixas em interiores agora reutilizam diretamente `Props/barrel.png` e `Props/crate.png`.
  - `DrawInteriorFurnitureLayer` atualizado com 2 passes (tapetes abaixo + móveis com sombra e `DrawSpritePreserveAspect`).

### B. Objetos Externos (Praça, Ruas, Fazenda, Montanha, Praia e Mina)
- **Problema:** 14 tipos de `WorldPropType` em `DrawSingleWorldProp` ainda caíam no fallback vetorial GDI+ (`TrashBin`, `FenceH`, `FenceV`, `GardenPlanter`, `Wildflowers`, `FarmTools`, `Bunting`, `Bicycle`, `MiniGarden`, `Starfish`, `FishingNet`, `Buoy`, `MineRail`, `MineLantern`), e 10 sprites legados tinham aparência de blocos planos (`poste_luz`, `entrada_mina`, `escada_descida`, `concha`, `pedregulho`, `item_pedregulho`, `cerca`, e os 4 pacotes `semente_*.png`).
- **Correção:**
  - Criados 14 novos sprites em `Assets/Sprites/Props/` (`trash_bin.png`, `fence_h.png`, `fence_v.png`, `garden_planter.png`, `wildflowers.png`, `farm_tools.png`, `bunting.png`, `bicycle.png`, `mini_garden.png`, `starfish.png`, `fishing_net.png`, `buoy.png`, `mine_rail.png`, `mine_lantern.png`) e conectados em `UIManager.cs`.
  - Recriados no padrão `barrel.png`: `Bioma_Vila/poste_luz.png`, `Bioma_Montanha/entrada_mina.png`, `Bioma_Mina/escada_descida.png`, `Bioma_Praia/concha.png`, `Recursos_Pedra/pedregulho.png`, `Recursos_Pedra/item_pedregulho.png`, `Fazenda_Solo/cerca.png` e `Plantacoes/semente_{nabo,tomate,milho,abobora}.png`.
  - Limpos pixels fantasmas (artefatos verdes/roxos na borda superior) em `Recursos_Pedra/minerio_ferro.png`, `item_ferro.png`, `minerio_ouro.png` e `item_ouro.png`.

### C. Configurações Técnicas de Renderização
- **Verificação:** `InterpolationMode.NearestNeighbor` e `PixelOffsetMode.Half` já estavam ativos em `OnPaint`, porém `SmoothingMode` permanecia no padrão.
- **Padronização:** Adicionado `g.SmoothingMode = SmoothingMode.None;` no passe principal de renderização em `Scripts/UI/UIManager.cs`, eliminando qualquer suavização indesejada em zoom mínimo (`0,5x`), padrão (`1,0x`) e máximo (`2,5x`).

## 3. Mapas e Interiores Revisados

- [x] **Fazenda** (cercas, ferramentas, caixa de remessa, sementes, plantações, animais, local do acidente do avião P-32)
- [x] **Vila** (praça central, fonte, postes coloniais, bancos, lixeiras, bandeirinhas, bicicletas, mini-hortas, placas, caixas de correio, carrinho de feira, prefeitura, ferreiro, loja/armazém)
- [x] **Montanha** (entrada da mina com vigas de madeira, ponte, troncos, cogumelos, flores)
- [x] **Praia** (conchas, estrelas-do-mar, barcos, redes de pesca, bóias animadas)
- [x] **Mina** (escada de descida, trilhos, carrinhos, cristais, lanternas, minérios limpos)
- [x] **Casa do Jogador e Todos os 10 Interiores dos NPCs** (`Casa_01` a `Casa_10`: Ferreiro, Prefeito, Vendedora, Pescador, Mineiro, Agricultora, Carpinteiro, Cozinheira, Artesão, Comerciante)

## 4. Observações e Itens Preservados Intencionalmente

- **Efeito de Cachoeira (`WorldPropType.Waterfall`):** Mantido como animação procedural contínua em `UIManager.cs` por se tratar de fluxo animado de água com espuma.
- **Personagens do Lanita Run (`PlayableCharacters/`):** Preservados sem alterações conforme diretriz do projeto.
- **Barril de Referência (`Props/barrel.png`):** Preservado 100% intacto como padrão oficial.
