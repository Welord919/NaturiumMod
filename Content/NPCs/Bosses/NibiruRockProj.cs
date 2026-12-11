
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace NaturiumMod.Content.Projectiles
{
    public class NibiruRockProjectile : ModProjectile
    {
        private const int RockFrameCount = 6;
        private const int SlowDurationTicks = 120;

        public override string Texture =>
            $"Terraria/Images/Projectile_{ProjectileID.RockGolemRock}";

        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = RockFrameCount;
        }

        public override void SetDefaults()
        {
            Projectile.width = 22;
            Projectile.height = 22;

            Projectile.friendly = false;
            Projectile.hostile = true;
            Projectile.DamageType = DamageClass.Default;

            Projectile.penetrate = 1;
            Projectile.tileCollide = true;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 240;

            Projectile.scale = 1f;
        }

        public override void AI()
        {
            // Advance through all six sprite frames.
            Projectile.frameCounter++;

            if (Projectile.frameCounter >= 4)
            {
                Projectile.frameCounter = 0;
                Projectile.frame++;

                if (Projectile.frame >= RockFrameCount)
                    Projectile.frame = 0;
            }

            Projectile.rotation +=
                Projectile.velocity.X * 0.035f;

            // A subtle dust trail.
            if (Main.netMode != NetmodeID.Server &&
                Main.rand.NextBool(4))
            {
                int dustIndex = Dust.NewDust(
                    Projectile.position,
                    Projectile.width,
                    Projectile.height,
                    DustID.Smoke,
                    0f,
                    0f,
                    150,
                    new Color(100, 85, 75),
                    0.7f
                );

                Main.dust[dustIndex].noGravity = true;
            }
        }

        public override void OnHitPlayer(
            Player target,
            Player.HurtInfo info)
        {
            target.AddBuff(
                BuffID.Slow,
                SlowDurationTicks
            );
        }
    }
}
