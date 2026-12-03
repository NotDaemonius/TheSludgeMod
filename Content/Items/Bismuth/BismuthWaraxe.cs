using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace TheSludgeMod.Content.Items.Bismuth;

public class BismuthWaraxe : ModItem
{
    public override void SetDefaults()
    {
        Item.damage = 50;
        Item.DamageType = DamageClass.Melee;
        Item.width/* tModPorter Note: Removed. No longer used. */ = 54;
        Item.height/* tModPorter Note: Removed. No longer used. */ = 40;
        Item.useTime = 7;
        Item.useAnimation = 33;
        Item.useStyle = ItemUseStyleID.Swing;
        Item.knockBack = 7;
        Item.value = Item.buyPrice(gold: 4, silver: 32);
        Item.rare = ItemRarityID.LightRed;
        Item.UseSound = SoundID.Item1;
        Item.autoReuse = true;
        Item.axe = 22; 
        Item.attackSpeedOnlyAffectsWeaponAnimation = true;
        Item.useTurn = true;
    }

    public override void AddRecipes()
    {
        Recipe recipe = CreateRecipe();
        recipe.AddIngredient<BismuthBar>(15);
        recipe.AddTile(TileID.MythrilAnvil);
        recipe.Register();
    }
}
