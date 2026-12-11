using Terraria;


using Terraria.ID;


using Terraria.ModLoader;


using Terraria.DataStructures;


using NaturiumMod.Content.Cards.LOB;
using NaturiumMod.Content.Cards.Systems;





namespace NaturiumMod.Content.Cards.Tournament


{


    public class MorphingJar : BaseCardUltra


    {


        public override string Texture =>


            "NaturiumMod/Assets/Items/Cards/TournamentPacks/MorphingJar";





        public override string CardSubtype => "Rock";


        public override string CardAttribute => "Earth";





        public override void SetDefaults()


        {


            base.SetDefaults();


        }





        public override bool? UseItem(Player player)


        {


            int commonPackCount = 0;





            // Give the player five random packs.


            for (int i = 0; i < 5; i++)


            {


                int pack = RollWeightedPack();





                player.QuickSpawnItem(


                    player.GetSource_FromThis(),


                    pack


                );





                // Count each Common pack received.


                if (pack == ModContent.ItemType<PackLOB_Common>())


                {


                    commonPackCount++;


                }


            }





            // Deal 25 damage for every Common pack received.


            if (commonPackCount > 0)


            {


                int damage = commonPackCount * 25;





                player.Hurt(


                    PlayerDeathReason.LegacyDefault(),


                    damage,


                    0


                );


            }





            return true;


        }





        private int RollWeightedPack()


        {


            int roll = Main.rand.Next(100);





            if (roll < 75)


                return ModContent.ItemType<PackLOB_Common>(); // 75%





            if (roll < 90)


                return ModContent.ItemType<PackLOB_Rare>(); // 15%





            if (roll < 97)


                return ModContent.ItemType<PackLOB_Super>(); // 7%





            return ModContent.ItemType<PackLOB_Ultra>(); // 3%


        }


    }


}