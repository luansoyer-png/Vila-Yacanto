using System;
using System.Collections.Generic;
using VilaYacanto.Animals;
using VilaYacanto.Crafting;
using VilaYacanto.Farming;
using VilaYacanto.Inventory;
using VilaYacanto.NPCs;
using VilaYacanto.Resources;
using VilaYacanto.World;

namespace VilaYacanto.Player
{
    public enum TouchTargetKind
    {
        None = 0,
        MoveOnly = 1,
        Tree = 2,
        RockOrOre = 3,
        RipeCrop = 4,
        GroundItem = 5,
        Animal = 6,
        Npc = 7,
        DoorOrPortal = 8,
        PlacedObject = 9,
        Building = 10
    }

    public struct GridPoint
    {
        public int X;
        public int Y;
        public GridPoint(int x, int y) { X = x; Y = y; }
    }

    /// <summary>
    /// Full A* Tap-to-Move Navigation & Tap-to-Collect / Auto-Tool Interaction System
    /// shared seamlessly between Android Touch Controls and Windows Click-to-Move!
    /// Zero keyboard/WASD required: tap any ground tile to walk smoothly around obstacles,
    /// or tap any tree/rock/crop/animal/NPC/door/object to walk up, auto-select tool, and interact.
    /// </summary>
    public class TouchNavigationSystem
    {
        public List<GridPoint> CurrentPath { get; private set; }
        public int CurrentWaypointIndex { get; private set; }
        public TouchTargetKind PendingTargetKind { get; private set; }
        public int TargetTileX { get; private set; }
        public int TargetTileY { get; private set; }
        public string TargetEntityId { get; private set; }
        public bool HasActivePath { get { return CurrentPath != null && CurrentWaypointIndex < CurrentPath.Count; } }
        public bool HasPendingAction { get { return PendingTargetKind != TouchTargetKind.None && PendingTargetKind != TouchTargetKind.MoveOnly; } }
        public bool IsWalking { get; private set; }
        public float TargetIndicatorPulse { get; private set; }

        private const int MaxExpandedNodes = 1600;

        public TouchNavigationSystem()
        {
            CurrentPath = new List<GridPoint>();
            PendingTargetKind = TouchTargetKind.None;
            TargetEntityId = "";
        }

        public void Cancel()
        {
            CurrentPath.Clear();
            CurrentWaypointIndex = 0;
            PendingTargetKind = TouchTargetKind.None;
            TargetEntityId = "";
        }

        /// <summary>
        /// Inspects what is at the tapped world tile (tx, ty) and computes an A* path
        /// to either the exact tile (for movement/portals/crops) or the closest walkable
        /// adjacent tile (for trees, rocks, NPCs, animals, chests, stations, buildings).
        /// </summary>
        public bool HandleWorldTap(
            string biome, float playerX, float playerY, int tx, int ty,
            WorldManager world, ResourceSystem resources, FarmingSystem farming,
            AnimalManager animals, NPCSystem npcs, MasonryAndPlacementSystem placed,
            ModularBuildingSystem modular, Func<int, int, bool> isBlocked,
            out string statusFeedback)
        {
            statusFeedback = "";
            if (world == null) return false;

            int maxW = world.GetBiomeWidth(biome);
            int maxH = world.GetBiomeHeight(biome);
            if (tx < 0 || ty < 0 || tx >= maxW || ty >= maxH) return false;

            int startX = (int)Math.Round(playerX);
            int startY = (int)Math.Round(playerY);

            TouchTargetKind kind = TouchTargetKind.MoveOnly;
            string entityId = "";
            bool approachAdjacent = false;

            // 1. Check NPC at tapped tile (within 1.15 tile tap tolerance for comfortable finger tapping!)
            if (npcs != null)
            {
                for (int i = 0; i < npcs.Villagers.Count; i++)
                {
                    NPCData n = npcs.Villagers[i];
                    if (string.Equals(n.Biome, biome, StringComparison.OrdinalIgnoreCase) &&
                        Math.Abs(n.X - tx) <= 1.1f && Math.Abs(n.Y - ty) <= 1.1f)
                    {
                        kind = TouchTargetKind.Npc;
                        entityId = n.Id;
                        tx = (int)Math.Round(n.X);
                        ty = (int)Math.Round(n.Y);
                        approachAdjacent = true;
                        break;
                    }
                }
            }

            // 2. Check Animal at tapped tile (animals live in Fazenda/Floresta)
            if (kind == TouchTargetKind.MoveOnly && animals != null &&
                (string.Equals(biome, "Fazenda", StringComparison.OrdinalIgnoreCase) || string.Equals(biome, "Floresta", StringComparison.OrdinalIgnoreCase)))
            {
                for (int i = 0; i < animals.Animals.Count; i++)
                {
                    AnimalData a = animals.Animals[i];
                    if (Math.Abs(a.X - tx) <= 1.15f && Math.Abs(a.Y - ty) <= 1.15f)
                    {
                        kind = TouchTargetKind.Animal;
                        entityId = a.Name ?? ("animal_" + i);
                        tx = (int)Math.Round(a.X);
                        ty = (int)Math.Round(a.Y);
                        approachAdjacent = true;
                        break;
                    }
                }
            }

            // 3. Check PlacedObject (chest, campfire, crafting bench, shop counter, bed)
            if (kind == TouchTargetKind.MoveOnly && placed != null)
            {
                PlacedObject po = placed.GetAt(biome, tx, ty);
                if (po != null)
                {
                    kind = TouchTargetKind.PlacedObject;
                    entityId = po.Id;
                    approachAdjacent = po.BlocksMovement;
                }
            }

            // 4. Check ResourceNode (Tree -> Axe, Rock/Ore -> Pickaxe, Bush/Herb -> Collect)
            if (kind == TouchTargetKind.MoveOnly && resources != null)
            {
                ResourceNode rn = resources.GetNodeAt(biome, tx, ty);
                if (rn != null)
                {
                    kind = rn.NodeType == ResourceNodeType.Tree ? TouchTargetKind.Tree
                        : (rn.NodeType == ResourceNodeType.Rock ? TouchTargetKind.RockOrOre : TouchTargetKind.GroundItem);
                    approachAdjacent = true;
                }
            }

            // 5. Check Ripe Crop in Fazenda
            if (kind == TouchTargetKind.MoveOnly && farming != null && string.Equals(biome, "Fazenda", StringComparison.OrdinalIgnoreCase))
            {
                FarmTileData plot;
                if (farming.Tiles.TryGetValue(tx + "," + ty, out plot) && plot != null && plot.IsReadyToHarvest())
                {
                    kind = TouchTargetKind.RipeCrop;
                    approachAdjacent = false;
                }
            }

            // 6. Check Portal or Modular Door or Static Building Door
            if (kind == TouchTargetKind.MoveOnly)
            {
                if (world.GetPortalAt(biome, tx, ty) != null)
                {
                    kind = TouchTargetKind.DoorOrPortal;
                    approachAdjacent = false;
                }
                else if (modular != null)
                {
                    List<ModularPiece> mp = modular.GetPiecesAt(biome, tx, ty);
                    if (mp != null && mp.Exists(p => p.IsDoor))
                    {
                        kind = TouchTargetKind.DoorOrPortal;
                        approachAdjacent = false;
                    }
                }
            }
            if (kind == TouchTargetKind.MoveOnly && world.Buildings.ContainsKey(biome))
            {
                List<BuildingObject> blist = world.Buildings[biome];
                for (int i = 0; i < blist.Count; i++)
                {
                    BuildingObject b = blist[i];
                    if (tx >= b.TileX && tx < b.TileX + b.WidthTiles && ty >= b.TileY && ty < b.TileY + b.HeightTiles)
                    {
                        kind = TouchTargetKind.Building;
                        entityId = b.Name;
                        tx = b.DoorTileX;
                        ty = b.DoorTileY;
                        approachAdjacent = false;
                        break;
                    }
                }
            }

            TargetTileX = tx;
            TargetTileY = ty;
            PendingTargetKind = kind;
            TargetEntityId = entityId;

            // Already standing right next to (or on) the target? Trigger immediately!
            int manhattan = Math.Abs(startX - tx) + Math.Abs(startY - ty);
            if ((approachAdjacent && manhattan <= 1) || (!approachAdjacent && manhattan == 0))
            {
                CurrentPath.Clear();
                CurrentWaypointIndex = 0;
                return true;
            }

            // Pick best reachable destination tile
            int goalX = tx;
            int goalY = ty;
            if (approachAdjacent || (isBlocked != null && isBlocked(goalX, goalY)))
            {
                if (!FindBestAdjacentWalkable(startX, startY, tx, ty, maxW, maxH, isBlocked, out goalX, out goalY))
                {
                    Cancel();
                    statusFeedback = "Sem caminho livre até o local selecionado.";
                    return false;
                }
            }

            List<GridPoint> path = FindPathAStar(startX, startY, goalX, goalY, maxW, maxH, isBlocked);
            if (path == null || path.Count == 0)
            {
                Cancel();
                statusFeedback = "Obstáculo bloqueando o caminho.";
                return false;
            }

            CurrentPath = path;
            CurrentWaypointIndex = 0;
            return true;
        }

        /// <summary>
        /// Advances the player smoothly along the active A* path without teleporting.
        /// Returns true on the exact frame the player arrives at the target and should execute PendingTargetKind.
        /// </summary>
        public bool UpdateMovement(float dt, PlayerController player, Func<float, float, bool> canStandAt, out TouchTargetKind arrivedAction)
        {
            arrivedAction = TouchTargetKind.None;
            TargetIndicatorPulse += dt * 4.5f;

            if (player == null) return false;

            if (!HasActivePath)
            {
                if (HasPendingAction)
                {
                    arrivedAction = PendingTargetKind;
                    player.FaceTowardTile(TargetTileX, TargetTileY);
                    PendingTargetKind = TouchTargetKind.None;
                    return true;
                }
                return false;
            }

            GridPoint wp = CurrentPath[CurrentWaypointIndex];
            float dx = wp.X - player.X;
            float dy = wp.Y - player.Y;
            float dist = (float)Math.Sqrt(dx * dx + dy * dy);
            float step = Math.Max(0.01f, player.MoveSpeed * dt);

            if (dist <= step + 0.04f)
            {
                if (canStandAt == null || canStandAt(wp.X, wp.Y))
                {
                    player.X = wp.X;
                    player.Y = wp.Y;
                }
                CurrentWaypointIndex++;
                if (CurrentWaypointIndex >= CurrentPath.Count)
                {
                    CurrentPath.Clear();
                    CurrentWaypointIndex = 0;
                    if (HasPendingAction)
                    {
                        arrivedAction = PendingTargetKind;
                        player.FaceTowardTile(TargetTileX, TargetTileY);
                        PendingTargetKind = TouchTargetKind.None;
                        return true;
                    }
                }
                return false;
            }

            float nx = player.X + (dx / dist) * step;
            float ny = player.Y + (dy / dist) * step;
            player.FaceTowardTile(wp.X, wp.Y);

            if (canStandAt == null || canStandAt(nx, ny))
            {
                player.X = nx;
                player.Y = ny;
                IsWalking = true;
            }
            else if (canStandAt(nx, player.Y))
            {
                player.X = nx;
                IsWalking = true;
            }
            else if (canStandAt(player.X, ny))
            {
                player.Y = ny;
                IsWalking = true;
            }
            else
            {
                // Blocked dynamically by an NPC or new obstacle: stop gracefully!
                Cancel();
                IsWalking = false;
            }
            return false;
        }

        private static bool FindBestAdjacentWalkable(int startX, int startY, int tx, int ty, int maxW, int maxH, Func<int, int, bool> isBlocked, out int bestX, out int bestY)
        {
            bestX = tx;
            bestY = ty;
            int bestDist = int.MaxValue;
            int[,] offsets = { { 0, 1 }, { 0, -1 }, { -1, 0 }, { 1, 0 }, { -1, 1 }, { 1, 1 }, { -1, -1 }, { 1, -1 } };
            for (int i = 0; i < offsets.GetLength(0); i++)
            {
                int nx = tx + offsets[i, 0];
                int ny = ty + offsets[i, 1];
                if (nx < 0 || ny < 0 || nx >= maxW || ny >= maxH) continue;
                if (isBlocked != null && isBlocked(nx, ny)) continue;
                int d = Math.Abs(nx - startX) + Math.Abs(ny - startY);
                if (d < bestDist)
                {
                    bestDist = d;
                    bestX = nx;
                    bestY = ny;
                }
            }
            return bestDist < int.MaxValue;
        }

        public static List<GridPoint> FindPathAStar(int startX, int startY, int goalX, int goalY, int maxW, int maxH, Func<int, int, bool> isBlocked)
        {
            if (startX == goalX && startY == goalY) return new List<GridPoint>();

            int startKey = startY * maxW + startX;
            int goalKey = goalY * maxW + goalX;

            Dictionary<int, int> gScore = new Dictionary<int, int>();
            Dictionary<int, int> cameFrom = new Dictionary<int, int>();
            HashSet<int> closed = new HashSet<int>();
            List<int> open = new List<int> { startKey };
            Dictionary<int, int> fScore = new Dictionary<int, int>();

            gScore[startKey] = 0;
            fScore[startKey] = Heuristic(startX, startY, goalX, goalY);

            int[,] dirs = { { 1, 0, 10 }, { -1, 0, 10 }, { 0, 1, 10 }, { 0, -1, 10 }, { 1, 1, 14 }, { -1, 1, 14 }, { 1, -1, 14 }, { -1, -1, 14 } };
            int expanded = 0;

            while (open.Count > 0 && expanded < MaxExpandedNodes)
            {
                int bestIdx = 0;
                int bestF = fScore[open[0]];
                for (int i = 1; i < open.Count; i++)
                {
                    int cf = fScore[open[i]];
                    if (cf < bestF) { bestF = cf; bestIdx = i; }
                }

                int current = open[bestIdx];
                if (current == goalKey)
                    return ReconstructPath(cameFrom, current, startKey, maxW);

                open.RemoveAt(bestIdx);
                closed.Add(current);
                expanded++;

                int cx = current % maxW;
                int cy = current / maxW;
                int cg = gScore[current];

                for (int d = 0; d < 8; d++)
                {
                    int dx = dirs[d, 0];
                    int dy = dirs[d, 1];
                    int nx = cx + dx;
                    int ny = cy + dy;
                    if (nx < 0 || ny < 0 || nx >= maxW || ny >= maxH) continue;

                    int nKey = ny * maxW + nx;
                    if (closed.Contains(nKey)) continue;

                    if (nKey != goalKey && isBlocked != null && isBlocked(nx, ny)) continue;

                    // Prevent diagonal corner-cutting through solid obstacles
                    if (dx != 0 && dy != 0 && isBlocked != null)
                    {
                        if (isBlocked(cx + dx, cy) || isBlocked(cx, cy + dy)) continue;
                    }

                    int tentativeG = cg + dirs[d, 2];
                    int prevG;
                    if (!gScore.TryGetValue(nKey, out prevG) || tentativeG < prevG)
                    {
                        cameFrom[nKey] = current;
                        gScore[nKey] = tentativeG;
                        fScore[nKey] = tentativeG + Heuristic(nx, ny, goalX, goalY);
                        if (!open.Contains(nKey)) open.Add(nKey);
                    }
                }
            }

            return null;
        }

        private static int Heuristic(int x1, int y1, int x2, int y2)
        {
            int dx = Math.Abs(x1 - x2);
            int dy = Math.Abs(y1 - y2);
            return 10 * (dx + dy) - 6 * Math.Min(dx, dy);
        }

        private static List<GridPoint> ReconstructPath(Dictionary<int, int> cameFrom, int current, int startKey, int maxW)
        {
            List<GridPoint> path = new List<GridPoint>();
            while (current != startKey && cameFrom.ContainsKey(current))
            {
                path.Add(new GridPoint(current % maxW, current / maxW));
                current = cameFrom[current];
            }
            path.Reverse();
            return path;
        }
    }
}
