using NaturiumMod.Content.Cards.Systems;
using NaturiumMod.Content.Cards.Tournament;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace NaturiumMod.Content.Items.Furniture;

public class SummonedSkullPainting : ModItem
{
    public override string Texture =>
        "NaturiumMod/Assets/Items/Paintings/SummonedSkullPainting";

    public override void SetDefaults()
    {
        Item.DefaultToPlaceableTile(ModContent.TileType<SummonedSkullPaintingTile>());

        Item.width = 32;
        Item.height = 48;
        Item.maxStack = 99;
        Item.rare = ItemRarityID.LightPurple;
        Item.value = Item.buyPrice(gold: 1);
    }

    public override void AddRecipes()
    {
        CreateRecipe(1)
        .AddIngredient(ModContent.ItemType<SummonedSkull>(), 1)
        .AddIngredient(ModContent.ItemType<DarkEssence>(), 10)
        .AddIngredient(ItemID.Bone, 100)
        .AddIngredient(ItemID.TatteredCloth, 5)
        .AddTile(TileID.WorkBenches)
        .Register();
    }
}