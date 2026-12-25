using NaturiumMod.Content.Helpers;
using NaturiumMod.Content.StatusEffects;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace NaturiumMod.Content.Projectiles;

public class SpearSharkHarpoonProjectile : ModProjectile
{
    public override string Texture =>
        "NaturiumMod/Assets/Items/Shark/SpearSharkHarpoonProj";

    public override void SetDefaults()
    {
        Projectile.width = 12;
        Projectile.height = 12;

        Projectile.aiStyle = ProjAIStyleID.Harpoon;
        AIType = ProjectileID.Harpoon;

        Projectile.friendly = true;
        Projectile.hostile = false;
        Projectile.penetrate = 3; // pierces 3 enemies
        Projectile.DamageType = DamageClass.Ranged;

        Projectile.ignoreWater = false;
        Projectile.tileCollide = true;
    }

    public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
    {
        target.AddBuff(ModContent.BuffType<BleedDebuff>(), GameTicks.FromSeconds(4));
    }

    public override void AI()
    {
        // Slight water‑trail effect
        if (Main.rand.NextBool(3))
        {
            Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Water);
            d.velocity *= 0.2f;
            d.scale = 1.1f;
        }
    }
}
