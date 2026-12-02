# Identidade Visual do Sistema de Diálogos — Vila Yacanto

## 1. Conceito Artístico e Inspiração Cultural
Todas as caixas de diálogo de **Vila Yacanto** utilizam o componente central `AmazonianDialogueBox` (`Scripts/UI/AmazonianDialogueBox.cs`), inspirado na cestaria, cerâmica e padrões geométricos originais da Amazônia brasileira.

- **Diretriz Cultural:** Foram desenvolvidos padrões geométricos originais em pixel art (gregas escalonadas, losangos trançados e medalhões de canto) sem apropriar símbolos sagrados específicos, celebrando a estética artesanal de madeira, fibras naturais e pigmentos vegetais/minerais da região.

## 2. Paleta de Cores Oficial dos Diálogos

| Elemento | Cor Hex | Referência Natural Amazônica |
| :--- | :--- | :--- |
| **Contorno & Contraste** | `#16100E` | Preto de Jenipapo / Carvão |
| **Fundo Principal** | `#2E1C14` / `#362218` | Madeira de Lei Escura & Fibras |
| **Vermelho Ornamentado** | `#CC3828` / `#EC543E` | Vermelho Urucum |
| **Amarelo Geométrico** | `#E8B640` | Ocre Amarelo / Curcuma |
| **Marrom Terroso** | `#4E2E1E` / `#76482E` | Barro e Casca de Castanheira |
| **Realce & Texto** | `#F4E6C6` | Fibra Natural de Tucumã / Buriti |

## 3. Assets em `Assets/Sprites/UI_HUD/Dialogue/`
- `dialogue_frame_bg.png`: fundo escuro texturizado de madeira e fibras naturais.
- `dialogue_border_h.png` e `dialogue_border_v.png`: bordas ornamentadas horizontais e verticais com gregas e losangos em urucum, ocre e jenipapo.
- `dialogue_corner_tl.png`, `tr.png`, `bl.png`, `br.png`: cantos decorados com medalhões geométricos escalonados.
- `dialogue_portrait_frame.png`: moldura ornamentada para o retrato/sprite do personagem.
- `dialogue_continue_arrow.png`: indicador geométrico animado de continuação.

## 4. Estrutura e Comportamento Padronizados
Toda caixa de diálogo renderizada por `AmazonianDialogueBox.Draw(...)` apresenta:
1. **Entrada Suave** e **Efeito Máquina de Escrever (Typewriter)** com revelação progressiva do texto.
2. **Moldura de Retrato** à esquerda exibindo o retrato ou sprite do personagem em pixel art.
3. **Cabeçalho com Nome, Título e Amizade** em destaque ocre/urucum.
4. **Área de Texto Legível** com quebra automática para textos curtos ou longos.
5. **Opções de Resposta Destacadas** (quando houver escolhas, impedindo avanço automático).
6. **Indicador Animado de Continuação** (`[Espaço]`, `[E]` ou Clique).

## 5. Aplicação Universal
Utilizado de forma unificada em:
- Introdução narrativa do acidente do avião P-32 e encontro com Antônio (`IntroSequenceController.cs`).
- Conversas com todos os 10 NPCs tradicionais da vila e os 5 habitantes vindos do Lanita Run.
- Interações com animais, pistas dos destroços, estações de crafting/alvenaria e mensagens de missão.
