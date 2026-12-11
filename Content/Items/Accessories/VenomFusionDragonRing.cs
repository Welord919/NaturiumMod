using NaturiumMod.Content.Helpers;
using NaturiumMod.Content.Items.Accessories.CraftingTrees;
using NaturiumMod.Content.Cards.Fusion;
using NaturiumMod.Content.Cards.Gear;
using NaturiumMod.Content.Cards.Systems;
using NaturiumMod.Content.Items.Consumables;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace NaturiumMod.Content.Items.Accessories
{
    public class VenomFusionDragonRing : ModItem
    {
        public override string Texture =>
            "NaturiumMod/Assets/Items/Accessories/VenomFusionDragonRing";

        public override void SetDefaults()
        {
            Item.width = 26;
            Item.height = 26;
            Item.accessory = true;
            Item.rare = ItemRarityID.Pink;
            Item.value = Item.buyPrice(gold: 12);
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            var venom = player.GetModPlayer<VenomDamagePlayer>();

            venom.VenomStackCap = 15;
            venom.VenomStackDamageBonus = 0.02f;
            venom.VenomDamageTypes |=
                VenomDamageTypes.Melee |
                VenomDamageTypes.Card;

            player.GetModPlayer<FusionistRingPlayer>().fusionistRingActive = true;

            var boost = player.GetModPlayer<WeaponBoostPlayer>();
            boost.activeBoosts["Fusion"] = true;

            player.blockRange += 2;
            player.moveSpeed += 0.10f;
            player.runAcceleration *= 1.03f;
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
                    item.type == ModContent.ItemType<GreedyVenomFusionDragonRing>())
                {
                    return false;
                }
            }

            return base.CanEquipAccessory(player, slot, modded);
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<VenomRing>(), 1)
                .AddIngredient(ModContent.ItemType<PlagueResin>(), 10)
                .AddIngredient(ModContent.ItemType<DarkEssence>(), 10)
                .AddIngredient(ModContent.ItemType<FusionistRing>(), 1)
                .AddTile(TileID.TinkerersWorkbench)
                .Register();
        }
    }
}