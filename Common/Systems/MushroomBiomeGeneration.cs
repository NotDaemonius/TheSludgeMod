using System.Collections.Generic;
using System.Drawing;
using Terraria;
using Terraria.GameContent.Generation;
using Terraria.ID;
using Terraria.IO;
using Terraria.ModLoader;
using Terraria.WorldBuilding;
using TheSludgeMod.Content.Tiles.MushroomBiome;

namespace TheSludgeMod.Common.Systems;

public class MushroomBiomeGeneration : ModSystem
{
    public override void ModifyWorldGenTasks(List<GenPass> tasks)
    {
        int idx = tasks.FindIndex(pass => pass.Name == "Jungle");
        if (idx != -1)
            tasks.Insert(idx + 1, new PassLegacy("Generating Mushroom Biome", GenerateMushroomBiome));
    }

    private void GenerateMushroomBiome(GenerationProgress progress, GameConfiguration config)
    {
        double worldScale = Main.maxTilesX / 4200.0;

        int beachEdgeX = GenVars.CurrentDungeonGenVars.dungeonSide == -1 ? GenVars.leftBeachEnd : GenVars.rightBeachStart;
        int startPos = (GenVars.CurrentDungeonGenVars.dungeonLocation + beachEdgeX) / 2;

        int topY = (int)(Main.worldSurface * 0.35);
        Point surfacePos = new Point(startPos, topY);
        for (int y = topY; y < Main.maxTilesY; y++)
        {
            Tile tile = Main.tile[startPos, y];
            if (tile.HasTile)
            {
                surfacePos = new Point(startPos, y);
                break;
            }
        }

        int strength = (int)(250 * worldScale);
        int steps = (int)(250 * worldScale);

        GenVars.mudWall = true;
        WorldGen.TileRunner(surfacePos.X, surfacePos.Y, strength, steps, TileID.Mud, false, 3);
        GenVars.mudWall = false;
    }
}
