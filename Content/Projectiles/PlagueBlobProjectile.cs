using Terraria.ID;
using Terraria.ModLoader;

namespace NaturiumMod.Content.Projectiles;

public class PlagueBlobProjectile : ModProjectile
{
    public override string Texture =>
        "NaturiumMod/Assets/Projectiles/PlagueBlobProj";

    public override void SetDefaults()
    {
        Projectile.Size = new(20, 20);
        Projectile.aiStyle = ProjAIStyleID.Arrow;

        Projectile.friendly = false;
        Projectile.hostile = true;
        Projectile.ArmorPenetration = 2;

        Projectile.penetrate = 1;
        Projectile.timeLeft = 200;

        Projectile.ignoreWater = true;
        Projectile.tileCollide = true;

        Projectile.extraUpdates = 1;
    }
}