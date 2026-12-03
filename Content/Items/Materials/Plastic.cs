using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace TheSludgeMod.Content.Items.Materials;

public class Plastic : ModItem
{
    public override void SetStaticDefaults() => Item.ResearchUnlockCount = 100;

    public override void SetDefaults()
	{
		Item.width/* tModPorter Note: Removed. No longer used. */ = 16;
		Item.height/* tModPorter Note: Removed. No longer used. */ = 16;
		Item.rare = ItemRarityID.White;
        Item.maxStack = 9999;
        Item.material = true;
    }

    public override void AddRecipes()
    {
        Recipe recipe = CreateRecipe(5);
        recipe.AddIngredient(ItemID.FossilOre, 1);
        recipe.AddTile(TileID.GlassKiln);
        recipe.Register();
    }
}
