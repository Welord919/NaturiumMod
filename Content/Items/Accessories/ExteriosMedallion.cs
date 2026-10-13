using NaturiumMod.Content.Helpers;
using NaturiumMod.Content.Items.Materials;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace NaturiumMod.Content.Items.Accessories;

internal class ExteriosMedallion : ModItem
{
    public override string Texture => "NaturiumMod/Assets/Items/Accessories/ExteriosMedallion";

    public override void SetDefaults()
    {
        Item.Size = new(20, 20);
        Item.rare = ItemRarityID.LightRed;
        Item.accessory = true;
        Item.value = 100000;
    }

    public override void UpdateAccessory(Player player, bool hideVisual)
    {
        var boost = player.GetModPlayer<WeaponBoostPlayer>();
        boost.activeBoosts["Exterio"] = true;
    }
    public override void AddRecipes()
{
    CreateRecipe()
        .AddIngredient(ModContent.ItemType<CharmBase>(), 1)
        .AddIngredient(ModContent.ItemType<Qliphite>(), 10)
        .AddTile(TileID.MythrilAnvil)
        .Register();
}
}
