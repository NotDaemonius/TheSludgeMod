using Terraria.ModLoader;
using Terraria;
using Terraria.ID;

namespace TheSludgeMod.Content.Items.Weapons;

public class DiamondBlade : ModItem
{
    public override void SetDefaults()
    {
        Item.width/* tModPorter Note: Removed. No longer used. */ = 38;
        Item.height/* tModPorter Note: Removed. No longer used. */ = 38;
        Item.useStyle = ItemUseStyleID.Swing;
        Item.useTime = 26;
        Item.useAnimation = 26;
        Item.autoReuse = true;
        Item.shootSpeed = 9.5f;
        Item.shoot = ProjectileID.DiamondBolt;
        Item.DamageType = DamageClass.Melee;
        Item.damage = 23;
        Item.knockBack = 5.5f;
        Item.value = Item.buyPrice(silver: 60);
        Item.rare = ItemRarityID.Green;
        Item.UseSound = SoundID.Item1;
    }

    public override void AddRecipes()
    {
        Recipe recipe = CreateRecipe();
        recipe.AddIngredient(ItemID.Diamond, 10);
        recipe.AddTile(TileID.Anvils);
        recipe.Register();
    }
}
