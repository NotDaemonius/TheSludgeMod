using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace TheSludgeMod.Content.Projectiles.Weapons;

public class ThePurifierProjectile : ModProjectile
{
    private float timer = 0;

    public override void SetDefaults()
    {
        Projectile.width = 10;
        Projectile.height = 10;
        Projectile.aiStyle = -1;
        Projectile.friendly = true;
        Projectile.hostile = false;
        Projectile.timeLeft = 200;
        Projectile.ignoreWater = true;
        Projectile.tileCollide = true;
        Projectile.extraUpdates = 1;
        Projectile.penetrate = 4;
    }

    public override void AI()
    {
        timer += 1;

        bool isChild = Projectile.ai[0] == 1;
        if (!isChild || Main.rand.NextFloat() < 0.7f)
        {
            float scale = isChild ? 2.0f : 2.8f;
            int agg = Dust.NewDust(Projectile.Center, 4, 4, DustID.Torch, Main.rand.Next(-2, 2), Main.rand.Next(-2, 2), 0, default, scale);
            if (agg >= 0 && agg < Main.maxDust)
            {
                Main.dust[agg].noGravity = true;
            }
        }

        if (isChild)
        {
            if (timer > 10)
            {
                Projectile.velocity += new Vector2(0, 0.5f);
                Projectile.velocity *= 0.96f;
            }

            return;
        }

        if (timer % 15 == 0)
        {
            Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Zero, Projectile.type, Projectile.damage, 0, Projectile.owner, 1);
        }
    }

    public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
    {
        target.AddBuff(BuffID.OnFire, 120);
    }

    public override void OnKill(int timeLeft)
    {
        for (int i = 0; i < 5; i++)
        {
            Dust.NewDust(Projectile.Center, 10, 10, DustID.Torch, Main.rand.Next(-4, 4), Main.rand.Next(-4, 4), 0, default, 2);
        }
    }
}