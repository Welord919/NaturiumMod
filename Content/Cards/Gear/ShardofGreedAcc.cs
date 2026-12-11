using NaturiumMod.Content.Helpers;


using NaturiumMod.Content.Cards.LOB;


using NaturiumMod.Content.Cards.Systems;


using NaturiumMod.Content.Items.Materials;


using Terraria;


using Terraria.ID;


using Terraria.ModLoader;





namespace NaturiumMod.Content.Cards.Gear


{


    public class ShardofGreedAcc : ModItem


    {


        public override string Texture => "NaturiumMod/Assets/Items/Accessories/ShardofGreed";





        public override void SetDefaults()


        {


            Item.width = 26;


            Item.height = 26;


            Item.accessory = true;


            Item.rare = ItemRarityID.Green;


            Item.value = Item.buyPrice(gold: 3);


        }


        public override void UpdateEquip(Player player)


        {


            player.GetModPlayer<CardDropPlayer>().CardDropBoost += 0.1f;





        }


        public override void UpdateAccessory(Player player, bool hideVisual)


        {


            player.coinLuck += 0.05f;


            player.luck += 0.05f;


        }


        public override void AddRecipes()


        {


            CreateRecipe()


                .AddIngredient(ModContent.ItemType<ShardofGreed>(), 10)


                .AddIngredient(ModContent.ItemType<CharmBase>(), 1)


                .AddTile(TileID.TinkerersWorkbench)


                .Register();


        }


    }


}


