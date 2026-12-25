using Microsoft.Xna.Framework;
using NaturiumMod.Content.Helpers;
using NaturiumMod.Content.Items.Consumables;
using NaturiumMod.Content.Projectiles.Ranged;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace NaturiumMod.Content.Items.Weapons.Ranged;

public class DecayBow : ModItem
{
    public override string Texture =>
        "NaturiumMod/Assets/Items/Weapons/DecayBow";

    private static int _FogShotCounter = 0;

    public override void SetDefaults()
    {
        Item.damage = 18;
        Item.DamageType = DamageClass.Ranged;
        Item.width = 24;
        Item.height = 48;
        Item.useTime = 26;
        Item.useAnimation = 26;
        Item.useStyle = ItemUseStyleID.Shoot;
        Item.noMelee = true;
        Item.knockBack = 3f;
        Item.value = Item.sellPrice(silver: 80);
        Item.rare = ItemRarityID.Green;
        Item.UseSound = SoundID.Item5;
        Item.shoot = ProjectileID.WoodenArrowFriendly;
        Item.shootSpeed = 9f;
        Item.useAmmo = AmmoID.Arrow;
    }

    public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int projectileType, int damage, float knockback)
    {
        bool spawnFog = ++_FogShotCounter >= 5;

        if (spawnFog)
        {
            _FogShotCounter = 0;
        }

        projectileType = ModContent.ProjectileType<DecayArrowProj>();

        int projectile = Projectile.NewProjectile(source, position, velocity, projectileType, damage, knockback, player.whoAmI);

        // Mark the arrow
        Main.projectile[projectile].ai[0] = spawnFog ? 1f : 0f;

        return false;
    }

    public override void AddRecipes()
    {
        CreateRecipe()
        .AddIngredient(ItemID.TendonBow, 1)
        .AddIngredient(ModContent.ItemType<PlagueResin>(), 8)
        .AddTile(TileID.Anvils)
        .Register();

        CreateRecipe()
        .AddIngredient(ItemID.DemonBow, 1)
        .AddIngredient(ModContent.ItemType<PlagueResin>(), 8)
        .AddTile(TileID.Anvils)
        .Register();
    }
}
