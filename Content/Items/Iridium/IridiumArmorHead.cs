using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace TheSludgeMod.Content.Items.Iridium;

[AutoloadEquip(EquipType.Head)]

public class IridiumArmorHead : ModItem
{
    public override void SetStaticDefaults()
    {
        AddArmorSet<IridiumArmorHead, IridiumArmorBody, IridiumArmorLegs>();
    }

    public override void SetDefaults()
    {
        Item.value = Item.sellPrice(silver: 60);
        Item.rare = ItemRarityID.White;
        Item.defense = 6;
    }

    public override void UpdateArmorSet(Player player, ArmorSetBonus armorSetBonus)
    {
        player.statDefense += 5;
    }

    public override void AddRecipes()
    {
        Recipe recipe = CreateRecipe();
        recipe.AddIngredient<IridiumBar>(20);
        recipe.AddTile(TileID.Anvils);
        recipe.Register();
    }
}