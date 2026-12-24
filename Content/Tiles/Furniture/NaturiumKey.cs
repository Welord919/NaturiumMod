using NaturiumMod.Content.Items.Materials;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace NaturiumMod.Content.Tiles.Furniture;

public class NaturiumKey : ModItem
{
    public override string Texture =>
        "NaturiumMod/Assets/Tiles/NaturiumKey";
    
    public override void SetDefaults()
    {
        Item.CloneDefaults(ItemID.GoldenKey);
        Item.rare = ItemRarityID.Green;
        Item.value = Item.buyPrice(0, 1, 0, 0);
        Item.maxStack = 99;
    }
    
    public override void AddRecipes()
    {
        CreateRecipe()
        .AddIngredient(ModContent.ItemType<NaturiumBar>(), 2)
        .AddIngredient(ItemID.BeeWax, 5)
        .AddTile(TileID.WorkBenches)
        .Register();
    }
}