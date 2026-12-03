using System;
using System.Collections.Generic;
using Terraria;
using Terraria.GameContent.Generation;
using Terraria.ID;
using Terraria.IO;
using Terraria.ModLoader;
using Terraria.WorldBuilding;
using TheSludgeMod.Content.Tiles.MushroomBiome;

namespace TheSludgeMod.Common.Systems;

public class MushroomTrees : ModSystem
{
    private readonly List<List<int>> disallowedStalkIndices = new List<List<int>>
    {
        new List<int> { 0, 3, 4, 13, 14, 16, 17, 18, 19, 20 },
        new List<int> { 1, 5, 7, 13, 14, 15, 17, 18, 20, 21, 23, 24 },
        new List<int> { 2, 1, 5, 6, 7, 8, 9, 12, 13, 15, 16, 18, 20, 21, 22, 23, 24, 11 },
        new List<int> { 3, 2, 4, 14, 16, 17, 18, 21, 22 },
        new List<int> { 4, 6, 8, 9, 10, 11, 13, 14, 17, 18, 20, 21 },
        new List<int> { 5, 3, 4, 13, 14, 15, 16, 17, 18, 21, 22 },
        new List<int> { 6, 4, 12, 13, 16, 17, 18, 21, 22 },
        new List<int> { 7, 5, 12, 13, 15, 16, 17, 18, 21, 22, 23, 24 },
        new List<int> { 8, 2, 3, 4, 6, 7, 12, 14, 15, 16, 17, 19, 22 },
        new List<int> { 9, 5, 7, 13, 14, 15, 18, 20, 21, 22, 23, 24 },
        new List<int> { 10, 14, 16, 17, 18, 21, 22 },
        new List<int> { 11, 1, 2, 4, 6, 7, 12, 15, 16, 17, 19, 21, 22, 18 },
        new List<int> { 12, 1, 2, 5, 6, 7, 8, 9, 13, 15, 16, 17, 18, 19, 21, 22, 23, 24 },
        new List<int> { 13, 3, 4, 14, 16, 17, 18, 22 },
        new List<int> { 14, 4, 13, 17, 18, 20, 21 },
        new List<int> { 15, 4, 13, 14, 17, 18, 20, 21 },
        new List<int> { 16, 4, 13, 14, 17, 18, 20, 21 },
        new List<int> { 17, 1, 2, 3, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 18, 20, 21, 22, 23, 24 },
        new List<int> { 18, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 14, 15, 16, 17, 19, 21, 22, 23, 24, 20 },
        new List<int> { 19, 5, 13, 15, 16, 18, 21, 22, 23, 24 },
        new List<int> { 20, 1, 2, 3, 4, 6, 7, 12, 14, 15, 16, 17, 19, 22 },
        new List<int> { 21, 3, 4, 14, 16, 17, 18, 19, 22 },
        new List<int> { 22, 4, 13, 14, 17, 18, 20, 21 },
        new List<int> { 23, 1, 2, 4, 6, 7, 12, 15, 16, 17, 19, 21, 22 },
        new List<int> { 24, 1, 2, 6, 7, 12, 15, 16, 17, 19, 21, 22 },
    };

    private readonly List<List<int>> disallowedTipIndices = new List<List<int>>
    {
        new List<int> { 0, 1, 2, 4, 7, 9, 12, 14, 15, 16, 17, 19, 22 },
        new List<int> { 17, 18, 24 },
        new List<int> { 17, 18 },
        new List<int> { 14, 17, 18 },
        new List<int> { 2, 8, 9, 11, 12, 17, 18, 20, 23, 24 },
    };

    public override void ModifyWorldGenTasks(List<GenPass> tasks)
    {
        int idx = tasks.FindIndex(pass => pass.Name == "Moss Grass");
        if (idx != -1)
            tasks.Insert(idx + 1, new PassLegacy("Adding Mushroom Trees", GenerateMushroomTrees));
    }

    private void GenerateMushroomTrees(GenerationProgress progress, GameConfiguration config)
    {
        var (minX, maxX) = MushroomBiomeGeneration.GetBiomeBounds();

        int mushroomGrassType = ModContent.TileType<MushroomGrass>();
        int plantType = ModContent.TileType<RedMushroomPlants>();

        int treesPlaced = 0;
        int maxTrees = WorldGen.genRand.Next(18, 28);
        int topY = (int)(Main.worldSurface * 0.35);

        bool TryPlaceTreeAt(int x, int minDistance)
        {
            if (x < minX || x >= maxX) return false;

            for (int y = topY; y < Main.maxTilesY; y++)
            {
                Tile tile = Main.tile[x, y];
                if (tile.HasTile)
                {
                    if (tile.TileType == mushroomGrassType &&
                        !HasAnyLiquid(x, y - 1) &&
                        IsBaseAreaDry(x, y - 1))
                    {
                        if (GrowMyShroom(x, y - 1, minDistance))
                        {
                            tile.Slope = SlopeType.Solid;
                            tile.IsHalfBlock = false;
                            return true;
                        }
                    }
                    break;
                }
            }
            return false;
        }

        for (int i = 0; i < 4000 && treesPlaced < maxTrees; i++)
        {
            int ranX = WorldGen.genRand.Next(minX, maxX);
            if (TryPlaceTreeAt(ranX, 3))
            {
                treesPlaced++;

                // 50% chance to form a small natural cluster of 1-2 companion trees nearby
                if (WorldGen.genRand.NextBool(2))
                {
                    int companions = WorldGen.genRand.Next(1, 3);
                    for (int c = 0; c < companions && treesPlaced < maxTrees; c++)
                    {
                        int offset = WorldGen.genRand.Next(4, 13) * (WorldGen.genRand.NextBool() ? 1 : -1);
                        if (TryPlaceTreeAt(ranX + offset, 3))
                            treesPlaced++;
                    }
                }
            }
        }

        for (int i = 0; i < 450; i++)
        {
            int ranX = WorldGen.genRand.Next(minX, maxX);
            for (int y = topY; y < Main.maxTilesY; y++)
            {
                Tile tile = Main.tile[ranX, y];
                if (tile.HasTile)
                {
                    if (tile.TileType == mushroomGrassType &&
                        !HasAnyLiquid(ranX, y - 1) &&
                        !Main.tile[ranX, y - 1].HasTile &&
                        tile.Slope == SlopeType.Solid && !tile.IsHalfBlock)
                    {
                        Tile up = Main.tile[ranX, y - 1];
                        up.TileType = (ushort)plantType;
                        up.HasTile = true;
                        up.TileFrameY = 0;

                        up.TileFrameX = (short)(WorldGen.genRand.Next(5) * 18);
                        WorldGen.SquareTileFrame(ranX, y - 1, true);
                        if (Main.dedServ)
                        {
                            NetMessage.SendTileSquare(-1, ranX, y - 1, 3, TileChangeType.None);
                        }
                    }
                    break;
                }
            }
        }
    }

    private static bool HasAnyLiquid(int x, int y)
    {
        if (!WorldGen.InWorld(x, y))
            return true;

        return Main.tile[x, y].LiquidAmount > 0;
    }

    private static bool IsBaseAreaDry(int baseX, int baseY)
    {
        for (int dx = -2; dx <= 2; dx++)
        {
            for (int dy = -2; dy <= 0; dy++)
            {
                if (HasAnyLiquid(baseX + dx, baseY + dy))
                    return false;
            }
        }
        return true;
    }

    private static bool IsTreeColumnAndTipDry(int baseX, int baseY, int height, int tipWidthTiles = 6)
    {
        for (int i = 0; i <= height; i++)
        {
            if (HasAnyLiquid(baseX, baseY - i))
                return false;
        }

        int halfTip = tipWidthTiles / 2;
        int topY = baseY - height;
        for (int dx = -halfTip; dx <= halfTip; dx++)
        {
            if (HasAnyLiquid(baseX + dx, topY))
                return false;
        }

        return true;
    }

    private int GetStalkStyle(int previous)
    {
        if (previous == -1)
            return 0;

        List<int> candidates = new List<int>();
        for (int i = 1; i < 25; i++)
        {
            if (!disallowedStalkIndices[previous].Contains(i))
                candidates.Add(i);
        }

        if (candidates.Count == 0)
            return 0;

        return candidates[WorldGen.genRand.Next(candidates.Count)];
    }

    private int GetTreeTopStyle(int previous)
    {
        List<int> validTips = new List<int>();
        for (int i = 0; i < disallowedTipIndices.Count; i++)
        {
            if (!disallowedTipIndices[i].Contains(previous))
                validTips.Add(i);
        }

        if (validTips.Count == 0)
            return -1;

        return validTips[WorldGen.genRand.Next(validTips.Count)];
    }

    public bool GrowMyShroom(int x, int y, int minHorizontalDistance = 3)
    {
        int stalkType = ModContent.TileType<MushroomStalk>();
        int tipType = ModContent.TileType<MushroomTip>();

        for (int dx = -minHorizontalDistance; dx <= minHorizontalDistance; dx++)
        {
            for (int dy = -12; dy <= 12; dy++)
            {
                int checkX = x + dx;
                int checkY = y + dy;
                if (!WorldGen.InWorld(checkX, checkY)) continue;

                Tile checkTile = Main.tile[checkX, checkY];
                if (checkTile.HasTile && checkTile.TileType == stalkType)
                    return false;
            }
        }

        int treeHeight = WorldGen.genRand.Next(4, 12);

        if (!IsTreeColumnAndTipDry(x, y, treeHeight))
            return false;

        int previous = -1;
        for (int i = 0; i < treeHeight; i++)
        {
            int chosenIndex = GetStalkStyle(previous);

            Tile stalk = Main.tile[x, y - i];
            stalk.HasTile = true;
            stalk.TileType = (ushort)stalkType;
            stalk.TileFrameX = (short)(chosenIndex * 18);
            stalk.TileFrameY = 0;

            previous = chosenIndex;
        }

        // tip
        if (previous == 17)
        {
            return true;
        }

        int chosenTip = GetTreeTopStyle(previous);
        if (chosenTip == -1)
            return true;

        Tile ta = Main.tile[x, y - treeHeight];
        ta.HasTile = true;
        ta.TileType = (ushort)tipType;
        ta.TileFrameX = (short)(chosenTip * 108);
        ta.TileFrameY = 0;

        return true;
    }
}