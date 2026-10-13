using Microsoft.Xna.Framework;
using NaturiumMod.Content.Helpers;
using NaturiumMod.Content.Items.Materials;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent.Creative;
using Terraria.ID;
using Terraria.ModLoader;

namespace NaturiumMod.Content.Items.Weapons.Magic;

public class TripleWOF : ModItem
{
    public override string Texture => "NaturiumMod/Assets/Items/Weapons/TripleWOF";

    public override void SetStaticDefaults()
    {
        CreativeItemSacrificesCatalog.Instance.SacrificeCountNeededByItemId[Type] = 1;
        Item.staff[Item.type] = true;
    }

    public override void SetDefaults()
    {
        Item.damage = 15;
        Item.DamageType = DamageClass.Magic;
        Item.mana = 11;

        Item.width = 30;
        Item.height = 40;
        Item.useTime = 24;
        Item.useAnimation = 24;
        Item.shootSpeed = 12f;
        Item.knockBack = 6f;
        Item.crit = 8;
        Item.UseSound = SoundID.Item8;

        Item.value = Item.buyPrice(0, 0, 50, 0);
        Item.rare = ItemRarityID.Blue;
        Item.autoReuse = true;
        Item.noMelee = true;

        Item.useStyle = ItemUseStyleID.Shoot;

        Item.shoot = ProjectileID.WandOfFrostingFrost;
    }

    public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
    {
        float numberProjectiles = 3;
        float rotation = MathHelper.ToRadians(25);

        position += Vector2.Normalize(velocity) * 35f;

        for (int i = 0; i < numberProjectiles; i++)
        {
            Vector2 perturbedSpeed = velocity.RotatedBy(MathHelper.Lerp(-rotation, rotation, i / (numberProjectiles - 1))); // Watch out for dividing by 0 if there is only 1 projectile.
            Projectile.NewProjectile(source, position, perturbedSpeed, type, damage, knockback, player.whoAmI);
        }

        return false; // return false to stop vanilla from calling Projectile.NewProjectile.
    }

    public override void AddRecipes()
    {
        CreateRecipe()
            .AddIngredient(ItemID.WandofFrosting, 3)
            .AddIngredient(ModContent.ItemType<BarkionsBark>(), 15)
            .AddIngredient(ItemID.Topaz, 3)
            .AddRecipeGroup("Wood", 30)
            .AddTile(TileID.Anvils)
            .Register();

        CreateRecipe()
            .AddIngredient(ItemID.IceTorch, 297)
            .AddIngredient(ModContent.ItemType<TripleWOS>(), 1)
            .Register();
    }
}
