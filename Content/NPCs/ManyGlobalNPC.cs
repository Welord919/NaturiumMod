using NaturiumMod.Content.Items.Accessories;
using NaturiumMod.Content.Items.Materials;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

namespace NaturiumMod.Content.NPCs;

public class ManyGlobalNPC : GlobalNPC
{
    public override void ModifyShop(NPCShop shop)
    {
        foreach (int item in GetItemsToAdd(shop.NpcType))
        {
            shop.Add(item);
        }
    }

    private static int[] GetItemsToAdd(int npcID) =>
        npcID switch
        {
            NPCID.Dryad =>
            [
                ModContent.ItemType<BarkionsBark>(),
                ModContent.ItemType<BarkionsMedallion>(),
                ModContent.ItemType<CameliaSeeds>(),
                ItemID.Vine
            ],
            NPCID.Demolitionist =>
            [
                ItemID.Diamond,
                ItemID.Ruby,
                ItemID.Emerald,
                ItemID.Sapphire,
                ItemID.Topaz,
                ItemID.Amethyst
            ],
            _ => []
        };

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
                Item.NewItem(
                    npc.GetSource_Loot(),
                    npc.Hitbox,
                    ModContent.ItemType<NaturesEssence>()
                );
            }
        }
    }
    public class AntiGravityGlobalNPC : GlobalNPC
    {
        public override bool InstancePerEntity => true;
        public bool hadAntiGravity;

        public override void ResetEffects(NPC npc)
        {
            // Only reset gravity if THIS NPC had the debuff last tick
            if (hadAntiGravity)
            {
                npc.noGravity = false;
                hadAntiGravity = false;
            }
        }
    }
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
}
