using NaturiumMod.Content.Helpers;
using NaturiumMod.Content.Items.Materials;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace NaturiumMod.Content.Items.Tools;

public class NaturiumPickaxe : ModItem
{
    public override string Texture => "NaturiumMod/Assets/Items/Tools/NaturiumPickaxe";

    public override void SetDefaults()
    {
        Item.damage = 20;
        Item.DamageType = DamageClass.Melee;
        Item.Size = new(40, 40);
        Item.useTime = 12;
        Item.useAnimation = 12;
        Item.useStyle = ItemUseStyleID.Swing;
        Item.knockBack = 10;
        Item.value = Item.buyPrice(0, 3, 0, 0);
        Item.rare = ItemRarityID.Green;
        Item.UseSound = SoundID.Item1;
        Item.autoReuse = true;
        Item.tileBoost = 2;
        Item.pick = 75;
        Item.attackSpeedOnlyAffectsWeaponAnimation = true;
    }


    public override void AddRecipes()
    {
        CreateRecipe()
            .AddIngredient(ModContent.ItemType<NaturiumBar>(), 15)
            .AddIngredient(ItemID.NightmarePickaxe, 1)
            .AddTile(TileID.Anvils)
            .Register();

        CreateRecipe()
            .AddIngredient(ModContent.ItemType<NaturiumBar>(), 15)
            .AddIngredient(ItemID.DeathbringerPickaxe, 1)
            .AddTile(TileID.Anvils)
            .Register();
    }
}
