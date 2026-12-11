using NaturiumMod.Content.Helpers;
using Terraria;
using Terraria.ModLoader;

namespace NaturiumMod.Content.Cards.LOB
{
    public class FlameManipulator : BaseCardCommon
    {
        public override string Texture => "NaturiumMod/Assets/Items/Cards/LOB/FlameMani";
        public override string CardSubtype => "Spellcaster";
        public override string CardAttribute => "Fire";

        public override void SetDefaults()
        {
            base.SetDefaults();

            Item.buffType = ModContent.BuffType<FireDamageBuff>();
            Item.buffTime = 60 * 40;
        }

        protected override void OnCardUse(Player player)
        {
            player.AddBuff(ModContent.BuffType<SummoningSickness>(), 180);
            player.AddBuff(ModContent.BuffType<FireDamageBuff>(), 60 * 30);
        }

        public override bool CanUseItem(Player player)
        {
            if (player.HasBuff(ModContent.BuffType<SummoningSickness>()))
                return false;

            return base.CanUseItem(player);
        }
    }

    public class FireDamageBuff : ModBuff
    {
        public override string Texture => "NaturiumMod/Assets/Items/Cards/LOB/FireDamageBuff";

        public override void SetStaticDefaults()
        {
            Main.buffNoTimeDisplay[Type] = false;
            Main.debuff[Type] = false;
        }

        public override void Update(Player player, ref int buffIndex)
        {
            var fireDamage = player.GetModPlayer<FireDamagePlayer>();

            fireDamage.FireCardDamage *= 1.1f;
            fireDamage.FireWeaponDamage *= 1.1f;
        }
    }
}