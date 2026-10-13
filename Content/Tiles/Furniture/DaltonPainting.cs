using NaturiumMod.Content.Helpers;
using Terraria;
using Terraria.GameContent.Creative;
using Terraria.ID;
using Terraria.ModLoader;

namespace NaturiumMod.Content.Tiles.Furniture;

internal class DaltonPainting : ModItem
{
    public override string Texture => "NaturiumMod/Assets/Tiles/DaltonPainting";

    public override void SetStaticDefaults()
    {
        CreativeItemSacrificesCatalog.Instance.SacrificeCountNeededByItemId[Type] = 1;
    }

    public override void SetDefaults()
    {
        Item.Size = new(48, 80);
        Item.rare = ItemRarityID.Expert;
        Item.useTime = 15;
        Item.useAnimation = 15;

        Item.useStyle = ItemUseStyleID.Swing;

        Item.autoReuse = true;
        Item.useTurn = true;

        Item.maxStack = 999;
        Item.consumable = true;

        Item.createTile = ModContent.TileType<DaltonPaintingTile>();
        Item.placeStyle = 0;
    }

    public override void AddRecipes()
    {
        CreateRecipe()
            .AddIngredient(ItemID.SpookyWood, 69)
            .AddTile(TileID.WorkBenches)
            .Register();
    }
}
