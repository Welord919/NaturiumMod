using NaturiumMod.Content.Helpers;
using Terraria;
using Terraria.ModLoader;

namespace NaturiumMod.Content.Cards.LOB
{
    public class PetiteAngel : BaseCardShortPrint
    {
        public override string Texture => "NaturiumMod/Assets/Items/Cards/LOB/PetiteAngel";
        public override string CardSubtype => "Fairy";
        public override string CardAttribute => "Light";

        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.knockBack = 1f;
            Item.buffType = ModContent.BuffType<PetiteAngelBuff>();
            Item.buffTime = 60 * 40;
        }

        public override bool? UseItem(Player player)
        {
            player.AddBuff(Item.buffType, 60 * 40);
            return true;
        }
    }

    public class PetiteAngelBuff : ModBuff
    {
        public override string Texture => "NaturiumMod/Assets/Items/Cards/LOB/PetiteAngelBuff";

        public override void SetStaticDefaults()
        {
            Main.buffNoTimeDisplay[Type] = false;
            Main.debuff[Type] = false;
        }

        public override void Update(Player player, ref int buffIndex)
        {
            player.GetModPlayer<PetiteAngelPlayer>().petiteAngelActive = true;
        }
    }

    public class PetiteAngelPlayer : ModPlayer
    {
        public bool petiteAngelActive;

        public override void ResetEffects()
        {
            petiteAngelActive = false;
        }

        public override void ModifyWeaponDamage(Item item, ref StatModifier damage)
        {
            if (petiteAngelActive && item.DamageType == ModContent.GetInstance<CardDamage>())
            {
                damage *= 1.05f; // +5% card damage
            }
        }

        public override void ModifyHitNPCWithProj(Projectile proj, NPC target, ref NPC.HitModifiers modifiers)
        {
            if (petiteAngelActive && proj.DamageType == ModContent.GetInstance<CardDamage>())
            {
                modifiers.SourceDamage *= 1.05f; // +5% card projectile damage
            }
        }
    }
}