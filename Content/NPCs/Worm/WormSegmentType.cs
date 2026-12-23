namespace NaturiumMod.Content.NPCs;

public enum WormSegmentType
{
    /// <summary>The worm's head. Only one head is active per worm.</summary>
    Head,
    /// <summary>A body segment that follows the segment ahead of it.</summary>
    Body,
    /// <summary>The worms tail. Uses the same AI as <see cref="Body"/>.</summary>
    /// <remarks>Only one tail is active per worm.</remarks>
    Tail
}