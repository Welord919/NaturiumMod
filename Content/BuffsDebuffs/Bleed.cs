using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace NaturiumMod.Content.BuffsDebuffs
{
    public class BleedDebuff : ModBuff
    {
        public override string Texture =>
            "NaturiumMod/Assets/BuffsDebuffs/BleedDebuff";

        public override void SetStaticDefaults()
        {
            Main.debuff[Type] = true;
            Main.buffNoSave[Type] = true;
            Main.buffNoTimeDisplay[Type] = false;

            BuffID.Sets.IsATagBuff[Type] = true;
        }
    }

    public class BleedDebuffNPC : GlobalNPC
    {
        private const int BleedDamage = 20;

        public override bool InstancePerEntity => true;

        public bool hasBleed;

        public override void PostAI(NPC npc)
        {
            if (npc.HasBuff(ModContent.BuffType<BleedDebuff>()))
            {
                hasBleed = true;
            }
        }

        public override void UpdateLifeRegen(
            NPC npc,
            ref int damage)
        {
            if (hasBleed)
            {
                // Fixed bleed damage instead of percentage-based damage.
                npc.lifeRegen -= BleedDamage * 2;

                // Ensure the damage value is at least 20.
                if (damage < BleedDamage)
                {
                    damage = BleedDamage;
                }
            }
        }

        public override void ResetEffects(NPC npc)
        {
            if (!npc.HasBuff(ModContent.BuffType<BleedDebuff>()))
            {
                hasBleed = false;
            }
        }

        public override void DrawEffects(
            NPC npc,
            ref Color drawColor)
        {
            if (hasBleed)
            {
                if (Main.rand.NextBool(3))
                {
                    int dust = Dust.NewDust(
                        npc.position,
                        npc.width,
                        npc.height,
                        DustID.Blood,
                        0f,
                        1.5f,
                        100,
                        default,
                        1.1f
                    );

                    Main.dust[dust].velocity *= 0.3f;
                    Main.dust[dust].noGravity = false;
                }

                drawColor = Color.Lerp(
                    drawColor,
                    new Color(200, 40, 40),
                    0.45f
                );
            }
        }
    }

    public class BleedProcPlayer : ModPlayer
    {
        public bool TornShirtEquipped;

        public override void ResetEffects()
        {
            TornShirtEquipped = false;
        }

        public int GetBleedChance(int baseChance)
        {
            int bonus = TornShirtEquipped ? 25 : 0;

            return Math.Min(100, baseChance + bonus);
        }

        public bool RollBleedChance(int baseChance)
        {
            int chance = GetBleedChance(baseChance);

            return Main.rand.Next(100) < chance;
        }
    }
}