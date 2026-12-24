using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace NaturiumMod.Content.NPCs.Critters;

public class DiamondCrabKingItem : ModItem
{
  public override string Texture =>
      "NaturiumMod/Assets/NPCs/DiamondCrabKing";

  public override void SetDefaults()
  {
    Item.Size = new(12, 12);
    Item.useStyle = ItemUseStyleID.Swing;
    Item.autoReuse = true;
    Item.useTurn = true;
    Item.useAnimation = 15;
    Item.useTime = 10;
    Item.maxStack = 99;
    Item.consumable = true;
    Item.noUseGraphic = true;
    Item.makeNPC = ModContent.NPCType<DiamondCrabKing>();
    Item.value += Item.buyPrice(0, 1, 77, 0);
    Item.rare = ItemRarityID.Blue;
  }

  public override bool CanRightClick() => true;

  public override void RightClick(Player player)
  {
    int amount = Main.rand.Next(1, 8);
    player.QuickSpawnItem(player.GetSource_OpenItem(Type), ItemID.Diamond, amount);
  }
}