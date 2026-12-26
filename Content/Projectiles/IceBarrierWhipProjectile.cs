using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace NaturiumMod.Content.Projectiles;

public class IceBarrierWhipProjectile : ModProjectile
{
  public override string Texture =>
      "NaturiumMod/Assets/Items/IceBarrier/IceBarrierWhipProj";

  public override void SetStaticDefaults()
  {
    ProjectileID.Sets.IsAWhip[Type] = true;
  }

  public override void SetDefaults()
  {
    Projectile.DefaultToWhip();

    Projectile.WhipSettings.Segments = 10;
    Projectile.WhipSettings.RangeMultiplier = 6f;
  }

  public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
  {
    target.AddBuff(BuffID.Frostburn, 180);

    // Ice shard burst.
    for (int i = 0; i < 4; i++)
    {
      Dust.NewDustPerfect(target.Center, DustID.IceTorch, Main.rand.NextVector2Circular(3f, 3f), 150, Color.Cyan, 1.2f);
    }
  }

  private void DrawRedLine(Vector2[] points)
  {
    Texture2D pixel = TextureAssets.MagicPixel.Value;
    Rectangle source = new(0, 0, 1, 1);
    Vector2 origin = new(0.5f, 0.5f);

    for (int i = 0; i < points.Length - 1; i++)
    {
      Vector2 start = points[i];
      Vector2 end = points[i + 1];

      Vector2 difference = end - start;

      float length = difference.Length();

      if (length <= 0.01f)
      {
        continue;
      }

      float rotation = difference.ToRotation() - MathHelper.PiOver2;
      Color color = Lighting.GetColor(start.ToTileCoordinates(), new Color(220, 35, 45));

      Main.EntitySpriteDraw(pixel, (start + end) * 0.5f - Main.screenPosition, source, color, rotation, origin, new Vector2(2.5f, length), SpriteEffects.None, 0);
    }
  }

  private static Vector2[] GetWhipPoints(Projectile projectile)
  {
    List<Vector2> points = [];
    Projectile.FillWhipControlPoints(projectile, points);
    return [.. points];
  }

  public override bool PreDraw(ref Color lightColor)
  {
    Vector2[] pointsArray = GetWhipPoints(Projectile);
    if (pointsArray.Length < 2)
    {
      return false;
    }
    
    DrawRedLine(pointsArray);
    Main.instance.LoadProjectile(Type);

    const int textureWidth = 14;
    Texture2D texture = TextureAssets.Projectile[Type].Value;
    // The texture has the tip at the top and handle at the bottom, so apply vertical flip to texture.
    SpriteEffects flip = SpriteEffects.FlipVertically | (Projectile.spriteDirection < 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally);

    DrawWhipHandle(pointsArray, texture, textureWidth, flip);
    DrawWhipSections(pointsArray, texture, textureWidth, flip);
    DrawWhipTip(pointsArray, texture, textureWidth, flip);

    return false;
  }

  private void DrawWhipHandle(Vector2[] points, Texture2D texture, int textureWidth, SpriteEffects flip)
  {
    Vector2 position = points[0];
    Rectangle source = new(0, 102, textureWidth, 22);
    Vector2 origin = new(7f, 10f);
    float rotation = (points[1] - points[0]).ToRotation() - MathHelper.PiOver2;
    Color color = Lighting.GetColor(points[0].ToTileCoordinates());

    Main.EntitySpriteDraw(texture, position - Main.screenPosition, source, color, rotation, origin, 1f, flip, 0);
  }

  private void DrawWhipSections(Vector2[] points, Texture2D texture, int textureWidth, SpriteEffects flip)
  {
    int chainCount = points.Length - 2;

    for (int chainIndex = 1; chainIndex < points.Length - 1; chainIndex++)
    {
      Rectangle frame = new(0, 76, textureWidth, 26); // Default to closest to handle
      float progress = (chainIndex - 1 + 0.5f) / chainCount;
      if (progress >= 1f / 3f)
      {
        // If progress is less than 2f / 3f, middle section, otherwise tip
        frame = progress < 2f / 3f ? new Rectangle(0, 50, textureWidth, 26) : new Rectangle(0, 24, textureWidth, 26);
      }

      Vector2 element = points[chainIndex];
      Vector2 diff = points[chainIndex + 1] - points[chainIndex];
      float rotation = diff.ToRotation() - MathHelper.PiOver2;
      Color color = Lighting.GetColor(element.ToTileCoordinates());

      // The red joint is centered approximately 13 pixels
      // into each 26-pixel section.
      Vector2 origin = new(7f, 13f);

      Main.EntitySpriteDraw(texture, element - Main.screenPosition, frame, color, rotation, origin, 1f, flip, 0);
    }
  }

  private void DrawWhipTip(Vector2[] points, Texture2D texture, int textureWidth, SpriteEffects flip)
  {
    int last = points.Length - 1;
    Rectangle tipFrame = new(0, 0, textureWidth, 24);
    Vector2 tipOrigin = new(7f, 23f);
    Vector2 tipDirection = points[last] - points[last - 1];
    float tipRotation = tipDirection.ToRotation() - MathHelper.PiOver2;
    Color tipColor = Lighting.GetColor(points[last].ToTileCoordinates());

    Main.EntitySpriteDraw(texture, points[last] - Main.screenPosition, tipFrame, tipColor, tipRotation, tipOrigin, 1f, flip, 0);
  }
}
