using System.Collections.Generic;
using Terraria;
using Terraria.GameContent.Generation;
using Terraria.ModLoader;
using Terraria.WorldBuilding;

namespace TheSludgeMod.Common.Systems;

public class HardmodeEvilSwap : ModSystem
{
    public override void ModifyHardmodeTasks(List<GenPass> list)
    {
        list.Insert(0, new PassLegacy("SwapHardmodeEvil_Start", (progress, config) =>
        {
            WorldGen.crimson = !WorldGen.crimson;
        }));

        list.Add(new PassLegacy("SwapHardmodeEvil_End", (progress, config) =>
        {
            WorldGen.crimson = !WorldGen.crimson;
        }));
    }
}