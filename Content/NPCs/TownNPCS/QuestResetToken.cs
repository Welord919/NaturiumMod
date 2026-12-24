using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace NaturiumMod.Content.NPCs.TownNPCS;

public class QuestResetToken : ModItem
{
  public override string Texture => "NaturiumMod/Assets/Items/Cards/QuestResetToken";
  public override void SetDefaults()
  {
    Item.width = 20;
    Item.height = 20;
    Item.maxStack = 99;
    Item.useStyle = ItemUseStyleID.HoldUp;
    Item.useTime = 20;
    Item.useAnimation = 20;
    Item.consumable = true;
    Item.rare = ItemRarityID.Blue;
    Item.value = Item.buyPrice(silver: 50);
  }

  public override bool? UseItem(Player player)
  {
    // Reset quest stage
    CardQuestWorld.questStage = 0;

    // Feedback
    if (Main.netMode != NetmodeID.Server)
      Main.NewText("Grandpa's questline has been reset.", 200, 200, 255);

    SoundEngine.PlaySound(SoundID.MenuOpen, player.Center);

    // Sync for multiplayer
    if (Main.netMode == NetmodeID.MultiplayerClient)
      NetMessage.SendData(MessageID.WorldData);

    return true;
  }
}