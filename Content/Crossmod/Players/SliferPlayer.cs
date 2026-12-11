
using System;

using Terraria;
using Terraria.ModLoader;

namespace NaturiumMod.Content.Crossmod.Players
{
    public class SliferKillSpeedPlayer : ModPlayer
    {
        private const int MaximumStacks = 5;
        private const int StackDuration = 5 * 60;

        public int SliferSpeedStacks { get; private set; }
        public int SliferSpeedTimer { get; private set; }

        /// <summary>
        /// Called when the player kills an enemy with Slifer's beam.
        /// Each kill adds 5% movement speed, up to 25%.
        /// </summary>
        public void RegisterSliferKill()
        {
            SliferSpeedStacks = Math.Min(
                SliferSpeedStacks + 1,
                MaximumStacks
            );

            // Refresh the duration with every new kill.
            SliferSpeedTimer = StackDuration;
        }

        public override void PostUpdateEquips()
        {
            if (SliferSpeedStacks <= 0 || SliferSpeedTimer <= 0)
                return;

            // One stack = +5% movement speed.
            // Five stacks = +25% movement speed.
            Player.moveSpeed += 0.05f * SliferSpeedStacks;
        }

        public override void PostUpdate()
        {
            if (SliferSpeedTimer <= 0)
                return;

            SliferSpeedTimer--;

            if (SliferSpeedTimer <= 0)
            {
                SliferSpeedTimer = 0;
                SliferSpeedStacks = 0;
            }
        }

        public override void UpdateDead()
        {
            // The kill momentum is lost on death.
            SliferSpeedStacks = 0;
            SliferSpeedTimer = 0;
        }
    }
}
