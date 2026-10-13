using NaturiumMod.Content.Helpers;
using NaturiumMod.Content.Items.Materials;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;


namespace NaturiumMod.Content.Items.Accessories.CharmPieces;

public class CharmPieceWarrior : ModItem
{
    public override string Texture => "NaturiumMod/Assets/Items/Accessories/CharmPieceWarrior";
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
        player.AddBuff(BuffID.Rage, 2);
        player.AddBuff(BuffID.Wrath, 2);
        player.AddBuff(BuffID.Swiftness, 2);
        player.AddBuff(BuffID.Hunter, 2);
        player.AddBuff(BuffID.Inferno, 2);
    }
    public override void UpdateAccessory(Player player, bool hideVisual)
    {
        player.AddBuff(BuffID.Rage, 2);
        player.AddBuff(BuffID.Wrath, 2);
        player.AddBuff(BuffID.Swiftness, 2);
        player.AddBuff(BuffID.Hunter, 2);
        player.AddBuff(BuffID.Inferno, 2);
    }

    public override void AddRecipes()
    {
        CreateRecipe()
            .AddIngredient(ModContent.ItemType<CharmBase>(), 1)
            .AddIngredient(ItemID.RagePotion, 5)
            .AddIngredient(ItemID.WrathPotion, 5)
            .AddIngredient(ItemID.SwiftnessPotion, 3)
            .AddIngredient(ItemID.HunterPotion, 3)
            .AddIngredient(ItemID.InfernoPotion, 3)
            .AddIngredient(ItemID.Bone, 10)
            .AddIngredient(ItemID.Stinger, 5)
            .AddTile(TileID.TinkerersWorkbench)
            .Register();
    }

}
