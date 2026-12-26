using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace NaturiumMod.Content.Projectiles;

public class LeodrakesManeProjectile : ModProjectile
{
    public override string Texture =>
        "NaturiumMod/Assets/Projectiles/LeodrakesManeProj";

    public override void SetDefaults()
    {
        Projectile.Size = new(20, 20);
        Projectile.aiStyle = ProjAIStyleID.Arrow;

        Projectile.friendly = true;
        Projectile.hostile = false;
        //Projectile.ArmorPenetration = 1;

        Projectile.DamageType = DamageClass.Generic;

        Projectile.penetrate = 1;
        Projectile.timeLeft = 200;

        Projectile.ignoreWater = true;
        Projectile.tileCollide = true;

        Projectile.extraUpdates = 1;
    }

    public override void AI()
    {
        float maximumDetectionRadius = 400f;
        float projectileSpeed = 2f;
        float trackingStrength = 0.05f;

        NPC closestNPC = FindClosestNPC(maximumDetectionRadius);
        if (closestNPC is null)
        {
            return;
        }

        // Calculate the direction to the target
        Vector2 direction = closestNPC.Center - Projectile.Center;
        direction.Normalize();
        direction *= projectileSpeed;

        // Adjust the projectile's velocity to home in on the target more gradually
        Projectile.velocity = Vector2.Lerp(Projectile.velocity, direction, trackingStrength);
    }

    private NPC FindClosestNPC(float maxDetectDistance)
    {
        NPC closestNPC = null;
        float sqrMaxDetectDistance = maxDetectDistance * maxDetectDistance;

        foreach (NPC npc in Main.npc)
        {
            if (!npc.CanBeChasedBy(this))
            {
                continue;
            }

            float sqrDistanceToNPC = Vector2.DistanceSquared(npc.Center, Projectile.Center);

            if (sqrDistanceToNPC < sqrMaxDetectDistance)
            {
                sqrMaxDetectDistance = sqrDistanceToNPC;
                closestNPC = npc;
            }
        }

        return closestNPC;
    }
}
