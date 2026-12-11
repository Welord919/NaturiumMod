using NaturiumMod.Content.Helpers;


using NaturiumMod.Content.Cards.Fusion;
using NaturiumMod.Content.Cards.Gear;
using NaturiumMod.Content.Cards.Systems;


using Terraria;


using Terraria.ID;


using Terraria.ModLoader;





namespace NaturiumMod.Content.Cards.Crafted


{


    public class RedMedicine : BaseCardCrafted


    {


        public override string Texture => "NaturiumMod/Assets/Items/Cards/LOB/RedMedicine";


        public override string CardAttribute => "Spell";


        public override void SetDefaults()


        {


            base.SetDefaults();


            Item.UseSound = SoundID.Item3;


        }


        public override void AddRecipes()


        {


            CreateRecipe(3)


                .AddIngredient(ItemID.HealingPotion, 1)


                .AddIngredient(ModContent.ItemType<SpellEssence>(), 5)


                .AddTile(ModContent.TileType<FusionAltarTile>())


                .Register();





            CreateRecipe(3)


                .AddIngredient(ItemID.LesserHealingPotion, 3)


                .AddIngredient(ModContent.ItemType<SpellEssence>(), 5)


                .AddTile(ModContent.TileType<FusionAltarTile>())


                .Register();





            CreateRecipe(6)


                .AddIngredient(ItemID.GreaterHealingPotion, 1)


                .AddIngredient(ModContent.ItemType<SpellEssence>(), 5)


                .AddTile(ModContent.TileType<FusionAltarTile>())


                .Register();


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


            if (player.statLife > player.statLifeMax2)


                player.statLife = player.statLifeMax2;





            player.HealEffect(75, true);


            player.AddBuff(BuffID.PotionSickness, 45 * 60);


            player.AddBuff(ModContent.BuffType<SummoningSickness>(), 60 * 10);





            return true;


        }


    }


}


