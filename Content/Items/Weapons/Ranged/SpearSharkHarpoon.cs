using NaturiumMod.Content.Projectiles;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace NaturiumMod.Content.Items.Weapons.Ranged;

public class SpearSharkHarpoon : ModItem
{
    public override string Texture =>
        "NaturiumMod/Assets/Items/Shark/SpearSharkHarpoon";

    public override void SetDefaults()
    {
        Item.width = 40;
        Item.height = 18;

        Item.useStyle = ItemUseStyleID.Shoot;
        Item.useAnimation = 22;
        Item.useTime = 22;
        Item.autoReuse = true;
        Item.UseSound = SoundID.Item40;
        Item.useTurn = true;
        Item.DamageType = DamageClass.Ranged;
        Item.damage = 15;
        Item.knockBack = 3f;

        Item.shootSpeed = 14f;
        Item.shoot = ModContent.ProjectileType<SpearSharkHarpoonProjectile>();

        Item.noMelee = true;
        Item.value = Item.buyPrice(silver: 25);
        Item.rare = ItemRarityID.Blue;
    }

    public override void AddRecipes()
    {
        CreateRecipe()
        .AddIngredient(ItemID.SharkFin, 5)
        .AddIngredient(ItemID.IronBar, 10)
        .AddTile(TileID.Anvils)
        .Register();
    }
}
