using NaturiumMod.Content.Items.Cards;
using NaturiumMod.Content.Items.Cards.Fusion;
using NaturiumMod.Content.Items.Cards.LOB;
using NaturiumMod.Content.Items.Cards.LOB.SuperShortPrint;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace NaturiumMod.Content.Items.CardSpecific.Fusion.FusionAltar
{
    public class ShardofGreed : BaseCardSuperShortPrint
    {
        public override string Texture => "NaturiumMod/Assets/Items/Cards/Crafted/ShardOfGreed";

        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.rare = ItemRarityID.Green;
        }

        public override bool? UseItem(Player player)
        {
            for (int i = 0; i < 1; i++)
            {
                int pack = RollWeightedPack();
                player.QuickSpawnItem(player.GetSource_FromThis(), pack);
            }
            return true;
        }
        private int RollWeightedPack()
        {
            int roll = Main.rand.Next(100);

            if (roll < 10)
                return ModContent.ItemType<PackLOB_Common>();    //10%

            if (roll < 40)
                return ModContent.ItemType<PackLOB_Rare>();      //30%

            if (roll < 90)
                return ModContent.ItemType<PackLOB_Super>();     //50%

            return ModContent.ItemType<PackLOB_Ultra>();         //10%
        }
        public override void AddRecipes()
        {
            CreateRecipe(2)
                .AddIngredient(ModContent.ItemType<PotofGreed>(), 1)
                .AddIngredient(ModContent.ItemType<GenomeExtractor>(), 1)
                .AddTile(ModContent.TileType<FusionAltarTile>())
                .Register();
        }

    }
}
