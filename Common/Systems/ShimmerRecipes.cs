using Terraria.ID;
using Terraria.ModLoader;
using TheSludgeMod.Content.Items.Weapons;

namespace TheSludgeMod.Common.Systems;

public class ShimmerRecipes : ModSystem
{
    public override void SetStaticDefaults()
    {
        ItemID.Sets.ShimmerTransformToItem[ModContent.ItemType<DiamondBlade>()] = ModContent.ItemType<DiamondSword>();
        ItemID.Sets.ShimmerTransformToItem[ModContent.ItemType<DiamondSword>()] = ModContent.ItemType<DiamondBlade>();
        ItemID.Sets.ShimmerTransformToItem[ItemID.Cascade] = ItemID.HelFire;
        ItemID.Sets.ShimmerTransformToItem[ItemID.HelFire] = ItemID.Cascade;
        ItemID.Sets.ShimmerTransformToItem[ItemID.ZapinatorGray] = ItemID.ZapinatorOrange;
        ItemID.Sets.ShimmerTransformToItem[ItemID.ZapinatorOrange] = ItemID.ZapinatorGray;
    }
}