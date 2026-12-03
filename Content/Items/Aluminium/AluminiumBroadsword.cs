using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace TheSludgeMod.Content.Items.Aluminium;

public class AluminiumBroadsword : ModItem
{
    public override void SetDefaults()
    {
        Item.damage = 14;
        Item.DamageType = DamageClass.Melee;
        Item.width/* tModPorter Note: Removed. No longer used. */ = 42;
        Item.height/* tModPorter Note: Removed. No longer used. */ = 42;
        Item.useTime = 17;
        Item.useAnimation = 17;
        Item.useStyle = ItemUseStyleID.Swing;
        Item.knockBack = 6;
        Item.value = Item.buyPrice(silver: 18);
        Item.rare = ItemRarityID.White;
        Item.UseSound = SoundID.Item1;
        Item.autoReuse = true;
        Item.useTurn = true;
        Item.crit = 1;
    }

    public override void AddRecipes()
    {
        Recipe recipe = CreateRecipe();
        recipe.AddIngredient<AluminiumBar>(8);
        recipe.AddTile(TileID.Anvils);
        recipe.Register();
    }
}