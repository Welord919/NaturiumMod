using NaturiumMod.Content.Helpers;
using Terraria;
using Terraria.GameContent.Creative;
using Terraria.ID;
using Terraria.ModLoader;

namespace NaturiumMod.Content.Items.Materials;

public class MillenniumPiece : ModItem
{
    public override string Texture => "NaturiumMod/Assets/Items/Millennium/MillenniumPiece";

    public override void SetStaticDefaults()
    {
        CreativeItemSacrificesCatalog.Instance.SacrificeCountNeededByItemId[Type] = 15;
    }

    public override void SetDefaults()
    {
        Item.Size = new(12, 12);
        Item.rare = ItemRarityID.Yellow;
        Item.maxStack = 999;
        Item.value = Item.buyPrice(0, 0, 6, 0);
    }
    public override void AddRecipes()
    {
        CreateRecipe(3)
            .AddIngredient(ItemID.Bone, 1)
            .AddIngredient(ItemID.GoldBar, 1)
            .AddIngredient(ItemID.TissueSample, 1)
            .AddIngredient(ItemID.FallenStar, 1)
            .AddIngredient(ItemID.Amber, 1)
            .AddTile(TileID.WorkBenches)
            .Register();
    }
}
