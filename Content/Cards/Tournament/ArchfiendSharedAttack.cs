using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace NaturiumMod.Content.Cards.Tournament
{
    /// <summary>
    /// Shared attack entry points used by the Summoned Skull and Black Skull Dragon
    /// cards and their magic-book versions. The caller supplies the correct damage
    /// class so a card still deals CardDamage while a book deals magic damage.
    /// </summary>
    public static class ArchfiendAttackHelper
    {
        public static void FireSummonedSkull(
            ModItem sourceItem,
            Player player,
            DamageClass damageClass)
        {
            if (Main.myPlayer != player.whoAmI)
                return;

            SpawnLightning(
                sourceItem,
                player,
                Main.MouseWorld,
                -1,
                damageClass,
                blackSkullDragon: false
            );
        }

        public static void FireBlackSkullDragon(
            ModItem sourceItem,
            Player player,
            DamageClass damageClass)
        {
            if (Main.myPlayer != player.whoAmI)
                return;

            // Always fire the manually aimed cursor strike first.
            SpawnLightning(
                sourceItem,
                player,
                Main.MouseWorld,
                -1,
                damageClass,
                blackSkullDragon: true
            );

            // Black Skull Dragon adds two automatic strikes, or four at Tier 5.
            int autoStrikeCount = player
                .GetModPlayer<ArchfiendPlayer>()
                .HasMaxArchfiendStacks ? 4 : 2;

            const float autoStrikeRangeTiles = 40f;
            float rangePixels = autoStrikeRangeTiles * 16f;
            float rangeSquared = rangePixels * rangePixels;
            List<NPC> autoTargets = new List<NPC>();

            foreach (NPC npc in Main.npc)
            {
                if (!npc.active || !npc.CanBeChasedBy())
                    continue;

                if (Vector2.DistanceSquared(player.Center, npc.Center) <= rangeSquared)
                    autoTargets.Add(npc);
            }

            // Nearest enemies are chosen first.
            autoTargets.Sort((a, b) =>
                Vector2.DistanceSquared(player.Center, a.Center).CompareTo(
                    Vector2.DistanceSquared(player.Center, b.Center)));

            int strikesToFire = Math.Min(autoStrikeCount, autoTargets.Count);

            for (int i = 0; i < strikesToFire; i++)
            {
                NPC target = autoTargets[i];
                SpawnLightning(
                    sourceItem,
                    player,
                    target.Center,
                    target.whoAmI,
                    damageClass,
                    blackSkullDragon: true
                );
            }
        }

        private static void SpawnLightning(
            ModItem sourceItem,
            Player player,
            Vector2 position,
            int targetNpcIndex,
            DamageClass damageClass,
            bool blackSkullDragon)
        {
            int projectileType = ModContent.ProjectileType<ArchfiendLightning>();

            int projectileIndex = Projectile.NewProjectile(
                player.GetSource_ItemUse(sourceItem.Item),
                position,
                Vector2.Zero,
                projectileType,
                sourceItem.Item.damage,
                sourceItem.Item.knockBack,
                player.whoAmI,
                targetNpcIndex >= 0 ? targetNpcIndex + 1 : 0f,
                blackSkullDragon ? 1f : 0f
            );

            if (projectileIndex < 0 || projectileIndex >= Main.maxProjectiles)
                return;

            Projectile lightning = Main.projectile[projectileIndex];
            lightning.originalDamage = sourceItem.Item.damage;
            lightning.DamageType = damageClass;
        }
    }

    /// <summary>
    /// Shared lightning projectile for both cards and both books.
    /// ai[0] = target NPC index + 1 (0 means use the cursor position).
    /// ai[1] = 0 for Summoned Skull blue/purple lightning, 1 for BSD red lightning.
    /// </summary>
    public class ArchfiendLightning : ModProjectile
    {
        private const float BeamLength = 900f;

        public override string Texture =>
            $"Terraria/Images/Projectile_{ProjectileID.ThunderStaffShot}";

        private bool IsBlackSkullDragon => Projectile.ai[1] >= 0.5f;

        private bool HasMaxArchfiendStacks
        {
            get
            {
                if (Projectile.owner < 0 || Projectile.owner >= Main.maxPlayers)
                    return false;

                Player owner = Main.player[Projectile.owner];
                return owner.active &&
                    owner.GetModPlayer<ArchfiendPlayer>().HasMaxArchfiendStacks;
            }
        }

        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = Math.Max(
                1,
                Main.projFrames[ProjectileID.ThunderStaffShot]
            );
        }

        public override void SetDefaults()
        {
            Projectile.width = 32;
            Projectile.height = 32;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 20;

            // The attack helper replaces this with CardDamage for the cards.
            Projectile.DamageType = DamageClass.Magic;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 20;
        }

        public override void AI()
        {
            // Automatically targeted strikes follow their chosen enemy.
            int targetIndex = (int)Projectile.ai[0] - 1;

            if (Projectile.ai[0] > 0f &&
                targetIndex >= 0 && targetIndex < Main.maxNPCs)
            {
                NPC target = Main.npc[targetIndex];

                if (target.active && target.life > 0)
                    Projectile.Center = target.Center;
                else
                    Projectile.ai[0] = 0f;
            }

            Projectile.frameCounter++;
            if (Projectile.frameCounter >= 2)
            {
                Projectile.frameCounter = 0;
                int frameCount = Math.Max(1, Main.projFrames[Type]);
                Projectile.frame = (Projectile.frame + 1) % frameCount;
            }

            bool empowered = HasMaxArchfiendStacks;

            if (IsBlackSkullDragon)
            {
                if (empowered)
                    Lighting.AddLight(Projectile.Center, 0.65f, 0.025f, 0.06f);
                else
                    Lighting.AddLight(Projectile.Center, 0.9f, 0.12f, 0.025f);
            }
            else
            {
                if (empowered)
                    Lighting.AddLight(Projectile.Center, 0.75f, 0.10f, 1f);
                else
                    Lighting.AddLight(Projectile.Center, 0.35f, 0.55f, 1f);
            }
        }

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            if (HasMaxArchfiendStacks)
                modifiers.SourceDamage *= 1.5f;

            // Summoned Skull's impact orb has its extra 10% impact damage.
            if (!IsBlackSkullDragon && IsImpactOrbHit(target))
                modifiers.SourceDamage *= 1.10f;
        }

        private bool IsImpactOrbHit(NPC target)
        {
            const int impactOrbHitboxSize = 32;
            int halfSize = impactOrbHitboxSize / 2;

            Rectangle impactHitbox = new Rectangle(
                (int)Projectile.Center.X - halfSize,
                (int)Projectile.Center.Y - halfSize,
                impactOrbHitboxSize,
                impactOrbHitboxSize
            );

            return impactHitbox.Intersects(target.Hitbox);
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Projectile.owner < 0 || Projectile.owner >= Main.maxPlayers)
                return;

            Player owner = Main.player[Projectile.owner];
            if (!owner.active)
                return;

            ArchfiendPlayer archfiend = owner.GetModPlayer<ArchfiendPlayer>();

            if (target.life <= 0)
            {
                // Only the owning client creates the BSD death burst.
                if (IsBlackSkullDragon && Projectile.owner == Main.myPlayer)
                    SpawnFireBlast(target.Center);

                if (archfiend.ArchfiendStacks < ArchfiendPlayer.MaxArchfiendStacks &&
                    Main.rand.NextFloat() < 0.25f)
                {
                    archfiend.TryAddArchfiendStack();
                }
            }

            if (archfiend.HasMaxArchfiendStacks && Main.rand.NextFloat() < 0.25f)
                target.AddBuff(BuffID.Confused, 180);
        }

        private void SpawnFireBlast(Vector2 center)
        {
            const int flameCount = 12;
            const float flameSpeed = 15f;
            int flameDamage = Math.Max(1, (int)(Projectile.damage * 0.45f));
            int flameType = ModContent.ProjectileType<BlackSkullDragonFireBurst>();

            for (int i = 0; i < flameCount; i++)
            {
                float angle = MathHelper.TwoPi * i / flameCount;
                Vector2 velocity = new Vector2(1f, 0f).RotatedBy(angle) * flameSpeed;

                int index = Projectile.NewProjectile(
                    Projectile.GetSource_FromThis(),
                    center,
                    velocity,
                    flameType,
                    flameDamage,
                    Projectile.knockBack * 0.5f,
                    Projectile.owner
                );

                // The same burst works for CardDamage and normal magic damage.
                if (index >= 0 && index < Main.maxProjectiles)
                {
                    Projectile burst = Main.projectile[index];
                    burst.originalDamage = flameDamage;
                    burst.DamageType = Projectile.DamageType;
                }
            }
        }

        public override bool? CanDamage() => Projectile.timeLeft <= 16;

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            float collisionPoint = 0f;
            Vector2 end = Projectile.Center;
            Vector2 start = end - new Vector2(0f, BeamLength);

            return Collision.CheckAABBvLineCollision(
                targetHitbox.TopLeft(),
                targetHitbox.Size(),
                start,
                end,
                32f,
                ref collisionPoint
            ) || new Rectangle(
                (int)Projectile.Center.X - 16,
                (int)Projectile.Center.Y - 16,
                32,
                32
            ).Intersects(targetHitbox);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Vector2 endpoint = Projectile.Center - Main.screenPosition;

            if (IsBlackSkullDragon)
                DrawBlackSkullDragonLightning(endpoint, HasMaxArchfiendStacks);
            else if (HasMaxArchfiendStacks)
                DrawPurpleLightning(endpoint);
            else
                DrawBlueLightning(endpoint);

            DrawImpactOrb(endpoint);
            return false;
        }

        private void DrawBlueLightning(Vector2 endpoint)
        {
            Texture2D pixel = TextureAssets.MagicPixel.Value;
            float time = (float)Main.GlobalTimeWrappedHourly * 18f + Projectile.identity;

            DrawBlueStrand(pixel, endpoint, time, 0f, 13f, 6f, 2.4f);
            DrawBlueStrand(pixel, endpoint, time + 2.7f, 6f, 7f, 3.5f, 1.3f);
        }

        private void DrawBlueStrand(
            Texture2D pixel, Vector2 endpoint, float time,
            float horizontalOffset, float glowThickness,
            float coreThickness, float whiteCoreThickness)
        {
            Vector2 previous = endpoint + new Vector2(horizontalOffset, 0f);

            for (float distance = 14f; distance <= BeamLength; distance += 14f)
            {
                float offset = GetJaggedOffset(distance, time);
                Vector2 current = endpoint + new Vector2(horizontalOffset + offset, -distance);

                DrawSegment(pixel, previous, current, new Color(40, 140, 255, 55), glowThickness);
                DrawSegment(pixel, previous, current, new Color(50, 165, 255, 225), coreThickness);
                DrawSegment(pixel, previous, current, new Color(205, 240, 255, 255), whiteCoreThickness);
                previous = current;
            }
        }

        private void DrawPurpleLightning(Vector2 endpoint)
        {
            Texture2D pixel = TextureAssets.MagicPixel.Value;
            float time = (float)Main.GlobalTimeWrappedHourly * 18f + Projectile.identity;

            DrawPurpleStrand(pixel, endpoint, time, 0f, 14f, 7f, 2.5f);
            DrawPurpleStrand(pixel, endpoint, time + 2.35f, -7f, 8f, 4f, 1.2f);
            DrawPurpleStrand(pixel, endpoint, time + 4.8f, 7f, 8f, 4f, 1.2f);
        }

        private void DrawPurpleStrand(
            Texture2D pixel, Vector2 endpoint, float time,
            float horizontalOffset, float glowThickness,
            float coreThickness, float whiteCoreThickness)
        {
            Vector2 previous = endpoint + new Vector2(horizontalOffset, 0f);

            for (float distance = 14f; distance <= BeamLength; distance += 14f)
            {
                float offset = GetJaggedOffset(distance, time);
                Vector2 current = endpoint + new Vector2(horizontalOffset + offset, -distance);

                DrawSegment(pixel, previous, current, new Color(155, 0, 255, 65), glowThickness);
                DrawSegment(pixel, previous, current, new Color(230, 15, 255, 220), coreThickness);
                DrawSegment(pixel, previous, current, new Color(255, 230, 255, 255), whiteCoreThickness);
                previous = current;
            }
        }

        private void DrawBlackSkullDragonLightning(Vector2 endpoint, bool empowered)
        {
            Texture2D pixel = TextureAssets.MagicPixel.Value;
            Color glow = empowered ? new Color(65, 0, 12, 75) : new Color(255, 20, 0, 75);
            Color core = empowered ? new Color(125, 0, 20, 240) : new Color(255, 35, 5, 245);
            Color inner = empowered ? new Color(175, 25, 40, 255) : new Color(255, 175, 90, 255);
            float time = (float)Main.GlobalTimeWrappedHourly * 18f + Projectile.identity;

            DrawDragonStrand(pixel, endpoint, time, 0f, glow, core, inner, 15f, 7f, 3f);
            DrawDragonStrand(pixel, endpoint, time + 2.4f, -7f, glow, core, inner, 8f, 4f, 1.5f);
            DrawDragonStrand(pixel, endpoint, time + 4.7f, 7f, glow, core, inner, 8f, 4f, 1.5f);
        }

        private void DrawDragonStrand(
            Texture2D pixel, Vector2 endpoint, float time, float horizontalOffset,
            Color glow, Color core, Color inner,
            float glowThickness, float coreThickness, float innerThickness)
        {
            Vector2 previous = endpoint + new Vector2(horizontalOffset, 0f);

            for (float distance = 18f; distance <= BeamLength; distance += 18f)
            {
                float offset = GetJaggedOffset(distance, time);
                Vector2 current = endpoint + new Vector2(horizontalOffset + offset, -distance);

                DrawSegment(pixel, previous, current, glow, glowThickness);
                DrawSegment(pixel, previous, current, core, coreThickness);
                DrawSegment(pixel, previous, current, inner, innerThickness);
                previous = current;
            }
        }

        private void DrawImpactOrb(Vector2 screenPosition)
        {
            Texture2D orb = ModContent.Request<Texture2D>(
                "NaturiumMod/Assets/Projectiles/SummonedSkullOrb"
            ).Value;

            bool empowered = HasMaxArchfiendStacks;
            Color glow = IsBlackSkullDragon
                ? (empowered ? new Color(135, 0, 24, 230) : new Color(255, 45, 5, 230))
                : (empowered ? new Color(210, 30, 255, 230) : new Color(70, 195, 255, 220));

            float pulse = 1f + 0.10f * (float)Math.Sin(Main.GlobalTimeWrappedHourly * 10f);
            Vector2 origin = orb.Size() * 0.5f;

            Main.EntitySpriteDraw(
                orb, screenPosition, null, glow * 0.38f,
                0f, origin, 1.55f * pulse, SpriteEffects.None, 0);
            Main.EntitySpriteDraw(
                orb, screenPosition, null, glow,
                0f, origin, 1.05f * pulse, SpriteEffects.None, 0);
            Main.EntitySpriteDraw(
                orb, screenPosition, null, Color.White,
                0f, origin, (IsBlackSkullDragon ? 0.45f : 0.54f) * pulse,
                SpriteEffects.None, 0);
        }

        private static float GetJaggedOffset(float distance, float time)
        {
            return (float)Math.Sin(distance * 0.045f + time) * 13f
                + (float)Math.Sin(distance * 0.105f + time * 0.7f) * 6f;
        }

        private static void DrawSegment(
            Texture2D pixel, Vector2 start, Vector2 end, Color color, float thickness)
        {
            Vector2 difference = end - start;
            float length = difference.Length();
            if (length <= 0.01f)
                return;

            Main.EntitySpriteDraw(
                pixel,
                start,
                new Rectangle(0, 0, 1, 1),
                color,
                difference.ToRotation(),
                new Vector2(0f, 0.5f),
                new Vector2(length, thickness),
                SpriteEffects.None,
                0
            );
        }
    }
}
