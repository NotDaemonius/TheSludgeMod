using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace TheSludgeMod.Content.Items.Nickel;

[AutoloadEquip(EquipType.Head)]

public class NickelArmorHead : ModItem
{
    public override void SetStaticDefaults()
    {
        AddArmorSet<NickelArmorHead, NickelArmorBody, NickelArmorLegs>();
    }

    public override void SetDefaults()
    {
        Item.value = Item.sellPrice(silver: 12);
        Item.rare = ItemRarityID.White;
        Item.defense = 3;
    }

    public override void UpdateArmorSet(Player player, ArmorSetBonus armorSetBonus)
    {
        player.statDefense += 3;
    }

    public override void AddRecipes()
    {
        Recipe recipe = CreateRecipe();
        recipe.AddIngredient<NickelBar>(15);
        recipe.AddTile(TileID.Anvils);
        recipe.Register();
    }
}