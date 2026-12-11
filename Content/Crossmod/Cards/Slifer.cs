using Microsoft.Xna.Framework;

using NaturiumMod.Content.Cards;
using NaturiumMod.Content.Cards.Gear;
using NaturiumMod.Content.Helpers;
using NaturiumMod.Content.Items.Materials;
using NaturiumMod.Content.Projectiles.Cards;

using System.IO;

using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace NaturiumMod.Content.Crossmod.Cards
{
    public class SliferTheSkyDragon : BaseCardUltra
    {
        private const int ChargesPerCard = 30;
        private const int TicksPerCharge = 60;

        private int chargesLeft = ChargesPerCard;
        private int chargeUseTicks;
        private bool pendingConsume;

        public int ChargesLeft => chargesLeft;

        public override string Texture =>
            "NaturiumMod/Assets/Crossmod/Slifer";

        public override string CardSubtype => "Divine-Beast";
        public override string CardAttribute => "Divine";

        public override void SetDefaults()
        {
            base.SetDefaults();

            Item.damage = 80;
            Item.knockBack = 1f;
            Item.DamageType =
                ModContent.GetInstance<CardDamage>();

            Item.channel = true;
            Item.noMelee = true;
            Item.noUseGraphic = true;
            Item.autoReuse = false;
            Item.useTurn = false;

            Item.shoot =
                ModContent.ProjectileType<SliferSkyDragonBeam>();

            Item.shootSpeed = 0f;

            // Charges and consumption are handled manually.
            Item.consumable = false;
        }

        public override bool CanUseItem(Player player)
        {
            int beamType =
                ModContent.ProjectileType<SliferSkyDragonBeam>();

            return chargesLeft > 0 &&
                   player.ownedProjectileCounts[beamType] <= 0;
        }

        public override bool Shoot(
            Player player,
            EntitySource_ItemUse_WithAmmo source,
            Vector2 position,
            Vector2 velocity,
            int type,
            int damage,
            float knockback)
        {
            if (player.whoAmI != Main.myPlayer)
                return false;

            if (chargesLeft <= 0)
                return false;

            // The cursor determines the initial direction.
            // The beam continues updating its aim while channeling.
            Vector2 aimDirection =
                (Main.MouseWorld - player.MountedCenter)
                .SafeNormalize(
                    new Vector2(
                        player.direction == 0
                            ? 1
                            : player.direction,
                        0f
                    )
                );

            int projectileIndex = Projectile.NewProjectile(
                source,
                player.MountedCenter,
                aimDirection,
                type,
                damage,
                knockback,
                player.whoAmI,
                ai0: 0f,
                ai1: 0f,
                ai2: damage
            );

            if (projectileIndex >= 0 &&
                projectileIndex < Main.maxProjectiles)
            {
                Main.projectile[projectileIndex].netUpdate = true;
            }

            // Do not spend a whole charge on firing.
            // Charges drain according to active use time.
            return false;
        }

        // =========================================================
        // CHARGE CONSUMPTION
        //
        // Called once per active projectile tick.
        // Every 60 ticks consumes one charge.
        //
        // Partial seconds persist between separate uses.
        // The final charge can complete its second; the projectile
        // ends on its following tick or when channeling stops.
        // =========================================================

        public bool RegisterUseTick()
        {
            if (chargesLeft <= 0)
            {
                pendingConsume = true;
                return false;
            }

            chargeUseTicks++;

            if (chargeUseTicks < TicksPerCharge)
                return true;

            chargeUseTicks = 0;
            chargesLeft--;

            if (chargesLeft <= 0)
            {
                chargesLeft = 0;
                pendingConsume = true;
            }

            // Allow the final paid second to finish.
            // The next tick ends the beam if no charges remain.
            return true;
        }

        // Called by the beam when it ends.
        public void FinishBeamUse(Player player)
        {
            if (!pendingConsume)
                return;

            pendingConsume = false;

            // Preserve shared Ultra Rare consumption and
            // Monster Reborn protection.
            BaseCardUltra.ConsumeUltraCard(
                player,
                Type,
                1
            );

            // Restore the charge counter for the next card instance,
            // following the existing consumption pattern.
            chargesLeft = ChargesPerCard;
            chargeUseTicks = 0;
        }

        public override ModItem Clone(Item newEntity)
        {
            SliferTheSkyDragon clone =
                (SliferTheSkyDragon)base.Clone(newEntity);

            clone.chargesLeft = chargesLeft;
            clone.chargeUseTicks = chargeUseTicks;
            clone.pendingConsume = pendingConsume;

            return clone;
        }

        public override void SaveData(TagCompound tag)
        {
            tag["SliferChargesLeft"] =
                pendingConsume
                    ? 1
                    : chargesLeft;

            tag["SliferChargeUseTicks"] =
                chargeUseTicks;
        }

        public override void LoadData(TagCompound tag)
        {
            if (tag.ContainsKey("SliferChargesLeft"))
            {
                chargesLeft =
                    tag.GetInt("SliferChargesLeft");
            }
            else if (tag.ContainsKey("SliferUsesLeft"))
            {
                // Migrate the old ten-use counter proportionally.
                chargesLeft = tag.GetInt("SliferUsesLeft") * 3;
            }
            else
            {
                chargesLeft = ChargesPerCard;
            }

            if (chargesLeft < 1 ||
                chargesLeft > ChargesPerCard)
            {
                chargesLeft = ChargesPerCard;
            }

            chargeUseTicks =
                tag.ContainsKey("SliferChargeUseTicks")
                    ? tag.GetInt("SliferChargeUseTicks")
                    : 0;

            if (chargeUseTicks < 0 ||
                chargeUseTicks >= TicksPerCharge)
            {
                chargeUseTicks = 0;
            }

            pendingConsume = false;
        }

        public override void NetSend(BinaryWriter writer)
        {
            writer.Write((byte)chargesLeft);
            writer.Write((byte)chargeUseTicks);
            writer.Write(pendingConsume);
        }

        public override void NetReceive(BinaryReader reader)
        {
            chargesLeft = reader.ReadByte();
            chargeUseTicks = reader.ReadByte();
            pendingConsume = reader.ReadBoolean();

            if (chargesLeft > ChargesPerCard)
                chargesLeft = ChargesPerCard;

            if (chargesLeft == 0 && !pendingConsume)
                chargesLeft = ChargesPerCard;

            if (chargeUseTicks >= TicksPerCharge)
                chargeUseTicks = 0;
        }

        public override void AddRecipes()
        {
            if (!ModLoader.TryGetMod(
                "CalamityMod",
                out Mod calamity))
            {
                return;
            }

            if (!calamity.TryFind<ModItem>(
                "EssenceofHavoc",
                out ModItem essenceofHavoc))
            {
                Mod.Logger.Warn(
                    "Failed to find Calamity's Essence of Havoc item."
                );

                return;
            }

            CreateRecipe()
                .AddIngredient(essenceofHavoc.Type, 10)
                .AddIngredient(
                    ModContent.ItemType<Apoqliphite>(),
                    10
                )
                .AddIngredient(ItemID.SoulofMight, 10)
                .AddIngredient(ItemID.SoulofSight, 10)
                .AddIngredient(ItemID.SoulofFright, 10)
                .AddIngredient(ItemID.Ectoplasm, 15)
                .AddTile(TileID.WorkBenches)
                .Register();
        }
    }
}