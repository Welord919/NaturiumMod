using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using NaturiumMod.Content.Crossmod.Cards;
using NaturiumMod.Content.Crossmod.Players;
using NaturiumMod.Content.Helpers;

using System;
using System.IO;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace NaturiumMod.Content.Projectiles.Cards
{
    public class SliferSkyDragonBeam : ModProjectile
    {
        private const float MaxChargeTicks = 180f;
        private const float MaxBeamLength = 1100f;

        private const float EndpointArcRange = 260f;
        private const float BeamArcRange = 135f;

        private const int MaxArcTargets = 6;
        private const int MaxPierce = 100;

        private const int BeamSliceWidth = 10;
        private const float BeamHitboxThickness = 32f;
        private const int NPCRehitCooldown = 10;

        private const int BlockFrameCount = 5;
        private const int BlockFrameDuration = 4;

        private const string BeamFolder =
            "NaturiumMod/Assets/Crossmod/";

        private readonly float[] laserScanSamples = new float[3];

        private readonly int[] arcTargetIds =
            new int[MaxArcTargets];

        private readonly float[] arcTargetDistances =
            new float[MaxArcTargets];

        private readonly bool[] countedNPCs =
            new bool[Main.maxNPCs];

        private int uniqueNPCsHit;

        private bool isWallBlocked;
        private int blockFrame;
        private int blockFrameTimer;

        private Texture2D BeamStart =>
            ModContent.Request<Texture2D>(
                BeamFolder + "SliferBeam1"
            ).Value;

        private Texture2D BeamMiddle =>
            ModContent.Request<Texture2D>(
                BeamFolder + "SliferBeam2"
            ).Value;

        private Texture2D BeamEnd =>
            ModContent.Request<Texture2D>(
                BeamFolder + "SliferBeam3"
            ).Value;

        private Texture2D BlockTexture =>
            ModContent.Request<Texture2D>(
                BeamFolder + "SliferWall"
            ).Value;

        public override string Texture =>
            "NaturiumMod/Assets/Projectiles/Blank";

        // =========================================================
        // DEFAULTS
        // =========================================================

        public override void SetDefaults()
        {
            Projectile.width = 8;
            Projectile.height = 8;

            Projectile.friendly = true;
            Projectile.hostile = false;

            // Distinct-target limit is managed manually.
            Projectile.penetrate = -1;

            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 2;

            Projectile.DamageType =
                ModContent.GetInstance<CardDamage>();

            // Re-hit each NPC every 10 ticks.
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown =
                NPCRehitCooldown;
        }

        public override bool ShouldUpdatePosition()
        {
            return false;
        }

        // =========================================================
        // BEAM GEOMETRY
        // =========================================================

        private Vector2 Direction =>
            Projectile.velocity.SafeNormalize(
                Vector2.UnitX
            );

        private float RequestedLength =>
            MathHelper.Clamp(
                Projectile.ai[0],
                0f,
                MaxBeamLength
            );

        private bool ShouldDrawEndingCap =>
            !isWallBlocked &&
            RequestedLength >= MaxBeamLength - 1f;

        private float GetRenderedLength()
        {
            float requested = RequestedLength;

            if (requested <= 0f)
                return 0f;

            bool drawEndingCap =
                ShouldDrawEndingCap;

            float middleLength = Math.Max(
                0f,
                requested -
                BeamStart.Width -
                (drawEndingCap ? BeamEnd.Width : 0f)
            );

            return Math.Min(
                requested,
                BeamStart.Width +
                middleLength +
                (drawEndingCap ? BeamEnd.Width : 0f)
            );
        }

        private float GetBeamThickness()
        {
            return BeamHitboxThickness;
        }

        private Vector2 GetBeamEnd()
        {
            return Projectile.Center +
                   Direction * GetRenderedLength();
        }

        // =========================================================
        // NETWORKING
        // =========================================================

        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.Write(isWallBlocked);
        }

        public override void ReceiveExtraAI(BinaryReader reader)
        {
            isWallBlocked = reader.ReadBoolean();
        }

        // =========================================================
        // AI
        // =========================================================

        public override void AI()
        {
            if (Projectile.owner < 0 ||
                Projectile.owner >= Main.maxPlayers)
            {
                Projectile.Kill();
                return;
            }

            Player player =
                Main.player[Projectile.owner];

            if (!player.active ||
                player.dead ||
                player.noItems ||
                player.CCed ||
                !player.channel ||
                player.HeldItem.type !=
                    ModContent.ItemType<SliferTheSkyDragon>())
            {
                Projectile.Kill();
                return;
            }

            // -----------------------------------------------------
            // CHARGE DRAIN
            //
            // Register a tick of active use on the owning client.
            // Sixty ticks consume one card charge. The card stores
            // the partial-second remainder between separate uses.
            // -----------------------------------------------------

            if (Projectile.owner == Main.myPlayer)
            {
                if (player.HeldItem.ModItem
                    is SliferTheSkyDragon slifer)
                {
                    int chargesBefore = slifer.ChargesLeft;

                    if (!slifer.RegisterUseTick())
                    {
                        Projectile.Kill();
                        return;
                    }

                    // Synchronize projectile state when a charge
                    // has been consumed.
                    if (slifer.ChargesLeft != chargesBefore)
                    {
                        Projectile.netUpdate = true;
                    }
                }
                else
                {
                    Projectile.Kill();
                    return;
                }
            }

            // -----------------------------------------------------
            // INITIAL CHARGE SOUND
            // -----------------------------------------------------

            if (Projectile.localAI[0] == 0f)
            {
                SoundEngine.PlaySound(
                    SoundID.Roar with
                    {
                        Pitch = -0.4f,
                        Volume = 1.2f
                    },
                    player.Center
                );

                Projectile.localAI[0] = 1f;
            }

            Projectile.timeLeft = 2;
            Projectile.Center = player.MountedCenter;

            player.heldProj = Projectile.whoAmI;
            player.itemTime = 2;
            player.itemAnimation = 2;

            // Charge for three seconds.
            if (Projectile.ai[1] < MaxChargeTicks)
            {
                Projectile.ai[1]++;

                if ((int)Projectile.ai[1] % 10 == 0)
                    Projectile.netUpdate = true;
            }

            float charge = GetCharge();

            SpawnChargeEffects(player, charge);

            // -----------------------------------------------------
            // AIM AND WALL SCAN
            // -----------------------------------------------------

            if (Projectile.owner == Main.myPlayer)
            {
                Vector2 start = player.MountedCenter;

                Vector2 toMouse =
                    Main.MouseWorld - start;

                Vector2 direction =
                    toMouse.SafeNormalize(Vector2.UnitX);

                float requestedLength =
                    MaxBeamLength;

                Collision.LaserScan(
                    start,
                    direction,
                    BeamHitboxThickness,
                    MaxBeamLength,
                    laserScanSamples
                );

                float scannedLength =
                    (
                        laserScanSamples[0] +
                        laserScanSamples[1] +
                        laserScanSamples[2]
                    ) / 3f;

                bool newWallBlocked =
                    scannedLength < MaxBeamLength - 1f;

                if (newWallBlocked)
                {
                    requestedLength = MathHelper.Clamp(
                        scannedLength,
                        0f,
                        MaxBeamLength
                    );
                }

                bool directionChanged =
                    Vector2.DistanceSquared(
                        Projectile.velocity,
                        direction
                    ) > 0.0025f;

                bool lengthChanged =
                    Math.Abs(
                        Projectile.ai[0] - requestedLength
                    ) > 16f;

                bool blockStateChanged =
                    isWallBlocked != newWallBlocked;

                Projectile.velocity = direction;
                Projectile.ai[0] = requestedLength;

                isWallBlocked = newWallBlocked;

                if (directionChanged ||
                    lengthChanged ||
                    blockStateChanged)
                {
                    Projectile.netUpdate = true;
                }
            }

            Projectile.velocity =
                Projectile.velocity.SafeNormalize(
                    Vector2.UnitX
                );

            player.ChangeDir(
                Projectile.velocity.X >= 0f ? 1 : -1
            );

            player.itemRotation =
                (Projectile.velocity * player.direction)
                .ToRotation();

            player.SetCompositeArmFront(
                true,
                Player.CompositeArmStretchAmount.Full,
                Projectile.velocity.ToRotation() -
                    MathHelper.PiOver2
            );

            // Damage increases to 2.5x at full charge.
            int baseDamage = Math.Max(
                1,
                (int)Projectile.ai[2]
            );

            Projectile.damage = Math.Max(
                1,
                (int)(
                    baseDamage *
                    (1f + 1.5f * charge)
                )
            );

            // Five-frame wall impact animation.
            if (isWallBlocked)
            {
                blockFrameTimer++;

                if (blockFrameTimer >= BlockFrameDuration)
                {
                    blockFrameTimer = 0;
                    blockFrame++;

                    if (blockFrame >= BlockFrameCount)
                        blockFrame = 0;
                }
            }
            else
            {
                blockFrame = 0;
                blockFrameTimer = 0;
            }

            Lighting.AddLight(
                player.MountedCenter,
                1f,
                0.75f,
                0.15f
            );
        }

        private float GetCharge()
        {
            return MathHelper.Clamp(
                Projectile.ai[1] / MaxChargeTicks,
                0f,
                1f
            );
        }

        private void SpawnChargeEffects(
            Player player,
            float charge)
        {
            int particleCount =
                charge >= 1f ? 3 : 4;

            for (int i = 0; i < particleCount; i++)
            {
                float angle =
                    Main.rand.NextFloat(
                        MathHelper.TwoPi
                    );

                float radius =
                    MathHelper.Lerp(
                        65f,
                        24f,
                        charge
                    );

                Vector2 offset =
                    angle.ToRotationVector2() * radius;

                Vector2 dustPosition =
                    player.MountedCenter + offset;

                Vector2 dustVelocity =
                    (-offset).SafeNormalize(Vector2.Zero) *
                    Main.rand.NextFloat(1f, 3f);

                int dustType = Main.rand.NextBool()
                    ? DustID.WhiteTorch
                    : DustID.YellowTorch;

                Dust dust = Dust.NewDustPerfect(
                    dustPosition,
                    dustType,
                    dustVelocity,
                    0,
                    Color.White,
                    1.2f + charge * 0.8f
                );

                dust.noGravity = true;
            }
        }

        // =========================================================
        // DAMAGE AND COLLISION
        // =========================================================

        public override bool? CanDamage()
        {
            return GetRenderedLength() > 5f;
        }

        public override bool? Colliding(
            Rectangle projHitbox,
            Rectangle targetHitbox)
        {
            Vector2 start =
                Projectile.Center;

            Vector2 end =
                GetBeamEnd();

            float collisionPoint = 0f;

            // Main beam: exactly 32 pixels thick.
            if (Collision.CheckAABBvLineCollision(
                targetHitbox.TopLeft(),
                targetHitbox.Size(),
                start,
                end,
                BeamHitboxThickness,
                ref collisionPoint))
            {
                return true;
            }

            // Endpoint lightning damage.
            if (IsSelectedArcTarget(
                targetHitbox,
                end,
                EndpointArcRange,
                false))
            {
                return true;
            }

            // Full-power beam arcs.
            if (GetCharge() >= 0.999f &&
                IsSelectedArcTarget(
                    targetHitbox,
                    start,
                    BeamArcRange,
                    true))
            {
                return true;
            }

            return false;
        }

        public override void OnHitNPC(
            NPC target,
            NPC.HitInfo hit,
            int damageDone)
        {
            int npcIndex = target.whoAmI;

            // Count each distinct NPC slot only once.
            if (npcIndex >= 0 &&
                npcIndex < countedNPCs.Length &&
                !countedNPCs[npcIndex])
            {
                countedNPCs[npcIndex] = true;
                uniqueNPCsHit++;

                if (uniqueNPCsHit >= MaxPierce)
                    Projectile.Kill();
            }

            // Fully charged Slifer applies Electrified.
            if (GetCharge() >= 0.999f)
            {
                target.AddBuff(
                    BuffID.Electrified,
                    90
                );
            }

            // Preserve Slifer's kill-speed effect.
            if (target.life <= 0 &&
                !target.friendly &&
                !target.townNPC &&
                target.lifeMax > 5 &&
                target.type != NPCID.TargetDummy)
            {
                Player player =
                    Main.player[Projectile.owner];

                if (player.active)
                {
                    player.GetModPlayer<SliferKillSpeedPlayer>()
                        .RegisterSliferKill();
                }
            }
        }

        // =========================================================
        // SEGMENTED BEAM DRAWING
        // =========================================================

        private void DrawSegmentedBeam(
            Vector2 start,
            float rotation)
        {
            Vector2 direction =
                rotation.ToRotationVector2();

            Vector2 screenStart =
                start - Main.screenPosition;

            float renderedLength =
                GetRenderedLength();

            if (renderedLength <= 0f)
                return;

            bool drawEndingCap =
                ShouldDrawEndingCap;

            float middleLength = Math.Max(
                0f,
                renderedLength -
                BeamStart.Width -
                (drawEndingCap ? BeamEnd.Width : 0f)
            );

            // Handle beams shorter than the beginning texture.
            if (renderedLength < BeamStart.Width)
            {
                float scaleX =
                    renderedLength / BeamStart.Width;

                Main.EntitySpriteDraw(
                    BeamStart,
                    screenStart,
                    null,
                    Color.White,
                    rotation,
                    new Vector2(
                        0f,
                        BeamStart.Height / 2f
                    ),
                    new Vector2(scaleX, 1f),
                    SpriteEffects.None,
                    0
                );

                return;
            }

            // Beginning.
            Main.EntitySpriteDraw(
                BeamStart,
                screenStart,
                null,
                Color.White,
                rotation,
                new Vector2(
                    0f,
                    BeamStart.Height / 2f
                ),
                1f,
                SpriteEffects.None,
                0
            );

            // Repeating middle slices.
            float drawnMiddleLength = 0f;

            while (drawnMiddleLength < middleLength)
            {
                int remainingPixels =
                    (int)Math.Floor(
                        middleLength - drawnMiddleLength
                    );

                int slicePixels = Math.Min(
                    BeamSliceWidth,
                    remainingPixels
                );

                if (slicePixels <= 0)
                    break;

                Rectangle source = new Rectangle(
                    0,
                    0,
                    slicePixels,
                    BeamMiddle.Height
                );

                Vector2 slicePosition =
                    start +
                    direction * (
                        BeamStart.Width +
                        drawnMiddleLength
                    );

                Main.EntitySpriteDraw(
                    BeamMiddle,
                    slicePosition - Main.screenPosition,
                    source,
                    Color.White,
                    rotation,
                    new Vector2(
                        0f,
                        BeamMiddle.Height / 2f
                    ),
                    1f,
                    SpriteEffects.None,
                    0
                );

                drawnMiddleLength += slicePixels;
            }

            // The ending cap is omitted when the beam hits a wall.
            if (drawEndingCap)
            {
                Vector2 endingPosition =
                    start +
                    direction * (
                        BeamStart.Width +
                        middleLength
                    );

                Main.EntitySpriteDraw(
                    BeamEnd,
                    endingPosition - Main.screenPosition,
                    null,
                    Color.White,
                    rotation,
                    new Vector2(
                        0f,
                        BeamEnd.Height / 2f
                    ),
                    1f,
                    SpriteEffects.None,
                    0
                );
            }
        }

        // =========================================================
        // FIVE-FRAME WALL IMPACT
        // =========================================================

        private void DrawBlockingAnimation(
            Vector2 impactPosition,
            float rotation)
        {
            if (!isWallBlocked)
                return;

            int frameHeight =
                BlockTexture.Height / BlockFrameCount;

            Rectangle source = new Rectangle(
                0,
                blockFrame * frameHeight,
                BlockTexture.Width,
                frameHeight
            );

            Main.EntitySpriteDraw(
                BlockTexture,
                impactPosition - Main.screenPosition,
                source,
                Color.White,
                rotation,
                new Vector2(
                    BlockTexture.Width / 2f,
                    frameHeight / 2f
                ),
                1f,
                SpriteEffects.None,
                0
            );
        }

        // =========================================================
        // LIGHTNING ARCS
        // =========================================================

        private void DrawEndpointArcs(
            Texture2D pixel,
            Vector2 endpoint)
        {
            FindArcTargets(
                endpoint,
                EndpointArcRange,
                false
            );

            for (int i = 0; i < MaxArcTargets; i++)
            {
                int id = arcTargetIds[i];

                if (id < 0 || id >= Main.maxNPCs)
                    continue;

                NPC npc = Main.npc[id];

                if (!IsValidArcTarget(npc))
                    continue;

                DrawLightningBolt(
                    pixel,
                    endpoint,
                    npc.Center,
                    6f,
                    8,
                    19f
                );
            }
        }

        private void DrawFullPowerBeamArcs(
            Texture2D pixel,
            Vector2 start)
        {
            FindArcTargets(
                start,
                BeamArcRange,
                true
            );

            Vector2 direction = Direction;

            for (int i = 0; i < MaxArcTargets; i++)
            {
                int id = arcTargetIds[i];

                if (id < 0 || id >= Main.maxNPCs)
                    continue;

                NPC npc = Main.npc[id];

                if (!IsValidArcTarget(npc))
                    continue;

                float projection = Vector2.Dot(
                    npc.Center - start,
                    direction
                );

                projection = MathHelper.Clamp(
                    projection,
                    0f,
                    GetRenderedLength()
                );

                Vector2 nearestBeamPoint =
                    start + direction * projection;

                DrawLightningBolt(
                    pixel,
                    nearestBeamPoint,
                    npc.Center,
                    7f,
                    8,
                    22f
                );
            }
        }

        private void DrawLightningBolt(
            Texture2D pixel,
            Vector2 start,
            Vector2 end,
            float width,
            int segments,
            float jaggedness)
        {
            Vector2 difference = end - start;
            float length = difference.Length();

            if (length < 2f)
                return;

            Vector2 direction = difference / length;

            Vector2 perpendicular = new Vector2(
                -direction.Y,
                direction.X
            );

            Vector2 previous = start;

            for (int i = 1; i <= segments; i++)
            {
                float progress =
                    i / (float)segments;

                Vector2 next = Vector2.Lerp(
                    start,
                    end,
                    progress
                );

                if (i < segments)
                {
                    next += perpendicular *
                        Main.rand.NextFloat(
                            -jaggedness,
                            jaggedness
                        );
                }

                DrawLine(
                    pixel,
                    previous,
                    next,
                    width,
                    new Color(255, 205, 0)
                );

                DrawLine(
                    pixel,
                    previous,
                    next,
                    width * 0.35f,
                    Color.White
                );

                previous = next;
            }
        }

        private static void DrawLine(
            Texture2D pixel,
            Vector2 start,
            Vector2 end,
            float width,
            Color color)
        {
            Vector2 difference = end - start;
            float length = difference.Length();

            if (length < 0.5f)
                return;

            Main.EntitySpriteDraw(
                pixel,
                start - Main.screenPosition,
                new Rectangle(0, 0, 1, 1),
                color,
                difference.ToRotation(),
                new Vector2(0f, 0.5f),
                new Vector2(length, width),
                SpriteEffects.None,
                0f
            );
        }

        // =========================================================
        // ARC TARGET SELECTION
        // =========================================================

        private bool IsSelectedArcTarget(
            Rectangle targetHitbox,
            Vector2 origin,
            float range,
            bool alongBeam)
        {
            NPC candidate = null;

            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC npc = Main.npc[i];

                if (npc.active &&
                    npc.Hitbox == targetHitbox)
                {
                    candidate = npc;
                    break;
                }
            }

            if (candidate == null ||
                !IsValidArcTarget(candidate))
            {
                return false;
            }

            FindArcTargets(
                origin,
                range,
                alongBeam
            );

            for (int i = 0; i < MaxArcTargets; i++)
            {
                if (arcTargetIds[i] == candidate.whoAmI)
                    return true;
            }

            return false;
        }

        private void FindArcTargets(
            Vector2 origin,
            float range,
            bool alongBeam)
        {
            for (int i = 0; i < MaxArcTargets; i++)
            {
                arcTargetIds[i] = -1;
                arcTargetDistances[i] = float.MaxValue;
            }

            float maxDistanceSquared =
                range * range;

            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC npc = Main.npc[i];

                if (!IsValidArcTarget(npc))
                    continue;

                float distanceSquared =
                    GetArcDistanceSquared(
                        npc.Center,
                        origin,
                        alongBeam
                    );

                if (distanceSquared >
                    maxDistanceSquared)
                {
                    continue;
                }

                for (int slot = 0;
                     slot < MaxArcTargets;
                     slot++)
                {
                    if (distanceSquared >=
                        arcTargetDistances[slot])
                    {
                        continue;
                    }

                    for (int shift = MaxArcTargets - 1;
                         shift > slot;
                         shift--)
                    {
                        arcTargetDistances[shift] =
                            arcTargetDistances[shift - 1];

                        arcTargetIds[shift] =
                            arcTargetIds[shift - 1];
                    }

                    arcTargetDistances[slot] =
                        distanceSquared;

                    arcTargetIds[slot] =
                        npc.whoAmI;

                    break;
                }
            }
        }

        private float GetArcDistanceSquared(
            Vector2 point,
            Vector2 origin,
            bool alongBeam)
        {
            if (!alongBeam)
            {
                return Vector2.DistanceSquared(
                    point,
                    origin
                );
            }

            Vector2 direction = Direction;
            float length = GetRenderedLength();

            Vector2 fromStart = point - origin;

            float projection = Vector2.Dot(
                fromStart,
                direction
            );

            if (projection < 0f ||
                projection > length)
            {
                return float.MaxValue;
            }

            Vector2 closestPoint =
                origin + direction * projection;

            return Vector2.DistanceSquared(
                point,
                closestPoint
            );
        }

        private static bool IsValidArcTarget(NPC npc)
        {
            return npc.active &&
                   !npc.friendly &&
                   !npc.townNPC &&
                   !npc.dontTakeDamage &&
                   npc.lifeMax > 5 &&
                   npc.type != NPCID.TargetDummy;
        }

        // =========================================================
        // DRAW
        // =========================================================

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D pixel =
                Terraria.GameContent.TextureAssets.MagicPixel.Value;

            float rotation = Direction.ToRotation();

            Vector2 start = Projectile.Center;
            Vector2 end = GetBeamEnd();

            DrawSegmentedBeam(
                start,
                rotation
            );

            // Keep endpoint arcs and full-power beam arcs.
            DrawEndpointArcs(
                pixel,
                end
            );

            if (GetCharge() >= 0.999f)
            {
                DrawFullPowerBeamArcs(
                    pixel,
                    start
                );
            }

            if (isWallBlocked)
            {
                Vector2 impactPosition =
                    start + Direction * RequestedLength;

                DrawBlockingAnimation(
                    impactPosition,
                    rotation
                );
            }

            return false;
        }

        // =========================================================
        // CARD CONSUMPTION
        // =========================================================

        public override void OnKill(int timeLeft)
        {
            if (Projectile.owner != Main.myPlayer)
                return;

            Player player =
                Main.player[Projectile.owner];

            if (!player.active)
                return;

            int sliferType =
                ModContent.ItemType<SliferTheSkyDragon>();

            foreach (Item item in player.inventory)
            {
                if (item.type != sliferType)
                    continue;

                if (item.ModItem is SliferTheSkyDragon slifer)
                {
                    slifer.FinishBeamUse(player);
                    break;
                }
            }
        }
    }
}