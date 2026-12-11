using Terraria;
using Terraria.ModLoader;

namespace NaturiumMod.Content.NPCs.MiniBosses
{
    /// <summary>
    /// Tracks Jason's once-per-Blood-Moon spawn restriction.
    /// Solar Eclipses are not restricted by this flag.
    /// </summary>
    public class JasonSpawnSystem : ModSystem
    {
        public bool SpawnedDuringCurrentBloodMoon { get; private set; }

        public void RegisterBloodMoonSpawn()
        {
            SpawnedDuringCurrentBloodMoon = true;
        }

        public override void OnWorldLoad()
        {
            SpawnedDuringCurrentBloodMoon = false;
        }

        public override void OnWorldUnload()
        {
            SpawnedDuringCurrentBloodMoon = false;
        }

        public override void PostUpdateWorld()
        {
            // Reset only after the Blood Moon has ended. This keeps Jason from
            // respawning repeatedly during one Blood Moon, even if he is killed.
            if (!Main.bloodMoon)
                SpawnedDuringCurrentBloodMoon = false;
        }
    }
}
