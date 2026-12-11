
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace NaturiumMod.Content.Cards.Crafted
{
    public class Drillago : BaseCardCrafted
    {
        public override string Texture => "NaturiumMod/Assets/Items/Cards/Drillago";
        public override string CardSubtype => "Machine";
        public override string CardAttribute => "Dark";
        public override void SetDefaults()
        {
            base.SetDefaults();
        }

        public override bool? UseItem(Player player)
        {
            player.AddBuff(
                ModContent.BuffType<DrillagoBuff>(),
                4 * 60 * 60
            );

            return true;
        }
    }

    public class DrillagoBuff : ModBuff
    {
        public override string Texture => "NaturiumMod/Assets/BuffsDebuffs/Positive";

        public override void SetStaticDefaults()
        {
            Main.buffNoSave[Type] = true;
        }

        public override void Update(Player player, ref int buffIndex)
        {
            // Lower pickSpeed means faster mining.
            player.pickSpeed -= 0.25f;

            // Increase attack speed for all damage classes.
            player.GetAttackSpeed(DamageClass.Generic) += 0.10f;
        }
    }
}
