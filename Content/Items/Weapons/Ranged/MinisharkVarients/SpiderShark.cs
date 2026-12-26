using NaturiumMod.Content.Items.Materials;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace NaturiumMod.Content.Items.Weapons.Ranged;

/// <summary>The critical strike damage minishark path.</summary>
public class SpiderShark : ModItem
{
  public override string Texture =>
      "NaturiumMod/Assets/Items/Shark/SpiderShark";

  public override void SetDefaults()
  {
    Item.useStyle = ItemUseStyleID.Shoot;
    Item.useAnimation = 12;
    Item.useTime = 12;
    Item.autoReuse = true;
    Item.damage = 12;
    Item.DamageType = DamageClass.Ranged;
    Item.knockBack = 5.5f;
    Item.crit = 18;
    Item.shootSpeed = 12f;
    Item.noMelee = true;
    Item.width = 44;
    Item.height = 14;
    Item.UseSound = SoundID.Item40;
    Item.value = Item.buyPrice(0, 10, 0, 0);
    Item.rare = ItemRarityID.Orange;
    Item.shoot = ProjectileID.Bullet;
    Item.useAmmo = AmmoID.Bullet;
  }

  public override void AddRecipes()
  {
    CreateRecipe()
    .AddIngredient(ItemID.Minishark, 1)
    .AddIngredient(ModContent.ItemType<NaturiumBar>(), 20)
    .AddIngredient(ModContent.ItemType<SharkFinBlades>(), 3)
    .AddTile(TileID.Anvils)
    .Register();
  }
  public override bool CanConsumeAmmo(Item ammo, Player player) =>
      Main.rand.NextFloat() >= 0.20f;
}