using Microsoft.Xna.Framework;
using NaturiumMod.Content.Items.Weapons.Magic;
using NaturiumMod.Content.Projectiles;
using NaturiumMod.Content.Tiles.Furniture;
using Terraria;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

namespace NaturiumMod.Content.NPCs.Enemies;

public class SpiritReaper : ModNPC
{
    private int _AttackTimer;

    public override string Texture =>
        "NaturiumMod/Assets/NPCs/SpiritReaperNPC";

    public override void SetStaticDefaults()
    {
        Main.npcFrameCount[NPC.type] = 3;

        // Bestiary drawing tweaks
        NPCID.Sets.NPCBestiaryDrawModifiers value = new() { Velocity = 1f };
        NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
    }

    public override void SetDefaults()
    {
        NPC.width = 34;
        NPC.height = 48;

        NPC.damage = 30;
        NPC.defense = 12;
        NPC.lifeMax = 180;

        NPC.HitSound = SoundID.NPCHit1;
        NPC.DeathSound = SoundID.NPCDeath6;

        NPC.value = 200f;
        NPC.knockBackResist = 0.2f;

        // ✔ REAL DARK CASTER AI
        NPC.aiStyle = NPCAIStyleID.Caster;
        AIType = NPCID.DarkCaster;
        AnimationType = NPCID.DarkCaster;

        // Banner
        Banner = NPC.type;
        BannerItem = ModContent.ItemType<SpiritReaperBanner>();
    }

    // --------------------------
    //      CUSTOM ATTACK
    // --------------------------
    public override void AI()
    {
        _AttackTimer++;
        if (_AttackTimer >= 120 && Main.netMode != NetmodeID.MultiplayerClient)
        {
            _AttackTimer = 0;

            Player target = Main.player[NPC.target];
            Vector2 direction = (target.Center - NPC.Center).SafeNormalize(Vector2.UnitX) * 8f;

            Projectile.NewProjectile(
                NPC.GetSource_FromAI(),
                NPC.Center,
                direction,
                ModContent.ProjectileType<SpiritScytheHostile>(),
                12,
                1f
            );

            NPC.netUpdate = true;
        }

        // BLOCK VANILLA PROJECTILES
        NPC.localAI[0] = 0f;
        NPC.localAI[1] = 0f;
        NPC.ai[2] = 1f;
    }

    // --------------------------
    //      LOOT TABLE
    // --------------------------
    public override void ModifyNPCLoot(NPCLoot npcLoot)
    {
        // Copy Dark Caster drops
        IItemDropRule[] casterDrops = [.. Main.ItemDropsDB.GetRulesForNPCID(NPCID.DarkCaster, false)];
        foreach (IItemDropRule rule in casterDrops)
        {
            npcLoot.Add(rule);
        }
        npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<ReapersArm>(), 500, 1, 1));
    }

    // --------------------------
    //      SPAWN RULES
    // --------------------------
    public override float SpawnChance(NPCSpawnInfo spawnInfo) =>
        spawnInfo.Player.ZoneDungeon ? 0.08f : 0f;

    // --------------------------
    //      BESTIARY ENTRY
    // --------------------------
    public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
    {
        bestiaryEntry.Info.AddRange(
        [
            BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.TheDungeon,
            new FlavorTextBestiaryInfoElement("A resiliant spirit that took control of a Dark Caster. It reaps wandering souls with spectral scythes.")
        ]);
    }
}