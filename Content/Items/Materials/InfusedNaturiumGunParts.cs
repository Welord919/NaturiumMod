using NaturiumMod.Content.Helpers;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace NaturiumMod.Content.Items.Materials;

public class InfusedNaturiumGunParts : ModItem
{
    public override string Texture => "NaturiumMod/Assets/Items/Materials/InfusedNaturiumGunParts";

    public override void SetStaticDefaults()
    {
        // Optional: animated texture (remove if not needed)
        // Main.RegisterItemAnimation(Type, new DrawAnimationVertical(5, 4));

        Item.ResearchUnlockCount = 25;
    }

    public override void SetDefaults()
    {
        Item.width = 26;
        Item.height = 26;
        Item.rare = ItemRarityID.LightRed;
        Item.maxStack = Item.CommonMaxStack;
        Item.value = Item.buyPrice(0, 3, 0, 0);
        Item.rare = ItemRarityID.LightRed; // Hardmode-tier rarity

        Item.material = true; // Helps with recipe grouping
    }

    public override void AddRecipes()
    {
        CreateRecipe(1)
            .AddIngredient(ModContent.ItemType<InfusedNaturiumBar>(), 3)
            .AddIngredient(ModContent.ItemType<NaturesEssence>(), 2)
            .AddTile(TileID.MythrilAnvil)
            .Register();
    }

}

