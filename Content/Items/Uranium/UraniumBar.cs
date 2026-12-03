using Terraria;
using Terraria.ID;
using Terraria.GameContent;
using Terraria.ModLoader;

namespace TheSludgeMod.Content.Items.Uranium;

public class UraniumBar : ModItem
{
	public override void SetStaticDefaults() 
	{
		Item.ResearchUnlockCount = 25;
		ItemTrader.ChlorophyteExtractinator.AddOption_OneWay(Type, 1, ItemID.PalladiumBar, 1);
	}

	public override void SetDefaults()
	{
		Item.DefaultToPlaceableTile(ModContent.TileType<UraniumBarTile>());
		Item.width/* tModPorter Note: Removed. No longer used. */ = 20;
		Item.height/* tModPorter Note: Removed. No longer used. */ = 20;
		Item.value = Item.buyPrice(silver: 33);
		Item.rare = ItemRarityID.Orange;
		Item.material = true;
	}

	public override void AddRecipes()
	{
		Recipe recipe = CreateRecipe();
		recipe.AddIngredient<UraniumOre>(3);
		recipe.AddTile(TileID.Furnaces);
		recipe.Register();
	}
}
