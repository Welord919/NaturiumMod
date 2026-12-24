using Microsoft.Xna.Framework;
using NaturiumMod.Content.StatusEffects;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace NaturiumMod.Content.Projectiles.Ranged;

public class DecayArrowProj : ModProjectile
{
    public override string Texture => "NaturiumMod/Assets/Projectiles/DecayArrowProj";

    public override void SetDefaults()
    {
        Projectile.width = 10;
        Projectile.height = 10;
        Projectile.aiStyle = ProjAIStyleID.Arrow;
        Projectile.friendly = true;
        Projectile.DamageType = DamageClass.Ranged;
        Projectile.penetrate = 1;
        Projectile.timeLeft = 600;
    }

    public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
    {
        target.AddBuff(ModContent.BuffType<DecayEffect>(), 180);
    }

    public override void OnKill(int timeLeft)
    {
        // ALWAYS spawn fog (this is the version that worked)
        Projectile.NewProjectile(
            Projectile.GetSource_Death(),
            Projectile.Center,
            Vector2.Zero,
            ModContent.ProjectileType<DecayFog>(),
            0,
            0f,
            Projectile.owner
        );

        // Dust burst
        for (int i = 0; i < 20; i++)
        {
            int dust = Dust.NewDust(
                Projectile.position,
                Projectile.width,
                Projectile.height,
                DustID.Poisoned,
                Main.rand.NextFloat(-2, 2),
                Main.rand.NextFloat(-2, 2),
                150,
                default,
                1.4f
            );
            Main.dust[dust].noGravity = true;
        }
    }
}