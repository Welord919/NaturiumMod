using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace NaturiumMod.Content.Items.Accessories
{
    public static class CardBinderHelper
    {
        public static bool TryStorePackReward(
            Player player,
            Item reward)
        {
            if (player == null ||
                !player.active ||
                !TheBinder.IsCard(reward))
            {
                return false;
            }

            TheBinder binder = FindEnabledBinder(player);

            return binder != null && binder.StoreCard(reward);
        }

        public static TheBinder FindEnabledBinder(Player player)
        {
            if (player == null || !player.active)
                return null;

            // Prefer the Binder that is currently open.
            TheBinder openBinder =
                BinderStorageSystem.GetOpenBinder(player);

            if (openBinder != null && openBinder.AutoStoreCards)
                return openBinder;

            // Search the player's inventory for an enabled Binder.
            for (int i = 0; i < player.inventory.Length; i++)
            {
                Item item = player.inventory[i];

                if (!item.IsAir &&
                    item.ModItem is TheBinder binder &&
                    binder.AutoStoreCards)
                {
                    return binder;
                }
            }

            return null;
        }
    }

    public class BinderPackRewardGlobalItem : GlobalItem
    {
        public override bool CanRightClick(Item item)
        {
            // Right-clickable packs must retain their normal opening
            // behavior and must never be intercepted as stored cards.
            if (item == null ||
                item.IsAir ||
                item.ModItem == null ||
                item.ModItem.CanRightClick())
            {
                return false;
            }

            if (item.type >= ItemID.None &&
                item.type < ItemID.Sets.OpenableBag.Length &&
                ItemID.Sets.OpenableBag[item.type])
            {
                return false;
            }

            // Only allow Shift + right-click storage for real card items.
            return TheBinder.IsCard(item) &&
                BinderStorageSystem.CanShiftRightClickStore(
                    Main.LocalPlayer
                );
        }

        public override void RightClick(
            Item item,
            Player player)
        {
            // Repeat the pack checks here as a safeguard in case the
            // item's own right-click behavior also runs.
            if (item == null ||
                item.IsAir ||
                item.ModItem == null ||
                item.ModItem.CanRightClick())
            {
                return;
            }

            if (item.type >= ItemID.None &&
                item.type < ItemID.Sets.OpenableBag.Length &&
                ItemID.Sets.OpenableBag[item.type])
            {
                return;
            }

            if (!BinderStorageSystem.CanShiftRightClickStore(player) ||
                !TheBinder.IsCard(item))
            {
                return;
            }

            BinderStorageSystem.TryShiftRightClickStore(
                player,
                item
            );
        }

        public override void OnSpawn(
            Item item,
            IEntitySource source)
        {
            if (item == null ||
                item.IsAir ||
                !TheBinder.IsCard(item))
            {
                return;
            }

            if (source is EntitySource_ItemOpen itemOpen &&
                CardBinderHelper.TryStorePackReward(
                    itemOpen.Player,
                    item
                ))
            {
                // The reward itself has been copied into Binder storage.
                item.TurnToAir();
            }
        }
    }
}