using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.GameContent.Generation;
using Terraria.IO;
using Terraria.ModLoader;
using Terraria.WorldBuilding;

namespace TheSludgeMod.Common.Systems;

public class PreventEvilFromSpawningPastDungeon : ModSystem
{
    private int _originalBeachAvoidance;

    public override void ModifyWorldGenTasks(List<GenPass> tasks)
    {
        int corruptionIndex = tasks.FindIndex(pass => pass.Name == "Corruption");
        if (corruptionIndex != -1)
        {
            tasks.Insert(corruptionIndex, new PassLegacy("Limit Evil Biome", LimitEvilBounds));
            tasks.Insert(corruptionIndex + 2, new PassLegacy("Fix Evil Biome limitations", RestoreEvilBounds));
        }
    }

    private void LimitEvilBounds(GenerationProgress progress, GameConfiguration config)
    {
        _originalBeachAvoidance = GenVars.evilBiomeBeachAvoidance;

        int dungeonDistanceFromEdge = GenVars.CurrentDungeonGenVars.dungeonSide == -1
            ? GenVars.CurrentDungeonGenVars.dungeonLocation
            : Main.maxTilesX - GenVars.CurrentDungeonGenVars.dungeonLocation;

        int newAvoidance = dungeonDistanceFromEdge + 150;
        int maxSafeAvoidance = Main.maxTilesX / 3;
        GenVars.evilBiomeBeachAvoidance = Utils.Clamp(newAvoidance, _originalBeachAvoidance, maxSafeAvoidance);
    }

    private void RestoreEvilBounds(GenerationProgress progress, GameConfiguration config)
    {
        GenVars.evilBiomeBeachAvoidance = _originalBeachAvoidance;
    }
}

