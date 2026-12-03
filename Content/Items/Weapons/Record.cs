using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using TheSludgeMod.Content.Projectiles.Weapons;

namespace TheSludgeMod.Content.Items.Weapons;

public class Record : ModItem
{
	public override void SetDefaults()
	{
		Item.damage = 25;
		Item.width/* tModPorter Note: Removed. No longer used. */ = 32;
		Item.height/* tModPorter Note: Removed. No longer used. */ = 32;
		Item.useTime = 15;
		Item.useAnimation = 15;
		Item.knockBack = 8;
		Item.value = Item.buyPrice(gold: 1);
		Item.rare = ItemRarityID.Orange;
		Item.UseSound = SoundID.Item31;
		Item.autoReuse = true;
		Item.useTurn = true;
		Item.useStyle = ItemUseStyleID.Swing;
		Item.CloneDefaults(ItemID.ThornChakram);
		Item.shoot = ModContent.ProjectileType<RecordProj>();
		Item.DamageType = DamageClass.Ranged;
	}

    public override bool CanUseItem(Player player) => player.ownedProjectileCounts[Item.shoot] < 1;

    public override void AddRecipes()
	{
		Recipe recipe = CreateRecipe();
		recipe.AddIngredient(ItemID.JungleSpores, 10);
		recipe.AddIngredient(ItemID.Stinger, 10);
		recipe.AddTile(TileID.Anvils);
		recipe.Register();
	}
}
