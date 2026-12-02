using System;
using System.Collections.Generic;
using System.Drawing;
using VilaYacanto.Resources;
using VilaYacanto.Time;
using VilaYacanto.World;

namespace VilaYacanto.Animals
{
    public static class AnimalAI
    {
        private static readonly Random _rng = new Random(404);
        private static readonly int[] DirX = { 1, -1, 0, 0 };
        private static readonly int[] DirY = { 0, 0, 1, -1 };

        /// <summary>
        /// In Vila Yacanto, tile (tx, ty) has its logical & visual ground-center at integer coordinates (tx, ty).
        /// </summary>
        public static void SnapToTileCenter(AnimalData a)
        {
            if (a == null) return;
            a.X = (float)Math.Round(a.X);
            a.Y = (float)Math.Round(a.Y);
            a.TargetX = a.X;
            a.TargetY = a.Y;
            a.EnsureGridPath();
            a.GridPath.Clear();
            a.ActiveWaypoint = new Point(int.MinValue, int.MinValue);
        }

        public static void SnapToNearestValidTileCenter(AnimalData a, WorldManager world, ResourceSystem resources)
        {
            if (a == null) return;
            int bx = (int)Math.Round(a.X);
            int by = (int)Math.Round(a.Y);
            if (world == null || IsValidAnimalTile(a, bx, by, world, resources))
            {
                a.X = bx; a.Y = by;
                a.TargetX = bx; a.TargetY = by;
                return;
            }
            for (int r = 1; r <= 6; r++)
            {
                for (int dy = -r; dy <= r; dy++)
                {
                    for (int dx = -r; dx <= r; dx++)
                    {
                        if (Math.Abs(dx) != r && Math.Abs(dy) != r) continue;
                        if (IsValidAnimalTile(a, bx + dx, by + dy, world, resources))
                        {
                            a.X = bx + dx; a.Y = by + dy;
                            a.TargetX = a.X; a.TargetY = a.Y;
                            return;
                        }
                    }
                }
            }
            a.X = bx; a.Y = by;
            a.TargetX = bx; a.TargetY = by;
        }

        public static bool IsValidAnimalTile(AnimalData a, int tx, int ty, WorldManager world, ResourceSystem resources)
        {
            if (world == null) return true;
            int w = world.GetBiomeWidth(a.Biome);
            int h = world.GetBiomeHeight(a.Biome);
            if (tx < 2 || ty < 2 || tx >= w - 2 || ty >= h - 2)
                return false;

            if (a.Species == AnimalSpecies.Jacare)
            {
                // Jacarés respect the aquatic/bank tile grid and never wander inland onto terrestrial obstacles
                bool jacWater = world.IsWaterTile(a.Biome, tx, ty);
                if (!jacWater && world.IsTileBlocked(a.Biome, tx, ty)) return false;
                if (resources != null && resources.GetNodeAt(a.Biome, tx, ty) != null) return false;
                return jacWater || world.GetWaterSignedDistance(a.Biome, tx + 0.5f, ty + 0.5f) <= 1.05f;
            }

            bool isWater = world.IsWaterTile(a.Biome, tx, ty);
            if (isWater && !a.CanSwim)
                return false;

            if (!isWater && world.IsTileBlocked(a.Biome, tx, ty))
                return false;

            if (resources != null && resources.GetNodeAt(a.Biome, tx, ty) != null)
                return false;

            return true;
        }

        public static bool IsValidAnimalPos(AnimalData a, float x, float y, WorldManager world, ResourceSystem resources)
        {
            return IsValidAnimalTile(a, (int)Math.Round(x), (int)Math.Round(y), world, resources);
        }

        /// <summary>
        /// Fast bounded A* pathfinder on the integer tile grid from current tile center to goal tile center.
        /// </summary>
        public static List<Point> FindGridPath(AnimalData a, int startX, int startY, int goalX, int goalY, WorldManager world, ResourceSystem resources, int maxExpanded = 160)
        {
            List<Point> result = new List<Point>();
            if (startX == goalX && startY == goalY) return result;
            if (!IsValidAnimalTile(a, goalX, goalY, world, resources)) return result;

            Point start = new Point(startX, startY);
            Point goal = new Point(goalX, goalY);
            List<Point> open = new List<Point> { start };
            HashSet<long> closed = new HashSet<long>();
            Dictionary<long, Point> cameFrom = new Dictionary<long, Point>();
            Dictionary<long, int> gScore = new Dictionary<long, int>();
            Dictionary<long, int> fScore = new Dictionary<long, int>();

            long startKey = Pack(startX, startY);
            gScore[startKey] = 0;
            fScore[startKey] = Math.Abs(goalX - startX) + Math.Abs(goalY - startY);

            int expanded = 0;
            while (open.Count > 0 && expanded < maxExpanded)
            {
                int bestIdx = 0;
                int bestF = int.MaxValue;
                for (int i = 0; i < open.Count; i++)
                {
                    int fv;
                    if (!fScore.TryGetValue(Pack(open[i].X, open[i].Y), out fv)) fv = int.MaxValue;
                    if (fv < bestF) { bestF = fv; bestIdx = i; }
                }

                Point cur = open[bestIdx];
                open.RemoveAt(bestIdx);
                long curKey = Pack(cur.X, cur.Y);
                if (cur.X == goal.X && cur.Y == goal.Y)
                {
                    // Reconstruct tile-center path (excluding start tile)
                    Point trace = cur;
                    while (!(trace.X == start.X && trace.Y == start.Y))
                    {
                        result.Add(trace);
                        if (!cameFrom.TryGetValue(Pack(trace.X, trace.Y), out trace)) break;
                    }
                    result.Reverse();
                    return result;
                }

                if (!closed.Add(curKey)) continue;
                expanded++;
                int curG = gScore[curKey];

                for (int d = 0; d < 4; d++)
                {
                    int nx = cur.X + DirX[d];
                    int ny = cur.Y + DirY[d];
                    long nKey = Pack(nx, ny);
                    if (closed.Contains(nKey)) continue;
                    if (!IsValidAnimalTile(a, nx, ny, world, resources)) continue;

                    int tentG = curG + 1;
                    int oldG;
                    if (!gScore.TryGetValue(nKey, out oldG) || tentG < oldG)
                    {
                        cameFrom[nKey] = cur;
                        gScore[nKey] = tentG;
                        fScore[nKey] = tentG + Math.Abs(goalX - nx) + Math.Abs(goalY - ny);
                        bool inOpen = false;
                        for (int oi = 0; oi < open.Count; oi++)
                            if (open[oi].X == nx && open[oi].Y == ny) { inOpen = true; break; }
                        if (!inOpen) open.Add(new Point(nx, ny));
                    }
                }
            }
            return result;
        }

        private static long Pack(int x, int y) { return ((long)x << 32) | (uint)y; }

        public static bool SetGridDestination(AnimalData a, int goalX, int goalY, WorldManager world, ResourceSystem resources)
        {
            if (a == null) return false;
            a.EnsureGridPath();
            int sx = (int)Math.Round(a.X);
            int sy = (int)Math.Round(a.Y);
            if (sx == goalX && sy == goalY)
            {
                SnapToTileCenter(a);
                return true;
            }
            List<Point> path = FindGridPath(a, sx, sy, goalX, goalY, world, resources);
            if (path.Count == 0) return false;

            a.GridPath.Clear();
            for (int i = 0; i < path.Count; i++)
                a.GridPath.Enqueue(path[i]);
            a.ActiveWaypoint = a.GridPath.Dequeue();
            a.TargetX = goalX;
            a.TargetY = goalY;
            return true;
        }

        /// <summary>
        /// Steps the animal smoothly from tile center to tile center along its A* GridPath.
        /// Returns true if still moving, false once cleanly snapped to the exact center of its final tile!
        /// </summary>
        public static bool StepAlongGridPath(AnimalData a, float dt, float speed, WorldManager world, ResourceSystem resources, bool finishCurrentTileOnly = false)
        {
            a.EnsureGridPath();
            if (a.ActiveWaypoint.X == int.MinValue)
            {
                if (a.GridPath.Count > 0)
                    a.ActiveWaypoint = a.GridPath.Dequeue();
                else
                {
                    SnapToTileCenter(a);
                    return false;
                }
            }

            float wx = a.ActiveWaypoint.X;
            float wy = a.ActiveWaypoint.Y;
            float dx = wx - a.X;
            float dy = wy - a.Y;
            float dist = (float)Math.Sqrt(dx * dx + dy * dy);
            float step = Math.Max(0.001f, speed * dt);

            if (dist > 0.001f)
            {
                if (Math.Abs(dx) >= Math.Abs(dy))
                    a.Facing = dx < 0f ? 2 : 3;
                else
                    a.Facing = dy < 0f ? 1 : 0;
            }

            if (step >= dist)
            {
                // Reached exact tile center of current waypoint!
                a.X = wx;
                a.Y = wy;
                a.AnimPhase += dt * (a.State == AnimalState.Fugindo ? 16f : 9f);
                if (world != null) UpdateSwimmingAndWaterSplash(a, world);

                if (finishCurrentTileOnly || a.GridPath.Count == 0)
                {
                    a.GridPath.Clear();
                    a.ActiveWaypoint = new Point(int.MinValue, int.MinValue);
                    a.TargetX = a.X;
                    a.TargetY = a.Y;
                    return false;
                }

                // Validate next tile before stepping onto it (in case an obstacle was placed dynamically)
                Point next = a.GridPath.Dequeue();
                if (!IsValidAnimalTile(a, next.X, next.Y, world, resources))
                {
                    a.GridPath.Clear();
                    a.ActiveWaypoint = new Point(int.MinValue, int.MinValue);
                    a.TargetX = a.X;
                    a.TargetY = a.Y;
                    return false;
                }
                a.ActiveWaypoint = next;
                return true;
            }
            else
            {
                a.X += (dx / dist) * step;
                a.Y += (dy / dist) * step;
                a.AnimPhase += dt * (a.State == AnimalState.Fugindo ? 16f : 9f);
                if (world != null) UpdateSwimmingAndWaterSplash(a, world);
                return true;
            }
        }

        public static void UpdateAnimal(
            AnimalData a,
            float dt,
            float playerX,
            float playerY,
            float playerSpeed,
            string currentBiome,
            TimeSystem time,
            WorldManager world,
            ResourceSystem resources)
        {
            if (a.IsDeadAndRemoved)
                return;

            a.EnsureGridPath();
            if (a.InteractionAnimTimer > 0f) a.InteractionAnimTimer = Math.Max(0f, a.InteractionAnimTimer - dt);
            if (a.HitFlashTimer > 0f) a.HitFlashTimer = Math.Max(0f, a.HitFlashTimer - dt);
            if (a.WaterSplashTimer > 0f) a.WaterSplashTimer = Math.Max(0f, a.WaterSplashTimer - dt);
            if (a.EggLayAnimTimer > 0f) a.EggLayAnimTimer = Math.Max(0f, a.EggLayAnimTimer - dt);

            // 0. Non-instantaneous Death Animation
            if (a.IsDying || a.State == AnimalState.Morto || a.HP <= 0)
            {
                a.IsDying = true;
                a.State = AnimalState.Morto;
                if (a.DeathAnimProgress < 1.0f)
                    a.DeathAnimProgress = Math.Min(1.0f, a.DeathAnimProgress + dt * 1.45f);
                else
                {
                    a.CorpseRemainTimer -= dt;
                    if (a.CorpseRemainTimer <= 0f) a.IsDeadAndRemoved = true;
                }
                return;
            }

            // 1. Player Proximity Detection (wild/skittish animals alert & flee using A* grid tiles)
            bool sameBiome = string.Equals(a.Biome, currentBiome, StringComparison.OrdinalIgnoreCase);
            float distToPlayer = 999f;
            if (sameBiome && playerX > -50f && a.IsSkittish && a.OwnershipState == AnimalOwnershipState.Wild)
            {
                float pdx = a.X - playerX;
                float pdy = a.Y - playerY;
                distToPlayer = (float)Math.Sqrt(pdx * pdx + pdy * pdy);

                float detectRad = a.DetectionRadius;
                if (playerSpeed > 3.8f) detectRad += 1.1f;
                if (a.IsWounded) detectRad += 1.5f;

                if (distToPlayer <= detectRad && a.State != AnimalState.Fugindo && a.State != AnimalState.Alertado)
                {
                    a.FaceToward(playerX, playerY);
                    a.State = AnimalState.Alertado;
                    a.AlertTimer = 0.20f;
                    a.StateTimer = 0.20f;
                }
            }

            // 2. Alertado (!) State -> Transition to A* Grid Fleeing
            if (a.State == AnimalState.Alertado)
            {
                if (!a.IsAtTileCenter() && a.ActiveWaypoint.X != int.MinValue)
                {
                    StepAlongGridPath(a, dt, a.MoveSpeed, world, resources, true);
                    return;
                }
                SnapToTileCenter(a);
                a.AlertTimer -= dt;
                if (a.AlertTimer <= 0f)
                    StartSpeciesFleeFromPlayer(a, playerX, playerY, world, resources);
                return;
            }

            // 3. Night-time sleep (finish current tile first so animals NEVER sleep between tiles!)
            bool isNight = (time.Hour >= 21 || time.Hour < 6);
            if (isNight && a.Species != AnimalSpecies.Paca && a.State != AnimalState.Fugindo)
            {
                if (!a.IsAtTileCenter() && a.ActiveWaypoint.X != int.MinValue)
                {
                    StepAlongGridPath(a, dt, a.MoveSpeed, world, resources, true);
                    return;
                }
                SnapToTileCenter(a);
                a.State = AnimalState.Dormindo;
                return;
            }
            if (a.State == AnimalState.Dormindo && !isNight)
            {
                SnapToTileCenter(a);
                a.State = AnimalState.Parado;
                a.StateTimer = 1.0f;
            }

            // 4. Active Grid Movement States (Caminhando, Fugindo, Nadando)
            if (a.State == AnimalState.Caminhando || a.State == AnimalState.Fugindo || a.State == AnimalState.Nadando)
            {
                float spd = a.MoveSpeed;
                if (a.State == AnimalState.Fugindo)
                    spd *= (a.FleeSpeedMultiplier > 1f ? a.FleeSpeedMultiplier : 1.95f);
                else if (a.State == AnimalState.Nadando)
                    spd *= 0.90f;

                if (a.Species == AnimalSpecies.Galinha && a.State == AnimalState.Fugindo)
                    a.WingFlapPhase += dt * 28f;

                // Ensure we have a valid grid waypoint (e.g., after loading a mid-walk save)
                if (a.ActiveWaypoint.X == int.MinValue && a.GridPath.Count == 0)
                {
                    int gx = (int)Math.Round(a.TargetX);
                    int gy = (int)Math.Round(a.TargetY);
                    if (!SetGridDestination(a, gx, gy, world, resources))
                    {
                        SnapToTileCenter(a);
                        a.State = AnimalState.Parado;
                        a.StateTimer = 1.2f;
                        return;
                    }
                }

                a.StateTimer -= dt;
                bool finishNow = (a.StateTimer <= 0f);
                bool stillMoving = StepAlongGridPath(a, dt, spd, world, resources, finishNow);

                // Rabbits & Pacas can duck into cover ONLY once centered on a tile!
                if (!stillMoving || a.IsAtTileCenter())
                {
                    if (a.State == AnimalState.Fugindo && (a.Species == AnimalSpecies.Coelho || a.Species == AnimalSpecies.Paca)
                        && distToPlayer > 2.4f && IsNearVegetationCover(a, resources))
                    {
                        SnapToTileCenter(a);
                        a.State = AnimalState.Escondido;
                        a.StateTimer = 2.4f;
                        return;
                    }
                }

                if (!stillMoving)
                {
                    SnapToTileCenter(a);
                    if (a.State == AnimalState.Fugindo && sameBiome && distToPlayer <= a.DetectionRadius + 0.5f)
                    {
                        StartSpeciesFleeFromPlayer(a, playerX, playerY, world, resources);
                    }
                    else
                    {
                        bool inWaterNow = world != null && world.IsWaterTile(a.Biome, (int)Math.Round(a.X), (int)Math.Round(a.Y));
                        a.State = inWaterNow ? AnimalState.Nadando : (_rng.NextDouble() < 0.45 ? AnimalState.Alimentando : AnimalState.Parado);
                        a.StateTimer = 1.6f + (float)_rng.NextDouble() * 2.4f;
                        if (inWaterNow)
                            PickNextAquaticTile(a, world, resources);
                    }
                }
                return;
            }

            // 5. Stationary States (Parado, Alimentando, Descansando, Escondido) — guaranteed exact tile center!
            if (!a.IsAtTileCenter())
                SnapToTileCenter(a);

            if (a.State == AnimalState.Alimentando)
                a.AnimPhase += dt * 7f;

            a.StateTimer -= dt;
            if (a.StateTimer <= 0f)
                PickNextNaturalBehavior(a, world, resources);
        }

        private static void StartSpeciesFleeFromPlayer(AnimalData a, float playerX, float playerY, WorldManager world, ResourceSystem resources)
        {
            a.State = AnimalState.Fugindo;
            a.StateTimer = 3.2f;

            int sx = (int)Math.Round(a.X);
            int sy = (int)Math.Round(a.Y);
            float fdx = sx - playerX;
            float fdy = sy - playerY;
            float len = (float)Math.Sqrt(fdx * fdx + fdy * fdy);
            if (len < 0.01f) { fdx = 1f; fdy = 0f; len = 1f; }
            fdx /= len; fdy /= len;

            // Ducks prioritize fleeing to a nearby water tile center!
            if (a.Species == AnimalSpecies.Pato && a.CanSwim && world != null)
            {
                for (int r = 2; r <= 5; r++)
                {
                    for (int dy = -r; dy <= r; dy++)
                    {
                        for (int dx = -r; dx <= r; dx++)
                        {
                            int tx = sx + dx, ty = sy + dy;
                            if (world.IsWaterTile(a.Biome, tx, ty) && SetGridDestination(a, tx, ty, world, resources))
                                return;
                        }
                    }
                }
            }

            // Score candidate valid tile centers away from player and route via A*!
            int bestX = sx, bestY = sy;
            float bestScore = -9999f;
            for (int dy = -5; dy <= 5; dy++)
            {
                for (int dx = -5; dx <= 5; dx++)
                {
                    if (Math.Abs(dx) + Math.Abs(dy) < 2) continue;
                    int tx = sx + dx, ty = sy + dy;
                    if (!IsValidAnimalTile(a, tx, ty, world, resources)) continue;
                    float pDistSq = (tx - playerX) * (tx - playerX) + (ty - playerY) * (ty - playerY);
                    if (pDistSq > bestScore)
                    {
                        bestScore = pDistSq;
                        bestX = tx;
                        bestY = ty;
                    }
                }
            }

            if ((bestX != sx || bestY != sy) && SetGridDestination(a, bestX, bestY, world, resources))
                return;

            SnapToTileCenter(a);
            a.State = AnimalState.Parado;
            a.StateTimer = 1.0f;
        }

        private static void PickNextAquaticTile(AnimalData a, WorldManager world, ResourceSystem resources)
        {
            int sx = (int)Math.Round(a.X);
            int sy = (int)Math.Round(a.Y);
            for (int attempt = 0; attempt < 8; attempt++)
            {
                int gx = sx + _rng.Next(-3, 4);
                int gy = sy + _rng.Next(-3, 4);
                if (gx == sx && gy == sy) continue;
                if (world != null && world.IsWaterTile(a.Biome, gx, gy) && SetGridDestination(a, gx, gy, world, resources))
                {
                    a.State = AnimalState.Nadando;
                    a.StateTimer = 4.0f;
                    return;
                }
            }
        }

        private static void UpdateSwimmingAndWaterSplash(AnimalData a, WorldManager world)
        {
            bool inWater = world.IsWaterTile(a.Biome, (int)Math.Round(a.X), (int)Math.Round(a.Y));
            if (inWater != a.WasInWaterLastFrame)
            {
                a.WasInWaterLastFrame = inWater;
                a.WaterSplashTimer = 0.50f;
                if (inWater) a.HasWaterAccessToday = true;
            }
            if (inWater && a.CanSwim)
            {
                a.HasWaterAccessToday = true;
                if (a.State != AnimalState.Fugindo)
                    a.State = AnimalState.Nadando;
            }
            else if (!inWater && a.State == AnimalState.Nadando)
            {
                a.State = AnimalState.Caminhando;
            }
        }

        private static bool IsNearVegetationCover(AnimalData a, ResourceSystem resources)
        {
            if (resources == null) return false;
            int tx = (int)Math.Round(a.X);
            int ty = (int)Math.Round(a.Y);
            for (int dy = -1; dy <= 1; dy++)
                for (int dx = -1; dx <= 1; dx++)
                {
                    ResourceNode rn = resources.GetNodeAt(a.Biome, tx + dx, ty + dy);
                    if (rn != null && (rn.NodeType == ResourceNodeType.Bush || rn.NodeType == ResourceNodeType.Tree))
                        return true;
                }
            return false;
        }

        private static void PickNextNaturalBehavior(AnimalData a, WorldManager world, ResourceSystem resources)
        {
            SnapToTileCenter(a);
            double roll = _rng.NextDouble();
            if (roll < 0.24)
            {
                a.State = AnimalState.Alimentando;
                a.StateTimer = 1.6f + (float)_rng.NextDouble() * 2.2f;
                return;
            }
            if (roll < 0.42)
            {
                a.State = AnimalState.Descansando;
                a.StateTimer = 1.8f + (float)_rng.NextDouble() * 2.5f;
                return;
            }

            int hx = (int)Math.Round(a.HomeX);
            int hy = (int)Math.Round(a.HomeY);
            int rad = (a.Species == AnimalSpecies.Coelho || a.Species == AnimalSpecies.Paca) ? 5 : 4;
            for (int attempt = 0; attempt < 10; attempt++)
            {
                int gx = hx + _rng.Next(-rad, rad + 1);
                int gy = hy + _rng.Next(-rad, rad + 1);
                if (gx == (int)Math.Round(a.X) && gy == (int)Math.Round(a.Y)) continue;
                if (SetGridDestination(a, gx, gy, world, resources))
                {
                    bool waterGoal = world != null && world.IsWaterTile(a.Biome, gx, gy);
                    a.State = (waterGoal && a.CanSwim) ? AnimalState.Nadando : AnimalState.Caminhando;
                    a.StateTimer = 6.0f;
                    return;
                }
            }

            a.State = AnimalState.Parado;
            a.StateTimer = 1.5f;
        }
    }
}
