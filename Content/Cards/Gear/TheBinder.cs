using NaturiumMod.Content.Cards.Systems;
using NaturiumMod.Content.Cards;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace NaturiumMod.Content.Cards.Gear
{
    public class TheBinder : ModItem
    {

        public override string Texture =>
            "NaturiumMod/Assets/Items/Cards/TheBinder";

        public List<Item> StoredCards { get; private set; } =
            new List<Item>();

        public bool AutoStoreCards { get; private set; }

        // Changes whenever the stored contents are modified.

        public long StorageRevision { get; private set; }

        public override void SetDefaults()
        {
            Item.width = 32;
            Item.height = 32;
            Item.maxStack = 1;
            Item.rare = ItemRarityID.Orange;
            Item.value = Item.buyPrice(gold: 5);
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.useTime = 10;
            Item.useAnimation = 10;
            Item.useTurn = true;
            Item.noMelee = true;
            Item.autoReuse = false;
            Item.noUseGraphic = false;
        }

        public override bool AltFunctionUse(Player player) => false;

        // Enable right-clicking the Binder directly in inventory.

        public override bool CanRightClick() => true;

        public override void RightClick(Player player)
        {
            if (player.whoAmI != Main.myPlayer)
                return;
            BinderStorageSystem.Open(this);
        }

        // Prevent the Binder from being consumed by inventory right-click.

        public override bool ConsumeItem(Player player) => false;

        public override bool CanUseItem(Player player) => true;

        public override bool? UseItem(Player player)
        {
            if (player.whoAmI != Main.myPlayer)
                return true;
            BinderStorageSystem.Open(this);
            return true;
        }

        public void ToggleAutoStore(Player player)
        {
            AutoStoreCards = !AutoStoreCards;
            SoundEngine.PlaySound(
                SoundID.MenuTick,
                player.Center
            );
            BinderStorageSystem.RefreshIfOpen(this);
        }

        private void MarkStorageChanged()
        {
            StorageRevision++;
            BinderStorageSystem.RefreshIfOpen(this);
        }

        public bool StoreCard(Item item)
        {
            if (!IsCard(item))
                return false;
            int amountToAdd = Math.Max(1, item.stack);
            int existingIndex = StoredCards.FindIndex(stored =>
                stored != null &&
                !stored.IsAir &&
                stored.type == item.type &&
                stored.prefix == item.prefix
            );
            if (existingIndex >= 0)
            {
                Item existing = StoredCards[existingIndex];
                long combinedStack =
                    (long)Math.Max(1, existing.stack) + amountToAdd;
                existing.stack = (int)Math.Min(
                    int.MaxValue,
                    combinedStack
                );
                StoredCards.RemoveAt(existingIndex);
                StoredCards.Insert(0, existing);
            }
            else
            {
                Item stored = item.Clone();
                stored.stack = amountToAdd;
                stored.favorited = false;
                StoredCards.Insert(0, stored);
            }
            MarkStorageChanged();
            return true;
        }

        public bool RemoveCard(Item item)
        {
            return RemoveCard(item, true, out _);
        }

        public bool RemoveCard(
            Item item,
            bool entireStack,
            out Item removed)
        {
            removed = new Item();
            int index = StoredCards.FindIndex(stored =>
                ReferenceEquals(stored, item)
            );
            if (index < 0)
                return false;
            Item storedItem = StoredCards[index];
            int storedCount = Math.Max(1, storedItem.stack);
            int amountToRemove = entireStack ? storedCount : 1;
            removed = storedItem.Clone();
            removed.stack = amountToRemove;
            storedItem.stack = storedCount - amountToRemove;
            if (storedItem.stack <= 0)
                StoredCards.RemoveAt(index);
            MarkStorageChanged();
            return true;
        }

        private static bool IsWithinNamespace(string namespaceName, string root)
        {
            return namespaceName.Equals(root, StringComparison.OrdinalIgnoreCase) ||
                namespaceName.StartsWith(root + ".", StringComparison.OrdinalIgnoreCase);
        }

        public static bool IsCard(Item item)
        {
            if (item == null || item.IsAir || item.ModItem == null)
                return false;

            // The Binder is in the current card namespace, but is not itself a card.
            if (item.ModItem is TheBinder)
                return false;

            // Never store vanilla or modded openable bags as cards.
            if (item.type >= ItemID.None &&
                item.type < ItemID.Sets.OpenableBag.Length &&
                ItemID.Sets.OpenableBag[item.type])
            {
                return false;
            }

            // Some custom packs do not set OpenableBag, so also exclude their
            // conventional class names. This does not exclude right-clickable cards.
            string className = item.ModItem.GetType().Name;
            if (className.IndexOf("Pack", StringComparison.OrdinalIgnoreCase) >= 0 ||
                className.IndexOf("Booster", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return false;
            }

            // Prefer the shared card base class when present. This supports
            // BaseCardUltra, BaseCardFusion, and other BaseCard-derived classes.
            for (Type current = item.ModItem.GetType();
                 current != null && current != typeof(ModItem);
                 current = current.BaseType)
            {
                if (current.Name.StartsWith("BaseCard", StringComparison.OrdinalIgnoreCase))
                    return true;
            }

            string namespaceName = item.ModItem.GetType().Namespace ?? string.Empty;

            // Older NaturiumMod cards used Content.Items.Cards.
            if (IsWithinNamespace(namespaceName, "NaturiumMod.Content.Items.Cards"))
                return true;

            // Current cards use Content.Cards. Gear and Systems are infrastructure
            // namespaces, not card-item namespaces.
            return IsWithinNamespace(namespaceName, "NaturiumMod.Content.Cards") &&
                !IsWithinNamespace(namespaceName, "NaturiumMod.Content.Cards.Gear") &&
                !IsWithinNamespace(namespaceName, "NaturiumMod.Content.Cards.Systems");
        }

        public override void SaveData(TagCompound tag)
        {
            tag["AutoStoreCards"] = AutoStoreCards;
            tag["StoredCards"] = StoredCards
                .Where(item => item != null && !item.IsAir && IsCard(item))
                .Select(ItemIO.Save)
                .ToList();
        }

        public override void LoadData(TagCompound tag)
        {
            AutoStoreCards =
                tag.ContainsKey("AutoStoreCards") &&
                tag.GetBool("AutoStoreCards");
            StoredCards.Clear();
            if (tag.ContainsKey("StoredCards"))
            {
                foreach (TagCompound savedItem in
                    tag.GetList<TagCompound>("StoredCards"))
                {
                    Item loaded = ItemIO.Load(savedItem);
                    if (!loaded.IsAir && IsCard(loaded))
                        StoredCards.Add(loaded);
                }
            }
            MergeDuplicateCards();
            MarkStorageChanged();
        }

        private void MergeDuplicateCards()
        {
            List<Item> merged = new List<Item>();
            foreach (Item item in StoredCards)
            {
                if (item == null || item.IsAir || !IsCard(item))
                    continue;
                Item existing = merged.Find(stored =>
                    stored.type == item.type &&
                    stored.prefix == item.prefix
                );
                if (existing != null)
                {
                    long combined =
                        (long)Math.Max(1, existing.stack) +
                        Math.Max(1, item.stack);
                    existing.stack = (int)Math.Min(
                        int.MaxValue,
                        combined
                    );
                }
                else
                {
                    merged.Add(item);
                }
            }
            StoredCards.Clear();
            StoredCards.AddRange(merged);
        }

        public override void NetSend(BinaryWriter writer)
        {
            writer.Write(AutoStoreCards);
            writer.Write(StoredCards.Count);
            foreach (Item stored in StoredCards)
            {
                ItemIO.Send(
                    stored,
                    writer,
                    writeStack: true,
                    writeFavorite: true
                );
            }
        }

        public override void NetReceive(BinaryReader reader)
        {
            AutoStoreCards = reader.ReadBoolean();
            int count = reader.ReadInt32();
            if (count < 0 || count > 1_000_000)
            {
                throw new IOException(
                    $"Invalid The Binder card count: {count}"
                );
            }
            StoredCards.Clear();
            for (int i = 0; i < count; i++)
            {
                Item stored = ItemIO.Receive(
                    reader,
                    readStack: true,
                    readFavorite: true
                );
                if (!stored.IsAir && IsCard(stored))
                    StoredCards.Add(stored);
            }
            MergeDuplicateCards();
            MarkStorageChanged();
        }
    }
}
