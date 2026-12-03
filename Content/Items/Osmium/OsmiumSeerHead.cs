using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace TheSludgeMod.Content.Items.Osmium;

[AutoloadEquip(EquipType.Head)]

public class OsmiumSeerHead : ModItem
{
    public override void SetStaticDefaults()
    {
        AddArmorSet<OsmiumSeerHead, OsmiumBreastplateBody, OsmiumLeggingsLegs>();
    }

    public override void SetDefaults()
    {
        Item.value = Item.sellPrice(gold: 4, silver: 50);
        Item.rare = ItemRarityID.LightRed;
        Item.defense = 21;
    }

    public override void UpdateEquip(Player player)
    {
        player.moveSpeed += 0.12f;
        player.GetDamage(DamageClass.Melee) += 0.15f;
        player.GetAttackSpeed(DamageClass.Melee) += 0.15f;
    }

    public override void UpdateArmorSet(Player player, ArmorSetBonus armorSetBonus)
    {
        player.GetCritChance(DamageClass.Melee) += 0.15f;
    }

    public override void AddRecipes()
    {
        Recipe recipe = CreateRecipe();
        recipe.AddIngredient<OsmiumBar>(15);
        recipe.AddTile(TileID.MythrilAnvil);
        recipe.Register();
    }
}