using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace TheSludgeMod.Content.Items.Aluminium;

[AutoloadEquip(EquipType.Head)]
public class AluminiumArmorHead : ModItem
{
    public override void SetStaticDefaults()
    {
        AddArmorSet<AluminiumArmorHead, AluminiumArmorBody, AluminiumArmorLegs>();
    }

    public override void SetDefaults()
    {
        Item.value = Item.sellPrice(silver: 30);
        Item.rare = ItemRarityID.White;
        Item.defense = 4;
    }

    public override void UpdateArmorSet(Player player, ArmorSetBonus armorSetBonus)
    {
        player.statDefense += 4;
    }

    public override void AddRecipes()
    {
        CreateRecipe()
            .AddIngredient<AluminiumBar>(15)
            .AddTile(TileID.Anvils)
            .Register();
    }
}