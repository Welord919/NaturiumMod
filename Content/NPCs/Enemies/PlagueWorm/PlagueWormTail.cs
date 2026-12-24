using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace NaturiumMod.Content.NPCs.Enemies;

internal class PlagueWormTail : WormTail
{
    public override string Texture =>
        "NaturiumMod/Assets/NPCs/ExampleWormTail";
    
    public override void SetStaticDefaults()
    {
        // Hides this NPC from the Bestiary, useful for multi-part NPCs whom you only want one entry.
        NPCID.Sets.NPCBestiaryDrawModifiers value = new() { Hide = true };
        NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
        NPCID.Sets.RespawnEnemyID[Type] = ModContent.NPCType<PlagueWormHead>();
    }

    public override void SetDefaults()
    {
        NPC.CloneDefaults(NPCID.DiggerTail);
        NPC.aiStyle = -1;

        // Extra body parts should use the same Banner value as the main ModNPC.
        Banner = ModContent.NPCType<PlagueWormHead>();
    }

    public override void Init()
    {
        PlagueWormHead.CommonWormInit(this);
    }
}