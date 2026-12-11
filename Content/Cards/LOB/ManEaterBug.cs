using Terraria;
using Terraria.ModLoader;

namespace NaturiumMod.Content.Cards.LOB
{
    // ============================
    //  MAN-EATER BUG ITEM
    // ============================
    public class ManEaterBug : BaseCardRare
    {
        public override string Texture => "NaturiumMod/Assets/Items/Cards/LOB/ManEaterBug";
        public override string CardSubtype => "Bug";
        public override string CardAttribute => "Earth";

        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.buffType = ModContent.BuffType<ManEaterBugGuard>();
            Item.buffTime = 60 * 15;
        }
        public override bool? UseItem(Player player)
        {
            player.AddBuff(ModContent.BuffType<SummoningSickness>(), 180);
            return true;
        }
    }
    // ============================
    //  MAN-EATER BUG BUFF
    // ============================
    public class ManEaterBugGuard : ModBuff
    {
        public override string Texture => "NaturiumMod/Assets/Items/Cards/LOB/ManEaterBugBuff";
        public override void SetStaticDefaults()
        {
            Main.buffNoTimeDisplay[Type] = false;
            Main.debuff[Type] = false;
        }

        public override void Update(Player player, ref int buffIndex)
        {
            player.GetModPlayer<BugPlayer>().bugGuardActive = true;
        }
    }

    public class BugPlayer : ModPlayer
    {
        public bool bugGuardActive;

        public override void ResetEffects()
        {
            bugGuardActive = false;
        }

        public override void PostHurt(Player.HurtInfo info)
        {
            if (!bugGuardActive)
                return;

            // Undo the damage AFTER the hit fully resolves
            Player.statLife += info.Damage;
            if (Player.statLife > Player.statLifeMax2)
                Player.statLife = Player.statLifeMax2;

            int reflectDamage = (int)(info.Damage * 1.5);

            NPC attackerNPC = null;

            // NPC melee
            int npcIndex = info.DamageSource.SourceNPCIndex;
            if (npcIndex >= 0 && npcIndex < Main.maxNPCs)
            {
                NPC npc = Main.npc[npcIndex];
                if (npc != null && npc.active)
                    attackerNPC = npc;
            }

            // NPC projectile
            int projIndex = info.DamageSource.SourceProjectileLocalIndex;
            if (attackerNPC == null && projIndex >= 0 && projIndex < Main.maxProjectiles)
            {
                Projectile proj = Main.projectile[projIndex];
                if (proj != null && proj.active && proj.owner >= 0 && proj.owner < Main.maxNPCs)
                {
                    NPC owner = Main.npc[proj.owner];
                    if (owner != null && owner.active)
                        attackerNPC = owner;
                }
            }

            if (attackerNPC != null)
                attackerNPC.SimpleStrikeNPC(reflectDamage, 0);

            Player.ClearBuff(ModContent.BuffType<ManEaterBugGuard>());
            bugGuardActive = false;
        }

    }
}