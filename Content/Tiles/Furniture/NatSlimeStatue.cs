using NaturiumMod.Content.Helpers;
using NaturiumMod.Content.Items.Materials;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace NaturiumMod.Content.Tiles.Furniture;

public class NatSlimeStatue : ModItem
{
    public override string Texture => "NaturiumMod/Assets/Tiles/NatSlimeStatue";

    public override void SetDefaults()
    {
        Item.CloneDefaults(ItemID.ArmorStatue);
        Item.createTile = ModContent.TileType<NatSlimeStatueTile>();
        Item.placeStyle = 0;
        Item.rare = ItemRarityID.Blue;
    }

    public override void AddRecipes()
    {
        CreateRecipe(1)
            .AddIngredient(ModContent.ItemType<NaturiumBar>(), 50)
            .AddTile(TileID.Anvils)
            .Register();
    }
}
