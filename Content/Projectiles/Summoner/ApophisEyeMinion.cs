using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using NaturiumMod.Content.Projectiles.Melee;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace NaturiumMod.Content.Projectiles.Summoner;

public class ApophisEyeMinion : ModProjectile
{
    public override string Texture =>
        "NaturiumMod/Assets/Items/Millennium/ApophisEye";

    public override void SetStaticDefaults()
    {
        ProjectileID.Sets.MinionSacrificable[Type] = true;
        ProjectileID.Sets.MinionTargettingFeature[Type] = true;
    }

    public override void SetDefaults()
    {
        Projectile.width = 22;
        Projectile.height = 22;

        Projectile.friendly = true;
        Projectile.minion = true;
        Projectile.minionSlots = 1f;

        Projectile.tileCollide = false;
        Projectile.penetrate = -1;
        Projectile.timeLeft = 18000;

        Projectile.DamageType = DamageClass.Summon;
    }

    public override void AI()
    {
        Player player = Main.player[Projectile.owner];

        // If the player lost the buff, remove the minion
        if (!player.HasBuff(ModContent.BuffType<ApophisEyeBuff>()))
        {
            Projectile.Kill();
            return;
        }

        // Keep alive
        Projectile.timeLeft = 2;

        // --- Orbit configuration ---
        const float baseOrbitRadius = 70f;      // base distance from player
        const float rotationSpeed = 0.01f;      // radians per tick (slow)
        const float smoothing = 0.35f;          // how quickly the eye moves to its target position (0-1)

        // Gather all active ApophisEyeMinion projectiles owned by this player
        List<int> owned = [];
        for (int i = 0; i < Main.maxProjectiles; i++)
        {
            Projectile p = Main.projectile[i];
            if (p.active && p.owner == Projectile.owner && p.type == Projectile.type)
            {
                owned.Add(p.whoAmI);
            }
        }

        // Ensure stable ordering by sorting by whoAmI (projectile index)
        owned.Sort();

        // Find this projectile's index among the owned eyes
        int count = owned.Count;
        int myIndex = owned.IndexOf(Projectile.whoAmI);
        if (myIndex < 0) myIndex = 0; // fallback (shouldn't happen)

        // Compute step and global rotation
        float step = (count > 0) ? MathHelper.TwoPi / count : MathHelper.TwoPi;
        float globalRotation = Main.GameUpdateCount * rotationSpeed;

        // Final angle for this eye (equally spaced + global rotation)
        float angle = globalRotation + myIndex * step;

        // Target position around the player
        Vector2 targetOffset = baseOrbitRadius * new Vector2((float)Math.Cos(angle), (float)Math.Sin(angle));
        Vector2 targetPos = player.Center + targetOffset;

        // Smoothly move the projectile toward the target position to avoid snapping
        Projectile.Center = Vector2.Lerp(Projectile.Center, targetPos, smoothing);

        // Face direction (optional)
        Projectile.rotation = (targetPos - Projectile.Center).ToRotation();

        // --- Targeting and firing (unchanged behavior, just cleaned) ---
        NPC target = FindTarget(player, 550f);
        if (target != null)
        {
            FireAtTarget(player, target);
        }
    }

    private NPC FindTarget(Player player, float range)
    {
        NPC closest = null;
        float dist = range;

        foreach (NPC npc in Main.ActiveNPCs)
        {
            if (!npc.CanBeChasedBy())
            {
                continue;
            }

            float distanceFromNpcCenter = Vector2.Distance(player.Center, npc.Center);
            if (distanceFromNpcCenter < dist)
            {
                dist = distanceFromNpcCenter;
                closest = npc;
            }
        }

        return closest;
    }

    private void FireAtTarget(Player player, NPC target)
    {
        if (Projectile.localAI[0] > 0)
        {
            Projectile.localAI[0]--;
            return;
        }

        // Faster fire rate when player is low on life
        Projectile.localAI[0] = player.statLife < player.statLifeMax2 / 2 ? 15 : 30;

        Vector2 direction = (target.Center - Projectile.Center).SafeNormalize(Vector2.UnitX) * 12f;

        Projectile.NewProjectile(
            Projectile.GetSource_FromThis(),
            Projectile.Center,
            direction,
            ModContent.ProjectileType<ApophisProjPlus>(),
            Projectile.damage,
            0f,
            player.whoAmI
        );
    }
}