using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace TheSludgeMod.Content.Items.Bismuth;

[AutoloadEquip(EquipType.Head)]

public class BismuthHelmetHead : ModItem
{
    public override void SetStaticDefaults()
    {
        AddArmorSet<BismuthHelmetHead, BismuthBreastplateBody, BismuthLeggingsLegs>();
    }

    public override void SetDefaults()
    {
        Item.value = Item.sellPrice(gold: 6);
        Item.rare = ItemRarityID.LightRed;
        Item.defense = 9;
    }

    public override void UpdateEquip(Player player)
    {
        player.moveSpeed += 0.15f;
        player.GetDamage(DamageClass.Ranged) += 0.18f;
        player.GetCritChance(DamageClass.Ranged) += 0.18f;
    }

    public override void UpdateArmorSet(Player player, ArmorSetBonus armorSetBonus)
    {
        player.GetAttackSpeed(DamageClass.Ranged) += 0.15f;
    }

    public override void AddRecipes()
    {
        Recipe recipe = CreateRecipe();
        recipe.AddIngredient<BismuthBar>(15);
        recipe.AddTile(TileID.MythrilAnvil);
        recipe.Register();
    }
}