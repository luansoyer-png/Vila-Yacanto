# GUIA OFICIAL DE IDENTIDADE VISUAL — VILA YACANTO

Este documento registra a especificação artística unificada de **Vila Yacanto** para personagens, NPCs, animais, árvores, objetos, construções, cenários, interface e tela inicial.

---

## 1. Padrão Unificado de Personagens e NPCs (`48x64` Pixel Art 16-Bit)
Todos os **17 personagens do jogo** (os 6 personagens jogáveis do elenco *Lanita Run*, os 10 NPCs originais da vila e Antônio) seguem exatamente a mesma resolução, proporção anatômica, sombreamento e perspectiva top-down:

- **Resolução-Base Uniforme:** `48x64` pixels por quadro (proporção fixa `0.75`), garantindo que **nenhum sprite mude de largura ou altura durante a animação**.
- **Ancoragem e Ponto de Contato com o Chão:** Pés alinhados na linha base `Y = 60`, eixo central `X = 24`.
- **Contornos e Iluminação:** Contorno escuro terroso `#1C120E` (`(28, 18, 14)`), iluminação superior-esquerda (`315°`) com 3 níveis tonais (luz, meio-tom e sombra).
- **Animações Completas em 4 Direções (`down`, `up`, `left`, `right`):**
  - `idle_down.png`, `idle_up.png`, `idle_left.png`, `idle_right.png`
  - Ciclo natural de caminhada em 4 quadros por direção (`walk_down_0..3.png`, `walk_up_0..3.png`, `walk_left_0..3.png`, `walk_right_0..3.png`) com movimento coordenado de pernas, braços e roupas.
  - Poses de ação e rotina: `interact.png`, `work.png`, `use_hoe.png`, `use_watering.png`, `use_axe.png`, `use_pickaxe.png`, `fishing.png`, `harvest.png`, `sit.png`, `sleep.png`.
  - `portrait.png` (`64x64`), `icon.png` (`32x32`) e `sheet.png` (`240x256`) organizados na pasta individual de cada personagem.

---

## 2. Movimentação Natural de Caminhada e Conservação do Pau-Brasil
- **Caminhada Padrão:** O jogador caminha naturalmente a `3.30` tiles/s (`MoveSpeed = 3.30f`), com corrida opcional separada apenas ao segurar `Shift`. Os NPCs caminham suavemente em suas rotinas diárias com animação de 4 quadros em 4 direções.
- **Regra Especial do Pau-Brasil:** Limite global de **2 unidades de madeira de Pau-Brasil por dia de jogo** em todo o mundo (`StoryManager.MaxPauBrasilPerDay = 2`), contabilizando apenas madeira efetivamente obtida na mochila, persistindo em salvamentos e reiniciando automaticamente na virada do dia.

---

## 3. Painel Superior (Inspiração Funcional em Stardew Valley + Identidade Amazônica)
- **Painel Superior Arredondado com Vinhas e Folhas (`DrawHUD`):**
  - **Esquerda (Calendário e Clima):** Ícone climático em pixel art, horário (`HH:mm`), dia da semana, dia do mês (`1..28`), estação, ano e clima.
  - **Direita (4 Indicadores Reais de Sobrevivência):**
    1. **Vida:** Vermelho (`#DA3430`)
    2. **Energia:** Verde-Amarelado (`#B8DE38`)
    3. **Fome:** Laranja (`#EE9426`)
    4. **Sede:** Azul (`#309EE8`)
- **Parte Inferior:** Exclusivamente os 10 slots centralizados da barra de acesso rápido.

---

## 4. Tela Inicial Amazônica (`title_background_amazonia.png`)
- Ilustração original em pixel art em três planos de profundidade (floresta e ipês em primeiro plano, rio sinuoso e comunidade de Vila Yacanto com casas de madeira e palha no plano médio, serras amazônicas e pôr do sol dourado ao fundo).
- Logotipo artesanal **VILA YACANTO** esculpido em madeira e ouro com folhas e vinhas integradas às letras, acompanhado pelos 5 botões (`NOVO JOGO`, `CARREGAR JOGO`, `CONFIGURAÇÕES`, `CRÉDITOS`, `SAIR`) com estados visuais completos e animações ambientais leves.
