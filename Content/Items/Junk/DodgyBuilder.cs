using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using TheSludgeMod.Common.Players;

namespace TheSludgeMod.Content.Items.Junk;

public class DodgyBuilder : ModItem
{
    public override void SetDefaults()
    {
        Item.width/* tModPorter Note: Removed. No longer used. */ = 20;
        Item.height/* tModPorter Note: Removed. No longer used. */ = 20;
        Item.rare = ItemRarityID.Gray;
        Item.maxStack = 1;
    }

    public override void UpdateInventory(Player player)
    {
        var modPlayer = player.GetModPlayer<DodgyBuilderPlayer>();
        if (!modPlayer.hasDodgyBuilder) modPlayer.hasDodgyBuilder = true;
    }
}