using System.Collections.Generic;
using NaturiumMod.Content.Cards.Fusion;
using NaturiumMod.Content.Cards.Systems;
using NaturiumMod.Content.Items.Materials;
using NaturiumMod.Content.Projectiles.Magic;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace NaturiumMod.Content.Cards.Crafted;

public class TheiaThePrimalBeing : BaseCardCrafted
{
    public override string Texture => "NaturiumMod/Assets/Items/Cards/Crafted/TheiaThePrimalBeing";

    public override string CardSubtype => "Rock";

    public override string CardAttribute => "Light";

    public override void ModifyTooltips(List<TooltipLine> tooltips)
    {
        tooltips.Add(new TooltipLine(Mod, "Description", "Creates an expanding spiral that deals 500 damage to nearby NPCs with less than 250 health over 3 seconds."));
    }

    public override void SetDefaults()
    {
        base.SetDefaults();
        Item.UseSound = new SoundStyle("NaturiumMod/Assets/Sounds/Darkness2")
        {
            Volume = 0.8f,
            PitchVariance = 0.08f
        };
    }

    public override bool? UseItem(Player player)
    {
        if (Main.myPlayer == player.whoAmI)
        {
            Projectile.NewProjectile(
                player.GetSource_ItemUse(Item),
                player.Center,
                Microsoft.Xna.Framework.Vector2.Zero,
                ModContent.ProjectileType<TheiaSpiral>(),
                500,
                0f,
                player.whoAmI
            );
        }

        return true;
    }

    public override void AddRecipes()
    {
        CreateRecipe()
            .AddIngredient(ModContent.ItemType<Theiamaterial>(), 25)
            .AddIngredient(ModContent.ItemType<NibiricCrystal>(), 100)
            .AddIngredient(ModContent.ItemType<DarkEssence>(), 1)
            .AddIngredient(ModContent.ItemType<NibiruThePrimalBeing>(), 1)
            .AddTile(ModContent.TileType<FusionAltarTile>())
            .Register();
    }
}
