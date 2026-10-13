using NaturiumMod.Content.Helpers;
using NaturiumMod.Content.Items.Materials;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;


namespace NaturiumMod.Content.Items.Accessories.CharmPieces;

public class CharmPieceAngler : ModItem
{
    public override string Texture => "NaturiumMod/Assets/Items/Accessories/CharmPieceAngler";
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
        player.AddBuff(BuffID.Fishing, 2);
        player.AddBuff(BuffID.Crate, 2);
        player.AddBuff(BuffID.Sonar, 2);
        player.AddBuff(BuffID.Gills, 2);
        player.AddBuff(BuffID.WaterWalking, 2);
    }
    public override void UpdateAccessory(Player player, bool hideVisual)
    {
        player.AddBuff(BuffID.Fishing, 2);
        player.AddBuff(BuffID.Crate, 2);
        player.AddBuff(BuffID.Sonar, 2);
        player.AddBuff(BuffID.Gills, 2);
        player.AddBuff(BuffID.WaterWalking, 2);
    }
    public override void AddRecipes()
    {
        CreateRecipe()
            .AddIngredient(ModContent.ItemType<CharmBase>(), 1)
            .AddIngredient(ItemID.CratePotion, 5)
            .AddIngredient(ItemID.SonarPotion, 5)
            .AddIngredient(ItemID.GillsPotion, 3)
            .AddIngredient(ItemID.WaterWalkingPotion, 3)
            .AddIngredient(ItemID.Coral, 7)
            .AddTile(TileID.TinkerersWorkbench)
            .Register();
    }

}
