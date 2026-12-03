using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.Generation;
using Terraria.ID;
using Terraria.IO;
using Terraria.ModLoader;
using Terraria.WorldBuilding;

namespace TheSludgeMod.Common.Systems;

public class MushroomBiomeGeneration : ModSystem
{
    public const int DungeonOverlapBuffer = 450;

    private int _biomeMinX;
    private int _biomeMaxX;
    private int _biomeMinY;
    private int _biomeMaxY;
    private bool _hasBiomeBounds;

    public override void PreWorldGen()
    {
        _hasBiomeBounds = false;
    }

    public static (int dungeonSide, int dungeonLocation) GetDungeonInfo()
    {
        var dungeonVars = GenVars.dungeonGenVars is { Count: > 0 } ? GenVars.dungeonGenVars[0] : null;
        int dungeonSide = dungeonVars?.dungeonSide ?? 1;
        int dungeonLocation = dungeonVars?.dungeonLocation ?? (Main.maxTilesX / 2);
        return (dungeonSide, dungeonLocation);
    }

    public static (int minX, int maxX) GetBiomeBounds(int buffer = DungeonOverlapBuffer)
    {
        var (dungeonSide, dungeonLocation) = GetDungeonInfo();

        int minX = dungeonSide == 1 ? dungeonLocation - buffer : 10;
        int maxX = dungeonSide == 1 ? Main.maxTilesX - 10 : dungeonLocation + buffer;

        minX = Math.Clamp(minX, 10, Main.maxTilesX - 11);
        maxX = Math.Clamp(maxX, minX + 1, Main.maxTilesX - 10);
        return (minX, maxX);
    }

    public override void ModifyWorldGenTasks(List<GenPass> tasks)
    {
        int idx = tasks.FindIndex(pass => pass.Name == "Jungle");
        if (idx != -1)
            tasks.Insert(idx + 1, new PassLegacy("Generating Mushroom Biome", GenerateMushroomBiome));

        int wallVarietyIdx = tasks.FindIndex(pass => pass.Name == "Wall Variety");
        if (wallVarietyIdx != -1)
            tasks.Insert(wallVarietyIdx + 1, new PassLegacy("Mushroom Biome Walls", ReplaceBiomeWallsWithMud));
    }

    private void GenerateMushroomBiome(GenerationProgress progress, GameConfiguration config)
    {
        progress.Message = "Generating Mushroom Biome";

        double worldScale = Main.maxTilesX / 4200.0;
        var (dungeonSide, dungeonLocation) = GetDungeonInfo();

        int beachEdgeX = dungeonSide == -1 ? GenVars.leftBeachEnd : GenVars.rightBeachStart;
        int centerX = Math.Clamp((dungeonLocation + beachEdgeX) / 2, 100, Main.maxTilesX - 100);

        int topY = (int)(Main.worldSurface * 0.35);
        Point surfacePos = new Point(centerX, topY);
        for (int y = topY; y < Main.maxTilesY - 100; y++)
        {
            Tile tile = Main.tile[centerX, y];
            if (tile.HasTile)
            {
                surfacePos = new Point(centerX, y);
                break;
            }
        }

        int clusterCount = Math.Max(10, (int)(13 * worldScale));
        int horizontalSpread = (int)(90 * worldScale);
        int verticalSpread = (int)(200 * worldScale);

        bool previousMudWall = GenVars.mudWall;
        try
        {
            GenVars.mudWall = true;

            // Core anchor runner so the biome stays unified
            int coreX = Math.Clamp(surfacePos.X, 60, Main.maxTilesX - 60);
            int coreY = Math.Clamp(surfacePos.Y + verticalSpread / 2, 60, Main.maxTilesY - 200);
            WorldGen.TileRunner(
                coreX,
                coreY,
                (int)(150 * worldScale),
                (int)(130 * worldScale),
                TileID.Mud,
                addTile: false,
                speedX: 0.0,
                speedY: 0.45
            );

            for (int i = 0; i < clusterCount; i++)
            {
                progress.Set((double)i / clusterCount * 0.65);

                // Averaging two random values creates a bell-curve distribution so outer runners
                // naturally taper off instead of hitting a hard rectangular spawn box.
                double bellX = (WorldGen.genRand.NextDouble() + WorldGen.genRand.NextDouble()) - 1.0;
                double bellY = (WorldGen.genRand.NextDouble() + WorldGen.genRand.NextDouble()) * 0.5;

                int offsetX = (int)(bellX * horizontalSpread * 1.25);
                int offsetY = (int)(bellY * verticalSpread);

                int rx = Math.Clamp(surfacePos.X + offsetX, 60, Main.maxTilesX - 60);
                int ry = Math.Clamp(surfacePos.Y + offsetY, 60, Main.maxTilesY - 200);

                double speedX = WorldGen.genRand.NextDouble() * 1.8 - 0.9; // [-0.9, 0.9]
                double speedY = WorldGen.genRand.NextDouble() * 1.1 - 0.15; // [-0.15, 0.95]
                int strength = WorldGen.genRand.Next((int)(85 * worldScale), (int)(150 * worldScale));
                int steps = WorldGen.genRand.Next((int)(80 * worldScale), (int)(135 * worldScale));

                WorldGen.TileRunner(
                    rx,
                    ry,
                    strength,
                    steps,
                    TileID.Mud,
                    addTile: false,
                    speedX: speedX,
                    speedY: speedY
                );
            }

            // Smaller satellite runners around the perimeter to break up large smooth arcs
            int fringeCount = Math.Max(14, (int)(18 * worldScale));
            for (int i = 0; i < fringeCount; i++)
            {
                double angle = WorldGen.genRand.NextDouble() * Math.PI * 2.0;
                double distX = horizontalSpread * (0.75 + WorldGen.genRand.NextDouble() * 0.55);
                double distY = verticalSpread * (0.45 + WorldGen.genRand.NextDouble() * 0.45);

                int fx = Math.Clamp(surfacePos.X + (int)(Math.Cos(angle) * distX), 60, Main.maxTilesX - 60);
                int fy = Math.Clamp(surfacePos.Y + verticalSpread / 2 + (int)(Math.Sin(angle) * distY), 60, Main.maxTilesY - 200);

                WorldGen.TileRunner(
                    fx,
                    fy,
                    WorldGen.genRand.Next((int)(28 * worldScale), (int)(55 * worldScale)),
                    WorldGen.genRand.Next((int)(30 * worldScale), (int)(65 * worldScale)),
                    TileID.Mud,
                    addTile: false,
                    speedX: WorldGen.genRand.NextDouble() * 1.6 - 0.8,
                    speedY: WorldGen.genRand.NextDouble() * 1.6 - 0.8
                );
            }
        }
        finally
        {
            GenVars.mudWall = previousMudWall;
        }

        progress.Set(0.75);

        const int pocketRadius = 14;
        int scanPadding = (int)(horizontalSpread * 1.5) + pocketRadius + 50;

        int scanMinX = Math.Clamp(surfacePos.X - scanPadding, 20, Main.maxTilesX - 21);
        int scanMaxX = Math.Clamp(surfacePos.X + scanPadding, scanMinX + 1, Main.maxTilesX - 20);
        int scanMinY = Math.Clamp(surfacePos.Y - 40, 20, Main.maxTilesY - 21);
        int scanMaxY = Math.Clamp(surfacePos.Y + verticalSpread + (int)(180 * worldScale), scanMinY + 1, Main.maxTilesY - 20);

        _biomeMinX = scanMinX;
        _biomeMaxX = scanMaxX;
        _biomeMinY = scanMinY;
        _biomeMaxY = scanMaxY;
        _hasBiomeBounds = true;

        // Protect the biome from Jungle Shrines, Bee Hives, Living Mahogany Trees, Underground Cabins, and Jungle Temple
        GenVars.structures.AddProtectedStructure(
            new Rectangle(scanMinX, scanMinY, scanMaxX - scanMinX, scanMaxY - scanMinY),
            padding: 20
        );

        // 1. Fill interior and surface dirt/grass pockets using 8-directional checks + distance jitter
        //    so concave outer edges aren't squared off into flat vertical/horizontal walls.
        for (int y = scanMinY; y < scanMaxY; y++)
        {
            for (int x = scanMinX; x < scanMaxX; x++)
            {
                Tile tile = Main.tile[x, y];
                if (!tile.HasTile || (tile.TileType != TileID.Dirt && tile.TileType != TileID.Grass))
                    continue;

                // Jitter the check radius per tile so any boundary line breaks up naturally
                int localRadius = pocketRadius - WorldGen.genRand.Next(0, 5);

                if (IsSurroundedByMud8Way(x, y, localRadius, scanMinX, scanMaxX, scanMinY, scanMaxY) ||
                    IsSurfacePocket(x, y, localRadius, scanMinX, scanMaxX, scanMinY, scanMaxY))
                {
                    tile.TileType = TileID.Mud;
                }
            }
        }

        progress.Set(0.9);

        // 2. Dither pass: feather the transition between Mud and Dirt/Stone/Clay along all borders
        DitherBiomeEdges(scanMinX, scanMaxX, scanMinY, scanMaxY);

        // 3. Clean up any remaining isolated 1-3 tile specks of dirt/grass inside the mud
        CleanStrayDirtSpecks(scanMinX, scanMaxX, scanMinY, scanMaxY);

        progress.Set(1.0);
    }

    private void ReplaceBiomeWallsWithMud(GenerationProgress progress, GameConfiguration config)
    {
        if (!_hasBiomeBounds)
            return;

        progress.Message = "Cleaning up Mushroom Biome walls";

        for (int y = _biomeMinY; y < _biomeMaxY; y++)
        {
            for (int x = _biomeMinX; x < _biomeMaxX; x++)
            {
                Tile tile = Main.tile[x, y];
                if (IsConvertibleWall(tile.WallType) && IsNearMud(x, y, 16))
                {
                    tile.WallType = WallID.MudUnsafe;
                }
            }
        }
    }

    private static bool IsConvertibleWall(ushort wallType)
    {
        return wallType == WallID.JungleUnsafe ||
               wallType == WallID.JungleUnsafe1 ||
               wallType == WallID.JungleUnsafe2 ||
               wallType == WallID.JungleUnsafe3 ||
               wallType == WallID.JungleUnsafe4 ||
               wallType == WallID.GrassUnsafe ||
               wallType == WallID.FlowerUnsafe ||
               wallType == WallID.Dirt ||
               wallType == WallID.DirtUnsafe ||
               wallType == WallID.DirtUnsafe1 ||
               wallType == WallID.DirtUnsafe2 ||
               wallType == WallID.DirtUnsafe3 ||
               wallType == WallID.DirtUnsafe4 ||
               wallType == WallID.CaveUnsafe ||
               wallType == WallID.Cave2Unsafe ||
               wallType == WallID.Cave3Unsafe ||
               wallType == WallID.Cave4Unsafe ||
               wallType == WallID.Cave5Unsafe ||
               wallType == WallID.Cave6Unsafe ||
               wallType == WallID.Cave7Unsafe ||
               wallType == WallID.Cave8Unsafe ||
               wallType == WallID.CaveWall ||
               wallType == WallID.CaveWall2;
    }

    private static bool IsNearMud(int x, int y, int radius)
    {
        for (int dy = -radius; dy <= radius; dy += 4)
        {
            for (int dx = -radius; dx <= radius; dx += 4)
            {
                int nx = x + dx;
                int ny = y + dy;
                if (!WorldGen.InWorld(nx, ny, 10))
                    continue;

                Tile n = Main.tile[nx, ny];
                if (n.HasTile && (n.TileType == TileID.Mud || n.TileType == TileID.MushroomGrass))
                    return true;
            }
        }

        return false;
    }

    private static bool IsSurroundedByMud8Way(
        int x,
        int y,
        int radius,
        int minX,
        int maxX,
        int minY,
        int maxY)
    {
        // Require mud in all 4 cardinal directions AND at least 3 of the 4 diagonals
        if (!HasMudInDirection(x, y, -1, 0, radius, minX, maxX, minY, maxY) ||
            !HasMudInDirection(x, y, 1, 0, radius, minX, maxX, minY, maxY) ||
            !HasMudInDirection(x, y, 0, -1, radius, minX, maxX, minY, maxY) ||
            !HasMudInDirection(x, y, 0, 1, radius, minX, maxX, minY, maxY))
        {
            return false;
        }

        int diagRadius = (int)(radius * 0.85);
        int diagHits = 0;
        if (HasMudInDirection(x, y, -1, -1, diagRadius, minX, maxX, minY, maxY)) diagHits++;
        if (HasMudInDirection(x, y, 1, -1, diagRadius, minX, maxX, minY, maxY)) diagHits++;
        if (HasMudInDirection(x, y, -1, 1, diagRadius, minX, maxX, minY, maxY)) diagHits++;
        if (HasMudInDirection(x, y, 1, 1, diagRadius, minX, maxX, minY, maxY)) diagHits++;

        return diagHits >= 3;
    }

    private static bool IsSurfacePocket(int x, int y, int radius, int minX, int maxX, int minY, int maxY)
    {
        if (y > Main.worldSurface)
            return false;

        bool mudBelow = HasMudInDirection(x, y, 0, 1, radius, minX, maxX, minY, maxY);
        bool mudLeft = HasMudInDirection(x, y, -1, 0, radius, minX, maxX, minY, maxY);
        bool mudRight = HasMudInDirection(x, y, 1, 0, radius, minX, maxX, minY, maxY);

        return mudBelow && (mudLeft || mudRight);
    }

    private static void DitherBiomeEdges(int minX, int maxX, int minY, int maxY)
    {
        // Two passes of cellular dithering creates a 3-5 tile noisy gradient at every edge
        for (int pass = 0; pass < 2; pass++)
        {
            for (int y = minY + 2; y < maxY - 2; y++)
            {
                for (int x = minX + 2; x < maxX - 2; x++)
                {
                    Tile tile = Main.tile[x, y];
                    if (!tile.HasTile)
                        continue;

                    int mudNeighbors = 0;
                    int dirtNeighbors = 0;
                    for (int dy = -2; dy <= 2; dy++)
                    {
                        for (int dx = -2; dx <= 2; dx++)
                        {
                            if (dx == 0 && dy == 0)
                                continue;

                            Tile n = Main.tile[x + dx, y + dy];
                            if (!n.HasTile)
                                continue;

                            if (n.TileType == TileID.Mud)
                                mudNeighbors++;
                            else if (n.TileType == TileID.Dirt || n.TileType == TileID.Grass)
                                dirtNeighbors++;
                        }
                    }

                    // Convert non-mud border tiles into mud probabilistically based on mud density
                    if ((tile.TileType == TileID.Dirt || tile.TileType == TileID.Grass || tile.TileType == TileID.Stone || tile.TileType == TileID.ClayBlock)
                        && mudNeighbors >= 5 && mudNeighbors <= 18)
                    {
                        // Higher mud neighbor count = higher chance to become mud
                        if (WorldGen.genRand.Next(24) < mudNeighbors - 2)
                        {
                            tile.TileType = TileID.Mud;
                        }
                    }
                    // Only erode mud back to dirt along actual dirt/grass borders (never next to stone/ore pockets or open air)
                    else if (tile.TileType == TileID.Mud && dirtNeighbors >= 6 && mudNeighbors >= 3 && mudNeighbors <= 10)
                    {
                        if (WorldGen.genRand.Next(18) > mudNeighbors)
                        {
                            tile.TileType = TileID.Dirt;
                        }
                    }
                }
            }
        }
    }

    private static void CleanStrayDirtSpecks(int minX, int maxX, int minY, int maxY)
    {
        for (int pass = 0; pass < 2; pass++)
        {
            for (int y = minY + 2; y < maxY - 2; y++)
            {
                for (int x = minX + 2; x < maxX - 2; x++)
                {
                    Tile tile = Main.tile[x, y];
                    if (!tile.HasTile || (tile.TileType != TileID.Dirt && tile.TileType != TileID.Grass))
                        continue;

                    int mudNeighbors = 0;
                    int dirtNeighbors = 0;
                    for (int dy = -2; dy <= 2; dy++)
                    {
                        for (int dx = -2; dx <= 2; dx++)
                        {
                            if (dx == 0 && dy == 0)
                                continue;

                            Tile n = Main.tile[x + dx, y + dy];
                            if (!n.HasTile)
                                continue;

                            if (n.TileType == TileID.Mud)
                                mudNeighbors++;
                            else if (n.TileType == TileID.Dirt || n.TileType == TileID.Grass)
                                dirtNeighbors++;
                        }
                    }

                    if (mudNeighbors >= 4 && mudNeighbors > dirtNeighbors * 2)
                    {
                        tile.TileType = TileID.Mud;
                    }
                }
            }
        }
    }

    private static bool HasMudInDirection(
        int startX,
        int startY,
        int dx,
        int dy,
        int maxDist,
        int minX,
        int maxX,
        int minY,
        int maxY)
    {
        for (int step = 1; step <= maxDist; step++)
        {
            int x = startX + dx * step;
            int y = startY + dy * step;

            if (x < minX || x >= maxX || y < minY || y >= maxY)
                return false;

            Tile t = Main.tile[x, y];
            if (t.HasTile && t.TileType == TileID.Mud)
                return true;
        }

        return false;
    }
}