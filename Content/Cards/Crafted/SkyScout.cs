
using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace NaturiumMod.Content.Cards.Crafted
{
    public class SkyScout : BaseCardCrafted
    {
        public override string Texture => "NaturiumMod/Assets/Items/Cards/SkyScout";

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
            return !player.GetModPlayer<SkyScoutPlayer>().HasSkyScout;
        }

        public override bool? UseItem(Player player)
        {
            SkyScoutPlayer modPlayer =
                player.GetModPlayer<SkyScoutPlayer>();

            if (modPlayer.HasSkyScout)
                return false;

            modPlayer.HasSkyScout = true;

            if (Main.myPlayer == player.whoAmI)
            {
                Main.NewText(
                    "Sky Scout has trained you in the ways of the harpies. You now have a dedicated wing slot!",
                    100, 200, 255
                );
            }

            return true;
        }
    }

    public class SkyScoutPlayer : ModPlayer
    {
        public bool HasSkyScout;

        public override void SaveData(TagCompound tag)
        {
            if (HasSkyScout)
                tag["HasSkyScout"] = true;
        }

        public override void LoadData(TagCompound tag)
        {
            HasSkyScout =
                tag.ContainsKey("HasSkyScout") &&
                tag.GetBool("HasSkyScout");
        }
    }
    public class SkyScoutWingSlot : ModAccessorySlot
    {
        // Only enable the slot after SkyScout has been used.
        public override bool IsEnabled()
        {
            return Player.GetModPlayer<SkyScoutPlayer>().HasSkyScout;
        }

        // Keep the locked slot hidden until it is unlocked.
        public override bool IsVisibleWhenNotEnabled()
        {
            return false;
        }

        // Only allow wing items in this slot, or dye in the dye slot.
        public override bool CanAcceptItem(
        Item checkItem,
        AccessorySlotType context)
        {
            if (context == AccessorySlotType.DyeSlot)
                return checkItem.dye > 0;

            return checkItem.wingSlot > 0;
        }

        // Display Angel Wings as the empty slot's icon.
        public override string FunctionalTexture =>
            "Terraria/Images/Item_" + ItemID.AngelWings;
        public override bool DrawVanitySlot => true;
        public override bool DrawDyeSlot => true;

        // Prefer this slot when quick-equipping wings.
        public override bool ModifyDefaultSwapSlot(
            Item item,
            int accSlotToSwapTo)
        {
            return item.wingSlot > 0;
        }
    }
}