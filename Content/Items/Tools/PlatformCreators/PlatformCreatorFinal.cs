using Microsoft.Xna.Framework;
using NaturiumMod.Content.Helpers;
using NaturiumMod.Content.Items.Materials;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace NaturiumMod.Content.Items.Tools.PlatformCreators;

public class PlatformCreatorFinal : ModItem
{
    internal static bool ReplaceModeStatic = false;
    internal static int SelectedCountStatic = 25;
    public override string Texture => "NaturiumMod/Assets/Items/Tools/PlatformCreators/PlatformCreatorFinal";

    public override void SetDefaults()
    {
        Item.Size = new(40, 40);
        Item.useTime = 14;
        Item.useAnimation = 14;
        Item.useStyle = ItemUseStyleID.Shoot;
        Item.value = Item.buyPrice(0, 0, 180, 0);
        Item.rare = ItemRarityID.LightRed;
        Item.UseSound = SoundID.Item1;

        Item.noMelee = true;
        Item.createTile = -1;
        Item.autoReuse = true;
        Item.useTurn = true;
        Item.tileBoost = 2;
        Item.attackSpeedOnlyAffectsWeaponAnimation = true;
    }
    public override Vector2? HoldoutOffset()
            => new Vector2(-5, 0);
    public override bool AltFunctionUse(Player player) => true;

    // Block item use at the earliest stage if the wheel is open or if the system requests left-click blocking.
    public override bool CanUseItem(Player player)
    {
        PlatformWheelSystem sys = PlatformWheelSystem.Instance;
        return (sys is null || !sys.IsOpen && !sys.BlockLeftClick || player.altFunctionUse == 2) && base.CanUseItem(player);
    }

    // Prevent left clicks while the wheel requests blocking; right click toggles wheel.
    public override bool? UseItem(Player player)
    {
        if (player == null)
        {
            return base.UseItem(player);
        }

        if (PlatformWheelSystem.Instance?.BlockLeftClick == true || PlatformWheelSystem.Instance?.IsOpen == true && player.altFunctionUse != 2)
        {
            return false;
        }

        if (player.altFunctionUse == 2 && Main.myPlayer == player.whoAmI)
        {
            PlatformWheelSystem.Instance?.ToggleOpen();
            SoundEngine.PlaySound(SoundID.MenuOpen);
        }
        else if (Main.myPlayer == player.whoAmI)
        {
            PlatformWheelSystem.Instance?.PlacePlatforms(SelectedCountStatic, ReplaceModeStatic);
        }

        return true;
    }

    public override void ModifyTooltips(List<TooltipLine> tooltips)
    {
        PlatformCreatorHelpers.AddTooltip(
            "PlatformCreatorMode", $"Mode: {(ReplaceModeStatic ? "Replace (overwrites blocks)" : "Safe (avoids overwriting)")}",
            ReplaceModeStatic ? new(255, 150, 50) : new(50, 200, 150),
            Mod, tooltips
        );

        PlatformCreatorHelpers.AddTooltip(
            "PlatformCreatorCount", $"Selected: {SelectedCountStatic}",
            new(200, 200, 200),
            Mod, tooltips
        );

        PlatformCreatorHelpers.AddTooltip(
            "PlatformCreatorHint", "Right-click to open wheel. Left-click to place.",
            new(180, 180, 180),
            Mod, tooltips
        );
    }
    
    public override void AddRecipes()
    {
        CreateRecipe()
            .AddIngredient(ModContent.ItemType<PlatformCreator>(), 1)
            .AddIngredient(ModContent.ItemType<PlatformCreator2>(), 1)
            .AddIngredient(ModContent.ItemType<PlatformCreator3>(), 1)
            .AddIngredient(ModContent.ItemType<PlatformCreator4>(), 1)
            .AddIngredient(ModContent.ItemType<Helshadium>(), 10)
            .AddIngredient(ItemID.SoulofLight, 5)
            .AddIngredient(ItemID.SoulofNight, 5)
            .AddTile(TileID.Anvils)
            .Register();
    }
}