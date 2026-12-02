using System;
using System.Collections.Generic;
using VilaYacanto.Inventory;
using VilaYacanto.NPCs;
using VilaYacanto.Resources;
using VilaYacanto.World;

namespace VilaYacanto.Crafting
{
    public enum ModularLayer
    {
        FoundationFloor = 0, // Fundações, pisos, escadas, varandas (caminháveis!)
        WallStructure = 1,   // Paredes, pilares, colunas, vãos de porta/janela
        OpeningFixture = 2,  // Portas (abrem/fecham fisicamente!) e janelas encaixadas
        BeamLayer = 3,       // Vigas horizontais e de sustentação
        RoofLayer = 4        // Telhados (ficam transparentes quando o jogador entra na casa!)
    }

    [Serializable]
    public class ModularPiece
    {
        public string Id { get; set; }
        public string ItemId { get; set; }
        public string Name { get; set; }
        public string SpriteKey { get; set; }
        public string Biome { get; set; }
        public int TileX { get; set; }
        public int TileY { get; set; }
        public int Rotation { get; set; }
        public ModularLayer Layer { get; set; }
        public bool IsDoor { get; set; }
        public bool IsDoorOpen { get; set; }
        public bool IsWindow { get; set; }
        public bool IsDoorFrame { get; set; }
        public bool IsWindowFrame { get; set; }
        public string HouseGroupId { get; set; } // Identifies connected residence for smooth roof cutaway!
        public bool PlayerPlaced { get; set; }

        public bool BlocksMovement()
        {
            if (Layer == ModularLayer.FoundationFloor || Layer == ModularLayer.BeamLayer || Layer == ModularLayer.RoofLayer)
                return false;
            if (IsDoor)
                return !IsDoorOpen; // Open doors let Player & NPCs walk straight through without teleport!
            if (IsDoorFrame)
                return false;
            if (Layer == ModularLayer.WallStructure)
                return true;
            return false;
        }
    }

    public enum HouseLayoutType
    {
        LShapeRight = 0,     // Ala frontal à esquerda, recuo direito com varanda lateral
        LShapeLeft = 1,      // Ala frontal à direita, recuo esquerdo com varanda lateral
        TShape = 2,          // Corpo traseiro largo + ala frontal central saliente (formato em T!)
        LongHorizontal = 3,  // Planta retangular comprida: Quarto - Sala (centro) - Cozinha em linha!
        RecessedEntry = 4,   // Entrada central recuada com alpendre entre alas salientes!
        AsymmetricWing = 5   // Formato assimétrico com anexo lateral acoplado à sala!
    }

    public class ModularRoomSpec
    {
        public string HouseGroupId { get; set; }
        public string RoomName { get; set; }
        public HouseLayoutType LayoutType { get; set; }
        public int UsableX { get; set; }
        public int UsableY { get; set; }
        public int UsableWidth { get; set; }
        public int UsableHeight { get; set; }
    }

    public class ModularBuildingSystem
    {
        public List<ModularPiece> Pieces { get; set; }
        public List<ModularRoomSpec> RegisteredRooms { get; private set; }
        private readonly Dictionary<string, List<ModularPiece>> _cellIndex = new Dictionary<string, List<ModularPiece>>(StringComparer.OrdinalIgnoreCase);

        // Tinkerlands Build Mode State
        public bool IsBuildModeActive { get; set; }
        public string SelectedPieceItemId { get; set; }
        public int CursorTileX { get; set; }
        public int CursorTileY { get; set; }
        public int CursorRotation { get; set; }
        public bool CursorIsValid { get; set; }
        public string CursorValidationMessage { get; set; }

        // Roof cutaway alpha per house or player enclosure (1.0 = opaque roof, 0.08 = cutaway inside!)
        public float CurrentRoofCutawayAlpha { get; private set; }
        public string ActiveInsideHouseGroup { get; private set; }
        public bool IsPlayerInsideAnyModularRoom { get; private set; }

        public static readonly string[] AllModularItemIds =
        {
            "mod_fundacao_madeira", "mod_fundacao_pedra", "mod_fundacao_tijolos",
            "mod_piso_madeira", "mod_piso_madeira_reforcada", "mod_piso_tijolos", "mod_piso_pedra", "mod_piso_barro",
            "mod_bloco_grama", "mod_bloco_terra", "mod_bloco_areia", "mod_bloco_pedra", "mod_bloco_agua",
            "mod_escada", "mod_varanda",
            "mod_parede_madeira", "mod_parede_tabuas", "mod_parede_barro", "mod_parede_tijolo", "mod_parede_decorativa",
            "mod_parede_janela", "mod_parede_porta",
            "mod_pilar_madeira", "mod_coluna_pedra", "mod_cerca_madeira",
            "mod_porta_simples", "mod_porta_reforcada", "mod_janela_madeira", "mod_janela_grande", "mod_janela_veneziana",
            "mod_viga_horizontal", "mod_viga_sustentacao", "mod_moldura_madeira", "mod_decoracao_madeira",
            "mod_telhado_palha", "mod_telhado_madeira", "mod_telhado_tabuas", "mod_telhado_telhas",
            "mod_telhado_horizontal", "mod_telhado_vertical", "mod_telhado_inclinado", "mod_telhado_canto",
            "mod_piso_ipe_amarelo", "mod_parede_ipe_amarelo", "mod_porta_ipe_amarelo", "mod_janela_ipe_amarelo", "mod_telhado_ipe_amarelo",
            "mod_piso_ipe_roxo", "mod_parede_ipe_roxo", "mod_porta_ipe_roxo", "mod_janela_ipe_roxo", "mod_telhado_ipe_roxo",
            "mod_piso_mangueira", "mod_parede_mangueira", "mod_porta_mangueira", "mod_janela_mangueira", "mod_telhado_mangueira",
            "mod_piso_jabuticabeira", "mod_parede_jabuticabeira", "mod_porta_jabuticabeira", "mod_janela_jabuticabeira", "mod_telhado_jabuticabeira",
            "mod_piso_coqueiro", "mod_parede_coqueiro", "mod_porta_coqueiro", "mod_janela_coqueiro", "mod_telhado_coqueiro",
            "mod_piso_pau_brasil", "mod_parede_pau_brasil", "mod_porta_pau_brasil", "mod_janela_pau_brasil", "mod_telhado_pau_brasil"
        };

        public ModularBuildingSystem()
        {
            Pieces = new List<ModularPiece>();
            RegisteredRooms = new List<ModularRoomSpec>();
            SelectedPieceItemId = "mod_parede_madeira";
            CurrentRoofCutawayAlpha = 1.0f;
            CursorValidationMessage = "";
        }

        private static string CellKey(string biome, int x, int y)
        {
            return (biome ?? "Fazenda") + ":" + x + "," + y;
        }

        public void RebuildIndex()
        {
            _cellIndex.Clear();
            for (int i = 0; i < Pieces.Count; i++)
            {
                ModularPiece p = Pieces[i];
                string k = CellKey(p.Biome, p.TileX, p.TileY);
                List<ModularPiece> list;
                if (!_cellIndex.TryGetValue(k, out list))
                {
                    list = new List<ModularPiece>(4);
                    _cellIndex[k] = list;
                }
                list.Add(p);
            }
        }

        public List<ModularPiece> GetPiecesAt(string biome, int x, int y)
        {
            List<ModularPiece> list;
            return _cellIndex.TryGetValue(CellKey(biome, x, y), out list) ? list : null;
        }

        public ModularPiece GetPieceOnLayer(string biome, int x, int y, ModularLayer layer)
        {
            List<ModularPiece> list = GetPiecesAt(biome, x, y);
            if (list == null) return null;
            for (int i = 0; i < list.Count; i++)
                if (list[i].Layer == layer) return list[i];
            return null;
        }

        public static bool IsModularPieceItem(string itemId)
        {
            return !string.IsNullOrEmpty(itemId) && itemId.StartsWith("mod_", StringComparison.OrdinalIgnoreCase);
        }

        public static ModularLayer GetLayerForItem(string itemId)
        {
            if (string.IsNullOrEmpty(itemId)) return ModularLayer.FoundationFloor;
            if (itemId.StartsWith("mod_fundacao_") || itemId.StartsWith("mod_piso_") || itemId.StartsWith("mod_bloco_") || itemId == "mod_escada" || itemId == "mod_varanda")
                return ModularLayer.FoundationFloor;
            if (itemId.StartsWith("mod_parede_") || itemId.StartsWith("mod_pilar_") || itemId.StartsWith("mod_coluna_") || itemId == "mod_cerca_madeira")
                return ModularLayer.WallStructure;
            if (itemId.StartsWith("mod_porta_") || itemId.StartsWith("mod_janela_"))
                return ModularLayer.OpeningFixture;
            if (itemId.StartsWith("mod_viga_") || itemId == "mod_moldura_madeira" || itemId == "mod_decoracao_madeira")
                return ModularLayer.BeamLayer;
            return ModularLayer.RoofLayer;
        }

        public bool IsTileBlocked(string biome, int x, int y)
        {
            List<ModularPiece> list = GetPiecesAt(biome, x, y);
            if (list == null) return false;
            for (int i = 0; i < list.Count; i++)
            {
                if (list[i].BlocksMovement()) return true;
            }
            return false;
        }

        public bool HasSupportNearby(string biome, int x, int y, int radius)
        {
            for (int dy = -radius; dy <= radius; dy++)
            {
                for (int dx = -radius; dx <= radius; dx++)
                {
                    if (GetPieceOnLayer(biome, x + dx, y + dy, ModularLayer.WallStructure) != null ||
                        GetPieceOnLayer(biome, x + dx, y + dy, ModularLayer.BeamLayer) != null)
                        return true;
                }
            }
            return false;
        }

        public bool ValidatePlacement(string itemId, string biome, int x, int y, WorldManager world, ResourceSystem res, out string reason)
        {
            reason = "Posição válida — Clique Esquerdo para construir";
            if (!IsModularPieceItem(itemId)) { reason = "Selecione uma peça modular"; return false; }

            int maxW = world.GetBiomeWidth(biome);
            int maxH = world.GetBiomeHeight(biome);
            if (x < 1 || y < 1 || x >= maxW - 1 || y >= maxH - 1) { reason = "Fora dos limites do mapa"; return false; }
            if (world.IsWaterTile(biome, x, y)) { reason = "Não é possível construir sobre a água"; return false; }
            if (res != null && res.GetNodeAt(biome, x, y) != null) { reason = "Remova a árvore/pedra primeiro"; return false; }

            ModularLayer layer = GetLayerForItem(itemId);

            if (layer == ModularLayer.OpeningFixture)
            {
                bool isDoor = itemId.StartsWith("mod_porta_");
                ModularPiece wall = GetPieceOnLayer(biome, x, y, ModularLayer.WallStructure);
                if (wall == null)
                {
                    reason = isDoor ? "Instale a porta sobre uma Parede ou Vão de Porta!" : "Instale a janela sobre uma Parede ou Vão de Janela!";
                    return false;
                }
                if (GetPieceOnLayer(biome, x, y, ModularLayer.OpeningFixture) != null)
                {
                    reason = "Já existe uma porta/janela instalada aqui";
                    return false;
                }
                return true;
            }

            if (GetPieceOnLayer(biome, x, y, layer) != null)
            {
                reason = "Já existe uma peça desta camada neste local";
                return false;
            }

            if (layer == ModularLayer.BeamLayer || layer == ModularLayer.RoofLayer)
            {
                if (!HasSupportNearby(biome, x, y, 4))
                {
                    reason = "Sem sustentação! Construa paredes ou pilares próximos primeiro.";
                    return false;
                }
            }

            return true;
        }

        public ModularPiece PlacePiece(string itemId, InventorySystem inv, string biome, int x, int y, int rotation, WorldManager world, ResourceSystem res, bool consumeInventory, string houseGroupId, out string msg)
        {
            if (consumeInventory)
            {
                if (!ValidatePlacement(itemId, biome, x, y, world, res, out msg))
                    return null;
                if (inv != null && !inv.RemoveItem(itemId, 1))
                {
                    msg = "Você não possui esta peça no inventário! Fabrique na Bancada [C].";
                    return null;
                }
            }
            else
            {
                msg = "Peça posicionada";
            }

            ModularLayer layer = GetLayerForItem(itemId);
            bool isDoor = itemId.StartsWith("mod_porta_");
            bool isWindow = itemId.StartsWith("mod_janela_");

            // Automatic Tinkerlands Snapping: placing a Door or Window onto any solid wall automatically converts that wall into a door/window frame (preserving wood species if present)!
            if (isDoor || isWindow)
            {
                ModularPiece existingWall = GetPieceOnLayer(biome, x, y, ModularLayer.WallStructure);
                if (existingWall != null)
                {
                    string speciesSuffix = "";
                    foreach (string sp in new[] { "ipe_amarelo", "ipe_roxo", "mangueira", "jabuticabeira", "coqueiro", "pau_brasil" })
                    {
                        if (existingWall.ItemId.EndsWith(sp, StringComparison.OrdinalIgnoreCase))
                        {
                            speciesSuffix = "_" + sp;
                            break;
                        }
                    }
                    if (isDoor)
                    {
                        existingWall.IsDoorFrame = true;
                        existingWall.SpriteKey = "Modular/mod_parede_porta" + speciesSuffix + ".png";
                    }
                    else if (isWindow)
                    {
                        existingWall.IsWindowFrame = true;
                        existingWall.SpriteKey = "Modular/mod_parede_janela" + speciesSuffix + ".png";
                    }
                }
            }

            ItemDefinition def = inv != null ? inv.GetItemDef(itemId) : null;
            ModularPiece piece = new ModularPiece
            {
                Id = "mp_" + Guid.NewGuid().ToString("N").Substring(0, 8),
                ItemId = itemId,
                Name = def != null ? def.Name : itemId,
                SpriteKey = "Modular/" + itemId + ".png",
                Biome = biome,
                TileX = x,
                TileY = y,
                Rotation = rotation % 4,
                Layer = layer,
                IsDoor = isDoor,
                IsDoorOpen = false,
                IsWindow = isWindow,
                IsDoorFrame = itemId.StartsWith("mod_parede_porta"),
                IsWindowFrame = itemId.StartsWith("mod_parede_janela"),
                HouseGroupId = houseGroupId ?? "",
                PlayerPlaced = consumeInventory
            };

            Pieces.Add(piece);
            string k = CellKey(biome, x, y);
            List<ModularPiece> cell;
            if (!_cellIndex.TryGetValue(k, out cell))
            {
                cell = new List<ModularPiece>(4);
                _cellIndex[k] = cell;
            }
            cell.Add(piece);
            msg = "Construído: " + piece.Name + "!";
            return piece;
        }

        public bool RemoveTopPlayerPieceAt(string biome, int x, int y, InventorySystem inv, out string msg)
        {
            msg = "";
            List<ModularPiece> list = GetPiecesAt(biome, x, y);
            if (list == null || list.Count == 0)
            {
                msg = "Nenhuma peça modular neste tile.";
                return false;
            }

            // Pick highest layer piece first (Roof -> Beam -> Opening -> Wall -> Floor)
            ModularPiece top = null;
            for (int i = 0; i < list.Count; i++)
            {
                if (top == null || (int)list[i].Layer >= (int)top.Layer)
                    top = list[i];
            }
            if (top == null) return false;

            list.Remove(top);
            Pieces.Remove(top);
            if (inv != null) inv.AddItem(top.ItemId, 1);
            msg = "Removido e devolvido à mochila: " + top.Name;
            return true;
        }

        public bool ToggleDoorNear(string biome, int tx, int ty, out bool nowOpen)
        {
            nowOpen = false;
            for (int dy = -1; dy <= 1; dy++)
            {
                for (int dx = -1; dx <= 1; dx++)
                {
                    ModularPiece op = GetPieceOnLayer(biome, tx + dx, ty + dy, ModularLayer.OpeningFixture);
                    if (op != null && op.IsDoor)
                    {
                        op.IsDoorOpen = !op.IsDoorOpen;
                        nowOpen = op.IsDoorOpen;
                        return true;
                    }
                }
            }
            return false;
        }

        /// <summary>
        /// Automatically opens doors when Player or NPCs walk right up to them (seamless walk-through without teleport!)
        /// and updates the smooth roof cutaway when the player steps inside any modular room!
        /// </summary>
        public void UpdateDoorsAndRoofCutaway(float dt, string currentBiome, float playerX, float playerY, NPCSystem npcs, out bool doorSoundTriggered, out bool doorOpened)
        {
            doorSoundTriggered = false;
            doorOpened = false;

            int ptx = (int)Math.Round(playerX);
            int pty = (int)Math.Round(playerY);

            // 1. Check all doors in current biome (& Vila for NPCs)
            for (int i = 0; i < Pieces.Count; i++)
            {
                ModularPiece p = Pieces[i];
                if (!p.IsDoor) continue;

                bool someoneAtDoor = false;
                if (string.Equals(p.Biome, currentBiome, StringComparison.OrdinalIgnoreCase))
                {
                    float pd = (float)Math.Sqrt((playerX - p.TileX) * (playerX - p.TileX) + (playerY - p.TileY) * (playerY - p.TileY));
                    if (pd <= 1.45f) someoneAtDoor = true;
                }

                if (!someoneAtDoor && npcs != null)
                {
                    for (int n = 0; n < npcs.Villagers.Count; n++)
                    {
                        NPCData v = npcs.Villagers[n];
                        if (!string.Equals(v.Biome, p.Biome, StringComparison.OrdinalIgnoreCase)) continue;
                        float nd = (float)Math.Sqrt((v.X - p.TileX) * (v.X - p.TileX) + (v.Y - p.TileY) * (v.Y - p.TileY));
                        if (nd <= 1.35f) { someoneAtDoor = true; break; }
                    }
                }

                if (someoneAtDoor && !p.IsDoorOpen)
                {
                    p.IsDoorOpen = true;
                    if (string.Equals(p.Biome, currentBiome, StringComparison.OrdinalIgnoreCase))
                    {
                        doorSoundTriggered = true;
                        doorOpened = true;
                    }
                }
                else if (!someoneAtDoor && p.IsDoorOpen)
                {
                    // Close gently once everyone has stepped 2+ tiles away
                    float pd = string.Equals(p.Biome, currentBiome, StringComparison.OrdinalIgnoreCase)
                        ? (float)Math.Sqrt((playerX - p.TileX) * (playerX - p.TileX) + (playerY - p.TileY) * (playerY - p.TileY))
                        : 99f;
                    if (pd > 2.1f)
                    {
                        p.IsDoorOpen = false;
                        if (string.Equals(p.Biome, currentBiome, StringComparison.OrdinalIgnoreCase))
                        {
                            doorSoundTriggered = true;
                            doorOpened = false;
                        }
                    }
                }
            }

            // 2. Detect if Player is standing inside a modular room (under a roof or on an interior floor)
            ModularPiece underRoof = GetPieceOnLayer(currentBiome, ptx, pty, ModularLayer.RoofLayer);
            ModularPiece underFloor = GetPieceOnLayer(currentBiome, ptx, pty, ModularLayer.FoundationFloor);
            IsPlayerInsideAnyModularRoom = (underRoof != null) || (underFloor != null && underFloor.ItemId != "mod_escada" && underFloor.ItemId != "mod_varanda");
            ActiveInsideHouseGroup = underRoof != null ? underRoof.HouseGroupId : (underFloor != null ? underFloor.HouseGroupId : "");

            float targetAlpha = IsPlayerInsideAnyModularRoom ? 0.06f : 1.0f;
            CurrentRoofCutawayAlpha += (targetAlpha - CurrentRoofCutawayAlpha) * Math.Min(1f, dt * 10f);
        }

        /// <summary>
        /// Builds all 10 Spacious Villager Residences in "Vila" (each with 3 real rooms between 5x5 and 10x10 usable tiles,
        /// varied rectangular & L-shaped plans, visible front facades), the 3 Modular Civic/Commercial Establishments
        /// (Armazém, Prefeitura, Forja replacing the old static sprites), and the Modular Beach Fishing Shop!
        /// </summary>
        public void InitializeVillageModularHouses(InventorySystem inv, WorldManager world, MasonryAndPlacementSystem placed)
        {
            Pieces.RemoveAll(p => !p.PlayerPlaced);
            RegisteredRooms.Clear();
            if (placed != null)
                placed.PlacedObjects.RemoveAll(o => o.Id != null && o.Id.StartsWith("vil_", StringComparison.OrdinalIgnoreCase));
            RebuildIndex();

            // --- 10 ARCHITECTURALLY DISTINCT 3-ROOM RESIDENCES (6 different floorplan silhouettes, every room 5x5..10x10 usable!) ---

            // 1. Casa 01 — Ferreiro Bastião (88, 4): LongHorizontal (Quarto 5x6 | Sala 6x6 | Cozinha 5x6 em linha!)
            BuildLongHorizontalHouse("Casa_01", "Vila", 88, 7, 5, 6, 5, 6,
                "mod_fundacao_pedra", "mod_piso_madeira_reforcada", "mod_parede_tijolo", "mod_coluna_pedra",
                "mod_porta_reforcada", "mod_janela_grande", "mod_telhado_telhas",
                inv, world, placed, "item_bancada_trabalho", "item_armario_madeira");

            // 2. Casa 02 — Prefeito Dom Ramiro (4, 4): TShape Mansão (Corpo traseiro Quarto 7x6 + Cozinha 6x6, Sala central 8x6 em T!)
            BuildSpaciousThreeRoomHouse("Casa_02", "Vila", 4, 4, 7, 6, 6, 8, 6, HouseLayoutType.TShape, true,
                "mod_fundacao_tijolos", "mod_piso_madeira", "mod_parede_decorativa", "mod_pilar_madeira",
                "mod_porta_reforcada", "mod_janela_veneziana", "mod_telhado_madeira",
                inv, world, placed, "item_sofa_couro", "item_estante_livros");

            // 3. Casa 03 — Vendedora Helena (4, 24): LShapeRight com Varanda Lateral Direita
            BuildSpaciousThreeRoomHouse("Casa_03", "Vila", 4, 24, 6, 5, 5, 7, 5, HouseLayoutType.LShapeRight, false,
                "mod_fundacao_madeira", "mod_piso_madeira", "mod_parede_barro", "mod_pilar_madeira",
                "mod_porta_simples", "mod_janela_veneziana", "mod_telhado_tabuas",
                inv, world, placed, "item_estante_livros", "item_cesto");

            // 4. Casa 04 — Pescador Mateus (88, 26): LongHorizontal Costeira (Quarto 5x5 | Sala 6x5 | Cozinha 5x5)
            BuildLongHorizontalHouse("Casa_04", "Vila", 88, 26, 5, 6, 5, 5,
                "mod_fundacao_madeira", "mod_piso_coqueiro", "mod_parede_coqueiro", "mod_pilar_madeira",
                "mod_porta_simples", "mod_janela_grande", "mod_telhado_palha",
                inv, world, placed, "item_barril", "item_banco_madeira");

            // 5. Casa 05 — Mineiro Gael (24, 24): RecessedEntry (Entrada central recuada com alpendre!)
            BuildSpaciousThreeRoomHouse("Casa_05", "Vila", 24, 24, 6, 5, 5, 6, 5, HouseLayoutType.RecessedEntry, false,
                "mod_fundacao_pedra", "mod_piso_pedra", "mod_parede_madeira", "mod_coluna_pedra",
                "mod_porta_reforcada", "mod_janela_madeira", "mod_telhado_madeira",
                inv, world, placed, "item_bau_madeira", "item_bancada_trabalho");

            // 6. Casa 06 — Agricultora Clara (4, 46): LShapeLeft (Ala frontal deslocada à direita + varanda esquerda!)
            BuildSpaciousThreeRoomHouse("Casa_06", "Vila", 4, 46, 6, 5, 5, 7, 6, HouseLayoutType.LShapeLeft, true,
                "mod_fundacao_madeira", "mod_piso_madeira", "mod_parede_tabuas", "mod_pilar_madeira",
                "mod_porta_simples", "mod_janela_veneziana", "mod_telhado_palha",
                inv, world, placed, "item_mesa_madeira", "item_cesto");

            // 7. Casa 07 — Carpinteiro Bento (24, 46): RecessedEntry Oficina
            BuildSpaciousThreeRoomHouse("Casa_07", "Vila", 24, 46, 6, 5, 6, 8, 5, HouseLayoutType.RecessedEntry, false,
                "mod_fundacao_madeira", "mod_piso_ipe_amarelo", "mod_parede_ipe_amarelo", "mod_pilar_madeira",
                "mod_porta_simples", "mod_janela_grande", "mod_telhado_tabuas",
                inv, world, placed, "station_carpintaria", "item_bancada_artesanato");

            // 8. Casa 08 — Cozinheira Dona Rosa (60, 46): TShape Cozinha Ampla (Quarto 5x6 + Cozinha 7x6 + Sala central 6x5)
            BuildSpaciousThreeRoomHouse("Casa_08", "Vila", 60, 46, 5, 7, 6, 6, 5, HouseLayoutType.TShape, true,
                "mod_fundacao_tijolos", "mod_piso_tijolos", "mod_parede_tijolo", "mod_pilar_madeira",
                "mod_porta_simples", "mod_janela_veneziana", "mod_telhado_telhas",
                inv, world, placed, "item_mesa_madeira", "item_armario_madeira");

            // 9. Casa 09 — Artesão Tiago (88, 46): LShapeRight Estúdio
            BuildSpaciousThreeRoomHouse("Casa_09", "Vila", 88, 46, 5, 6, 5, 7, 5, HouseLayoutType.LShapeRight, false,
                "mod_fundacao_madeira", "mod_piso_madeira", "mod_parede_decorativa", "mod_pilar_madeira",
                "mod_porta_simples", "mod_janela_grande", "mod_telhado_horizontal",
                inv, world, placed, "item_bancada_artesanato", "item_estante_livros");

            // 10. Casa 10 — Comerciante Zé Viajante (24, 65): Shifted up for generous unobstructed front courtyard & walkway away from southern trees!
            BuildSpaciousThreeRoomHouse("Casa_10", "Vila", 24, 65, 6, 5, 5, 8, 6, HouseLayoutType.AsymmetricWing, true,
                "mod_fundacao_madeira", "mod_piso_madeira_reforcada", "mod_parede_madeira", "mod_pilar_madeira",
                "mod_porta_simples", "mod_janela_veneziana", "mod_telhado_madeira",
                inv, world, placed, "item_sofa_couro", "item_bau_madeira");

            // --- 3 MODULAR CIVIC & COMMERCIAL ESTABLISHMENTS (Replacing the 3 old static sprites!) ---
            BuildModularCivicEstablishment("Estab_Armazem", "Vila", 32, 6, 13, 9,
                "mod_fundacao_madeira", "mod_piso_madeira_reforcada", "mod_parede_madeira", "mod_pilar_madeira",
                "mod_porta_simples", "mod_janela_grande", "mod_telhado_tabuas",
                ProductionStationType.GeneralShopCounter, "Balcão do Armazém", inv, world, placed);

            BuildModularCivicEstablishment("Estab_Prefeitura", "Vila", 49, 5, 13, 10,
                "mod_fundacao_pedra", "mod_piso_tijolos", "mod_parede_tijolo", "mod_coluna_pedra",
                "mod_porta_reforcada", "mod_janela_veneziana", "mod_telhado_telhas",
                ProductionStationType.TownHallCounter, "Balcão da Prefeitura", inv, world, placed);

            BuildModularCivicEstablishment("Estab_Forja", "Vila", 66, 6, 12, 9,
                "mod_fundacao_pedra", "mod_piso_pedra", "mod_parede_tijolo", "mod_coluna_pedra",
                "mod_porta_reforcada", "mod_janela_madeira", "mod_telhado_madeira",
                ProductionStationType.ForgeCounter, "Bigorna & Forja de Bastião", inv, world, placed);

            // --- MODULAR BEACH FISHING SHOP (Praia) ---
            BuildBeachFishingShop(inv, world, placed);

            // --- ILUMINAÇÃO COMPLETA DA CIDADE (Postes de Tocha + Fogueiras estratégicas em ruas, praça, pontes e lojas) ---
            PlaceVilaTorchAndCampfireLighting(placed);
        }

        private static void PlaceVilaTorchAndCampfireLighting(MasonryAndPlacementSystem placed)
        {
            if (placed == null) return;

            // Postes de Tocha distribuídos pelas ruas, entradas de lojas, praça central, pontes e residências
            int[,] torchPosts =
            {
                // Entradas comerciais (Armazém, Prefeitura, Forja)
                { 35, 16 }, { 41, 16 }, { 52, 16 }, { 58, 16 }, { 69, 16 }, { 75, 16 },
                // Praça Central (4 cantos + acessos)
                { 48, 36 }, { 61, 36 }, { 48, 46 }, { 61, 46 }, { 54, 34 }, { 54, 48 },
                // Pontes do rio
                { 74, 39 }, { 85, 39 }, { 74, 61 }, { 85, 61 },
                // Avenidas residenciais Oeste, Leste, Norte e Sul
                { 14, 18 }, { 26, 18 }, { 14, 39 }, { 26, 39 }, { 36, 41 }, { 14, 61 }, { 32, 61 }, { 66, 59 }, { 92, 20 }, { 92, 41 }, { 92, 60 },
                // Entrada Oeste (Fazenda) e Saídas Norte/Sul
                { 4, 40 }, { 52, 4 }, { 52, 80 }
            };
            for (int i = 0; i < torchPosts.GetLength(0); i++)
            {
                int tx = torchPosts[i, 0], ty = torchPosts[i, 1];
                placed.PlacedObjects.Add(new PlacedObject
                {
                    Id = "vila_poste_tocha_" + i,
                    ItemId = "item_poste_tocha",
                    Name = "Poste de Tocha da Vila",
                    SpriteKey = "Furniture/poste_tocha.png",
                    Biome = "Vila",
                    TileX = tx,
                    TileY = ty,
                    BlocksMovement = true,
                    StationType = ProductionStationType.None,
                    IsLit = false // Acendido pelo NPC acendedor de postes ao anoitecer!
                });
            }

            // Fogueiras estratégicas acesas na praça e pontos de convivência da cidade
            int[,] campfires = { { 46, 41 }, { 63, 41 }, { 22, 41 }, { 88, 41 } };
            for (int i = 0; i < campfires.GetLength(0); i++)
            {
                placed.PlacedObjects.Add(new PlacedObject
                {
                    Id = "vila_fogueira_" + i,
                    ItemId = "item_fogueira",
                    Name = "Fogueira Comunitária",
                    SpriteKey = "Furniture/fogueira_0.png",
                    Biome = "Vila",
                    TileX = campfires[i, 0],
                    TileY = campfires[i, 1],
                    BlocksMovement = true,
                    StationType = ProductionStationType.Campfire,
                    IsLit = true,
                    IsPermanentWorldCampfire = true
                });
            }

            // Fogueira permanente ao lado da barraca de Seu Antônio na Fazenda (sem bloquear passagem nem interação!)
            placed.PlacedObjects.RemoveAll(o => o.Id == "faz_fogueira_antonio");
            placed.PlacedObjects.Add(new PlacedObject
            {
                Id = "faz_fogueira_antonio",
                ItemId = "item_fogueira",
                Name = "Fogueira do Acampamento de Seu Antônio",
                SpriteKey = "Furniture/fogueira_0.png",
                Biome = "Fazenda",
                TileX = 22,
                TileY = 8,
                BlocksMovement = true,
                StationType = ProductionStationType.Campfire,
                IsLit = true,
                IsPermanentWorldCampfire = true
            });
        }

        private void BuildModularCivicEstablishment(
            string groupId, string biome, int x0, int y0, int w, int h,
            string foundId, string floorId, string wallId, string pillarId,
            string doorId, string winId, string roofId,
            ProductionStationType counterType, string counterName,
            InventorySystem inv, WorldManager world, MasonryAndPlacementSystem placed)
        {
            string msg;
            int x1 = x0 + w - 1;
            int y1 = y0 + h - 1;
            int doorX = x0 + w / 2;
            int doorY = y1;

            for (int y = y0; y <= y1; y++)
            {
                for (int x = x0; x <= x1; x++)
                {
                    bool isPerim = (x == x0 || x == x1 || y == y0 || y == y1);
                    bool isCorner = (x == x0 || x == x1) && (y == y0 || y == y1);
                    bool isDoor = (x == doorX && y == doorY);
                    bool isFrontWin = (y == y1 && (x == doorX - 3 || x == doorX + 3 || x == doorX - 2 || x == doorX + 2) && Math.Abs(x - doorX) == 3);

                    PlacePiece(isPerim ? foundId : floorId, inv, biome, x, y, 0, world, null, false, groupId, out msg);

                    if (isDoor)
                    {
                        PlacePiece("mod_parede_porta", inv, biome, x, y, 0, world, null, false, groupId, out msg);
                        PlacePiece(doorId, inv, biome, x, y, 0, world, null, false, groupId, out msg);
                    }
                    else if (isCorner)
                    {
                        PlacePiece(pillarId, inv, biome, x, y, 0, world, null, false, groupId, out msg);
                    }
                    else if (isFrontWin)
                    {
                        PlacePiece("mod_parede_janela", inv, biome, x, y, 0, world, null, false, groupId, out msg);
                        PlacePiece(winId, inv, biome, x, y, 0, world, null, false, groupId, out msg);
                    }
                    else if (isPerim)
                    {
                        PlacePiece(wallId, inv, biome, x, y, 0, world, null, false, groupId, out msg);
                    }

                    // Keep front facade visible from outside!
                    if (y < y1)
                    {
                        string rPiece = (y == y1 - 1) ? "mod_telhado_inclinado" : (isCorner ? "mod_telhado_canto" : roofId);
                        PlacePiece(rPiece, inv, biome, x, y, 0, world, null, false, groupId, out msg);
                    }
                }
            }

            // Grand Entrance Steps & Porch
            PlacePiece("mod_escada", inv, biome, doorX, y1 + 1, 0, world, null, false, groupId, out msg);
            PlacePiece("mod_varanda", inv, biome, doorX - 1, y1 + 1, 0, world, null, false, groupId, out msg);
            PlacePiece("mod_varanda", inv, biome, doorX + 1, y1 + 1, 0, world, null, false, groupId, out msg);

            if (placed != null)
            {
                string counterSprite = "Furniture/balcao_armazem.png";
                if (counterType == ProductionStationType.ForgeCounter) counterSprite = "Furniture/balcao_forja.png";
                else if (counterType == ProductionStationType.TownHallCounter) counterSprite = "Furniture/balcao_prefeitura.png";
                else if (counterType == ProductionStationType.FishingShopCounter) counterSprite = "Furniture/balcao_pesca.png";

                // Balcão físico completo de 3 tiles de largura (vendedor fica atrás em y0+1, jogador entra livremente por y0+3..y1-1)
                for (int cx = doorX - 1; cx <= doorX + 1; cx++)
                {
                    PlacedObject counter = new PlacedObject
                    {
                        Id = "vil_" + groupId + "_counter_" + (cx - (doorX - 1)),
                        ItemId = "item_bancada_trabalho",
                        Name = counterName,
                        SpriteKey = counterSprite,
                        Biome = biome,
                        TileX = cx,
                        TileY = y0 + 2,
                        BlocksMovement = true,
                        IsContainer = false,
                        StationType = counterType
                    };
                    placed.PlacedObjects.Add(counter);
                }

                AddDirectInteriorObject(placed, inv, biome, x0 + 2, y0 + 1, "item_estante_livros");
                AddDirectInteriorObject(placed, inv, biome, x1 - 2, y0 + 1, "item_armario_madeira");
                AddDirectInteriorObject(placed, inv, biome, x0 + 2, y1 - 2, "item_barril");
                AddDirectInteriorObject(placed, inv, biome, x1 - 2, y1 - 2, "item_vaso_planta");
                AddDirectInteriorObject(placed, inv, biome, doorX, y1 - 2, "item_tapete_artesanal");
                if (counterType == ProductionStationType.ForgeCounter)
                {
                    PlacedObject forgeFire = new PlacedObject
                    {
                        Id = "vil_forja_fire",
                        ItemId = "item_fogueira",
                        Name = "Fornalha da Forja",
                        SpriteKey = "Furniture/fogueira_0.png",
                        Biome = biome,
                        TileX = x0 + 3,
                        TileY = y0 + 2,
                        BlocksMovement = true,
                        StationType = ProductionStationType.Campfire,
                        IsLit = true
                    };
                    placed.PlacedObjects.Add(forgeFire);
                }
            }
        }

        /// <summary>
        /// Builds a Long Horizontal 3-room residence (Quarto | Sala | Cozinha side-by-side in one wide row!)
        /// with full-width front veranda and every room strictly 5x5..10x10 usable tiles!
        /// </summary>
        private void BuildLongHorizontalHouse(
            string groupId, string biome, int x0, int y0,
            int bedW, int livingW, int kitW, int usableH,
            string foundId, string floorId, string wallId, string pillarId,
            string doorId, string winId, string roofId,
            InventorySystem inv, WorldManager world, MasonryAndPlacementSystem placed,
            string signatureFurn1, string signatureFurn2)
        {
            bedW = Math.Max(5, Math.Min(10, bedW));
            livingW = Math.Max(5, Math.Min(10, livingW));
            kitW = Math.Max(5, Math.Min(10, kitW));
            usableH = Math.Max(5, Math.Min(10, usableH));

            int div1X = x0 + 1 + bedW;
            int div2X = div1X + 1 + livingW;
            int x1 = div2X + 1 + kitW;
            int y1 = y0 + 1 + usableH;
            int doorX = div1X + 1 + livingW / 2;
            int doorY = y1;
            int archY = y0 + 1 + usableH / 2;

            RegisteredRooms.Add(new ModularRoomSpec { HouseGroupId = groupId, RoomName = "Quarto", LayoutType = HouseLayoutType.LongHorizontal, UsableX = x0 + 1, UsableY = y0 + 1, UsableWidth = bedW, UsableHeight = usableH });
            RegisteredRooms.Add(new ModularRoomSpec { HouseGroupId = groupId, RoomName = "Sala", LayoutType = HouseLayoutType.LongHorizontal, UsableX = div1X + 1, UsableY = y0 + 1, UsableWidth = livingW, UsableHeight = usableH });
            RegisteredRooms.Add(new ModularRoomSpec { HouseGroupId = groupId, RoomName = "Cozinha", LayoutType = HouseLayoutType.LongHorizontal, UsableX = div2X + 1, UsableY = y0 + 1, UsableWidth = kitW, UsableHeight = usableH });

            string msg;
            for (int y = y0; y <= y1; y++)
            {
                for (int x = x0; x <= x1; x++)
                {
                    bool isPerim = (x == x0 || x == x1 || y == y0 || y == y1);
                    bool isCorner = (x == x0 || x == x1) && (y == y0 || y == y1);
                    bool isDoor = (x == doorX && y == doorY);
                    bool isFrontWin = (y == y1 && (x == x0 + 3 || x == x1 - 3 || x == doorX - 2 || x == doorX + 2));
                    bool isDivider = (!isPerim && (x == div1X || x == div2X));
                    bool isArch = isDivider && (y == archY);

                    PlacePiece(isPerim ? foundId : floorId, inv, biome, x, y, 0, world, null, false, groupId, out msg);

                    if (isDoor)
                    {
                        PlacePiece("mod_parede_porta", inv, biome, x, y, 0, world, null, false, groupId, out msg);
                        PlacePiece(doorId, inv, biome, x, y, 0, world, null, false, groupId, out msg);
                    }
                    else if (isCorner)
                        PlacePiece(pillarId, inv, biome, x, y, 0, world, null, false, groupId, out msg);
                    else if (isFrontWin)
                    {
                        PlacePiece("mod_parede_janela", inv, biome, x, y, 0, world, null, false, groupId, out msg);
                        PlacePiece(winId, inv, biome, x, y, 0, world, null, false, groupId, out msg);
                    }
                    else if (isArch)
                        PlacePiece("mod_parede_porta", inv, biome, x, y, 0, world, null, false, groupId, out msg);
                    else if (isPerim || isDivider)
                        PlacePiece(wallId, inv, biome, x, y, 0, world, null, false, groupId, out msg);

                    if (y < y1)
                    {
                        string rPiece = (y == y1 - 1) ? "mod_telhado_inclinado" : (isCorner ? "mod_telhado_canto" : roofId);
                        PlacePiece(rPiece, inv, biome, x, y, 0, world, null, false, groupId, out msg);
                    }
                }
            }

            // Long continuous front veranda + stairs
            for (int vx = x0 + 2; vx <= x1 - 2; vx++)
                PlacePiece(vx == doorX ? "mod_escada" : "mod_varanda", inv, biome, vx, y1 + 1, 0, world, null, false, groupId, out msg);

            if (placed != null)
            {
                AddDirectInteriorObject(placed, inv, biome, x0 + 2, y0 + 2, "item_cama_rural");
                AddDirectInteriorObject(placed, inv, biome, x0 + 3, y0 + 2, "item_mesa_pequena");
                AddDirectInteriorObject(placed, inv, biome, x0 + 4, y0 + 2, "item_armario_madeira");

                AddDirectInteriorObject(placed, inv, biome, div1X + 2, y0 + 2, "item_mesa_madeira");
                AddDirectInteriorObject(placed, inv, biome, div1X + 3, y0 + 2, "item_cadeira_madeira");
                AddDirectInteriorObject(placed, inv, biome, div1X + 2, y1 - 2, signatureFurn1);
                AddDirectInteriorObject(placed, inv, biome, doorX, y0 + 3, "item_tapete_artesanal");

                AddDirectInteriorObject(placed, inv, biome, div2X + 2, y0 + 2, "item_bancada_cozinha");
                AddDirectInteriorObject(placed, inv, biome, div2X + 3, y0 + 2, "item_prateleira_parede");
                AddDirectInteriorObject(placed, inv, biome, div2X + 4, y0 + 2, signatureFurn2);
            }
        }

        /// <summary>
        /// Builds a spacious modular residence with 3 distinct rooms (Quarto, Cozinha, Sala) in 5 distinct architectural silhouettes
        /// (LShapeRight, LShapeLeft, TShape, RecessedEntry, AsymmetricWing), every room strictly 5x5..10x10 usable tiles!
        /// </summary>
        private void BuildSpaciousThreeRoomHouse(
            string groupId, string biome, int x0, int y0,
            int bedUsableW, int kitUsableW, int backUsableH, int livingUsableW, int livingUsableH,
            HouseLayoutType layout, bool flipRooms,
            string foundId, string floorId, string wallId, string pillarId,
            string doorId, string winId, string roofId,
            InventorySystem inv, WorldManager world, MasonryAndPlacementSystem placed,
            string signatureFurn1, string signatureFurn2)
        {
            bedUsableW = Math.Max(5, Math.Min(10, bedUsableW));
            kitUsableW = Math.Max(5, Math.Min(10, kitUsableW));
            backUsableH = Math.Max(5, Math.Min(10, backUsableH));
            livingUsableW = Math.Max(5, Math.Min(10, livingUsableW));
            livingUsableH = Math.Max(5, Math.Min(10, livingUsableH));

            int leftBackW = flipRooms ? kitUsableW : bedUsableW;
            int rightBackW = flipRooms ? bedUsableW : kitUsableW;

            int backTotalW = leftBackW + rightBackW + 3;
            int dividerX = x0 + 1 + leftBackW;
            int splitY = y0 + 1 + backUsableH;
            int totalH = 1 + backUsableH + 1 + livingUsableH + 1;
            int y1 = y0 + totalH - 1;
            int x1Back = x0 + backTotalW - 1;

            // Vary front wing horizontal placement by architectural silhouette!
            int frontX0, frontX1;
            if (layout == HouseLayoutType.LShapeLeft)
            {
                frontX1 = x1Back;
                frontX0 = Math.Max(x0, frontX1 - (livingUsableW + 1));
            }
            else if (layout == HouseLayoutType.TShape)
            {
                int centerX = (x0 + x1Back) / 2;
                frontX0 = Math.Max(x0, centerX - (livingUsableW + 1) / 2);
                frontX1 = Math.Min(x1Back, frontX0 + livingUsableW + 1);
            }
            else if (layout == HouseLayoutType.RecessedEntry)
            {
                frontX0 = x0 + 1;
                frontX1 = Math.Min(x1Back - 1, frontX0 + livingUsableW + 1);
            }
            else if (layout == HouseLayoutType.AsymmetricWing)
            {
                frontX0 = x0 + 2;
                frontX1 = Math.Min(x1Back, frontX0 + livingUsableW + 1);
            }
            else // LShapeRight
            {
                frontX0 = x0;
                frontX1 = Math.Min(x1Back, x0 + livingUsableW + 1);
            }
            int actualLivingUsableW = Math.Max(5, Math.Min(10, (frontX1 - frontX0) - 1));
            int doorX = (frontX0 + frontX1) / 2;
            int doorY = y1;

            RegisteredRooms.Add(new ModularRoomSpec
            {
                HouseGroupId = groupId, RoomName = flipRooms ? "Cozinha" : "Quarto", LayoutType = layout,
                UsableX = x0 + 1, UsableY = y0 + 1, UsableWidth = leftBackW, UsableHeight = backUsableH
            });
            RegisteredRooms.Add(new ModularRoomSpec
            {
                HouseGroupId = groupId, RoomName = flipRooms ? "Quarto" : "Cozinha", LayoutType = layout,
                UsableX = dividerX + 1, UsableY = y0 + 1, UsableWidth = rightBackW, UsableHeight = backUsableH
            });
            RegisteredRooms.Add(new ModularRoomSpec
            {
                HouseGroupId = groupId, RoomName = "Sala", LayoutType = layout,
                UsableX = frontX0 + 1, UsableY = splitY + 1, UsableWidth = actualLivingUsableW, UsableHeight = livingUsableH
            });

            string msg;
            int leftArchX = x0 + 1 + leftBackW / 2;
            int rightArchX = dividerX + 1 + rightBackW / 2;
            bool leftOpensToFront = (leftArchX > frontX0 && leftArchX < frontX1);
            bool rightOpensToFront = (rightArchX > frontX0 && rightArchX < frontX1);
            int internalSideArchY = y0 + 1 + backUsableH / 2;

            for (int y = y0; y <= y1; y++)
            {
                int rowX0 = (y <= splitY) ? x0 : frontX0;
                int rowX1 = (y <= splitY) ? x1Back : frontX1;

                for (int x = rowX0; x <= rowX1; x++)
                {
                    bool isTop = (y == y0);
                    bool isBottom = (y == y1) || (y == splitY && (x < frontX0 || x > frontX1));
                    bool isLeft = (x == rowX0);
                    bool isRight = (x == rowX1);
                    bool isPerim = isTop || isBottom || isLeft || isRight;
                    bool isCorner = (isTop || isBottom) && (isLeft || isRight);
                    bool isFrontDoor = (y == doorY && x == doorX);
                    bool isFrontWin = (y == doorY && (x == doorX - 2 || x == doorX + 2) && x > frontX0 && x < frontX1);
                    bool isWingWin = (y == splitY && ((x == rightArchX && x > frontX1 && x < x1Back) || (x == leftArchX && x < frontX0 && x > x0)));

                    bool isVertDivider = (y > y0 && y < splitY && x == dividerX);
                    bool isSideArch = isVertDivider && (!leftOpensToFront || !rightOpensToFront) && (y == internalSideArchY);
                    bool isHorizDivider = (y == splitY && x > frontX0 && x < frontX1);
                    bool isFrontArch = isHorizDivider && ((leftOpensToFront && x == leftArchX) || (rightOpensToFront && x == rightArchX));

                    PlacePiece(isPerim ? foundId : floorId, inv, biome, x, y, 0, world, null, false, groupId, out msg);

                    if (isFrontDoor)
                    {
                        PlacePiece("mod_parede_porta", inv, biome, x, y, 0, world, null, false, groupId, out msg);
                        PlacePiece(doorId, inv, biome, x, y, 0, world, null, false, groupId, out msg);
                    }
                    else if (isCorner)
                        PlacePiece(pillarId, inv, biome, x, y, 0, world, null, false, groupId, out msg);
                    else if (isFrontWin || isWingWin)
                    {
                        PlacePiece("mod_parede_janela", inv, biome, x, y, 0, world, null, false, groupId, out msg);
                        PlacePiece(winId, inv, biome, x, y, 0, world, null, false, groupId, out msg);
                    }
                    else if (isFrontArch || isSideArch)
                        PlacePiece("mod_parede_porta", inv, biome, x, y, 0, world, null, false, groupId, out msg);
                    else if (isPerim || isVertDivider || isHorizDivider)
                        PlacePiece(wallId, inv, biome, x, y, 0, world, null, false, groupId, out msg);

                    bool isFacadeRow = (y == y1) || (y == splitY && (x < frontX0 || x > frontX1));
                    if (!isFacadeRow)
                    {
                        bool isEaveRow = (y == y1 - 1) || (y == splitY - 1 && (x < frontX0 || x > frontX1));
                        string rPiece = isEaveRow ? "mod_telhado_inclinado" : (isCorner ? "mod_telhado_canto" : roofId);
                        PlacePiece(rPiece, inv, biome, x, y, 0, world, null, false, groupId, out msg);
                    }
                }
            }

            // Entrance Stairs & Porch + optional lateral veranda in L/T recesses!
            PlacePiece("mod_escada", inv, biome, doorX, y1 + 1, 0, world, null, false, groupId, out msg);
            PlacePiece("mod_varanda", inv, biome, doorX - 1, y1 + 1, 0, world, null, false, groupId, out msg);
            PlacePiece("mod_varanda", inv, biome, doorX + 1, y1 + 1, 0, world, null, false, groupId, out msg);
            if (layout == HouseLayoutType.LShapeRight && frontX1 + 2 <= x1Back)
            {
                for (int vx = frontX1 + 1; vx <= Math.Min(x1Back - 1, frontX1 + 3); vx++)
                    PlacePiece("mod_varanda", inv, biome, vx, splitY + 1, 0, world, null, false, groupId, out msg);
            }
            else if (layout == HouseLayoutType.LShapeLeft && frontX0 - 2 >= x0)
            {
                for (int vx = Math.Max(x0 + 1, frontX0 - 3); vx <= frontX0 - 1; vx++)
                    PlacePiece("mod_varanda", inv, biome, vx, splitY + 1, 0, world, null, false, groupId, out msg);
            }

            if (placed != null)
            {
                int bedRoomX = flipRooms ? (dividerX + 2) : (x0 + 2);
                int kitRoomX = flipRooms ? (x0 + 2) : (dividerX + 2);

                AddDirectInteriorObject(placed, inv, biome, bedRoomX, y0 + 2, "item_cama_rural");
                AddDirectInteriorObject(placed, inv, biome, bedRoomX + 1, y0 + 2, "item_mesa_pequena");
                AddDirectInteriorObject(placed, inv, biome, bedRoomX + 3, y0 + 2, "item_armario_madeira");

                AddDirectInteriorObject(placed, inv, biome, kitRoomX, y0 + 2, "item_bancada_cozinha");
                AddDirectInteriorObject(placed, inv, biome, kitRoomX + 2, y0 + 2, "item_prateleira_parede");
                AddDirectInteriorObject(placed, inv, biome, kitRoomX + 3, y0 + 2, "item_barril");

                AddDirectInteriorObject(placed, inv, biome, frontX0 + 2, splitY + 2, "item_mesa_madeira");
                AddDirectInteriorObject(placed, inv, biome, frontX0 + 3, splitY + 2, "item_cadeira_madeira");
                AddDirectInteriorObject(placed, inv, biome, frontX0 + 2, y1 - 2, signatureFurn1);
                AddDirectInteriorObject(placed, inv, biome, frontX1 - 2, y1 - 2, signatureFurn2);
                AddDirectInteriorObject(placed, inv, biome, doorX, splitY + 3, "item_tapete_artesanal");
                AddDirectInteriorObject(placed, inv, biome, frontX1 - 2, splitY + 2, "item_vaso_planta");
            }
        }

        private void BuildBeachFishingShop(InventorySystem inv, WorldManager world, MasonryAndPlacementSystem placed)
        {
            string msg;
            string groupId = "Loja_Pesca_Praia";
            string biome = "Praia";
            int x0 = 36, y0 = 9, w = 8, h = 6;
            int x1 = x0 + w - 1;
            int y1 = y0 + h - 1;
            int doorX = 40, doorY = y1;

            for (int y = y0; y <= y1; y++)
            {
                for (int x = x0; x <= x1; x++)
                {
                    bool isPerimeter = (x == x0 || x == x1 || y == y0 || y == y1);
                    bool isCorner = (x == x0 || x == x1) && (y == y0 || y == y1);
                    bool isDoor = (x == doorX && y == doorY);
                    bool isFrontWindow = (y == y1 && (x == doorX - 2 || x == doorX + 2));

                    PlacePiece(isPerimeter ? "mod_fundacao_madeira" : "mod_piso_coqueiro", inv, biome, x, y, 0, world, null, false, groupId, out msg);

                    if (isDoor)
                    {
                        PlacePiece("mod_parede_porta", inv, biome, x, y, 0, world, null, false, groupId, out msg);
                        PlacePiece("mod_porta_simples", inv, biome, x, y, 0, world, null, false, groupId, out msg);
                    }
                    else if (isCorner)
                    {
                        PlacePiece("mod_pilar_madeira", inv, biome, x, y, 0, world, null, false, groupId, out msg);
                    }
                    else if (isFrontWindow)
                    {
                        PlacePiece("mod_parede_janela", inv, biome, x, y, 0, world, null, false, groupId, out msg);
                        PlacePiece("mod_janela_grande", inv, biome, x, y, 0, world, null, false, groupId, out msg);
                    }
                    else if (isPerimeter)
                    {
                        PlacePiece("mod_parede_coqueiro", inv, biome, x, y, 0, world, null, false, groupId, out msg);
                    }

                    // Keep front facade (y == y1) ALWAYS visible from outside!
                    if (y < y1)
                    {
                        string rPiece = (y == y1 - 1) ? "mod_telhado_inclinado" : (isCorner ? "mod_telhado_canto" : "mod_telhado_palha");
                        PlacePiece(rPiece, inv, biome, x, y, 0, world, null, false, groupId, out msg);
                    }
                }
            }

            // Beach porch & steps outside the Fishing Shop
            PlacePiece("mod_escada", inv, biome, doorX, y1 + 1, 0, world, null, false, groupId, out msg);
            PlacePiece("mod_varanda", inv, biome, doorX - 1, y1 + 1, 0, world, null, false, groupId, out msg);
            PlacePiece("mod_varanda", inv, biome, doorX + 1, y1 + 1, 0, world, null, false, groupId, out msg);

            if (placed != null)
            {
                // Balcão físico de pesca de 3 tiles em y0+2 (Velho Mateus fica atrás em y0+1, porta e passagem livres em y0+3..y1!)
                for (int cx = doorX - 1; cx <= doorX + 1; cx++)
                {
                    PlacedObject counter = new PlacedObject
                    {
                        Id = "vil_praia_fishing_counter_" + (cx - (doorX - 1)),
                        ItemId = "item_bancada_trabalho",
                        Name = "Balcão da Loja de Pesca",
                        SpriteKey = "Furniture/balcao_pesca.png",
                        Biome = biome,
                        TileX = cx,
                        TileY = y0 + 2,
                        BlocksMovement = true,
                        IsContainer = false,
                        StationType = ProductionStationType.FishingShopCounter
                    };
                    placed.PlacedObjects.Add(counter);
                }

                AddDirectInteriorObject(placed, inv, biome, x0 + 1, y0 + 1, "item_prateleira_parede");
                AddDirectInteriorObject(placed, inv, biome, x1 - 1, y0 + 1, "item_armario_madeira");
                AddDirectInteriorObject(placed, inv, biome, x0 + 1, y0 + 3, "item_vaso_planta");
                AddDirectInteriorObject(placed, inv, biome, x1 - 1, y0 + 3, "item_caixa");
                AddDirectInteriorObject(placed, inv, biome, doorX, y0 + 4, "item_tapete_artesanal");
            }
        }

        private void BuildModularHouseTemplate(
            string groupId, string biome, int x0, int y0, int w, int h, int doorX, int doorY,
            string foundId, string floorId, string wallId, string pillarId,
            string doorId, string winId, string roofId,
            InventorySystem inv, WorldManager world, MasonryAndPlacementSystem placed,
            string signatureFurn1, string signatureFurn2, bool flipRooms)
        {
            string msg;
            int x1 = x0 + w - 1;
            int y1 = y0 + h - 1;
            int splitX = x0 + (w / 2); // Internal divider between Quarto & Cozinha (upper half)
            int splitY = y0 + 3;       // Internal divider between back rooms (Quarto/Cozinha) & front Sala!

            for (int y = y0; y <= y1; y++)
            {
                for (int x = x0; x <= x1; x++)
                {
                    bool isPerimeter = (x == x0 || x == x1 || y == y0 || y == y1);
                    bool isCorner = (x == x0 || x == x1) && (y == y0 || y == y1);
                    bool isDoor = (x == doorX && y == doorY);
                    bool isFrontWindow = (y == y1 && (x == doorX - 2 || x == doorX + 2));

                    // Internal room divider walls with open doorways (mod_parede_porta) so NPCs & player circulate freely!
                    bool isVerticalDivider = (!isPerimeter && x == splitX && (y == y0 + 1 || y == y0 + 2));
                    bool isHorizDividerWall = (!isPerimeter && y == splitY && x == splitX);
                    bool isHorizDoorway = (!isPerimeter && y == splitY && (x == x0 + 2 || x == x1 - 2));

                    // Layer 0: Foundation on perimeter, interior floor inside
                    PlacePiece(isPerimeter ? foundId : floorId, inv, biome, x, y, 0, world, null, false, groupId, out msg);

                    // Layer 1 & 2: Exterior Walls, Corner Pillars, Windows, Walk-Through Front Door & Internal Room Dividers!
                    if (isDoor)
                    {
                        PlacePiece("mod_parede_porta", inv, biome, x, y, 0, world, null, false, groupId, out msg);
                        PlacePiece(doorId, inv, biome, x, y, 0, world, null, false, groupId, out msg);
                    }
                    else if (isCorner)
                    {
                        PlacePiece(pillarId, inv, biome, x, y, 0, world, null, false, groupId, out msg);
                    }
                    else if (isFrontWindow)
                    {
                        PlacePiece("mod_parede_janela", inv, biome, x, y, 0, world, null, false, groupId, out msg);
                        PlacePiece(winId, inv, biome, x, y, 0, world, null, false, groupId, out msg);
                    }
                    else if (isPerimeter || isVerticalDivider || isHorizDividerWall)
                    {
                        PlacePiece(wallId, inv, biome, x, y, 0, world, null, false, groupId, out msg);
                    }
                    else if (isHorizDoorway)
                    {
                        // Interior archway connecting Sala <-> Quarto and Sala <-> Cozinha (walkable!)
                        PlacePiece("mod_parede_porta", inv, biome, x, y, 0, world, null, false, groupId, out msg);
                    }

                    // Layer 3: Roof Support Beams
                    if (y == y0 + 1 || y == y1 - 2)
                        PlacePiece("mod_viga_horizontal", inv, biome, x, y, 0, world, null, false, groupId, out msg);

                    // Layer 4: Modular Roof covers y0..y1-1 ONLY so the front facade (y == y1: wall, door, windows, pillars)
                    // stays 100% VISIBLE from outside (Reference Image 1), and fades away smoothly when entering (Reference Image 2)!
                    if (y < y1)
                    {
                        string rPiece = (y == y1 - 1) ? "mod_telhado_inclinado" : (isCorner ? "mod_telhado_canto" : roofId);
                        PlacePiece(rPiece, inv, biome, x, y, 0, world, null, false, groupId, out msg);
                    }
                }
            }

            // Front Veranda & Entrance Stairs right outside the door (y1 + 1)
            PlacePiece("mod_escada", inv, biome, doorX, y1 + 1, 0, world, null, false, groupId, out msg);
            PlacePiece("mod_varanda", inv, biome, doorX - 1, y1 + 1, 0, world, null, false, groupId, out msg);
            PlacePiece("mod_varanda", inv, biome, doorX + 1, y1 + 1, 0, world, null, false, groupId, out msg);

            // Furnish the 3 distinct rooms (Quarto, Cozinha, Sala) using player-craftable furniture!
            if (placed != null)
            {
                int bedroomX = flipRooms ? (x1 - 1) : (x0 + 1);
                int bedSideX = flipRooms ? (x1 - 2) : (x0 + 2);
                int kitchenX = flipRooms ? (x0 + 1) : (x1 - 1);
                int kitchenSideX = flipRooms ? (x0 + 2) : (x1 - 2);

                // 1. QUARTO (Cama + Criado-mudo/Mesa Pequena)
                AddDirectInteriorObject(placed, inv, biome, bedroomX, y0 + 1, "item_cama_rural");
                AddDirectInteriorObject(placed, inv, biome, bedSideX, y0 + 1, "item_mesa_pequena");

                // 2. COZINHA (Bancada de Cozinha + Armário/Prateleira)
                AddDirectInteriorObject(placed, inv, biome, kitchenX, y0 + 1, "item_bancada_cozinha");
                AddDirectInteriorObject(placed, inv, biome, kitchenSideX, y0 + 1, "item_prateleira_parede");

                // 3. SALA DE ESTAR (Móveis da profissão/convivência + Tapete + Vaso de Planta)
                AddDirectInteriorObject(placed, inv, biome, x0 + 1, y1 - 1, signatureFurn1);
                AddDirectInteriorObject(placed, inv, biome, x1 - 1, y1 - 1, signatureFurn2);
                AddDirectInteriorObject(placed, inv, biome, doorX, y1 - 1, "item_tapete_artesanal");
                AddDirectInteriorObject(placed, inv, biome, x0 + 1, splitY, "item_vaso_planta");
            }
        }

        private static void AddDirectInteriorObject(MasonryAndPlacementSystem placed, InventorySystem inv, string biome, int x, int y, string itemId)
        {
            if (placed.GetAt(biome, x, y) != null) return;
            ItemDefinition def = inv != null ? inv.GetItemDef(itemId) : null;
            if (def == null) return;
            PlacedObject obj = new PlacedObject
            {
                Id = "vil_" + biome + "_" + x + "_" + y,
                ItemId = itemId,
                Name = def.Name,
                SpriteKey = def.SpriteKey,
                Biome = biome,
                TileX = x,
                TileY = y,
                Rotation = 0,
                BlocksMovement = false, // Allow NPCs & player to navigate smoothly inside compact 5x4 interior!
                IsContainer = (itemId == "item_barril" || itemId == "item_bau" || itemId == "item_caixa" || itemId == "item_cesto"),
                StationType = (itemId == "item_bancada_crafting" ? ProductionStationType.CraftingBench :
                              (itemId == "station_carpintaria" ? ProductionStationType.CarpentryBench : ProductionStationType.None))
            };
            if (obj.IsContainer) obj.EnsureContainerSlots();
            placed.PlacedObjects.Add(obj);
        }
    }
}
