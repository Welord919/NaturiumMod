using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace NaturiumMod.Content.Cards.LOB
{
    public class SilverFang : BaseCardCommon
    {
        public override string Texture => "NaturiumMod/Assets/Items/Cards/LOB/Silverfang";
        public override string CardSubtype => "Beast";
        public override string CardAttribute => "Earth";

        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.damage = 2;
            Item.UseSound = SoundID.Roar;
            Item.knockBack = 7f;
            Item.shoot = ModContent.ProjectileType<SilverFangShout>();
            Item.shootSpeed = 0f;
        }

        public override bool? UseItem(Player player)
        {
            player.AddBuff(ModContent.BuffType<SummoningSickness>(), 180);

            int proj = Projectile.NewProjectile(
                player.GetSource_ItemUse(Item),
                player.Center,
                Vector2.Zero,
                ModContent.ProjectileType<SilverFangShout>(),
                Item.damage,
                Item.knockBack,
                player.whoAmI
            );
            Main.projectile[proj].ai[1] = Item.knockBack;
            return true;
        }
        public override bool CanUseItem(Player player)
        {
            if (player.HasBuff(ModContent.BuffType<SummoningSickness>()))
            {
                return false;
            }
            return base.CanUseItem(player);
        }
    }
    // ============================================================
    //  SHOUT PROJECTILE — Expanding Knockback Wave
    // ============================================================
    public class SilverFangShout : ModProjectile
    {
        public override string Texture => "NaturiumMod/Assets/Projectiles/Blank";

        public override void SetDefaults()
        {
            Projectile.width = 10;
            Projectile.height = 10;
            Projectile.timeLeft = 20;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.ignoreWater = true;
        }
        public override void AI()
        {
            float radius = Projectile.ai[0] += 20f;
            float kb = Projectile.ai[1]; // <-- stored knockback

            for (int i = 0; i < 20; i++)
            {
                Vector2 offset = Main.rand.NextVector2Circular(radius, radius);
                Dust.NewDustPerfect(Projectile.Center + offset, DustID.Smoke, Vector2.Zero, 150, Color.White, 1.2f);
            }

            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC npc = Main.npc[i];

                if (!npc.active || npc.friendly || npc.dontTakeDamage)
                    continue;

                if (Vector2.Distance(Projectile.Center, npc.Center) <= radius)
                {
                    int direction = npc.Center.X < Projectile.Center.X ? -1 : 1;

                    // Apply damage + base-game knockback
                    npc.SimpleStrikeNPC(Projectile.damage, direction);

                    // Apply knockback manually (vanilla formula)
                    npc.velocity.X += direction * kb * npc.knockBackResist;
                }
            }
        }

    }
}