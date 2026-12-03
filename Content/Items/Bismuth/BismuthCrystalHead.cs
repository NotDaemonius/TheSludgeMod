using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace TheSludgeMod.Content.Items.Bismuth;

[AutoloadEquip(EquipType.Head)]

public class BismuthCrystalHead : ModItem
{
    public override void SetStaticDefaults()
    {
        AddArmorSet<BismuthCrystalHead, BismuthBreastplateBody, BismuthLeggingsLegs>();
    }

    public override void SetDefaults()
    {
        Item.value = Item.sellPrice(gold: 6);
        Item.rare = ItemRarityID.LightRed;
        Item.defense = 24;
    }

    public override void UpdateEquip(Player player)
    {
        player.moveSpeed += 0.15f;
        player.GetDamage(DamageClass.Melee) += 0.18f;
        player.GetAttackSpeed(DamageClass.Melee) += 0.18f;
    }

    public override void UpdateArmorSet(Player player, ArmorSetBonus armorSetBonus)
    {
        player.GetCritChance(DamageClass.Melee) += 0.18f;
    }

    public override void AddRecipes()
    {
        Recipe recipe = CreateRecipe();
        recipe.AddIngredient<BismuthBar>(15);
        recipe.AddTile(TileID.MythrilAnvil);
        recipe.Register();
    }
}