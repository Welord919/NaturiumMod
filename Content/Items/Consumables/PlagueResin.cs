using NaturiumMod.Content.StatusEffects;
using NaturiumMod.Content.Helpers;
using NaturiumMod.Content.Items.Materials;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace NaturiumMod.Content.Items.Consumables;

public class PlagueResin : ModItem
{
    public override string Texture => "NaturiumMod/Assets/Items/Consumables/PlagueResin";
    public override void SetDefaults()
    {
        Item.width = 20;
        Item.height = 20;
        Item.maxStack = 999;
        Item.useStyle = ItemUseStyleID.EatFood;
        Item.useTime = 20;
        Item.useAnimation = 20;
        Item.UseSound = SoundID.Item3;
        Item.consumable = true;
        Item.rare = ItemRarityID.Green;
        Item.value = Item.sellPrice(silver: 5);

        Item.buffType = ModContent.BuffType<PlagueInfusionEffect>();
        Item.buffTime = 60 * 60 * 5;
    }
    public override void AddRecipes()
    {
        CreateRecipe()
            .AddIngredient(ModContent.ItemType<PlagueChunk>(), 5)
            .AddIngredient(ItemID.BottledWater, 1)
            .AddTile(TileID.ImbuingStation)
            .Register();
    }
}




