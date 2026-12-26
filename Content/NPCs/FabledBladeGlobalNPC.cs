using Microsoft.Xna.Framework;
using NaturiumMod.Content.Helpers;
using Terraria;
using Terraria.ModLoader;

namespace NaturiumMod.Content.NPCs;

public class FabledBladeGlobalNPC : GlobalNPC
{
    public override void OnKill(NPC npc)
    {
        Player player = Main.player[npc.lastInteraction];
        if (player == null || !player.active)
        {
            return;
        }

        FabledBladePlayer fabledBladePlayer = player.GetModPlayer<FabledBladePlayer>();
        if (!fabledBladePlayer.UsingAndwraith && !fabledBladePlayer.UsingLeviathan)
        {
            return;
        }

        // Increment amounts
        float increment = fabledBladePlayer.UsingAndwraith ? 0.01f : 0.02f; // 1% or 2%
        float max = fabledBladePlayer.UsingAndwraith ? 0.10f : 0.15f;       // 10% or 15%

        fabledBladePlayer.EffectPercentage += increment;

        if (fabledBladePlayer.EffectPercentage > max)
        {
            fabledBladePlayer.EffectPercentage = max;
        }

        // Show % as whole number
        int shownPercent = (int)(fabledBladePlayer.EffectPercentage * 100f);

        CombatText.NewText(player.Hitbox, Color.OrangeRed, $"{shownPercent}% Fabled Power");
    }
}