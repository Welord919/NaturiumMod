using NaturiumMod.Content.Helpers;
using NaturiumMod.Content.Items.Materials;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;


namespace NaturiumMod.Content.Items.Accessories.CharmPieces;

public class CharmPieceMystic : ModItem
{
    public override string Texture => "NaturiumMod/Assets/Items/Accessories/CharmPieceMystic";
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
        player.AddBuff(BuffID.MagicPower, 2);
        player.AddBuff(BuffID.ManaRegeneration, 2);
        player.AddBuff(BuffID.NightOwl, 2);
        player.AddBuff(BuffID.Summoning, 2);

    }
    public override void UpdateAccessory(Player player, bool hideVisual)
    {
        player.AddBuff(BuffID.MagicPower, 2);
        player.AddBuff(BuffID.ManaRegeneration, 2);
        player.AddBuff(BuffID.NightOwl, 2);
        player.AddBuff(BuffID.Summoning, 2);
    }

    public override void AddRecipes()
    {
        CreateRecipe()
            .AddIngredient(ModContent.ItemType<CharmBase>(), 1)
            .AddIngredient(ItemID.MagicPowerPotion, 5)
            .AddIngredient(ItemID.ManaRegenerationPotion, 5)
            .AddIngredient(ItemID.NightOwlPotion, 3)
            .AddIngredient(ItemID.SummoningPotion, 3)
            .AddIngredient(ItemID.FallenStar, 10)
            .AddIngredient(ItemID.Amethyst, 5)
            .AddTile(TileID.TinkerersWorkbench)
            .Register();
    }


}
