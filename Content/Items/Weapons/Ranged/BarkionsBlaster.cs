using NaturiumMod.Content.Helpers;
using NaturiumMod.Content.Items.Materials;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace NaturiumMod.Content.Items.Weapons.Ranged;

public class BarkionsBlaster : ModItem
{
    public override string Texture => "NaturiumMod/Assets/Items/Weapons/BarkionsBlaster";

    public override void SetDefaults()
    {
        Item.useStyle = ItemUseStyleID.Shoot;
        Item.useAnimation = 36;
        Item.useTime = 36;
        Item.crit += 25;
        Item.width = 44;
        Item.height = 14;

        Item.UseSound = SoundID.Item40;
        Item.damage = 35;

        Item.noMelee = true;
        Item.value = Item.buyPrice(0, 20, 0, 0);
        Item.knockBack = 8f;
        Item.rare = ItemRarityID.Green;
        Item.DamageType = DamageClass.Ranged;

        //Gun Properties
        Item.shootSpeed = 15f;
        Item.shoot = ProjectileID.PurificationPowder;
        Item.useAmmo = Mod.Find<ModItem>("NaturiumClump").Type;
        Item.useAmmo = AmmoID.Bullet;

    }

    public override void AddRecipes()
    {
        CreateRecipe()
            .AddIngredient(ModContent.ItemType<NaturiumBar>(), 25)
            .AddIngredient(ItemID.IllegalGunParts, 1)
            .AddIngredient(ItemID.Musket, 1)
            .AddTile(TileID.Anvils)
            .Register();

        CreateRecipe()
            .AddIngredient(ModContent.ItemType<NaturiumBar>(), 25)
            .AddIngredient(ItemID.IllegalGunParts, 1)
            .AddIngredient(ItemID.TheUndertaker, 1)
            .AddTile(TileID.Anvils)
            .Register();
    }
}
