using NaturiumMod.Content.Helpers;
using NaturiumMod.Content.Tiles.Ores;
using Terraria;
using Terraria.GameContent.Creative;
using Terraria.ID;
using Terraria.ModLoader;

namespace NaturiumMod.Content.Items.Materials;

public class NaturiumBar : ModItem
{
    public override string Texture => "NaturiumMod/Assets/Items/Materials/NaturiumBar";

    public override void SetStaticDefaults()
    {
        CreativeItemSacrificesCatalog.Instance.SacrificeCountNeededByItemId[Type] = 25;
    }

    public override void SetDefaults()
    {
        Item.Size = new(20, 20);
        Item.maxStack = 99;
        Item.consumable = true;
        Item.value = Item.buyPrice(0, 0, 1, 75);
        Item.rare = ItemRarityID.Green;

        Item.useStyle = ItemUseStyleID.Swing;
        Item.useTurn = true;
        Item.useAnimation = 15;
        Item.useTime = 10;
        Item.autoReuse = true;

        Item.createTile = ModContent.TileType<NaturiumBarTile>();
        Item.placeStyle = 1;
    }

    public override void AddRecipes()
    {
        CreateRecipe(1)
            .AddIngredient(ModContent.ItemType<NaturiumOre>(), 5)
            .AddIngredient(ModContent.ItemType<BarkionsBark>(), 10)
            .AddIngredient(ItemID.CrimtaneBar, 1)
            .AddTile(TileID.LivingLoom)
            .Register();

        CreateRecipe(1)
            .AddIngredient(ModContent.ItemType<NaturiumOre>(), 5)
            .AddIngredient(ModContent.ItemType<BarkionsBark>(), 10)
            .AddIngredient(ItemID.DemoniteBar, 1)
            .AddTile(TileID.LivingLoom)
            .Register();
    }
}
