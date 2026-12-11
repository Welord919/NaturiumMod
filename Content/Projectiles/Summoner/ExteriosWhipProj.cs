using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace NaturiumMod.Content.Projectiles.Summoner;

public class ExteriosWhipProj : ModProjectile
{
    public override string Texture => "NaturiumMod/Assets/Projectiles/ExteriosWhipProj";

    public override void SetStaticDefaults()
    {
        ProjectileID.Sets.IsAWhip[Type] = true;
    }

    public override void SetDefaults()
    {
        Projectile.DefaultToWhip();
    }

    private float Timer
    {
        get => Projectile.ai[0];
        set => Projectile.ai[0] = value;
    }

    private float ChargeTime
    {
        get => Projectile.ai[1];
        set => Projectile.ai[1] = value;
    }

    public override bool PreAI()
    {
        Player owner = Main.player[Projectile.owner];

        if (!owner.channel || ChargeTime >= 17)
        {
            return true;
        }

        if (++ChargeTime % 12 == 0)
        {
            Projectile.WhipSettings.Segments++;
        }

        Projectile.WhipSettings.RangeMultiplier += 0.1f;

        owner.itemAnimation = owner.itemAnimationMax;
        owner.itemTime = owner.itemTimeMax;

        return false;
    }

    public void OnHitNPC(NPC target)
    {
        Main.player[Projectile.owner].MinionAttackTargetNPC = target.whoAmI;
    }

    public override bool PreDraw(ref Color lightColor)
    {
        List<Vector2> points = new();
        Projectile.FillWhipControlPoints(Projectile, points);

        SpriteEffects flip = Projectile.spriteDirection < 0
            ? SpriteEffects.None
            : SpriteEffects.FlipHorizontally;

        Texture2D texture = TextureAssets.Projectile[Type].Value;

        Vector2 pos = points[0];

        for (int i = 0; i < points.Count - 1; i++)
        {
            // Default Terraria whip spritesheet layout.
            Rectangle frame = new Rectangle(0, 0, 10, 26);
            Vector2 origin = new Vector2(5f, 8f);

            float scale = 1f;

            if (i == points.Count - 2)
            {
                // Whip tip.
                frame.Y = 74;
                frame.Height = 18;

                Projectile.GetWhipSettings(
                    Projectile,
                    out float timeToFlyOut,
                    out int segments,
                    out float rangeMultiplier
                );

                float t = Timer / Math.Max(timeToFlyOut, 1f);

                scale = MathHelper.Lerp(
                    0.5f,
                    1.5f,
                    Utils.GetLerpValue(0.1f, 0.7f, t, true) *
                    Utils.GetLerpValue(0.9f, 0.7f, t, true)
                );
            }
            else if (i > 10)
            {
                // Outer whip segments.
                frame.Y = 58;
                frame.Height = 16;
            }
            else if (i > 5)
            {
                // Middle whip segments.
                frame.Y = 42;
                frame.Height = 16;
            }
            else if (i > 0)
            {
                // Inner whip segments.
                frame.Y = 26;
                frame.Height = 16;
            }

            Vector2 element = points[i];
            Vector2 diff = points[i + 1] - element;

            float rotation = diff.ToRotation() - MathHelper.PiOver2;

            Color color = Lighting.GetColor(
                element.ToTileCoordinates()
            );

            Main.EntitySpriteDraw(
                texture,
                pos - Main.screenPosition,
                frame,
                color,
                rotation,
                origin,
                scale,
                flip,
                0
            );

            pos += diff;
        }

        return false;
    }
}
