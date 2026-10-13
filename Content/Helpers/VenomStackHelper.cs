using System;
using NaturiumMod.Content.Items.Cards;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace NaturiumMod.Content.Helpers
{
    [Flags]
    public enum VenomDamageTypes
    {
        None = 0,
        Melee = 1,
        Ranged = 2,
        Magic = 4,
        Summon = 8,
        Card = 16
    }

    public class VenomDamagePlayer : ModPlayer
    {
        public int VenomStackCap;
        public float VenomStackDamageBonus;
        public VenomDamageTypes VenomDamageTypes;

        public float BonusDamageVsVenom;

        public override void ResetEffects()
        {
            VenomStackCap = 0;
            VenomStackDamageBonus = 0f;
            VenomDamageTypes = VenomDamageTypes.None;
            BonusDamageVsVenom = 1f;
        }

        public bool CanApplyVenom(DamageClass damageType)
        {
            VenomDamageTypes type = GetDamageType(damageType);
            return VenomDamageTypes.HasFlag(type);
        }

        private static VenomDamageTypes GetDamageType(DamageClass damageType)
        {
            if (damageType == ModContent.GetInstance<CardDamage>())
                return VenomDamageTypes.Card;

            if (damageType == DamageClass.Melee)
                return VenomDamageTypes.Melee;

            if (damageType == DamageClass.Ranged)
                return VenomDamageTypes.Ranged;

            if (damageType == DamageClass.Magic)
                return VenomDamageTypes.Magic;

            if (damageType == DamageClass.Summon ||
                damageType == DamageClass.SummonMeleeSpeed)
            {
                return VenomDamageTypes.Summon;
            }

            return VenomDamageTypes.None;
        }
    }

    public static class VenomHelper
    {
        public const int VenomDuration = 180;
        public const int MaxPossibleStacks = 20;

        public static void ApplyVenom(
            Player player,
            NPC target,
            DamageClass damageType)
        {
            var venom = player.GetModPlayer<VenomDamagePlayer>();

            if (venom.VenomStackCap <= 0)
                return;

            if (!venom.CanApplyVenom(damageType))
                return;

            target.AddBuff(BuffID.Venom, VenomDuration);

            var counter = target.GetGlobalNPC<VenomCounterGlobalNPC>();

            // Every hit adds exactly 1 stack.
            counter.venomStacks = Math.Min(
                counter.venomStacks + 1,
                venom.VenomStackCap
            );

            // Use the strongest active Venom effect.
            counter.damagePerStackBonus = Math.Max(
                counter.damagePerStackBonus,
                venom.VenomStackDamageBonus
            );
        }

        public static void ApplyBonusVsVenom(
            Player player,
            NPC target,
            ref NPC.HitModifiers modifiers)
        {
            var venom = player.GetModPlayer<VenomDamagePlayer>();

            if (venom.BonusDamageVsVenom <= 1f)
                return;

            if (target.HasBuff(BuffID.Venom) ||
                target.HasBuff(BuffID.Poisoned))
            {
                modifiers.SourceDamage *= venom.BonusDamageVsVenom;
            }
        }
    }

    public class VenomCounterGlobalNPC : GlobalNPC
    {
        public override bool InstancePerEntity => true;

        public int venomStacks;
        public float damagePerStackBonus;

        private int decayTimer;

        public override void ResetEffects(NPC npc)
        {
            decayTimer++;

            if (decayTimer < 180)
                return;

            decayTimer = 0;

            if (venomStacks > 0)
                venomStacks--;

            if (venomStacks <= 0)
                damagePerStackBonus = 0f;
        }

        public override void ModifyIncomingHit(
            NPC npc,
            ref NPC.HitModifiers modifiers)
        {
            if (venomStacks <= 0 ||
                damagePerStackBonus <= 0f)
            {
                return;
            }

            float bonus =
                1f + damagePerStackBonus * venomStacks;

            modifiers.SourceDamage *= bonus;
        }
    }

    public class VenomGlobalItem : GlobalItem
    {
        public override void ModifyHitNPC(
            Item item,
            Player player,
            NPC target,
            ref NPC.HitModifiers modifiers)
        {
            VenomHelper.ApplyBonusVsVenom(
                player,
                target,
                ref modifiers
            );
        }

        public override void OnHitNPC(
            Item item,
            Player player,
            NPC target,
            NPC.HitInfo hit,
            int damageDone)
        {
            VenomHelper.ApplyVenom(
                player,
                target,
                item.DamageType
            );
        }
    }

    public class VenomGlobalProjectile : GlobalProjectile
    {
        public override void ModifyHitNPC(
            Projectile projectile,
            NPC target,
            ref NPC.HitModifiers modifiers)
        {
            Player player = Main.player[projectile.owner];

            VenomHelper.ApplyBonusVsVenom(
                player,
                target,
                ref modifiers
            );
        }

        public override void OnHitNPC(
            Projectile projectile,
            NPC target,
            NPC.HitInfo hit,
            int damageDone)
        {
            Player player = Main.player[projectile.owner];

            VenomHelper.ApplyVenom(
                player,
                target,
                projectile.DamageType
            );
        }
    }
}