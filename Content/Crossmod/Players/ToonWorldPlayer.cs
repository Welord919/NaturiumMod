using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NaturiumMod.Content.Crossmod.Projectiles;
using NaturiumMod.Content.Crossmod.Buffs;

namespace NaturiumMod.Content.Crossmod.Players
{
    [ExtendsFromMod("ThoriumMod")]
    [JITWhenModsEnabled("ThoriumMod")]
    public class ToonWorldPlayer : ModPlayer
    {
        public override bool IsLoadingEnabled(Mod mod)
            => ModLoader.HasMod("ThoriumMod");
        private const int EncoreDuration = 60 * 6;
        private const int ChargeWindowDuration = 60 * 3;
        private const int HitsToReleaseBounce = 8;
        private const float TeamRange = 600f;

        private int encoreHitCount;
        private int encoreAuraTicks;
        private int noteHitsInWindow;
        private int noteWindowTicks;

        public override void PostUpdate()
        {
            if (noteWindowTicks > 0)
            {
                noteWindowTicks--;
                if (noteWindowTicks <= 0)
                    noteHitsInWindow = 0;
            }

            if (Player.dead)
            {
                encoreAuraTicks = 0;
                return;
            }

            if (encoreAuraTicks > 0)
            {
                encoreAuraTicks--;

                // The server applies this aura so teammates receive the buff in multiplayer.
                // Allies do not relay the aura themselves; only the player who completed the combo does.
                if (Main.netMode != NetmodeID.MultiplayerClient && encoreAuraTicks % 10 == 0)
                    RefreshNearbyTeamBuffs();
            }
        }

        public void RegisterSuccessfulNoteHit(Vector2 hitPosition, int noteDamage, float knockback)
        {
            // In multiplayer, count this player's own hits on the client that owns the projectile,
            // plus the server copy for authoritative buff distribution.
            if (Main.netMode == NetmodeID.MultiplayerClient && Player.whoAmI != Main.myPlayer)
                return;

            encoreHitCount++;
            if (encoreHitCount >= 3)
            {
                encoreHitCount = 0;
                encoreAuraTicks = EncoreDuration;
                Player.AddBuff(ModContent.BuffType<ToonEncoreBuff>(), EncoreDuration);
            }

            if (noteWindowTicks <= 0)
            {
                noteHitsInWindow = 0;
                noteWindowTicks = ChargeWindowDuration;
            }

            noteHitsInWindow++;
            if (noteHitsInWindow >= HitsToReleaseBounce)
            {
                noteHitsInWindow = 0;
                noteWindowTicks = 0;

                // The owner's client creates the charged projectile once; Terraria synchronizes it.
                if (Player.whoAmI == Main.myPlayer)
                    ReleaseToonBounce(noteDamage, knockback);
            }
        }

        private void ReleaseToonBounce(int noteDamage, float knockback)
        {
            Vector2 direction = Main.MouseWorld - Player.Center;
            if (direction.LengthSquared() < 0.001f)
                direction = new Vector2(Player.direction, 0f);
            direction.Normalize();

            int chargedDamage = (int)(noteDamage * 2.15f);
            if (chargedDamage < 1)
                chargedDamage = 1;

            Projectile.NewProjectile(
                Player.GetSource_FromThis(),
                Player.Center,
                direction * 8.5f,
                ModContent.ProjectileType<ToonWorldBounceProjectile>(),
                chargedDamage,
                knockback + 2f,
                Player.whoAmI,
                -1f,
                0f);
        }

        private void RefreshNearbyTeamBuffs()
        {
            int buffType = ModContent.BuffType<ToonEncoreBuff>();
            float maxDistanceSquared = TeamRange * TeamRange;

            foreach (Player target in Main.ActivePlayers)
            {
                if (target.whoAmI == Player.whoAmI || !target.active || target.dead)
                    continue;

                // Terraria players with team 0 have not selected a team, so do not treat every
                // nearby unteamed player as an ally.
                if (Player.team == 0 || target.team != Player.team)
                    continue;

                if (Vector2.DistanceSquared(Player.Center, target.Center) > maxDistanceSquared)
                    continue;

                target.AddBuff(buffType, EncoreDuration);
            }
        }
    }
}
