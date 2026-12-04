using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace TheSludgeMod.Content.Projectiles.Weapons;

public class BasherProj : ModProjectile
{
    public override void SetStaticDefaults()
    {
        Main.projFrames[Type] = 4;
    }

    public override void SetDefaults()
    {
        Projectile.CloneDefaults(ProjectileID.HoundiusShootiusFireball);
        AIType = ProjectileID.HoundiusShootiusFireball;
        Projectile.DamageType = DamageClass.Melee;
        Projectile.width = 18;
        Projectile.height = 18;
    }

    public override void AI()
    {
        // Advance animation every 6 ticks across the 4 vertical frames
        Projectile.frameCounter++;
        if (Projectile.frameCounter >= 6)
        {
            Projectile.frameCounter = 0;
            Projectile.frame = (Projectile.frame + 1) % Main.projFrames[Type];
        }

        // Extra cyan dust trail alongside the cloned AI's dust
        if (Main.rand.NextBool(2))
        {
            Dust dust = Dust.NewDustDirect(
                Projectile.position,
                Projectile.width,
                Projectile.height,
                DustID.DungeonSpirit,
                Projectile.velocity.X * 0.2f,
                Projectile.velocity.Y * 0.2f,
                Scale: 1.1f
            );
            dust.noGravity = true;
        }
    }

    public override void OnKill(int timeLeft)
    {
        // Extra cyan burst when the projectile dies
        for (int i = 0; i < 8; i++)
        {
            Vector2 velocity = Main.rand.NextVector2Circular(3.5f, 3.5f);
            Dust dust = Dust.NewDustDirect(
                Projectile.Center,
                0,
                0,
                DustID.DungeonSpirit,
                velocity.X,
                velocity.Y,
                Scale: 1.2f
            );
            dust.noGravity = true;
        }
    }
}