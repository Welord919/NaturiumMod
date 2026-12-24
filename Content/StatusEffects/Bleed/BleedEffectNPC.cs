using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace NaturiumMod.Content.StatusEffects;

public class BleedEffectNPC : GlobalNPC
{
    public bool HasBleed { get; set; }
    private const int BleedDamage = 20;
    public override bool InstancePerEntity => true;

    public override void PostAI(NPC npc)
    {
        if (npc.HasBuff(ModContent.BuffType<BleedDebuff>()))
        {
            HasBleed = true;
        }
    }

    public override void UpdateLifeRegen(NPC npc, ref int damage)
    {
        if (!HasBleed)
        {
            return;
        }
        // Fixed bleed damage instead of percentage-based damage.
        npc.lifeRegen -= BleedDamage * 2;
        damage = Math.Max(damage, BleedDamage);
    }

    public override void ResetEffects(NPC npc)
    {
        if (!npc.HasBuff(ModContent.BuffType<BleedDebuff>()))
        {
            HasBleed = false;
        }
    }

    public override void DrawEffects(NPC npc, ref Color drawColor)
    {
        if (!HasBleed)
        {
            return;
        }
        if (Main.rand.NextBool(3))
        {
            int dust = Dust.NewDust(npc.position, npc.width, npc.height, DustID.Blood, 0f, 1.5f, 100, default, 1.1f);
            Main.dust[dust].velocity *= 0.3f;
            Main.dust[dust].noGravity = false;
        }
        drawColor = Color.Lerp(drawColor, new Color(200, 40, 40), 0.45f);
    }
}