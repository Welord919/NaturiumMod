using Microsoft.Xna.Framework;
using NaturiumMod.Content.Items.Materials;
using NaturiumMod.Content.Projectiles.Ranged;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace NaturiumMod.Content.Items.Weapons.Ranged;

public class HydrojetSharpshooter : ModItem
{
    public override string Texture =>
        "NaturiumMod/Assets/Items/Weapons/HydrojetSharpshooter";

    public override void SetDefaults()
    {
        Item.width = 42;
        Item.height = 21;

        Item.damage = 55;
        Item.DamageType = DamageClass.Ranged;
        Item.knockBack = 4.2f;
        Item.crit = 42;

        Item.useTime = 21;
        Item.useAnimation = 21;
        Item.useStyle = ItemUseStyleID.Shoot;

        Item.autoReuse = true;
        Item.UseSound = SoundID.Item41;

        Item.shoot = ModContent.ProjectileType<HydrojetBeam>();
        Item.shootSpeed = 21f;
        Item.useAmmo = AmmoID.Bullet;

        Item.rare = ItemRarityID.LightRed;
        Item.value = Item.buyPrice(0, 12, 42, 0);
    }

    public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int projectileType, int damage, float knockback)
    {
        Projectile.NewProjectile(source, position, velocity, Item.shoot, damage, knockback, player.whoAmI);
        return false;
    }

    public override void AddRecipes()
    {
        CreateRecipe()
        .AddIngredient(ModContent.ItemType<NaturiumBar>(), 10)
        .AddIngredient(ModContent.ItemType<SharkFinBladesDamaged>(), 9)
        .AddIngredient(ItemID.SharkFin, 3)
        .AddTile(TileID.Anvils)
        .Register();
    }
}