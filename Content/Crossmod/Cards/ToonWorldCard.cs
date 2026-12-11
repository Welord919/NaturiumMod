using NaturiumMod.Content.Cards.Systems;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NaturiumMod.Content.Crossmod.Buffs;

namespace NaturiumMod.Content.Cards.Crafted
{
    public class ToonWorldCard
        : BaseCardCrafted, IMillenniumEyeWeaponDropCard
    {
        private const int LifeCost = 100;
        private const int BuffDuration = 60 * 60;

        public override string Texture =>
            "NaturiumMod/Assets/Crossmod/ToonWorld";

        public override string CardAttribute => "Spell";

        // Millennium Eye drop settings.
        float IMillenniumEyeWeaponDropCard.MillenniumEyeDropChance
            => 0.4f;

        bool IMillenniumEyeWeaponDropCard.CanDropFromMillenniumEye(
            NPC npc)
            => ThoriumBardEnemyHelper.IsBardRelatedEnemy(npc);

        public override void SetDefaults()
        {
            base.SetDefaults();

            Item.buffType = ModContent.BuffType<ToonEncoreBuff>();
            Item.buffTime = BuffDuration;
        }

        public override bool CanUseItem(Player player)
        {
            return player.statLife > LifeCost
                && !player.HasBuff(Item.buffType);
        }

        public override bool? UseItem(Player player)
        {
            if (player.statLife <= LifeCost)
                return false;

            player.statLife -= LifeCost;
            player.lifeRegenTime = 0f;
            player.HealEffect(-LifeCost);

            return true;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.Ectoplasm, 5)
                .AddIngredient(
                    ModContent.ItemType<SpellEssence>(), 5)
                .AddTile(
                    ModContent.TileType<FusionAltarTile>())
                .Register();
        }
    }
}