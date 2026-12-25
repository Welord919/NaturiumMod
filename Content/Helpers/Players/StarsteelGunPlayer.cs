using Terraria.ModLoader;

namespace NaturiumMod.Content.Helpers;

public class StarsteelGunPlayer : ModPlayer
{
    private const int CooldownTimeTicks = 120;
    private const int ShotsPerBurst = 5;
    private int _TicksUntilUsable = 0;
    private int _ShotsFired = 0;

    public bool IsReadyToFire =>
        _TicksUntilUsable == 0;

    public void RecordBurstShot()
    {
        if (++_ShotsFired >= ShotsPerBurst)
        {
            _TicksUntilUsable = CooldownTimeTicks;
            _ShotsFired = 0;
        }
    }

    public override void ResetEffects()
    {
        if (!IsReadyToFire)
        {
            _TicksUntilUsable--;
        }
    }
}