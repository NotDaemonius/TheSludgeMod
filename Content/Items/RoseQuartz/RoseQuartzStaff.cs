using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace TheSludgeMod.Content.Items.RoseQuartz;

public class RoseQuartzStaff : ModItem
{
    public override void SetStaticDefaults() => Item.staff[Type] = true;

    public override void SetDefaults()
    {
        Item.mana = 6;
        Item.UseSound = SoundID.Item43;
        Item.useStyle = ItemUseStyleID.Shoot;
        Item.damage = 18;
        Item.useAnimation = 34;
        Item.useTime = 34;
        Item.width/* tModPorter Note: Removed. No longer used. */ = 40;
        Item.height/* tModPorter Note: Removed. No longer used. */ = 40;
        Item.shoot = ModContent.ProjectileType<RoseQuartz_Bolt>();
        Item.shootSpeed = 7.5f;
        Item.knockBack = 4f;
        Item.value = 10000;
        Item.DamageType = DamageClass.Magic;
        Item.autoReuse = true;
        Item.rare = ItemRarityID.Blue;
        Item.noMelee = true;
        Item.channel = true;
    }

    public override void AddRecipes()
    {
        Recipe recipe = CreateRecipe();
        recipe.AddIngredient(ModContent.ItemType<RoseQuartz>(), 8);
        recipe.AddIngredient(ItemID.IronBar, 10);
        recipe.AddTile(TileID.Anvils);
        recipe.Register();
    }
}
