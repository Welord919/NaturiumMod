using NaturiumMod.Content.Helpers;
using NaturiumMod.Content.Items.Materials;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace NaturiumMod.Content.Items.Accessories;

public class TabletoftheKings : ModItem
{
    public override string Texture => "NaturiumMod/Assets/Items/Accessories/TabletoftheKings";
    public override void SetDefaults()
    {
        Item.width = 32;
        Item.height = 32;
        Item.accessory = true;
        Item.rare = ItemRarityID.LightRed;
        Item.value = Item.sellPrice(gold: 4);
    }

    public override void UpdateAccessory(Player player, bool hideVisual)
    {
        var boost = player.GetModPlayer<WeaponBoostPlayer>();
        boost.activeBoosts["Apophis"] = true;
        player.pickSpeed -= 0.25f;
    }
    public override void AddRecipes()
    {
        CreateRecipe()
            .AddIngredient(ModContent.ItemType<MillenniumPiece>(), 10)
            .AddIngredient(ItemID.GoldBar, 15)
            .AddIngredient(ItemID.Amber, 10)
            .AddIngredient(ItemID.AncientChisel, 1)
            .AddTile(TileID.Anvils)
            .Register();
    }
}

