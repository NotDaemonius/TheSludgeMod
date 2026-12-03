using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace TheSludgeMod.Content.Items.Bismuth;

[AutoloadEquip(EquipType.Head)]

public class BismuthCrownHead : ModItem
{
    public override void SetStaticDefaults()
    {
        ArmorIDs.Head.Sets.DrawFullHair[Item.headSlot] = true;
        AddArmorSet<BismuthCrownHead, BismuthBreastplateBody, BismuthLeggingsLegs>();
    }

    public override void SetDefaults()
    {
        Item.value = Item.sellPrice(gold: 6);
        Item.rare = ItemRarityID.LightRed;
        Item.defense = 5;
    }

    public override void UpdateEquip(Player player)
    {
        player.statManaMax2 += 80;
        player.GetDamage(DamageClass.Magic) += 0.18f;
        player.GetAttackSpeed(DamageClass.Magic) += 0.18f;
    }

    public override void UpdateArmorSet(Player player, ArmorSetBonus armorSetBonus)
    {
        player.manaCost = 0.75f;
    }

    public override void AddRecipes()
    {
        Recipe recipe = CreateRecipe();
        recipe.AddIngredient<BismuthBar>(15);
        recipe.AddTile(TileID.MythrilAnvil);
        recipe.Register();
    }
}