using Microsoft.Xna.Framework;
using NaturiumMod.Content.Items.Materials;
using NaturiumMod.Content.Projectiles;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace NaturiumMod.Content.Items.Weapons
{
    public class NibiruSummon : ModItem
    {
        public override string Texture =>
            "NaturiumMod/Assets/Items/Weapons/NibiruStaff";

        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
        }

        public override void SetDefaults()
        {
            Item.width = 38;
            Item.height = 42;

            Item.damage = 50;
            Item.knockBack = 8f;
            Item.DamageType = DamageClass.Summon;

            Item.useTime = 20;
            Item.useAnimation = 20;
            Item.useStyle = ItemUseStyleID.Swing;

            Item.noMelee = true;
            Item.noUseGraphic = false;
            Item.autoReuse = false;

            Item.mana = 10;
            Item.UseSound = SoundID.Item44;

            Item.shoot =
                ModContent.ProjectileType<NibiruSummonProjectile>();

            Item.shootSpeed = 0f;

            Item.buffType = ModContent.BuffType<NibiruSummonBuff>();
            Item.buffTime = 3600;

            Item.rare = ItemRarityID.LightRed;
            Item.value = Item.buyPrice(gold: 15);

            ItemID.Sets.StaffMinionSlotsRequired[Type] = 1f;
        }

        public override bool CanUseItem(Player player)
        {
            return player.slotsMinions + 1f <= player.maxMinions;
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

            // Start the buff. The buff itself maintains its duration.
            player.AddBuff(
                ModContent.BuffType<NibiruSummonBuff>(),
                2
            );

            int mainType =
                ModContent.ProjectileType<NibiruSummonProjectile>();

            int miniType =
                ModContent.ProjectileType<NibiruMiniProjectile>();

            Projectile existingMain = FindAnyMainNibiru(player);

            // First use creates the original large Nibiru.
            if (existingMain == null)
            {
                int mainIndex = Projectile.NewProjectile(
                    source,
                    player.Center,
                    Vector2.Zero,
                    mainType,
                    damage,
                    knockback,
                    player.whoAmI
                );

                if (mainIndex >= 0 &&
                    mainIndex < Main.maxProjectiles)
                {
                    Projectile main = Main.projectile[mainIndex];

                    main.originalDamage = damage;
                    main.netUpdate = true;
                }

                return false;
            }

            // Later uses attach a mini to the large Nibiru
            // with the fewest attached minis.
            Projectile parent = FindMainWithFewestMinis(
                player,
                mainType,
                miniType
            );

            if (parent == null)
                return false;

            int miniIndex = Projectile.NewProjectile(
                source,
                parent.Center,
                Vector2.Zero,
                miniType,
                damage,
                knockback,
                player.whoAmI,
                parent.whoAmI,
                0f
            );

            if (miniIndex >= 0 &&
                miniIndex < Main.maxProjectiles)
            {
                Projectile mini = Main.projectile[miniIndex];

                mini.originalDamage = damage;
                mini.netUpdate = true;
            }

            return false;
        }

        private Projectile FindAnyMainNibiru(Player player)
        {
            int mainType =
                ModContent.ProjectileType<NibiruSummonProjectile>();

            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile projectile = Main.projectile[i];

                if (projectile.active &&
                    projectile.owner == player.whoAmI &&
                    projectile.type == mainType)
                {
                    return projectile;
                }
            }

            return null;
        }

        private Projectile FindMainWithFewestMinis(
            Player player,
            int mainType,
            int miniType)
        {
            Projectile bestParent = null;
            int lowestMiniCount = int.MaxValue;

            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile main = Main.projectile[i];

                if (!main.active ||
                    main.owner != player.whoAmI ||
                    main.type != mainType)
                {
                    continue;
                }

                int miniCount = 0;

                for (int j = 0; j < Main.maxProjectiles; j++)
                {
                    Projectile mini = Main.projectile[j];

                    if (!mini.active ||
                        mini.owner != player.whoAmI ||
                        mini.type != miniType)
                    {
                        continue;
                    }

                    if ((int)mini.ai[0] == main.whoAmI)
                        miniCount++;
                }

                // Each large Nibiru can support four minis.
                // Its fourth mini transforms into another large Nibiru.
                if (miniCount < 4 &&
                    miniCount < lowestMiniCount)
                {
                    lowestMiniCount = miniCount;
                    bestParent = main;
                }
            }

            return bestParent;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<Starsteel>(), 21)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }

    public class NibiruSummonBuff : ModBuff
    {
        public override string Texture =>
            "NaturiumMod/Assets/StatusEffects/NibiruBuff";

        public override void SetStaticDefaults()
        {
            Main.buffNoSave[Type] = true;
            Main.buffNoTimeDisplay[Type] = true;
        }

        public override void Update(
            Player player,
            ref int buffIndex)
        {
            int mainType =
                ModContent.ProjectileType<NibiruSummonProjectile>();

            int miniType =
                ModContent.ProjectileType<NibiruMiniProjectile>();

            // Keep the buff alive while any Nibiru summon remains.
            if (player.ownedProjectileCounts[mainType] > 0 ||
                player.ownedProjectileCounts[miniType] > 0)
            {
                player.buffTime[buffIndex] = 18000;
            }
            else
            {
                player.DelBuff(buffIndex);
                buffIndex--;
            }
        }

    }

}