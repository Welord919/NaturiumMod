using NaturiumMod.Content.Helpers;
using NaturiumMod.Content.Items.Materials;
using NaturiumMod.Content.Projectiles.Summoner;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace NaturiumMod.Content.Items.Weapons.Summoner;

public class ExteriosWhip : ModItem
{
    public override string Texture => "NaturiumMod/Assets/Items/Weapons/ExteriosWhip";

    public override void SetDefaults()
    {
        Item.DefaultToWhip(ModContent.ProjectileType<ExteriosWhipProj>(), 75, 5f, 5);
        Item.shootSpeed = 4;
        Item.rare = ItemRarityID.LightRed;
        Item.channel = true;
        Item.value = Item.buyPrice(gold: 5);
    }

    public override void AddRecipes()
    {
        CreateRecipe()
            .AddIngredient(ModContent.ItemType<ExteriosFang>(), 8)
            .AddIngredient(ModContent.ItemType<Apoqliphite>(), 15)
            .AddTile(TileID.MythrilAnvil)
            .Register();
    }

    public override bool MeleePrefix() => true;
}
