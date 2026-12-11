using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Projectiles.Bard;
using NaturiumMod.Content.Crossmod.Players;

namespace NaturiumMod.Content.Crossmod.Projectiles
{
    [ExtendsFromMod("ThoriumMod")]
    [JITWhenModsEnabled("ThoriumMod")]
    public class ToonNoteProjectile : BardProjectile
    {
        public override bool IsLoadingEnabled(Mod mod) => ModLoader.HasMod("ThoriumMod");

        public override BardInstrumentType InstrumentType => BardInstrumentType.Other;

        public override string Texture => "NaturiumMod/Assets/Crossmod/ToonNoteProjectile";

        public override void SetBardDefaults()
        {
            Projectile.width = 18;
            Projectile.height = 18;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.DamageType = BardDamage.Instance;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 240;
            Projectile.tileCollide = true;
            Projectile.ignoreWater = true;
            Projectile.light = 0.25f;
        }

        public override void AI()
        {
            // The note bounces like a cartoon ball, while gently steering toward enemies.
            Projectile.velocity.Y = MathHelper.Min(Projectile.velocity.Y + 0.22f, 9f);
            Projectile.rotation += Projectile.velocity.X * 0.035f;

            NPC target = FindClosestTarget(520f);
            if (target != null)
            {
                float desiredX = target.Center.X >= Projectile.Center.X ? 7.5f : -7.5f;
                Projectile.velocity.X = MathHelper.Lerp(Projectile.velocity.X, desiredX, 0.025f);

                // Hop toward enemies positioned above the note after it has bounced.
                if (target.Center.Y < Projectile.Center.Y - 28f && Projectile.ai[0] > 0f && Projectile.velocity.Y > -1f)
                    Projectile.velocity.Y = -5.3f;
            }

            if (Main.rand.NextBool(4))
            {
                Dust dust = Dust.NewDustPerfect(
                    Projectile.Center,
                    Main.rand.NextBool(2) ? DustID.PinkTorch : DustID.GoldFlame,
                    -Projectile.velocity * 0.08f,
                    0,
                    Color.White,
                    0.8f);
                dust.noGravity = true;
            }
        }

        private NPC FindClosestTarget(float maxDistance)
        {
            NPC closest = null;
            float bestDistance = maxDistance * maxDistance;

            foreach (NPC npc in Main.ActiveNPCs)
            {
                if (!npc.CanBeChasedBy(Projectile))
                    continue;

                float distance = Vector2.DistanceSquared(Projectile.Center, npc.Center);
                if (distance < bestDistance)
                {
                    bestDistance = distance;
                    closest = npc;
                }
            }

            return closest;
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            // Two bounces; the third collision ends the note.
            if (Projectile.ai[0] >= 2f)
                return true;

            if (Projectile.velocity.X != oldVelocity.X)
                Projectile.velocity.X = -oldVelocity.X * 0.82f;

            if (Projectile.velocity.Y != oldVelocity.Y)
                Projectile.velocity.Y = -oldVelocity.Y * 0.72f;

            Projectile.ai[0]++;
            Projectile.netUpdate = true;
            return false;
        }

        public override void BardOnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Projectile.owner < 0 || Projectile.owner >= Main.maxPlayers)
                return;

            Player owner = Main.player[Projectile.owner];
            owner.GetModPlayer<ToonWorldPlayer>().RegisterSuccessfulNoteHit(
                Projectile.Center,
                Projectile.damage,
                Projectile.knockBack);
        }
    }
}
