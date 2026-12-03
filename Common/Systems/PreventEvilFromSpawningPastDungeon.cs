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

    public override void ModifyWorldGenTasks(List<GenPass> tasks, ref double totalWeight)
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

        int dungeonDistanceFromEdge = GenVars.dungeonSide == -1
            ? GenVars.dungeonLocation
            : Main.maxTilesX - GenVars.dungeonLocation;

        int newAvoidance = dungeonDistanceFromEdge + 150;
        int maxSafeAvoidance = Main.maxTilesX / 3;
        GenVars.evilBiomeBeachAvoidance = Utils.Clamp(newAvoidance, _originalBeachAvoidance, maxSafeAvoidance);
    }

    private void RestoreEvilBounds(GenerationProgress progress, GameConfiguration config)
    {
        GenVars.evilBiomeBeachAvoidance = _originalBeachAvoidance;
    }
}

