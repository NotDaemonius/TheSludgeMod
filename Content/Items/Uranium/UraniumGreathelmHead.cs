using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace TheSludgeMod.Content.Items.Uranium;

[AutoloadEquip(EquipType.Head)]

public class UraniumGreathelmHead : ModItem
{
    public override void SetStaticDefaults()
    {
        AddArmorSet<UraniumGreathelmHead, UraniumBreastplateBody, UraniumLeggingsLegs>();
    }

    public override void SetDefaults()
    {
        Item.value = Item.sellPrice(gold: 3);
        Item.rare = ItemRarityID.LightRed;
        Item.defense = 15;
    }

    public override void UpdateEquip(Player player)
    {
        player.moveSpeed += 0.1f;
        player.GetDamage(DamageClass.Melee) += 0.1f;
        player.GetAttackSpeed(DamageClass.Melee) += 0.1f;
    }

    public override void UpdateArmorSet(Player player, ArmorSetBonus armorSetBonus)
    {
        player.GetDamage(DamageClass.Melee) += 0.15f;
    }

    public override void AddRecipes()
    {
        Recipe recipe = CreateRecipe();
        recipe.AddIngredient<UraniumBar>(15);
        recipe.AddTile(TileID.Anvils);
        recipe.Register();
    }
}