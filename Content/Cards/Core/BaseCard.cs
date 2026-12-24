using System;
using System.Collections.Generic;
using NaturiumMod.Content.Cards.LOB;
using NaturiumMod.Content.Cards.Systems;
using NaturiumMod.Content.Helpers;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
namespace NaturiumMod.Content.Cards
{
    // =========================================================
    //  UNIVERSAL BASE CLASS (handles 95% of all card behavior)
    // =========================================================
    public abstract class BaseCard : ModItem, ICard
    {
        // ---- Metadata ----
        public virtual Rarity CardRarity => Rarity.Common;
        public virtual string CardCategory => "Card";
        public virtual string CardSubtype => "";
        // Single-attribute fallback
        public virtual string CardAttribute => "";
        // Multi-attribute support
        public virtual IEnumerable<string> CardAttributes =>
            string.IsNullOrWhiteSpace(CardAttribute)
            ? new[] { "" }
            : new[] { CardAttribute };
        // ---- Registration ----
        public override void SetStaticDefaults()
        {
            CardPools.AllCards.Add(
                new CardEntry(Type, CardCategory, CardSubtype, CardAttributes)
            );
            Item.ResearchUnlockCount = 10;
        }
        // ---- Default card behavior ----
        public override void SetDefaults()
        {
            Item.useTurn = true;
            Item.UseSound = SoundID.Item4;
            Item.consumable = true;
            Item.width = 28;
            Item.height = 28;
            Item.maxStack = 999;
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.useTime = 20;
            Item.useAnimation = 20;
            Item.noUseGraphic = true;
            Item.noMelee = true;
            Item.DamageType = ModContent.GetInstance<CardDamage>();
            ItemTags.AddTagToItem(Type, "Card");
        }
        public override bool CanUseItem(Player player)
            => !player.HasBuff(ModContent.BuffType<SummoningSickness>());
        public override bool? UseItem(Player player)
        {
            OnCardUse(player);
            return true;
        }
        protected virtual void OnCardUse(Player player) { }
        public override bool AltFunctionUse(Player player) => false;
        protected void ConsumeCardManually(Player player, int amount = 1)
        {
            if (amount <= 0)
                return;
            for (int i = 0; i < amount; i++)
            {
                if (player.CountItem(Type) <= 0)
                    break;
                player.ConsumeItem(Type);
            }
        }
    }
    // =========================================================
    //  RARITY-SPECIFIC BASE CLASSES (only override rarity + stats)
    // =========================================================
    public abstract class BaseCardCommon : BaseCard
    {
        public override Rarity CardRarity => Rarity.Common;
        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.rare = ItemRarityID.White;
            Item.value = 25;
        }
    }
    public abstract class BaseCardRare : BaseCard
    {
        public override Rarity CardRarity => Rarity.Rare;
        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.rare = ItemRarityID.Green;
            Item.value = 500;
        }
    }
    public abstract class BaseCardShortPrint : BaseCardRare
    {
        public override Rarity CardRarity => Rarity.ShortPrint;
        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.rare = ItemRarityID.Blue;
            Item.value = 750;
        }
    }
    public abstract class BaseCardSuper : BaseCard
    {
        public override Rarity CardRarity => Rarity.SuperRare;
        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.rare = ItemRarityID.Orange;
            Item.value = 1000;
        }
    }
    public abstract class BaseCardSuperShortPrint : BaseCardSuper
    {
        public override Rarity CardRarity => Rarity.SuperShortPrint;
        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.rare = ItemRarityID.Orange;
            Item.value = 1500;
        }
    }
    public abstract class BaseCardUltra : BaseCard
    {
        public override Rarity CardRarity => Rarity.UltraRare;
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 5;
        }
        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.rare = ItemRarityID.LightRed;
            Item.value = 2000;
        }
        // Shared Monster Reborn effect for ALL Ultra Rare cards.
        // Returning false prevents the Ultra Rare card from being consumed.
        public override bool ConsumeItem(Player player)
        {
            // Monster Reborn protects this Ultra Rare card.
            return !CardUtils.TryApplyMonsterReborn(player, Type);
        }
        public static void ConsumeUltraCard(
            Player player,
            int cardType,
            int amount = 1)
        {
            if (amount <= 0)
                return;
            // If Monster Reborn activates, preserve the card
            // and consume Monster Reborn instead.
            if (CardUtils.TryApplyMonsterReborn(player, cardType))
                return;
            // Use Terraria's consumption method so the shared
            // ConsumeItem hook is respected.
            for (int i = 0; i < amount; i++)
            {
                if (player.CountItem(cardType) <= 0)
                    break;
                player.ConsumeItem(cardType);
            }
        }
        protected void ConsumeCard(Player player, int amount = 1)
        {
            ConsumeUltraCard(player, Type, amount);
        }
    }
    public abstract class BaseCardFusion : BaseCard
    {
        public override Rarity CardRarity => Rarity.Fusion;
        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.rare = ItemRarityID.LightPurple;
            Item.value = 5000;
            ItemTags.AddTagToItem(Type, "Fusion");
        }
    }
    // =========================================================
    //  SPECIAL CASES
    // =========================================================
    public abstract class BaseCardCrafted : BaseCard
    {
        public override Rarity CardRarity => Rarity.Crafted;
        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.rare = ItemRarityID.Cyan;
            Item.value = 1500;
        }
    }
    // No-effect cards
    public abstract class NoEffectCommon : BaseCardCommon
    {
        public override string CardAttribute => ""; // single
        public override IEnumerable<string> CardAttributes => new[] { "" };
        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.value = 25;
            // No use behavior
            Item.useStyle = ItemUseStyleID.None;
            Item.useTime = 0;
            Item.useAnimation = 0;
            Item.noUseGraphic = false;
            Item.consumable = false;
        }
    }
    public abstract class ExodiaPiece : BaseCard
    {
        public override Rarity CardRarity => Rarity.Exodia;
        public override string CardSubtype => "Spellcaster";
        public override IEnumerable<string> CardAttributes => new[] { "Dark" };
        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.rare = ItemRarityID.Yellow;
            Item.value = 1000;
            // No use behavior
            Item.useStyle = ItemUseStyleID.None;
            Item.useTime = 0;
            Item.useAnimation = 0;
            Item.noUseGraphic = false;
            Item.consumable = false;
        }
    }
    public abstract class NoEffectFusionBase : BaseCardFusion
    {
        public override string Texture => "NaturiumMod/Assets/Items/Cards/LOB/NoEffects/LeftLeg";
        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.value = 1500;
            // No use behavior
            Item.useStyle = ItemUseStyleID.None;
            Item.useTime = 0;
            Item.useAnimation = 0;
            Item.noUseGraphic = false;
            Item.consumable = false;
        }
    }
}
