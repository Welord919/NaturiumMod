using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using NaturiumMod.Content.BuffsDebuffs;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace NaturiumMod.Content.NPCs.MiniBosses
{
    public class SpikeProjectile : ModProjectile
    {
        public override string Texture =>
            "NaturiumMod/Assets/Projectiles/JasonsSpike";

        public override void SetDefaults()
        {
            Projectile.width = 28;
            Projectile.height = 18;

            Projectile.friendly = true;
            Projectile.hostile = false;

            Projectile.DamageType = DamageClass.Melee;

            Projectile.penetrate = 1;
            Projectile.tileCollide = true;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 240;

            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 20;
        }

        public override void AI()
        {
            // MODE 2: Harmless aiming indicator.
            if (Projectile.ai[0] == 2f)
            {
                UpdateAimingIndicator();
                return;
            }

            // Spawn a subtle puff of black smoke once at launch.
            // Modes 0 and 1 are actual player/Jason spear projectiles.
            if (Projectile.localAI[2] == 0f)
            {
                Projectile.localAI[2] = 1f;
                SpawnLaunchSmoke();
            }

            bool firedByJason = Projectile.ai[0] == 1f;

            Projectile.friendly = !firedByJason;
            Projectile.hostile = firedByJason;
            Projectile.tileCollide = true;

            if (Projectile.velocity.LengthSquared() > 0.001f)
            {
                Projectile.rotation = Projectile.velocity.ToRotation();

                // Used by PreDraw to choose the vertical flip.
                Projectile.spriteDirection =
                    Projectile.velocity.X >= 0f ? 1 : -1;
            }

            Lighting.AddLight(
                Projectile.Center,
                0.12f,
                0.035f,
                0.025f
            );
        }
        private void SpawnLaunchSmoke()
        {
            if (Main.netMode == NetmodeID.Server)
                return;

            Vector2 direction =
                Projectile.velocity.SafeNormalize(Vector2.UnitX);

            Vector2 backward = -direction * 0.55f;

            for (int i = 0; i < 5; i++)
            {
                Vector2 spread = new Vector2(
                    Main.rand.NextFloat(-0.35f, 0.35f),
                    Main.rand.NextFloat(-0.35f, 0.35f)
                );

                int dustIndex = Dust.NewDust(
                    Projectile.Center - new Vector2(3f, 3f),
                    6,
                    6,
                    DustID.Smoke,
                    backward.X + spread.X,
                    backward.Y + spread.Y,
                    130,
                    new Color(6, 6, 7),
                    Main.rand.NextFloat(0.45f, 0.7f)
                );

                Dust smoke = Main.dust[dustIndex];
                smoke.noGravity = true;
                smoke.fadeIn = 0.1f;
                smoke.velocity = backward + spread;
            }
        }

        private void UpdateAimingIndicator()
        {
            Player player = Main.player[Projectile.owner];

            // The aiming spear must never deal damage.
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.damage = 0;

            Projectile.tileCollide = false;
            Projectile.penetrate = -1;

            // Keep the indicator alive throughout charging.
            Projectile.timeLeft = 2;
            Projectile.velocity = Vector2.Zero;

            if (Projectile.owner != Main.myPlayer)
                return;

            if (!player.active ||
                player.dead ||
                player.HeldItem.type !=
                    ModContent.ItemType<SlashersMachete>())
            {
                Projectile.Kill();
                return;
            }

            // Aim toward the mouse.
            Vector2 aim = Main.MouseWorld - player.MountedCenter;

            if (aim.LengthSquared() < 0.001f)
                aim = new Vector2(player.direction, 0f);

            Vector2 direction = Vector2.Normalize(aim);

            // Position the spear in front of the player.
            Projectile.Center =
                player.MountedCenter + direction * 42f;

            Projectile.rotation = direction.ToRotation();

            Projectile.spriteDirection =
                direction.X >= 0f ? 1 : -1;

            float chargeProgress = MathHelper.Clamp(
                Projectile.ai[2],
                0f,
                1f
            );

            bool fullyCharged = Projectile.ai[1] >= 1f;

            Projectile.scale = fullyCharged
                ? 1.2f
                : MathHelper.Lerp(0.7f, 1.05f, chargeProgress);

            // One shared timer for the charging visual effects.
            Projectile.localAI[0]++;

            if (fullyCharged)
            {
                // Stronger glow once the spear is ready.
                Lighting.AddLight(
                    Projectile.Center,
                    0.85f,
                    0.12f,
                    0.035f
                );

                if (Projectile.localAI[0] % 4f == 0f)
                {
                    int dustIndex = Dust.NewDust(
                        Projectile.Center - new Vector2(4f, 4f),
                        8,
                        8,
                        DustID.Torch,
                        direction.X * 0.5f,
                        direction.Y * 0.5f,
                        80,
                        new Color(230, 45, 25),
                        0.9f
                    );

                    Main.dust[dustIndex].noGravity = true;
                }
            }
            else
            {
                // Subtle glow while the spear is materializing.
                Lighting.AddLight(
                    Projectile.Center,
                    0.18f,
                    0.045f,
                    0.025f
                );
            }

            // Black ethereal smoke gathering around the spear's tail.
            SpawnChargingEtherealSmoke(
                direction,
                chargeProgress,
                fullyCharged
            );
        }

        private void SpawnChargingEtherealSmoke(
            Vector2 direction,
            float chargeProgress,
            bool fullyCharged)
        {
            // Emit fewer particles during charging and more
            // frequently when the spear is fully charged.
            int emissionInterval = fullyCharged ? 3 : 5;

            if (Projectile.localAI[0] % emissionInterval != 0f)
                return;

            // Find the back of the actual spear texture rather than
            // putting the smoke in the middle of its hitbox.
            float spearLength =
                Terraria.GameContent.TextureAssets.Projectile[Type]
                .Value.Width * Projectile.scale;

            float backwardOffset = spearLength * 0.5f + 3f;

            Vector2 smokeCenter =
                Projectile.Center - direction * backwardOffset;

            Vector2 perpendicular =
                new Vector2(-direction.Y, direction.X);

            // The smoke thickens slightly when the charge completes.
            int particleCount = fullyCharged ? 2 : 1;

            for (int i = 0; i < particleCount; i++)
            {
                Vector2 sidewaysDrift =
                    perpendicular * Main.rand.NextFloat(-0.55f, 0.55f);

                Vector2 backwardDrift =
                    -direction * Main.rand.NextFloat(0.10f, 0.55f);

                Vector2 randomOffset = new Vector2(
                    Main.rand.NextFloat(-3f, 3f),
                    Main.rand.NextFloat(-3f, 3f)
                );

                float scale = MathHelper.Lerp(
                    0.45f,
                    0.85f,
                    chargeProgress
                ) * Main.rand.NextFloat(0.85f, 1.15f);

                int dustIndex = Dust.NewDust(
                    smokeCenter + randomOffset - new Vector2(4f, 4f),
                    8,
                    8,
                    DustID.Smoke,
                    0f,
                    0f,
                    125,
                    new Color(9, 5, 14),
                    scale
                );

                Dust smoke = Main.dust[dustIndex];

                smoke.noGravity = true;
                smoke.fadeIn = 0.1f;
                smoke.velocity = backwardDrift + sidewaysDrift;
            }
        }

        public override bool? CanDamage()
        {
            // The aiming indicator is always harmless.
            if (Projectile.ai[0] == 2f)
                return false;

            return null;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            // Do not display another player's aiming indicator.
            if (Projectile.ai[0] == 2f &&
                Projectile.owner != Main.myPlayer)
            {
                return false;
            }

            Texture2D texture = TextureAssets.Projectile[Type].Value;

            SpriteEffects effects =
                Projectile.spriteDirection == -1
                    ? SpriteEffects.FlipVertically
                    : SpriteEffects.None;

            Vector2 origin = new Vector2(
                texture.Width * 0.5f,
                texture.Height * 0.5f
            );

            Main.EntitySpriteDraw(
                texture,
                Projectile.Center - Main.screenPosition,
                null,
                Projectile.GetAlpha(lightColor),
                Projectile.rotation,
                origin,
                Projectile.scale,
                effects,
                0f
            );

            return false;
        }
        public override void OnHitNPC(
        NPC target,
        NPC.HitInfo hit,
        int damageDone)
        {
            // 50% chance to inflict bleed when the spike hits.
            if (Main.rand.NextBool(2))
            {
                ApplyBleed(target);
            }
        }

        private void ApplyBleed(NPC target)
        {
            target.AddBuff(
                ModContent.BuffType<BleedDebuff>(),
                300
            );

            var g = target.GetGlobalNPC<BleedDebuffNPC>();
            g.hasBleed = true;
        }
    }
}