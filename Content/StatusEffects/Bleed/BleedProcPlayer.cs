using System;
using Terraria;
using Terraria.ModLoader;

namespace NaturiumMod.Content.StatusEffects;

public class BleedProcPlayer : ModPlayer
{
    public bool TornShirtEquipped { get; set; }

    public override void ResetEffects()
    {
        TornShirtEquipped = false;
    }

    public int GetBleedChance(int baseChance) =>
        Math.Min(100, baseChance + (TornShirtEquipped ? 25 : 0));

    public bool RollBleedChance(int baseChance) =>
        Main.rand.Next(100) < GetBleedChance(baseChance);
}
