using NaturiumMod.Content.Helpers;
using NaturiumMod.Content.Items.Materials;
using NaturiumMod.Content.Projectiles.Summoner;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
namespace NaturiumMod.Content.Items.Weapons.Summoner;
public class RoseWhip : ModItem
{
    public override string Texture => "NaturiumMod/Assets/Items/Weapons/RoseWhip";
    public override void SetDefaults()
    {
        Item.DefaultToWhip(ModContent.ProjectileType<RoseWhipProj>(), 30, 3.5f, 5);
        Item.shootSpeed = 4;
        Item.rare = ItemRarityID.Green;
        Item.channel = true;
        Item.value = Item.buyPrice(gold: 2);
    }
    public override void HoldItem(Player player)
    {
        player.thorns += 0.15f;
    }
    public override void AddRecipes()
    {
        CreateRecipe()
            .AddIngredient(ModContent.ItemType<NaturiumBar>(), 20)
            .AddIngredient(ModContent.ItemType<RoseIcon>(), 3)
            .AddIngredient(ItemID.IvyWhip, 1)
            .AddTile(TileID.Anvils)
            .Register();
    }
    public override bool MeleePrefix() => true;
}
