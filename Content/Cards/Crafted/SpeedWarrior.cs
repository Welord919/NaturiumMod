


using NaturiumMod.Content.Cards;


using System;


using System.Collections.Generic;


using Terraria;


using Terraria.ID;


using Terraria.ModLoader;


using Terraria.ModLoader.IO;





namespace NaturiumMod.Content.Cards.Crafted


{


    public class SpeedWarrior : BaseCardCrafted


    {


        public override string Texture => "NaturiumMod/Assets/Items/Cards/SpeedWarrior";





        public override void SetDefaults()


        {


            base.SetDefaults();


            Item.value = Item.buyPrice(gold: 5);


        }





        public override void SetStaticDefaults()


        {


            Item.ResearchUnlockCount = 1;


        }





        public override bool CanUseItem(Player player)


        {


            return !player.GetModPlayer<SpeedWarriorPlayer>()


                .HasSpeedWarrior;


        }





        public override bool? UseItem(Player player)


        {


            SpeedWarriorPlayer modPlayer =


                player.GetModPlayer<SpeedWarriorPlayer>();





            if (modPlayer.HasSpeedWarrior)


                return false;





            modPlayer.HasSpeedWarrior = true;





            if (Main.myPlayer == player.whoAmI)


            {


                Main.NewText(


                    "Speed Warrior blesses you with synchro speed! You now have a dedicated shoe slot.",


                    100, 200, 255


                );


            }





            return true;


        }





        public override void ModifyTooltips(


            List<TooltipLine> tooltips)


        {


            tooltips.Add(new TooltipLine(


                Mod,


                "SpeedWarriorEffect",


                "Permanently unlocks a dedicated equipment slot for shoes and boots."


            ));


        }


    }





    public class SpeedWarriorPlayer : ModPlayer


    {


        public bool HasSpeedWarrior;





        public override void SaveData(TagCompound tag)


        {


            if (HasSpeedWarrior)


                tag["HasSpeedWarrior"] = true;


        }





        public override void LoadData(TagCompound tag)


        {


            HasSpeedWarrior =


                tag.ContainsKey("HasSpeedWarrior") &&


                tag.GetBool("HasSpeedWarrior");


        }


    }


    public class SpeedWarriorShoeSlot : ModAccessorySlot


    {


        // Unlock the slot after using Speed Warrior.


        public override bool IsEnabled()


        {


            return Player.GetModPlayer<SpeedWarriorPlayer>()


                .HasSpeedWarrior;


        }





        // Hide the slot until unlocked.


        public override bool IsVisibleWhenNotEnabled()


        {


            return false;


        }





        // Display Hermes Boots as the slot icon.


        public override string FunctionalTexture =>


            "Terraria/Images/Item_" + ItemID.HermesBoots;





        // Show functional, vanity, and dye slots.


        public override bool DrawFunctionalSlot => true;


        public override bool DrawVanitySlot => true;


        public override bool DrawDyeSlot => true;





        public override bool CanAcceptItem(


            Item checkItem,


            AccessorySlotType context)


        {


            // Only accept dyes in the dye slot.


            if (context == AccessorySlotType.DyeSlot)


                return checkItem.dye > 0;





            // Shoe and boot items must be accessories.


            if (checkItem == null || checkItem.IsAir ||


                !checkItem.accessory)


                return false;





            return IsShoeOrBoot(checkItem);


        }





        private static bool IsShoeOrBoot(Item item)


        {


            string internalName = item.ModItem?.Name ?? "";


            string displayName = item.Name ?? "";





            return ContainsFootwearWord(internalName) ||


                   ContainsFootwearWord(displayName);


        }





        private static bool ContainsFootwearWord(string name)


        {


            return name.Contains("Boot", StringComparison.OrdinalIgnoreCase)


                || name.Contains("Shoe", StringComparison.OrdinalIgnoreCase)


                || name.Contains("Skate", StringComparison.OrdinalIgnoreCase)


                || name.Contains("Tabi", StringComparison.OrdinalIgnoreCase)


                || name.Contains("Sandal", StringComparison.OrdinalIgnoreCase)


                || name.Contains("Slipper", StringComparison.OrdinalIgnoreCase)


                || name.Contains("Sneaker", StringComparison.OrdinalIgnoreCase)


                || name.Contains("Sock", StringComparison.OrdinalIgnoreCase)


                || name.Contains("Wader", StringComparison.OrdinalIgnoreCase)


                || name.Contains("Heel", StringComparison.OrdinalIgnoreCase);


        }





        // Prefer this slot when quick-equipping footwear.


        public override bool ModifyDefaultSwapSlot(


            Item item,


            int accSlotToSwapTo)


        {


            return item.accessory && IsShoeOrBoot(item);


        }


    }


}


