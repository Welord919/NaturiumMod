using NaturiumMod.Content.Items.Materials;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace NaturiumMod.Content.Tiles.Furniture;

public class NaturiumChestLocked : ModItem
{
    public override string Texture =>
        "NaturiumMod/Assets/Tiles/NaturiumChestTileLocked";
    
    public override void SetDefaults()
    {
        Item.DefaultToPlaceableTile(ModContent.TileType<NaturiumChestTile>());
        Item.placeStyle = 1;
        Item.width = 26;
        Item.height = 22;
        Item.value = Item.buyPrice(0, 0, 50, 0);
        Item.maxStack = 99;
        Item.rare = ItemRarityID.Green;
    }
    
    public override void AddRecipes()
    {
        CreateRecipe()
        .AddIngredient(ModContent.ItemType<NaturiumBar>(), 8)
        .AddIngredient(ModContent.ItemType<NaturiumKey>(), 1)
        .AddTile(TileID.WorkBenches)
        .Register();
    }
}