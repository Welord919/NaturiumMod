using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace NaturiumMod.Content.StatusEffects;

public class DecayEffectNPC : GlobalNPC
{
    public bool HasDecay { get; set; }
    public override bool InstancePerEntity => true;

    public override void PostAI(NPC npc)
    {
        if (npc.HasBuff(ModContent.BuffType<DecayEffect>()))
        {
            HasDecay = true;
        }
    }

    public override void UpdateLifeRegen(NPC npc, ref int damage)
    {
        if (!HasDecay)
        {
            return;
        }

        int dps = 6;
        npc.lifeRegen -= dps;
        damage = Math.Max(damage, dps / 2);
    }

    public override void ModifyIncomingHit(NPC npc, ref NPC.HitModifiers modifiers)
    {
        if (HasDecay)
        {
            modifiers.Defense.Flat -= 4;
        }
    }

    public override void ResetEffects(NPC npc)
    {
        if (!npc.HasBuff(ModContent.BuffType<DecayEffect>()))
        {
            HasDecay = false;
        }
    }

    public override void DrawEffects(NPC npc, ref Color drawColor)
    {
        if (!HasDecay)
        {
            return;
        }
        // Purple plague dust
        if (Main.rand.NextBool(4))
        {
            int dust = Dust.NewDust(npc.position, npc.width, npc.height, DustID.Poisoned, 0f, 0f, 150, new Color(180, 0, 255), 1.3f);
            Main.dust[dust].noGravity = true;
        }
        // Slight purple tint on the NPC
        drawColor = Color.Lerp(drawColor, new Color(180, 0, 255), 0.35f);
    }
}