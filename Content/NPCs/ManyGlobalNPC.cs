using NaturiumMod.Content.Items.Accessories;
using NaturiumMod.Content.Items.Materials;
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

    private static int[] GetItemsToAdd(int npcID) => npcID switch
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
}
