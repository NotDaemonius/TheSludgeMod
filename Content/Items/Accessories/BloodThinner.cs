using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using TheSludgeMod.Common.Players;
using TheSludgeMod.Content.Items.Materials;

namespace TheSludgeMod.Content.Items.Accessories;

public class BloodThinner : ModItem
{
    public override void SetDefaults()
    {
        Item.width/* tModPorter Note: Removed. No longer used. */ = 28;
        Item.height/* tModPorter Note: Removed. No longer used. */ = 28;
        Item.accessory = true;
        Item.value = Item.buyPrice(gold: 5);
        Item.rare = ItemRarityID.LightPurple;
    }

    public override void UpdateAccessory(Player player, bool hideVisual) => player.GetModPlayer<BloodThinnerPlayer>().bloodThinnerEquipped = true;

    public override void AddRecipes()
    {
        Recipe recipe = CreateRecipe();
        recipe.AddIngredient(ItemID.ChlorophyteBar);
        recipe.AddIngredient(ItemID.LifeFruit);
        recipe.AddIngredient(ItemID.LifeCrystal, 5);
        recipe.AddIngredient<Plastic>(30);
        recipe.AddTile(TileID.Furnaces);
        recipe.Register();
    }
}