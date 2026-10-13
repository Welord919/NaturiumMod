using NaturiumMod.Content.Helpers;
using NaturiumMod.Content.Items.Materials;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;


namespace NaturiumMod.Content.Items.Accessories.CharmPieces;

public class CharmPieceGuardian : ModItem
{
    public override string Texture => "NaturiumMod/Assets/Items/Accessories/CharmPieceGuardian";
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
        player.AddBuff(BuffID.Ironskin, 2);
        player.AddBuff(BuffID.Endurance, 2);
        player.AddBuff(BuffID.Regeneration, 2);
        player.AddBuff(BuffID.Heartreach, 2);
        player.AddBuff(BuffID.ObsidianSkin, 2);
    }
    public override void UpdateAccessory(Player player, bool hideVisual)
    {
        player.AddBuff(BuffID.Ironskin, 2);
        player.AddBuff(BuffID.Endurance, 2);
        player.AddBuff(BuffID.Regeneration, 2);
        player.AddBuff(BuffID.Heartreach, 2);
        player.AddBuff(BuffID.ObsidianSkin, 2);
    }

    public override void AddRecipes()
    {
        CreateRecipe()
            .AddIngredient(ModContent.ItemType<CharmBase>(), 1)
            .AddIngredient(ItemID.EndurancePotion, 5)
            .AddIngredient(ItemID.RegenerationPotion, 5)
            .AddIngredient(ItemID.HeartreachPotion, 3)
            .AddIngredient(ItemID.ObsidianSkinPotion, 3)
            .AddIngredient(ItemID.Obsidian, 15)
            .AddTile(TileID.TinkerersWorkbench)
            .Register();
    }

}
