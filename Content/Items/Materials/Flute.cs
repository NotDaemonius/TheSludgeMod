using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace TheSludgeMod.Content.Items.Materials;

public class Flute : ModItem
{
	public override void SetDefaults()
	{
		Item.width/* tModPorter Note: Removed. No longer used. */ = 16;
		Item.height/* tModPorter Note: Removed. No longer used. */ = 16;
		Item.rare = ItemRarityID.Orange;
        Item.maxStack = 9999;
        Item.material = true;
        Item.value = Item.buyPrice(gold: 1);
    }
}
