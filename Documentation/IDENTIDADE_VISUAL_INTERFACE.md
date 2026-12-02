# GUIA OFICIAL DE IDENTIDADE VISUAL DA INTERFACE — VILA YACANTO

Este documento estabelece o padrão visual obrigatório para todos os componentes de interface (HUD superior, barra rápida inferior, caixas de diálogo, notificações, tooltips e o Painel Central `[TAB]`) do projeto **Vila Yacanto**.

---

## 1. Conceito e Direção Artística
A interface de **Vila Yacanto** representa um **quadro e caderno artesanal de uma comunidade rural amazônica**, construído com madeira trabalhada, papel envelhecido, ramos orgânicos, vinhas entrelaçadas e pequenas folhas tropicais, preservando a nitidez da pixel art 16-bit do jogo.

---

## 2. Paleta de Cores Padronizada (`PixelArtTheme.cs`)

| Elemento | Cor (RGB / Hex) | Aplicação |
|---|---|---|
| **Contorno Escuro (`OutlineDark`)** | `(26, 16, 11)` / `#1A100B` | Borda externa nítida de todos os quadros, botões e slots |
| **Madeira Escura (`WoodFrameDark`)** | `(56, 33, 19)` / `#382113` | Sombreamento inferior/direito da moldura de madeira |
| **Madeira Média (`WoodFrameMid`)** | `(94, 56, 31)` / `#5E381F` | Corpo estrutural da moldura arredondada |
| **Madeira Iluminada (`WoodFrameLight`)** | `(146, 92, 52)` / `#925C34` | Borda interna iluminada e divisórias |
| **Interior do Painel (`PanelInterior`)** | `(44, 29, 19)` / `#2C1D13` | Fundo principal de madeira trabalhada |
| **Pergaminho Envelhecido (`ParchmentFill`)** | `(76, 52, 34)` / `#4C3422` | Área interna de leitura de texto e diálogos |
| **Vinha Escura (`VineDarkGreen`)** | `(34, 78, 36)` / `#224E24` | Caule das vinhas entrelaçadas nas bordas |
| **Folha Amazônica (`LeafMidGreen`)** | `(64, 136, 56)` / `#408838` | Folhas decorativas nos cantos e bordas |
| **Brilho de Folha (`LeafLightGreen`)** | `(108, 184, 78)` / `#6CB84E` | Luz superior nas folhas e brotos de seleção |
| **Amarelo Ipê / Ocre (`GoldHighlight`)** | `(242, 196, 54)` / `#F2C436` | Títulos, destaques de aba ativa e pequenos frutos/flores |
| **Vermelho-Terra (`EarthRedAccent`)** | `(198, 62, 44)` / `#C63E2C` | Detalhes geométricos discretos e sementes ornamentais |
| **Texto Bege Claro (`CreamText`)** | `(246, 234, 206)` / `#F6EACE` | Tipografia principal de alta legibilidade |
| **Barra de Vida (`HealthRed`)** | `(218, 52, 48)` / `#DA3430` | Indicador real de Vida do personagem |
| **Barra de Fome (`HungerAmber`)** | `(238, 164, 42)` / `#EEA42A` | Indicador real de Fome do personagem |
| **Barra de Sede (`ThirstBlue`)** | `(48, 158, 232)` / `#309EE8` | Indicador real de Sede do personagem |

---

## 3. Formato Arredondado e Decoração com Vinhas e Folhas
- **Cantos Arredondados (`CreateRoundedPath`):** Todos os painéis (`radius = 12..16px`), botões (`radius = 8..9px`), slots (`radius = 9px`) e caixas de diálogo possuem cantos arredondados suaves com sombra projetada.
- **Vinhas e Ramos nos Cantos (`DrawOrganicVinesAndCornerLeaves`):**
  - As vinhas percorrem organicamente a faixa externa da moldura de madeira, acompanhadas por pequenos ramos e pares de folhas nos quatro cantos.
  - **Regra de Legibilidade:** Toda a decoração de vinhas, folhas e grafismos fica estritamente restrita à moldura externa (`12px`), mantendo ampla margem interna para que nenhum texto, número ou ícone seja coberto.

---

## 4. Organização Final da Tela
1. **Centro (Mundo do Jogo 100% Preenchido):**
   - O viewport do mundo ocupa **100% da janela (`ClientSize.Width x ClientSize.Height`)**, sem faixas pretas à direita ou na parte inferior em nenhuma resolução (`1120x740`, `1280x760`, `1366x768` ou Tela Cheia).
2. **Parte Superior (`DrawTopInfoPanel`):**
   - Quadro horizontal rústico e arredondado sobreposto ao topo da tela:
     - **Lado Esquerdo:** Horário atual, dia da semana, dia do mês (`1..28`), estação/mês atual, ano e clima com ícone próprio.
     - **Lado Direito:** Barras visuais em tempo real de **Vida** (vermelha), **Fome** (amarela/alaranjada) e **Sede** (azul) com ícones próprios, valores atuais (`100/100`) e destaque pulsante discreto quando algum indicador estiver baixo (`<= 25%`).
     - **Abaixo à Direita:** Botões dedicados de zoom (`[-]`, `[1.00x]`, `[+]`) e atalho para o Painel Central (`[TAB]`).
3. **Parte Inferior (`DrawBottomHotbarOnly`):**
   - Contém **exclusivamente** os 10 slots da barra de acesso rápido centralizados horizontalmente na parte inferior, com ícones, quantidades, destaque do slot selecionado e troca contínua pelo scroll do mouse.
4. **Caixas de Texto, Notificações e Diálogos (`AmazonianDialogueBox.cs`):**
   - Compartilham a mesma moldura arredondada com vinhas, folhas nos cantos, fundo de madeira/pergaminho, retrato emoldurado, indicador animado de continuação e botões arredondados.
