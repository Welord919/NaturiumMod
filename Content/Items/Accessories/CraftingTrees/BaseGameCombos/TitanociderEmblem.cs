using global::NaturiumMod.Content.Items.Materials;
using Microsoft.Xna.Framework;
using NaturiumMod.Content.Cards.Fusion;
using NaturiumMod.Content.Cards.Gear;
using NaturiumMod.Content.Cards.Systems;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace NaturiumMod.Content.Items.Accessories.CraftingTrees.BaseGameCombos
{
    public class TitanociderEmblem : ModItem
    {
        public override string Texture =>
            "NaturiumMod/Assets/Items/Accessories/TitanociderEmblem";

        public override void SetDefaults()
        {
            Item.width = 34;
            Item.height = 34;
            Item.accessory = true;
            Item.rare = ItemRarityID.Red;
            Item.value = Item.buyPrice(0, 15, 0, 0);

            // Allows right-click toggling while held.
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.useTime = 10;
            Item.useAnimation = 10;
            Item.noUseGraphic = false;
        }

        public override bool AltFunctionUse(Player player) => true;

        public override bool CanUseItem(Player player)
        {
            // Do not change the toggle here. CanUseItem can be called
            // to validate an item use, so the toggle belongs in UseItem.
            return true;
        }

        public override bool? UseItem(Player player)
        {
            // Left-click does not change the scope mode.
            if (player.altFunctionUse != 2)
                return null;

            // Only change the local player's setting.
            if (player.whoAmI != Main.myPlayer)
                return true;

            TitanociderPlayer modPlayer =
                player.GetModPlayer<TitanociderPlayer>();

            modPlayer.allWeaponScopeEnabled =
                !modPlayer.allWeaponScopeEnabled;

            if (modPlayer.allWeaponScopeEnabled)
            {
                Main.NewText(
                    "Titanocider: All-Weapon Scope ON",
                    Color.LightSkyBlue
                );
            }
            else
            {
                Main.NewText(
                    "Titanocider: Recon Scope Only",
                    Color.LightGreen
                );
            }

            SoundEngine.PlaySound(
                SoundID.MenuTick,
                player.Center
            );

            return true;
        }

        public override void UpdateAccessory(
            Player player,
            bool hideVisual)
        {
            TitanociderPlayer modPlayer =
                player.GetModPlayer<TitanociderPlayer>();

            modPlayer.hasTitanocider = true;

            // -------------------------------------------------
            // RECON SCOPE: permanent ranged weapon bonuses.
            // These remain active regardless of toggle state.
            // -------------------------------------------------

            player.GetDamage(DamageClass.Ranged) += 0.25f;
            player.GetCritChance(DamageClass.Ranged) += 15f;
            player.aggro -= 400;

            // Molten Quiver effects.
            player.arrowDamage += 0.10f;
            player.hasMoltenQuiver = true;

            // Ammo Box effect.
            player.ammoBox = true;

            // Ammo Reservation Potion effect.
            player.ammoPotion = true;

            // Nighttime ranged critical strike bonus.
            if (!Main.dayTime)
            {
                player.GetCritChance(DamageClass.Ranged) += 5f;
            }

            // Mobility bonus.
            player.moveSpeed += 0.08f;

            // -------------------------------------------------
            // SCOPE MODES
            //
            // Default:
            // Recon scope works when holding a ranged weapon.
            //
            // Toggle ON:
            // Scope is also available for other weapon classes.
            //
            // Toggle OFF:
            // Return to ranged-only scope behavior.
            // -------------------------------------------------

            Item heldItem = player.HeldItem;

            bool holdingRangedWeapon =
                !heldItem.IsAir &&
                heldItem.damage > 0 &&
                heldItem.DamageType.CountsAsClass(
                    DamageClass.Ranged
                );

            if (holdingRangedWeapon ||
                modPlayer.allWeaponScopeEnabled)
            {
                player.scope = true;
            }
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.ReconScope)
                .AddIngredient(ItemID.MoltenQuiver)
                .AddIngredient(ItemID.AmmoBox)
                .AddIngredient(
                    ModContent.ItemType<Helshadium>(),
                    10
                )
                .AddIngredient(
                    ModContent.ItemType<WindEssence>(),
                    50
                )
                .AddTile(TileID.TinkerersWorkbench)
                .Register();
        }
    }

    public class TitanociderPlayer : ModPlayer
    {
        // Reset every tick and enabled by UpdateAccessory when equipped.
        public bool hasTitanocider;

        // Persistent mode toggle; intentionally not reset every tick.
        public bool allWeaponScopeEnabled;

        public override void ResetEffects()
        {
            hasTitanocider = false;

            // Do not reset allWeaponScopeEnabled.
            // Its value persists when unequipping and re-equipping.
        }

        public override void PostUpdate()
        {
            // Reinforce all-weapon scope mode while the emblem is equipped.
            if (hasTitanocider && allWeaponScopeEnabled)
            {
                Player.scope = true;
            }
        }
    }
}