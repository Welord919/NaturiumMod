using Microsoft.Xna.Framework;
using NaturiumMod.Content.BuffsDebuffs;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace NaturiumMod.Content.NPCs.MiniBosses
{
    public class SlashersMachete : ModItem
    {
        private const int RequiredChargeTicks = 60;
        private const float SpearSpeed = 11.5f;
        private const float ChargedDamageMultiplier = 2f;

        private bool isCharging;
        private bool chargeComplete;
        private int chargeTicks;

        public override string Texture =>
            "NaturiumMod/Assets/Items/Weapons/JasonMachete";

        public override void SetDefaults()
        {
            Item.width = 34;
            Item.height = 34;

            Item.damage = 54;
            Item.DamageType = DamageClass.Melee;
            Item.knockBack = 7.5f;
            Item.crit = 8;

            Item.useTurn = true;
            Item.useTime = 20;
            Item.useAnimation = 20;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.autoReuse = true;

            // Right-click firing is handled separately in HoldItem.
            Item.shoot = ProjectileID.None;
            Item.shootSpeed = 0f;

            Item.UseSound = SoundID.Item1;

            Item.rare = ItemRarityID.LightRed;
            Item.value = Item.buyPrice(gold: 8);
        }

        public override void HoldItem(Player player)
        {
            // Charge input and firing are controlled by the owning client.
            if (player.whoAmI != Main.myPlayer)
                return;

            if (!player.active || player.dead)
            {
                if (isCharging)
                    CancelCharge(player);

                return;
            }

            // Start charging whenever right-click is held.
            if (!isCharging && Main.mouseRight)
                BeginCharge(player);

            if (!isCharging)
                return;

            if (Main.mouseRight)
            {
                // Advance the one-second charge.
                if (chargeTicks < RequiredChargeTicks)
                {
                    chargeTicks++;

                    if (chargeTicks >= RequiredChargeTicks &&
                        !chargeComplete)
                    {
                        chargeComplete = true;

                        // Distinct sound when the spear is ready.
                        SoundEngine.PlaySound(
                            SoundID.MaxMana,
                            player.Center
                        );

                        SpawnChargedEffect(player);
                    }
                }

                // Update the visible spear's charge progress and aim.
                UpdateAimingSpear(player);

                return;
            }

            // Right-click has been released.
            bool fireSpear = chargeComplete;

            CancelCharge(player);

            // An incomplete charge is cancelled without firing.
            if (fireSpear)
                FireSpear(player);
        }

        public override void UpdateInventory(Player player)
        {
            // Cancel the charge if the item is switched away from
            // or the player dies while charging.
            if (isCharging &&
                (player.dead || player.HeldItem.type != Type))
            {
                CancelCharge(player);
            }
        }

        private void BeginCharge(Player player)
        {
            isCharging = true;
            chargeComplete = false;
            chargeTicks = 0;

            // Charge-start sound.
            SoundEngine.PlaySound(
                SoundID.Item1,
                player.Center
            );

            // Spawn a visible, harmless spear that tracks the cursor.
            Projectile.NewProjectile(
                player.GetSource_ItemUse(Item),
                player.MountedCenter,
                Vector2.Zero,
                ModContent.ProjectileType<SpikeProjectile>(),
                0,
                0f,
                player.whoAmI,
                2f,
                0f,
                0f
            );
        }

        private void UpdateAimingSpear(Player player)
        {
            int spearType =
                ModContent.ProjectileType<SpikeProjectile>();

            float progress = MathHelper.Clamp(
                chargeTicks / (float)RequiredChargeTicks,
                0f,
                1f
            );

            // ai[0] == 2 identifies the harmless aiming spear.
            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile spear = Main.projectile[i];

                if (!spear.active ||
                    spear.type != spearType ||
                    spear.owner != player.whoAmI ||
                    spear.ai[0] != 2f)
                {
                    continue;
                }

                spear.ai[1] = chargeComplete ? 1f : 0f;
                spear.ai[2] = progress;

                // Only synchronize when the spear becomes fully charged.
                if (chargeComplete && spear.ai[1] == 1f)
                    spear.netUpdate = true;
            }
        }

        private void SpawnChargedEffect(Player player)
        {
            // Burst of particles when the charge completes.
            for (int i = 0; i < 12; i++)
            {
                Vector2 velocity = new Vector2(
                    Main.rand.NextFloat(-2.5f, 2.5f),
                    Main.rand.NextFloat(-2.5f, 2.5f)
                );

                int dustIndex = Dust.NewDust(
                    player.MountedCenter - new Vector2(5f, 5f),
                    10,
                    10,
                    DustID.Torch,
                    velocity.X,
                    velocity.Y,
                    80,
                    new Color(210, 45, 25),
                    1.1f
                );

                Main.dust[dustIndex].noGravity = true;
            }
        }

        private void FireSpear(Player player)
        {
            Vector2 aim = Main.MouseWorld - player.MountedCenter;

            if (aim.LengthSquared() < 0.001f)
                aim = new Vector2(player.direction, 0f);

            Vector2 direction = Vector2.Normalize(aim);

            int damage = Math.Max(
                1,
                (int)(
                    player.GetWeaponDamage(Item) *
                    ChargedDamageMultiplier
                )
            );

            float knockback = player.GetWeaponKnockback(
                Item,
                Item.knockBack
            );

            Projectile.NewProjectile(
                player.GetSource_ItemUse(Item),
                player.MountedCenter,
                direction * SpearSpeed,
                ModContent.ProjectileType<SpikeProjectile>(),
                damage,
                knockback,
                player.whoAmI,
                0f
            );

            // Firing sound.
            SoundEngine.PlaySound(
                SoundID.Item71,
                player.Center
            );
        }

        private void CancelCharge(Player player)
        {
            isCharging = false;
            chargeComplete = false;
            chargeTicks = 0;

            // Remove the harmless aiming spear.
            int spearType =
                ModContent.ProjectileType<SpikeProjectile>();

            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile spear = Main.projectile[i];

                if (spear.active &&
                    spear.type == spearType &&
                    spear.owner == player.whoAmI &&
                    spear.ai[0] == 2f)
                {
                    spear.Kill();
                }
            }
        }
        public override void OnHitNPC(
        Player player,
        NPC target,
        NPC.HitInfo hit,
        int damageDone)
        {
            // Base 10% chance, increased by Torn Shirt if equipped.
            if (player.GetModPlayer<BleedProcPlayer>()
                .RollBleedChance(10))
            {
                ApplyBleed(target);
            }
        }

        private void ApplyBleed(NPC target)
        {
            target.AddBuff(
                ModContent.BuffType<BleedDebuff>(),
                300
            );

            var g = target.GetGlobalNPC<BleedDebuffNPC>();
            g.hasBleed = true;
        }
    }
}