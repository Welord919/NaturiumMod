using NaturiumMod.Content.Helpers;
using NaturiumMod.Content.Cards.Systems;
using System;
using System.Collections.Generic;
using System.Linq;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace NaturiumMod.Content.NPCs.TownNPCS;

public static class MGHelpers
{

    public static void RewardPack(Player player)
    {
        List<(int type, int weight)> weighted =
        [
            (ModContent.ItemType<PackLOB_Common>(), 45),
            (ModContent.ItemType<PackLOB_Rare>(),   25),
            (ModContent.ItemType<PackLOB_Super>(),  20),
            (ModContent.ItemType<PackLOB_Ultra>(),  10)
        ];

        int totalWeight = weighted.Sum(static w => w.weight);
        int roll = Main.rand.Next(totalWeight);

        foreach ((int type, int weight) in weighted)
        {
            if (roll < weight)
            {
                player.QuickSpawnItem(player.GetSource_GiftOrReward(), type);
                SoundEngine.PlaySound(SoundID.Item37);
                return;
            }

            roll -= weight;
        }
    }

    public static int CountTaggedCards(Player player, string tag)
    {
        int count = 0;
        foreach (Item item in player.inventory)
        {
            if (WeaponTag.ItemTags.TryGetValue(item.type, out var tags) && tags.Contains(tag))
            {
                count += item.stack;
            }
        }
        return count;
    }

    public static bool HasAnyPSA10Card(Player player)
    {
        foreach (Item item in player.inventory)
        {
            if (item?.ModItem is BaseGradedCard card && card.grade >= 10f)
            {
                return true;
            }
        }
        return false;
    }

    public static void ConsumeTaggedCards(Player player, string tag, int amount)
    {
        for (int i = 0; i < player.inventory.Length && amount > 0; i++)
        {
            Item item = player.inventory[i];
            if (!WeaponTag.ItemTags.TryGetValue(item.type, out HashSet<string> tags) || !tags.Contains(tag))
            {
                continue;
            }

            int take = Math.Min(item.stack, amount);
            item.stack -= take;
            amount -= take;

            if (item.stack <= 0)
            {
                item.TurnToAir();
            }
        }
    }

    public static void ConsumeItem(Player player, int type, int amount)
    {
        for (int i = 0; i < player.inventory.Length && amount > 0; i++)
        {
            if (player.inventory[i].type != type)
            {
                continue;
            }

            int take = Math.Min(player.inventory[i].stack, amount);
            player.inventory[i].stack -= take;
            amount -= take;

            if (player.inventory[i].stack <= 0)
            {
                player.inventory[i].TurnToAir();
            }
        }
    }
}