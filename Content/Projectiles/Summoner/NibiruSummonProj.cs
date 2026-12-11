using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ModLoader;

using NaturiumMod.Content.Items.Weapons;

namespace NaturiumMod.Content.Projectiles
{
    public class NibiruSummonProjectile : ModProjectile
    {
        public override string Texture =>
            "NaturiumMod/Assets/Projectiles/NibiruSummon";

        private const float OrbitRadius = 92f;
        private const float OrbitSpeed = 0.008f;
        private const float Smoothing = 0.35f;

        private const int MiniLimit = 4;

        private bool hasSplitForFourMinis;

        public override void SetDefaults()
        {
            Projectile.width = 64;
            Projectile.height = 64;
            Projectile.scale = 0.58f;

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
            Projectile.localNPCHitCooldown = 10;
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

            // Do not recreate the buff here.
            // Removing the buff must be able to dismiss the summon.
            int buffType = ModContent.BuffType<NibiruSummonBuff>();

            if (!player.HasBuff(buffType))
            {
                Projectile.Kill();
                return;
            }

            Projectile.timeLeft = 2;

            // Count all large Nibirus owned by this player.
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

                orbitCount++;

                // Stable ordering gives every large Nibiru
                // a different position around the circle.
                if (other.identity < Projectile.identity)
                    orbitIndex++;
            }

            if (orbitCount < 1)
                orbitCount = 1;

            // Two large Nibirus: opposite sides.
            // Three: triangle. Four: square. And so on.
            float orbitAngle =
                (float)Main.GameUpdateCount * OrbitSpeed
                + MathHelper.TwoPi * orbitIndex / orbitCount;

            Vector2 orbitOffset = new Vector2(
                (float)Math.Cos(orbitAngle),
                (float)Math.Sin(orbitAngle)
            ) * OrbitRadius;

            Vector2 targetPosition = player.Center + orbitOffset;

            // Keep the existing smooth movement.
            Projectile.Center = Vector2.Lerp(
                Projectile.Center,
                targetPosition,
                Smoothing
            );

            // Face according to the orbital position, not the player.
            Projectile.spriteDirection =
                orbitOffset.X >= 0f ? 1 : -1;

            TrySplitAfterFourMinis();
        }

        private void TrySplitAfterFourMinis()
        {
            // Only the owner creates the replacement projectile.
            if (Projectile.owner != Main.myPlayer)
                return;

            int miniType =
                ModContent.ProjectileType<NibiruMiniProjectile>();

            int miniCount = 0;
            Projectile newestMini = null;

            // Count only minis attached to this large Nibiru.
            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile other = Main.projectile[i];

                if (!other.active ||
                    other.owner != Projectile.owner ||
                    other.type != miniType)
                {
                    continue;
                }

                if ((int)other.ai[0] != Projectile.whoAmI)
                    continue;

                miniCount++;

                if (newestMini == null ||
                    other.identity > newestMini.identity)
                {
                    newestMini = other;
                }
            }

            // Unlock the split again once the group drops below four.
            if (miniCount < MiniLimit)
            {
                hasSplitForFourMinis = false;
                return;
            }

            if (hasSplitForFourMinis || newestMini == null)
                return;

            // Replace the fourth mini with another large Nibiru.
            int newIndex = Projectile.NewProjectile(
                Projectile.GetSource_FromAI(),
                newestMini.Center,
                Vector2.Zero,
                Type,
                Projectile.damage,
                Projectile.knockBack,
                Projectile.owner
            );

            if (newIndex < 0 ||
                newIndex >= Main.maxProjectiles)
            {
                return;
            }

            Projectile newMain = Main.projectile[newIndex];

            newMain.originalDamage =
                Projectile.originalDamage > 0
                    ? Projectile.originalDamage
                    : Projectile.damage;

            newMain.netUpdate = true;

            hasSplitForFourMinis = true;

            newestMini.Kill();

            Projectile.netUpdate = true;
        }
    }
}