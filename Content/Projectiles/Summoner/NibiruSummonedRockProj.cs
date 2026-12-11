
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace NaturiumMod.Content.Projectiles
{
    public class NibiruSummonRockProjectile : ModProjectile
    {
        private const int FrameCount = 6;

        public override string Texture =>
            $"Terraria/Images/Projectile_{ProjectileID.RockGolemRock}";

        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = FrameCount;
        }

        public override void SetDefaults()
        {
            Projectile.width = 15;
            Projectile.height = 15;

            Projectile.scale = 0.65f;

            Projectile.friendly = true;
            Projectile.hostile = false;

            Projectile.DamageType = DamageClass.Summon;

            Projectile.penetrate = 1;
            Projectile.tileCollide = true;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 180;

            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
        }

        public override void AI()
        {
            // Animate the rock frame by frame.
            Projectile.frameCounter++;

            if (Projectile.frameCounter >= 4)
            {
                Projectile.frameCounter = 0;
                Projectile.frame++;

                if (Projectile.frame >= FrameCount)
                    Projectile.frame = 0;
            }

            Projectile.rotation +=
                Projectile.velocity.X * 0.04f;

            if (Main.netMode != NetmodeID.Server &&
                Main.rand.NextBool(5))
            {
                int dustIndex = Dust.NewDust(
                    Projectile.position,
                    Projectile.width,
                    Projectile.height,
                    DustID.Smoke,
                    0f,
                    0.1f,
                    150,
                    new Color(100, 90, 80),
                    0.5f
                );

                Main.dust[dustIndex].noGravity = true;
            }
        }
    }
}
