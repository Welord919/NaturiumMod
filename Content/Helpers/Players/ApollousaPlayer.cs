using Microsoft.Xna.Framework;
using NaturiumMod.Content.Items.Weapons.Ranged;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace NaturiumMod.Content.Helpers;

public class ApollousaPlayer : ModPlayer
{
  private const int FixedCooldownTicks = 64;

  private bool prevRight;
  private int rightClickCooldown; // ticks remaining until next allowed right-click shot

  public override void PostUpdate()
  {
    // Only run for the local player (input is local)
    if (Player.whoAmI != Main.myPlayer)
    {
      prevRight = Main.mouseRight;
      return;
    }

    // Decrement cooldown if active
    if (rightClickCooldown > 0)
    {
      rightClickCooldown--;
    }

    // Check if player is holding the ApollousaBow
    int heldItemTypeId = Player.HeldItem.type;
    int apollousaType = ModContent.ItemType<ApollousaBow>();

    if (heldItemTypeId != apollousaType)
    {
      prevRight = Main.mouseRight;
      return;
    }

    // Detect a new right-click press (edge detection)
    bool rightNow = Main.mouseRight && Player.controlUseItem;
    bool pressed = rightNow && !prevRight;

    // Only allow firing if cooldown is zero
    if (pressed && rightClickCooldown == 0)
    {
      // Spawn charged shot
      Vector2 muzzlePos = Player.Center;
      Vector2 dir = Main.MouseWorld - muzzlePos;
      if (dir == Vector2.Zero) dir = new Vector2(Player.direction, 0);
      dir.Normalize();

      float speed = Player.HeldItem.shootSpeed * 1.5f;
      Vector2 projVel = dir * speed;

      Projectile.NewProjectile(
          Player.GetSource_ItemUse(Player.HeldItem),
          muzzlePos,
          projVel,
          ModContent.ProjectileType<Content.Projectiles.Ranged.GoddessJudgementProj>(),
          Player.HeldItem.damage * 3,
          Player.HeldItem.knockBack,
          Player.whoAmI
      );

      // Heavy sound + effects
      SoundEngine.PlaySound(SoundID.Item14, Player.Center);

      for (int i = 0; i < 12; i++)
      {
        Dust dust = Dust.NewDustDirect(muzzlePos - new Vector2(6, 6), 12, 12, DustID.GoldFlame);
        dust.noGravity = true;
        dust.scale = 1.2f + Main.rand.NextFloat(0.2f, 0.6f);
        dust.velocity = dust.velocity.RotatedByRandom(MathHelper.ToRadians(60)) * Main.rand.NextFloat(0.6f, 1.6f);
      }

      for (int i = 0; i < 4; i++)
      {
        Dust dust = Dust.NewDustDirect(muzzlePos, 8, 8, DustID.HallowedTorch);
        dust.noGravity = true;
        dust.scale = 1.6f;
        dust.velocity *= 0.5f;
      }

      // Small recoil
      Player.velocity += -dir * 0.6f;

      // Set cooldown: prefer FixedCooldownTicks if > 0, otherwise use the held item's useTime
      rightClickCooldown = (FixedCooldownTicks > 0) ? FixedCooldownTicks : Player.HeldItem.useTime;
    }

    prevRight = rightNow;
  }
}