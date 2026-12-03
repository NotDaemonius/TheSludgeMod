using Terraria.ModLoader;
using Terraria;
using Terraria.ID;

namespace TheSludgeMod.Content.Items.Weapons;

public class DiamondSword : ModItem
{
    public override void SetDefaults()
    {
        Item.width/* tModPorter Note: Removed. No longer used. */ = 38;
        Item.height/* tModPorter Note: Removed. No longer used. */ = 38;
        Item.useStyle = ItemUseStyleID.Swing;
        Item.useTime = 25;
        Item.useAnimation = 25;
        Item.autoReuse = true;
        Item.shootSpeed = 10f;
        Item.shoot = ProjectileID.DiamondBolt;
        Item.DamageType = DamageClass.Melee;
        Item.damage = 25;
        Item.knockBack = 6f;
        Item.value = Item.buyPrice(gold: 1);
        Item.rare = ItemRarityID.Green;
        Item.UseSound = SoundID.Item1;
    }
}
