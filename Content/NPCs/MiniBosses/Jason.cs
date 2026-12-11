using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

namespace NaturiumMod.Content.NPCs.MiniBosses
{
    /// <summary>
    /// Jason, a slow mini-boss that appears during Blood Moons
    /// and Solar Eclipses.
    ///
    /// Required texture:
    /// Assets/NPCs/JasonSpirit.png (8 vertically stacked frames).
    ///
    /// All of Jason's attack timing, collision hitboxes, and
    /// projectile spawning are controlled by this NPC class.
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
        private const int SpearChargeTicks = 60;
        private const int SpearRecoveryTicks = 8;

        private const int PhaseCooldownTicks = 60 * 60;

        private const float PhaseTriggerDistance = 430f;

        // Jason's ranged attack.
        private const float SpearProjectileSpeed = 11.5f;
        private const int SpearProjectileDamage = 46;
        private const float SpearProjectileKnockback = 2.5f;

        // Jason's enlarged normal slash hitbox.
        private const int SlashHitboxWidth = 136;
        private const int SlashHitboxHeight = 100;
        private const float SlashHitboxForwardOffset = 26f;

        // Jason's enlarged teleport lunge hitbox.
        private const int LungeHitboxWidth = 160;
        private const int LungeHitboxHeight = 116;
        private const float LungeHitboxForwardOffset = 42f;

        public override string Texture =>
            "NaturiumMod/Assets/NPCs/JasonSpirit";

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 8;

            NPCID.Sets.NPCBestiaryDrawModifiers drawModifiers =
                new NPCID.Sets.NPCBestiaryDrawModifiers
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

            NPC.lifeMax = 3000;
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
            if (spawnInfo.SpawnTileY >= Main.worldSurface ||
                NPC.AnyNPCs(Type))
            {
                return 0f;
            }

            if (Main.bloodMoon && !Main.dayTime)
            {
                if (ModContent.GetInstance<JasonSpawnSystem>()
                    .SpawnedDuringCurrentBloodMoon)
                {
                    return 0f;
                }

                return 0.035f;
            }

            if (Main.eclipse && Main.dayTime)
                return 0.045f;

            return 0f;
        }

        public override void OnSpawn(
            Terraria.DataStructures.IEntitySource source)
        {
            if (Main.bloodMoon)
            {
                ModContent.GetInstance<JasonSpawnSystem>()
                    .RegisterBloodMoonSpawn();
            }
        }

        public override void AI()
        {
            // Continuously emit a small black ghost trail.
            SpawnPurpleMist();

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

            // Spear attack cooldown.
            if (NPC.ai[2] > 0f)
                NPC.ai[2]--;

            // Teleport attack cooldown.
            if (NPC.ai[3] > 0f)
                NPC.ai[3]--;

            // Melee recovery cooldown.
            if (NPC.localAI[0] > 0f)
                NPC.localAI[0]--;

            float horizontalDistance =
                target.Center.X - NPC.Center.X;

            float distance =
                Vector2.Distance(target.Center, NPC.Center);

            NPC.direction = horizontalDistance >= 0f ? 1 : -1;
            NPC.spriteDirection = NPC.direction;

            switch ((int)NPC.ai[0])
            {
                // -------------------------------------------------
                // STATE 0: STALKING
                // -------------------------------------------------
                case StateStalking:
                    {
                        NPC.alpha = 0;

                        MoveSlowlyToward(target);

                        // Teleport behind the player when far away.
                        if (distance >= PhaseTriggerDistance &&
                            NPC.ai[3] <= 0f)
                        {
                            SetState(StatePhaseSmoke);

                            NPC.ai[3] = PhaseCooldownTicks;
                            NPC.velocity.X = 0f;
                            NPC.netUpdate = true;

                            break;
                        }

                        // Ranged spear attack.
                        // Jason begins a separate one-second charge.
                        if (NPC.ai[2] <= 0f &&
                            distance >= 150f &&
                            distance <= 520f &&
                            System.Math.Abs(
                                target.Center.Y - NPC.Center.Y) <= 150f)
                        {
                            SetState(StateSpearWindup);

                            NPC.ai[2] = SpearCooldownTicks;
                            NPC.velocity.X *= 0.35f;
                            NPC.netUpdate = true;

                            break;
                        }

                        // Normal melee slash.
                        if (System.Math.Abs(horizontalDistance) <= 66f &&
                            System.Math.Abs(
                                target.Center.Y - NPC.Center.Y) <= 58f &&
                            NPC.localAI[0] <= 0f)
                        {
                            SetState(StateMeleeWindup);

                            NPC.velocity.X *= 0.25f;
                            NPC.netUpdate = true;
                        }

                        break;
                    }

                // -------------------------------------------------
                // STATE 1: NORMAL SLASH
                // -------------------------------------------------
                case StateMeleeWindup:
                    {
                        // Disable contact damage during the windup.
                        NPC.damage = 0;
                        NPC.velocity.X *= 0.78f;

                        NPC.ai[1]++;

                        // Active attack window.
                        // ModifyCollisionData enlarges the hitbox.
                        if (NPC.ai[1] >= 23f &&
                            NPC.ai[1] <= 30f)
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
                    }

                // -------------------------------------------------
                // STATE 2: CHARGED RANGED SPEAR ATTACK
                // -------------------------------------------------
                case StateSpearWindup:
                    {
                        NPC.damage = 0;
                        NPC.velocity.X *= 0.82f;

                        NPC.ai[1]++;

                        // Sound when Jason starts charging.
                        if (NPC.ai[1] == 1f &&
                            Main.netMode != NetmodeID.Server)
                        {
                            SoundEngine.PlaySound(
                                SoundID.Item1,
                                NPC.Center
                            );
                        }

                        // Keep facing the target throughout the charge.
                        NPC.direction =
                            target.Center.X >= NPC.Center.X ? 1 : -1;

                        NPC.spriteDirection = NPC.direction;

                        // Charge for one full second: 60 ticks.
                        if (NPC.ai[1] == SpearChargeTicks)
                        {
                            // Sound when Jason fires the spear.
                            if (Main.netMode != NetmodeID.Server)
                            {
                                SoundEngine.PlaySound(
                                    SoundID.Item71,
                                    NPC.Center
                                );
                            }

                            // Spawn hostile projectiles on the server
                            // or in single-player, never on multiplayer
                            // clients.
                            if (Main.netMode != NetmodeID.MultiplayerClient)
                            {
                                Vector2 origin = NPC.Center +
                                    new Vector2(
                                        NPC.direction * 15f,
                                        14f
                                    );

                                Vector2 aim =
                                    (target.Center - origin)
                                    .SafeNormalize(
                                        new Vector2(NPC.direction, 0f)
                                    );

                                Vector2 velocity =
                                    aim * SpearProjectileSpeed;

                                // ai[0] = 1 marks this as Jason's
                                // hostile spear in SpikeProjectile.
                                Projectile.NewProjectile(
                                    NPC.GetSource_FromAI(),
                                    origin,
                                    velocity,
                                    ModContent.ProjectileType<SpikeProjectile>(),
                                    SpearProjectileDamage,
                                    SpearProjectileKnockback,
                                    Main.myPlayer,
                                    1f
                                );

                                NPC.netUpdate = true;
                            }
                        }

                        // Brief recovery after firing.
                        if (NPC.ai[1] >=
                            SpearChargeTicks + SpearRecoveryTicks)
                        {
                            SetState(StateStalking);
                        }

                        break;
                    }

                // -------------------------------------------------
                // STATE 3: TELEPORT SMOKE
                // -------------------------------------------------
                case StatePhaseSmoke:
                    {
                        NPC.damage = 0;
                        NPC.velocity = Vector2.Zero;

                        NPC.ai[1]++;

                        NPC.alpha = (int)MathHelper.Clamp(
                            NPC.ai[1] * 14f,
                            0f,
                            245f
                        );

                        SpawnSmoke();

                        if (NPC.ai[1] >= 20f)
                        {
                            float behindX = target.Center.X -
                                (target.direction == 0
                                    ? NPC.direction
                                    : target.direction) * 52f;

                            behindX = MathHelper.Clamp(
                                behindX,
                                32f,
                                Main.maxTilesX * 16f - 32f
                            );

                            NPC.position = new Vector2(
                                behindX - NPC.width * 0.5f,
                                target.Bottom.Y - NPC.height
                            );

                            NPC.velocity = Vector2.Zero;

                            NPC.direction =
                                target.Center.X >= NPC.Center.X ? 1 : -1;

                            NPC.spriteDirection = NPC.direction;
                            NPC.netUpdate = true;

                            SetState(StatePhaseWindup);
                        }

                        break;
                    }

                // -------------------------------------------------
                // STATE 4: TELEPORT ATTACK WINDUP
                // -------------------------------------------------
                case StatePhaseWindup:
                    {
                        NPC.damage = 0;
                        NPC.velocity.X *= 0.65f;

                        NPC.ai[1]++;

                        NPC.alpha = (int)MathHelper.Clamp(
                            245f - NPC.ai[1] * 7f,
                            0f,
                            245f
                        );

                        SpawnSmoke();

                        NPC.direction =
                            target.Center.X >= NPC.Center.X ? 1 : -1;

                        NPC.spriteDirection = NPC.direction;

                        if (NPC.ai[1] >= 35f)
                        {
                            NPC.alpha = 0;

                            SetState(StatePhaseSwing);
                            NPC.netUpdate = true;
                        }

                        break;
                    }

                // -------------------------------------------------
                // STATE 5: TELEPORT LUNGE
                // -------------------------------------------------
                case StatePhaseSwing:
                    {
                        NPC.alpha = 0;
                        NPC.ai[1]++;

                        NPC.direction =
                            target.Center.X >= NPC.Center.X ? 1 : -1;

                        NPC.spriteDirection = NPC.direction;

                        // The lunge only deals contact damage during
                        // its active six-tick attack window.
                        if (NPC.ai[1] >= 1f &&
                            NPC.ai[1] <= 6f)
                        {
                            NPC.damage = 112;
                            NPC.velocity.X = NPC.direction * 8.2f;
                        }
                        else
                        {
                            NPC.damage = 0;
                            NPC.velocity.X *= 0.78f;
                        }

                        if (NPC.ai[1] >= 13f)
                        {
                            NPC.damage = NPC.defDamage;
                            NPC.localAI[0] = 55f;

                            SetState(StateStalking);
                        }

                        break;
                    }
            }

            // Jump when walking into a wall.
            if (NPC.collideX &&
                NPC.velocity.Y == 0f &&
                (int)NPC.ai[0] == StateStalking)
            {
                NPC.velocity.Y = -6.5f;
            }

            Lighting.AddLight(
                NPC.Center,
                0.08f,
                0.07f,
                0.09f
            );
        }

        // ---------------------------------------------------------
        // ENLARGED SLASH AND LUNGE HITBOXES
        // ---------------------------------------------------------

        public override bool ModifyCollisionData(
            Rectangle victimHitbox,
            ref int immunityCooldownSlot,
            ref MultipliableFloat damageMultiplier,
            ref Rectangle npcHitbox)
        {
            int state = (int)NPC.ai[0];
            float timer = NPC.ai[1];

            bool slashActive =
                state == StateMeleeWindup &&
                timer >= 23f &&
                timer <= 30f;

            bool lungeActive =
                state == StatePhaseSwing &&
                timer >= 1f &&
                timer <= 6f;

            // Use Jason's ordinary collision box outside the
            // active slash and lunge attack windows.
            if (!slashActive && !lungeActive)
                return true;

            int hitboxWidth;
            int hitboxHeight;
            float forwardOffset;

            if (lungeActive)
            {
                hitboxWidth = LungeHitboxWidth;
                hitboxHeight = LungeHitboxHeight;
                forwardOffset = LungeHitboxForwardOffset;
            }
            else
            {
                hitboxWidth = SlashHitboxWidth;
                hitboxHeight = SlashHitboxHeight;
                forwardOffset = SlashHitboxForwardOffset;
            }

            // Shift the collision box forward in the direction
            // Jason is facing so the attack reaches farther out.
            Vector2 hitboxCenter = NPC.Center + new Vector2(
                NPC.direction * (
                    NPC.width * 0.5f + forwardOffset
                ),
                -4f
            );

            npcHitbox = new Rectangle(
                (int)(hitboxCenter.X - hitboxWidth * 0.5f),
                (int)(hitboxCenter.Y - hitboxHeight * 0.5f),
                hitboxWidth,
                hitboxHeight
            );

            return true;
        }

        public override void ModifyHitPlayer(
            Player target,
            ref Player.HurtModifiers modifiers)
        {
            // Jason's teleport lunge deals 25% extra damage.
            if ((int)NPC.ai[0] == StatePhaseSwing &&
                NPC.ai[1] >= 1f &&
                NPC.ai[1] <= 6f)
            {
                modifiers.SourceDamage *= 1.25f;
            }
        }

        // ---------------------------------------------------------
        // MOVEMENT AND STATE HELPERS
        // ---------------------------------------------------------

        private void MoveSlowlyToward(Player target)
        {
            float deltaX = target.Center.X - NPC.Center.X;

            float desiredSpeed =
                System.Math.Sign(deltaX) * 1.45f;

            if (System.Math.Abs(deltaX) < 48f)
                desiredSpeed = 0f;

            NPC.velocity.X = MathHelper.Lerp(
                NPC.velocity.X,
                desiredSpeed,
                0.075f
            );
        }

        private void SetState(int state)
        {
            NPC.ai[0] = state;
            NPC.ai[1] = 0f;
        }

        // ---------------------------------------------------------
        // BLACK GHOST MIST
        // ---------------------------------------------------------

        private void SpawnPurpleMist()
        {
            if (Main.netMode == NetmodeID.Server)
                return;

            if (Main.rand.NextBool(2))
                return;

            float relativeX = Main.rand.NextFloat(-0.15f, 1.15f);
            float relativeY = Main.rand.NextFloat(0.92f, 1.16f);

            Vector2 spawnPosition = NPC.position + new Vector2(
                NPC.width * relativeX,
                NPC.height * relativeY
            );

            float side = relativeX < 0.5f ? -1f : 1f;

            float driftX =
                -NPC.velocity.X * 0.30f +
                side * Main.rand.NextFloat(0.05f, 0.30f) +
                Main.rand.NextFloat(-0.12f, 0.12f);

            float driftY = Main.rand.NextFloat(0.10f, 0.45f);

            Color blackMist = Main.rand.NextBool(3)
                ? new Color(12, 12, 14)
                : new Color(3, 3, 4);

            int dustIndex = Dust.NewDust(
                spawnPosition,
                2,
                2,
                DustID.Smoke,
                driftX,
                driftY,
                150,
                blackMist,
                Main.rand.NextFloat(0.45f, 0.75f)
            );

            Dust mist = Main.dust[dustIndex];

            mist.noGravity = true;
            mist.fadeIn = 0f;
            mist.velocity = new Vector2(driftX, driftY);
        }

        private void SpawnSmoke()
        {
            if (Main.netMode == NetmodeID.Server ||
                !Main.rand.NextBool(2))
            {
                return;
            }

            int dustIndex = Dust.NewDust(
                NPC.position,
                NPC.width,
                NPC.height,
                DustID.Smoke,
                Main.rand.NextFloat(-0.45f, 0.45f),
                Main.rand.NextFloat(-0.65f, 0.15f),
                150,
                new Color(3, 3, 4),
                Main.rand.NextFloat(0.55f, 0.85f)
            );

            Main.dust[dustIndex].noGravity = true;
        }

        // ---------------------------------------------------------
        // SPRITE ANIMATION
        // ---------------------------------------------------------

        public override void FindFrame(int frameHeight)
        {
            int state = (int)NPC.ai[0];
            int frame;

            // Sprite sheet:
            // Frames 1-3: walking
            // Frames 4-6: charging
            // Frame 7: lunge
            // Frame 8: spear raised

            if (state == StateSpearWindup)
            {
                frame = 7;
            }
            else if (state == StatePhaseSwing ||
                     (state == StateMeleeWindup &&
                      NPC.ai[1] >= 23f &&
                      NPC.ai[1] <= 30f))
            {
                frame = 6;
            }
            else if (state == StatePhaseWindup ||
                     state == StateMeleeWindup)
            {
                float ticksPerChargeFrame =
                    state == StatePhaseWindup ? 12f : 10f;

                int chargeFrame =
                    (int)(NPC.ai[1] / ticksPerChargeFrame);

                frame = 3 +
                    (int)MathHelper.Clamp(chargeFrame, 0, 2);
            }
            else if (state == StatePhaseSmoke)
            {
                frame = 0;
            }
            else if (System.Math.Abs(NPC.velocity.X) > 0.25f)
            {
                NPC.frameCounter += 1.0;

                frame = (int)(NPC.frameCounter / 12.0) % 3;
            }
            else
            {
                NPC.frameCounter = 0;
                frame = 0;
            }

            NPC.frame.Y = frame * frameHeight;
        }

        // ---------------------------------------------------------
        // DROPS
        // ---------------------------------------------------------

        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(
                ItemDropRule.Common(ItemID.ZombieArm, 2)
            );

            npcLoot.Add(
                ItemDropRule.Common(ItemID.Nail, 2, 20, 45)
            );

            npcLoot.Add(
                ItemDropRule.Common(
                    ModContent.ItemType<SlashersMachete>(),
                    4
                )
            );

            npcLoot.Add(
                ItemDropRule.Common(
                    ModContent.ItemType<TornShirt>(),
                    4
                )
            );

            npcLoot.Add(
                ItemDropRule.CoinsBasedOnNPCValue(Type)
            );
        }
    }
}