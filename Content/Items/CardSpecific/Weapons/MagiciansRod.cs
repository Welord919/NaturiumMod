using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using NaturiumMod.Content.Helpers;
using NaturiumMod.Content.Items.Cards.Fusion;
using NaturiumMod.Content.Items.Cards.LOB.UltraRares;
using NaturiumMod.Content.Items.Materials;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace NaturiumMod.Content.Items.CardSpecific.Weapons
{
    public class DarkMagicianStaffWeapon : ModItem
    {
        public override string Texture => "NaturiumMod/Assets/Items/Cards/LOB/MagiciansRod";

        public override void SetStaticDefaults()
        {
            Item.staff[Item.type] = true; // Hold like Diamond Staff
        }

        public override void SetDefaults()
        {
            Item.width = 40;
            Item.height = 40;

            Item.useStyle = ItemUseStyleID.Shoot;
            Item.useAnimation = 20;
            Item.useTime = 20;

            Item.noUseGraphic = true;
            Item.noMelee = true;
            Item.channel = true;

            Item.shoot = ModContent.ProjectileType<MagiciansRodProj>();
            Item.shootSpeed = 0f;

            Item.DamageType = DamageClass.Magic;
            Item.damage = 25;
            Item.knockBack = 2f;

            Item.mana = 1; // Ignore; Actual mana cost, handled in projectile

            Item.rare = ItemRarityID.LightRed;
            Item.value = Item.buyPrice(gold: 1);
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<Helshadium>(), 10)
                .AddIngredient(ModContent.ItemType<DarkMagician>(), 3)
                .AddIngredient(ModContent.ItemType<DarkEssence>(), 15)
                .AddIngredient(ItemID.AquaScepter, 1)
                .AddTile(TileID.TinkerersWorkbench)
                .Register();
        }
    }
    public class MagiciansRodProj : DarkMagicianStaffBase
    {
        public override string Texture =>
            "NaturiumMod/Assets/Items/Cards/LOB/DMStaff";

        public override int Tier2ChargeTime => 40;
        public override int Tier3ChargeTime => 80;

        public override int Tier1ManaCost => 10;
        public override int Tier2ManaCost => 30;
        public override int Tier3ManaCost => 60;

        public override int BurstShots => 3;
        public override int BurstDelay => 6;

        public override int GetTierDamageMultiplier(int tier)
        {
            return tier;
        }

        public override float GetProjectileSpeed(int tier)
        {
            return 12f + tier * 2f;
        }

        public override float GetProjectileScale(int tier)
        {
            return 1f + (tier - 1) * 0.5f;
        }

        public override int GetProjectilePenetration(int tier)
        {
            return tier switch
            {
                1 => 5,
                2 => 4,
                3 => 2,
                _ => 1
            };
        }
    }
}