using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using NaturiumMod.Content.Helpers;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.GameContent;
using Terraria.ModLoader.IO;

namespace NaturiumMod.Content.Cards.Tournament
{
    public class SummonedSkull : BaseCardUltra
    {
        public override string Texture =>
            "NaturiumMod/Assets/Items/Cards/TournamentPacks/SummonedSkull";

        public override string CardSubtype => "Fiend";
        public override string CardAttribute => "Dark";

        private int usesLeft = 10;

        public override void SetDefaults()
        {
            base.SetDefaults();

            // The card remains manually consumed after ten attacks.
            Item.consumable = false;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.useTime = 25;
            Item.useAnimation = 25;
            Item.damage = 100;
            Item.knockBack = 5f;
            Item.noMelee = true;
            Item.shootSpeed = 0f;
            Item.UseSound = SoundID.Item8;
            Item.shoot = ModContent.ProjectileType<ArchfiendLightning>();
        }

        public override bool CanUseItem(Player player)
        {
            return usesLeft > 0 &&
                !player.HasBuff(ModContent.BuffType<SummoningSickness>());
        }

        public override bool? UseItem(Player player)
        {
            usesLeft--;

            player.AddBuff(
                ModContent.BuffType<SummoningSickness>(),
                25
            );

            ArchfiendAttackHelper.FireSummonedSkull(
                this,
                player,
                ModContent.GetInstance<CardDamage>()
            );

            if (usesLeft <= 0)
            {
                // Preserve BaseCardUltra's Monster Reborn behavior.
                ConsumeCard(player);
                usesLeft = 10;
            }

            return true;
        }
        // Prevent the default Shoot hook from creating an extra projectile.
        public override bool Shoot(
            Player player,
            EntitySource_ItemUse_WithAmmo source,
            Vector2 position,
            Vector2 velocity,
            int type,
            int damage,
            float knockback)
        {
            return false;
        }
    }
    // <summary>
    /// Tracks the player's Archfiend level. The level is displayed as one of
    /// SummonedSkullBuff1 through SummonedSkullBuff5 instead of chat text.
    /// </summary>
    public class ArchfiendPlayer : ModPlayer
    {
        public const int MaxArchfiendStacks = 5;

        private const int VisualBuffDuration = 36000;
        private const int RefreshBuffWhenBelow = 18000;

        private const int TicksPerStackDecay = 5 * 60;
        private const int TicksPerMaxTierDuration = 15 * 60;

        private static int[] cachedBuffTypes;

        private int stackDecayTimer;
        private int maxTierTimer;

        public int ArchfiendStacks { get; private set; }

        public bool HasMaxArchfiendStacks =>
            ArchfiendStacks >= MaxArchfiendStacks;

        public bool TryAddArchfiendStack()
        {
            if (ArchfiendStacks >= MaxArchfiendStacks)
                return false;

            ArchfiendStacks++;

            if (ArchfiendStacks >= MaxArchfiendStacks)
            {
                // Tier 5 now lasts 15 seconds before resetting to Tier 1.
                maxTierTimer = TicksPerMaxTierDuration;
                stackDecayTimer = 0;
            }
            else
            {
                // Tiers 1-4 keep the normal five-second decay timer.
                stackDecayTimer = TicksPerStackDecay;
                maxTierTimer = 0;
            }

            RefreshArchfiendBuff();
            return true;
        }

        public override void PostUpdate()
        {
            if (ArchfiendStacks >= MaxArchfiendStacks)
            {
                // Hold Tier 5 without losing stacks for 15 seconds.
                if (maxTierTimer <= 0)
                    maxTierTimer = TicksPerMaxTierDuration;

                maxTierTimer--;

                if (maxTierTimer <= 0)
                {
                    // Reset Tier 5 directly to Tier 1.
                    ArchfiendStacks = 1;

                    maxTierTimer = 0;

                    // Tier 1 gets its normal five-second decay timer.
                    stackDecayTimer = TicksPerStackDecay;
                }
            }
            else if (ArchfiendStacks > 0)
            {
                maxTierTimer = 0;

                // Existing decay behavior for Tiers 1-4.
                if (stackDecayTimer <= 0)
                    stackDecayTimer = TicksPerStackDecay;

                stackDecayTimer--;

                if (stackDecayTimer <= 0)
                {
                    ArchfiendStacks = Math.Max(
                        0,
                        ArchfiendStacks - 1
                    );

                    stackDecayTimer = ArchfiendStacks > 0
                        ? TicksPerStackDecay
                        : 0;
                }
            }
            else
            {
                stackDecayTimer = 0;
                maxTierTimer = 0;
            }

            // Keep the displayed buff icon synchronized with the stack level.
            RefreshArchfiendBuff();
        }

        private void RefreshArchfiendBuff()
        {
            int[] buffTypes = GetArchfiendBuffTypes();

            int currentBuff = ArchfiendStacks > 0
                ? buffTypes[
                    Math.Clamp(
                        ArchfiendStacks,
                        1,
                        MaxArchfiendStacks
                    ) - 1
                ]
                : -1;

            for (int i = 0; i < buffTypes.Length; i++)
            {
                int buffType = buffTypes[i];

                if (buffType != currentBuff && Player.HasBuff(buffType))
                    Player.ClearBuff(buffType);
            }

            if (currentBuff < 0)
                return;

            int buffIndex = Player.FindBuffIndex(currentBuff);

            if (buffIndex < 0)
            {
                Player.AddBuff(currentBuff, VisualBuffDuration);
            }
            else if (Player.buffTime[buffIndex] < RefreshBuffWhenBelow)
            {
                Player.buffTime[buffIndex] = VisualBuffDuration;
            }
        }

        private static int[] GetArchfiendBuffTypes()
        {
            return cachedBuffTypes ??= new int[]
            {
            ModContent.BuffType<SummonedSkullBuff1>(),
            ModContent.BuffType<SummonedSkullBuff2>(),
            ModContent.BuffType<SummonedSkullBuff3>(),
            ModContent.BuffType<SummonedSkullBuff4>(),
            ModContent.BuffType<SummonedSkullBuff5>()
            };
        }

        private static bool IsArchfiendDamageClass(DamageClass damageClass)
        {
            return damageClass == DamageClass.Magic ||
                damageClass == ModContent.GetInstance<CardDamage>();
        }

        public override void ModifyHitNPCWithItem(
            Item item,
            NPC target,
            ref NPC.HitModifiers modifiers)
        {
            if (ArchfiendStacks <= 0 ||
                !IsArchfiendDamageClass(item.DamageType))
                return;

            modifiers.SourceDamage *= 1f + 0.10f * ArchfiendStacks;
        }

        public override void ModifyHitNPCWithProj(
            Projectile proj,
            NPC target,
            ref NPC.HitModifiers modifiers)
        {
            if (ArchfiendStacks <= 0 ||
                !IsArchfiendDamageClass(proj.DamageType))
                return;

            modifiers.SourceDamage *= 1f + 0.10f * ArchfiendStacks;
        }

        public override void SaveData(TagCompound tag)
        {
            if (ArchfiendStacks > 0)
            {
                tag["ArchfiendStacks"] = ArchfiendStacks;

                if (ArchfiendStacks >= MaxArchfiendStacks)
                {
                    tag["ArchfiendMaxTierTimer"] = Math.Clamp(
                        maxTierTimer,
                        1,
                        TicksPerMaxTierDuration
                    );
                }
                else
                {
                    tag["ArchfiendDecayTimer"] = Math.Clamp(
                        stackDecayTimer,
                        1,
                        TicksPerStackDecay
                    );
                }
            }
        }

        public override void LoadData(TagCompound tag)
        {
            ArchfiendStacks = Math.Clamp(
                tag.GetInt("ArchfiendStacks"),
                0,
                MaxArchfiendStacks
            );

            if (ArchfiendStacks >= MaxArchfiendStacks)
            {
                // Restore the remaining Tier 5 duration when loading.
                maxTierTimer = Math.Clamp(
                    tag.ContainsKey("ArchfiendMaxTierTimer")
                        ? tag.GetInt("ArchfiendMaxTierTimer")
                        : TicksPerMaxTierDuration,
                    1,
                    TicksPerMaxTierDuration
                );

                stackDecayTimer = 0;
            }
            else
            {
                maxTierTimer = 0;

                stackDecayTimer = ArchfiendStacks > 0
                    ? Math.Clamp(
                        tag.ContainsKey("ArchfiendDecayTimer")
                            ? tag.GetInt("ArchfiendDecayTimer")
                            : TicksPerStackDecay,
                        1,
                        TicksPerStackDecay
                    )
                    : 0;
            }
        }
    }

    /// <summary>
    /// Shared setup for the five visual stack-level buffs. Each level points
    /// at its own PNG under Assets/Buffs, named after the buff class.
    /// </summary>
    public abstract class SummonedSkullStackBuff : ModBuff
    {
        protected abstract int StackLevel { get; }

        public override string Texture =>
            $"NaturiumMod/Assets/BuffsDebuffs/SummonedSkullBuff{StackLevel}";

        public override void SetStaticDefaults()
        {
            Main.debuff[Type] = false;
            Main.buffNoTimeDisplay[Type] = true;
            Main.buffNoSave[Type] = true;
        }

        // This icon represents a saved stack level, so players should not be
        // able to right-click the icon to cancel the displayed buff.
        public override bool RightClick(int buffIndex) => false;
    }

    public class SummonedSkullBuff1 : SummonedSkullStackBuff
    {
        protected override int StackLevel => 1;
    }

    public class SummonedSkullBuff2 : SummonedSkullStackBuff
    {
        protected override int StackLevel => 2;
    }

    public class SummonedSkullBuff3 : SummonedSkullStackBuff
    {
        protected override int StackLevel => 3;
    }

    public class SummonedSkullBuff4 : SummonedSkullStackBuff
    {
        protected override int StackLevel => 4;
    }

    public class SummonedSkullBuff5 : SummonedSkullStackBuff
    {
        protected override int StackLevel => 5;
    }
}