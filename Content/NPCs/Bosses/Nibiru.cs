using Microsoft.Xna.Framework;
using NaturiumMod.Content.Items.Materials;
using NaturiumMod.Content.Projectiles;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

namespace NaturiumMod.Content.NPCs
{
    public class Nibiru : ModNPC
    {
        private const float WaveOneHealth = 0.75f;
        private const float WaveThreeHealth = 0.25f;

        private const float ClassicPhaseTwoHealth = 0.50f;
        private const float ExpertPhaseTwoHealth = 0.65f;

        private const int FormationInterval = 60 * 60;

        private const int NormalHeadFirstInterval = 240;
        private const int NormalHeadSecondInterval = 150;

        private const int NormalHeadFirstLimit = 3;
        private const int NormalHeadSecondLimit = 5;

        private const float HeadLimitDistance = 1800f;

        private const int PhaseTwoRockCount = 16;
        private const float PhaseTwoRockSpeed = 8.5f;
        private const int PhaseTwoRockDamage = 24;

        private const int PhaseOneDefense = 26;
        private const int PhaseTwoDefense = 14;

        private const int PhaseOneDamage = 32;
        private const int PhaseTwoDamage = 46;

        private int normalHeadSpawnTimer;
        private int formationSpawnTimer;

        private bool firstFormationSpawned;
        private bool phaseTwoFormationSpawned;
        private bool finalFormationSpawned;
        private bool phaseTwoEffectsStarted;

        private static readonly SoundStyle SummonSound =
            new SoundStyle("NaturiumMod/Assets/Sounds/Summon");

        public override string Texture =>
            "NaturiumMod/Assets/NPCs/NibiruDown";

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 1;

            NPCID.Sets.TrailingMode[Type] = 3;
            NPCID.Sets.TrailCacheLength[Type] = 4;
        }

        public override void SetDefaults()
        {
            // Keep vanilla Eye of Cthulhu movement, dashes,
            // and internal phase transition.
            NPC.CloneDefaults(NPCID.EyeofCthulhu);

            AIType = NPCID.EyeofCthulhu;
            NPC.aiStyle = NPCAIStyleID.EyeOfCthulhu;

            NPC.width = 110;
            NPC.height = 110;

            NPC.boss = true;
            NPC.npcSlots = 10f;

            // Base stats; tModLoader may scale these by difficulty
            // and multiplayer boss scaling.
            NPC.lifeMax = 7000;

            NPC.defDamage = PhaseOneDamage;
            NPC.damage = PhaseOneDamage;
            NPC.defense = PhaseOneDefense;

            NPC.knockBackResist = 0f;
            NPC.value = Item.buyPrice(gold: 10);

            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.lavaImmune = true;

            NPC.HitSound = SoundID.NPCHit4;
            NPC.DeathSound = SoundID.NPCDeath14;

            Music = MusicID.Boss1;
        }

        public override void OnSpawn(
            Terraria.DataStructures.IEntitySource source)
        {
            normalHeadSpawnTimer = 0;
            formationSpawnTimer = 0;

            firstFormationSpawned = false;
            phaseTwoFormationSpawned = false;
            finalFormationSpawned = false;
            phaseTwoEffectsStarted = false;
        }

        private float GetPhaseTwoThreshold()
        {
            return Main.expertMode
                ? ExpertPhaseTwoHealth
                : ClassicPhaseTwoHealth;
        }

        private bool IsSecondPhase()
        {
            return NPC.life <=
                NPC.lifeMax * GetPhaseTwoThreshold();
        }

        public override void AI()
        {
            NPC.TargetClosest(faceTarget: true);

            if (NPC.target < 0 ||
                NPC.target >= Main.maxPlayers)
            {
                return;
            }

            Player target = Main.player[NPC.target];

            if (!target.active || target.dead)
                return;

            float lifeRatio =
                NPC.life / (float)NPC.lifeMax;

            bool secondPhase = IsSecondPhase();

            // ---------------------------------------------
            // PHASE TWO: SOUND AND ROCK BURST
            // ---------------------------------------------

            if (secondPhase && !phaseTwoEffectsStarted)
            {
                phaseTwoEffectsStarted = true;

                // Summon plays only for Nibiru's phase transition.
                if (Main.netMode != NetmodeID.Server)
                {
                    SoundEngine.PlaySound(
                        SummonSound,
                        NPC.Center
                    );

                    SpawnSecondPhaseBurst();
                }

                SpawnSecondPhaseRockBurst();

                // The phase-two formation is 12 heads:
                // 4 close orbiters and 8 distant orbiters.
                SpawnHeadFormation(target, 3);

                // Avoid spawning a second 12-head wave on the
                // same tick if a large hit crossed both thresholds.
                if (lifeRatio <= WaveThreeHealth)
                    finalFormationSpawned = true;

                // Begin a fresh one-minute period for the
                // repeating eight-head formations.
                formationSpawnTimer = 0;

                NPC.netUpdate = true;
            }

            // ---------------------------------------------
            // FIRST FORMATION AT 75% HEALTH
            // ---------------------------------------------

            if (!secondPhase &&
                !firstFormationSpawned &&
                lifeRatio <= WaveOneHealth)
            {
                firstFormationSpawned = true;
                formationSpawnTimer = 0;

                SpawnHeadFormation(target, 1);

                NPC.netUpdate = true;
            }

            // ---------------------------------------------
            // REPEATING ORBITAL FORMATIONS
            // ---------------------------------------------

            if (firstFormationSpawned)
            {
                // Only count down the repeating timer while
                // we are below 75% and before the phase shift.
                if (!secondPhase && lifeRatio <= WaveOneHealth)
                {
                    formationSpawnTimer++;

                    if (formationSpawnTimer >= FormationInterval)
                    {
                        formationSpawnTimer = 0;
                        SpawnHeadFormation(target, 1);
                    }
                }
                else if (secondPhase && phaseTwoFormationSpawned)
                {
                    formationSpawnTimer++;

                    if (formationSpawnTimer >= FormationInterval)
                    {
                        formationSpawnTimer = 0;

                        // Phase two repeats only the 8 distant heads.
                        SpawnHeadFormation(target, 2);
                    }
                }
            }

            // The first phase-two frame spawned its 12-head wave.
            if (secondPhase)
                phaseTwoFormationSpawned = true;

            // ---------------------------------------------
            // FINAL 12-HEAD WAVE AT 25%
            // ---------------------------------------------

            if (!finalFormationSpawned &&
                lifeRatio <= WaveThreeHealth)
            {
                finalFormationSpawned = true;

                SpawnHeadFormation(target, 3);

                NPC.netUpdate = true;
            }

            // Normal chasing heads remain separate from orbiters.
            UpdateNormalHeadSpawning(target, secondPhase);

            ReplaceServantsWithNibiruHeads(target);
        }

        // =====================================================
        // POST-AI STATS
        // Apply after vanilla AI so phase-two defense is retained.
        // =====================================================

        public override void PostAI()
        {
            bool secondPhase = IsSecondPhase();

            NPC.defense = secondPhase
                ? PhaseTwoDefense
                : PhaseOneDefense;

            NPC.defDamage = secondPhase
                ? PhaseTwoDamage
                : PhaseOneDamage;

            NPC.HitSound = secondPhase
                ? SoundID.NPCHit41
                : SoundID.NPCHit4;

            if (!secondPhase ||
                Main.netMode == NetmodeID.Server)
            {
                return;
            }

            Lighting.AddLight(
                NPC.Center,
                0.75f,
                0.32f,
                0.06f
            );

            // Continuous yellow, orange, and red aura.
            for (int i = 0; i < 5; i++)
            {
                float angle = Main.rand.NextFloat(
                    0f,
                    MathHelper.TwoPi
                );

                Vector2 radial = angle.ToRotationVector2();

                Vector2 position = NPC.Center + new Vector2(
                    radial.X * Main.rand.NextFloat(35f, 65f),
                    radial.Y * Main.rand.NextFloat(35f, 65f)
                );

                Color color;

                int choice = Main.rand.Next(3);

                if (choice == 0)
                    color = new Color(255, 225, 35);
                else if (choice == 1)
                    color = new Color(255, 125, 15);
                else
                    color = new Color(235, 35, 20);

                Vector2 velocity =
                    radial * Main.rand.NextFloat(0.6f, 2.2f);

                int dustIndex = Dust.NewDust(
                    position,
                    5,
                    5,
                    DustID.Torch,
                    velocity.X,
                    velocity.Y,
                    45,
                    color,
                    Main.rand.NextFloat(0.9f, 1.5f)
                );

                Main.dust[dustIndex].noGravity = true;
            }
        }

        // =====================================================
        // NORMAL CHASING HEADS
        // =====================================================

        private void UpdateNormalHeadSpawning(
            Player target,
            bool secondPhase)
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;

            float lifeRatio =
                NPC.life / (float)NPC.lifeMax;

            if (lifeRatio > WaveOneHealth)
            {
                normalHeadSpawnTimer = 0;
                return;
            }

            normalHeadSpawnTimer++;

            int interval = secondPhase
                ? NormalHeadSecondInterval
                : NormalHeadFirstInterval;

            if (normalHeadSpawnTimer < interval)
                return;

            normalHeadSpawnTimer = 0;

            int maxHeads = secondPhase
                ? NormalHeadSecondLimit
                : NormalHeadFirstLimit;

            if (CountNearbyNormalHeads() >= maxHeads)
                return;

            Vector2 direction =
                (target.Center - NPC.Center)
                .SafeNormalize(Vector2.UnitX);

            Vector2 spawnPosition =
                NPC.Center + direction * 55f;

            if (Main.netMode != NetmodeID.Server)
                SpawnSpitEffect(spawnPosition);

            int index = NPC.NewNPC(
                NPC.GetSource_FromAI(),
                (int)(spawnPosition.X - 16f),
                (int)(spawnPosition.Y - 16f),
                ModContent.NPCType<NibiruHead>(),
                0,
                0f,
                0f,
                0f,
                0f,
                target.whoAmI
            );

            if (index >= 0 && index < Main.maxNPCs)
            {
                NPC head = Main.npc[index];

                head.target = target.whoAmI;
                head.netUpdate = true;
            }
        }

        private int CountNearbyNormalHeads()
        {
            int count = 0;

            float maxDistanceSquared =
                HeadLimitDistance * HeadLimitDistance;

            int headType =
                ModContent.NPCType<NibiruHead>();

            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC head = Main.npc[i];

                if (!head.active || head.type != headType)
                    continue;

                if (((int)head.ai[2] & NibiruHead.FlagOrbit) != 0)
                    continue;

                if (Vector2.DistanceSquared(
                    head.Center,
                    NPC.Center
                ) <= maxDistanceSquared)
                {
                    count++;
                }
            }

            return count;
        }

        // =====================================================
        // SPECIAL ORBITING FORMATIONS
        // =====================================================

        private void SpawnHeadFormation(
            Player target,
            int formation)
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;

            int count;

            if (formation == 1)
                count = 4;
            else if (formation == 2)
                count = 8;
            else if (formation == 3)
                count = 12;
            else
                return;

            float startAngle =
                Main.rand.NextFloat(0f, MathHelper.TwoPi);

            int flags = NibiruHead.FlagOrbit;

            if (formation == 1)
            {
                flags |=
                    NibiruHead.FlagArmored |
                    NibiruHead.FlagRapidFire;
            }

            for (int i = 0; i < count; i++)
            {
                float angle;
                float radius;
                int individualFlags = flags;

                if (formation == 1)
                {
                    angle = startAngle +
                        MathHelper.TwoPi * i / 4f;

                    radius = 230f;
                }
                else if (formation == 2)
                {
                    angle = startAngle +
                        MathHelper.TwoPi * i / 8f;

                    radius = 420f;
                }
                else if (i < 4)
                {
                    angle = startAngle +
                        MathHelper.TwoPi * i / 4f;

                    radius = 220f;
                }
                else
                {
                    int farIndex = i - 4;

                    angle = startAngle +
                        MathHelper.TwoPi * farIndex / 8f;

                    radius = 440f;
                }

                Vector2 offset =
                    angle.ToRotationVector2() * radius;

                Vector2 spawnCenter =
                    target.Center + offset;

                int index = NPC.NewNPC(
                    NPC.GetSource_FromAI(),
                    (int)(spawnCenter.X - 16f),
                    (int)(spawnCenter.Y - 16f),
                    ModContent.NPCType<NibiruHead>(),
                    0,
                    angle,
                    radius,
                    individualFlags,
                    0f,
                    target.whoAmI
                );

                if (index < 0 || index >= Main.maxNPCs)
                    continue;

                NPC head = Main.npc[index];

                head.Center = spawnCenter;
                head.target = target.whoAmI;
                head.netUpdate = true;
            }
        }

        // =====================================================
        // SERVANT CONVERSION
        // =====================================================

        private void ReplaceServantsWithNibiruHeads(Player target)
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;

            if (NPC.AnyNPCs(NPCID.EyeofCthulhu))
                return;

            float maxDistanceSquared =
                HeadLimitDistance * HeadLimitDistance;

            int headType =
                ModContent.NPCType<NibiruHead>();

            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC servant = Main.npc[i];

                if (!servant.active ||
                    servant.type != NPCID.ServantofCthulhu)
                {
                    continue;
                }

                if (Vector2.DistanceSquared(
                    servant.Center,
                    NPC.Center
                ) > maxDistanceSquared)
                {
                    continue;
                }

                servant.Transform(headType);

                // No orbit flag: this head will chase the player.
                servant.ai[0] = 0f;
                servant.ai[1] = 0f;
                servant.ai[2] = 0f;
                servant.ai[3] = 0f;

                servant.target = target.whoAmI;
                servant.netUpdate = true;
            }
        }

        // =====================================================
        // RADIAL PHASE-TWO ROCK BURST
        // =====================================================

        private void SpawnSecondPhaseRockBurst()
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;

            int rockType =
                ModContent.ProjectileType<NibiruRockProjectile>();

            for (int i = 0; i < 16; i++)
            {
                float angle = MathHelper.TwoPi * i / 16f;

                Vector2 direction = angle.ToRotationVector2();

                Projectile.NewProjectile(
                    NPC.GetSource_FromAI(),
                    NPC.Center,
                    direction * PhaseTwoRockSpeed,
                    rockType,
                    PhaseTwoRockDamage,
                    2f,
                    Main.myPlayer
                );
            }
        }

        private void SpawnSecondPhaseBurst()
        {
            for (int i = 0; i < 30; i++)
            {
                float angle = MathHelper.TwoPi * i / 30f;

                Vector2 direction = angle.ToRotationVector2();

                Color color;

                if (i % 3 == 0)
                    color = new Color(255, 230, 30);
                else if (i % 3 == 1)
                    color = new Color(255, 125, 15);
                else
                    color = new Color(235, 30, 20);

                float speed = Main.rand.NextFloat(2f, 5f);

                int index = Dust.NewDust(
                    NPC.Center - new Vector2(5f, 5f),
                    10,
                    10,
                    DustID.Torch,
                    direction.X * speed,
                    direction.Y * speed,
                    35,
                    color,
                    Main.rand.NextFloat(1.2f, 1.8f)
                );

                Main.dust[index].noGravity = true;
            }
        }

        private void SpawnSpitEffect(Vector2 position)
        {
            SoundEngine.PlaySound(SoundID.Dig, position);

            for (int i = 0; i < 7; i++)
            {
                Vector2 velocity = new Vector2(
                    Main.rand.NextFloat(-1.5f, 1.5f),
                    Main.rand.NextFloat(-1.5f, 1.5f)
                );

                int index = Dust.NewDust(
                    position - new Vector2(5f, 5f),
                    10,
                    10,
                    DustID.Smoke,
                    velocity.X,
                    velocity.Y,
                    110,
                    new Color(95, 85, 105),
                    Main.rand.NextFloat(0.7f, 1.0f)
                );

                Main.dust[index].noGravity = true;
            }
        }

        // =====================================================
        // LOOT
        // =====================================================
        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            int pack1 = ModContent.Find<ModItem>(
                "NaturiumMod/TournamentPack1"
            ).Type;

            int pack2 = ModContent.Find<ModItem>(
                "NaturiumMod/TournamentPack2"
            ).Type;

            int pack3 = ModContent.Find<ModItem>(
                "NaturiumMod/TournamentPack3"
            ).Type;

            // Exclusive Tournament Pack drops:
            // Pack 1 = 50%, Pack 2 = 25%, Pack 3 = 13%.
            npcLoot.Add(
                ItemDropRule.SequentialRulesNotScalingWithLuck(
                    1,
                    ItemDropRule.NotScalingWithLuck(pack1, 2),
                    ItemDropRule.NotScalingWithLuck(pack2, 2),
                    ItemDropRule.NotScalingWithLuckWithNumerator(
                        pack3,
                        25,
                        13
                    )
                )
            );
            int theiaMaterial = ModContent.Find<ModItem>("NaturiumMod/Theiamaterial").Type;

            npcLoot.Add(
                ItemDropRule.Common(
                    theiaMaterial,
                    1,
                    25,
                    35
                )
            );

            npcLoot.Add(
                ItemDropRule.Common(
                    ModContent.ItemType<NibiricCrystal>(), 1, 35, 45)
            );

            npcLoot.Add(
                ItemDropRule.Common(ItemID.Meteorite, 1, 35, 45)
            );

            npcLoot.Add(
                ItemDropRule.Common(ItemID.FallenStar, 1, 1, 10)
            );

            npcLoot.Add(
                ItemDropRule.Common(ItemID.HealingPotion, 1, 8, 15)
            );

            npcLoot.Add(
                ItemDropRule.CoinsBasedOnNPCValue(Type)
            );

        }
    }
}