using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using TheSludgeMod.Content.Rarities;

namespace TheSludgeMod.Content.Items.Placeable;

public class ShadowvoidOre : ModItem
{
    public override void SetStaticDefaults() => Item.ResearchUnlockCount = 100;

    public override void SetDefaults()
	{
		Item.width/* tModPorter Note: Removed. No longer used. */ = 12;
		Item.height/* tModPorter Note: Removed. No longer used. */ = 12;
		Item.DefaultToPlaceableTile(ModContent.TileType<Tiles.ShadowvoidOre>());
		Item.useStyle = ItemUseStyleID.Swing;
		Item.value = Item.buyPrice(gold: 15);
		Item.rare = ModContent.RarityType<Indigo>();
		Item.autoReuse = true;
		Item.useTurn = true;
		Item.material = true;
	}
}
