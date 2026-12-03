using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace TheSludgeMod.Content.Items.Vanity;

[AutoloadEquip(EquipType.Head)]

public class MainframeMaskHead : ModItem
{
    public override void SetDefaults()
    {
        Item.width/* tModPorter Note: Removed. No longer used. */ = 30;
        Item.height/* tModPorter Note: Removed. No longer used. */ = 30;
        Item.value = Item.sellPrice(silver: 75);
        Item.rare = ItemRarityID.Blue;
        Item.vanity = true;
    }
}