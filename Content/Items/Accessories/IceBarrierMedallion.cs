using NaturiumMod.Content.Helpers;
using NaturiumMod.Content.Cards.Fusion;
using NaturiumMod.Content.Cards.Gear;
using NaturiumMod.Content.Cards.Systems;
using NaturiumMod.Content.Items.Materials;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace NaturiumMod.Content.Items.Accessories
{
    [AutoloadEquip(EquipType.Neck)]
    public class IceBarrierMedallion : ModItem
    {
        public override string Texture =>
            "NaturiumMod/Assets/Items/IceBarrier/IceBarrierMedallion";

        public override void SetDefaults()
        {
            Item.width = 28;
            Item.height = 28;
            Item.accessory = true;
            Item.rare = ItemRarityID.Green;
            Item.value = Item.buyPrice(gold: 1);
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetModPlayer<IceDamagePlayer>().IceWeaponDamage *= 1.15f;
            player.GetModPlayer<FrostburnMinionPlayer>().frostburnMinions = true;
            player.GetModPlayer<MinionInfoPlayer>().minionDisplayEquipped = true;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<RedBeads>(), 1)
                .AddIngredient(ModContent.ItemType<IceBarrierIcon>(), 1)
                .AddIngredient(ModContent.ItemType<WaterEssence>(), 10)
                .AddIngredient(ModContent.ItemType<IceBarrierCore>(), 50)
                .AddTile(TileID.TinkerersWorkbench)
                .Register();
        }

        public override bool CanAccessoryBeEquippedWith(
            Item equippedItem,
            Item incomingItem,
            Player player)
        {
            int ice = ModContent.ItemType<IceBarrierIcon>();
            int beads = ModContent.ItemType<RedBeads>();

            return incomingItem.type != ice &&
                   incomingItem.type != beads;
        }
    }
}