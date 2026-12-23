using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;

namespace NaturiumMod.Content.NPCs;

/// <summary>The base class for head segment NPCs of Worm enemies.</summary>
public abstract class WormHead : Worm
{
    public sealed override WormSegmentType SegmentType =>
        WormSegmentType.Head;

    /// <summary>
    /// The NPCID or ModContent.NPCType for the body segment NPCs.<br/>
    /// This property is only used if <see cref="HasCustomBodySegments"/> returns <see langword="false"/>.
    /// </summary>
    public abstract int BodyType { get; }

    /// <summary>
    /// The NPCID or ModContent.NPCType for the tail segment NPC.<br/>
    /// This property is only used if <see cref="HasCustomBodySegments"/> returns <see langword="false"/>.
    /// </summary>
    public abstract int TailType { get; }

    /// <summary>The minimum amount of segments expected, including the head and tail segments.</summary>
    public int MinSegmentLength { get; set; }

    /// <summary>The maximum amount of segments expected, including the head and tail segments.</summary>
    public int MaxSegmentLength { get; set; }

    /// <summary>Whether the NPC ignores tile collision when attempting to "dig" through tiles, like how Wyverns work.</summary>
    public bool CanFly { get; set; }

    /// <summary>
    /// The maximum distance in <b>pixels</b> within which the NPC will use tile collision, if <see cref="CanFly"/> returns <see langword="false"/>.<br/>
    /// Defaults to 1000 pixels, which is equivalent to 62.5 tiles.
    /// </summary>
    public virtual int MaxDistanceForUsingTileCollision => 1000;

    /// <summary>Whether the NPC uses.</summary>
    public virtual bool HasCustomBodySegments => false;

    /// <summary>If not <see langword="null"/>, this NPC will target the given world position instead of its player target.</summary>
    public Vector2? ForcedTargetPosition { get; set; }

    /// <summary>
    /// Override this method to use custom body-spawning code.<br/>
    /// This method only runs if <see cref="HasCustomBodySegments"/> returns <see langword="true"/>.
    /// </summary>
    /// <param name="segmentCount">How many body segments are expected to be spawned</param>
    /// <returns>The whoAmI of the most-recently spawned NPC, which is the result of calling <see cref="NPC.NewNPC(IEntitySource, int, int, int, int, float, float, float, float, int)"/></returns>
    public virtual int SpawnBodySegments(int segmentCount) =>
        NPC.whoAmI; // Defaults to returning this NPC's whoAmI, since the tail segment uses the return value as its "following" NPC index.

    /// <summary>Spawns a body or tail segment of the worm.</summary>
    /// <param name="source">The spawn source</param>
    /// <param name="type">The ID of the segment NPC to spawn</param>
    /// <param name="latestNPC">The whoAmI of the most-recently spawned segment NPC in the worm, including the head</param>
    /// <returns></returns>
    protected int SpawnSegment(IEntitySource source, int type, int latestNPC)
    {
        // We spawn a new NPC, setting latestNPC to the newer NPC, whilst also using that same variable
        // to set the parent of this new NPC. The parent of the new NPC (may it be a tail or body part)
        // will determine the movement of this new NPC.
        // Under there, we also set the realLife value of the new NPC, because of what is explained above.
        int oldLatest = latestNPC;
        latestNPC = NPC.NewNPC(source, (int)NPC.Center.X, (int)NPC.Center.Y, type, NPC.whoAmI, 0, latestNPC);

        Main.npc[oldLatest].ai[0] = latestNPC;

        NPC latest = Main.npc[latestNPC];
        // NPC.realLife is the whoAmI of the NPC that the spawned NPC will share its health with
        latest.realLife = NPC.whoAmI;

        return latestNPC;
    }

    private bool IsSegmentOfThisWorm(NPC npc) =>
        (npc.type == Type || npc.type == BodyType || npc.type == TailType) && npc.realLife == NPC.whoAmI;

    private void HeadAI_SpawnSegments()
    {
        if (Main.netMode == NetmodeID.MultiplayerClient)
        {
            return;
        }

        // So, we start the AI off by checking if NPC.ai[0] (the following NPC's whoAmI) is 0.
        // This is practically ALWAYS the case with a freshly spawned NPC, so this means this is the first update.
        // Since this is the first update, we can safely assume we need to spawn the rest of the worm (bodies + tail).
        if (NPC.ai[0] > 0)
        {
            return;
        }
        // So, here we assign the NPC.realLife value.
        // The NPC.realLife value is mainly used to determine which NPC loses life when we hit this NPC.
        // We don't want every single piece of the worm to have its own HP pool, so this is a neat way to fix that.
        NPC.realLife = NPC.whoAmI;
        // latestNPC is going to be used in SpawnSegment() and I'll explain it there.
        int latestNPC = NPC.whoAmI;

        // Here we determine the length of the worm.
        int randomWormLength = Main.rand.Next(MinSegmentLength, MaxSegmentLength + 1);
        int remainingBodySegments = randomWormLength - 2;

        IEntitySource source = NPC.GetSource_FromAI();

        if (HasCustomBodySegments)
        {
            latestNPC = SpawnBodySegments(remainingBodySegments);
        }
        else
        {
            // Spawn the body segments like usual
            while (remainingBodySegments > 0)
            {
                latestNPC = SpawnSegment(source, BodyType, latestNPC);
                remainingBodySegments--;
            }
        }

        // Spawn the tail segment
        SpawnSegment(source, TailType, latestNPC);

        NPC.netUpdate = true;

        // Count number of spawned segments.
        int spawnedSegmentCount = 0;
        foreach (NPC segment in Main.ActiveNPCs)
        {
            if (IsSegmentOfThisWorm(segment))
            {
                spawnedSegmentCount++;
            }
        }

        // Kill worm if unable to spawn all segments.
        if (spawnedSegmentCount != randomWormLength)
        {
            foreach (NPC segment in Main.ActiveNPCs)
            {
                if (IsSegmentOfThisWorm(segment))
                {
                    segment.active = false;
                    segment.netUpdate = true;
                }
            }
        }

        // Set the player target for good measure
        NPC.TargetClosest(true);
    }

    private bool HeadAI_CheckCollisionForDustSpawns()
    {
        int tileLeft = Math.Max(0, (int)(NPC.Left.X / 16) - 1);
        int tileRight = Math.Min(Main.maxTilesX, (int)(NPC.Right.X / 16) + 2);
        int tileTop = Math.Max(0, (int)(NPC.Top.Y / 16) - 1);
        int tileBottom = Math.Min(Main.maxTilesY, (int)(NPC.Bottom.Y / 16) + 2);

        bool collision = false;

        for (int i = tileLeft; i < tileRight; ++i)
        {
            for (int j = tileTop; j < tileBottom; ++j)
            {
                Tile tile = Main.tile[i, j];

                // Check for solids, platform tops, or liquid above 64 before testing overlap.
                bool canCollide = tile.HasUnactuatedTile && (Main.tileSolid[tile.TileType] || Main.tileSolidTop[tile.TileType] && tile.TileFrameY == 0) || tile.LiquidAmount > 64;
                if (!canCollide)
                {
                    continue;
                }

                Vector2 tileWorld = new Point16(i, j).ToWorldCoordinates(0, 0);
                if (NPC.Right.X <= tileWorld.X || NPC.Left.X >= tileWorld.X + 16 || NPC.Bottom.Y <= tileWorld.Y || NPC.Top.Y >= tileWorld.Y + 16)
                {
                    continue;
                }

                collision = true;
                if (Main.rand.NextBool(100))
                {
                    WorldGen.KillTile(i, j, fail: true, effectOnly: true, noItem: false);
                }
            }
        }
        return collision;
    }

    private bool HeadAI_CheckTargetDistance(bool collision)
    {
        if (collision)
        {
            return true;
        }

        Rectangle npcHitbox = NPC.Hitbox;
        int maxDistanceForCollision = MaxDistanceForUsingTileCollision;

        // Treat the worm as colliding when its hitbox is outside every checked target area.
        foreach (Player player in Main.ActivePlayers)
        {
            Vector2 targetPosition;
            if (ForcedTargetPosition is Vector2 target)
            {
                targetPosition = target;
            }
            else if (!player.dead && !player.ghost)
            {
                targetPosition = player.position;
            }
            else
            {
                continue; // Not a valid player
            }

            Rectangle areaCheck = new((int)targetPosition.X - maxDistanceForCollision, (int)targetPosition.Y - maxDistanceForCollision, maxDistanceForCollision * 2, maxDistanceForCollision * 2);
            if (npcHitbox.Intersects(areaCheck))
            {
                return false;
            }
        }
        return true;
    }

    private static Vector2 SnapToTileGrid(Vector2 position) =>
        new((int)(position.X / 16f) * 16, (int)(position.Y / 16f) * 16);

    private void HeadAI_Movement_SetRotation(bool collision)
    {
        // Set the correct rotation for this NPC.
        // Assumes the sprite for the NPC points upward. You might have to modify this line to properly account for your NPC's orientation
        NPC.rotation = NPC.velocity.ToRotation() + MathHelper.PiOver2;

        // netUpdate stuff (multiplayer compatibility).
        float localAI = collision ? 1f : 0f;
        if (NPC.localAI[0] != localAI)
        {
            NPC.netUpdate = true;
        }
        NPC.localAI[0] = localAI;

        // Force netUpdate if the NPC's velocity changed sign and it was not "just hit" by a player
        if (((NPC.velocity.X > 0 && NPC.oldVelocity.X < 0) || (NPC.velocity.X < 0 && NPC.oldVelocity.X > 0) || (NPC.velocity.Y > 0 && NPC.oldVelocity.Y < 0) || (NPC.velocity.Y < 0 && NPC.oldVelocity.Y > 0)) && !NPC.justHit)
        {
            NPC.netUpdate = true;
        }
    }

    private void HeadAI_Movement_HandleFallingFromNoCollision(float targetOffsetX, float speed, float acceleration)
    {
        NPC.TargetClosest(true); // Keep searching for a new target.
        NPC.velocity.Y = Math.Min(NPC.velocity.Y + 0.11f, speed); // Apply gravity and cap the downward speed.

        // The following behavior mimics vanilla worm movement
        if (Math.Abs(NPC.velocity.X) + Math.Abs(NPC.velocity.Y) < speed * 0.4f)
        {
            // Boost horizontal movement when combined speed is low.
            NPC.velocity.X += (NPC.velocity.X < 0.0f ? -acceleration : acceleration) * 1.1f;
            return;
        }

        if (NPC.velocity.Y == speed)
        {
            // NPC has reached terminal velocity.
            if (NPC.velocity.X != targetOffsetX)
            {
                NPC.velocity.X += NPC.velocity.X < targetOffsetX ? acceleration : -acceleration;
            }
            return;
        }

        if (NPC.velocity.Y > 4)
        {
            NPC.velocity.X += (NPC.velocity.X < 0f ? acceleration : -acceleration) * 0.9f;
        }
    }

    private void HeadAI_Movement_PlayDigSounds(float distanceToTarget)
    {
        if (NPC.soundDelay != 0)
        {
            return;
        }

        // Play sound quicker the closer the NPC is to the target location.
        float digSoundDelay = Math.Clamp(distanceToTarget / 40f, 10f, 20f);
        NPC.soundDelay = (int)digSoundDelay;
        SoundEngine.PlaySound(SoundID.WormDig, NPC.position);
    }

    private void HeadAI_Movement_HandleMovement(Vector2 direction, float length, float speed, float acceleration)
    {
        Vector2 absoluteDirection = new(Math.Abs(direction.X), Math.Abs(direction.Y));
        float velocityScale = speed / length;
        direction *= velocityScale;

        if ((NPC.velocity.X > 0 && direction.X > 0) || (NPC.velocity.X < 0 && direction.X < 0) || (NPC.velocity.Y > 0 && direction.Y > 0) || (NPC.velocity.Y < 0 && direction.Y < 0))
        {
            // The NPC is moving towards the target location
            if (NPC.velocity.X != direction.X)
            {
                NPC.velocity.X += NPC.velocity.X < direction.X ? acceleration : -acceleration;
            }
            if (NPC.velocity.Y != direction.Y)
            {
                NPC.velocity.Y += NPC.velocity.Y < direction.Y ? acceleration : -acceleration;
            }

            // The intended Y-velocity is small AND the NPC is moving to the left and the target is to the right of the NPC or vice versa
            if (Math.Abs(direction.Y) < speed * 0.2 && ((NPC.velocity.X > 0 && direction.X < 0) || (NPC.velocity.X < 0 && direction.X > 0)))
            {
                NPC.velocity.Y += (NPC.velocity.Y > 0 ? acceleration : -acceleration) * 2f;
            }

            // The intended X-velocity is small AND the NPC is moving up/down and the target is below/above the NPC
            if (Math.Abs(direction.X) < speed * 0.2 && ((NPC.velocity.Y > 0 && direction.Y < 0) || (NPC.velocity.Y < 0 && direction.Y > 0)))
            {
                NPC.velocity.X += (NPC.velocity.X > 0 ? acceleration : -acceleration) * 2f;
            }
            return;
        }

        if (absoluteDirection.X > absoluteDirection.Y)
        {
            // The X distance is larger than the Y distance. Force movement along the X-axis to be stronger
            if (NPC.velocity.X != direction.X)
            {
                NPC.velocity.X += (NPC.velocity.X < direction.X ? acceleration : -acceleration) * 1.1f;
            }

            if (Math.Abs(NPC.velocity.X) + Math.Abs(NPC.velocity.Y) < speed * 0.5)
            {
                NPC.velocity.Y += NPC.velocity.Y > 0 ? acceleration : -acceleration;
            }
            return;
        }

        // The X distance is larger than the Y distance. Force movement along the X-axis to be stronger
        if (NPC.velocity.Y != direction.Y)
        {
            NPC.velocity.Y += (NPC.velocity.Y < direction.Y ? acceleration : -acceleration) * 1.1f;
        }

        if (Math.Abs(NPC.velocity.X) + Math.Abs(NPC.velocity.Y) < speed * 0.5)
        {
            NPC.velocity.X += NPC.velocity.X > 0 ? acceleration : -acceleration;
        }
    }

    private void HeadAI_Movement(bool collision)
    {
        // MoveSpeed determines the max speed at which this NPC can move.
        // Higher value = faster speed.
        float speed = MovementSpeed;
        float npcAcceleration = MovementAcceleration;

        Player playerTarget = Main.player[NPC.target];
        Vector2 targetPosition = ForcedTargetPosition ?? playerTarget.Center;

        Vector2 snappedTargetPosition = SnapToTileGrid(targetPosition);
        Vector2 snappedCenterPosition = SnapToTileGrid(NPC.Center);
        Vector2 direction = snappedTargetPosition - snappedCenterPosition;

        float length = (float)Math.Sqrt(direction.X * direction.X + direction.Y * direction.Y);

        // If we do not have any type of collision, we want the NPC to fall down and de-accelerate along the X axis.
        if (!collision && !CanFly)
        {
            HeadAI_Movement_HandleFallingFromNoCollision(direction.X, speed, npcAcceleration);
            HeadAI_Movement_SetRotation(collision);
            return;
        }

        // Play dig sounds and move toward target.
        HeadAI_Movement_PlayDigSounds(length);
        HeadAI_Movement_HandleMovement(direction, length, speed, npcAcceleration);
        HeadAI_Movement_SetRotation(collision);
    }

    internal sealed override void HeadAI()
    {
        HeadAI_SpawnSegments();
        bool collision = HeadAI_CheckCollisionForDustSpawns();
        collision = HeadAI_CheckTargetDistance(collision);
        HeadAI_Movement(collision);
    }
}