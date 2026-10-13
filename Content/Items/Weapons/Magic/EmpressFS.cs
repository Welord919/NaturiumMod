using NaturiumMod.Content.Helpers;
using Terraria;
using Terraria.GameContent.Creative;
using Terraria.ID;
using Terraria.ModLoader;

namespace NaturiumMod.Content.Items.Weapons.Magic;

public class EmpressFS : ModItem
{
    public override string Texture => "NaturiumMod/Assets/Items/Weapons/EmpressFS";

    public override void SetStaticDefaults()
    {
        CreativeItemSacrificesCatalog.Instance.SacrificeCountNeededByItemId[Type] = 1;
        Item.staff[Item.type] = true;
    }

    public override void SetDefaults()
    {
        Item.Size = new(20, 30);
        Item.damage = 165;
        Item.DamageType = DamageClass.Magic;
        Item.mana = 8;
        Item.useTime = 5;
        Item.useAnimation = 5;
        Item.shootSpeed = 18f;
        Item.knockBack = 6f;
        Item.crit = 10;
        Item.UseSound = SoundID.Item9;
        Item.value = Item.buyPrice(platinum: 5);
        Item.rare = ItemRarityID.Purple;
        Item.autoReuse = true;
        Item.noMelee = true;
        Item.useStyle = ItemUseStyleID.Shoot;
        Item.shoot = ProjectileID.FairyQueenMagicItemShot;
    }

    public override void AddRecipes()
    {
        CreateRecipe()
            .AddIngredient(ItemID.FairyQueenMagicItem, 1)
            .AddIngredient(ItemID.PiercingStarlight, 1)
            .AddIngredient(ItemID.RainbowRod, 1)
            .AddTile(TileID.MythrilAnvil)
            .Register();
    }
}
