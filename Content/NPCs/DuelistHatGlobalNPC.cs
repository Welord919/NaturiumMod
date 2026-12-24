using NaturiumMod.Content.Items.Accessories;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ModLoader;

namespace NaturiumMod.Content.NPCs;

public class DuelistHatGlobalNPC : GlobalNPC
{
    public override void ModifyNPCLoot(NPC npc, NPCLoot npcLoot)
    {
        // Exclude town NPCs, critters, statues, and dummies
        if (!npc.friendly && npc.lifeMax > 5 && !npc.SpawnedFromStatue)
        {
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<DuelistHat>(), 1000)); // 1/1000 drop chance for all valid enemies
        }
    }
}