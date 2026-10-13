using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using NaturiumMod.Content.Items.Weapons;

namespace NaturiumMod.Content.Projectiles
{
    /// <summary>
    /// Charging and lunge projectile for Slasher's Machete.
    /// It reuses NaturiumMod's existing bleed buff if its class is named
    /// Bleed, Bleeding, BleedBuff, BleedingBuff, BleedDebuff, or BleedingDebuff.
    /// No new bleed status is created here.
    /// Required texture: Assets/Items/Weapons/SlashersMachete.png.
    /// </summary>
    public class SlashersMacheteChargeProjectile : ModProjectile
    {
        private const int MaxChargeTicks = 90;
        private const int BleedDurationTicks = 240;
        private static int cachedBleedBuffType = -1;
        private static bool checkedForBleedBuff;

        public override string Texture => "NaturiumMod/Assets/Items/Weapons/JasonsSpike";

        public override void SetDefaults()
        {
            Projectile.width = 68;
            Projectile.height = 42;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = 3;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 2;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
            Projectile.ownerHitCheck = false;
        }

        public override bool? CanDamage()
        {
            return Projectile.ai[2] >= 1f ? null : false;
        }

        public override void AI()
        {
            Player player = Main.player[Projectile.owner];
            if (!player.active || player.dead)
            {
                Projectile.Kill();
                return;
            }

            if (Projectile.ai[2] == 0f)
            {
                // Keep the blade anchored in front of the player while charging.
                Projectile.timeLeft = 2;
                if (player.whoAmI == Main.myPlayer)
                {
                    Vector2 aim = Main.MouseWorld - player.MountedCenter;
                    if (aim.LengthSquared() > 0.01f)
                        Projectile.ai[1] = aim.ToRotation();

                    // Periodically sync the aimed direction while charging in multiplayer.
                    if (Main.GameUpdateCount % 6 == 0)
                        Projectile.netUpdate = true;
                }

                Vector2 direction = Projectile.ai[1].ToRotationVector2();
                Projectile.velocity = Vector2.Zero;
                Projectile.Center = player.MountedCenter + direction * 30f;
                Projectile.rotation = Projectile.ai[1];
                Projectile.spriteDirection = direction.X >= 0f ? 1 : -1;

                if (player.channel && player.HeldItem.type == ModContent.ItemType<SlashersMachete>())
                {
                    Projectile.ai[0] = Math.Min(MaxChargeTicks, Projectile.ai[0] + 1f);
                    Projectile.scale = 0.9f + 0.18f * (Projectile.ai[0] / MaxChargeTicks);
                    Lighting.AddLight(Projectile.Center, 0.10f, 0.045f, 0.025f);
                    if (Projectile.ai[0] % 15f == 0f && Main.rand.NextBool(2))
                    {
                        int dustIndex = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height,
                            DustID.Smoke, 0f, -1f, 100, new Color(55, 20, 20), 0.8f);
                        Main.dust[dustIndex].noGravity = true;
                    }
                }
                else
                {
                    BeginLunge(player);
                }
            }
            else
            {
                Projectile.rotation = Projectile.velocity.ToRotation();
                Projectile.spriteDirection = Projectile.velocity.X >= 0f ? 1 : -1;
                Projectile.velocity *= 0.985f;
                Lighting.AddLight(Projectile.Center, 0.12f, 0.035f, 0.025f);

                if (Projectile.timeLeft <= 1 || Projectile.velocity.LengthSquared() < 1f)
                    Projectile.Kill();
            }
        }

        private void BeginLunge(Player player)
        {
            float chargeRatio = MathHelper.Clamp(Projectile.ai[0] / MaxChargeTicks, 0f, 1f);
            Vector2 direction = Projectile.ai[1].ToRotationVector2().SafeNormalize(Vector2.UnitX);

            Projectile.ai[2] = 1f;
            Projectile.friendly = true;
            Projectile.timeLeft = (int)MathHelper.Lerp(12f, 23f, chargeRatio);
            Projectile.penetrate = 3;
            Projectile.damage = (int)(Projectile.damage * (1f + 2.0f * chargeRatio));
            Projectile.velocity = direction * MathHelper.Lerp(9f, 19f, chargeRatio);
            Projectile.Center = player.MountedCenter + direction * 24f;
            Projectile.netUpdate = true;

            player.velocity.X += direction.X * MathHelper.Lerp(3f, 7f, chargeRatio);
            SoundEngine.PlaySound(SoundID.Item1, Projectile.Center);
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            int bleedType = FindExistingBleedBuff();
            if (bleedType > 0)
                target.AddBuff(bleedType, BleedDurationTicks);
        }

        private static int FindExistingBleedBuff()
        {
            if (checkedForBleedBuff)
                return cachedBleedBuffType;

            checkedForBleedBuff = true;
            string[] possibleNames =
            {
                "Bleed",
                "Bleeding",
                "BleedBuff",
                "BleedingBuff",
                "BleedDebuff",
                "BleedingDebuff",
                "BleedStatus",
                "BleedingStatus"
            };

            foreach (string name in possibleNames)
            {
                if (ModContent.TryFind<ModBuff>("NaturiumMod", name, out ModBuff buff))
                {
                    cachedBleedBuffType = buff.Type;
                    return cachedBleedBuffType;
                }
            }

            // If NaturiumMod's existing buff has a different class name, add that
            // name to possibleNames above. This intentionally does not create a new buff.
            cachedBleedBuffType = -1;
            return cachedBleedBuffType;
        }
    }
}
