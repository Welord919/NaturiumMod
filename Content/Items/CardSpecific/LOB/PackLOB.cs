using Microsoft.Xna.Framework;
using NaturiumMod.Content.Helpers;
using NaturiumMod.Content.Items.Cards.TournamentPacks;
using System.Collections.Generic;
using System.Linq;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

namespace NaturiumMod.Content.Items.Cards.LOB
{
    public class CardDropPlayer : ModPlayer
    {
        public float CardDropBoost;

        public override void ResetEffects()
        {
            CardDropBoost = 0f; // reset every tick
        }
    }
    // ============================================================
    //  PACK BUILDER (UNIVERSAL)
    // ============================================================
    public static class PackBuilder
    {
        public static List<int> GetPool(Rarity rarity)
        {
            return CardPools.GetPool(rarity)
                .Where(itemType =>
                    !TournamentPackPools.IsExclusiveCard(itemType))
                .ToList();
        }

        public static void GiveRandomFromPool(Player player, List<int> pool, Rarity rarity, int source)
        {
            int item = pool[Main.rand.Next(pool.Count)];
            player.QuickSpawnItem(player.GetSource_OpenItem(source), item);
            CardRarityHelper.AnnounceCard(player, Lang.GetItemNameValue(item), rarity);
        }

        public static void RollWeighted(Player player, int source,
            params (int weight, List<int> pool, Rarity rarity)[] entries)
        {
            int total = 0;
            foreach (var e in entries) total += e.weight;

            int roll = Main.rand.Next(total);
            int sum = 0;

            foreach (var e in entries)
            {
                sum += e.weight;
                if (roll < sum)
                {
                    GiveRandomFromPool(player, e.pool, e.rarity, source);
                    return;
                }
            }
        }
    }
    // ============================================================
    //  BASE PACK CLASS (ALL PACKS INHERIT THIS)
    // ============================================================
    public abstract class BasePackLOB : ModItem
    {
        public abstract (int weight, List<int> pool, Rarity rarity)[] Rolls { get; }
        public abstract int PackValue { get; }
        public override string Texture => "NaturiumMod/Assets/Items/Cards/LOB/PackLOB";
        public override void SetDefaults()
        {
            Item.width = 28;
            Item.height = 28;
            Item.maxStack = 999;
            Item.consumable = true;
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.noUseGraphic = true;
            Item.useAnimation = 20;
            Item.useTime = 20;
            Item.UseSound = SoundID.Grab;
            Item.value = Item.buyPrice(silver: PackValue);
            ItemTags.AddTagToItem(Type, "Card");
        }

        public override bool CanRightClick() => true;

        public override void RightClick(Player player)
        {
            PackBuilder.RollWeighted(player, Item.type, Rolls);
        }
    }

    // ============================================================
    //  PACK TYPES
    // ============================================================

    // COMMON PACK
    public class PackLOB_Common : BasePackLOB
    {
        public override int PackValue => 50;

        public override (int weight, List<int> pool, Rarity rarity)[] Rolls => new[]
        {
        (1,    PackBuilder.GetPool(Rarity.UltraRare).ToList(),    Rarity.UltraRare),
        (100,  PackBuilder.GetPool(Rarity.SuperRare).ToList(),    Rarity.SuperRare),
        (400,  PackBuilder.GetPool(Rarity.Exodia).ToList(),       Rarity.Exodia),
        (800,  PackBuilder.GetPool(Rarity.ShortPrint).ToList(),   Rarity.ShortPrint),
        (1700, PackBuilder.GetPool(Rarity.Rare).ToList(),         Rarity.Rare),
        (6999, PackBuilder.GetPool(Rarity.Common).ToList(),       Rarity.Common)
    };
    }

    // RARE PACK
    public class PackLOB_Rare : BasePackLOB
    {
        public override int PackValue => 75;

        public override (int weight, List<int> pool, Rarity rarity)[] Rolls => new[]
        {
        (100,  PackBuilder.GetPool(Rarity.UltraRare).ToList(),    Rarity.UltraRare),
        (400,  PackBuilder.GetPool(Rarity.Exodia).ToList(),       Rarity.Exodia),
        (700,  PackBuilder.GetPool(Rarity.SuperRare).ToList(),    Rarity.SuperRare),
        (1400, PackBuilder.GetPool(Rarity.ShortPrint).ToList(),   Rarity.ShortPrint),
        (5000, PackBuilder.GetPool(Rarity.Rare).ToList(),         Rarity.Rare),
        (2400, PackBuilder.GetPool(Rarity.Common).ToList(),       Rarity.Common)
    };
    }

    // SUPER PACK
    public class PackLOB_Super : BasePackLOB
    {
        public override int PackValue => 150;

        public override (int weight, List<int> pool, Rarity rarity)[] Rolls => new[]
        {
        (500,  PackBuilder.GetPool(Rarity.UltraRare).ToList(),    Rarity.UltraRare),
        (6000, PackBuilder.GetPool(Rarity.SuperRare).ToList(),    Rarity.SuperRare),
        (1500, PackBuilder.GetPool(Rarity.Rare).ToList(),         Rarity.Rare),
        (1000, PackBuilder.GetPool(Rarity.ShortPrint).ToList(),   Rarity.ShortPrint),
        (1000, PackBuilder.GetPool(Rarity.SuperShortPrint).ToList(), Rarity.SuperShortPrint)
    };
    }

    // ULTRA PACK
    public class PackLOB_Ultra : BasePackLOB
    {
        public override int PackValue => 300;

        public override (int weight, List<int> pool, Rarity rarity)[] Rolls => new[]
        {
        (75,  PackBuilder.GetPool(Rarity.UltraRare).ToList(),        Rarity.UltraRare),
        (19,  PackBuilder.GetPool(Rarity.SuperRare).ToList(),       Rarity.SuperRare),
        (6,   PackBuilder.GetPool(Rarity.SuperShortPrint).ToList(), Rarity.SuperShortPrint)
    };
    }


    // ============================================================
    //  NPC DROP RULES (ALL PACKS)
    // ============================================================
    public class LOBPackDrop : GlobalNPC
    {
        public override bool InstancePerEntity => false;

        // ============================================================
        // VALID ENEMY CHECK (must be OUTSIDE any method)
        // ============================================================
        private bool IsValidEnemy(NPC npc)
        {
            if (npc.friendly || npc.townNPC || npc.lifeMax <= 5 || npc.damage <= 0)
                return false;

            if (npc.boss || npc.realLife != -1)
                return false;

            if (IsBossMinion(npc.type))
                return false;

            if (npc.SpawnedFromStatue)
                return false;

            if (NPCID.Sets.BelongsToInvasionOldOnesArmy[npc.type])
                return false;

            return true;
        }

        // ============================================================
        // BOSS MINION CHECK (must be OUTSIDE any method)
        // ============================================================
        private bool IsBossMinion(int type)
        {
            return
                type == NPCID.ServantofCthulhu ||
                type == NPCID.Creeper ||
                type == NPCID.Bee ||
                type == NPCID.BeeSmall ||
                type == NPCID.SkeletronHand ||
                type == NPCID.EaterofWorldsHead ||
                type == NPCID.EaterofWorldsBody ||
                type == NPCID.EaterofWorldsTail ||
                type == NPCID.TheDestroyer ||
                type == NPCID.TheDestroyerBody ||
                type == NPCID.TheDestroyerTail ||
                type == NPCID.Probe ||
                type == NPCID.QueenSlimeMinionBlue ||
                type == NPCID.QueenSlimeMinionPink ||
                type == NPCID.QueenSlimeMinionPurple ||
                type == NPCID.TheHungry ||
                type == NPCID.TheHungryII ||
                type == NPCID.LeechHead ||
                type == NPCID.LeechBody ||
                type == NPCID.LeechTail ||
                type == NPCID.PrimeCannon ||
                type == NPCID.PrimeLaser ||
                type == NPCID.PrimeSaw ||
                type == NPCID.PrimeVice ||
                type == NPCID.PlanterasTentacle ||
                type == NPCID.GolemFistLeft ||
                type == NPCID.GolemFistRight ||
                type == NPCID.Sharkron ||
                type == NPCID.Sharkron2 ||
                type == NPCID.CultistDragonHead ||
                type == NPCID.CultistDragonBody1 ||
                type == NPCID.CultistDragonBody2 ||
                type == NPCID.CultistDragonBody3 ||
                type == NPCID.CultistDragonTail ||
                type == NPCID.PumpkingBlade ||
                type == NPCID.MourningWood ||
                type == NPCID.Everscream ||
                type == NPCID.SantaNK1 ||
                type == NPCID.IceQueen ||
                type == NPCID.AncientDoom ||
                type == NPCID.CultistArcherBlue ||
                type == NPCID.CultistArcherWhite ||
                type == NPCID.CultistBossClone ||
                type == NPCID.CultistDevote ||
                type == NPCID.FlyingSnake;
        }


        // ============================================================
        // BOSS DROPS
        // ============================================================

        // These early bosses retain their original LOB drops.
        // Skeletron and later bosses use the new Tournament Pack rules.
        public override void ModifyNPCLoot(NPC npc, NPCLoot npcLoot)
        {
            switch (npc.type)
            {
                case NPCID.KingSlime:
                case NPCID.EyeofCthulhu:
                case NPCID.BrainofCthulhu:
                case NPCID.QueenBee:
                    npcLoot.Add(ItemDropRule.Common(
                        ModContent.ItemType<PackLOB_Rare>(), 1));

                    npcLoot.Add(ItemDropRule.Common(
                        ModContent.ItemType<PackLOB_Super>(), 5));

                    npcLoot.Add(ItemDropRule.Common(
                        ModContent.ItemType<PackLOB_Ultra>(), 15));
                    break;
            }
        }

        private static void DropTournamentPack(NPC npc, int packType)
        {
            Item.NewItem(
                npc.GetSource_Loot(),
                npc.getRect(),
                packType
            );
        }

        private static void DropMechanicalTournamentPack(NPC npc)
        {
            int pack1 = ModContent.ItemType<TournamentPack1>();
            int pack2 = ModContent.ItemType<TournamentPack2>();
            int pack3 = ModContent.ItemType<TournamentPack3>();

            // One pack per mechanical boss:
            // 40% Pack 1, 35% Pack 2, 25% Pack 3.
            int roll = Main.rand.Next(100);

            int selectedPack = roll < 40
                ? pack1
                : roll < 75
                    ? pack2
                    : pack3;

            DropTournamentPack(npc, selectedPack);
        }

        private bool TryDropTournamentPacksForBoss(NPC npc)
        {
            // Only the server or single-player instance should spawn
            // these drops. Clients must not create duplicate items.
            bool canSpawnItems =
                Main.netMode != NetmodeID.MultiplayerClient;

            switch (npc.type)
            {
                // ----------------------------------------------------
                // SKELETRON
                // ----------------------------------------------------
                case NPCID.SkeletronHead:
                    if (canSpawnItems)
                    {
                        DropTournamentPack(
                            npc,
                            ModContent.ItemType<TournamentPack1>()
                        );
                    }

                    return true;

                // ----------------------------------------------------
                // WALL OF FLESH AND PRE-MECHANICAL PROGRESSION
                // 50/50 chance: Pack 1 or Pack 2.
                // Exactly one pack is guaranteed.
                // ----------------------------------------------------
                case NPCID.WallofFlesh:
                case NPCID.QueenSlimeBoss:
                    if (canSpawnItems)
                    {
                        int selectedPack = Main.rand.Next(2) == 0
                            ? ModContent.ItemType<TournamentPack1>()
                            : ModContent.ItemType<TournamentPack2>();

                        DropTournamentPack(npc, selectedPack);
                    }

                    return true;

                // ----------------------------------------------------
                // MECHANICAL BOSSES
                // 40% Pack 1, 35% Pack 2, 25% Pack 3.
                // The Twins count as one encounter and drop once,
                // when the second Twin is defeated.
                // ----------------------------------------------------
                case NPCID.Retinazer:
                case NPCID.Spazmatism:
                    if (canSpawnItems)
                    {
                        int otherTwinType =
                            npc.type == NPCID.Retinazer
                                ? NPCID.Spazmatism
                                : NPCID.Retinazer;

                        bool otherTwinAlive = false;

                        for (int i = 0; i < Main.maxNPCs; i++)
                        {
                            NPC other = Main.npc[i];

                            if (other.active &&
                                other.type == otherTwinType)
                            {
                                otherTwinAlive = true;
                                break;
                            }
                        }

                        if (!otherTwinAlive)
                        {
                            DropMechanicalTournamentPack(npc);
                        }
                    }

                    return true;

                case NPCID.TheDestroyer:
                case NPCID.SkeletronPrime:
                    if (canSpawnItems)
                    {
                        DropMechanicalTournamentPack(npc);
                    }

                    return true;

                // ----------------------------------------------------
                // PLANTERA AND LATER BOSSES BEFORE EMPRESS
                // Always Pack 2 OR Pack 3, chosen 50/50.
                // An additional 10% chance grants the other pack,
                // so there is a 10% chance to receive both.
                // ----------------------------------------------------
                case NPCID.Plantera:
                case NPCID.Golem:
                case NPCID.DukeFishron:
                case NPCID.CultistBoss:
                    if (canSpawnItems)
                    {
                        int pack2 =
                            ModContent.ItemType<TournamentPack2>();

                        int pack3 =
                            ModContent.ItemType<TournamentPack3>();

                        int selectedPack = Main.rand.Next(2) == 0
                            ? pack2
                            : pack3;

                        DropTournamentPack(npc, selectedPack);

                        if (Main.rand.NextFloat() < 0.10f)
                        {
                            int extraPack = selectedPack == pack2
                                ? pack3
                                : pack2;

                            DropTournamentPack(npc, extraPack);
                        }
                    }

                    return true;

                // ----------------------------------------------------
                // EMPRESS OF LIGHT
                // Pack 1: guaranteed.
                // Pack 2: 70%.
                // Pack 3: 50%.
                // ----------------------------------------------------
                case NPCID.HallowBoss:
                    if (canSpawnItems)
                    {
                        DropTournamentPack(
                            npc,
                            ModContent.ItemType<TournamentPack1>()
                        );

                        if (Main.rand.NextFloat() < 0.70f)
                        {
                            DropTournamentPack(
                                npc,
                                ModContent.ItemType<TournamentPack2>()
                            );
                        }

                        if (Main.rand.NextFloat() < 0.50f)
                        {
                            DropTournamentPack(
                                npc,
                                ModContent.ItemType<TournamentPack3>()
                            );
                        }
                    }

                    return true;

                // ----------------------------------------------------
                // MOON LORD
                // All three Tournament Packs are guaranteed.
                // ----------------------------------------------------
                case NPCID.MoonLordCore:
                    if (canSpawnItems)
                    {
                        DropTournamentPack(
                            npc,
                            ModContent.ItemType<TournamentPack1>()
                        );

                        DropTournamentPack(
                            npc,
                            ModContent.ItemType<TournamentPack2>()
                        );

                        DropTournamentPack(
                            npc,
                            ModContent.ItemType<TournamentPack3>()
                        );
                    }

                    return true;
            }

            return false;
        }

        // ============================================================
        // NORMAL ENEMY PACK DROPS
        // ============================================================
        public override void OnKill(NPC npc)
        {
            // Handle designated bosses first, so they do not receive
            // the normal LOB or random Tournament Pack drops.
            if (TryDropTournamentPacksForBoss(npc))
                return;

            if (!IsValidEnemy(npc))
                return;

            Player player = Main.player[npc.lastInteraction];

            float boost =
                player.GetModPlayer<CardDropPlayer>().CardDropBoost;

            float commonChance = MathHelper.Clamp(
                PackDropConstants.CommonBase * (1f + boost), 0f, 1f);

            float rareChance = MathHelper.Clamp(
                PackDropConstants.RareBase * (1f + boost), 0f, 1f);

            float superChance = MathHelper.Clamp(
                PackDropConstants.SuperBase * (1f + boost), 0f, 1f);

            float ultraChance = MathHelper.Clamp(
                PackDropConstants.UltraBase * (1f + boost), 0f, 1f);

            if (Main.rand.NextFloat() < commonChance)
            {
                Item.NewItem(
                    npc.GetSource_Loot(),
                    npc.getRect(),
                    ModContent.ItemType<PackLOB_Common>()
                );
            }

            if (Main.rand.NextFloat() < rareChance)
            {
                Item.NewItem(
                    npc.GetSource_Loot(),
                    npc.getRect(),
                    ModContent.ItemType<PackLOB_Rare>()
                );
            }

            if (Main.rand.NextFloat() < superChance)
            {
                Item.NewItem(
                    npc.GetSource_Loot(),
                    npc.getRect(),
                    ModContent.ItemType<PackLOB_Super>()
                );
            }

            if (Main.rand.NextFloat() < ultraChance)
            {
                Item.NewItem(
                    npc.GetSource_Loot(),
                    npc.getRect(),
                    ModContent.ItemType<PackLOB_Ultra>()
                );
            }

            // Normal enemies retain the existing random Tournament
            // Pack drop chance, boosted by CardDropBoost.
            if (Main.rand.NextFloat() < ultraChance)
            {
                int tournamentPackType = Main.rand.Next(3) switch
                {
                    0 => ModContent.ItemType<TournamentPack1>(),
                    1 => ModContent.ItemType<TournamentPack2>(),
                    _ => ModContent.ItemType<TournamentPack3>()
                };

                Item.NewItem(
                    npc.GetSource_Loot(),
                    npc.getRect(),
                    tournamentPackType
                );
            }
        }

        public static class PackDropConstants
        {
            public const float CommonBase = 1f / 20f;
            public const float RareBase = 1f / 40f;
            public const float SuperBase = 1f / 80f;
            public const float UltraBase = 1f / 200f;
        }
        
    }
    
}