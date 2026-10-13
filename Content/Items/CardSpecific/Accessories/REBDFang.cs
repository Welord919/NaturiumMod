using NaturiumMod.Content.Helpers;
using NaturiumMod.Content.Items.Cards;
using NaturiumMod.Content.Items.Cards.Fusion;
using NaturiumMod.Content.Items.Cards.LOB.UltraRares;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace NaturiumMod.Content.Items.CardSpecific.Accessories
{
    public class REBDFang : ModItem
    {
        public override string Texture => "NaturiumMod/Assets/Items/Cards/LOB/REBDFang";

        public override void SetDefaults()
        {
            Item.width = 26;
            Item.height = 26;
            Item.accessory = true;
            Item.rare = ItemRarityID.LightRed;
            Item.value = Item.buyPrice(gold: 5);
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            var fireDamage = player.GetModPlayer<FireDamagePlayer>();
            fireDamage.REBDBoost *= 1.15f;
            fireDamage.FireCardDamage *= 1.05f;
            fireDamage.FireWeaponDamage *= 1.05f;

            var modPlayer = player.GetModPlayer<REBDFangPlayer>();
            modPlayer.rebdFangActive = true;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<REBD>(), 3)
                .AddIngredient(ModContent.ItemType<FireEssence>(), 5)
                .AddIngredient(ModContent.ItemType<DarkEssence>(), 5)
                .AddIngredient(ItemID.HellstoneBar, 5)
                .AddTile(TileID.TinkerersWorkbench)
                .Register();
        }
    }

    public class REBDFangPlayer : ModPlayer
    {
        public bool rebdFangActive;

        public override void ResetEffects()
        {
            rebdFangActive = false;
        }

        public void ReduceREBDSummoningSickness()
        {
            if (!rebdFangActive)
                return;

            int buffID = ModContent.BuffType<SummoningSickness>();
            int index = Player.FindBuffIndex(buffID);

            if (index == -1)
                return;

            int current = Player.buffTime[index];
            current = (int)(current * 0.95f);
            Player.buffTime[index] = System.Math.Max(1, current);
        }
    }
}