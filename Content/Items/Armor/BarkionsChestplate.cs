using NaturiumMod.Content.Helpers;
using NaturiumMod.Content.Items.Materials;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace NaturiumMod.Content.Items.Armor;

[AutoloadEquip(EquipType.Body)]
public class BarkionsChestplate : ModItem
{
    public override string Texture => "NaturiumMod/Assets/Items/Armor/BarkionsChestplate";

    public override void SetDefaults()
    {
        Item.Size = new(20, 20);
        Item.value = 2500;
        Item.rare = ItemRarityID.Blue;
        Item.defense = 6;
    }

    public override void UpdateAccessory(Player player, bool hideVisual)
    {
        player.GetKnockback(DamageClass.Melee) += 0.1f;
        player.GetKnockback(DamageClass.Summon) += 0.1f;
    }

    public override void AddRecipes()
    {
        CreateRecipe()
            .AddIngredient(ModContent.ItemType<BarkionsBark>(), 125)
            .AddTile(TileID.Anvils)
            .Register();
    }
}
