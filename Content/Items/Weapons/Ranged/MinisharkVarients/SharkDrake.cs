using NaturiumMod.Content.Items.Materials;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace NaturiumMod.Content.Items.Weapons.Ranged;

/// <summary>The base damage minishark path.</summary>
public class SharkDrake : ModItem
{
    public override string Texture =>
        "NaturiumMod/Assets/Items/Shark/SharkDrake";

    public override void SetDefaults()
    {
        Item.useStyle = ItemUseStyleID.Shoot;
        Item.useAnimation = 18;
        Item.useTime = 18;
        Item.autoReuse = true;
        Item.damage = 20;
        Item.DamageType = DamageClass.Ranged;
        Item.knockBack = 7.5f;
        Item.crit = 6;
        Item.shootSpeed = 12f;
        Item.noMelee = true;
        Item.width = 50;
        Item.height = 16;
        Item.UseSound = SoundID.Item40;
        Item.value = Item.buyPrice(0, 12, 0, 0);
        Item.rare = ItemRarityID.Orange;
        Item.shoot = ProjectileID.Bullet;
        Item.useAmmo = AmmoID.Bullet;
    }

    public override bool CanConsumeAmmo(Item ammo, Player player) =>
        Main.rand.NextFloat() >= 0.10f;

    public override void AddRecipes()
    {
        CreateRecipe()
        .AddIngredient(ItemID.Minishark, 1)
        .AddIngredient(ModContent.ItemType<NaturiumBar>(), 20)
        .AddIngredient(ModContent.ItemType<SharkFinBlades>(), 6)
        .AddIngredient(ItemID.IllegalGunParts, 1)
        .AddTile(TileID.Anvils)
        .Register();
    }
}