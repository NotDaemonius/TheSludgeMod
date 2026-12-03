using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using TheSludgeMod.Common;
using TheSludgeMod.Content.Projectiles.Weapons;

namespace TheSludgeMod.Content.Items.Weapons;

public class GunGnir : ModItem
{
    public override void SetDefaults()
    {
        Item.damage = 118;
        Item.DamageType = DamageClass.Ranged;
        Item.width/* tModPorter Note: Removed. No longer used. */ = 50;
        Item.height/* tModPorter Note: Removed. No longer used. */ = 28;
        Item.useTime = 18;
        Item.useAnimation = 18;
        Item.useStyle = ItemUseStyleID.Shoot;
        Item.noMelee = true;
        Item.knockBack = 7f;
        Item.value = Item.sellPrice(gold: 5);
        Item.rare = ItemRarityID.Yellow;
        Item.UseSound = SoundID.Item11;
        Item.autoReuse = true;
        Item.shoot = ModContent.ProjectileType<GungnirBullet>();
        Item.shootSpeed = 32f;
        Item.crit = 12;
    }

    public override void AddRecipes()
    {
        Recipe recipe = CreateRecipe();
        recipe.AddIngredient(ItemID.Gungnir);
        recipe.AddIngredient(ItemID.IllegalGunParts);
        recipe.AddTile(TileID.MythrilAnvil);
        recipe.Register();
    }

    public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback) =>
        position = HelperFunctions.AdjustMuzzleOffset(player, ref position, velocity, 28f);
}