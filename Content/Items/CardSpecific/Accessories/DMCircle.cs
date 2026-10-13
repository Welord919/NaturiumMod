using NaturiumMod.Content.Helpers;
using NaturiumMod.Content.Items.Cards.Fusion;
using NaturiumMod.Content.Items.Cards.LOB.UltraRares;
using NaturiumMod.Content.Items.Materials;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace NaturiumMod.Content.Items.CardSpecific.Accessories
{
    public class DMCircle : ModItem
    {
        public const float DarkMagicianBonus = 1.15f;
        public const float MagicBonus = 0.10f;
        public const float CardBonus = 0.10f;
        public const int ExtraOrbPierce = 1;

        public override string Texture =>
            "NaturiumMod/Assets/Items/Accessories/DMCircle";

        public override void SetDefaults()
        {
            Item.width = 32;
            Item.height = 32;

            Item.accessory = true;
            Item.rare = ItemRarityID.LightPurple;
            Item.value = Item.buyPrice(gold: 5);
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            DMCirclePlayer circle = player.GetModPlayer<DMCirclePlayer>();
            circle.Active = true;
        }
        public override void AddRecipes()
        {
            CreateRecipe(3)
                .AddIngredient(ModContent.ItemType<Qliphite>(), 10)
                .AddIngredient(ModContent.ItemType<SpellEssence>(), 25)
                .AddIngredient(ModContent.ItemType<DarkEssence>(), 25)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
    public class DMCirclePlayer : ModPlayer
    {
        public bool Active;

        public override void ResetEffects()
        {
            Active = false;
        }
    }

    public class DMCircleGlobalItem : GlobalItem
    {
        public override void ModifyWeaponDamage(
            Item item,
            Player player,
            ref StatModifier damage)
        {
            if (!player.GetModPlayer<DMCirclePlayer>().Active)
                return;

            // Dark Magician's own bonus.
            if (ModContent.TryFind<ModItem>(
                "NaturiumMod",
                "DarkMagician",
                out ModItem darkMagician) &&
                item.type == darkMagician.Type)
            {
                damage *= DMCircle.DarkMagicianBonus;
            }

            // +10% Magic damage.
            if (item.DamageType.CountsAsClass(DamageClass.Magic))
                damage *= 1f + DMCircle.MagicBonus;

            // +10% Card damage.
            if (item.DamageType == ModContent.GetInstance<CardDamage>())
                damage *= 1f + DMCircle.CardBonus;
        }
    }

    public class DMCircleGlobalProjectile : GlobalProjectile
    {
        public override void AI(Projectile projectile)
        {
            if (projectile.type != ModContent.ProjectileType<DarkMagicBolt>())
                return;

            Player player = Main.player[projectile.owner];

            if (!player.GetModPlayer<DMCirclePlayer>().Active)
                return;

            // Dark Magic Orbs pierce one additional time.
            if (projectile.localAI[0] == 0f)
            {
                projectile.penetrate += DMCircle.ExtraOrbPierce;
                projectile.localAI[0] = 1f;
            }
        }

        public override void ModifyHitNPC(
            Projectile projectile,
            NPC target,
            ref NPC.HitModifiers modifiers)
        {
            if (projectile.type != ModContent.ProjectileType<DarkMagicBolt>())
                return;

            Player player = Main.player[projectile.owner];

            if (player.GetModPlayer<DMCirclePlayer>().Active)
                modifiers.SourceDamage *= DMCircle.DarkMagicianBonus;
        }
    }
}