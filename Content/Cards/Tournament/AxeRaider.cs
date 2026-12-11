using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace NaturiumMod.Content.Cards.Tournament
{
    public class AxeRaider : BaseCardSuper
    {
        public override string Texture => "NaturiumMod/Assets/Items/Cards/TournamentPacks/AxeRaider";
        public override string CardSubtype => "Warrior";
        public override string CardAttribute => "Earth";

        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.buffType = ModContent.BuffType<AxeRaiderBuff>();
            Item.buffTime = 60 * 60 * 5;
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

    public class AxeRaiderBuff : ModBuff
    {
        public override string Texture => "NaturiumMod/Assets/Items/Cards/TournamentPacks/AxeRaiderBuff";
        public override void SetStaticDefaults()
        {
            Main.buffNoTimeDisplay[Type] = false;
            Main.debuff[Type] = false;
        }

        public override void Update(Player player, ref int buffIndex)
        {
            player.GetDamage(DamageClass.Melee) += 0.10f;
            player.GetAttackSpeed(DamageClass.Melee) += 0.10f;
        }
    }
}