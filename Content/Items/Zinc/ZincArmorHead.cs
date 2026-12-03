using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace TheSludgeMod.Content.Items.Zinc;

[AutoloadEquip(EquipType.Head)]

public class ZincArmorHead : ModItem
{
    public override void SetStaticDefaults()
    {
        AddArmorSet<ZincArmorHead, ZincArmorBody, ZincArmorLegs>();
    }

    public override void SetDefaults()
    {
        Item.value = Item.sellPrice(silver: 3);
        Item.rare = ItemRarityID.White;
        Item.defense = 2;
    }

    public override void UpdateArmorSet(Player player, ArmorSetBonus armorSetBonus)
    {
        player.statDefense += 2;
    }

    public override void AddRecipes()
    {
        Recipe recipe = CreateRecipe();
        recipe.AddIngredient<ZincBar>(12);
        recipe.AddTile(TileID.Anvils);
        recipe.Register();
    }
}