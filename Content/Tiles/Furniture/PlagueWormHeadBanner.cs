using Terraria;
using Terraria.Enums;
using Terraria.ModLoader;

namespace NaturiumMod.Content.Tiles.Furniture;

public class PlagueWormHeadBanner : ModItem
{
    public override string Texture =>
        "NaturiumMod/Assets/Tiles/PlagueWormHeadBanner";

    public override void SetDefaults()
    {
        Item.DefaultToPlaceableTile(ModContent.TileType<EnemyBanner>(), (int)EnemyBanner.StyleID.PlagueWormHead);
        Item.width = 10;
        Item.height = 24;
        Item.SetShopValues(ItemRarityColor.Blue1, Item.buyPrice(silver: 10));
    }
}