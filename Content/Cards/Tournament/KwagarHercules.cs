using NaturiumMod.Content.Cards.Crafted;


using NaturiumMod.Content.Cards.Fusion;
using NaturiumMod.Content.Cards.Gear;
using NaturiumMod.Content.Cards.Systems;


using NaturiumMod.Content.Cards.LOB;


using Terraria;


using Terraria.ModLoader;





namespace NaturiumMod.Content.Cards.Tournament


{


    public class KawagarHercules : BaseCardFusion


    {


        public override string Texture =>


            "NaturiumMod/Assets/Items/Cards/TournamentPacks/KawagarHercules";


        public override string CardSubtype => "Insect";


        public override string CardAttribute => "Earth";


        public override void SetDefaults()


        {


            base.SetDefaults();





            Item.buffType = ModContent.BuffType<KawagarHerculesBuff>();


            Item.buffTime = 60 * 60 * 6;


        }





        public override bool? UseItem(Player player)


        {


            player.AddBuff(


                ModContent.BuffType<SummoningSickness>(),


                60 * 10


            );





            return true;


        }


        public override void AddRecipes()


        {


            CreateRecipe(1)


                .AddIngredient(ModContent.ItemType<Kuwagata>(), 1)


                .AddIngredient(ModContent.ItemType<HerculesB>(), 1)


                .AddIngredient(ModContent.ItemType<EarthEssence>(), 5)


                .AddIngredient(ModContent.ItemType<Polymerization>(), 1)


                .AddTile(ModContent.TileType<FusionAltarTile>())


                .Register();


        }


    }





    public class KawagarHerculesBuff : ModBuff


    {


        public override string Texture =>


            "NaturiumMod/Assets/Items/Cards/TournamentPacks/KawagarHerculesBuff";


        public override void SetStaticDefaults()


        {


            Main.buffNoTimeDisplay[Type] = false;


            Main.buffNoSave[Type] = false;


        }





        public override void Update(Player player, ref int buffIndex)


        {


            player.GetDamage(DamageClass.Generic) += 0.10f;


            player.GetCritChance(DamageClass.Generic) += 15f;


            player.statDefense += 7;





        }


    }


}