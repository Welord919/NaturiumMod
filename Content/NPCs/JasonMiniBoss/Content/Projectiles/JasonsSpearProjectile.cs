using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace NaturiumMod.Content.Projectiles
{
    /// <summary>
    /// Jason's hostile spear projectile.
    /// Required texture: Assets/Projectiles/JasonsSpear.png.
    /// </summary>
    public class JasonsSpearProjectile : ModProjectile
    {
        public override string Texture => "NaturiumMod/Assets/Items/Weapons/JasonsSpike";

        public override void SetDefaults()
        {
            Projectile.width = 38;
            Projectile.height = 12;
            Projectile.hostile = true;
            Projectile.friendly = false;
            Projectile.tileCollide = true;
            Projectile.ignoreWater = true;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 180;
            Projectile.aiStyle = 0;
        }

        public override void AI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation();

            if (Main.rand.NextBool(3))
            {
                int dustIndex = Dust.NewDust(
                    Projectile.position,
                    Projectile.width,
                    Projectile.height,
                    DustID.Smoke,
                    -Projectile.velocity.X * 0.08f,
                    -Projectile.velocity.Y * 0.08f,
                    100,
                    new Color(35, 30, 36),
                    0.8f
                );
                Main.dust[dustIndex].noGravity = true;
            }
        }
    }
}
