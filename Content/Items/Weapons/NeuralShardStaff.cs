using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace TheSludgeMod.Content.Items.Weapons;

public class NeuralShardStaff : ModItem
{
    public override void SetDefaults()
    {
        Item.damage = 18;
        Item.DamageType = DamageClass.Summon;
        Item.mana = 10;
        Item.width/* tModPorter Note: Removed. No longer used. */ = 32;
        Item.height/* tModPorter Note: Removed. No longer used. */ = 32;
        Item.useTime = 36;
        Item.useAnimation = 36;
        Item.useStyle = ItemUseStyleID.Swing;
        Item.noMelee = true;
        Item.knockBack = 3f;
        Item.value = Item.buyPrice(gold: 10);
        Item.rare = ItemRarityID.LightPurple;
        Item.UseSound = SoundID.Item44;
        Item.shoot = ModContent.ProjectileType<Projectiles.Weapons.NeuralShardProj>();
        Item.shootSpeed = 10f;
        Item.buffType = ModContent.BuffType<Buffs.NeuralShardBuff>();
    }

    public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
    {
        player.AddBuff(Item.buffType, 2);
        position = Main.MouseWorld;
        return true;
    }
}