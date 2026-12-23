namespace NaturiumMod.Content.NPCs;

public abstract class WormTail : Worm
{
    public sealed override WormSegmentType SegmentType =>
        WormSegmentType.Tail;

    internal override void BodyTailAI()
    {
        WormBody.CommonAI_BodyTail(this);
    }
}