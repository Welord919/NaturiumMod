using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace NaturiumMod.Content.Cards.Tournament
{
    public class HerculesB : BaseCardCommon
    {
        public override string Texture => "NaturiumMod/Assets/Items/Cards/TournamentPacks/HerculesB";
        public override string CardSubtype => "Insect";
        public override string CardAttribute => "Earth";

        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.buffType = ModContent.BuffType<HerculesBuff>();
            Item.buffTime = 60 * 60 * 3;
            Item.rare = ItemRarityID.White;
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

    public class HerculesBuff : ModBuff
    {
        public override string Texture => "NaturiumMod/Assets/Items/Cards/TournamentPacks/HerculesBBuff";

        public override void SetStaticDefaults()
        {
            Main.buffNoTimeDisplay[Type] = false;
            Main.debuff[Type] = false;
        }

        public override void Update(Player player, ref int buffIndex)
        {
            player.GetDamage(DamageClass.Generic) += 0.07f;
            player.statDefense += 5;
        }
    }
}