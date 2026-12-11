


using NaturiumMod.Content.Helpers;


using NaturiumMod.Content.Cards;


using System;


using System.Collections.Generic;


using System.IO;


using Terraria;


using Terraria.DataStructures;


using Terraria.GameContent.ItemDropRules;


using Terraria.ID;


using Terraria.Localization;


using Terraria.ModLoader;


using Terraria.ModLoader.IO;





namespace NaturiumMod.Content.Cards.Crafted


{


    public class RettimeReviver : BaseCardCrafted


    {


        public override string Texture => "NaturiumMod/Assets/Items/Cards/RevivalRetime";


        public override string CardSubtype => "Fairy";


        public override string CardAttribute => "Dark";


        public override void SetDefaults()


        {


            base.SetDefaults();


            Item.value = Item.buyPrice(gold: 5);


        }





        public override bool CanUseItem(Player player)


        {


            return !player.GetModPlayer<RespawnSigilPlayer>()


                .HasRespawnSigil;


        }





        public override bool? UseItem(Player player)


        {


            RespawnSigilPlayer modPlayer =


                player.GetModPlayer<RespawnSigilPlayer>();





            if (modPlayer.HasRespawnSigil)


                return false;





            modPlayer.HasRespawnSigil = true;





            if (Main.myPlayer == player.whoAmI)


            {


                Main.NewText(


                    "Ret-time Reviver blesses you. Respawn time permanently reduced by 5 seconds.",


                    180, 120, 255


                );


            }





            return true;


        }


    }





    // --------------------------------------------------


    // PERMANENT PLAYER UPGRADE


    // --------------------------------------------------


    public class RespawnSigilPlayer : ModPlayer


    {


        public bool HasRespawnSigil;





        // Temporary flag; resets when the player respawns.


        public bool RespawnTimerAdjusted;





        public override void SaveData(TagCompound tag)


        {


            if (HasRespawnSigil)


                tag["HasRespawnSigil"] = true;


        }





        public override void LoadData(TagCompound tag)


        {


            HasRespawnSigil =


                tag.ContainsKey("HasRespawnSigil") &&


                tag.GetBool("HasRespawnSigil");





            RespawnTimerAdjusted = false;


        }





        public override void OnRespawn()


        {


            RespawnTimerAdjusted = false;


        }


    }


    // Register the system to handle respawn time adjustments


    public class RespawnTimeSystem : ModSystem


    {


        private const int SigilReductionTicks = 5 * 60;





        public override void PostUpdatePlayers()


        {


            bool instantRespawn =


                ModContent.GetInstance<NaturiumConfig>()


                    .InstantRespawn;





            for (int i = 0; i < Main.maxPlayers; i++)


            {


                Player player = Main.player[i];





                if (!player.active)


                    continue;





                RespawnSigilPlayer modPlayer =


                    player.GetModPlayer<RespawnSigilPlayer>();





                // Reset the one-time flag when alive.


                if (!player.dead)


                {


                    modPlayer.RespawnTimerAdjusted = false;


                    continue;


                }





                // Keep the countdown at zero while dead.


                if (instantRespawn)


                {


                    player.respawnTimer = 0;


                    modPlayer.RespawnTimerAdjusted = true;


                    continue;


                }





                // Apply the permanent reduction only once per death.


                if (!modPlayer.RespawnTimerAdjusted)


                {


                    if (modPlayer.HasRespawnSigil)


                    {


                        player.respawnTimer = Math.Max(


                            0,


                            player.respawnTimer - SigilReductionTicks


                        );


                    }





                    modPlayer.RespawnTimerAdjusted = true;


                }


            }


        }


    }








    // --------------------------------------------------


    // WALL OF FLESH DROPS


    // --------------------------------------------------


    public class RespawnSigilGlobalNPC : GlobalNPC


    {


        public override void ModifyNPCLoot(NPC npc, NPCLoot npcLoot)


        {


            if (npc.type == NPCID.WallofFlesh)


            {


                // Guaranteed drop in Classic mode.


                npcLoot.Add(


                    ItemDropRule.Common(


                        ModContent.ItemType<RettimeReviver>()


                    )


                );


            }


        }


    }





    public class RespawnSigilGlobalItem : GlobalItem


    {


        public override void ModifyItemLoot(


            Item item,


            ItemLoot itemLoot)


        {


            if (item.type == ItemID.WallOfFleshBossBag)


            {


                // Guaranteed drop from the Expert/Master treasure bag.


                itemLoot.Add(


                    ItemDropRule.Common(


                        ModContent.ItemType<RettimeReviver>()


                    )


                );


            }


        }


    }


}


