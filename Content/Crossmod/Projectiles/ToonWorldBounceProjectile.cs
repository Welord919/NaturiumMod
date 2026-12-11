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
    public class ToonWorldBounceProjectile : BardProjectile
    {
        public override bool IsLoadingEnabled(Mod mod) => ModLoader.HasMod("ThoriumMod");

        public override BardInstrumentType InstrumentType => BardInstrumentType.Other;

        public override string Texture => "NaturiumMod/Assets/Crossmod/ToonWorldBounceProjectile";

        public override void SetBardDefaults()
        {
            Projectile.width = 48;
            Projectile.height = 48;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.DamageType = BardDamage.Instance;
            Projectile.penetrate = 3;
            Projectile.timeLeft = 300;
            Projectile.tileCollide = true;
            Projectile.ignoreWater = true;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 20;
            Projectile.light = 0.65f;
            Projectile.scale = 1.1f;
        }

        public override void AI()
        {
            Projectile.velocity.Y = MathHelper.Min(Projectile.velocity.Y + 0.28f, 10f);
            Projectile.rotation += Projectile.velocity.X * 0.025f;

            if (Main.rand.NextBool(2))
            {
                Dust dust = Dust.NewDustPerfect(
                    Projectile.Center + Main.rand.NextVector2Circular(12f, 12f),
                    Main.rand.NextBool(2) ? DustID.PinkTorch : DustID.GoldFlame,
                    -Projectile.velocity * 0.05f,
                    0,
                    Color.White,
                    1.1f);
                dust.noGravity = true;
            }
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            // Three rebounds, then a final cartoon-pop blast.
            if (Projectile.ai[1] >= 3f)
            {
                SpawnBlast(-1);
                return true;
            }

            if (Projectile.velocity.X != oldVelocity.X)
                Projectile.velocity.X = -oldVelocity.X * 0.78f;

            if (Projectile.velocity.Y != oldVelocity.Y)
                Projectile.velocity.Y = -oldVelocity.Y * 0.76f;

            Projectile.ai[1]++;
            Projectile.netUpdate = true;
            return false;
        }

        public override void BardOnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            // Splash damage is smaller than the direct hit and excludes the NPC just struck.
            SpawnBlast(target.whoAmI);
        }

        private void SpawnBlast(int excludedNpc)
        {
            // Projectile spawning is client-owned; this prevents duplicate blasts in multiplayer.
            if (Projectile.owner != Main.myPlayer)
                return;

            int blastDamage = (int)(Projectile.damage * 0.5f);
            if (blastDamage < 1)
                blastDamage = 1;

            Projectile.NewProjectile(
                Projectile.GetSource_FromThis(),
                Projectile.Center,
                Vector2.Zero,
                ModContent.ProjectileType<ToonWorldBurstProjectile>(),
                blastDamage,
                Projectile.knockBack * 0.5f,
                Projectile.owner,
                excludedNpc,
                0f);
        }
    }
}
