using Newtonsoft.Json;

namespace VanityDresser;

[JsonObject]
internal class VanityOutfit
{
    internal VanityOutfit()
    {
    }
    
    internal VanityOutfit(EquipSyncStruct vanityStruct)
    {
        Helm = vanityStruct._helmTag ?? string.Empty;
        Chest = vanityStruct._chestTag ?? string.Empty;
        Leggings = vanityStruct._leggingTag ?? string.Empty;
        Cape = vanityStruct._capeTag ?? string.Empty;
        Shield = vanityStruct._shieldTag ?? string.Empty;
    }
    
    [JsonProperty] internal string? Helm = string.Empty;
    [JsonProperty] internal string? Chest = string.Empty;
    [JsonProperty] internal string? Leggings = string.Empty;
    [JsonProperty] internal string? Cape = string.Empty;
    [JsonProperty] internal string? Shield = string.Empty;
}