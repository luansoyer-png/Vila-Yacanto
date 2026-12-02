# Documentação Técnica e GDD — Vila Yacanto (C# 2D Top-Down)

## 1. Visão Geral
**Vila Yacanto** é um jogo completo 2D Top-Down de simulação de fazenda, mineração, pesca e vida no campo desenvolvido inteiramente em **C#**, inspirado em *Stardew Valley*.

## 2. Arquitetura Modular (`Scripts/`)
- `Scripts/Player/PlayerController.cs`: Movimentação 2D contínua com colisão, direção do olhar, energia/estamina, carteira de ouro e uso de ferramentas.
- `Scripts/Farming/FarmingSystem.cs`: Máquina de estados de solo (Grama -> Terra Arada -> Terra Molhada -> Plantio -> 4 Estágios de Crescimento -> Colheita e Rebrota para Tomate/Milho) + Caixa de Remessa.
- `Scripts/Resources/ResourceSystem.cs`: Árvores, tocos, rochas, veios minerais, conchas na praia e pesca costeira/fluvial.
- `Scripts/Mining/MiningSystem.cs`: Geração procedural de andares subterrâneos da Mina de Yacanto (Cobre, Ferro, Ouro e escadas de descida).
- `Scripts/Inventory/InventorySystem.cs`: Inventário de 36 slots + Hotbar rápida de 9 slots e sistema de evolução de ferramentas (Comum -> Cobre -> Ferro -> Ouro).
- `Scripts/NPCs/NPCSystem.cs`: 5 moradores únicos (`Bastião`, `Dom Ramiro`, `Helena`, `Velho Mateus`, `Gael`) com retratos, diálogos, presentes, corações de amizade (0 a 10), Loja de Sementes e Forja.
- `Scripts/World/WorldManager.cs`: 6 biomas interconectados por portais (`Casa`, `Fazenda`, `Vila`, `Montanha`, `Praia`, `Mina`).
- `Scripts/Time/TimeSystem.cs`: Relógio em tempo real (06:00 às 02:00), ciclo visual de iluminação Dia/Pôr do Sol/Noite, 4 Estações de 28 dias e Clima (Sol e Chuva que rega a lavoura automaticamente).
- `Scripts/SaveSystem/SaveManager.cs`: Persistência completa em JSON (`Assets/Data/savegame.json`).
- `Scripts/UI/UIManager.cs`: Renderização 2D Double-Buffered a 60 FPS, HUD completo, modais interativos de Loja, Forja, Mochila e Diálogos.
