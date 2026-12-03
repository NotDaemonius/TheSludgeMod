using Terraria;
using Terraria.ID;
using Terraria.GameContent;
using Terraria.ModLoader;

namespace TheSludgeMod.Content.Items.Nickel;

public class NickelBar : ModItem
{
	public override void SetStaticDefaults() 
	{
		Item.ResearchUnlockCount = 25;
		ItemTrader.ChlorophyteExtractinator.AddOption_OneWay(Type, 1, ItemID.LeadBar, 1);
	}

	public override void SetDefaults()
	{
		Item.DefaultToPlaceableTile(ModContent.TileType<NickelBarTile>());
		Item.width/* tModPorter Note: Removed. No longer used. */ = 20;
		Item.height/* tModPorter Note: Removed. No longer used. */ = 20;
		Item.value = Item.buyPrice(silver: 6);
		Item.rare = ItemRarityID.White;
		Item.material = true;
	}

	public override void AddRecipes()
	{
		Recipe recipe = CreateRecipe();
		recipe.AddIngredient<NickelOre>(3);
		recipe.AddTile(TileID.Furnaces);
		recipe.Register();
	}
}
