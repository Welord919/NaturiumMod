using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using System;
using System.Collections.Generic;

using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace NaturiumMod.Content.Projectiles.Summoner
{
    public class RoseWhipProj : ModProjectile
    {
        public override string Texture =>
            "NaturiumMod/Assets/Projectiles/RoseWhipProj";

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

            if (!owner.channel || ChargeTime >= 30)
                return true;

            if (++ChargeTime % 12 == 0)
            {
                Projectile.WhipSettings.Segments++;
            }

            Projectile.WhipSettings.RangeMultiplier += 1f / 30f;

            owner.itemAnimation = owner.itemAnimationMax;
            owner.itemTime = owner.itemTimeMax;

            return false;
        }

        public override void OnHitNPC(
            NPC target,
            NPC.HitInfo hit,
            int damageDone)
        {
            target.AddBuff(BuffID.Poisoned, 300);

            Main.player[Projectile.owner].MinionAttackTargetNPC =
                target.whoAmI;
        }

        // --------------------------------------------------
        // DARK GREEN PLANT CONNECTING LINE
        // --------------------------------------------------

        private void DrawPlantLine(List<Vector2> points)
        {
            Texture2D pixel = TextureAssets.MagicPixel.Value;

            Rectangle source = new Rectangle(0, 0, 1, 1);

            Vector2 origin = new Vector2(0.5f, 0.5f);

            for (int i = 0; i < points.Count - 1; i++)
            {
                Vector2 start = points[i];
                Vector2 end = points[i + 1];

                Vector2 difference = end - start;

                float length = difference.Length();

                if (length <= 0.01f)
                    continue;

                float rotation =
                    difference.ToRotation() - MathHelper.PiOver2;

                Color color = Lighting.GetColor(
                    start.ToTileCoordinates(),
                    new Color(38, 85, 35)
                );

                Main.EntitySpriteDraw(
                    pixel,
                    (start + end) * 0.5f - Main.screenPosition,
                    source,
                    color,
                    rotation,
                    origin,
                    new Vector2(2.5f, length),
                    SpriteEffects.None,
                    0
                );
            }
        }

        // --------------------------------------------------
        // WHIP DRAWING - SAME LAYOUT AS ICE BARRIER WHIP
        // --------------------------------------------------

        public override bool PreDraw(ref Color lightColor)
        {
            List<Vector2> points = new List<Vector2>();

            Projectile.FillWhipControlPoints(
                Projectile,
                points
            );

            if (points.Count < 2)
                return false;

            SpriteEffects flip = Projectile.spriteDirection < 0
                ? SpriteEffects.None
                : SpriteEffects.FlipHorizontally;

            Texture2D texture = TextureAssets.Projectile[Type].Value;

            // Match the Ice Barrier whip's vertical orientation.
            flip |= SpriteEffects.FlipVertically;

            // Draw the dark green plant connector behind the PNG.
            DrawPlantLine(points);

            const int textureWidth = 14;

            Vector2 position = points[0];

            // --------------------------------------------------
            // HANDLE
            // --------------------------------------------------

            Rectangle handleFrame = new Rectangle(
                0,
                102,
                textureWidth,
                22
            );

            Vector2 handleOrigin = new Vector2(7f, 10f);

            Vector2 handleDirection =
                points[1] - points[0];

            float handleRotation =
                handleDirection.ToRotation() - MathHelper.PiOver2;

            Color handleColor = Lighting.GetColor(
                points[0].ToTileCoordinates()
            );

            Main.EntitySpriteDraw(
                texture,
                position - Main.screenPosition,
                handleFrame,
                handleColor,
                handleRotation,
                handleOrigin,
                1f,
                flip,
                0
            );

            // --------------------------------------------------
            // THREE WHIP SECTIONS
            // --------------------------------------------------

            int chainCount = points.Count - 2;

            for (int i = 1; i < points.Count - 1; i++)
            {
                int chainIndex = i - 1;

                float progress =
                    (chainIndex + 0.5f) / chainCount;

                Rectangle frame;

                // Closest to the handle.
                if (progress < 1f / 3f)
                {
                    frame = new Rectangle(
                        0, 76, textureWidth, 26
                    );
                }
                // Middle section.
                else if (progress < 2f / 3f)
                {
                    frame = new Rectangle(
                        0, 50, textureWidth, 26
                    );
                }
                // Closest to the tip.
                else
                {
                    frame = new Rectangle(
                        0, 24, textureWidth, 26
                    );
                }

                Vector2 element = points[i];

                Vector2 diff =
                    points[i + 1] - points[i];

                float rotation =
                    diff.ToRotation() - MathHelper.PiOver2;

                Color color = Lighting.GetColor(
                    element.ToTileCoordinates()
                );

                Vector2 origin = new Vector2(7f, 13f);

                Main.EntitySpriteDraw(
                    texture,
                    element - Main.screenPosition,
                    frame,
                    color,
                    rotation,
                    origin,
                    1f,
                    flip,
                    0
                );
            }

            // --------------------------------------------------
            // WHIP TIP
            // --------------------------------------------------

            int last = points.Count - 1;

            Rectangle tipFrame = new Rectangle(
                0,
                0,
                textureWidth,
                24
            );

            Vector2 tipOrigin = new Vector2(7f, 23f);

            Vector2 tipDirection =
                points[last] - points[last - 1];

            float tipRotation =
                tipDirection.ToRotation() - MathHelper.PiOver2;

            Color tipColor = Lighting.GetColor(
                points[last].ToTileCoordinates()
            );

            Main.EntitySpriteDraw(
                texture,
                points[last] - Main.screenPosition,
                tipFrame,
                tipColor,
                tipRotation,
                tipOrigin,
                1f,
                flip,
                0
            );

            return false;
        }
    }
}