
using NaturiumMod.Content.Helpers;
using NaturiumMod.Content.Items.Accessories.CraftingTrees;
using NaturiumMod.Content.Cards.LOB;
using NaturiumMod.Content.Cards.Systems;
using NaturiumMod.Content.Items.Materials;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace NaturiumMod.Content.Items
{
    public class StarterBag : ModItem
    {
        public override string Texture =>
            "NaturiumMod/Assets/Items/Consumables/StarterBag";

        public override void SetStaticDefaults()
        {
            ItemID.Sets.OpenableBag[Type] = true;
        }

        public override void SetDefaults()
        {
            Item.width = 32;
            Item.height = 32;
            Item.maxStack = 999;
            Item.rare = ItemRarityID.Blue;
            Item.value = Item.buyPrice(gold: 1);

            Item.consumable = true;
        }

        public override bool CanRightClick()
        {
            return true;
        }

        public override void RightClick(Player player)
        {
            var source = player.GetSource_OpenItem(Type);

            // Starting bars and health.
            player.QuickSpawnItem(source, ItemID.CopperBar, 100);
            player.QuickSpawnItem(source, ItemID.TinBar, 100);
            player.QuickSpawnItem(source, ItemID.IronBar, 100);
            player.QuickSpawnItem(source, ItemID.LeadBar, 100);
            player.QuickSpawnItem(source, ItemID.SilverBar, 75);
            player.QuickSpawnItem(source, ItemID.TungstenBar, 75);
            player.QuickSpawnItem(source, ItemID.GoldBar, 50);
            player.QuickSpawnItem(source, ItemID.PlatinumBar, 50);
            player.QuickSpawnItem(source, ItemID.LifeCrystal, 5);
            player.QuickSpawnItem(source, ModContent.ItemType<BarkionsBark>(), 250);
            player.QuickSpawnItem(source, ModContent.ItemType<NaturiumOre>(), 50);
            player.QuickSpawnItem(source, ItemID.SilverCoin, 10);

            // Crafting stations.
            player.QuickSpawnItem(source, ItemID.WorkBench, 1);
            player.QuickSpawnItem(source, ItemID.Furnace, 1);
            player.QuickSpawnItem(source, ItemID.IronAnvil, 1);

            //Weapons
            player.QuickSpawnItem(source, ItemID.WoodenBow, 1);
            player.QuickSpawnItem(source, ItemID.WoodenSword, 1);
            player.QuickSpawnItem(source, ItemID.WandofSparking, 1);
            player.QuickSpawnItem(source, ItemID.BabyBirdStaff, 1);

            // Exploration and survival supplies.
            player.QuickSpawnItem(source, ItemID.Wood, 300);
            player.QuickSpawnItem(source, ItemID.Acorn, 25);
            player.QuickSpawnItem(source, ItemID.WoodenArrow, 200);
            player.QuickSpawnItem(source, ItemID.LesserHealingPotion, 10);
            player.QuickSpawnItem(source, ItemID.Torch, 100);
            player.QuickSpawnItem(source, ItemID.Rope, 200);

            //Card Packs
            player.QuickSpawnItem(source, ModContent.ItemType<PackLOB_Common>(), 10);
            player.QuickSpawnItem(source, ModContent.ItemType<PackLOB_Rare>(), 5);
            player.QuickSpawnItem(source, ModContent.ItemType<PackLOB_Super>(), 3);
            player.QuickSpawnItem(source, ModContent.ItemType<PackLOB_Ultra>(), 1);
        }
    }

    public class StarterBagPlayer : ModPlayer
    {
        public override IEnumerable<Item> AddStartingItems(bool mediumCoreDeath)
        {
            if (mediumCoreDeath || !ModContent.GetInstance<NaturiumConfig>().StarterBag)
                return Array.Empty<Item>();
            return new Item[]
            {
                new Item(ModContent.ItemType<StarterBag>())
            };
        }
    }
}
