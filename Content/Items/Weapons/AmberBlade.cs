using Terraria.ModLoader;
using Terraria;
using Terraria.ID;

namespace TheSludgeMod.Content.Items.Weapons;

public class AmberBlade : ModItem
{
    public override void SetDefaults()
    {
        Item.width/* tModPorter Note: Removed. No longer used. */ = 38;
        Item.height/* tModPorter Note: Removed. No longer used. */ = 38;
        Item.useStyle = ItemUseStyleID.Swing;
        Item.useTime = 28;
        Item.useAnimation = 28;
        Item.autoReuse = true;
        Item.shootSpeed = 9f;
        Item.shoot = ProjectileID.AmberBolt;
        Item.DamageType = DamageClass.Melee;
        Item.damage = 21;
        Item.knockBack = 4.75f;
        Item.value = Item.buyPrice(silver: 40);
        Item.rare = ItemRarityID.Blue;
        Item.UseSound = SoundID.Item1;
    }

    public override void AddRecipes()
    {
        Recipe recipe = CreateRecipe();
        recipe.AddIngredient(ItemID.Amber, 10);
        recipe.AddTile(TileID.Anvils);
        recipe.Register();
    }
}
