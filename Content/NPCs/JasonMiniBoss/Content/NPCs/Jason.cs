using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using NaturiumMod.Content.Items.Accessories;
using NaturiumMod.Content.Items.Weapons;
using NaturiumMod.Content.Projectiles;
using NaturiumMod.Content.Systems;

namespace NaturiumMod.Content.NPCs
{
    /// <summary>
    /// Jason, a slow mini-boss that can appear during Blood Moons and Solar Eclipses.
    /// Required texture: Assets/NPCs/Jason.png (8 vertically stacked animation frames).
    /// </summary>
    public class Jason : ModNPC
    {
        private const int StateStalking = 0;
        private const int StateMeleeWindup = 1;
        private const int StateSpearWindup = 2;
        private const int StatePhaseSmoke = 3;
        private const int StatePhaseWindup = 4;
        private const int StatePhaseSwing = 5;

        private const int SpearCooldownTicks = 10 * 60;
        private const int PhaseCooldownTicks = 60 * 60;
        private const float PhaseTriggerDistance = 430f;

        public override string Texture => "NaturiumMod/Assets/NPCs/JasonSpirit";

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 8;
            NPCID.Sets.NPCBestiaryDrawModifiers drawModifiers = new NPCID.Sets.NPCBestiaryDrawModifiers
            {
                Velocity = 1f,
                Direction = 1
            };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, drawModifiers);
        }

        public override void SetDefaults()
        {
            NPC.width = 50;
            NPC.height = 82;
            NPC.damage = 62;
            NPC.defDamage = 62;
            NPC.lifeMax = 6500;
            NPC.defense = 34;
            NPC.knockBackResist = 0.05f;
            NPC.value = Item.buyPrice(gold: 4);
            NPC.aiStyle = -1;
            NPC.boss = false;
            NPC.npcSlots = 2f;
            NPC.noGravity = false;
            NPC.noTileCollide = false;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath2;
            NPC.alpha = 0;
        }

        public override float SpawnChance(NPCSpawnInfo spawnInfo)
        {
            // Keep him on the surface, and prevent another Jason spawning while one is alive.
            if (spawnInfo.SpawnTileY >= Main.worldSurface || NPC.AnyNPCs(Type))
                return 0f;

            if (Main.bloodMoon && !Main.dayTime)
            {
                if (ModContent.GetInstance<JasonSpawnSystem>().SpawnedDuringCurrentBloodMoon)
                    return 0f;

                return 0.035f;
            }

            if (Main.eclipse && Main.dayTime)
                return 0.045f;

            return 0f;
        }

        public override void OnSpawn(Terraria.DataStructures.IEntitySource source)
        {
            if (Main.bloodMoon)
                ModContent.GetInstance<JasonSpawnSystem>().RegisterBloodMoonSpawn();
        }

        public override void AI()
        {
            NPC.TargetClosest(faceTarget: true);

            if (NPC.target < 0 || NPC.target >= Main.maxPlayers)
            {
                NPC.velocity.X *= 0.8f;
                NPC.timeLeft = 10;
                return;
            }

            Player target = Main.player[NPC.target];
            if (!target.active || target.dead)
            {
                NPC.velocity.X *= 0.8f;
                NPC.timeLeft = 10;
                return;
            }

            NPC.timeLeft = 750;
            NPC.damage = NPC.defDamage;

            if (NPC.ai[2] > 0f)
                NPC.ai[2]--;
            if (NPC.ai[3] > 0f)
                NPC.ai[3]--;
            if (NPC.localAI[0] > 0f)
                NPC.localAI[0]--;

            float horizontalDistance = target.Center.X - NPC.Center.X;
            float distance = Vector2.Distance(target.Center, NPC.Center);
            NPC.direction = horizontalDistance >= 0f ? 1 : -1;
            NPC.spriteDirection = NPC.direction;

            switch ((int)NPC.ai[0])
            {
                case StateStalking:
                    NPC.alpha = 0;
                    MoveSlowlyToward(target);

                    // Long-range phase is Jason's signature move and has a 60-second cooldown.
                    if (distance >= PhaseTriggerDistance && NPC.ai[3] <= 0f)
                    {
                        SetState(StatePhaseSmoke);
                        NPC.ai[3] = PhaseCooldownTicks;
                        NPC.velocity.X = 0f;
                        NPC.netUpdate = true;
                        break;
                    }

                    // Throw a spear when the player is outside melee range. Cooldown begins on windup.
                    if (NPC.ai[2] <= 0f && distance >= 150f && distance <= 520f &&
                        System.Math.Abs(target.Center.Y - NPC.Center.Y) <= 150f)
                    {
                        SetState(StateSpearWindup);
                        NPC.ai[2] = SpearCooldownTicks;
                        NPC.velocity.X *= 0.35f;
                        NPC.netUpdate = true;
                        break;
                    }

                    if (System.Math.Abs(horizontalDistance) <= 66f &&
                        System.Math.Abs(target.Center.Y - NPC.Center.Y) <= 58f &&
                        NPC.localAI[0] <= 0f)
                    {
                        SetState(StateMeleeWindup);
                        NPC.velocity.X *= 0.25f;
                        NPC.netUpdate = true;
                    }
                    break;

                case StateMeleeWindup:
                    NPC.damage = 0;
                    NPC.velocity.X *= 0.78f;
                    NPC.ai[1]++;

                    // Short telegraphed machete-like swing.
                    if (NPC.ai[1] >= 23f && NPC.ai[1] <= 30f)
                    {
                        NPC.damage = NPC.defDamage;
                        NPC.velocity.X = NPC.direction * 3.2f;
                    }

                    if (NPC.ai[1] >= 34f)
                    {
                        NPC.localAI[0] = 38f;
                        SetState(StateStalking);
                    }
                    break;

                case StateSpearWindup:
                    NPC.damage = 0;
                    NPC.velocity.X *= 0.82f;
                    NPC.ai[1]++;

                    // Throw at the end of a clear windup. Spawn only on the server/single-player authority.
                    if (NPC.ai[1] == 34f && Main.netMode != NetmodeID.MultiplayerClient)
                    {
                        Vector2 origin = NPC.Center + new Vector2(NPC.direction * 15f, -16f);
                        Vector2 aim = (target.Center - origin).SafeNormalize(new Vector2(NPC.direction, 0f));
                        Vector2 speed = aim * 11.5f;

                        Projectile.NewProjectile(
                            NPC.GetSource_FromAI(),
                            origin,
                            speed,
                            ModContent.ProjectileType<JasonsSpearProjectile>(),
                            46,
                            2.5f,
                            Main.myPlayer
                        );

                        NPC.netUpdate = true;
                    }

                    if (NPC.ai[1] >= 42f)
                        SetState(StateStalking);
                    break;

                case StatePhaseSmoke:
                    NPC.damage = 0;
                    NPC.velocity = Vector2.Zero;
                    NPC.ai[1]++;
                    NPC.alpha = (int)MathHelper.Clamp(NPC.ai[1] * 14f, 0f, 245f);
                    SpawnSmoke();

                    if (NPC.ai[1] >= 20f)
                    {
                        // Teleport just behind the player, opposite the direction they're facing.
                        float behindX = target.Center.X - (target.direction == 0 ? NPC.direction : target.direction) * 52f;
                        behindX = MathHelper.Clamp(behindX, 32f, Main.maxTilesX * 16f - 32f);
                        NPC.position = new Vector2(behindX - NPC.width * 0.5f, target.Bottom.Y - NPC.height);
                        NPC.velocity = Vector2.Zero;
                        NPC.direction = target.Center.X >= NPC.Center.X ? 1 : -1;
                        NPC.spriteDirection = NPC.direction;
                        NPC.netUpdate = true;
                        SetState(StatePhaseWindup);
                    }
                    break;

                case StatePhaseWindup:
                    NPC.damage = 0;
                    NPC.velocity.X *= 0.65f;
                    NPC.ai[1]++;
                    NPC.alpha = (int)MathHelper.Clamp(245f - NPC.ai[1] * 7f, 0f, 245f);
                    SpawnSmoke();
                    NPC.direction = target.Center.X >= NPC.Center.X ? 1 : -1;
                    NPC.spriteDirection = NPC.direction;

                    // Longer, more threatening windup after the teleport.
                    if (NPC.ai[1] >= 35f)
                    {
                        NPC.alpha = 0;
                        SetState(StatePhaseSwing);
                        NPC.netUpdate = true;
                    }
                    break;

                case StatePhaseSwing:
                    NPC.alpha = 0;
                    NPC.ai[1]++;
                    NPC.damage = 112;
                    NPC.direction = target.Center.X >= NPC.Center.X ? 1 : -1;
                    NPC.spriteDirection = NPC.direction;

                    if (NPC.ai[1] <= 6f)
                        NPC.velocity.X = NPC.direction * 8.2f;
                    else
                        NPC.velocity.X *= 0.78f;

                    if (NPC.ai[1] >= 13f)
                    {
                        NPC.damage = NPC.defDamage;
                        NPC.localAI[0] = 55f;
                        SetState(StateStalking);
                    }
                    break;
            }

            // Jump a little to get over terrain instead of constantly walking into walls.
            if (NPC.collideX && NPC.velocity.Y == 0f &&
                (int)NPC.ai[0] == StateStalking)
            {
                NPC.velocity.Y = -6.5f;
            }

            Lighting.AddLight(NPC.Center, 0.08f, 0.07f, 0.09f);
        }

        private void MoveSlowlyToward(Player target)
        {
            float deltaX = target.Center.X - NPC.Center.X;
            float desiredSpeed = System.Math.Sign(deltaX) * 1.45f;

            if (System.Math.Abs(deltaX) < 48f)
                desiredSpeed = 0f;

            NPC.velocity.X = MathHelper.Lerp(NPC.velocity.X, desiredSpeed, 0.075f);
        }

        private void SetState(int state)
        {
            NPC.ai[0] = state;
            NPC.ai[1] = 0f;
        }

        private void SpawnSmoke()
        {
            if (Main.rand.NextBool(2))
            {
                int dustIndex = Dust.NewDust(
                    NPC.position,
                    NPC.width,
                    NPC.height,
                    DustID.Smoke,
                    Main.rand.NextFloat(-1.2f, 1.2f),
                    Main.rand.NextFloat(-1.8f, 0.6f),
                    70,
                    new Color(28, 25, 34),
                    Main.rand.NextFloat(1.2f, 1.9f)
                );
                Main.dust[dustIndex].noGravity = true;
            }
        }

        public override void FindFrame(int frameHeight)
        {
            int frame;
            int state = (int)NPC.ai[0];

            if (state == StateSpearWindup)
                frame = 5;
            else if (state == StateMeleeWindup)
                frame = 6;
            else if (state == StatePhaseWindup || state == StatePhaseSwing || state == StatePhaseSmoke)
                frame = 7;
            else if (System.Math.Abs(NPC.velocity.X) > 0.25f)
            {
                NPC.frameCounter += 1.0;
                frame = (int)(NPC.frameCounter / 7.0) % 4;
            }
            else
                frame = 4;

            NPC.frame.Y = frame * frameHeight;
        }

        public override void ModifyHitPlayer(Player target, ref Player.HurtModifiers modifiers)
        {
            if ((int)NPC.ai[0] == StatePhaseSwing)
                modifiers.SourceDamage *= 1.25f;
        }

        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            // General Blood Moon / Solar Eclipse-themed drops.
            npcLoot.Add(ItemDropRule.Common(ItemID.ZombieArm, 2));
            npcLoot.Add(ItemDropRule.Common(ItemID.Nail, 2, 20, 45));
            npcLoot.Add(ItemDropRule.Common(ItemID.BrokenHeroSword, 8));
            npcLoot.Add(ItemDropRule.Common(ItemID.MoonStone, 10));

            // Jason's two unique drops have independent chances.
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<SlashersMachete>(), 4));
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<TornFlannel>(), 4));
            npcLoot.Add(ItemDropRule.CoinsBasedOnNPCValue(Type));
        }
    }
}
