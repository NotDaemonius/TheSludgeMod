using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace TheSludgeMod.Content.Items.Materials;

public class EssenceOfPurity : ModItem
{
    public override void SetStaticDefaults()
    {
        Main.RegisterItemAnimation(Type, new DrawAnimationVertical(6, 6));
        ItemID.Sets.AnimatesAsSoul[Type] = true;
        ItemID.Sets.ItemIconPulse[Type] = true;
        ItemID.Sets.ItemNoGravity[Type] = true;
        Item.ResearchUnlockCount = 25;
    }

    public override void SetDefaults()
	{

		Item.rare = ItemRarityID.Green;
        Item.value = Item.buyPrice(silver: 15);
        Item.material = true;
        Item.maxStack = 9999;
    }
}
