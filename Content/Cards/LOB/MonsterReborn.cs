using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace NaturiumMod.Content.Cards.LOB
{

    public class MonsterReborn : BaseCardSuperShortPrint
    {
        public override string Texture => "NaturiumMod/Assets/Items/Cards/LOB/MonsterReborn";
        public override string CardAttribute => "Spell";
        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.buffType = ModContent.BuffType<RebornBuff>();
            Item.buffTime = 60 * 60 * 60;
            Item.rare = ItemRarityID.Green;
        }
        public static bool TryPreventCardConsumption(Player player)
        {
            int rebornBuff = ModContent.BuffType<RebornBuff>();
            if (player.HasBuff(rebornBuff))
            {
                player.ClearBuff(rebornBuff);
                CombatText.NewText(player.getRect(), Color.LightBlue, "Monster Reborn protected your card!");
                return false;
            }
            return true;
        }
    }
    public class RebornBuff : ModBuff
    {
        public override string Texture => "NaturiumMod/Assets/Items/Cards/LOB/RebornBuff";
        public override void SetStaticDefaults()
        {
            Main.buffNoTimeDisplay[Type] = true;
            Main.debuff[Type] = false;
        }
    }

}