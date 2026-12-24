using System.Collections.Generic;
using NaturiumMod.Content.Cards.LOB;
using NaturiumMod.Content.Cards.Systems;
using NaturiumMod.Content.Projectiles.Melee;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

namespace NaturiumMod.Content.NPCs.TownNPCS;

[AutoloadHead]
public class MysteriousGrandpa : ModNPC
{
    public const string ShopName = "Shop";

    public override string Texture =>
        "NaturiumMod/Assets/NPCs/MysteriousGrandpa";

    public override void SetStaticDefaults()
    {
        Main.npcFrameCount[Type] = 25;

        NPCID.Sets.ExtraFramesCount[Type] = 9;
        NPCID.Sets.AttackFrameCount[Type] = 4;
        NPCID.Sets.DangerDetectRange[Type] = 700;
        NPCID.Sets.AttackType[Type] = 0;
        NPCID.Sets.AttackTime[Type] = 90;
        NPCID.Sets.AttackAverageChance[Type] = 30;
        NPCID.Sets.HatOffsetY[Type] = 4;
        NPCID.Sets.ShimmerTownTransform[Type] = true;

        NPCID.Sets.NPCBestiaryDrawModifiers drawModifiers = new()
        {
            Velocity = 1f,
            Direction = 1
        };
        NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, drawModifiers);
    }

    public override void SetDefaults()
    {
        NPC.townNPC = true;
        NPC.friendly = true;
        NPC.width = 18;
        NPC.height = 40;
        NPC.aiStyle = NPCAIStyleID.Passive;
        NPC.damage = 10;
        NPC.defense = 15;
        NPC.lifeMax = 250;
        NPC.HitSound = SoundID.NPCHit1;
        NPC.DeathSound = SoundID.NPCDeath1;
        NPC.knockBackResist = 0.5f;

        AnimationType = NPCID.Guide;
    }

    public override bool CanTownNPCSpawn(int numTownNPCs) => true;

    public override void SetChatButtons(ref string button, ref string button2)
    {
        button = "Shop";
        button2 = "Quest";
    }

    public override void OnChatButtonClicked(bool firstButton, ref string shop)
    {
        Player player = Main.LocalPlayer;

        // If first button is the SHOP button
        if (firstButton)
        {
            shop = ShopName;
            return;
        }

        // Starting the quest
        if (CardQuestWorld.questStage == 0)
        {
            CardQuestWorld.questStage = 1;
            Main.npcChatText = MGQuests.GetChat();
            return;
        }

        // Attempt to complete the quest
        if (TryCompleteQuest(player))
        {
            // SUCCESS — show the next quest text
            Main.npcChatText = MGQuests.GetChat();
            return; // <-- THIS WAS MISSING
        }

        // FAILURE — show failure text
        Main.npcChatText = "You haven't met the conditions yet.";
    }
    // ============================================================
    // QUEST LOGIC (REPLACED WITH REGISTRY)
    // ============================================================

    public override string GetChat() =>
        MGQuests.GetChat();

    private bool TryCompleteQuest(Player player) =>
        MGQuests.TryComplete(player);

    public override void AddShops()
    {
        NPCShop shop = new(Type);

        // Always available
        shop.Add(ModContent.ItemType<PackLOB_Common>());

        // Dynamic unlocks based on questStage
        shop.Add(ModContent.ItemType<EssenceExtractor>(), new Condition("Naturium.Quest5", static () => CardQuestWorld.questStage >= 5));
        shop.Add(ModContent.ItemType<Polymerization>(), new Condition("Naturium.Quest7", static () => CardQuestWorld.questStage >= 7));
        shop.Add(ModContent.ItemType<PSACase>(), new Condition("Naturium.Quest8", static () => CardQuestWorld.questStage >= 8));
        shop.Add(ModContent.ItemType<PackLOB_Rare>(), new Condition("Naturium.Quest10", static () => CardQuestWorld.questStage >= 10));
        shop.Add(ModContent.ItemType<QuestResetToken>(), new Condition("Naturium.Quest12", static () => CardQuestWorld.questStage >= 12));

        shop.Register();
    }
    // ============================================================
    // COMBAT
    // ============================================================

    public override void ModifyNPCLoot(NPCLoot npcLoot)
    {
        npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<PackLOB_Rare>(), 1));
    }

    public override void TownNPCAttackStrength(ref int damage, ref float knockback)
    {
        damage = 20;
        knockback = 4f;
    }

    public override void TownNPCAttackCooldown(ref int cooldown, ref int randExtraCooldown)
    {
        cooldown = 30;
        randExtraCooldown = 30;
    }

    public override void TownNPCAttackProj(ref int projType, ref int attackDelay)
    {
        projType = ModContent.ProjectileType<ApophisProj>();
        attackDelay = 1;
    }

    public override void TownNPCAttackProjSpeed(ref float multiplier, ref float gravityCorrection, ref float randomOffset)
    {
        multiplier = 12f;
        randomOffset = 2f;
    }

    public override List<string> SetNPCNameList() =>
    [
        "Soloman",
        "Hiriluk",
        "Hakuro",
        "Roshi",
        "Edward",
        "Rayleigh",
        "Sorahiko"
    ];
}