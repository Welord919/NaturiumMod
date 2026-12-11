using Microsoft.Xna.Framework;

using NaturiumMod.Content.Helpers;
using NaturiumMod.Content.Cards.Gear;

using Terraria;
using Terraria.ModLoader;
using NaturiumMod.Content.Cards.Projectiles;
using NaturiumMod.Content.Cards.Systems;

namespace NaturiumMod.Content.Cards.LOB
{
    public class BEUltimateDragon : BaseCardUltra
    {
        public override string Texture =>
            "NaturiumMod/Assets/Items/Cards/Fusion/BEWUD";

        public override string CardSubtype => "Dragon";
        public override string CardAttribute => "Light";

        public override void SetDefaults()
        {
            base.SetDefaults();

            Item.damage = 120;

            // Consumption is handled by BaseCardUltra.
            Item.consumable = false;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<BEWD>(), 3)
                .AddIngredient(ModContent.ItemType<Polymerization>(), 1)
                .AddTile(ModContent.TileType<FusionAltarTile>())
                .Register();
        }

        private static bool HasKaibaBoost(Player player)
        {
            WeaponBoostPlayer boostPlayer =
                player.GetModPlayer<WeaponBoostPlayer>();

            return boostPlayer.activeBoosts.TryGetValue(
                "KaibaBoost",
                out bool active
            ) && active;
        }

        public override bool? UseItem(Player player)
        {
            bool hasCloak =
                player.GetModPlayer<KaibaPlayer>()
                    .KaibasCloakEquipped;

            bool isDragon =
                WeaponTag.ItemTags.TryGetValue(Type, out var tags) &&
                tags.Contains("Dragon");

            // Summoning sickness.
            int duration = 480;

            if (hasCloak && isDragon)
                duration = (int)(duration * 0.5f);

            player.AddBuff(
                ModContent.BuffType<SummoningSickness>(),
                duration
            );

            bool kaibaBoostActive =
                hasCloak || HasKaibaBoost(player);

            BaseCardUltra.ConsumeUltraCard(
                player,
                Type,
                1
            );

            // Projectiles are spawned by the owning client.
            if (player.whoAmI != Main.myPlayer)
                return true;

            int damage = player.GetWeaponDamage(Item);

            // =====================================================
            // ULTIMATE BURST: THREE BEAMS
            // =====================================================

            float[] angles =
            {
                0f,
                MathHelper.ToRadians(10f),
                MathHelper.ToRadians(-10f)
            };

            foreach (float angle in angles)
            {
                Projectile.NewProjectile(
                    Item.GetSource_FromThis(),
                    player.Center,
                    Vector2.Zero,
                    ModContent.ProjectileType<DragonBurstCharge>(),
                    damage,
                    Item.knockBack,
                    player.whoAmI,
                    ai0: 0f,
                    ai1: angle,
                    ai2: 2f
                );
            }

            // =====================================================
            // KAIBA BOOST: ULTIMATE BURST OVERLOAD
            // =====================================================

            if (kaibaBoostActive)
            {
                int overloadDamage = (int)(damage * 2f);

                Projectile.NewProjectile(
                    Item.GetSource_FromThis(),
                    player.Center,
                    Vector2.Zero,
                    ModContent.ProjectileType<
                        UltimateBurstOverloadCharge>(),
                    overloadDamage,
                    Item.knockBack,
                    player.whoAmI,
                    ai0: 0f,
                    ai1: 0f,
                    ai2: 0f
                );
            }

            return true;
        }
    }
}