using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace NaturiumMod.Content.Projectiles.Melee;

public class ApophisProj : ModProjectile
{
    public override string Texture =>
        "NaturiumMod/Assets/Projectiles/ApophisProj";

    public override void SetDefaults()
    {
        Projectile.width = 14;
        Projectile.height = 14;
        Main.projFrames[Projectile.type] = 4;

        Projectile.aiStyle = 0;
        Projectile.friendly = true;
        Projectile.DamageType = DamageClass.Generic;

        Projectile.penetrate = 1;
        Projectile.timeLeft = 120;

        Projectile.ignoreWater = true;
        Projectile.tileCollide = false;

        Projectile.light = 0.5f;
        Projectile.extraUpdates = 1;

        Projectile.alpha = 50;
    }

    public override void OnSpawn(IEntitySource source)
    {
        Projectile.damage = Projectile.originalDamage;
    }

    public override void AI()
    {
        Projectile.velocity *= 0.99f;

        Projectile.frameCounter++;
        if (Projectile.frameCounter >= 10)
        {
            Projectile.frameCounter = 0;
            Projectile.frame++;
            if (Projectile.frame >= Main.projFrames[Projectile.type])
            {
                Projectile.frame = 0;
            }
        }

        Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.ToRadians(90f);

        Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.PurpleTorch);
        d.noGravity = true;
        d.scale = 0.5f;
        d.velocity *= 0.2f;
    }
}