using Microsoft.Xna.Framework;
using NaturiumMod.Content.Helpers;
using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace NaturiumMod.Content.Items.Tools.PlatformCreators;

public class PlatformCreator2 : ModItem
{
    private bool _InReplaceMode = false;
    private const int PlatformPlacementCount = 50;
    public override string Texture => "NaturiumMod/Assets/Items/Tools/PlatformCreators/PlatformCreator2";

    public override void SetDefaults()
    {
        Item.Size = new(40, 40);
        Item.useTime = 12;
        Item.useAnimation = 12;
        Item.useStyle = ItemUseStyleID.Shoot;
        Item.value = Item.buyPrice(0, 0, 110, 0);
        Item.rare = ItemRarityID.Green;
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
    // Enable alternate use (right-click).
    public override bool AltFunctionUse(Player player) => true;

    // Handle right-click toggling of modes.
    public override bool CanUseItem(Player player)
    {
        if (player.altFunctionUse != 2)
        {
            return true;
        }

        // Right-click toggles modes without performing placement.
        _InReplaceMode = !_InReplaceMode;
        PlatformCreatorHelpers.CanUseItemMessage(_InReplaceMode);

        return false;
    }

    public override bool? UseItem(Player player)
    {
        PlatformCreatorHelpers.UseItem(player, PlatformPlacementCount, _InReplaceMode);
        return true;
    }

    public override void ModifyTooltips(List<TooltipLine> tooltips)
    {
        PlatformCreatorHelpers.AddTooltip(
            "PlatformCreatorMode", $"Mode: {(_InReplaceMode ? "Replace (overwrites blocks)" : "Safe (avoids overwriting)")}",
            _InReplaceMode ? new(255, 150, 50) : new(50, 200, 150),
            Mod, tooltips
        );
    }

    public override void AddRecipes()
    {
        CreateRecipe()
            .AddIngredient(ItemID.WoodPlatform, PlatformPlacementCount)
            .AddIngredient(ItemID.CrimtaneBar, 10)
            .AddTile(TileID.Anvils)
            .Register();

        CreateRecipe()
            .AddIngredient(ItemID.WoodPlatform, PlatformPlacementCount)
            .AddIngredient(ItemID.DemoniteBar, 10)
            .AddTile(TileID.Anvils)
            .Register();
    }
}