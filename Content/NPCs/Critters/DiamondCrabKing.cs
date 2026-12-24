using Terraria;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

namespace NaturiumMod.Content.NPCs.Critters;

public class DiamondCrabKing : ModNPC
{
    public override string Texture => "NaturiumMod/Assets/NPCs/DiamondCrabKingSprite";

    public override void SetStaticDefaults()
    {
        Main.npcFrameCount[NPC.type] = Main.npcFrameCount[NPCID.Crab];
        _ = NPCID.Sets.NormalGoldCritterBestiaryPriority.IndexOf(NPCID.Crab);
    }

    public override void SetDefaults()
    {
        NPC.width = 34;
        NPC.height = 24;
        NPC.damage = 0;
        NPC.defense = 0;
        NPC.lifeMax = 5;

        NPC.catchItem = (short)ModContent.ItemType<DiamondCrabKingItem>();

        NPC.aiStyle = NPCAIStyleID.Passive;
        AIType = NPCID.Crab;

        NPC.noGravity = false;
        NPC.noTileCollide = false;

        NPC.knockBackResist = 0.8f;
    }

    public override void FindFrame(int frameHeight)
    {
        NPC.frameCounter++;
        if (NPC.frameCounter < 6)
        {
            return;
        }

        NPC.frameCounter = 0;
        NPC.frame.Y += frameHeight;
        if (NPC.frame.Y >= frameHeight * Main.npcFrameCount[NPC.type])
        {
            NPC.frame.Y = 0;
        }
    }

    public override void HitEffect(NPC.HitInfo hit)
    {
        if (NPC.life > 0)
        {
            return;
        }

        // Spawn gore pieces
        for (int i = 1; i <= 2; i++)
        {
            int goreType = ModContent.Find<ModGore>($"NaturiumMod/DiamondCrabKingGore{i}").Type;
            Gore.NewGore(NPC.GetSource_Death(), NPC.position, NPC.velocity, goreType);
        }
    }

    public override float SpawnChance(NPCSpawnInfo spawnInfo) =>
        spawnInfo.Player.ZoneBeach ? 0.005f : 0f;

    public override void ModifyNPCLoot(NPCLoot npcLoot)
    {
        npcLoot.Add(ItemDropRule.Common(ItemID.Diamond, 3, 1, 8));
    }

    public override void SetBestiary(BestiaryDatabase database, BestiaryEntry entry)
    {
        entry.Info.AddRange(
        [
            BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Ocean,
            new FlavorTextBestiaryInfoElement("A rare crab infused with diamond energy. Has the number 52 written into it's arm for some reason.")
        ]);
    }
}

public class DiamondCrabKingGore1 : ModGore
{
    public override string Texture => "NaturiumMod/Assets/NPCs/DCKGore1";
}
public class DiamondCrabKingGore2 : ModGore
{
    public override string Texture => "NaturiumMod/Assets/NPCs/DCKGore2";
}

