using Microsoft.Xna.Framework;
using NaturiumMod.Content.Items.Accessories.CraftingTrees;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace NaturiumMod.Content.Projectiles.Summoner;

public class ApophisObeliskSentry : ModProjectile
{
    public override string Texture =>
        "NaturiumMod/Assets/Projectiles/AnubisObelisk";

    public override void SetStaticDefaults()
    {
        Main.projFrames[Type] = 6;
    }

    public override void SetDefaults()
    {
        Projectile.width = 50;
        Projectile.height = 74;

        Projectile.sentry = true;
        Projectile.friendly = true;
        Projectile.penetrate = -1;

        Projectile.timeLeft = Projectile.SentryLifeTime;
        Projectile.DamageType = DamageClass.Summon;

        Projectile.ignoreWater = true;
        Projectile.netImportant = true;
        Projectile.tileCollide = true;
    }

    public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
    {
        fallThrough = false;
        return true;
    }

    public override bool OnTileCollide(Vector2 oldVelocity)
    {
        Projectile.velocity = Vector2.Zero;
        return false;
    }

    private bool IsOnGround()
    {
        Point tilePosition = new((int)(Projectile.Center.X / 16f), (int)((Projectile.Bottom.Y + 1f) / 16f));
        Tile tile = Framing.GetTileSafely(tilePosition.X, tilePosition.Y);
        return tile.HasTile && Main.tileSolid[tile.TileType];
    }

    public override void AI()
    {
        Player player = Main.player[Projectile.owner];

        if (!player.HasBuff(ModContent.BuffType<AnubisJudgeBuff>()))
        {
            Projectile.Kill();
            return;
        }

        // -------------------------
        // GRAVITY (from AnubisSentry)
        // -------------------------
        Projectile.velocity.X = 0f;

        Projectile.velocity.Y += 0.4f;
        if (Projectile.velocity.Y > 10f)
        {
            Projectile.velocity.Y = 10f;
        }

        if (IsOnGround())
        {
            Projectile.velocity.Y = 0f;
        }

        // -------------------------
        // ORIGINAL OBLISK ATTACK LOGIC
        // -------------------------

        NPC target = FindTarget(Projectile.Center, 200f);

        if (target is null)
        {
            if (Projectile.localAI[2] != 0f)
            {
                Projectile.localAI[2] = 0f;
                Projectile.localAI[1] = 0f;
                Projectile.frameCounter = 0;
            }

            if (++Projectile.frameCounter >= 60)
            {
                Projectile.frameCounter = 0;
            }

            Projectile.frame = Projectile.frameCounter < 30 ? 0 : 1;
            return;
        }

        if (Projectile.localAI[2] != 1f)
        {
            Projectile.localAI[2] = 1f;
            Projectile.localAI[1] = 0f;
            Projectile.frameCounter = 0;
        }

        Projectile.localAI[1]++;

        if (Projectile.localAI[1] < 30f)
        {
            Projectile.frame = 2;
            return;
        }

        if (Projectile.localAI[1] == 30f)
        {
            SoundEngine.PlaySound(SoundID.Item74 with { Volume = 0.6f, Pitch = -0.2f }, Projectile.Center);
            Projectile.frame = 3;

            bool scarab = player.GetModPlayer<MillenniumScarabPlayer>().hasMillenniumScarab;
            float baseRadius = 200f;
            float hitRadius = scarab ? baseRadius + 20f : baseRadius;

            // Damage
            int burstDamage = Projectile.damage;
            if (scarab)
            {
                burstDamage = (int)(burstDamage * 1.25f);
            }

            // Apply damage + knockback
            foreach (NPC npc in Main.ActiveNPCs)
            {
                if (!npc.CanBeChasedBy())
                {
                    continue;
                }

                float dist = Vector2.Distance(npc.Center, Projectile.Center);

                if (dist > hitRadius)
                {
                    continue;
                }

                Vector2 push = (npc.Center - Projectile.Center).SafeNormalize(Vector2.UnitY) * 12f;
                npc.velocity += push;

                NPC.HitInfo hit = new()
                {
                    Damage = burstDamage,
                    Knockback = 0f,
                    HitDirection = npc.Center.X < Projectile.Center.X ? -1 : 1,
                    Crit = false
                };
                npc.StrikeNPC(hit);

                if (Main.rand.NextBool(2))
                {
                    npc.AddBuff(BuffID.Confused, 180);
                }
                npc.AddBuff(BuffID.Venom, 180);
            }

            // -------------------------
            // BURST DUST (purple → gold if Scarab)
            // -------------------------
            int burstDust = scarab ? DustID.GoldCoin : DustID.PurpleTorch;
            Color burstColor = scarab ? Color.Gold : Color.Purple;
            float burstScale = scarab ? 1.6f : 1.5f;

            for (int i = 0; i < 40; i++)
            {
                Vector2 vel = Main.rand.NextVector2Circular(6f, 6f);
                Dust d = Dust.NewDustPerfect(Projectile.Center, burstDust, vel, 150, burstColor, burstScale);
                d.noGravity = true;
            }

            // -------------------------
            // RING DUST (accurate to hit radius)
            // -------------------------

            // Visual rings:
            // Inner ring = hitRadius - 10  (210 when scarab)
            // Offset ring = midpoint       (215 when scarab)
            // Outer ring = hitRadius       (220 when scarab)

            float innerRing = hitRadius - 10f;
            float outerRing = hitRadius;
            float offsetRing = (innerRing + outerRing) * 0.5f;

            int ringDust = scarab ? DustID.GoldCoin : DustID.PurpleCrystalShard;
            Color ringColor = scarab ? Color.Gold : Color.MediumPurple;
            float ringScale = scarab ? 1.4f : 1.2f;

            // INNER RING (210 when scarab)
            for (int i = 0; i < 20; i++)
            {
                float angle = MathHelper.TwoPi * i / 20f;
                Vector2 pos = Projectile.Center + Vector2.UnitX.RotatedBy(angle) * innerRing;

                Dust d = Dust.NewDustPerfect(pos, ringDust, Vector2.Zero, 100, ringColor, ringScale);
                d.noGravity = true;
            }

            // OFFSET RING (215 when scarab)
            for (int i = 0; i < 20; i++)
            {
                float angle = MathHelper.TwoPi * (i + 0.5f) / 20f;
                Vector2 pos = Projectile.Center + Vector2.UnitX.RotatedBy(angle) * offsetRing;

                Dust d2 = Dust.NewDustPerfect(pos, ringDust, Vector2.Zero, 100, ringColor, ringScale * 0.9f);
                d2.noGravity = true;
            }

            // OUTER RING (220 when scarab)
            for (int i = 0; i < 20; i++)
            {
                float angle = MathHelper.TwoPi * i / 20f;
                Vector2 pos = Projectile.Center + Vector2.UnitX.RotatedBy(angle) * outerRing;

                Dust d3 = Dust.NewDustPerfect(pos, ringDust, Vector2.Zero, 100, ringColor, ringScale * 0.8f);
                d3.noGravity = true;
            }

            return;
        }
        
        if (Projectile.localAI[1] > 30f && Projectile.localAI[1] < 60f)
        {
            Projectile.frame = 3;
            return;
        }
        
        if (Projectile.localAI[1] >= 60f)
        {
            Projectile.localAI[1] = 0f;
            Projectile.frame = 2;
        }
    }


    private NPC FindTarget(Vector2 pos, float range)
    {
        NPC closest = null;
        float dist = range;

        foreach (NPC npc in Main.ActiveNPCs)
        {
            if (!npc.CanBeChasedBy())
            {
                continue;
            }

            float distanceFromCenter = Vector2.Distance(pos, npc.Center);
            if (distanceFromCenter < dist)
            {
                dist = distanceFromCenter;
                closest = npc;
            }
        }

        return closest;
    }

    public override void OnKill(int timeLeft)
    {
        for (int i = 0; i < 50; i++)
        {
            Vector2 speed = Main.rand.NextVector2CircularEdge(1f, 1f);
            Dust d = Dust.NewDustPerfect(Projectile.Center + speed * 50, DustID.BlueCrystalShard, speed * -5, Scale: 1.5f);
            d.noGravity = true;
        }
    }
}