using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using TheSludgeMod.Content.Projectiles.Weapons;

namespace TheSludgeMod.Content.Items.Weapons;

public class LifeSickle : ModItem
{
    public override void SetDefaults()
    {
        Item.damage = 95;
        Item.DamageType = DamageClass.Melee;
        Item.knockBack = 6.5f;
        Item.crit = 8;
        Item.useTime = 20;
        Item.useAnimation = 20;
        Item.useStyle = ItemUseStyleID.Shoot;
        Item.UseSound = SoundID.Item71;
        Item.value = Item.buyPrice(gold: 25);
        Item.rare = ItemRarityID.Yellow;
        Item.autoReuse = true;
        Item.channel = true;
        Item.noMelee = true;
        Item.noUseGraphic = true;
        Item.shoot = ModContent.ProjectileType<LifeSickleProj>();
        Item.shootSpeed = 1f;

    }

    public override void AddRecipes()
    {
        Recipe recipe = CreateRecipe();
        recipe.AddIngredient(ItemID.DeathSickle);
        recipe.AddIngredient(ItemID.ChlorophyteBar, 10);
        recipe.AddIngredient(ItemID.VialofVenom, 5);
        recipe.AddTile(TileID.MythrilAnvil);
        recipe.Register();
    }
}