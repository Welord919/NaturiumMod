using NaturiumMod.Content.Helpers;
using NaturiumMod.Content.Items.Materials;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace NaturiumMod.Content.Items.Consumables;

public class UltiBuildPotion : ModItem
{
    public override string Texture => "NaturiumMod/Assets/Items/Consumables/UltiBuildPotion";

    public override void SetDefaults()
    {
        Item.Size = new(20, 26);
        Item.useStyle = ItemUseStyleID.DrinkLiquid;
        Item.useAnimation = 15;
        Item.useTime = 15;
        Item.useTurn = true;
        Item.UseSound = SoundID.Item3;
        Item.maxStack = Item.CommonMaxStack;
        Item.consumable = true;
        Item.rare = ItemRarityID.Green;
        Item.value = Item.buyPrice(0, 1, 0, 0);
        Item.buffType = ModContent.BuffType<StatusEffects.UltimateBuildPotionEffect>(); // Specify an existing buff to be applied when used.
        Item.buffTime = 14400; // The amount of time the buff declared in Item.buffType will last in ticks. 14400 / 60 = 240, so this buff will last 4 minutes.
    }

    public override void AddRecipes()
    {
        CreateRecipe()
            .AddIngredient(ModContent.ItemType<NaturiumOre>(), 4)
            .AddIngredient(ModContent.ItemType<CameliaPetal>(), 2)
            .AddIngredient(ItemID.BottledWater, 1)
            .AddIngredient(ItemID.Blinkroot, 1)
            .AddTile(TileID.AlchemyTable)
            .Register();
    }
}
