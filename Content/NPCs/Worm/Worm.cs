using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace NaturiumMod.Content.NPCs;

/// <summary>The base class for non-separating Worm enemies.</summary>
public abstract class Worm : ModNPC
{
    /*  ai[] usage:
     *
     *  ai[0] = "follower" segment, the segment that's following this segment
     *  ai[1] = "following" segment, the segment that this segment is following
     *
     *  localAI[0] = used when syncing changes to collision detection
     *  localAI[1] = checking if Init() was called
     */

    public abstract WormSegmentType SegmentType { get; }
    public float MovementSpeed { get; set; }
    public float MovementAcceleration { get; set; }

    /// <summary>The NPC instance of the head segment for this worm.</summary>
    public NPC HeadSegment =>
        Main.npc[NPC.realLife];

    /// <summary>The NPC instance of the segment that this segment is following (ai[1]).  For head segments, this property always returns <see langword="null"/>.</summary>
    public NPC FollowingNPC =>
        SegmentType == WormSegmentType.Head ? null : Main.npc[(int)NPC.ai[1]];

    /// <summary>The NPC instance of the segment that is following this segment (ai[0]).  For tail segment, this property always returns <see langword="null"/>.</summary>
    public NPC FollowerNPC =>
        SegmentType == WormSegmentType.Tail ? null : Main.npc[(int)NPC.ai[0]];

    public override bool? DrawHealthBar(byte hbPosition, ref float scale, ref Vector2 position) =>
        SegmentType == WormSegmentType.Head ? null : false;

    private bool _IsDespawning;

    public sealed override bool PreAI()
    {
        if (NPC.localAI[1] == 0)
        {
            NPC.localAI[1] = 1f;
            Init();
        }

        if (SegmentType != WormSegmentType.Head)
        {
            BodyTailAI();
            return true;
        }

        HeadAI();

        if (NPC.HasValidTarget)
        {
            return true;
        }

        NPC.TargetClosest(true);
        if (NPC.HasValidTarget || !NPC.boss)
        {
            return true;
        }

        // If NPC is a boss and has no target, force it to fall to the underworld quickly.
        NPC.velocity.Y += 8f;
        MovementSpeed = 1000f;

        if (!_IsDespawning)
        {
            _IsDespawning = true;
            NPC.timeLeft = 90; // Despawn after 90 ticks (1.5 seconds) if NPC gets far enough away.
        }

        return true;
    }

    // Not visible to public API, but is used to indicate what AI to run
    internal virtual void HeadAI() { }
    internal virtual void BodyTailAI() { }
    public abstract void Init();
}