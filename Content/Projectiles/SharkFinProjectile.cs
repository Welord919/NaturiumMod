using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace NaturiumMod.Content.Projectiles;

public class SharkFinProjectile : ModProjectile
{
    public override string Texture =>
        "NaturiumMod/Assets/Items/Shark/SharkFinProj";

    public override void SetDefaults()
    {
        Projectile.width = 10;
        Projectile.height = 10;

        Projectile.friendly = true;
        Projectile.hostile = false;
        Projectile.penetrate = 2;
        Projectile.DamageType = DamageClass.Ranged;

        Projectile.aiStyle = ProjAIStyleID.Arrow;
        AIType = ProjectileID.Bullet;

        Projectile.ignoreWater = false;
        Projectile.tileCollide = true;
    }

    public override void AI()
    {
        // Small water trail
        if (Main.rand.NextBool(4))
        {
            Dust dust = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Water);
            dust.velocity *= 0.2f;
        }
    }
}
