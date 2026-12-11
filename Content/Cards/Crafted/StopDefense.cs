using NaturiumMod.Content.Helpers;


using NaturiumMod.Content.Cards.Fusion;
using NaturiumMod.Content.Cards.Gear;
using NaturiumMod.Content.Cards.Systems;


using Terraria;


using Terraria.ID;


using Terraria.ModLoader;





namespace NaturiumMod.Content.Cards.Crafted


{


    public class StopDefense : BaseCardCrafted


    {


        public override string Texture => "NaturiumMod/Assets/Items/Cards/Crafted/StopDefense";


        public override string CardAttribute => "Spell";


        public override void SetDefaults()


        {


            base.SetDefaults();


            Item.buffType = ModContent.BuffType<StopDefenseBuff>();


            Item.buffTime = 60 * 30;


        }





        public override bool CanUseItem(Player player)


        {


            return !player.HasBuff(Item.buffType);


        }





        public override bool? UseItem(Player player)


        {


            player.AddBuff(ModContent.BuffType<SummoningSickness>(), 180);


            return true;


        }


        public override void AddRecipes()


        {


            CreateRecipe()


                .AddIngredient(ItemID.ObsidianShield, 1)


                .AddIngredient(ModContent.ItemType<SpellEssence>(), 5)


                .AddTile(ModContent.TileType<FusionAltarTile>())


                .Register();


        }


    }


    public class StopDefenseBuff : ModBuff


    {


        public override string Texture => "NaturiumMod/Assets/Items/Cards/Crafted/StopDefenseBuff";


        public override void SetStaticDefaults()


        {


            Main.buffNoTimeDisplay[Type] = false;


            Main.debuff[Type] = false;


        }


        public override void Update(Player player, ref int buffIndex)


        {


            player.GetArmorPenetration(DamageClass.Generic) += 8;


        }


    }


}


