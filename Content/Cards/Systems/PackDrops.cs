using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using NaturiumMod.Content.NPCs;

namespace NaturiumMod.Content.Cards.Systems
{
    /// <summary>
    /// Centralized drop system for LOB Packs and Tournament Packs.
    ///
    /// NPCs spawned by other NPCs cannot drop these packs.
    /// Handles ordinary enemies, pre-Wall of Flesh bosses,
    /// Wall of Flesh, and hardmode bosses.
    /// </summary>
    public class PackDrops : GlobalNPC
    {
        public override bool InstancePerEntity => true;

        private bool spawnedByNPC;

        // -----------------------------------------------------
        // SPAWN ORIGIN TRACKING
        // -----------------------------------------------------

        public override void OnSpawn(
            NPC npc,
            IEntitySource source)
        {
            spawnedByNPC = false;

            // Any NPC directly spawned by another NPC is excluded.
            if (source is EntitySource_Parent parent &&
                parent.Entity is NPC)
            {
                spawnedByNPC = true;
            }
        }

        // -----------------------------------------------------
        // CENTRALIZED NPC DROPS
        // -----------------------------------------------------

        public override void OnKill(NPC npc)
        {
            // Drops must only be created by the server or
            // in single-player, never independently by clients.
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;

            // Never drop packs from enemies spawned by NPCs.
            if (spawnedByNPC)
                return;

            // Prevent worm segments and other linked body parts
            // from rolling duplicate packs.
            if (npc.realLife != -1 &&
                npc.realLife != npc.whoAmI)
            {
                return;
            }

            // Preserve the old LOB boss-pack drops.
            DropLegacyBossPacks(npc);

            // King Slime and Eye of Cthulhu retain their old
            // LOB boss drops, but do not receive Tournament Packs.
            if (npc.type == NPCID.KingSlime ||
                npc.type == NPCID.EyeofCthulhu)
            {
                return;
            }

            // Handle boss progression Tournament Pack drops.
            if (TryDropTournamentPacksForBoss(npc))
                return;

            // Remaining eligible ordinary enemies use the
            // existing random LOB/Tournament Pack system.
            if (!IsValidEnemy(npc))
                return;

            DropNormalEnemyPacks(npc);
        }

        // =====================================================
        // LEGACY LOB BOSS PACKS
        // =====================================================

        private void DropLegacyBossPacks(NPC npc)
        {
            bool legacyBoss =
                npc.type == NPCID.KingSlime ||
                npc.type == NPCID.EyeofCthulhu ||
                npc.type == NPCID.BrainofCthulhu ||
                npc.type == NPCID.QueenBee;

            if (!legacyBoss)
                return;

            // Guaranteed Rare LOB pack.
            DropItem(
                npc,
                ModContent.ItemType<PackLOB_Rare>()
            );

            // 20% Super LOB pack.
            if (Main.rand.NextBool(5))
            {
                DropItem(
                    npc,
                    ModContent.ItemType<PackLOB_Super>()
                );
            }

            // 1/15 chance Ultra LOB pack.
            if (Main.rand.NextBool(15))
            {
                DropItem(
                    npc,
                    ModContent.ItemType<PackLOB_Ultra>()
                );
            }
        }

        // =====================================================
        // TOURNAMENT PACK BOSS DROPS
        // =====================================================

        private bool TryDropTournamentPacksForBoss(NPC npc)
        {
            // -------------------------------------------------
            // WALL OF FLESH
            //
            // Guaranteed Pack 1, with additional independent
            // chances for Pack 2 and Pack 3.
            // -------------------------------------------------

            if (npc.type == NPCID.WallofFlesh)
            {
                DropItem(
                    npc,
                    ModContent.ItemType<TournamentPack1>()
                );

                RollPackChance(
                    npc,
                    ModContent.ItemType<TournamentPack2>(),
                    0.25f
                );

                RollPackChance(
                    npc,
                    ModContent.ItemType<TournamentPack3>(),
                    0.13f
                );

                return true;
            }

            // -------------------------------------------------
            // BOSSES FROM AFTER EYE OF CTHULHU TO WALL OF FLESH
            //
            // Pack 1: 50%.
            // Pack 2: 25%.
            // Pack 3: 13%.
            //
            // All three rolls are independent, so multiple
            // packs can drop from the same boss.
            // -------------------------------------------------

            if (IsPreWallOfFleshBoss(npc))
            {
                RollPackChance(
                    npc,
                    ModContent.ItemType<TournamentPack1>(),
                    0.50f
                );

                RollPackChance(
                    npc,
                    ModContent.ItemType<TournamentPack2>(),
                    0.25f
                );

                RollPackChance(
                    npc,
                    ModContent.ItemType<TournamentPack3>(),
                    0.13f
                );

                return true;
            }

            // -------------------------------------------------
            // THE TWINS
            //
            // Treat Retinazer and Spazmatism as one encounter.
            // Drops are awarded when the last Twin dies.
            // -------------------------------------------------

            if (npc.type == NPCID.Retinazer ||
                npc.type == NPCID.Spazmatism)
            {
                int otherTwin = npc.type == NPCID.Retinazer
                    ? NPCID.Spazmatism
                    : NPCID.Retinazer;

                if (NPC.AnyNPCs(otherTwin))
                    return true;

                DropPostWallOfFleshPacks(npc);
                return true;
            }

            // -------------------------------------------------
            // OTHER BOSSES AFTER WALL OF FLESH
            //
            // All three drops are independent:
            // Pack 1: 100%.
            // Pack 2: 50%.
            // Pack 3: 25%.
            // -------------------------------------------------

            if (npc.boss && Main.hardMode)
            {
                DropPostWallOfFleshPacks(npc);
                return true;
            }

            return false;
        }

        private bool IsPreWallOfFleshBoss(NPC npc)
        {
            return
                npc.type == NPCID.BrainofCthulhu ||
                npc.type == NPCID.EaterofWorldsHead ||
                npc.type == NPCID.QueenBee ||
                npc.type == NPCID.SkeletronHead ||
                npc.type == NPCID.Deerclops ||
                npc.type == ModContent.NPCType<Nibiru>();
        }

        private void DropPostWallOfFleshPacks(NPC npc)
        {
            // Guaranteed Pack 1.
            DropItem(
                npc,
                ModContent.ItemType<TournamentPack1>()
            );

            // Independent 50% chance for Pack 2.
            RollPackChance(
                npc,
                ModContent.ItemType<TournamentPack2>(),
                0.50f
            );

            // Independent 25% chance for Pack 3.
            RollPackChance(
                npc,
                ModContent.ItemType<TournamentPack3>(),
                0.25f
            );
        }

        private void RollPackChance(
            NPC npc,
            int itemType,
            float chance)
        {
            if (Main.rand.NextFloat() < chance)
                DropItem(npc, itemType);
        }

        private void DropItem(
            NPC npc,
            int itemType,
            int stack = 1)
        {
            Item.NewItem(
                npc.GetSource_Loot(),
                npc.getRect(),
                itemType,
                stack
            );
        }

        // =====================================================
        // NORMAL ENEMY ELIGIBILITY
        // =====================================================

        private bool IsValidEnemy(NPC npc)
        {
            if (npc.friendly ||
                npc.townNPC ||
                npc.lifeMax <= 5 ||
                npc.damage <= 0)
            {
                return false;
            }

            if (npc.boss ||
                npc.realLife != -1)
            {
                return false;
            }

            if (IsBossMinion(npc.type))
                return false;

            if (npc.SpawnedFromStatue)
                return false;

            if (npc.type >= NPCID.None &&
                npc.type <
                    NPCID.Sets.BelongsToInvasionOldOnesArmy.Length &&
                NPCID.Sets.BelongsToInvasionOldOnesArmy[npc.type])
            {
                return false;
            }

            return true;
        }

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

        // =====================================================
        // REGULAR ENEMY LOB AND TOURNAMENT PACK DROPS
        // =====================================================

        private void DropNormalEnemyPacks(NPC npc)
        {
            float boost = 0f;

            // Use the last interacting player's card-drop bonus
            // when a valid player is available.
            int playerIndex = npc.lastInteraction;

            if (playerIndex >= 0 &&
                playerIndex < Main.maxPlayers &&
                Main.player[playerIndex].active)
            {
                boost = Main.player[playerIndex]
                    .GetModPlayer<CardDropPlayer>()
                    .CardDropBoost;
            }

            float commonChance = MathHelper.Clamp(
                PackDropConstants.CommonBase * (1f + boost),
                0f,
                1f
            );

            float rareChance = MathHelper.Clamp(
                PackDropConstants.RareBase * (1f + boost),
                0f,
                1f
            );

            float superChance = MathHelper.Clamp(
                PackDropConstants.SuperBase * (1f + boost),
                0f,
                1f
            );

            float ultraChance = MathHelper.Clamp(
                PackDropConstants.UltraBase * (1f + boost),
                0f,
                1f
            );

            if (Main.rand.NextFloat() < commonChance)
            {
                DropItem(
                    npc,
                    ModContent.ItemType<PackLOB_Common>()
                );
            }

            if (Main.rand.NextFloat() < rareChance)
            {
                DropItem(
                    npc,
                    ModContent.ItemType<PackLOB_Rare>()
                );
            }

            if (Main.rand.NextFloat() < superChance)
            {
                DropItem(
                    npc,
                    ModContent.ItemType<PackLOB_Super>()
                );
            }

            if (Main.rand.NextFloat() < ultraChance)
            {
                DropItem(
                    npc,
                    ModContent.ItemType<PackLOB_Ultra>()
                );
            }

            // Preserve the existing ordinary-enemy Tournament
            // Pack chance: same base probability as Ultra LOB.
            if (Main.rand.NextFloat() < ultraChance)
            {
                int roll = Main.rand.Next(3);
                int tournamentPackType;

                if (roll == 0)
                {
                    tournamentPackType =
                        ModContent.ItemType<TournamentPack1>();
                }
                else if (roll == 1)
                {
                    tournamentPackType =
                        ModContent.ItemType<TournamentPack2>();
                }
                else
                {
                    tournamentPackType =
                        ModContent.ItemType<TournamentPack3>();
                }

                DropItem(npc, tournamentPackType);
            }
        }

        // =====================================================
        // DROP CHANCES
        // =====================================================

        public static class PackDropConstants
        {
            public const float CommonBase = 1f / 20f;
            public const float RareBase = 1f / 40f;
            public const float SuperBase = 1f / 80f;
            public const float UltraBase = 1f / 200f;
        }
    }
}