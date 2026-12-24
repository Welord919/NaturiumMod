using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace NaturiumMod.Content.Projectiles.Ranged;

public class GoddessJudgementProj : ModProjectile
{
    public override string Texture =>
        "NaturiumMod/Assets/Projectiles/GoddessJudgementProj";

    public override void SetDefaults()
    {
        Projectile.width = 20;
        Projectile.height = 20;
        Projectile.friendly = true;
        Projectile.DamageType = DamageClass.Ranged;
        Projectile.penetrate = 60;
        Projectile.timeLeft = 60;
        Projectile.extraUpdates = 2;
        Projectile.ignoreWater = true;
        Projectile.tileCollide = true;
    }

    public override void AI()
    {
        // Ensure projectile always faces its velocity
        if (Projectile.velocity.Length() > 0.1f)
        {
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
        }

        // Radiant light
        Lighting.AddLight(Projectile.Center, 1.4f, 1.1f, 0.6f);

        // Holy beam trail
        for (int i = 0; i < 2; i++)
        {
            Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.GoldFlame);
            d.noGravity = true;
            d.scale = 1.4f;
        }

        // Slight acceleration
        Projectile.velocity *= 1.02f;
    }

    public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
    {
        target.AddBuff(BuffID.Daybreak, 300);
        modifiers.DefenseEffectiveness *= 0f;
        modifiers.FlatBonusDamage += 20;
    }

    public override bool OnTileCollide(Vector2 oldVelocity)
    {
        for (int i = 0; i < 20; i++)
        {
            Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.GoldFlame);
            d.noGravity = true;
            d.scale = 1.6f;
        }
        return true;
    }
}