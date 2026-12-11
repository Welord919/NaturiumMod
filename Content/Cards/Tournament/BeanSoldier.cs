using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace NaturiumMod.Content.Cards.Tournament
{
    public class BeanSoldier : BaseCardCommon
    {
        public override string Texture =>
            "NaturiumMod/Assets/Items/Cards/TournamentPacks/BeanSoldier";

        public override string CardSubtype => "Plant";
        public override string CardAttribute => "Earth";

        public override void SetDefaults()
        {
            base.SetDefaults();

            Item.buffType = ModContent.BuffType<BeanSoldierBuff>();
            Item.buffTime = 60 * 60 * 4;
            Item.rare = ItemRarityID.Blue;
        }

        public override bool CanUseItem(Player player)
        {
            return !player.HasBuff(Item.buffType);
        }

        public override bool? UseItem(Player player)
        {
            return true;
        }
    }

    public class BeanSoldierBuff : ModBuff
    {
        public override string Texture =>
            "NaturiumMod/Assets/Items/Cards/TournamentPacks/BeanSoldierBuff";
        public override void SetStaticDefaults()
        {
            Main.buffNoTimeDisplay[Type] = false;
            Main.debuff[Type] = false;
        }

        public override void Update(Player player, ref int buffIndex)
        {
            player.statDefense += 3;
            player.GetModPlayer<BeanSoldierPlayer>().KnockbackResistance += 0.25f;
        }
    }

    public class BeanSoldierPlayer : ModPlayer
    {
        public float KnockbackResistance;

        public override void ResetEffects()
        {
            KnockbackResistance = 0f;
        }
    }
}