using NaturiumMod.Content.Helpers;
using NaturiumMod.Content.Items.Materials;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace NaturiumMod.Content.Items.Weapons.Ranged;

public class ExteriosCannon : ModItem
{
    public override string Texture =>
        "NaturiumMod/Assets/Items/Weapons/ExteriosCannon";

    public override void SetDefaults()
    {
        Item.Size = new(62, 32);
        Item.scale = 1.0f;
        Item.rare = ItemRarityID.LightRed;
        Item.value = Item.buyPrice(0, 8, 0, 0);

        Item.useTime = 12;
        Item.useAnimation = 12;
        Item.useStyle = ItemUseStyleID.Shoot;
        Item.autoReuse = true;
        Item.UseSound = SoundID.Item36;

        Item.DamageType = DamageClass.Ranged;
        Item.damage = 40;
        Item.knockBack = 6.5f;
        Item.noMelee = true;

        Item.shoot = Mod.Find<ModProjectile>("ExteriosFangProj").Type;
        Item.shootSpeed = 55f;
        Item.useAmmo = Mod.Find<ModItem>("ExteriosFang").Type;
    }

    public override bool CanConsumeAmmo(Item ammo, Player player)
    {
        float ammoSaveChance = player.GetModPlayer<ExteriosPlayer>().HasExteriosMedallion ? 0.25f : 0.10f;
        return Main.rand.NextFloat() >= ammoSaveChance;
    }

    public override void AddRecipes()
    {
        CreateRecipe()
        .AddIngredient(ModContent.ItemType<SharkFinBlades>(), 9)
        .AddIngredient(ModContent.ItemType<InfusedNaturiumBar>(), 21)
        .AddIngredient(ItemID.WaterGun, 1)
        .AddTile(TileID.MythrilAnvil)
        .Register();
    }
}
