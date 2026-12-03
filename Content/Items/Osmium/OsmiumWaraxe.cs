using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace TheSludgeMod.Content.Items.Osmium;

public class OsmiumWaraxe : ModItem
{
    public override void SetDefaults()
    {
        Item.damage = 42;
        Item.DamageType = DamageClass.Melee;
        Item.width/* tModPorter Note: Removed. No longer used. */ = 54;
        Item.height/* tModPorter Note: Removed. No longer used. */ = 40;
        Item.useTime = 9;
        Item.useAnimation = 34;
        Item.useStyle = ItemUseStyleID.Swing;
        Item.knockBack = 7;
        Item.value = Item.buyPrice(gold: 3, silver: 24);
        Item.rare = ItemRarityID.LightRed;
        Item.UseSound = SoundID.Item1;
        Item.autoReuse = true;
        Item.axe = 19; 
        Item.attackSpeedOnlyAffectsWeaponAnimation = true;
        Item.useTurn = true;
    }

    public override void AddRecipes()
    {
        Recipe recipe = CreateRecipe();
        recipe.AddIngredient<OsmiumBar>(15);
        recipe.AddTile(TileID.MythrilAnvil);
        recipe.Register();
    }
}
