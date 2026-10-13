using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using NaturiumMod.Content.Helpers;
using NaturiumMod.Content.Items.CardSpecific.Accessories;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace NaturiumMod.Content.Items.Cards.LOB.UltraRares
{
    public class BEWD : BaseCardUltra
    {
        public override string Texture =>
            "NaturiumMod/Assets/Items/Cards/LOB/BEWD";

        public override string CardSubtype => "Dragon";
        public override string CardAttribute => "Light";

        public override void SetDefaults()
        {
            base.SetDefaults();

            Item.damage = 80;

            // BEWD is consumed manually through BaseCardUltra.
            // Prevent Terraria from consuming it a second time.
            Item.consumable = false;
        }

        // Count Blue-Eyes White Dragons in the player's inventory.
        private int CountBEWD(Player player)
        {
            int count = 0;
            int bewdType = ModContent.ItemType<BEWD>();

            foreach (Item item in player.inventory)
            {
                if (item.type == bewdType)
                    count += item.stack;
            }

            return count;
        }

        public override bool? UseItem(Player player)
        {
            bool hasCloak =
                player.GetModPlayer<KaibaPlayer>().KaibasCloakEquipped;

            bool isDragon =
                WeaponTag.ItemTags.TryGetValue(Type, out var tags) &&
                tags.Contains("Dragon");

            // Summoning sickness.
            int duration = 480;

            if (hasCloak && isDragon)
                duration = (int)(duration * 0.5f);

            player.AddBuff(
                ModContent.BuffType<SummoningSickness>(),
                duration
            );

            int bewdCount = CountBEWD(player);

            // =====================================================
            // TRIPLE SHOT
            // =====================================================

            if (hasCloak && bewdCount >= 3)
            {
                // Shared Ultra Rare consumption and Monster Reborn logic.
                // Monster Reborn protects BEWD from being consumed.
                BaseCardUltra.ConsumeUltraCard(
                    player,
                    Type,
                    3
                );

                float[] angles =
                {
                    0f,
                    MathHelper.ToRadians(10f),
                    MathHelper.ToRadians(-10f)
                };

                foreach (float angle in angles)
                {
                    Projectile.NewProjectile(
                        Item.GetSource_FromThis(),
                        player.Center,
                        Vector2.Zero,
                        ModContent.ProjectileType<DragonBurstCharge>(),
                        player.GetWeaponDamage(Item),
                        Item.knockBack,
                        player.whoAmI,
                        ai0: 0f,
                        ai1: angle,
                        ai2: 0f // 0 = Card
                    );
                }

                return true;
            }

            // =====================================================
            // NORMAL SHOT
            // =====================================================

            // Shared Ultra Rare consumption and Monster Reborn logic.
            BaseCardUltra.ConsumeUltraCard(
                player,
                Type,
                1
            );

            if (player.whoAmI == Main.myPlayer)
            {
                Projectile.NewProjectile(
                    Item.GetSource_FromThis(),
                    player.Center,
                    Vector2.Zero,
                    ModContent.ProjectileType<DragonBurstCharge>(),
                    player.GetWeaponDamage(Item),
                    Item.knockBack,
                    player.whoAmI,
                    ai0: 0f,
                    ai1: 0f,
                    ai2: 0f // 0 = Card
                );
            }

            return true;
        }
    }


    // =============================================================
    // BLUE-EYES BURST STREAM
    // =============================================================

    public class BurstStream : ModProjectile
    {
        public override string Texture =>
            "NaturiumMod/Assets/Items/Cards/LOB/BurstStream";

        public override void SetDefaults()
        {
            Projectile.width = 1000;
            Projectile.height = 40;

            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 60;

            // Default to Card damage.
            Projectile.DamageType =
                ModContent.GetInstance<CardDamage>();

            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
        }

        public override void ModifyHitNPC(
            NPC target,
            ref NPC.HitModifiers modifiers)
        {
            Player player = Main.player[Projectile.owner];

            var modPlayer =
                player.GetModPlayer<WeaponBoostPlayer>();

            if (modPlayer.activeBoosts.TryGetValue(
                    "KaibaBoost",
                    out bool active) &&
                active)
            {
                modifiers.SourceDamage *= 1.10f;
            }
        }

        public override void AI()
        {
            Player player = Main.player[Projectile.owner];

            Projectile.Center = player.Center;

            // ai[2]:
            // 0 = BEWD Card
            // 1 = BEWD Crystal

            if (Projectile.ai[2] == 1f)
            {
                Projectile.DamageType = DamageClass.Magic;
            }
            else
            {
                Projectile.DamageType =
                    ModContent.GetInstance<CardDamage>();
            }

            float angleOffset = Projectile.ai[0];
            float storedRot = Projectile.ai[1];

            Vector2 baseDir;

            if (Projectile.timeLeft == 60)
            {
                baseDir = storedRot.ToRotationVector2();
            }
            else
            {
                baseDir =
                    (Main.MouseWorld - player.Center)
                    .SafeNormalize(Vector2.UnitX);
            }

            Vector2 finalDir =
                baseDir.RotatedBy(angleOffset);

            Projectile.velocity = finalDir;
            Projectile.rotation = finalDir.ToRotation();

            Lighting.AddLight(
                Projectile.Center,
                0.3f,
                0.4f,
                1f
            );
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D tex =
                TextureAssets.Projectile[Projectile.type].Value;

            Vector2 origin =
                new Vector2(0, tex.Height / 2f);

            Main.EntitySpriteDraw(
                tex,
                Projectile.Center - Main.screenPosition,
                null,
                Color.White,
                Projectile.rotation,
                origin,
                1f,
                SpriteEffects.None,
                0
            );

            return false;
        }

        public override bool? Colliding(
            Rectangle projHitbox,
            Rectangle targetHitbox)
        {
            float collisionPoint = 0f;

            return Collision.CheckAABBvLineCollision(
                targetHitbox.TopLeft(),
                targetHitbox.Size(),
                Projectile.Center,
                Projectile.Center + Projectile.velocity * 2000f,
                40f,
                ref collisionPoint
            );
        }
    }


    // =============================================================
    // BLUE-EYES BURST CHARGE
    // =============================================================

    public class DragonBurstCharge : ModProjectile
    {
        public override string Texture =>
            "NaturiumMod/Assets/Projectiles/Blank";

        public override void SetDefaults()
        {
            Projectile.width = 40;
            Projectile.height = 40;

            Projectile.friendly = false;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 120;

            // Default to Card damage.
            Projectile.DamageType =
                ModContent.GetInstance<CardDamage>();
        }

        public override void AI()
        {
            Player player = Main.player[Projectile.owner];

            Projectile.Center = player.Center;

            // ai[2]:
            // 0 = BEWD Card
            // 1 = BEWD Crystal

            if (Projectile.ai[2] == 1f)
            {
                Projectile.DamageType = DamageClass.Magic;
            }
            else
            {
                Projectile.DamageType =
                    ModContent.GetInstance<CardDamage>();
            }

            if (Projectile.ai[0] == 0)
            {
                SoundEngine.PlaySound(
                    SoundID.Roar with
                    {
                        Pitch = -0.4f,
                        Volume = 1.2f
                    },
                    Projectile.Center
                );
            }

            Projectile.ai[0]++;

            // Charge dust.
            for (int i = 0; i < 4; i++)
            {
                Dust d = Dust.NewDustDirect(
                    Projectile.position,
                    Projectile.width,
                    Projectile.height,
                    DustID.BlueCrystalShard,
                    Main.rand.NextFloat(-3, 3),
                    Main.rand.NextFloat(-3, 3),
                    150,
                    Color.White,
                    1.8f
                );

                d.noGravity = true;
            }

            Lighting.AddLight(
                Projectile.Center,
                0.3f,
                0.4f,
                1f
            );

            // Fire the Burst Stream after charging.
            if (Projectile.ai[0] == 60 &&
                Main.myPlayer == Projectile.owner)
            {
                float angleOffset = Projectile.ai[1];

                Vector2 baseDir =
                    (Main.MouseWorld - player.Center)
                    .SafeNormalize(Vector2.UnitX);

                Vector2 finalDir =
                    baseDir.RotatedBy(angleOffset);

                Projectile.NewProjectile(
                    Projectile.GetSource_FromThis(),
                    player.Center,
                    finalDir,
                    ModContent.ProjectileType<BurstStream>(),
                    Projectile.damage,
                    Projectile.knockBack,
                    player.whoAmI,
                    ai0: angleOffset,
                    ai1: finalDir.ToRotation(),
                    ai2: Projectile.ai[2]
                );
            }
        }
    }
}