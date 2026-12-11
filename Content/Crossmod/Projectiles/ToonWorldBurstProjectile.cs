using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Projectiles.Bard;

namespace NaturiumMod.Content.Crossmod.Projectiles
{
    [ExtendsFromMod("ThoriumMod")]
    [JITWhenModsEnabled("ThoriumMod")]
    public class ToonWorldBurstProjectile : BardProjectile
    {
        public override bool IsLoadingEnabled(Mod mod) => ModLoader.HasMod("ThoriumMod");

        public override BardInstrumentType InstrumentType => BardInstrumentType.Other;

        public override string Texture => "NaturiumMod/Assets/Crossmod/ToonWorldBurstProjectile";

        public override void SetBardDefaults()
        {
            Projectile.width = 112;
            Projectile.height = 112;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.DamageType = BardDamage.Instance;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 3;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
            Projectile.alpha = 45;
        }

        public override bool? CanHitNPC(NPC target)
        {
            int excludedNpc = (int)Projectile.ai[0];
            if (excludedNpc >= 0 && target.whoAmI == excludedNpc)
                return false;

            return null;
        }

        public override void AI()
        {
            // A short-lived area hitbox with a cartoon sparkle ring.
            if (Main.rand.NextBool(2))
            {
                Vector2 position = Projectile.Center + Main.rand.NextVector2Circular(Projectile.width * 0.42f, Projectile.height * 0.42f);
                Dust dust = Dust.NewDustPerfect(
                    position,
                    Main.rand.NextBool(2) ? DustID.PinkTorch : DustID.GoldFlame,
                    Main.rand.NextVector2Circular(2.2f, 2.2f),
                    0,
                    Color.White,
                    1.25f);
                dust.noGravity = true;
            }
        }
    }
}
