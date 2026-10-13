using NaturiumMod.Content.Helpers;
using NaturiumMod.Content.Items.Materials;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace NaturiumMod.Content.Items.Ammo;

public class NaturiumClump : ModItem
{
    public override string Texture => "NaturiumMod/Assets/Items/Ammo/NaturiumClump";

    public override void SetStaticDefaults()
    {
        Item.ResearchUnlockCount = 99;
    }

    public override void SetDefaults()
    {
        Item.Size = new(12, 12);

        Item.damage = 6;
        Item.DamageType = DamageClass.Ranged;
        Item.knockBack = 0.25f;
        Item.rare = ItemRarityID.Blue;

        Item.maxStack = 9999;
        Item.consumable = true;

        Item.value = 50;
        Item.shoot = Mod.Find<ModProjectile>("NaturiumClumpProj").Type;

        Item.shootSpeed = 14f;
        Item.ammo = AmmoID.Bullet;
    }
    public override void AddRecipes()
    {
        CreateRecipe(15)
            .AddIngredient(ModContent.ItemType<NaturiumBar>(), 1)
            .AddTile(TileID.Anvils)
            .Register();
    }
}
