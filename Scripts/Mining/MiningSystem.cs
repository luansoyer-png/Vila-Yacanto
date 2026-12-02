using System;
using System.Collections.Generic;
using VilaYacanto.Resources;

namespace VilaYacanto.Mining
{
    public class MiningSystem
    {
        public int CurrentFloor { get; set; }
        public int DeepestFloorReached { get; set; }
        public bool LadderRevealed { get; set; }
        public int LadderX { get; set; }
        public int LadderY { get; set; }
        public List<ResourceNode> FloorNodes { get; set; }

        public MiningSystem()
        {
            CurrentFloor = 1;
            DeepestFloorReached = 1;
            FloorNodes = new List<ResourceNode>();
            GenerateFloor(1);
        }

        public void GenerateFloor(int floorNumber)
        {
            CurrentFloor = Math.Max(1, floorNumber);
            if (CurrentFloor > DeepestFloorReached)
                DeepestFloorReached = CurrentFloor;

            FloorNodes.Clear();
            LadderRevealed = true;
            LadderX = 10;
            LadderY = 11;

            Random rng = new Random(CurrentFloor * 7919 + DateTime.Now.Millisecond);
            int nodeCount = 18 + Math.Min(16, CurrentFloor * 2);

            for (int i = 0; i < nodeCount; i++)
            {
                int rx = rng.Next(2, 18);
                int ry = rng.Next(3, 12);
                if ((rx == 10 && ry <= 3) || (rx == LadderX && ry == LadderY))
                    continue;
                if (GetMineNodeAt(rx, ry) != null)
                    continue;

                ResourceNodeType type = ResourceNodeType.Rock;
                string drop = "pedra";
                int hp = 2;
                int qty = 2;

                double roll = rng.NextDouble();
                if (CurrentFloor >= 6 && roll < 0.18)
                {
                    type = ResourceNodeType.GoldRock;
                    drop = "minerio_ouro";
                    hp = 5;
                    qty = 2;
                }
                else if (CurrentFloor >= 3 && roll < 0.38)
                {
                    type = ResourceNodeType.IronRock;
                    drop = "minerio_ferro";
                    hp = 4;
                    qty = 2;
                }
                else if (roll < 0.65)
                {
                    type = ResourceNodeType.CopperRock;
                    drop = "minerio_cobre";
                    hp = 3;
                    qty = 2;
                }

                FloorNodes.Add(new ResourceNode
                {
                    Biome = "Mina",
                    X = rx,
                    Y = ry,
                    NodeType = type,
                    HP = hp,
                    MaxHP = hp,
                    DropItemId = drop,
                    DropCount = qty
                });
            }
        }

        public ResourceNode GetMineNodeAt(int x, int y)
        {
            for (int i = 0; i < FloorNodes.Count; i++)
            {
                if (FloorNodes[i].X == x && FloorNodes[i].Y == y)
                    return FloorNodes[i];
            }
            return null;
        }

        public bool HitMineNode(ResourceNode node, int power, out string droppedItem, out int droppedQty)
        {
            droppedItem = null;
            droppedQty = 0;
            if (node == null) return false;

            node.HP -= Math.Max(1, power);
            if (node.HP <= 0)
            {
                droppedItem = node.DropItemId;
                droppedQty = node.DropCount;
                FloorNodes.Remove(node);
                LadderRevealed = true;
                return true;
            }
            return false;
        }
    }
}
