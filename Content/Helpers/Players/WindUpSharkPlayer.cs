using Terraria.ModLoader;

namespace NaturiumMod.Content.Helpers;

public class WindUpSharkPlayer : ModPlayer
{
    private const int FullShotChargeTicks = 60;
    private const int MinimumShotChargeTicks = 10;

    public bool IsFullyCharged { get; private set; } = false;
    public bool IsPartiallyCharged { get; private set; } = false;
    private int _TicksUntilFullCharge = FullShotChargeTicks;

    /// <summary>Charges weapon by 1 tick and sets charge status.</summary>
    /// <returns>Returns true on the tick where weapon reaches full charge.</returns>
    public bool Charge()
    {
        if (IsFullyCharged)
        {
            return false;
        }

        if (--_TicksUntilFullCharge == 0)
        {
            IsFullyCharged = true;
            return true;
        }

        if (FullShotChargeTicks - _TicksUntilFullCharge >= MinimumShotChargeTicks)
        {
            IsPartiallyCharged = true;
        }

        return false;
    }

    public void ResetCharge()
    {
        IsFullyCharged = false;
        IsPartiallyCharged = false;
        _TicksUntilFullCharge = FullShotChargeTicks;
    }
}