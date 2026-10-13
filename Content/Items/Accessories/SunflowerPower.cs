using NaturiumMod.Content.Helpers;
using NaturiumMod.Content.Items.Materials;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;


namespace NaturiumMod.Content.Items.Accessories;

public class SunflowerPower : ModItem
{
    public override string Texture => "NaturiumMod/Assets/Items/Accessories/SunflowerPower";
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
        // Sunflower buff (movement speed + reduced spawns)
        player.AddBuff(BuffID.Sunflower, 2);

        // Extra custom movement speed
        player.moveSpeed += 0.10f;
        player.runAcceleration *= 1.03f;
    }
    public override void AddRecipes()
    {
        CreateRecipe()
            .AddIngredient(ModContent.ItemType<CharmBase>(), 1)
            .AddIngredient(ItemID.Sunflower, 5)
            .AddIngredient(ItemID.SunflowerMinecart, 1)
            .AddIngredient(ItemID.SunflowerStatue, 1)
            .AddTile(TileID.TinkerersWorkbench)
            .Register();
    }
}

