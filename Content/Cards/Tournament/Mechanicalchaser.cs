using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace NaturiumMod.Content.Cards.Tournament
{
    public class MechanicalChaser : BaseCardUltra
    {
        public override string Texture =>
            "NaturiumMod/Assets/Items/Cards/TournamentPacks/Mechanicalchaser";

        public override string CardSubtype => "Machine";
        public override string CardAttribute => "Earth";
        public override void SetDefaults()
        {
            base.SetDefaults();

            Item.buffType = ModContent.BuffType<MechanicalChaserBuff>();
            Item.buffTime = 60 * 60 * 3;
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

    public class MechanicalChaserBuff : ModBuff
    {
        public override string Texture =>
            "NaturiumMod/Assets/Items/Cards/TournamentPacks/MechanicalchaserBuff";
        public override void SetStaticDefaults()
        {
            Main.buffNoTimeDisplay[Type] = false;
            Main.debuff[Type] = false;
        }

        public override void Update(Player player, ref int buffIndex)
        {
            player.GetDamage(DamageClass.Generic).Flat += 5f;
        }
    }
}