using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;

namespace NaturiumMod.Content.NPCs;

public abstract class WormBody : Worm
{
    public sealed override WormSegmentType SegmentType =>
        WormSegmentType.Body;

    internal override void BodyTailAI()
    {
        CommonAI_BodyTail(this);
    }

    internal static void CommonAI_BodyTail(Worm worm)
    {
        if (!worm.NPC.HasValidTarget)
        {
            worm.NPC.TargetClosest(true);
        }

        if (Main.player[worm.NPC.target].dead && worm.NPC.timeLeft > 30000)
        {
            worm.NPC.timeLeft = 10;
        }

        NPC following = worm.NPC.ai[1] >= Main.maxNPCs ? null : worm.FollowingNPC;
        // Some of these conditions are possible if the body/tail segment was spawned individually
        // Kill the segment if the segment NPC it's following is no longer valid
        if (Main.netMode != NetmodeID.MultiplayerClient && (following is null || !following.active || following.friendly || following.townNPC || following.lifeMax <= 5))
        {
            worm.NPC.life = 0;
            worm.NPC.HitEffect(0, 10);
            worm.NPC.active = false;
        }

        if (following is null)
        {
            return;
        }

        // Follow behind the segment "in front" of this NPC
        // Use the current NPC.Center to calculate the direction towards the "parent NPC" of this NPC.
        Vector2 directionToParent = following.Center - worm.NPC.Center;

        // We then use Atan2 to get a correct rotation towards that parent NPC.
        // Assumes the sprite for the NPC points upward.  You might have to modify this line to properly account for your NPC's orientation
        worm.NPC.rotation = (float)Math.Atan2(directionToParent.Y, directionToParent.X) + MathHelper.PiOver2;
        float length = (float)Math.Sqrt(directionToParent.X * directionToParent.X + directionToParent.Y * directionToParent.Y); // Obtain length of direction vector.

        // Keep this segment one NPC width from the segment ahead of it.
        float offsetScale = (length - worm.NPC.width) / length;

        Vector2 parentPositionOffset = directionToParent * offsetScale;
        worm.NPC.position += parentPositionOffset;
        worm.NPC.velocity = Vector2.Zero;
    }
}