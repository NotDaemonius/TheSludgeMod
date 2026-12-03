using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace TheSludgeMod.Content.Items.Uranium;

public class UraniumCleaver : ModItem
{
    public override void SetDefaults()
    {
        Item.damage = 45;
        Item.DamageType = DamageClass.Melee;
        Item.width/* tModPorter Note: Removed. No longer used. */ = 42;
        Item.height/* tModPorter Note: Removed. No longer used. */ = 42;
        Item.useTime = 18;
        Item.useAnimation = 18;
        Item.useStyle = ItemUseStyleID.Swing;
        Item.knockBack = 6;
        Item.value = Item.buyPrice(gold: 2, silver: 76);
        Item.rare = ItemRarityID.LightRed;
        Item.UseSound = SoundID.Item1;
        Item.autoReuse = true;
        Item.useTurn = true;
        Item.crit = 2;
    }

    public override void AddRecipes()
    {
        Recipe recipe = CreateRecipe();
        recipe.AddIngredient<UraniumBar>(12);
        recipe.AddTile(TileID.Anvils);
        recipe.Register();
    }
}