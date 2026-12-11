using Microsoft.Xna.Framework;

using NaturiumMod.Content.Helpers;
using NaturiumMod.Content.Cards.Gear;

using Terraria;
using Terraria.ModLoader;
using NaturiumMod.Content.Cards.Projectiles;

namespace NaturiumMod.Content.Cards.LOB
{
    public class BEWD : BaseCardUltra
    {
        public override string Texture =>
            "NaturiumMod/Assets/Items/Cards/LOB/BEWD";

        public override string CardSubtype => "Dragon";
        public override string CardAttribute => "Light";

        public override void SetDefaults()
        {
            base.SetDefaults();

            Item.damage = 80;

            // Consumption is handled by BaseCardUltra.
            Item.consumable = false;
        }

        private int CountBEWD(Player player)
        {
            int count = 0;
            int bewdType = ModContent.ItemType<BEWD>();

            foreach (Item item in player.inventory)
            {
                if (item.type == bewdType)
                    count += item.stack;
            }

            return count;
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

            int bewdCount = CountBEWD(player);

            // =====================================================
            // TRIPLE SHOT
            // =====================================================

            if (hasCloak && bewdCount >= 3)
            {
                BaseCardUltra.ConsumeUltraCard(
                    player,
                    Type,
                    3
                );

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
                        player.GetWeaponDamage(Item),
                        Item.knockBack,
                        player.whoAmI,
                        ai0: 0f,
                        ai1: angle,
                        ai2: 0f
                    );
                }

                return true;
            }

            // =====================================================
            // NORMAL SHOT
            // =====================================================

            BaseCardUltra.ConsumeUltraCard(
                player,
                Type,
                1
            );

            if (player.whoAmI == Main.myPlayer)
            {
                Projectile.NewProjectile(
                    Item.GetSource_FromThis(),
                    player.Center,
                    Vector2.Zero,
                    ModContent.ProjectileType<DragonBurstCharge>(),
                    player.GetWeaponDamage(Item),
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