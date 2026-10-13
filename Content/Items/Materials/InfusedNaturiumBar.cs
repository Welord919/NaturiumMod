using NaturiumMod.Content.Helpers;
using NaturiumMod.Content.Tiles.Ores;
using Terraria;
using Terraria.GameContent.Creative;
using Terraria.ID;
using Terraria.ModLoader;

namespace NaturiumMod.Content.Items.Materials;

public class InfusedNaturiumBar : ModItem
{
    public override string Texture => "NaturiumMod/Assets/Items/Materials/InfusedNaturiumBar";

    public override void SetStaticDefaults()
    {
        CreativeItemSacrificesCatalog.Instance.SacrificeCountNeededByItemId[Type] = 25;
    }

    public override void SetDefaults()
    {
        Item.Size = new(20, 20);
        Item.maxStack = 99;
        Item.consumable = true;
        Item.value = Item.buyPrice(0, 0, 15, 0);
        Item.rare = ItemRarityID.LightRed;
        Item.useStyle = ItemUseStyleID.Swing;
        Item.useTurn = true;
        Item.useAnimation = 15;
        Item.useTime = 10;
        Item.autoReuse = true;

        Item.createTile = ModContent.TileType<InfusedNaturiumBarTile>();
        Item.placeStyle = 1;
    }

    public override void AddRecipes()
    {
        CreateRecipe(1)
            .AddIngredient(ModContent.ItemType<NaturiumBar>(), 3)
            .AddIngredient(ModContent.ItemType<NaturesEssence>(), 2)
            .AddTile(TileID.MythrilAnvil)
            .Register();
    }
}
