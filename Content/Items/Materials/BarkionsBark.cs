using NaturiumMod.Content.Helpers;
using Terraria;
using Terraria.GameContent.Creative;
using Terraria.ID;
using Terraria.ModLoader;

namespace NaturiumMod.Content.Items.Materials;

public class BarkionsBark : ModItem
{
    public override string Texture => "NaturiumMod/Assets/Items/Materials/BarkionsBark";

    public override void SetStaticDefaults()
    {
        CreativeItemSacrificesCatalog.Instance.SacrificeCountNeededByItemId[Type] = 100;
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

        Item.ammo = Item.type;
        Item.shoot = Mod.Find<ModProjectile>("BarkionsBarkProj").Type;
        Item.value = 5;
    }

    public override void AddRecipes()
    {
        CreateRecipe(15)
            .AddIngredient(ItemID.Wood, 25)
            .AddIngredient(ItemID.Acorn, 3)
            .AddTile(TileID.LivingLoom)
            .Register();
    }
}
