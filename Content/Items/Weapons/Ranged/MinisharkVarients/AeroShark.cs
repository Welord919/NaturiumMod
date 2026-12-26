using Microsoft.Xna.Framework;
using NaturiumMod.Content.Items.Materials;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace NaturiumMod.Content.Items.Weapons.Ranged;

/// <summary>The fire rate minishark path.</summary>
public class AeroShark : ModItem
{
  public override string Texture =>
      "NaturiumMod/Assets/Items/Shark/AeroShark";

  public override void SetDefaults()
  {
    Item.useStyle = ItemUseStyleID.Shoot;
    Item.useAnimation = 8;
    Item.useTime = 8;
    Item.autoReuse = true;
    Item.damage = 8;
    Item.DamageType = DamageClass.Ranged;
    Item.knockBack = 2.5f;
    Item.crit = 6;
    Item.shootSpeed = 11f;
    Item.noMelee = true;
    Item.width = 40;
    Item.height = 12;
    Item.UseSound = SoundID.Item11;
    Item.value = Item.buyPrice(0, 9, 0, 0);
    Item.rare = ItemRarityID.Orange;
    Item.shoot = ProjectileID.Bullet;
    Item.useAmmo = AmmoID.Bullet;
  }

  public override bool CanConsumeAmmo(Item ammo, Player player) =>
      Main.rand.NextFloat() >= 0.40f;

  public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int projectileType, int damage, float knockback)
  {
    // Slight spread for high fire-rate feel
    Vector2 shotSpread = velocity.RotatedByRandom(MathHelper.ToRadians(6));
    Projectile.NewProjectile(source, position, shotSpread * Item.shootSpeed, Item.shoot, damage, knockback, player.whoAmI);
    return false;
  }

  public override void AddRecipes()
  {
    CreateRecipe()
    .AddIngredient(ItemID.Minishark, 1)
    .AddIngredient(ModContent.ItemType<NaturiumBar>(), 20)
    .AddIngredient(ModContent.ItemType<SharkFinBladesDamaged>(), 8)
    .AddIngredient(ItemID.Gel, 25)
    .AddTile(TileID.Anvils)
    .Register();
  }
}
