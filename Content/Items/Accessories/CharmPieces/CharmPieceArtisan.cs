using NaturiumMod.Content.Helpers;
using NaturiumMod.Content.Items.Materials;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;


namespace NaturiumMod.Content.Items.Accessories.CharmPieces;

public class CharmPieceArtisan : ModItem
{
    public override string Texture => "NaturiumMod/Assets/Items/Accessories/CharmPieceArtisan";
    public override void SetDefaults()
    {
        Item.Size = new(20, 26);
        Item.rare = ItemRarityID.Green;
        Item.value = Item.buyPrice(0, 1, 0, 0);
        Item.maxStack = 1;
        Item.accessory = true;
    }

    public override void UpdateInventory(Player player)
    {
        player.AddBuff(BuffID.Builder, 2);
        player.AddBuff(BuffID.Mining, 2);
        player.AddBuff(BuffID.Dangersense, 2);
        player.AddBuff(BuffID.Shine, 2);
        player.AddBuff(BuffID.Spelunker, 2);

    }
    public override void UpdateAccessory(Player player, bool hideVisual)
    {
        player.AddBuff(BuffID.Builder, 2);
        player.AddBuff(BuffID.Mining, 2);
        player.AddBuff(BuffID.Dangersense, 2);
        player.AddBuff(BuffID.Shine, 2);
        player.AddBuff(BuffID.Spelunker, 2);
    }

    public override void AddRecipes()
    {
        CreateRecipe()
            .AddIngredient(ModContent.ItemType<CharmBase>(), 1)
            .AddIngredient(ItemID.MiningPotion, 5)
            .AddIngredient(ItemID.TrapsightPotion, 3)
            .AddIngredient(ItemID.ShinePotion, 3)
            .AddIngredient(ItemID.SpelunkerPotion, 3)
            .AddIngredient(ItemID.StoneBlock, 25)
            .AddIngredient(ItemID.IronBar, 5)
            .AddTile(TileID.TinkerersWorkbench)
            .Register();
    }

}
