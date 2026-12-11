using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;

namespace NaturiumMod.Content.Helpers
{
    /// <summary>
    /// Tracks whether an NPC was spawned by another NPC.
    /// Works with vanilla and modded NPCs.
    /// </summary>
    public class NPCSpawnOriginGlobal : GlobalNPC
    {
        public override bool InstancePerEntity => true;

        public bool SpawnedByNPC { get; private set; }

        public override void OnSpawn(NPC npc, IEntitySource source)
        {
            // Reset this flag whenever an NPC spawns into a slot.
            SpawnedByNPC = false;

            // Detect NPCs directly spawned by another NPC,
            // such as boss minions.
            if (source is EntitySource_Parent parent &&
                parent.Entity is NPC)
            {
                SpawnedByNPC = true;
            }
        }
    }
}