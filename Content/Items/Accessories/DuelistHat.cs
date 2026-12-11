using NaturiumMod.Content.Helpers;
using NaturiumMod.Content.Cards.Fusion;
using NaturiumMod.Content.Cards.Gear;
using NaturiumMod.Content.Cards.Systems;
using NaturiumMod.Content.Cards.LOB;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace NaturiumMod.Content.Items.Accessories
{
    public class DuelistHat : ModItem
    {
        public override string Texture => "NaturiumMod/Assets/Items/Accessories/DuelistHat";

        public override void SetDefaults()
        {
            Item.width = 26;
            Item.height = 26;
            Item.accessory = true;
            Item.rare = ItemRarityID.Green;
            Item.value = Item.buyPrice(gold: 2);
            Item.defense = 2;
        }
        public override void UpdateEquip(Player player)
        {
            player.GetModPlayer<CardDropPlayer>().CardDropBoost += 0.05f;

        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<DarkEssence>(), 13)
                .AddIngredient(ModContent.ItemType<LightEssence>(), 13)
                .AddIngredient(ModContent.ItemType<WindEssence>(), 13)
                .AddIngredient(ModContent.ItemType<EarthEssence>(), 13)
                .AddIngredient(ModContent.ItemType<WaterEssence>(), 13)
                .AddIngredient(ModContent.ItemType<FireEssence>(), 13)
                .AddIngredient(ItemID.RedHat, 1)
                .AddTile(TileID.TinkerersWorkbench)
                .Register();
        }
    }
}
