using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using TheSludgeMod.Content.Projectiles.Weapons;

namespace TheSludgeMod.Content.Items.Weapons;

public abstract class BaseRopeWhipItem<TProjectile> : ModItem where TProjectile : ModProjectile
{
    protected virtual int BaseDamage => 8;
    protected virtual float BaseKnockback => 2f;
    protected virtual float BaseShootSpeed => 4f;
    protected virtual int BaseReuseDelay => 14;
    protected virtual int BaseRarity => ItemRarityID.White;

    public override void SetDefaults()
    {
        Item.DefaultToWhip(ModContent.ProjectileType<TProjectile>(), BaseDamage, BaseKnockback, BaseShootSpeed);
        Item.reuseDelay = BaseReuseDelay;
        Item.rare = BaseRarity;
        Item.channel = true;
    }

    public override bool MeleePrefix() => true;
}

public class RopeWhip : BaseRopeWhipItem<RopeWhipProjectile>
{
    public override void AddRecipes()
    {
        CreateRecipe()
            .AddIngredient(ItemID.Rope, 100)
            .AddTile(TileID.WorkBenches)
            .Register();
    }
}

public class WebRopeWhip : BaseRopeWhipItem<WebRopeWhipProjectile>
{
    public override void AddRecipes()
    {
        CreateRecipe()
            .AddIngredient(ItemID.WebRope, 100)
            .AddTile(TileID.WorkBenches)
            .Register();
    }
}

public class VineRopeWhip : BaseRopeWhipItem<VineRopeWhipProjectile>
{
    public override void AddRecipes()
    {
        CreateRecipe()
            .AddIngredient(ItemID.VineRope, 100)
            .AddTile(TileID.WorkBenches)
            .Register();
    }
}

public class SilkRopeWhip : BaseRopeWhipItem<SilkRopeWhipProjectile>
{
    public override void AddRecipes()
    {
        CreateRecipe()
            .AddIngredient(ItemID.SilkRope, 100)
            .AddTile(TileID.WorkBenches)
            .Register();
    }
}