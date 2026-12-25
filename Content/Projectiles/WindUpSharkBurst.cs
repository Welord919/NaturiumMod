using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace NaturiumMod.Content.Projectiles;

public class WindUpSharkBurst : ModProjectile
{
    private int _ShotCount = 0;
    public override string Texture =>
        "NaturiumMod/Assets/Projectiles/Blank";

    public override void SetDefaults()
    {
        Projectile.width = 1;
        Projectile.height = 1;
        Projectile.timeLeft = 40;
        Projectile.penetrate = -1;
        Projectile.tileCollide = false;
        Projectile.hide = true;
    }

    public override void AI()
    {
        if (Projectile.owner != Main.myPlayer)
        {
            return;
        }
        
        if (Projectile.ai[0] % 10 == 0 && _ShotCount < 3)
        {
            _ShotCount++;

            Player player = Main.player[Projectile.owner];
            Vector2 shotDirection = (Main.MouseWorld - player.Center).SafeNormalize(new(player.direction, 0f));
            Projectile.NewProjectile(
                Projectile.GetSource_FromThis(),
                player.Center,
                shotDirection * 12f,
                ModContent.ProjectileType<SharkFinProjectile>(),
                Projectile.damage,
                Projectile.knockBack,
                player.whoAmI
            );

            SoundEngine.PlaySound(SoundID.Item40, player.Center);
        }

        Projectile.ai[0]++;
    }
}
