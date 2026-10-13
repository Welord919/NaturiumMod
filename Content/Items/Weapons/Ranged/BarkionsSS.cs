using NaturiumMod.Content.Helpers;
using NaturiumMod.Content.Items.Materials;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace NaturiumMod.Content.Items.Weapons.Ranged;

public class BarkionsSS : ModItem
{
    public override string Texture => "NaturiumMod/Assets/Items/Weapons/BarkionsSS";

    public override void SetDefaults()
    {
        Item.width = 62;
        Item.height = 32;
        Item.scale = 0.75f;
        Item.rare = ItemRarityID.Blue;
        Item.value = Item.buyPrice(0, 0, 20, 0);

        // Use Properties
        Item.useTime = 20;
        Item.useAnimation = 20;
        Item.useStyle = ItemUseStyleID.Shoot;
        Item.autoReuse = true;
        Item.UseSound = SoundID.Item11;

        // Weapon Properties
        Item.DamageType = DamageClass.Ranged;
        Item.damage = 12;
        Item.knockBack = 1f;
        Item.noMelee = true;

        // Gun Properties
        Item.shoot = ProjectileID.PurificationPowder;
        Item.shoot = Mod.Find<ModProjectile>("BarkionsBarkProj").Type;
        Item.shootSpeed = 9f;
        Item.useAmmo = Mod.Find<ModItem>("BarkionsBark").Type;

    }

    public override void AddRecipes()
    {
        CreateRecipe()
            .AddIngredient(ModContent.ItemType<BarkionsBark>(), 50)
            .AddIngredient(ItemID.IronBar, 5)
            .AddTile(TileID.Anvils)
            .Register();

        CreateRecipe()
            .AddIngredient(ModContent.ItemType<BarkionsBark>(), 50)
            .AddIngredient(ItemID.LeadBar, 5)
            .AddTile(TileID.Anvils)
            .Register();
    }
}

