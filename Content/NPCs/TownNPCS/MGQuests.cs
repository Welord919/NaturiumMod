using NaturiumMod.Content.Cards;
using NaturiumMod.Content.Cards.Fusion;
using NaturiumMod.Content.Cards.LOB;
using NaturiumMod.Content.Cards.Drops;
using NaturiumMod.Content.Cards.Systems;
using Terraria;
using Terraria.ModLoader;

namespace NaturiumMod.Content.NPCs.TownNPCS;

public static class MGQuests
{
    public static string GetChat() => CardQuestWorld.questStage switch
    {
        0 => "I sense destiny in your future... care to hear a request?",
        1 => "Bring me 5 Warrior Cards. Easy!",
        2 => "Bring me a Super Rare card. Show me your luck.",
        3 => "Bring me 15 Fire cards. Surely you can do this.",
        4 => "I have game you the Fusion Altar. Place it down and craft a Flame Swordsman. You need Essence Extractors for this and are crafted with Natuirum",
        5 => "Bring me 10 Dragon cards. A bit rarer than either Warriors or Fires.",
        6 => "Defeat 50 enemies using only card attacks.",
        7 => "Bring me a Plaguespreader card. I hear a Millennium item might be needed.",
        8 => "Bring me 3 Blue-Eyes White Dragons.",
        9 => "You have done well. Now bring me a Darkfire Dragon.",
        10 => "Get me a PSA 10 rated card.",
        11 => "Looks very good, and don't worry I wont take it from you. Now defeat a total of 200 enemies with card attacks.",
        12 => "You have completed all my tasks for now. Will you begin anew?",
        _ => "I have nothing more for you right now."
    };

    public static bool TryComplete(Player player)
    {
        switch (CardQuestWorld.questStage)
        {
            case 1: // Warrior cards
                if (CardQuery.CountCardsWithSubtype(player, "Warrior") >= 5)
                {
                    CardQuery.ConsumeCardsWithSubtype(player, "Warrior", 5);
                    MGHelpers.RewardPack(player);
                    player.QuickSpawnItem(player.GetSource_GiftOrReward(), ModContent.ItemType<EssenceExItems>());
                    CardQuestWorld.questStage = 2;
                    return true;
                }
                break;

            case 2: // Super rare cards
                if (CardQuery.HasCardWithRarity(player, Rarity.SuperRare))
                {
                    CardQuery.ConsumeCardWithRarity(player, Rarity.SuperRare, 1);

                    MGHelpers.RewardPack(player);
                    CardQuestWorld.questStage = 3;
                    return true;
                }
                break;

            case 3: // Fire cards
                if (CardQuery.CountCardsWithAttribute(player, "Fire") >= 15)
                {
                    CardQuery.ConsumeCardsWithAttribute(player, "Fire", 15);
                    MGHelpers.RewardPack(player);
                    MGHelpers.RewardPack(player);
                    player.QuickSpawnItem(player.GetSource_GiftOrReward(), ModContent.ItemType<EssenceExItems>());
                    CardQuestWorld.questStage = 4;
                    return true;
                }
                break;

            case 4: // Craft flame swordsman
                if (player.HasItem(ModContent.ItemType<FlameSwordsman>()))
                {
                    MGHelpers.RewardPack(player);
                    MGHelpers.RewardPack(player);
                    CardQuestWorld.questStage = 5;
                    return true;
                }
                break;

            case 5: // Dragon cards
                if (CardQuery.CountCardsWithSubtype(player, "Dragon") >= 10)
                {
                    CardQuery.ConsumeCardsWithSubtype(player, "Dragon", 10);
                    MGHelpers.RewardPack(player);
                    MGHelpers.RewardPack(player);
                    CardQuestWorld.questStage = 6;
                    return true;
                }
                break;

            case 6: // Kill 50 enemies with CardDamage
                if (CardQuestWorld.totalCardDamageKills >= 50)
                {
                    MGHelpers.RewardPack(player);
                    MGHelpers.RewardPack(player);
                    CardQuestWorld.questStage = 7;
                    return true;
                }
                break;

            case 7: // Bring Plaguespreader
                if (player.HasItem(ModContent.ItemType<PlaguespreaderCard>()))
                {
                    MGHelpers.ConsumeItem(player, ModContent.ItemType<PlaguespreaderCard>(), 1);
                    player.QuickSpawnItem(player.GetSource_GiftOrReward(), ModContent.ItemType<PSACase>());
                    MGHelpers.RewardPack(player);
                    MGHelpers.RewardPack(player);
                    CardQuestWorld.questStage = 8;
                    return true;
                }
                break;

            case 8: // Bring 3 BEWD
                if (player.CountItem(ModContent.ItemType<BEWD>()) >= 3)
                {
                    MGHelpers.ConsumeItem(player, ModContent.ItemType<BEWD>(), 3);
                    MGHelpers.RewardPack(player);
                    MGHelpers.RewardPack(player);
                    MGHelpers.RewardPack(player);
                    CardQuestWorld.questStage = 9;
                    return true;
                }
                break;

            case 9: // Bring Darkfire Dragon
                if (player.HasItem(ModContent.ItemType<DarkfireDragon>()))
                {
                    MGHelpers.RewardPack(player);
                    MGHelpers.RewardPack(player);
                    MGHelpers.RewardPack(player);
                    CardQuestWorld.questStage = 10;
                    return true;
                }
                break;

            case 10: // Bring a PSA 10 card
                if (MGHelpers.HasAnyPSA10Card(player))
                {
                    MGHelpers.RewardPack(player);
                    MGHelpers.RewardPack(player);
                    MGHelpers.RewardPack(player);
                    CardQuestWorld.questStage = 11;
                    return true;
                }
                break;

            case 11: // Kill 200 enemies with CardDamage
                if (CardQuestWorld.totalCardDamageKills >= 200)
                {
                    MGHelpers.RewardPack(player);
                    MGHelpers.RewardPack(player);
                    MGHelpers.RewardPack(player);
                    MGHelpers.RewardPack(player);
                    MGHelpers.RewardPack(player);

                    player.QuickSpawnItem(player.GetSource_GiftOrReward(), ModContent.ItemType<QuestResetToken>());
                    CardQuestWorld.questStage = 12;
                    return true;
                }
                break;
        }
        return false;
    }
}