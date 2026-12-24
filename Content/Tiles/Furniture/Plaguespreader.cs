using Terraria;
using Terraria.Enums;
using Terraria.ModLoader;

namespace NaturiumMod.Content.Tiles.Furniture;

public class PlaguespreaderBanner : ModItem
{
  public override string Texture =>
    "NaturiumMod/Assets/Tiles/PlaguespreaderBanner";
  
  public override void SetDefaults()
  {
    Item.DefaultToPlaceableTile(ModContent.TileType<EnemyBanner>(), (int)EnemyBanner.StyleID.Plaguespreader);
    Item.width = 10;
    Item.height = 24;
    Item.SetShopValues(ItemRarityColor.Blue1, Item.buyPrice(silver: 10));
  }
}