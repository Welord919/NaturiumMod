using System;
using NaturiumMod.Content.Cards;
using NaturiumMod.Content.Cards.Gear;
using NaturiumMod.Content.Cards.LOB;
using NaturiumMod.Content.Helpers;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace NaturiumMod.Content.NPCs.TownNPCS;

public class KillTracker : ModPlayer
{
    private void TryGiveKillReward()
    {
        if (CardQuestWorld.totalCardDamageKills % 100 != 0)
        {
            return;
        }

        if (Main.netMode != NetmodeID.Server)
        {
            Main.NewText("Bonus reward!", 150, 255, 150);
        }
        MGHelpers.RewardPack(Player);
    }

    public override void OnHitNPCWithProj(Projectile proj, NPC target, NPC.HitInfo hit, int damageDone)
    {
        if (proj.DamageType == ModContent.GetInstance<CardDamage>() && !target.friendly && target.lifeMax > 5 && target.life - damageDone <= 0)
        {
            CardQuestWorld.totalCardDamageKills++;
            TryReduceSickness(Player, proj);

            if (CardQuestWorld.totalCardDamageKills % 50 == 0 && Main.netMode != NetmodeID.Server)
            {
                Main.NewText($"Milestone reached: {CardQuestWorld.totalCardDamageKills} enemies slain with CardDamage!", 255, 200, 50);
            }

            TryGiveKillReward();
        }
    }

    public override void OnHitNPCWithItem(Item item, NPC target, NPC.HitInfo hit, int damageDone)
    {
        if (item.DamageType == ModContent.GetInstance<CardDamage>() && !target.friendly && target.lifeMax > 5 && target.life - damageDone <= 0)
        {
            CardQuestWorld.totalCardDamageKills++;
            TryReduceSickness(Player, null);

            if (CardQuestWorld.totalCardDamageKills % 50 == 0 && Main.netMode != NetmodeID.Server)
            {
                Main.NewText($"Milestone reached: {CardQuestWorld.totalCardDamageKills} enemies slain with CardDamage!", 255, 200, 50);
            }

            TryGiveKillReward();
        }
    }

    //For REBD SS reducing
    private void TryReduceSickness(Player player, Projectile proj)
    {
        bool isREBD = proj != null && proj.GetGlobalProjectile<REBDTag>().isREBD;
        bool hasCharm = player.GetModPlayer<REBDRingPlayer>().rebdRingActive;

        if (!isREBD && !hasCharm)
        {
            return;
        }

        int buffID = ModContent.BuffType<SummoningSickness>();
        int index = player.FindBuffIndex(buffID);

        if (index == -1)
        {
            return;
        }

        int current = player.buffTime[index];
        int reduced = (int)(current * 0.90f);

        player.buffTime[index] = Math.Max(1, reduced);
    }
}