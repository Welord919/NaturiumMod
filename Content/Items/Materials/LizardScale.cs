using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace NaturiumMod.Content.Items.Materials;

public class LizardScale : ModItem
{
  public override string Texture =>
    "NaturiumMod/Assets/Items/Materials/LizardScales";
  
  public override void SetDefaults()
  {
    Item.width = 20;
    Item.height = 20;
    Item.maxStack = 999;
    Item.value = Item.buyPrice(copper: 50);
    Item.rare = ItemRarityID.White;
  }
}
