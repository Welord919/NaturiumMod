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
    public class IceBarrierIcon : ModItem
    {
        public override string Texture =>
            "NaturiumMod/Assets/Items/IceBarrier/IceBarrierIcon";

        public override void SetDefaults()
        {
            Item.width = 28;
            Item.height = 28;
            Item.accessory = true;
            Item.rare = ItemRarityID.Blue;
            Item.value = Item.buyPrice(silver: 30);
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetModPlayer<IceDamagePlayer>().IceWeaponDamage *= 1.1f;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<WaterEssence>(), 3)
                .AddIngredient(ModContent.ItemType<IceBarrierCore>(), 25)
                .AddIngredient(ModContent.ItemType<CharmBase>(), 1)
                .AddTile(TileID.TinkerersWorkbench)
                .Register();
        }
    }
}