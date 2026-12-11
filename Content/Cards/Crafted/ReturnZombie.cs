using Microsoft.Xna.Framework;


using NaturiumMod.Content.Cards;


using Terraria;


using Terraria.DataStructures;


using Terraria.ID;


using Terraria.ModLoader;





namespace NaturiumMod.Content.Cards.Crafted


{


    public class ReturnZombie : BaseCardCrafted


    {


        public override string Texture => "NaturiumMod/Assets/Items/Cards/ReturnZombie";


        public override string CardSubtype => "Zombie";


        public override string CardAttribute => "Dark";


        public override void SetDefaults()


        {


            base.SetDefaults();


        }





        public override bool CanUseItem(Player player)


        {


            // Require a recorded death and prevent reusing it


            // while its invulnerability effect is active.


            return player.lastDeathTime != default &&


                !player.HasBuff(


                    ModContent.BuffType<ReturnZombieBuff>()


                );


        }





        public override bool? UseItem(Player player)


        {


            if (player.lastDeathTime == default)


                return false;





            Vector2 deathPosition = player.lastDeathPostion;





            // Teleport the player to their last death location.


            if (Main.netMode == NetmodeID.MultiplayerClient)


            {


                // Send the teleport request to the server.


                NetMessage.SendData(


                    MessageID.TeleportEntity,


                    number: player.whoAmI,


                    number2: deathPosition.X,


                    number3: deathPosition.Y,


                    number4: TeleportationStyleID.RodOfDiscord


                );


            }


            else


            {


                player.Teleport(


                    deathPosition,


                    TeleportationStyleID.RodOfDiscord


                );


            }





            // Apply 5 seconds of invulnerability.


            player.AddBuff(


                ModContent.BuffType<ReturnZombieBuff>(),


                5 * 60,


                quiet: false


            );





            // Immediately set the player's health to 50.


            player.statLife = 50;


            player.immune = true;


            player.immuneTime = 5 * 60;





            return true;


        }


    }





    // --------------------------------------------------


    // INVULNERABILITY BUFF


    // --------------------------------------------------


    public class ReturnZombieBuff : ModBuff


    {


        public override string Texture => "NaturiumMod/Assets/BuffsDebuffs/ReturnZombieBuff";


        public override void SetStaticDefaults()


        {


            Main.debuff[Type] = false;


            Main.pvpBuff[Type] = false;


            Main.buffNoSave[Type] = true;


        }





        public override void Update(Player player, ref int buffIndex)


        {


            // Keep normal immunity active while the buff lasts.


            player.immune = true;


            player.immuneTime = System.Math.Max(


                player.immuneTime,


                2


            );


        }


    }





    // --------------------------------------------------


    // HEALTH AND DAMAGE RESTRICTIONS


    // --------------------------------------------------


    public class ReturnZombiePlayer : ModPlayer


    {


        private bool EffectActive =>


            Player.HasBuff(


                ModContent.BuffType<ReturnZombieBuff>()


            );





        public override bool ImmuneTo(


            PlayerDeathReason damageSource,


            int cooldownCounter,


            bool dodgeable)


        {


            // Blocks damage from all sources during the effect.


            if (EffectActive)


                return true;





            return base.ImmuneTo(


                damageSource,


                cooldownCounter,


                dodgeable


            );


        }





        public override void GetHealLife(


            Item item,


            bool quickHeal,


            ref int healValue)


        {


            // Healing items cannot restore health during the effect.


            if (EffectActive)


                healValue = 0;


        }





        public override void PostUpdate()


        {


            if (!EffectActive)


                return;





            // Lock health to exactly 50, including against


            // natural regeneration and other healing effects.


            Player.statLife = 50;





            Player.lifeRegen = 0;


            Player.lifeRegenTime = 0;





            // Maintain immunity while the buff is active.


            Player.immune = true;


            Player.immuneTime = System.Math.Max(


                Player.immuneTime,


                2


            );


        }


    }


}


