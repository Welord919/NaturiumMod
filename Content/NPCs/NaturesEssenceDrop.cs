using NaturiumMod.Content.Items.Materials;
using Terraria;
using Terraria.ModLoader;

namespace NaturiumMod.Content.NPCs;

public class NaturesEssenceDrop : GlobalNPC
{
    public override void OnKill(NPC npc)
    {
        if (!Main.hardMode)
        {
            return;
        }

        Player player = Main.player[npc.lastInteraction];

        if (!player.ZoneJungle || !player.ZoneRockLayerHeight)
        {
            return;
        }

        // Exclude statue-spawned NPCs
        if (npc.SpawnedFromStatue)
        {
            return;
        }

        // Exclude critters and town NPCs
        if (npc.friendly || npc.lifeMax <= 5)
        {
            return;
        }

        // Drop chance, 1/20
        if (Main.rand.NextBool(20))
        {
            Item.NewItem(npc.GetSource_Loot(), npc.Hitbox, ModContent.ItemType<NaturesEssence>());
        }
    }
}