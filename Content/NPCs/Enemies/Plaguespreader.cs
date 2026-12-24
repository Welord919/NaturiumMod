using NaturiumMod.Content.StatusEffects;
using NaturiumMod.Content.Items.Materials;
using NaturiumMod.Content.Items.Weapons.Melee;
using Terraria;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using NaturiumMod.Content.Tiles.Furniture;

namespace NaturiumMod.Content.NPCs.Enemies;

internal class Plaguespreader : ModNPC
{
    public override string Texture =>
        "NaturiumMod/Assets/NPCs/Plaguespreader";

    public override void SetStaticDefaults()
    {
        Main.npcFrameCount[Type] = Main.npcFrameCount[NPCID.Zombie];
        NPCID.Sets.NPCBestiaryDrawModifiers value = new()
        {
            Velocity = 1f
        };
        NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
    }

    public override void SetDefaults()
    {
        NPC.CloneDefaults(NPCID.Zombie);

        NPC.damage = 18;
        NPC.defense = 4;
        NPC.lifeMax = 85;
        NPC.value = 200f;
        NPC.knockBackResist = 0.3f;

        AIType = NPCID.Zombie;
        AnimationType = NPCID.Zombie;

        Banner = NPC.type;
        BannerItem = ModContent.ItemType<PlaguespreaderBanner>();
    }

    public override void ModifyNPCLoot(NPCLoot npcLoot)
    {
        IItemDropRule[] zombieDrops = [.. Main.ItemDropsDB.GetRulesForNPCID(NPCID.Zombie, false)];
        foreach (IItemDropRule rule in zombieDrops)
        {
            npcLoot.Add(rule);
        }
        npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<PlagueChunk>(), 1, 4, 7));
        npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<PlaguespreaderArm>(), 20, 1, 1));
    }

    public override float SpawnChance(NPCSpawnInfo spawnInfo) =>
        spawnInfo.Player.ZoneDesert && (spawnInfo.Player.ZoneCorrupt || spawnInfo.Player.ZoneCrimson) ? 0.5f : 0f;

    public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
    {
        bestiaryEntry.Info.AddRange(
        [
            BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.CorruptDesert,
            BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.CorruptUndergroundDesert,
            new FlavorTextBestiaryInfoElement("Once an ordinary zombie, now infected by a plague that spreads to any nearby creature")
        ]);
    }

    public override void OnHitPlayer(Player target, Player.HurtInfo hurtInfo)
    {
        target.AddBuff(ModContent.BuffType<DecayEffect>(), 180);
    }
}