using NaturiumMod.Content.Items.Materials;
using NaturiumMod.Content.Projectiles;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace NaturiumMod.Content.Items.Weapons.Summoner;

public class IceBarrierWhip : ModItem
{
    public override string Texture =>
        "NaturiumMod/Assets/Items/IceBarrier/IceBarrierWhip";
    
    public override void SetDefaults()
    {
        Item.width = 40;
        Item.height = 40;

        // Whip setup
        Item.useStyle = ItemUseStyleID.Shoot;
        Item.useAnimation = 35;
        Item.useTime = 35;
        Item.noMelee = true;
        Item.noUseGraphic = true;
        Item.channel = false;

        // Hybrid damage
        Item.DamageType = DamageClass.MagicSummonHybrid;
        Item.damage = 20;
        Item.knockBack = 2f;

        // Magic scaling baked in
        Item.GetGlobalItem<IceBarrierWhipGlobal>().MagicScaling = 0.20f;

        Item.shoot = ModContent.ProjectileType<IceBarrierWhipProjectile>();
        Item.shootSpeed = 1f;

        Item.rare = ItemRarityID.Blue;
        Item.value = Item.buyPrice(gold: 1);
    }

    public override void AddRecipes()
    {
        CreateRecipe()
        .AddIngredient(ModContent.ItemType<IceBarrierCore>(), 15)
        .AddIngredient(ItemID.FrostburnArrow, 25)
        .AddIngredient(ItemID.Sapphire, 8)
        .AddTile(TileID.Anvils)
        .Register();
    }

}