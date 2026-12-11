using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using NaturiumMod.Content.Helpers;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using System;

namespace NaturiumMod.Content.Cards.LOB
{
    public class DarkMagician : BaseCardUltra
    {
        public override string Texture =>
            "NaturiumMod/Assets/Items/Cards/LOB/darkmagi";

        public override string CardSubtype => "Spellcaster";
        public override string CardAttribute => "Dark";

        public override void SetStaticDefaults()
        {
            Item.staff[Item.type] = true;
        }

        public override void SetDefaults()
        {
            base.SetDefaults();

            Item.channel = true;
            Item.consumable = false;
            Item.shoot = ModContent.ProjectileType<DarkMagicianStaff>();
            Item.DamageType = ModContent.GetInstance<CardDamage>();
            Item.damage = 50;
            Item.knockBack = 2f;
        }

        public override bool CanUseItem(Player player)
        {
            return !player.HasBuff(
                ModContent.BuffType<SummoningSickness>()
            );
        }
    }

    public abstract class DarkMagicianStaffBase : ModProjectile
    {
        public virtual DamageClass StaffDamageType =>
            DamageClass.Magic;

        // Charge
        public virtual int Tier2ChargeTime => 40;
        public virtual int Tier3ChargeTime => 80;

        // Mana
        public virtual int Tier1ManaCost => 10;
        public virtual int Tier2ManaCost => 30;
        public virtual int Tier3ManaCost => 60;

        // Burst
        public virtual int BurstShots => 3;
        public virtual int BurstDelay => 6;

        // Damage
        public virtual int GetTierDamageMultiplier(int tier)
        {
            return tier;
        }

        // Projectile
        public virtual float GetProjectileSpeed(int tier)
        {
            return 12f + tier * 2f;
        }

        public virtual float GetProjectileScale(int tier)
        {
            return 1f + (tier - 1) * 0.5f;
        }

        public virtual int GetProjectilePenetration(int tier)
        {
            return tier switch
            {
                1 => 5,
                2 => 4,
                3 => 2,
                _ => 1
            };
        }

        // Optional effects
        public virtual bool ApplySummoningSickness => false;

        public virtual int GetSummoningSickness(int tier)
        {
            return tier switch
            {
                1 => 10,
                2 => 30,
                3 => 60,
                _ => 10
            };
        }

        private int chargeTime;
        private int tier;

        private bool tier1Sound;
        private bool tier2Sound;
        private bool tier3Sound;

        public override void SetDefaults()
        {
            Projectile.width = 40;
            Projectile.height = 40;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 999999;
            Projectile.DamageType = StaffDamageType;
        }

        public override void AI()
        {
            Player player = Main.player[Projectile.owner];

            if (!player.active || player.dead)
            {
                Projectile.Kill();
                return;
            }

            player.heldProj = Projectile.whoAmI;
            player.itemTime = 2;
            player.itemAnimation = 2;

            Vector2 aim = (Main.MouseWorld - player.Center)
                .SafeNormalize(new Vector2(player.direction, 0f));

            Projectile.rotation = aim.ToRotation();
            Projectile.Center = player.Center;

            player.direction =
                Main.MouseWorld.X >= player.Center.X ? 1 : -1;

            player.itemRotation =
                Projectile.rotation * player.direction;

            chargeTime++;

            if (chargeTime < Tier2ChargeTime)
                tier = 1;
            else if (chargeTime < Tier3ChargeTime)
                tier = 2;
            else
                tier = 3;

            HandleChargeEffects();

            if (!player.channel)
            {
                Release(player);
            }
        }

        private void HandleChargeEffects()
        {
            if (tier == 1 && !tier1Sound)
            {
                tier1Sound = true;

                SoundEngine.PlaySound(
                    SoundID.Item29,
                    Projectile.Center
                );
            }

            if (tier == 2 && !tier2Sound)
            {
                tier2Sound = true;

                SoundEngine.PlaySound(
                    SoundID.Item29,
                    Projectile.Center
                );
            }

            if (tier == 3 && !tier3Sound)
            {
                tier3Sound = true;

                SoundEngine.PlaySound(
                    SoundID.Item74,
                    Projectile.Center
                );
            }

            int dustType = tier switch
            {
                1 => DustID.PurpleTorch,
                2 => DustID.Shadowflame,
                _ => DustID.MagicMirror
            };

            Dust.NewDust(
                Projectile.position,
                Projectile.width,
                Projectile.height,
                dustType
            );
        }

        private void Release(Player player)
        {
            int finalTier = tier;
            int manaCost = GetManaCost(finalTier);

            while (finalTier > 1 && player.statMana < manaCost)
            {
                finalTier--;
                manaCost = GetManaCost(finalTier);
            }

            if (player.statMana < manaCost)
            {
                SoundEngine.PlaySound(
                    SoundID.Dig,
                    Projectile.Center
                );

                Projectile.Kill();
                return;
            }

            player.statMana -= manaCost;
            player.manaRegenDelay = 60;

            FireBurst(player, finalTier);

            OnRelease(player, finalTier);

            Projectile.Kill();
        }

        private int GetManaCost(int currentTier)
        {
            return currentTier switch
            {
                1 => Tier1ManaCost,
                2 => Tier2ManaCost,
                3 => Tier3ManaCost,
                _ => Tier1ManaCost
            };
        }

        private int GetBurstDamage(int currentTier)
        {
            return Math.Max(
                1,
                (int)(
                    Projectile.damage *
                    GetTierDamageMultiplier(currentTier)
                )
            );
        }

        private void FireBurst(Player player, int currentTier)
        {
            for (int i = 0; i < BurstShots; i++)
            {
                Projectile.NewProjectile(
                    Projectile.GetSource_FromThis(),
                    Projectile.Center,
                    Vector2.Zero,
                    ModContent.ProjectileType<DarkMagicDelayedShot>(),
                    GetBurstDamage(currentTier),
                    Projectile.knockBack,
                    player.whoAmI,
                    currentTier,
                    i * BurstDelay,
                    Projectile.type
                );
            }
        }

        protected virtual void OnRelease(
            Player player,
            int currentTier)
        {
            if (ApplySummoningSickness)
            {
                player.AddBuff(
                    ModContent.BuffType<SummoningSickness>(),
                    GetSummoningSickness(currentTier)
                );
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D tex =
                TextureAssets.Projectile[Projectile.type].Value;

            Vector2 origin =
                new Vector2(20f, tex.Height / 2f);

            Main.EntitySpriteDraw(
                tex,
                Projectile.Center - Main.screenPosition,
                null,
                lightColor,
                Projectile.rotation,
                origin,
                1f,
                Projectile.direction == 1
                    ? SpriteEffects.None
                    : SpriteEffects.FlipHorizontally,
                0
            );

            return false;
        }

        public static DarkMagicianStaffBase GetProfile(
            int projectileType)
        {
            return ModContent.GetModProjectile(projectileType)
                as DarkMagicianStaffBase;
        }
    }

    public class DarkMagicianStaff : DarkMagicianStaffBase
    {
        public override string Texture =>
            "NaturiumMod/Assets/Items/Cards/LOB/DMStaff";

        public override DamageClass StaffDamageType =>
            ModContent.GetInstance<CardDamage>();

        public override bool ApplySummoningSickness => true;

        protected override void OnRelease(
            Player player,
            int currentTier)
        {
            base.OnRelease(player, currentTier);

            // Shared Ultra Rare consumption logic.
            // Monster Reborn protection is handled by BaseCardUltra.
            BaseCardUltra.ConsumeUltraCard(
                player,
                ModContent.ItemType<DarkMagician>()
            );
        }
    }

    public class DarkMagicDelayedShot : ModProjectile
    {
        public override string Texture =>
            "Terraria/Images/Projectile_" + ProjectileID.None;

        public override void SetDefaults()
        {
            Projectile.width = 2;
            Projectile.height = 2;
            Projectile.timeLeft = 200;
            Projectile.tileCollide = false;
            Projectile.hide = true;
            Projectile.DamageType = DamageClass.Magic;
        }

        public override void OnSpawn(IEntitySource source)
        {
            DarkMagicianStaffBase profile =
                DarkMagicianStaffBase.GetProfile(
                    (int)Projectile.ai[2]
                );

            if (profile != null)
                Projectile.DamageType = profile.StaffDamageType;
        }

        public override void AI()
        {
            int tier = (int)Projectile.ai[0];
            int delay = (int)Projectile.ai[1];

            if (Projectile.timeLeft == 200 - delay)
            {
                FireRealProjectile(tier);
                Projectile.Kill();
            }
        }

        private void FireRealProjectile(int tier)
        {
            Player player = Main.player[Projectile.owner];

            DarkMagicianStaffBase profile =
                DarkMagicianStaffBase.GetProfile(
                    (int)Projectile.ai[2]
                );

            float speed = profile?.GetProjectileSpeed(tier)
                ?? (12f + tier * 2f);

            float scale = profile?.GetProjectileScale(tier)
                ?? (1f + (tier - 1) * 0.5f);

            DamageClass damageType =
                profile?.StaffDamageType
                ?? DamageClass.Magic;

            Vector2 direction =
                (Main.MouseWorld - player.Center)
                .SafeNormalize(Vector2.UnitX);

            int proj = Projectile.NewProjectile(
                Projectile.GetSource_FromThis(),
                player.Center,
                direction * speed,
                ModContent.ProjectileType<DarkMagicBolt>(),
                Projectile.damage,
                Projectile.knockBack,
                player.whoAmI,
                tier,
                0f,
                Projectile.ai[2]
            );

            if (proj >= 0 && proj < Main.maxProjectiles)
            {
                Main.projectile[proj].scale = scale;
                Main.projectile[proj].DamageType = damageType;
                Main.projectile[proj].netUpdate = true;
            }
        }
    }

    public class DarkMagicBolt : ModProjectile
    {
        public override string Texture =>
            "NaturiumMod/Assets/Items/Cards/LOB/DMagic";

        public override void SetDefaults()
        {
            Projectile.width = 12;
            Projectile.height = 12;
            Projectile.friendly = true;
            Projectile.tileCollide = true;
            Projectile.penetrate = -1;
            Projectile.DamageType = DamageClass.Magic;
        }

        public override void OnSpawn(IEntitySource source)
        {
            int tier = (int)Projectile.ai[0];
            int staffType = (int)Projectile.ai[2];

            DarkMagicianStaffBase profile =
                DarkMagicianStaffBase.GetProfile(staffType);

            Projectile.DamageType =
                profile?.StaffDamageType
                ?? DamageClass.Magic;

            Projectile.penetrate =
                profile?.GetProjectilePenetration(tier)
                ?? (tier switch
                {
                    1 => 5,
                    2 => 4,
                    3 => 2,
                    _ => 1
                });
        }

        public override void ModifyDamageHitbox(
            ref Rectangle hitbox)
        {
            float s = Projectile.scale * 1.5f;

            Vector2 center = hitbox.Center.ToVector2();

            hitbox.Width =
                (int)(Projectile.width * s);

            hitbox.Height =
                (int)(Projectile.height * s);

            hitbox.X =
                (int)(center.X - hitbox.Width / 2f);

            hitbox.Y =
                (int)(center.Y - hitbox.Height / 2f);
        }

        public override void AI()
        {
            Projectile.rotation += 0.25f;

            if (Projectile.scale < 1.3f)
            {
                Dust.NewDust(
                    Projectile.position,
                    Projectile.width,
                    Projectile.height,
                    DustID.PurpleTorch
                );
            }
            else if (Projectile.scale < 1.8f)
            {
                Dust.NewDust(
                    Projectile.position,
                    Projectile.width,
                    Projectile.height,
                    DustID.Shadowflame
                );
            }
            else
            {
                Dust.NewDust(
                    Projectile.position,
                    Projectile.width,
                    Projectile.height,
                    DustID.MagicMirror
                );
            }
        }
    }
}