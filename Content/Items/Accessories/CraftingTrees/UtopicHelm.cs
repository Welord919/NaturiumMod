using Microsoft.Xna.Framework;
using NaturiumMod.Content.Helpers;
using NaturiumMod.Content.Items.Accessories.CraftingTrees;
using NaturiumMod.Content.Items.Accessories.CraftingTrees.BaseGameCombos;
using NaturiumMod.Content.Items.Accessories.NaturiumMod.Content.Items.Accessories;
using NaturiumMod.Content.Cards.LOB;
using NaturiumMod.Content.Cards.Systems;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace NaturiumMod.Content.Items.Accessories
{
    public class UtopianHelm : ModItem
    {
        public override string Texture =>
            "NaturiumMod/Assets/Items/Accessories/UtopicHelm";

        public override void SetDefaults()
        {
            Item.width = 34;
            Item.height = 34;
            Item.accessory = true;
            Item.rare = ItemRarityID.Red;
            Item.value = Item.buyPrice(gold: 50);
            Item.defense = 12;

            // Allow right-click toggling while held.
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.useTime = 10;
            Item.useAnimation = 10;
            Item.noUseGraphic = false;
        }

        public override bool AltFunctionUse(Player player) => true;

        public override bool CanUseItem(Player player)
        {
            // Never toggle the mode during validation.
            return true;
        }

        public override bool? UseItem(Player player)
        {
            // Left-click does not change the scope mode.
            if (player.altFunctionUse != 2)
                return null;

            // Only the local player changes the persistent toggle.
            if (player.whoAmI != Main.myPlayer)
                return true;

            TitanociderPlayer modPlayer =
                player.GetModPlayer<TitanociderPlayer>();

            // Share the same toggle as Titanocider Emblem.
            modPlayer.allWeaponScopeEnabled =
                !modPlayer.allWeaponScopeEnabled;

            if (modPlayer.allWeaponScopeEnabled)
            {
                Main.NewText(
                    "Utopian Helm: All-Weapon Scope ON",
                    Color.LightSkyBlue
                );
            }
            else
            {
                Main.NewText(
                    "Utopian Helm: Recon Scope Only",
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
            // -----------------------------------------------------
            // GENERAL DAMAGE
            // -----------------------------------------------------
            player.GetDamage(DamageClass.Generic) += 0.15f;
            player.GetCritChance(DamageClass.Generic) += 2;

            // -----------------------------------------------------
            // MELEE
            // -----------------------------------------------------
            player.GetDamage(DamageClass.Melee) += 0.15f;
            player.GetAttackSpeed(DamageClass.Melee) += 0.35f;
            player.GetCritChance(DamageClass.Melee) += 5;

            player.autoReuseGlove = true;
            player.meleeScaleGlove = true;

            // -----------------------------------------------------
            // RANGED
            // -----------------------------------------------------
            player.GetDamage(DamageClass.Ranged) += 0.25f;
            player.GetCritChance(DamageClass.Ranged) += 15;

            player.arrowDamage += 0.10f;
            player.hasMoltenQuiver = true;
            player.ammoBox = true;
            player.ammoPotion = true;

            if (!Main.dayTime)
                player.GetCritChance(DamageClass.Ranged) += 5;

            // -----------------------------------------------------
            // MAGIC
            // -----------------------------------------------------
            player.GetDamage(DamageClass.Magic) += 0.10f;
            player.GetCritChance(DamageClass.Magic) += 5;

            player.statManaMax2 += 40;
            player.manaCost -= 0.12f;
            player.manaRegenBonus += 25;

            player.manaMagnet = true;
            player.manaFlower = true;

            // -----------------------------------------------------
            // SUMMON
            // -----------------------------------------------------
            player.GetDamage(DamageClass.Summon) += 0.25f;
            player.GetKnockback(DamageClass.Summon) += 0.62f;
            player.GetAttackSpeed(DamageClass.Summon) += 0.15f;

            player.maxMinions += 3;
            player.maxTurrets += 1;

            // -----------------------------------------------------
            // MOVEMENT
            // -----------------------------------------------------
            player.moveSpeed += 0.13f;
            player.aggro -= 400;

            // -----------------------------------------------------
            // DEFENSE
            // -----------------------------------------------------
            player.statDefense += 5;
            player.lifeRegen += 2;
            player.pStone = true;

            // -----------------------------------------------------
            // CONDITIONAL MELEE
            // -----------------------------------------------------
            if (player.statLife < player.statLifeMax2 * 0.5f)
            {
                player.endurance += 0.10f;
                player.GetDamage(DamageClass.Melee) += 0.10f;
                player.GetAttackSpeed(DamageClass.Melee) += 0.05f;
                player.GetCritChance(DamageClass.Melee) += 5;
            }

            // -----------------------------------------------------
            // CONDITIONAL MOVEMENT
            // -----------------------------------------------------
            if (!Main.dayTime && !player.wet)
                player.wereWolf = true;

            if (player.wet)
            {
                player.merman = true;
                player.gills = true;
                player.accFlipper = true;
            }

            // -----------------------------------------------------
            // EXPLORATION
            // -----------------------------------------------------
            player.dangerSense = true;
            player.findTreasure = true;

            // -----------------------------------------------------
            // MINING / BUILDING
            // -----------------------------------------------------
            player.autoPaint = true;
            player.equippedAnyWallSpeedAcc = true;
            player.equippedAnyTileSpeedAcc = true;
            player.equippedAnyTileRangeAcc = true;

            player.pickSpeed -= 0.4f;
            player.treasureMagnet = true;

            // -----------------------------------------------------
            // MILLENNIUM SCARAB
            // -----------------------------------------------------
            var scarab =
                player.GetModPlayer<MillenniumScarabPlayer>();

            scarab.ScarabEquipped = true;

            scarab.CardDropBoost =
                player.GetModPlayer<CardDropPlayer>().CardDropBoost;

            scarab.hasMillenniumScarab = true;

            // -----------------------------------------------------
            // TITANOCIDER / SHARED SCOPE MODE
            // -----------------------------------------------------
            var titan =
                player.GetModPlayer<TitanociderPlayer>();

            titan.hasTitanocider = true;

            Item heldItem = player.HeldItem;

            bool holdingRangedWeapon =
                !heldItem.IsAir &&
                heldItem.damage > 0 &&
                heldItem.DamageType.CountsAsClass(
                    DamageClass.Ranged
                );

            // Default mode:
            // Scope is enabled while holding a ranged weapon.
            //
            // Toggle ON:
            // Scope is enabled regardless of weapon class.
            //
            // Toggle OFF:
            // Return to ranged-only Recon Scope behavior.
            if (holdingRangedWeapon ||
                titan.allWeaponScopeEnabled)
            {
                player.scope = true;
            }

            // -----------------------------------------------------
            // WEAPON BOOSTS
            // -----------------------------------------------------
            var boost =
                player.GetModPlayer<WeaponBoostPlayer>();

            boost.activeBoosts["Barkion"] = true;
            boost.activeBoosts["Exterio"] = true;
            boost.activeBoosts["Leodrake"] = true;
            boost.activeBoosts["Nibiru"] = true;

            // -----------------------------------------------------
            // ICE DAMAGE / FROSTBURN
            // -----------------------------------------------------
            player.GetModPlayer<IceDamagePlayer>()
                .IceWeaponDamage *= 1.15f;

            player.GetModPlayer<FrostburnMinionPlayer>()
                .frostburnMinions = true;

            // -----------------------------------------------------
            // FLAME SWORDSMAN
            // -----------------------------------------------------
            var fs =
                player.GetModPlayer<FlameSwordsmanPlayer>();

            fs.salamandraGauntletEquipped = true;
        }

        public override bool CanAccessoryBeEquippedWith(
            Item equippedItem,
            Item incomingItem,
            Player player)
        {
            int barkion =
                ModContent.ItemType<BarkionsMedallion>();

            int exterio =
                ModContent.ItemType<ExteriosMedallion>();

            int ice =
                ModContent.ItemType<IceBarrierMedallion>();

            int leodrake =
                ModContent.ItemType<LeodrakesMedallion>();

            int nibiru =
                ModContent.ItemType<NibiruMedallion>();

            int treeMed =
                ModContent.ItemType<TreeMedallion>();

            int fireGauntlet = ItemID.FireGauntlet;
            int berserkerGlove = ItemID.BerserkerGlove;

            int millenniumScarab =
                ModContent.ItemType<MillenniumScarab>();

            int salamandraGauntlet =
                ModContent.ItemType<SalamandrasGauntlet>();

            int celestialVitality =
                ModContent.ItemType<CelestialVitalityCore>();

            int celestialArcana =
                ModContent.ItemType<CelestialArcanaCore>();

            int titanocider =
                ModContent.ItemType<TitanociderEmblem>();

            int treeMedallion =
                ModContent.ItemType<TreeMedallion>();

            int handOfCreation = ItemID.HandOfCreation;

            bool IsOldMedallion(int type) =>
                type == barkion ||
                type == exterio ||
                type == ice ||
                type == leodrake ||
                type == nibiru ||
                type == treeMed;

            bool IsSalamandraConflict(int type) =>
                type == fireGauntlet ||
                type == berserkerGlove;

            bool IsUtopianComponent(int type) =>
                type == millenniumScarab ||
                type == salamandraGauntlet ||
                type == celestialVitality ||
                type == celestialArcana ||
                type == titanocider ||
                type == treeMedallion ||
                type == handOfCreation;

            bool incomingIsUtopian =
                incomingItem.type == Type;

            bool equippedIsUtopian =
                equippedItem.type == Type;

            // Equipping Utopian Helm.
            if (incomingIsUtopian)
            {
                if (IsOldMedallion(equippedItem.type))
                    return false;

                if (IsSalamandraConflict(equippedItem.type))
                    return false;

                if (IsUtopianComponent(equippedItem.type))
                    return false;
            }

            // Old medallions and conflicting Salamandra accessories.
            if (IsOldMedallion(incomingItem.type) ||
                IsSalamandraConflict(incomingItem.type))
            {
                if (equippedIsUtopian)
                    return false;
            }

            // Individual Utopian components cannot be equipped
            // alongside the completed Utopian Helm.
            if (IsUtopianComponent(incomingItem.type))
            {
                if (equippedIsUtopian)
                    return false;
            }

            // Prevent duplicate copies of Utopian Helm.
            if (incomingIsUtopian && equippedIsUtopian)
                return false;

            return base.CanAccessoryBeEquippedWith(
                equippedItem,
                incomingItem,
                player
            );
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(
                    ModContent.ItemType<MillenniumScarab>()
                )
                .AddIngredient(
                    ModContent.ItemType<SalamandrasGauntlet>()
                )
                .AddIngredient(
                    ModContent.ItemType<CelestialVitalityCore>()
                )
                .AddIngredient(
                    ModContent.ItemType<CelestialArcanaCore>()
                )
                .AddIngredient(
                    ModContent.ItemType<TreeMedallion>()
                )
                .AddIngredient(
                    ModContent.ItemType<TitanociderEmblem>()
                )
                .AddIngredient(ItemID.HandOfCreation)
                .AddTile(TileID.TinkerersWorkbench)
                .Register();
        }
    }
}