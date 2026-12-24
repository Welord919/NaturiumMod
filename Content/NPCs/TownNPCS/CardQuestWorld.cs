using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace NaturiumMod.Content.NPCs.TownNPCS;

public class CardQuestWorld : ModSystem
{
    public static int questStage = 0;
    public static bool hasPSA10 = false;
    public static int totalCardDamageKills = 0;

    public override void SaveWorldData(TagCompound tag)
    {
        tag["questStage"] = questStage;
        tag["totalCardDamageKills"] = totalCardDamageKills;
    }

    public override void LoadWorldData(TagCompound tag)
    {
        questStage = tag.GetInt("questStage");
        totalCardDamageKills = tag.GetInt("totalCardDamageKills");
    }
}