using NaturiumMod.Content.Cards;
using NaturiumMod.Content.Cards.Systems;
using Terraria;
using Terraria.ID;

public class SkullServant : BaseCardRare, IMillenniumEyeWeaponDropCard


{
    float IMillenniumEyeWeaponDropCard.MillenniumEyeDropChance
    => 0.20f;

    bool IMillenniumEyeWeaponDropCard.CanDropFromMillenniumEye(NPC npc)
    {
        return npc.type == NPCID.Skeleton
            || npc.type == NPCID.HeadacheSkeleton
            || npc.type == NPCID.UndeadMiner
            || npc.type == NPCID.SkeletonArcher
            || npc.type == NPCID.AngryBones
            || npc.type == NPCID.AngryBonesBig
            || npc.type == NPCID.AngryBonesBigHelmet
            || npc.type == NPCID.AngryBonesBigMuscle
            || npc.type == NPCID.DungeonSlime
            || npc.type == NPCID.CursedSkull
            || npc.type == NPCID.DarkCaster
            || npc.type == NPCID.ArmoredSkeleton;
    }

    public override string Texture => "NaturiumMod/Assets/Items/Cards/LOB/NoEffects/SkullServant";


    public override string CardSubtype => "Zombie";


    public override string CardAttribute => "Dark";


}