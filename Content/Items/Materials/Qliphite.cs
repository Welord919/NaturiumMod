using NaturiumMod.Content.Helpers;
using Terraria;
using Terraria.GameContent.Creative;
using Terraria.ID;
using Terraria.ModLoader;

namespace NaturiumMod.Content.Items.Materials;

public class Qliphite : ModItem
{
    public override string Texture => "NaturiumMod/Assets/Items/Materials/Qliphite";

    public override void SetStaticDefaults()
    {
        CreativeItemSacrificesCatalog.Instance.SacrificeCountNeededByItemId[Type] = 15;
    }

    public override void SetDefaults()
    {
        Item.Size = new(20, 20);
        Item.maxStack = 99;
        Item.consumable = true;
        Item.value = Item.buyPrice(silver: 25);
        Item.rare = ItemRarityID.Orange;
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
            .AddIngredient(ModContent.ItemType<Helshadium>(), 3)
            .AddIngredient(ItemID.CobaltBar, 5)
            .AddIngredient(ItemID.MythrilBar, 3)
            .AddIngredient(ItemID.AdamantiteBar, 2)
            .AddTile(TileID.MythrilAnvil)
            .Register();

        CreateRecipe(3)
            .AddIngredient(ModContent.ItemType<Helshadium>(), 3)
            .AddIngredient(ItemID.PalladiumBar, 5)
            .AddIngredient(ItemID.OrichalcumBar, 3)
            .AddIngredient(ItemID.TitaniumBar, 2)
            .AddTile(TileID.MythrilAnvil)
            .Register();
    }
}