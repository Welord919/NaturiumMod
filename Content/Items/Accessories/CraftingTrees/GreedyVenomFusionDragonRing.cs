using NaturiumMod.Content.Helpers;
using NaturiumMod.Content.Cards.Fusion;
using NaturiumMod.Content.Cards.Gear;
using NaturiumMod.Content.Cards.Systems;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace NaturiumMod.Content.Items.Accessories.CraftingTrees
{
    public class GreedyVenomFusionDragonRing : ModItem
    {
        public override string Texture =>
            "NaturiumMod/Assets/Items/Accessories/GreedyVenomFusionDragonRing";

        public override void SetDefaults()
        {
            Item.width = 28;
            Item.height = 28;
            Item.accessory = true;
            Item.rare = ItemRarityID.Red;
            Item.value = Item.buyPrice(1, 0, 0, 0);
        }

        public override bool CanEquipAccessory(
            Player player,
            int slot,
            bool modded)
        {
            for (int i = 0; i < player.armor.Length; i++)
            {
                Item item = player.armor[i];

                if (item != null &&
                    !item.IsAir &&
                    item.type == ModContent.ItemType<VenomFusionDragonRing>())
                {
                    return false;
                }
            }

            return base.CanEquipAccessory(player, slot, modded);
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            var venom = player.GetModPlayer<VenomDamagePlayer>();

            venom.VenomStackCap = 20;
            venom.VenomStackDamageBonus = 0.03f;
            venom.VenomDamageTypes =
                VenomDamageTypes.Melee |
                VenomDamageTypes.Ranged |
                VenomDamageTypes.Magic |
                VenomDamageTypes.Summon |
                VenomDamageTypes.Card;

            player.GetModPlayer<FusionistRingPlayer>().fusionistRingActive = true;

            var boost = player.GetModPlayer<WeaponBoostPlayer>();
            boost.activeBoosts["Fusion"] = true;

            player.blockRange += 3;
            player.moveSpeed += 0.10f;
            player.runAcceleration *= 1.03f;
            player.discountAvailable = true;
            player.coinLuck += 0.30f;
            player.luck += 0.05f;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<VenomFusionDragonRing>(), 1)
                .AddIngredient(ItemID.GreedyRing, 1)
                .AddIngredient(ItemID.SoulofNight, 10)
                .AddIngredient(ModContent.ItemType<DarkEssence>(), 30)
                .AddTile(TileID.TinkerersWorkbench)
                .Register();
        }
    }
}