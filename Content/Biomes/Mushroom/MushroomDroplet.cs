using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace TheSludgeMod.Content.Biomes.Mushroom;

public class MushroomDroplet : ModGore
{
    public override void SetStaticDefaults()
    {
        ChildSafety.SafeGore[Type] = true;
        GoreID.Sets.LiquidDroplet[Type] = true;

        UpdateType = GoreID.WaterDrip;
    }

    public override void OnSpawn(Gore gore, IEntitySource source)
    {
        gore.numFrames = 15;
        gore.behindTiles = true;
        gore.timeLeft = Gore.goreTime * 3;
    }
}