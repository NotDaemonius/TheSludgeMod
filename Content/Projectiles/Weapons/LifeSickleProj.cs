using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace TheSludgeMod.Content.Projectiles.Weapons;

public class LifeSickleProj : ModProjectile
{
    private float last_angle;

    public override void SetDefaults()
    {
        Projectile.width = 64;
        Projectile.height = 52;
        Projectile.friendly = true;
        Projectile.DamageType = DamageClass.Melee;
        Projectile.penetrate = -1;
        Projectile.tileCollide = false;
        Projectile.ignoreWater = true;
        Projectile.ownerHitCheck = true;
    }

    public override void AI()
    {
        Player player = Main.player[Projectile.owner];

        if (player.dead || !player.active || !player.channel)
        {
            Projectile.Kill();
            return;
        }

        player.itemTime = 2;
        player.itemAnimation = 2;
        player.direction = (Main.MouseWorld.X > player.Center.X) ? 1 : -1;

        if (Projectile.localAI[1] == 0f)
        {
            Projectile.localAI[0] = -MathHelper.PiOver2 + MathHelper.PiOver4;
            Projectile.localAI[1] = 1f;
        }

        float spinSpeed = 0.4f;
        Projectile.localAI[0] += spinSpeed * player.direction;
        float angleOffset = MathHelper.PiOver4;
        float orbitRadius = 40f;
        float orbitAngle = Projectile.localAI[0];
        player.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, Projectile.rotation - float.Pi);
        float visualOffset = (player.direction == -1) ? MathHelper.PiOver2 : 0f;
        Projectile.rotation = orbitAngle + visualOffset;
        Projectile.spriteDirection = player.direction;
        Vector2 offset = (orbitAngle - angleOffset).ToRotationVector2() * orbitRadius;
        Projectile.Center = player.Center + offset;
        Projectile.ai[0]++;
        int fireRate = 4;


        if (Projectile.ai[0] >= fireRate)
        {
            Projectile.ai[0] = 0;

            if (Main.myPlayer == Projectile.owner)
            {
                Vector2 shootVelocity = (last_angle + Projectile.ai[2]).ToRotationVector2() * 6f;
                last_angle += MathHelper.PiOver2;
                if (last_angle >= MathHelper.TwoPi)
                {
                    last_angle = 0;
                    Projectile.ai[2] += 0.25f;
                }
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), player.Center, shootVelocity, ProjectileID.CrystalLeafShot, Projectile.damage / 2, Projectile.knockBack * 0.5f, Projectile.owner);
            }
        }
    }
}