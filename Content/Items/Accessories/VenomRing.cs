using NaturiumMod.Content.Helpers;
using NaturiumMod.Content.Items.Materials;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace NaturiumMod.Content.Items.Accessories
{
    public class VenomRing : ModItem
    {
        public override string Texture =>
            "NaturiumMod/Assets/Items/Accessories/VenomRing";

        public override void SetDefaults()
        {
            Item.width = 26;
            Item.height = 26;
            Item.accessory = true;
            Item.rare = ItemRarityID.LightRed;
            Item.value = Item.buyPrice(gold: 6);
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            var venom = player.GetModPlayer<VenomDamagePlayer>();

            venom.VenomStackCap = 10;
            venom.VenomStackDamageBonus = 0.01f;
            venom.VenomDamageTypes |= VenomDamageTypes.Melee;

            //venom.BonusDamageVsVenom = 1.10f;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<CharmBase>(), 1)
                .AddIngredient(ModContent.ItemType<PoisonBulb>(), 3)
                .AddTile(TileID.TinkerersWorkbench)
                .Register();
        }
    }
}