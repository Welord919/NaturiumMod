using NaturiumMod.Content.Helpers;
using Terraria;
using Terraria.GameContent.Creative;
using Terraria.ID;
using Terraria.ModLoader;

namespace NaturiumMod.Content.Items.Materials;

public class Apoqliphophase : ModItem
{
    public override string Texture => "NaturiumMod/Assets/Items/Materials/Apoqliphophase";

    public override void SetStaticDefaults()
    {
        CreativeItemSacrificesCatalog.Instance.SacrificeCountNeededByItemId[Type] = 5;
    }

    public override void SetDefaults()
    {
        Item.Size = new(20, 20);
        Item.maxStack = 99;
        Item.consumable = true;
        Item.value = Item.buyPrice(silver: 35);
        Item.rare = ItemRarityID.Lime;
        Item.useStyle = ItemUseStyleID.Swing;
        Item.useTurn = true;
        Item.useAnimation = 15;
        Item.useTime = 10;
        Item.autoReuse = true;

        //Item.createTile = ModContent.TileType<StarsteelTile>();
        //Item.placeStyle = 1;
    }

    public override void AddRecipes()
    {
        CreateRecipe(3)
            .AddIngredient(ModContent.ItemType<Apoqliphite>(), 3)
            .AddIngredient(ItemID.SpectreBar, 3)
            .AddIngredient(ItemID.ShroomiteBar, 3)
            .AddTile(TileID.MythrilAnvil)
            .Register();
    }
}