using NaturiumMod.Content.Helpers;
using NaturiumMod.Content.Items.Materials;
using NaturiumMod.Content.Projectiles.Summoner;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace NaturiumMod.Content.Items.Weapons.Summoner;

public class StarryNight : ModItem
{
    public override string Texture => "NaturiumMod/Assets/Items/Weapons/StarryNight";

    public override void SetDefaults()
    {
        Item.DefaultToWhip(ModContent.ProjectileType<StarryNightProj>(), 30, 3.5f, 5);
        Item.shootSpeed = 4;
        Item.rare = ItemRarityID.Green;
        Item.channel = true;

        Item.DamageType = DamageClass.Summon;
        Item.width = 40;
        Item.height = 40;

        Item.value = Item.buyPrice(0, 1, 0, 0);
        Item.rare = ItemRarityID.Orange;

        Item.damage = 32;
    }

    public override void AddRecipes()
    {
        CreateRecipe()
            .AddIngredient(ModContent.ItemType<Starsteel>(), 25)
            .AddTile(TileID.Anvils)
            .Register();
    }

    public override bool MeleePrefix() => true;
}
