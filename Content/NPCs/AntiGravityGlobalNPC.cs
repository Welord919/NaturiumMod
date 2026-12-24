using Terraria;
using Terraria.ModLoader;

namespace NaturiumMod.Content.NPCs;

public class AntiGravityGlobalNPC : GlobalNPC
{
    public bool HadAntiGravity;
    public override bool InstancePerEntity => true;

    public override void ResetEffects(NPC npc)
    {
        // Only reset gravity if THIS NPC had the debuff last tick
        if (HadAntiGravity)
        {
            npc.noGravity = false;
            HadAntiGravity = false;
        }
    }
}