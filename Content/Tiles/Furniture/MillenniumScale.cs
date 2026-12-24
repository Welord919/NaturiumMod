using NaturiumMod.Content.Items.Materials;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace NaturiumMod.Content.Tiles.Furniture;

public class MillenniumScale : ModItem
{
    public override string Texture =>
        "NaturiumMod/Assets/Items/Millennium/MillenniumScale";

    public override void SetDefaults()
    {
        Item.width = 28;
        Item.height = 28;
        Item.maxStack = 99;

        Item.useTurn = true;
        Item.autoReuse = true;
        Item.useAnimation = 15;
        Item.useTime = 10;
        Item.useStyle = ItemUseStyleID.Swing;

        Item.consumable = true;
        Item.value = Item.buyPrice(gold: 1);
        Item.rare = ItemRarityID.Yellow;

        Item.createTile = ModContent.TileType<MillenniumScaleTile>();
    }

    public override void AddRecipes()
    {
        CreateRecipe()
        .AddIngredient(ModContent.ItemType<MillenniumPiece>(), 15)
        .AddIngredient(ItemID.Bone, 10)
        .AddIngredient(ItemID.GoldBar, 5)
        .AddTile(TileID.WorkBenches)
        .Register();
    }
}