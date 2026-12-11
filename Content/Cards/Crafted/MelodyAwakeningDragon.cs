using NaturiumMod.Content.Helpers;


using NaturiumMod.Content.Cards.Fusion;
using NaturiumMod.Content.Cards.Gear;
using NaturiumMod.Content.Cards.Systems;


using NaturiumMod.Content.Items.Materials;


using Terraria;


using Terraria.DataStructures;


using Terraria.ID;


using Terraria.ModLoader;





namespace NaturiumMod.Content.Cards.Crafted


{


    public class MelodyAwakeningDragon : BaseCardCrafted


    {


        public const int BuffDuration = 60 * 60;


        public const float DragonDamageBonus = 0.25f;


        public const float DragonAttackSpeedBonus = 0.25f;





        public override string Texture =>


            "NaturiumMod/Assets/Items/Cards/Crafted/MelodyAwakeningDragon";





        public override string CardSubtype => "Spell";


        public override string CardAttribute => "Normal";





        public override void SetDefaults()


        {


            base.SetDefaults();


            Item.buffTime = 60 * 60 * 3;


        }





        public override bool? UseItem(Player player)


        {


            player.AddBuff(


                ModContent.BuffType<MelodyAwakeningDragonBuff>(),


                BuffDuration);





            return true;


        }





        public override void AddRecipes()


        {


            CreateRecipe(3)


                .AddIngredient(ModContent.ItemType<DragonScale>(), 25)


                .AddIngredient(ModContent.ItemType<SpellEssence>(), 10)


                .AddIngredient(ModContent.ItemType<DarkEssence>(), 5)


                .AddIngredient(ModContent.ItemType<LightEssence>(), 5)


                .AddTile(ModContent.TileType<FusionAltarTile>())


                .Register();


        }





        public static bool IsDragonCard(Item item)


        {


            return item.ModItem is BaseCardUltra card &&


                   card.CardSubtype == "Dragon";


        }


    }





    public class MelodyAwakeningDragonBuff : ModBuff


    {


        public override string Texture =>


            "NaturiumMod/Assets/BuffsDebuffs/MelodyDragonBuff";





        public override void SetStaticDefaults()


        {


            Main.buffNoSave[Type] = false;


            Main.buffNoTimeDisplay[Type] = false;


        }





        public override void Update(


            Player player,


            ref int buffIndex)


        {


            player.GetModPlayer<DragonMelodyPlayer>().Active = true;


        }


    }





    public class DragonMelodyPlayer : ModPlayer


    {


        public bool Active;





        public override void ResetEffects()


        {


            Active = false;


        }


    }





    public class DragonMelodyGlobalItem : GlobalItem


    {


        public override void ModifyWeaponDamage(


            Item item,


            Player player,


            ref StatModifier damage)


        {


            if (!player.GetModPlayer<DragonMelodyPlayer>().Active)


                return;





            if (!MelodyAwakeningDragon.IsDragonCard(item))


                return;





            damage *= 1f + MelodyAwakeningDragon.DragonDamageBonus;


        }





        public override float UseSpeedMultiplier(


            Item item,


            Player player)


        {


            if (!player.GetModPlayer<DragonMelodyPlayer>().Active)


                return 1f;





            if (!MelodyAwakeningDragon.IsDragonCard(item))


                return 1f;





            // 0.8x use time = 25% faster attack speed.


            return 1f / (1f + MelodyAwakeningDragon.DragonAttackSpeedBonus);


        }


    }





    public class DragonMelodyGlobalProjectile : GlobalProjectile


    {


        public bool IsDragon;





        public override bool InstancePerEntity => true;





        public override void OnSpawn(


            Projectile projectile,


            IEntitySource source)


        {


            // Projectile was directly spawned by using an item.


            if (source is IEntitySource_WithStatsFromItem itemSource)


            {


                if (MelodyAwakeningDragon.IsDragonCard(itemSource.Item))


                {


                    IsDragon = true;


                    return;


                }


            }





            // Projectile was spawned by another projectile.


            // This allows Dragon projectile chains to stay tagged.


            if (source is EntitySource_Parent parentSource &&


                parentSource.Entity is Projectile parentProjectile)


            {


                if (parentProjectile


                    .GetGlobalProjectile<DragonMelodyGlobalProjectile>()


                    .IsDragon)


                {


                    IsDragon = true;


                }


            }


        }





        public override void ModifyHitNPC(


            Projectile projectile,


            NPC target,


            ref NPC.HitModifiers modifiers)


        {


            if (!IsDragon)


                return;





            Player player = Main.player[projectile.owner];





            if (!player.GetModPlayer<DragonMelodyPlayer>().Active)


                return;





            modifiers.SourceDamage *=


                1f + MelodyAwakeningDragon.DragonDamageBonus;


        }


    }


}