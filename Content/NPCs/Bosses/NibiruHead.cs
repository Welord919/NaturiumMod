using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using NaturiumMod.Content.Projectiles;

namespace NaturiumMod.Content.NPCs
{
    public class NibiruHead : ModNPC
    {
        // NPC.ai[0] = orbit angle
        // NPC.ai[1] = orbit radius
        // NPC.ai[2] = behavior flags
        // NPC.ai[3] = transformation sound marker

        public const int FlagArmored = 1;
        public const int FlagRapidFire = 2;
        public const int FlagOrbit = 4;

        public const float TransformationSoundMarker = 9876f;

        private const float NormalChaseSpeed = 9f;
        private const float PhaseTwoChaseSpeed = 11f;

        private const float NormalOrbitSpeed = 0.022f;
        private const float PhaseTwoOrbitSpeed = 0.035f;

        private const int NormalCooldown = 130;
        private const int RapidCooldown = 55;

        private const int PhaseTwoNormalCooldown = 85;
        private const int PhaseTwoRapidCooldown = 40;

        private const float NormalFireChance = 0.30f;
        private const float RapidFireChance = 0.75f;

        private const float PhaseTwoNormalChance = 0.50f;
        private const float PhaseTwoRapidChance = 0.80f;

        private int rockShotTimer;
        private bool rockTimerInitialized;
        private bool transformationSoundPlayed;

        private static readonly SoundStyle SummonSound =
            new SoundStyle("NaturiumMod/Assets/Sounds/Summon");

        public override string Texture =>
            $"Terraria/Images/NPC_{NPCID.MeteorHead}";

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] =
                Main.npcFrameCount[NPCID.MeteorHead];
        }

        public override void SetDefaults()
        {
            NPC.CloneDefaults(NPCID.MeteorHead);

            NPC.aiStyle = -1;
            AIType = 0;
            AnimationType = NPCID.MeteorHead;

            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.knockBackResist = 0.1f;
        }

        public override void AI()
        {
            if (!transformationSoundPlayed &&
                NPC.ai[3] == TransformationSoundMarker)
            {
                transformationSoundPlayed = true;

                if (Main.netMode != NetmodeID.Server)
                {
                    SoundEngine.PlaySound(
                        SummonSound,
                        NPC.Center
                    );
                }
            }

            // The first formation's armored heads gain double defense.
            if (NPC.localAI[3] == 0f)
            {
                if (HasFlag(FlagArmored))
                {
                    NPC.defense =
                        System.Math.Max(1, NPC.defDefense) * 2;
                }

                NPC.localAI[3] = 1f;
            }

            NPC.TargetClosest(faceTarget: false);

            if (NPC.target < 0 ||
                NPC.target >= Main.maxPlayers)
            {
                NPC.velocity *= 0.9f;
                return;
            }

            Player target = Main.player[NPC.target];

            if (!target.active || target.dead)
            {
                NPC.velocity *= 0.9f;
                return;
            }

            bool phaseTwo = IsNibiruInSecondPhase();
            bool orbiting = HasFlag(FlagOrbit);
            bool rapidFire = HasFlag(FlagRapidFire);

            // Normal heads chase directly.
            // Formation heads orbit the player.
            if (orbiting)
                UpdateOrbitMovement(target, phaseTwo);
            else
                UpdateChaseMovement(target, phaseTwo);

            // Server owns hostile NPC projectile spawning.
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;

            if (!rockTimerInitialized)
            {
                rockShotTimer = Main.rand.Next(20, 50);
                rockTimerInitialized = true;
            }

            int cooldown;
            float fireChance;

            if (phaseTwo)
            {
                cooldown = rapidFire
                    ? PhaseTwoRapidCooldown
                    : PhaseTwoNormalCooldown;

                fireChance = rapidFire
                    ? PhaseTwoRapidChance
                    : PhaseTwoNormalChance;
            }
            else
            {
                cooldown = rapidFire
                    ? RapidCooldown
                    : NormalCooldown;

                fireChance = rapidFire
                    ? RapidFireChance
                    : NormalFireChance;
            }

            rockShotTimer++;

            if (rockShotTimer < cooldown)
                return;

            rockShotTimer = 0;

            if (Main.rand.NextFloat() >= fireChance)
                return;

            ShootRock(target, phaseTwo);
        }

        private bool HasFlag(int flag)
        {
            return (((int)NPC.ai[2]) & flag) != 0;
        }

        private bool IsNibiruInSecondPhase()
        {
            int nibiruType = ModContent.NPCType<Nibiru>();

            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC boss = Main.npc[i];

                if (!boss.active || boss.type != nibiruType)
                    continue;

                return boss.life <= boss.lifeMax * 0.5f;
            }

            return false;
        }

        private void UpdateChaseMovement(
            Player target,
            bool phaseTwo)
        {
            Vector2 direction =
                (target.Center - NPC.Center)
                .SafeNormalize(Vector2.UnitY);

            NPC.velocity = direction *
                (phaseTwo
                    ? PhaseTwoChaseSpeed
                    : NormalChaseSpeed);

            NPC.direction = direction.X >= 0f ? 1 : -1;
            NPC.spriteDirection = NPC.direction;
        }

        private void UpdateOrbitMovement(
            Player target,
            bool phaseTwo)
        {
            float angularSpeed = phaseTwo
                ? PhaseTwoOrbitSpeed
                : NormalOrbitSpeed;

            if (NPC.localAI[2] == 0f)
            {
                NPC.localAI[2] =
                    NPC.whoAmI % 2 == 0 ? 1f : -1f;
            }

            float orbitDirection = NPC.localAI[2];

            NPC.ai[0] += angularSpeed * orbitDirection;

            if (NPC.ai[0] >= MathHelper.TwoPi)
                NPC.ai[0] -= MathHelper.TwoPi;

            if (NPC.ai[0] < 0f)
                NPC.ai[0] += MathHelper.TwoPi;

            float radius = NPC.ai[1] > 0f
                ? NPC.ai[1]
                : 240f;

            Vector2 radial = NPC.ai[0].ToRotationVector2();

            Vector2 orbitPosition =
                target.Center + radial * radius;

            Vector2 tangent = new Vector2(
                -radial.Y,
                radial.X
            ) * radius * angularSpeed * orbitDirection;

            Vector2 correction =
                (orbitPosition - NPC.Center) * 0.12f;

            Vector2 desiredVelocity =
                target.velocity + tangent + correction;

            float maxSpeed = phaseTwo ? 15f : 11f;

            if (desiredVelocity.LengthSquared() >
                maxSpeed * maxSpeed)
            {
                desiredVelocity =
                    Vector2.Normalize(desiredVelocity) * maxSpeed;
            }

            NPC.velocity = desiredVelocity;

            NPC.direction =
                target.Center.X >= NPC.Center.X ? 1 : -1;

            NPC.spriteDirection = NPC.direction;
        }

        private void ShootRock(Player target, bool phaseTwo)
        {
            Vector2 direction =
                (target.Center - NPC.Center)
                .SafeNormalize(Vector2.UnitY);

            float speed = phaseTwo ? 9f : 7.5f;
            int damage = phaseTwo ? 20 : 16;

            Projectile.NewProjectile(
                NPC.GetSource_FromAI(),
                NPC.Center,
                direction * speed,
                ModContent.ProjectileType<NibiruRockProjectile>(),
                damage,
                1.5f,
                Main.myPlayer
            );

            NPC.netUpdate = true;
        }
    }
}