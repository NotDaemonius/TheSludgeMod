using Microsoft.Xna.Framework;
using System.Collections.Generic;
using Terraria;
using Terraria.GameContent.Generation;
using Terraria.ID;
using Terraria.IO;
using Terraria.ModLoader;
using Terraria.WorldBuilding;
using TheSludgeMod.Content.Tiles.MushroomBiome;

namespace TheSludgeMod.Common.WorldGeneration;

public class MushroomBiomeGen : ModSystem
{
    private static readonly List<List<int>> bigMushroomStalkInfo = new List<List<int>>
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

    private static readonly List<List<int>> bigMushroomTipInfo = new List<List<int>>
    {
        new List<int> { 0, 1, 2, 4, 7, 9, 12, 14, 15, 16, 17, 19, 22 },
        new List<int> { 17, 18, 24 },
        new List<int> { 17, 18 },
        new List<int> { 14, 17, 18 },
        new List<int> { 2, 8, 9, 11, 12, 17, 18, 20, 23, 24 },
    };

    private static readonly List<ushort> TreePlacementSkipTiles = new List<ushort>()
    {
        TileID.Dirt,
        TileID.Cloud,
        TileID.RainCloud,
        TileID.Sunplate,
    };
    private static readonly List<ushort> ConvertibleWalls = new List<ushort>
    {
        WallID.JungleUnsafe,
        WallID.JungleUnsafe1,
        WallID.JungleUnsafe2,
        WallID.JungleUnsafe3,
        WallID.JungleUnsafe4,
        WallID.GrassUnsafe,
        WallID.FlowerUnsafe,
        WallID.Dirt,
        WallID.DirtUnsafe,
        WallID.DirtUnsafe1,
        WallID.DirtUnsafe2,
        WallID.DirtUnsafe3,
        WallID.DirtUnsafe4,
        WallID.CaveUnsafe,
        WallID.Cave2Unsafe,
        WallID.Cave3Unsafe,
        WallID.Cave4Unsafe,
        WallID.Cave5Unsafe,
        WallID.Cave6Unsafe,
        WallID.Cave7Unsafe,
        WallID.Cave8Unsafe,
        WallID.CaveWall,
        WallID.CaveWall2
    };

    private int minX;
    private int maxX;
    private double worldScale;

    private void AddToGenTasks(List<GenPass> tasks, string passName, PassLegacy pass)
    {
        int idx = tasks.FindIndex(pass => pass.Name == passName);
        if (idx != -1)
            tasks.Insert(idx + 1, pass);
    }

    public override void ModifyWorldGenTasks(List<GenPass> tasks)
    {
        AddToGenTasks(tasks, "Jungle",                    new PassLegacy("Generating Mushroom Biome",       CreateMushroomBiomeBase));
        AddToGenTasks(tasks, "Generating Mushroom Biome", new PassLegacy("Adding Mushroom Biome Grass One", FirstMushroomGrassPass));
        AddToGenTasks(tasks, "Wall Variety",              new PassLegacy("Mushroom Biome Wall Fixer",       MushroomBiomeWallFixer));
        AddToGenTasks(tasks, "Spreading Grass",           new PassLegacy("Adding Mushroom Biome Grass Two", SecondMushroomGrassPass));
        AddToGenTasks(tasks, "Moss Grass",                new PassLegacy("Adding Mushroom Biome Features",  GenerateMushroomBiomeFeatures));
    }   

    private void CreateMushroomBiomeBase(GenerationProgress progress, GameConfiguration config)
    {
        worldScale = Main.maxTilesX / 4200.0;
        
        int beachEdgeX = (GenVars.dungeonGenVars?[0].dungeonSide ?? 1) == -1 ? GenVars.leftBeachEnd : GenVars.rightBeachStart;
        int startPos = ((GenVars.dungeonGenVars?[0].dungeonLocation ?? (Main.maxTilesX / 2)) + beachEdgeX) / 2;

        minX = (GenVars.dungeonGenVars?[0].dungeonSide ?? 1) == 1 ? (GenVars.dungeonGenVars?[0].dungeonLocation ?? (Main.maxTilesX / 2)) - 450 : 10;
        maxX = (GenVars.dungeonGenVars?[0].dungeonSide ?? 1) == 1 ? Main.maxTilesX - 10 : (GenVars.dungeonGenVars?[0].dungeonLocation ?? (Main.maxTilesX / 2)) + 450;

        int topY = (int)(Main.worldSurface * 0.7);
        Point surfacePos = Point.Zero;

        int atts = 0;
        int y = topY;
        while (atts < 10000) // so shit dont crash
        {
            Tile tile = Main.tile[startPos, y];
            if (tile.HasTile)
            {
                if (Main.tile[startPos, y - 1].HasTile)
                {
                    y -= 10;
                    continue;
                }
                surfacePos = new Point(startPos, y);
                break;
            }
            y++;
        }

        int strength = (int)(250 * worldScale);
        int steps = (int)(250 * worldScale);

        GenVars.mudWall = true;
        WorldGen.TileRunner(surfacePos.X, surfacePos.Y, strength, steps, TileID.Mud, false, 3);
        GenVars.mudWall = false;
    }

    private void FirstMushroomGrassPass(GenerationProgress progress, GameConfiguration config)
    {
        MushroomGrassShit(TileID.Mud);
    }

    private void SecondMushroomGrassPass(GenerationProgress progress, GameConfiguration config)
    {
        MushroomGrassShit(TileID.JungleGrass);
    }

    private void MushroomBiomeWallFixer(GenerationProgress progress, GameConfiguration config)
    {
        for (int x = minX; x < maxX; x++)
        {
            for (int y = 10; y < Main.maxTilesY - 10; y++)
            {
                Tile tile = Main.tile[x, y];
                if (ConvertibleWalls.Contains(tile.WallType) && IsNearMud(x, y, 16))
                {
                    tile.WallType = WallID.MudUnsafe;
                }
            }
        }
    }

    private void GenerateMushroomBiomeFeatures(GenerationProgress progress, GameConfiguration config)
    {
        int trees_placed = 0;
        int topY = (int)(Main.worldSurface * 0.35);

        bool InDryArea(int x, int y)
        {
            return Main.tile[x, y - 1].LiquidAmount <= 0;
        }

        bool InClearArea(int x, int y)
        {
            return Main.tile[x - 1, y - 1].HasTile == false && Main.tile[x + 1, y - 1].HasTile == false && Main.tile[x - 1, y].HasTile && Main.tile[x + 1, y].HasTile;
        }

        // these things are so neat why did nobody tell me about them
        bool TryPlaceTreeAt(int x)
        {
            for (int y = topY; y < Main.maxTilesY; y++)
            {
                Tile tile = Main.tile[x, y];
                if (!tile.HasTile) continue;

                if (TreePlacementSkipTiles.Contains(tile.TileType)) continue; // so floating islands dont block tree placement

                if (tile.TileType == ModContent.TileType<MushroomGrass>() && InDryArea(x, y) && InClearArea(x,y))
                {
                    tile.Slope = SlopeType.Solid;
                    tile.IsHalfBlock = false;
                    GrowMushroomTree(x, y - 1);

                    return true;
                }
                return false;
            }
            return false;
        }

        bool TryPlaceMushroomAt(int x)
        {
            for (int y = topY; y < Main.maxTilesY; y++)
            {
                Tile tile = Main.tile[x, y];
                if (!tile.HasTile) continue;

                if (TreePlacementSkipTiles.Contains(tile.TileType)) continue; // so floating islands dont block tree placement

                if (tile.TileType == ModContent.TileType<MushroomGrass>() && InDryArea(x, y) && !Main.tile[x, y - 1].HasTile && tile.Slope == SlopeType.Solid && !tile.IsHalfBlock)
                {
                    Tile up = Main.tile[x, y - 1];
                    up.TileType = (ushort)ModContent.TileType<RedMushroomPlants>();
                    up.HasTile = true;
                    up.TileFrameY = 0;

                    up.TileFrameX = (short)(WorldGen.genRand.Next(5) * 18);
                    WorldGen.SquareTileFrame(x, y - 1, true);
                    if (Main.dedServ)
                    {
                        NetMessage.SendTileSquare(-1, x, y - 1, 3, TileChangeType.None);
                    }

                    return true;
                }
                return false;
            }
            return false;
        }

        for (int i = 0; i < 100; i++)
        {
            if (trees_placed >= 10 * worldScale) break;

            if (TryPlaceTreeAt(WorldGen.genRand.Next(minX, maxX)))
            {
                trees_placed++;
            }
        }

        for (int i = 0; i < 450; i++)
        {
            TryPlaceMushroomAt(WorldGen.genRand.Next(minX, maxX));
        }
    }

    private void MushroomGrassShit(ushort tileIDToCheeck)
    {
        int mushroomGrassType = ModContent.TileType<MushroomGrass>();

        for (int i = minX; i < maxX; i++)
        {
            for (int j = 10; j < Main.maxTilesY - 10; j++)
            {
                Tile tile = Main.tile[i, j];
                if (tile.HasTile && tile.TileType == tileIDToCheeck)
                {
                    if (tileIDToCheeck == TileID.Mud)
                    {
                        WorldGen.grassSpread = 0;
                        WorldGen.SpreadGrass(i, j, TileID.Mud, mushroomGrassType);
                    } else
                    {
                        tile.TileType = (ushort)ModContent.TileType<MushroomGrass>();
                    }
                }
            }
        }
    }

    private bool IsNearMud(int x, int y, int radius)
    {
        for (int dy = -radius; dy <= radius; dy += 4)
        {
            for (int dx = -radius; dx <= radius; dx += 4)
            {
                if (!WorldGen.InWorld(x + dx, y + dy, 10))
                    continue;

                Tile tile = Main.tile[x + dx, y + dy];
                if (tile.HasTile && (tile.TileType == TileID.Mud || tile.TileType == TileID.MushroomGrass))
                    return true;
            }
        }

        return false;
    }

    private int GetStalkStyle(int previous)
    {
        if (previous == -1)
            return 0;

        List<int> candidates = new List<int>();
        for (int i = 1; i < 25; i++)
        {
            if (!bigMushroomStalkInfo[previous].Contains(i))
                candidates.Add(i);
        }

        if (candidates.Count == 0)
            return 0;

        return candidates[WorldGen.genRand.Next(candidates.Count)];
    }

    private int GetTreeTopStyle(int previous)
    {
        List<int> validTips = new List<int>();
        for (int i = 0; i < bigMushroomTipInfo.Count; i++)
        {
            if (!bigMushroomTipInfo[i].Contains(previous))
                validTips.Add(i);
        }

        if (validTips.Count == 0)
            return -1;

        return validTips[WorldGen.genRand.Next(validTips.Count)];
    }

    public bool GrowMushroomTree(int x, int y)
    {
        int stalkType = ModContent.TileType<MushroomStalk>();
        int tipType = ModContent.TileType<MushroomTip>();

        int treeHeight = WorldGen.genRand.Next(4, 12);

        int previous = -1;
        for (int i = 0; i < treeHeight; i++)
        {
            int chosenStalk = GetStalkStyle(previous);

            Tile stalk = Main.tile[x, y - i];
            stalk.HasTile = true;
            stalk.TileType = (ushort)stalkType;
            stalk.TileFrameX = (short)(chosenStalk * 18);
            stalk.TileFrameY = 0;

            previous = chosenStalk;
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

