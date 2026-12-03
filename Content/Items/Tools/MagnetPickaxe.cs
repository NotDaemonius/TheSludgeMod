using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace TheSludgeMod.Content.Items.Tools;

public class MagnetPickaxe : ModItem
{
    private const float PullRadius = 400f;
    private const float MaxPullSpeed = 16f;
    private const float PullAccel = 1.5f;

    public override void SetDefaults()
    {
        Item.damage = 4;
        Item.DamageType = DamageClass.Melee;
        Item.useTime = 10;
        Item.useAnimation = 10;
        Item.useStyle = ItemUseStyleID.Swing;
        Item.knockBack = 6;
        Item.value = Item.buyPrice(gold: 7);
        Item.rare = ItemRarityID.Orange;
        Item.UseSound = SoundID.Item1;
        Item.autoReuse = true;
        Item.pick = 115;
        Item.attackSpeedOnlyAffectsWeaponAnimation = true;
        Item.useTurn = true;
    }

    public override void HoldItem(Player player)
    {
        foreach (WorldItem item in Main.ActiveItems)
        {
            if (item.grabDelayTime != 0)
                continue;

            bool isAvailableToPlayer = item.playerIndexTheItemIsReservedFor is 255 || item.playerIndexTheItemIsReservedFor == player.whoAmI;
            if (!isAvailableToPlayer)
                continue;

            Vector2 toPlayer = player.Center - item.Center;
            float distance = toPlayer.Length();
            if (distance >= PullRadius || distance <= 1f)
                continue;

            item.beingGrabbed = true;

            Vector2 desiredVelocity = toPlayer.SafeNormalize(Vector2.Zero) * MaxPullSpeed + player.velocity * 0.5f;
            item.velocity = Vector2.Lerp(item.velocity, desiredVelocity, 0.15f);

            // Clamp step acceleration so it doesn't spike on frame 1
            Vector2 delta = item.velocity - desiredVelocity;
            if (delta.Length() > PullAccel)
                item.velocity = desiredVelocity + Vector2.Normalize(delta) * PullAccel;
        }
    }
}