using NaturiumMod.Content.Helpers;


using NaturiumMod.Content.Cards.Fusion;
using NaturiumMod.Content.Cards.Gear;
using NaturiumMod.Content.Cards.Systems;


using Terraria;


using Terraria.ID;


using Terraria.ModLoader;





namespace NaturiumMod.Content.Cards.Tournament


{


    public class BlueMedicine : BaseCardCommon


    {


        public override string Texture => "NaturiumMod/Assets/Items/Cards/TournamentPacks/BlueMedicine";


        public override string CardAttribute => "Spell";


        public override void SetDefaults()


        {


            base.SetDefaults();


            Item.UseSound = SoundID.Item3;


        }





        public override bool CanUseItem(Player player)


        {


            if (player.HasBuff(BuffID.PotionSickness)) return false;


            if (player.HasBuff(ModContent.BuffType<SummoningSickness>())) return false;


            return true;


        }





        public override bool? UseItem(Player player)


        {


            player.statLife += 100;


            player.statMana += 100;


            if (player.statLife > player.statLifeMax2)


                player.statLife = player.statLifeMax2;





            player.HealEffect(75, true);


            player.AddBuff(BuffID.PotionSickness, 45 * 60);


            player.AddBuff(ModContent.BuffType<SummoningSickness>(), 60 * 10);





            return true;


        }


    }


}


