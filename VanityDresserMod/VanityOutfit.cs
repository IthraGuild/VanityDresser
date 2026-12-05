using Newtonsoft.Json;

namespace VanityDresserMod;

[JsonObject]
internal class VanityOutfit
{
    internal VanityOutfit()
    {
    }
    
    internal VanityOutfit(EquipSyncStruct vanityStruct)
    {
        Helm = vanityStruct._helmTag;
        Chest = vanityStruct._chestTag;
        Leggings = vanityStruct._leggingTag;
        Cape = vanityStruct._capeTag;
        Shield = vanityStruct._shieldTag;
    }
    
    [JsonProperty] internal string Helm = string.Empty;
    [JsonProperty] internal string Chest = string.Empty;
    [JsonProperty] internal string Leggings = string.Empty;
    [JsonProperty] internal string Cape = string.Empty;
    [JsonProperty] internal string Shield = string.Empty;
}