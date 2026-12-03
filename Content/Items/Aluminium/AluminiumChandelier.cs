using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using TheSludgeMod.Content.Tiles;

namespace TheSludgeMod.Content.Items.Aluminium;

public class AluminiumChandelier : ModItem
{
    public override void SetDefaults()
    {
        Item.DefaultToPlaceableTile(ModContent.TileType<Chandeliers>(), 1);
        Item.width/* tModPorter Note: Removed. No longer used. */ = 32;
        Item.height/* tModPorter Note: Removed. No longer used. */ = 32;
        Item.value = Item.buyPrice(silver: 48);
        Item.maxStack = Item.CommonMaxStack;
    }

    public override void AddRecipes()
    {
        Recipe recipe = CreateRecipe();
        recipe.AddIngredient<AluminiumBar>(4);
        recipe.AddIngredient(ItemID.Torch, 4);
        recipe.AddIngredient(ItemID.Chain);
        recipe.AddTile(TileID.Anvils);
        recipe.Register();
    }
}