using System;
using System.Collections.Generic;
using Terraria;
using Terraria.GameContent.Generation;
using Terraria.ID;
using Terraria.IO;
using Terraria.ModLoader;
using Terraria.WorldBuilding;

namespace TheSludgeMod.Common.Systems;

public class MudCavesToJungleGrassFix : ModSystem
{
    public override void ModifyWorldGenTasks(List<GenPass> tasks)
    {
        int idx = tasks.FindIndex(pass => pass.Name == "Mud Caves To Grass");
        if (idx != -1)
        {
            tasks.Insert(idx + 1, new PassLegacy("Mud Caves To Grass", MudCavesToJungleGrass));
            tasks.RemoveAt(idx);
        }
    }

    private void MudCavesToJungleGrass(GenerationProgress progress, GameConfiguration config)
    {
        var (mushMinX, mushMaxX) = MushroomBiomeGeneration.GetBiomeBounds();
        var (dungeonSide, _) = MushroomBiomeGeneration.GetDungeonInfo();

        int minX = dungeonSide == 1 ? 0 : mushMaxX;
        int maxX = dungeonSide == 1 ? mushMinX : Main.maxTilesX;

        minX = Math.Clamp(minX, 0, Main.maxTilesX - 1);
        maxX = Math.Clamp(maxX, minX + 1, Main.maxTilesX);

        for (int i = minX; i < maxX; i++)
        {
            for (int j = 0; j < Main.maxTilesY; j++)
            {
                if (Main.tile[i, j].HasTile)
                {
                    WorldGen.grassSpread = 0;
                    WorldGen.SpreadGrass(i, j, TileID.Mud, TileID.JungleGrass);
                }
                progress.Set(0.2 * ((double)(i * Main.maxTilesY + j) / (double)(Main.maxTilesX * Main.maxTilesY)));
            }
        }

        WorldGen.SmallConsecutivesFound = 0;
        WorldGen.SmallConsecutivesEliminated = 0;
        double num = Main.maxTilesX - 20;
        for (int k = 10; k < Main.maxTilesX - 10; k++)
        {
            ScanTileColumnAndRemoveClumps(k);
            double num2 = (double)(k - 10) / num;
            progress.Set(0.2 + num2 * 0.8);
        }
    }

    private static void ScanTileColumnAndRemoveClumps(int x)
    {
        int num = 0;
        int y = 0;
        for (int i = 10; i < Main.maxTilesY - 10; i++)
        {
            if (Main.tile[x, i].HasTile && Main.tileSolid[Main.tile[x, i].TileType] && TileID.Sets.CanBeClearedDuringGeneration[Main.tile[x, i].TileType])
            {
                if (num == 0)
                {
                    y = i;
                }
                num++;
                continue;
            }
            if (num > 0 && num < 20)
            {
                WorldGen.SmallConsecutivesFound++;
                if (WorldGen.tileCounter(x, y) < 20)
                {
                    WorldGen.SmallConsecutivesEliminated++;
                    WorldGen.tileCounterKill();
                }
            }
            num = 0;
        }
    }
}