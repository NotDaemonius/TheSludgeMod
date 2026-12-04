using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace TheSludgeMod.Content.Projectiles.Weapons;

public class GungnirBullet : ModProjectile
{
    private bool hasBounced;

    public override void SetDefaults()
    {
        Projectile.width = 14;
        Projectile.height = 14;
        Projectile.aiStyle = ProjAIStyleID.Arrow;
        Projectile.friendly = true;
        Projectile.DamageType = DamageClass.Ranged;
        Projectile.penetrate = -1;
        Projectile.timeLeft = 600;
        Projectile.light = 0.5f;
        Projectile.ignoreWater = true;
        Projectile.tileCollide = true;

        Projectile.usesLocalNPCImmunity = true;
        Projectile.localNPCHitCooldown = 10;
    }

    public override bool PreDraw(Player player, ref Color lightColor)
    {
        Texture2D texture = Terraria.GameContent.TextureAssets.Item[ItemID.Gungnir].Value;
        float rotation = Projectile.rotation + MathHelper.ToRadians(-45f);
        Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, null, lightColor, rotation, texture.Size() / 2f, Projectile.scale, SpriteEffects.None, 0);
        return false;
    }

    public override void PostAI()
    {
        if (Projectile.velocity.LengthSquared() > 0.001f)
        {
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
        }

        Vector2 behindDir = -Vector2.Normalize(Projectile.velocity);
        Vector2 perp = new Vector2(-behindDir.Y, behindDir.X);
        float spread = 3f;

        for (int stream = 0; stream < 2; stream++)
        {
            float side = (stream == 0) ? -1f : 1f;
            Vector2 spawnOffset = perp * side * spread;
            int dust = Dust.NewDust(Projectile.Center + spawnOffset, 0, 0, DustID.HallowedTorch, behindDir.X * 2f + Projectile.velocity.X * 0.1f, behindDir.Y * 2f + Projectile.velocity.Y * 0.1f, 0, default, 1.2f);
            Main.dust[dust].noGravity = true;
            Main.dust[dust].noLight = false;
        }
    }

    public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
    {
        if (hasBounced)
        {
            return;
        }

        hasBounced = true;
        Vector2 oldVelocity = Projectile.velocity;

        Vector2 awayFromTarget = Projectile.Center - target.Center;
        if (awayFromTarget.LengthSquared() > 0.001f)
        {
            Projectile.velocity = Vector2.Normalize(awayFromTarget) * oldVelocity.Length();
        }
        else
        {
            Projectile.velocity = -oldVelocity;
        }

        Projectile.netUpdate = true;
        SoundEngine.PlaySound(SoundID.Item10, Projectile.position);
    }

    public override bool OnTileCollide(Vector2 oldVelocity)
    {
        if (hasBounced)
        {
            return true;
        }

        hasBounced = true;

        if (Math.Abs(Projectile.velocity.X - oldVelocity.X) > float.Epsilon)
        {
            Projectile.velocity.X = -oldVelocity.X;
        }
        else
        {
            Projectile.velocity.X = oldVelocity.X;
        }

        if (Math.Abs(Projectile.velocity.Y - oldVelocity.Y) > float.Epsilon)
        {
            Projectile.velocity.Y = -oldVelocity.Y;
        }
        else
        {
            Projectile.velocity.Y = oldVelocity.Y;
        }

        Projectile.netUpdate = true;
        SoundEngine.PlaySound(SoundID.Item10, Projectile.position);

        return false;
    }

    public override void OnKill(int timeLeft)
    {
        Vector2 impactVelocity = Projectile.oldVelocity;
        if (timeLeft > 0)
        {
            SoundEngine.PlaySound(SoundID.NPCHit3, Projectile.Center);
        }
        for (int i = 0; i < 20; i++)
        {
            int dust = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.HallowedWeapons, impactVelocity.X * -0.5f, impactVelocity.Y * -0.5f, 100, default, 1.5f);
            Main.dust[dust].noGravity = true;
        }
    }
}