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

public class MushroomBiomeGrass : ModSystem
{
    public override void ModifyWorldGenTasks(List<GenPass> tasks)
    {
        int idx = tasks.FindIndex(pass => pass.Name == "Jungle");
        if (idx != -1)
            tasks.Insert(idx + 2, new PassLegacy("Adding Mushroom Biome Grass", GenerateMushroomBiomeGrass));
        int idx2 = tasks.FindIndex(pass => pass.Name == "Spreading Grass");
        if (idx2 != -1)
            tasks.Insert(idx2 + 1, new PassLegacy("Adding Mushroom Biome Grass", GenerateMushroomBiomeGrass2));
    }

    private void GenerateMushroomBiomeGrass(GenerationProgress progress, GameConfiguration config)
    {
        int minX = GenVars.CurrentDungeonGenVars.dungeonSide == 1 ? GenVars.CurrentDungeonGenVars.dungeonLocation : 0;
        int maxX = GenVars.CurrentDungeonGenVars.dungeonSide == 1 ? Main.maxTilesX : GenVars.CurrentDungeonGenVars.dungeonLocation;

        for (int i = minX; i < maxX; i++)
        {
            for (int j = 10; j < Main.maxTilesY - 10; j++)
            {
                Tile tile = Main.tile[i, j];
                if (tile.HasTile && tile.TileType == TileID.Mud)
                {
                    WorldGen.grassSpread = 0;
                    WorldGen.SpreadGrass(i, j, TileID.Mud, ModContent.TileType<MushroomGrass>());
                }
            }
        }
    }

    private void GenerateMushroomBiomeGrass2(GenerationProgress progress, GameConfiguration config)
    {
        int minX = GenVars.CurrentDungeonGenVars.dungeonSide == 1 ? GenVars.CurrentDungeonGenVars.dungeonLocation - 400 : 0;
        int maxX = GenVars.CurrentDungeonGenVars.dungeonSide == 1 ? Main.maxTilesX : GenVars.CurrentDungeonGenVars.dungeonLocation + 400;

        for (int i = minX; i < maxX; i++)
        {
            for (int j = 10; j < Main.maxTilesY - 10; j++)
            {
                Tile tile = Main.tile[i, j];
                if (tile.HasTile && tile.TileType == TileID.JungleGrass)
                {
                    tile.TileType = (ushort)ModContent.TileType<MushroomGrass>();
                }
            }
        }
    }
}
