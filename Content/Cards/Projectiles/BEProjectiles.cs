using System;

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using NaturiumMod.Content.Helpers;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace NaturiumMod.Content.Cards.Projectiles
{
    // =============================================================
    // SHARED SEGMENTED BEAM RENDERER
    //
    // Regular beam:
    //   BEBeam1 = beginning
    //   BEBeam2 = repeatable middle slice, exactly 10 pixels wide
    //   BEBeam3 = ending
    //
    // Ultimate beam:
    //   BEUBeam1 = beginning
    //   BEUBeam2 = repeatable middle slice, exactly 10 pixels wide
    //   BEUBeam3 = ending
    //
    // All textures are drawn at their native pixel size.
    // Beam length and collision use the same calculated dimensions.
    // =============================================================

    internal static class BEBeamRenderer
    {
        public const int SliceWidth = 10;

        private const string NormalBeamFolder =
            "NaturiumMod/Assets/Items/Cards/Projectiles/";

        private const string UltimateBeamFolder =
            "NaturiumMod/Assets/Items/Cards/Projectiles/";

        private static Texture2D GetTexture(
            bool ultimate,
            int part)
        {
            string assetPath;

            if (ultimate)
            {
                assetPath =
                    UltimateBeamFolder + "BEUBeam" + part;
            }
            else
            {
                assetPath =
                    NormalBeamFolder + "BEBeam" + part;
            }

            return ModContent.Request<Texture2D>(
                assetPath
            ).Value;
        }

        // Total length includes both end textures.
        //
        // Example:
        // BeamLength = 30
        // Middle = 30 * 10 = 300 pixels
        // Total = beginning + 300 + ending
        public static int GetTotalLength(
            bool ultimate,
            int beamLength)
        {
            Texture2D beginning = GetTexture(ultimate, 1);
            Texture2D ending = GetTexture(ultimate, 3);

            int slices = Math.Max(0, beamLength);

            return beginning.Width
                + (slices * SliceWidth)
                + ending.Width;
        }

        // Use the largest texture height so the collision
        // thickness matches the beam's rendered dimensions.
        public static int GetThickness(bool ultimate)
        {
            Texture2D beginning = GetTexture(ultimate, 1);
            Texture2D middle = GetTexture(ultimate, 2);
            Texture2D ending = GetTexture(ultimate, 3);

            return Math.Max(
                beginning.Height,
                Math.Max(middle.Height, ending.Height)
            );
        }

        public static void Draw(
            bool ultimate,
            int beamLength,
            Vector2 beamStart,
            float rotation)
        {
            Texture2D beginning = GetTexture(ultimate, 1);
            Texture2D middle = GetTexture(ultimate, 2);
            Texture2D ending = GetTexture(ultimate, 3);

            Vector2 direction =
                rotation.ToRotationVector2();

            Vector2 screenStart =
                beamStart - Main.screenPosition;

            // -----------------------------------------------------
            // BEGINNING TEXTURE
            // -----------------------------------------------------

            Main.EntitySpriteDraw(
                beginning,
                screenStart,
                null,
                Color.White,
                rotation,
                new Vector2(
                    0f,
                    beginning.Height / 2f
                ),
                1f,
                SpriteEffects.None,
                0
            );

            // -----------------------------------------------------
            // REPEATING MIDDLE SLICES
            // -----------------------------------------------------

            int slices = Math.Max(0, beamLength);

            Rectangle middleSource = new Rectangle(
                0,
                0,
                SliceWidth,
                middle.Height
            );

            for (int i = 0; i < slices; i++)
            {
                int offset =
                    beginning.Width + i * SliceWidth;

                Vector2 sliceWorldPosition =
                    beamStart + direction * offset;

                Main.EntitySpriteDraw(
                    middle,
                    sliceWorldPosition - Main.screenPosition,
                    middleSource,
                    Color.White,
                    rotation,
                    new Vector2(
                        0f,
                        middle.Height / 2f
                    ),
                    1f,
                    SpriteEffects.None,
                    0
                );
            }

            // -----------------------------------------------------
            // ENDING TEXTURE
            // -----------------------------------------------------

            int endingOffset =
                beginning.Width + slices * SliceWidth;

            Vector2 endingWorldPosition =
                beamStart + direction * endingOffset;

            Main.EntitySpriteDraw(
                ending,
                endingWorldPosition - Main.screenPosition,
                null,
                Color.White,
                rotation,
                new Vector2(
                    0f,
                    ending.Height / 2f
                ),
                1f,
                SpriteEffects.None,
                0
            );
        }
    }


    // =============================================================
    // BLUE-EYES BURST STREAM
    //
    // Used by:
    //   BEWD
    //   BEWD Crystal variant
    //   BE Ultimate Dragon's three beams
    //
    // ai[0] = spread angle
    // ai[1] = initial firing direction
    // ai[2] = beam variant
    //
    //   0 = BEWD Card
    //   1 = BEWD Crystal
    //   2 = BE Ultimate Dragon
    // =============================================================

    public class BurstStream : ModProjectile
    {
        // CHANGE THIS TO CONTROL THE NUMBER OF MIDDLE SLICES.
        //
        // 30 = 300 pixels of middle beam.
        // The beginning and ending textures add their own widths.
        //
        // 200 = 2000 pixels of middle beam.

        public const int BeamLength = 200;

        public override string Texture =>
            "NaturiumMod/Assets/Projectiles/Blank";

        public override void SetDefaults()
        {
            Projectile.width =
                BEBeamRenderer.GetTotalLength(
                    false,
                    BeamLength
                );

            Projectile.height =
                BEBeamRenderer.GetThickness(false);

            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 60;

            Projectile.DamageType =
                ModContent.GetInstance<CardDamage>();

            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
        }

        public override void AI()
        {
            Player player = Main.player[Projectile.owner];

            Projectile.Center = player.Center;

            // Ultimate Dragon beams last an additional 30 ticks.
            // This does not change normal BEWD beam duration.
            if (Projectile.ai[2] == 2f &&
                Projectile.localAI[0] == 0f)
            {
                Projectile.timeLeft += 30;
                Projectile.localAI[0] = 1f;
            }

            // ai[2]:
            // 0 = BEWD Card
            // 1 = BEWD Crystal
            // 2 = BE Ultimate Dragon

            if (Projectile.ai[2] == 1f)
            {
                Projectile.DamageType = DamageClass.Magic;
            }
            else
            {
                Projectile.DamageType =
                    ModContent.GetInstance<CardDamage>();
            }

            float angleOffset = Projectile.ai[0];

            Vector2 finalDir;

            if (Projectile.localAI[1] == 0f)
            {
                // Preserve the initial direction and spread supplied
                // by DragonBurstCharge.
                finalDir =
                    Projectile.ai[1].ToRotationVector2();

                Projectile.localAI[1] = 1f;
            }
            else
            {
                // Continue tracking the cursor while preserving
                // the spread between multiple beams.
                Vector2 baseDir =
                    (Main.MouseWorld - player.Center)
                    .SafeNormalize(Vector2.UnitX);

                finalDir =
                    baseDir.RotatedBy(angleOffset);
            }

            Projectile.velocity = finalDir;
            Projectile.rotation = finalDir.ToRotation();

            Lighting.AddLight(
                Projectile.Center,
                0.3f,
                0.4f,
                1f
            );
        }

        public override void ModifyHitNPC(
            NPC target,
            ref NPC.HitModifiers modifiers)
        {
            Player player = Main.player[Projectile.owner];

            WeaponBoostPlayer modPlayer =
                player.GetModPlayer<WeaponBoostPlayer>();

            if (modPlayer.activeBoosts.TryGetValue(
                    "KaibaBoost",
                    out bool active) &&
                active)
            {
                modifiers.SourceDamage *= 1.10f;
            }
        }

        public override bool? Colliding(
            Rectangle projHitbox,
            Rectangle targetHitbox)
        {
            float collisionPoint = 0f;

            Vector2 direction =
                Projectile.velocity.SafeNormalize(
                    Vector2.UnitX
                );

            int beamLength =
                BEBeamRenderer.GetTotalLength(
                    false,
                    BeamLength
                );

            float beamThickness =
                BEBeamRenderer.GetThickness(false);

            // The collision endpoint is the actual rendered endpoint.
            return Collision.CheckAABBvLineCollision(
                targetHitbox.TopLeft(),
                targetHitbox.Size(),
                Projectile.Center,
                Projectile.Center + direction * beamLength,
                beamThickness,
                ref collisionPoint
            );
        }

        public override bool PreDraw(ref Color lightColor)
        {
            BEBeamRenderer.Draw(
                ultimate: false,
                beamLength: BeamLength,
                beamStart: Projectile.Center,
                rotation: Projectile.rotation
            );

            return false;
        }
    }


    // =============================================================
    // BLUE-EYES BURST CHARGE
    //
    // Charges before firing BurstStream.
    //
    // ai[0] = charge timer
    // ai[1] = beam spread angle
    // ai[2] = beam variant
    // =============================================================

    public class DragonBurstCharge : ModProjectile
    {
        public override string Texture =>
            "NaturiumMod/Assets/Projectiles/Blank";

        public override void SetDefaults()
        {
            Projectile.width = 40;
            Projectile.height = 40;

            Projectile.friendly = false;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 120;

            Projectile.DamageType =
                ModContent.GetInstance<CardDamage>();
        }

        public override void AI()
        {
            Player player = Main.player[Projectile.owner];

            Projectile.Center = player.Center;

            if (Projectile.ai[2] == 1f)
            {
                Projectile.DamageType = DamageClass.Magic;
            }
            else
            {
                Projectile.DamageType =
                    ModContent.GetInstance<CardDamage>();
            }

            if (Projectile.ai[0] == 0f)
            {
                SoundEngine.PlaySound(
                    SoundID.Roar with
                    {
                        Pitch = -0.4f,
                        Volume = 1.2f
                    },
                    Projectile.Center
                );
            }

            Projectile.ai[0]++;

            // Charge particles.
            for (int i = 0; i < 4; i++)
            {
                Dust dust = Dust.NewDustDirect(
                    Projectile.position,
                    Projectile.width,
                    Projectile.height,
                    DustID.BlueCrystalShard,
                    Main.rand.NextFloat(-3f, 3f),
                    Main.rand.NextFloat(-3f, 3f),
                    150,
                    Color.White,
                    1.8f
                );

                dust.noGravity = true;
            }

            Lighting.AddLight(
                Projectile.Center,
                0.3f,
                0.4f,
                1f
            );

            // Fire the beam after 60 ticks of charging.
            if (Projectile.ai[0] == 60f &&
                Main.myPlayer == Projectile.owner)
            {
                float angleOffset = Projectile.ai[1];

                Vector2 baseDir =
                    (Main.MouseWorld - player.Center)
                    .SafeNormalize(Vector2.UnitX);

                Vector2 finalDir =
                    baseDir.RotatedBy(angleOffset);

                Projectile.NewProjectile(
                    Projectile.GetSource_FromThis(),
                    player.Center,
                    finalDir,
                    ModContent.ProjectileType<BurstStream>(),
                    Projectile.damage,
                    Projectile.knockBack,
                    player.whoAmI,
                    ai0: angleOffset,
                    ai1: finalDir.ToRotation(),
                    ai2: Projectile.ai[2]
                );
            }
        }
    }


    // =============================================================
    // ULTIMATE BURST OVERLOAD CHARGE
    //
    // Fires after all three extended Ultimate Dragon beams finish.
    //
    // Charge:                  60 ticks
    // Triple-beam duration:    90 ticks
    // Safety gap:               3 ticks
    // Total before overload:  153 ticks
    // =============================================================

    public class UltimateBurstOverloadCharge : ModProjectile
    {
        private const int TripleChargeTicks = 60;
        private const int TripleBeamDurationTicks = 90;
        private const int DelayAfterTripleBeam = 3;

        private const int OverloadFireTick =
            TripleChargeTicks +
            TripleBeamDurationTicks +
            DelayAfterTripleBeam;

        public override string Texture =>
            "NaturiumMod/Assets/Projectiles/Blank";

        public override void SetDefaults()
        {
            Projectile.width = 40;
            Projectile.height = 40;

            Projectile.friendly = false;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 180;

            Projectile.DamageType =
                ModContent.GetInstance<CardDamage>();
        }

        public override void AI()
        {
            Player player = Main.player[Projectile.owner];

            if (!player.active || player.dead)
            {
                Projectile.Kill();
                return;
            }

            Projectile.Center = player.Center;
            Projectile.ai[0]++;

            // Charging sound.
            if (Projectile.ai[0] == 1f &&
                Main.myPlayer == Projectile.owner)
            {
                SoundEngine.PlaySound(
                    SoundID.Roar with
                    {
                        Pitch = -0.65f,
                        Volume = 1.2f
                    },
                    Projectile.Center
                );
            }

            // Purple-blue charging energy.
            for (int i = 0; i < 6; i++)
            {
                Dust dust = Dust.NewDustDirect(
                    Projectile.position,
                    Projectile.width,
                    Projectile.height,
                    DustID.BlueCrystalShard,
                    Main.rand.NextFloat(-4f, 4f),
                    Main.rand.NextFloat(-4f, 4f),
                    120,
                    Color.MediumPurple,
                    Main.rand.NextFloat(1.5f, 2.4f)
                );

                dust.noGravity = true;
            }

            Lighting.AddLight(
                Projectile.Center,
                0.4f,
                0.15f,
                0.8f
            );

            // Wait for all three extended beams to finish.
            if (Projectile.ai[0] < OverloadFireTick ||
                Main.myPlayer != Projectile.owner)
            {
                return;
            }

            Vector2 direction =
                (Main.MouseWorld - player.Center)
                .SafeNormalize(Vector2.UnitX);

            SoundEngine.PlaySound(
                SoundID.Item124 with
                {
                    Pitch = -0.2f,
                    Volume = 1f
                },
                player.Center
            );

            // Final energy burst.
            for (int i = 0; i < 36; i++)
            {
                float angle =
                    MathHelper.TwoPi * i / 36f;

                Vector2 dustVelocity =
                    angle.ToRotationVector2() *
                    Main.rand.NextFloat(2f, 8f);

                Dust dust = Dust.NewDustPerfect(
                    Projectile.Center,
                    DustID.PurpleTorch,
                    dustVelocity,
                    80,
                    Color.MediumPurple,
                    Main.rand.NextFloat(1.8f, 3f)
                );

                dust.noGravity = true;
            }

            Projectile.NewProjectile(
                Projectile.GetSource_FromThis(),
                player.Center,
                direction,
                ModContent.ProjectileType<
                    UltimateBurstOverloadStream>(),
                Projectile.damage,
                Projectile.knockBack,
                player.whoAmI,
                ai0: direction.ToRotation(),
                ai1: 0f,
                ai2: 0f
            );

            // Fire only once.
            Projectile.Kill();
        }
    }


    // =============================================================
    // ULTIMATE BURST OVERLOAD STREAM
    //
    // Uses BEUBeam1, BEUBeam2, and BEUBeam3.
    // Its length can be configured independently of BurstStream.
    // =============================================================

    public class UltimateBurstOverloadStream : ModProjectile
    {
        // CHANGE THIS TO CONTROL THE NUMBER OF MIDDLE SLICES.
        //
        // 30 = 300 pixels of middle beam, plus both end textures.
        // 250 = 2500 pixels of middle beam, plus both end textures.

        public const int BeamLength = 250;

        public override string Texture =>
            "NaturiumMod/Assets/Projectiles/Blank";

        public override void SetDefaults()
        {
            Projectile.width =
                BEBeamRenderer.GetTotalLength(
                    true,
                    BeamLength
                );

            Projectile.height =
                BEBeamRenderer.GetThickness(true);

            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 42;

            Projectile.DamageType =
                ModContent.GetInstance<CardDamage>();

            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 12;
        }

        public override void AI()
        {
            Player player = Main.player[Projectile.owner];

            if (!player.active || player.dead)
            {
                Projectile.Kill();
                return;
            }

            // The overload's direction locks when fired.
            Projectile.Center = player.Center;

            Projectile.velocity =
                Projectile.ai[0].ToRotationVector2();

            Projectile.rotation =
                Projectile.velocity.ToRotation();

            Lighting.AddLight(
                Projectile.Center,
                0.4f,
                0.15f,
                0.8f
            );

            // Purple energy along the beam.
            if (Main.rand.NextBool(2))
            {
                float distance =
                    Main.rand.NextFloat(
                        100f,
                        BEBeamRenderer.GetTotalLength(
                            true,
                            BeamLength
                        )
                    );

                Vector2 dustPosition =
                    Projectile.Center +
                    Projectile.velocity * distance;

                dustPosition +=
                    Main.rand.NextVector2Circular(
                        25f,
                        25f
                    );

                Dust dust = Dust.NewDustPerfect(
                    dustPosition,
                    DustID.PurpleTorch,
                    -Projectile.velocity *
                    Main.rand.NextFloat(1f, 5f),
                    80,
                    Color.MediumPurple,
                    Main.rand.NextFloat(1.5f, 2.5f)
                );

                dust.noGravity = true;
            }
        }

        public override void ModifyHitNPC(
            NPC target,
            ref NPC.HitModifiers modifiers)
        {
            Player player = Main.player[Projectile.owner];

            WeaponBoostPlayer boostPlayer =
                player.GetModPlayer<WeaponBoostPlayer>();

            // Preserve the 10% Kaiba Boost damage bonus.
            if (boostPlayer.activeBoosts.TryGetValue(
                    "KaibaBoost",
                    out bool active) &&
                active)
            {
                modifiers.SourceDamage *= 1.10f;
            }
        }

        public override bool? Colliding(
            Rectangle projHitbox,
            Rectangle targetHitbox)
        {
            float collisionPoint = 0f;

            Vector2 direction =
                Projectile.velocity.SafeNormalize(
                    Vector2.UnitX
                );

            int beamLength =
                BEBeamRenderer.GetTotalLength(
                    true,
                    BeamLength
                );

            float beamThickness =
                BEBeamRenderer.GetThickness(true);

            // Match collision to the full segmented beam.
            return Collision.CheckAABBvLineCollision(
                targetHitbox.TopLeft(),
                targetHitbox.Size(),
                Projectile.Center,
                Projectile.Center + direction * beamLength,
                beamThickness,
                ref collisionPoint
            );
        }

        public override bool PreDraw(ref Color lightColor)
        {
            // ai[0] already contains the correct firing angle
            // when the projectile is spawned. Using it directly
            // prevents the beam from pointing right for one frame.
            float beamRotation = Projectile.ai[0];

            BEBeamRenderer.Draw(
                ultimate: true,
                beamLength: BeamLength,
                beamStart: Projectile.Center,
                rotation: beamRotation
            );

            return false;
        }
    }
}