using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using TheSludgeMod.Content.Items.Aluminium;

namespace TheSludgeMod.Content.Items.Placeable;

public class ElectronicsTable : ModItem
{
	public override void SetDefaults()
	{
		Item.width/* tModPorter Note: Removed. No longer used. */ = 16;
		Item.height/* tModPorter Note: Removed. No longer used. */ = 16;
		Item.DefaultToPlaceableTile(ModContent.TileType<Tiles.ElectronicsTable>());
		Item.useStyle = ItemUseStyleID.Swing;
		Item.value = Item.buyPrice(silver: 50);
		Item.rare = ItemRarityID.LightRed;
		Item.autoReuse = true;
		Item.useTurn = true;
	}

    public override void AddRecipes()
    {
		Recipe recipe = CreateRecipe();
		recipe.AddIngredient(ModContent.ItemType<AluminiumBar>(), 15);
		recipe.AddTile(TileID.Anvils);
        recipe.Register();;
    }
}
