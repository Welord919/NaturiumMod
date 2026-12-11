using NaturiumMod.Content.Helpers;
using NaturiumMod.Content.Tiles.Ores;
using Terraria;
using Terraria.GameContent.Creative;
using Terraria.ID;
using Terraria.ModLoader;

namespace NaturiumMod.Content.Items.Materials;

public class Starsteel : ModItem
{
    public override string Texture => "NaturiumMod/Assets/Items/Materials/NibiricStarsteel";

    public override void SetStaticDefaults()
    {
        CreativeItemSacrificesCatalog.Instance.SacrificeCountNeededByItemId[Type] = 10;
    }

    public override void SetDefaults()
    {
        Item.Size = new(20, 20);
        Item.maxStack = 99;
        Item.consumable = true;
        Item.value = Item.buyPrice(0, 0, 15, 75);
        Item.rare = ItemRarityID.Orange;
        Item.useStyle = ItemUseStyleID.Swing;
        Item.useTurn = true;
        Item.useAnimation = 15;
        Item.useTime = 10;
        Item.autoReuse = true;

        Item.createTile = ModContent.TileType<StarsteelTile>();
        Item.placeStyle = 1;
    }

    public override void AddRecipes()
    {
        CreateRecipe(1)
            .AddIngredient(ModContent.ItemType<NibiricCrystal>(), 10)
            .AddIngredient(ModContent.ItemType<Theiamaterial>(), 4)
            .AddIngredient(ItemID.MeteoriteBar, 5)
            .AddIngredient(ItemID.FallenStar, 1)
            .AddTile(TileID.Hellforge)
            .Register();
    }
}