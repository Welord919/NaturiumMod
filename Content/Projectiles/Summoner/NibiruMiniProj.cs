using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ModLoader;

using NaturiumMod.Content.Items.Weapons;

namespace NaturiumMod.Content.Projectiles
{
    public class NibiruMiniProjectile : ModProjectile
    {
        public override string Texture =>
            "NaturiumMod/Assets/Projectiles/NibiruSummon";

        private const float MiniOrbitRadius = 38f;
        private const float MiniOrbitSpeed = 0.027f;

        private const float TargetRange = 900f;
        private const float RockSpeed = 12f;

        private const int AttackCooldown = 45;

        public override void SetDefaults()
        {
            Projectile.width = 40;
            Projectile.height = 40;
            Projectile.scale = 0.28f;

            Projectile.friendly = true;
            Projectile.hostile = false;

            Projectile.DamageType = DamageClass.Summon;
            Projectile.minion = true;
            Projectile.minionSlots = 1f;

            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;

            Projectile.timeLeft = 2;
            Projectile.netImportant = true;

            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 20;
        }

        public override void AI()
        {
            if (Projectile.owner < 0 ||
                Projectile.owner >= Main.maxPlayers)
            {
                Projectile.Kill();
                return;
            }

            Player player = Main.player[Projectile.owner];

            if (!player.active || player.dead)
            {
                Projectile.Kill();
                return;
            }

            // Do not recreate the buff; removing it dismisses the minis.
            int buffType = ModContent.BuffType<NibiruSummonBuff>();

            if (!player.HasBuff(buffType))
            {
                Projectile.Kill();
                return;
            }

            Projectile.timeLeft = 2;

            // The first AI parameter stores the parent projectile index.
            int parentIndex = (int)Projectile.ai[0];

            if (parentIndex < 0 ||
                parentIndex >= Main.maxProjectiles)
            {
                Projectile.Kill();
                return;
            }

            Projectile parent = Main.projectile[parentIndex];

            if (!parent.active ||
                parent.owner != Projectile.owner ||
                parent.type !=
                    ModContent.ProjectileType<NibiruSummonProjectile>())
            {
                Projectile.Kill();
                return;
            }

            // Count minis attached to this exact parent and find
            // this mini's position in the group.
            int orbitIndex = 0;
            int orbitCount = 0;

            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile other = Main.projectile[i];

                if (!other.active ||
                    other.owner != Projectile.owner ||
                    other.type != Type)
                {
                    continue;
                }

                if ((int)other.ai[0] != parentIndex)
                    continue;

                orbitCount++;

                if (other.identity < Projectile.identity)
                    orbitIndex++;
            }

            if (orbitCount < 1)
                orbitCount = 1;

            // Evenly distribute minis around the large Nibiru.
            float orbitAngle =
                -(float)Main.GameUpdateCount * MiniOrbitSpeed
                + MathHelper.TwoPi * orbitIndex / orbitCount;

            Vector2 orbitOffset = new Vector2(
                (float)Math.Cos(orbitAngle),
                (float)Math.Sin(orbitAngle)
            ) * MiniOrbitRadius;

            Projectile.Center = parent.Center + orbitOffset;

            Projectile.spriteDirection =
                orbitOffset.X >= 0f ? 1 : -1;

            // Attack cooldown.
            if (Projectile.localAI[0] > 0f)
                Projectile.localAI[0]--;

            if (Projectile.owner == Main.myPlayer &&
                Projectile.localAI[0] <= 0f)
            {
                NPC target = FindTarget(player);

                if (target != null)
                {
                    ShootRock(target);
                    Projectile.localAI[0] = AttackCooldown;
                }
            }
        }

        private NPC FindTarget(Player player)
        {
            float targetRangeSquared = TargetRange * TargetRange;

            // Prefer the player's designated minion target.
            int designatedTarget = player.MinionAttackTargetNPC;

            if (designatedTarget >= 0 &&
                designatedTarget < Main.maxNPCs)
            {
                NPC npc = Main.npc[designatedTarget];

                if (npc.active &&
                    npc.CanBeChasedBy() &&
                    Vector2.DistanceSquared(
                        Projectile.Center,
                        npc.Center
                    ) <= targetRangeSquared)
                {
                    return npc;
                }
            }

            NPC closestTarget = null;
            float closestDistanceSquared = targetRangeSquared;

            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC npc = Main.npc[i];

                if (!npc.active || !npc.CanBeChasedBy())
                    continue;

                float distanceSquared = Vector2.DistanceSquared(
                    Projectile.Center,
                    npc.Center
                );

                if (distanceSquared < closestDistanceSquared)
                {
                    closestDistanceSquared = distanceSquared;
                    closestTarget = npc;
                }
            }

            return closestTarget;
        }

        private void ShootRock(NPC target)
        {
            Vector2 direction =
                (target.Center - Projectile.Center)
                .SafeNormalize(Vector2.UnitY);

            Vector2 velocity = direction * RockSpeed;

            int rockIndex = Projectile.NewProjectile(
                Projectile.GetSource_FromAI(),
                Projectile.Center,
                velocity,
                ModContent.ProjectileType<NibiruSummonRockProjectile>(),
                Projectile.damage,
                Projectile.knockBack,
                Projectile.owner
            );

            if (rockIndex >= 0 &&
                rockIndex < Main.maxProjectiles)
            {
                Projectile rock = Main.projectile[rockIndex];

                rock.originalDamage = Projectile.originalDamage;
                rock.DamageType = DamageClass.Summon;
                rock.netUpdate = true;
            }
        }
    }
}