using NaturiumMod.Content.Helpers;
using Terraria;
using Terraria.GameContent.Creative;
using Terraria.ID;
using Terraria.ModLoader;

namespace NaturiumMod.Content.Items.Materials;

public class CameliaPetal : ModItem
{
    public override string Texture => "NaturiumMod/Assets/Items/Materials/CameliaPetal";

    public override void SetStaticDefaults()
    {
        CreativeItemSacrificesCatalog.Instance.SacrificeCountNeededByItemId[Type] = 20;
    }

    public override void SetDefaults()
    {
        Item.Size = new(20, 20);
        Item.maxStack = 999;
        Item.consumable = true;
        Item.value = Item.buyPrice(0, 0, 0, 75);
        Item.rare = ItemRarityID.Blue;
    }

    public override void AddRecipes()
    {
        CreateRecipe(8)
            .AddIngredient(ModContent.ItemType<Camelia>(), 1)
            .AddTile(TileID.LivingLoom)
            .Register();
    }
}
