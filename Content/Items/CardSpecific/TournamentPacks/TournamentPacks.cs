using NaturiumMod.Content.Helpers;
using NaturiumMod.Content.Items.Cards.Crafted;
using NaturiumMod.Content.Items.Cards.LOB.SuperShortPrint;
using NaturiumMod.Content.Items.Cards.LOB.UltraRares;
using NaturiumMod.Content.Items.Cards.TournamentPacks.TournamentCards;
using System.Linq;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace NaturiumMod.Content.Items.Cards.TournamentPacks
{
    public static class TournamentPackPools
    {
        private static readonly (int itemType, Rarity rarity) MonsterRebornCard =
            (ModContent.ItemType<MonsterReborn>(), Rarity.SuperShortPrint);

        private static readonly (int itemType, Rarity rarity) PotOfGreedCard =
            (ModContent.ItemType<PotofGreed>(), Rarity.SuperShortPrint);

        private static readonly (int itemType, Rarity rarity) BlueMedicineCard =
            (ModContent.ItemType<BlueMedicine>(), Rarity.Common);

        private static readonly (int itemType, Rarity rarity) BeanSoldierCard =
            (ModContent.ItemType<BeanSoldier>(), Rarity.Common);

        private static readonly (int itemType, Rarity rarity) KuwagataCard =
            (ModContent.ItemType<Kuwagata>(), Rarity.Common);

        private static readonly (int itemType, Rarity rarity) HerculesCard =
            (ModContent.ItemType<HerculesB>(), Rarity.Common);
        private static readonly (int itemType, Rarity rarity) SkyDragonCard =
            (ModContent.ItemType<SkyDragon>(), Rarity.Rare);

        private static readonly (int itemType, Rarity rarity) AxeRaiderCard =
            (ModContent.ItemType<AxeRaider>(), Rarity.SuperRare);

        private static readonly (int itemType, Rarity rarity) SoulOfThePureCard =
            (ModContent.ItemType<SoulofthePure>(), Rarity.SuperRare);

        private static readonly (int itemType, Rarity rarity) MechanicalchaserCard =
            (ModContent.ItemType<MechanicalChaser>(), Rarity.UltraRare);

        private static readonly (int itemType, Rarity rarity) SummonedSkullCard =
            (ModContent.ItemType<SummonedSkull>(), Rarity.UltraRare);
        private static readonly (int itemType, Rarity rarity) BEWDCard =
            (ModContent.ItemType<BEWD>(), Rarity.UltraRare);
        private static readonly (int itemType, Rarity rarity) DarkMagicianCard =
            (ModContent.ItemType<DarkMagician>(), Rarity.UltraRare);
        private static readonly (int itemType, Rarity rarity) REBDCard =
            (ModContent.ItemType<REBD>(), Rarity.UltraRare);
        private static readonly (int itemType, Rarity rarity) MorphingJarCard =
            (ModContent.ItemType<MorphingJar>(), Rarity.UltraRare);

        //If you want to add a T Pack that uses all cards
        public static readonly (int itemType, Rarity rarity)[] AllCards =
        {
            MonsterRebornCard,
            PotOfGreedCard,
            BlueMedicineCard,
            BeanSoldierCard,
            KuwagataCard,
            HerculesCard,
            SkyDragonCard,
            AxeRaiderCard,
            SoulOfThePureCard,
            MechanicalchaserCard,
            SummonedSkullCard,
            BEWDCard,
            DarkMagicianCard,
            REBDCard,
            MorphingJarCard
        };
        // TOURNAMENT PACK 1
        public static readonly (int itemType, Rarity rarity)[] Pack1 =
        {
            MonsterRebornCard,
            PotOfGreedCard,
            BlueMedicineCard,
            BeanSoldierCard,
            KuwagataCard,
            HerculesCard,
            SkyDragonCard,
            AxeRaiderCard,
            SoulOfThePureCard,
            MechanicalchaserCard,
            SummonedSkullCard,
            BEWDCard,
            DarkMagicianCard,
            REBDCard,
        };
        // TOURNAMENT PACK 2
        public static readonly (int itemType, Rarity rarity)[] Pack2 =
        {
            MonsterRebornCard,
            PotOfGreedCard,
            BlueMedicineCard,
            BeanSoldierCard,
            KuwagataCard,
            HerculesCard,
            SkyDragonCard,
            AxeRaiderCard,
            SoulOfThePureCard,
            SummonedSkullCard,
            BEWDCard,
            DarkMagicianCard,
            REBDCard,
            MorphingJarCard
        };
        // TOURNAMENT PACK 3
        public static readonly (int itemType, Rarity rarity)[] Pack3 =
        {
            MonsterRebornCard,
            PotOfGreedCard,
            BlueMedicineCard,
            BeanSoldierCard,
            KuwagataCard,
            HerculesCard,
            SkyDragonCard,
            AxeRaiderCard,
            SoulOfThePureCard,
            MechanicalchaserCard,
            SummonedSkullCard,
            BEWDCard,
            DarkMagicianCard,
            REBDCard,
        };


        // Return the appropriate card pool for a pack number.
        public static (int itemType, Rarity rarity)[] GetPool(int packNumber)
        {
            return packNumber switch
            {
                1 => Pack1,
                2 => Pack2,
                3 => Pack3,
                _ => System.Array.Empty<(int itemType, Rarity rarity)>()
            };
        }

        
        // Used by regular packs to prevent tournament cards
        // from appearing in their normal card pools.
        public static bool IsExclusiveCard(int itemType)
        {
            return AllCards.Any(card => card.itemType == itemType);
        }
    }


    // =============================================================
    // SHARED BEHAVIOR FOR ALL TOURNAMENT PACKS
    // =============================================================

    public abstract class BaseTournamentPack : ModItem
    {
        public abstract int PackNumber { get; }

        public override string Texture =>
            "NaturiumMod/Assets/Items/Cards/TournamentPacks/TournamentPack";

        public override void SetDefaults()
        {
            Item.width = 28;
            Item.height = 28;
            Item.maxStack = 999;
            Item.consumable = true;

            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.noUseGraphic = true;
            Item.useAnimation = 20;
            Item.useTime = 20;
            Item.UseSound = SoundID.Grab;

            Item.value = Item.buyPrice(silver: 50);

            ItemTags.AddTagToItem(Type, "Card");
        }

        public override bool CanRightClick() => true;

        public override void RightClick(Player player)
        {
            // Get the pool belonging to this specific pack.
            var pool = TournamentPackPools.GetPool(PackNumber);

            if (pool.Length == 0)
                return;

            // Randomly choose one card from the pack's pool.
            var card = pool[Main.rand.Next(pool.Length)];

            // Give the card to the player.
            player.QuickSpawnItem(
                player.GetSource_OpenItem(Item.type),
                card.itemType
            );

            // Announce the card and its rarity.
            CardRarityHelper.AnnounceCard(
                player,
                Lang.GetItemNameValue(card.itemType),
                card.rarity
            );
        }
    }


    // =============================================================
    // INDIVIDUAL TOURNAMENT PACKS
    // =============================================================

    public class TournamentPack1 : BaseTournamentPack
    {
        public override int PackNumber => 1;
    }

    public class TournamentPack2 : BaseTournamentPack
    {
        public override int PackNumber => 2;
    }

    public class TournamentPack3 : BaseTournamentPack
    {
        public override int PackNumber => 3;
    }
}