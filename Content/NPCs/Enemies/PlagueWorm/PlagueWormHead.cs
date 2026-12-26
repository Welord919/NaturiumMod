using System.IO;
using Microsoft.Xna.Framework;
using NaturiumMod.Content.Items.Materials;
using NaturiumMod.Content.Projectiles;
using NaturiumMod.Content.Tiles.Furniture;
using Terraria;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

namespace NaturiumMod.Content.NPCs.Enemies;

internal class PlagueWormHead : WormHead
{
    private int _AttackCounter;

    public override string Texture =>
        "NaturiumMod/Assets/NPCs/ExampleWormHead";
    public override int BodyType =>
        ModContent.NPCType<PlagueWormBody>();
    public override int TailType =>
        ModContent.NPCType<PlagueWormTail>();

    public override void SetStaticDefaults()
    {
        // Influences how the NPC looks in the Bestiary
        NPCID.Sets.NPCBestiaryDrawModifiers drawModifier = new()
        {
            CustomTexturePath = "NaturiumMod/Assets/NPCs/ExampleWorm_Bestiary", // If the NPC is multiple parts like a worm, a custom texture for the Bestiary is encouraged.
            Position = new Vector2(40f, 24f),
            PortraitPositionXOverride = 0f,
            PortraitPositionYOverride = 12f
        };
        NPCID.Sets.NPCBestiaryDrawOffset.Add(NPC.type, drawModifier);
    }

    public override void SetDefaults()
    {
        // Head is 10 defense, body 20, tail 30.
        NPC.CloneDefaults(NPCID.DiggerHead);
        NPC.aiStyle = -1;

        Banner = Type;
        // These lines are only needed in the main body part.
        BannerItem = ModContent.ItemType<PlagueWormHeadBanner>();
        ItemID.Sets.KillsToBanner[BannerItem] = 25; // Custom kill count required for banner drop and bestiary unlock. Omit this line for the default 50 kill count.
    }

    public override float SpawnChance(NPCSpawnInfo spawnInfo) =>
      spawnInfo.Player.ZoneDesert && (spawnInfo.Player.ZoneCorrupt || spawnInfo.Player.ZoneCrimson) ? 0.01f : 0f;

    public override void ModifyNPCLoot(NPCLoot npcLoot)
    {
        IItemDropRule[] zombieDrops = [.. Main.ItemDropsDB.GetRulesForNPCID(NPCID.DiggerHead, false)];
        foreach (IItemDropRule rule in zombieDrops)
        {
            npcLoot.Add(rule);
        }
        npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<PlagueChunk>(), 1, 4, 9));
    }

    public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
    {
        // We can use AddRange instead of calling Add multiple times in order to add multiple items at once
        bestiaryEntry.Info.AddRange(
        [
            // Sets the spawning conditions of this NPC that is listed in the bestiary.
            BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.CorruptDesert,
            BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.CorruptUndergroundDesert,
			// Sets the description of this NPC that is listed in the bestiary.
			new FlavorTextBestiaryInfoElement("A Worm that has grown to survive in the plague by infusing it into its body")
        ]);
    }

    public override void Init()
    {
        // Set the segment variance
        // If you want the segment length to be constant, set these two properties to the same value
        MinSegmentLength = 6;
        MaxSegmentLength = 12;

        CommonWormInit(this);
    }

    // This method is invoked from ExampleWormHead, ExampleWormBody and ExampleWormTail
    internal static void CommonWormInit(Worm worm)
    {
        // These two properties handle the movement of the worm
        worm.MovementSpeed = 5.5f;
        worm.MovementAcceleration = 0.045f;
    }

    public override void SendExtraAI(BinaryWriter writer)
    {
        writer.Write(_AttackCounter);
    }

    public override void ReceiveExtraAI(BinaryReader reader)
    {
        _AttackCounter = reader.ReadInt32();
    }

    public override void AI()
    {
        if (Main.netMode == NetmodeID.MultiplayerClient)
        {
            return;
        }
        
        if (_AttackCounter > 0)
        {
            _AttackCounter--; // tick down the attack counter.
        }

        Player target = Main.player[NPC.target];
        // If the attack counter is 0, this NPC is less than 12.5 tiles away from its target, and has a path to the target unobstructed by blocks, summon a projectile.
        if (_AttackCounter <= 0 && Vector2.Distance(NPC.Center, target.Center) < 200 && Collision.CanHit(NPC.Center, 1, 1, target.Center, 1, 1))
        {
            Vector2 direction = (target.Center - NPC.Center).SafeNormalize(Vector2.UnitX);
            direction = direction.RotatedByRandom(MathHelper.ToRadians(10));

            int projectile = Projectile.NewProjectile(NPC.GetSource_FromThis(), NPC.Top, direction * 6, ModContent.ProjectileType<PlagueBlobProjectile>(), 5, 0, Main.myPlayer);
            Main.projectile[projectile].timeLeft = 300;
            _AttackCounter = 500;
            NPC.netUpdate = true;
        }
    }
}