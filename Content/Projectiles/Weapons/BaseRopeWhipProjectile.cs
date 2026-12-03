using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System.Collections.Generic;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace TheSludgeMod.Content.Projectiles.Weapons;

public abstract class BaseRopeWhipProjectile : ModProjectile
{
    // Override in each whip projectile if its sprite lives elsewhere or uses a different name
    public override string Texture => $"{Mod.Name}/Content/Projectiles/Weapons/{Name}";

    protected virtual float WhipRangeMultiplier => 0.6f;
    protected virtual float DamageFalloffPerHit => 0.5f;

    private ref float Timer => ref Projectile.ai[0];

    public override void SetStaticDefaults() => ProjectileID.Sets.IsAWhip[Type] = true;

    public override void SetDefaults()
    {
        Projectile.DefaultToWhip();
        Projectile.WhipSettings.RangeMultiplier = WhipRangeMultiplier;
    }

    public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
    {
        Main.player[Projectile.owner].MinionAttackTargetNPC = target.whoAmI;
        Projectile.damage = (int)(Projectile.damage * DamageFalloffPerHit);
    }

    private void DrawLine(List<Vector2> controlPoints)
    {
        Texture2D texture = TextureAssets.FishingLine.Value;
        Rectangle frame = texture.Frame();
        Vector2 origin = new Vector2(frame.Width / 2f, 2f);
        Vector2 pos = controlPoints[0];

        for (int i = 0; i < controlPoints.Count - 1; i++)
        {
            Vector2 element = controlPoints[i];
            Vector2 diff = controlPoints[i + 1] - element;
            float rotation = diff.ToRotation() - MathHelper.PiOver2;
            Color color = Lighting.GetColor(element.ToTileCoordinates(), Color.White);
            Vector2 scale = new Vector2(1f, (diff.Length() + 2f) / frame.Height);
            Main.EntitySpriteDraw(texture, pos - Main.screenPosition, frame, color, rotation, origin, scale, SpriteEffects.None, 0f);
            pos += diff;
        }
    }

    public override bool PreDraw(Player player, ref Color lightColor)
    {
        List<Vector2> controlPoints = new List<Vector2>();
        Projectile.FillWhipControlPoints(Projectile, controlPoints);
        DrawLine(controlPoints);

        SpriteEffects flip = Projectile.spriteDirection < 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
        Texture2D texture = TextureAssets.Projectile[Type].Value;
        Vector2 pos = controlPoints[0];

        for (int i = 0; i < controlPoints.Count - 1; i++)
        {
            Rectangle frame = new Rectangle(0, 0, 10, 26);
            Vector2 origin = new Vector2(5f, 8f);
            float scale = 1f;

            if (i == controlPoints.Count - 2)
            {
                frame.Y = 74;
                frame.Height = 18;
                Projectile.GetWhipSettings(Projectile, out float timeToFlyOut, out int _, out float _);
                float t = Timer / timeToFlyOut;
                scale = MathHelper.Lerp(0.5f, 1.5f, Utils.GetLerpValue(0.1f, 0.7f, t, true) * Utils.GetLerpValue(0.9f, 0.7f, t, true));
            }
            else if (i > 10)
            {
                frame.Y = 58;
                frame.Height = 16;
            }
            else if (i > 5)
            {
                frame.Y = 42;
                frame.Height = 16;
            }
            else if (i > 0)
            {
                frame.Y = 26;
                frame.Height = 16;
            }

            Vector2 element = controlPoints[i];
            Vector2 diff = controlPoints[i + 1] - element;
            float rotation = diff.ToRotation() - MathHelper.PiOver2;
            Color color = Lighting.GetColor(element.ToTileCoordinates());
            Main.EntitySpriteDraw(texture, pos - Main.screenPosition, frame, color, rotation, origin, scale, flip, 0f);
            pos += diff;
        }

        return false;
    }
}