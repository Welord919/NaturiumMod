using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace NaturiumMod.Content.Projectiles.Ranged;

public class GoddessArrowProj : ModProjectile
{
    public override string Texture =>
        "NaturiumMod/Assets/Projectiles/GoddessArrowProj";

    public override void SetDefaults()
    {
        Projectile.width = 12;
        Projectile.height = 12;
        Projectile.friendly = true;
        Projectile.DamageType = DamageClass.Ranged;
        Projectile.penetrate = 4;
        Projectile.timeLeft = 60;
        Projectile.extraUpdates = 1;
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

        // Light
        Lighting.AddLight(Projectile.Center, 0.6f, 0.6f, 1.2f);

        // Holy trail
        if (Main.rand.NextBool(3))
        {
            Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.HallowedTorch);
            d.noGravity = true;
            d.scale = 1.2f;
        }

        // Homing behavior
        float maxDetect = 350f;
        float homingSpeed = 0.25f;

        NPC target = null;
        float closest = maxDetect;

        foreach (NPC npc in Main.npc)
        {
            if (!npc.CanBeChasedBy() || npc.friendly)
            {
                continue;
            }

            float dist = Vector2.Distance(npc.Center, Projectile.Center);
            if (dist < closest)
            {
                closest = dist;
                target = npc;
            }
        }

        if (target != null)
        {
            Vector2 desired = Projectile.DirectionTo(target.Center) * 12f;
            Projectile.velocity = Vector2.Lerp(Projectile.velocity, desired, homingSpeed);
        }
    }

    public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
    {
        modifiers.DefenseEffectiveness *= 0f; // ignore defense
        modifiers.FlatBonusDamage += 10;
    }
}