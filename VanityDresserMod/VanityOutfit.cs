using Newtonsoft.Json;

namespace VanityDresser;

[JsonObject]
internal class VanityOutfit
{
    internal VanityOutfit()
    {
    }
    
    internal VanityOutfit(EquipSyncStruct vanityStruct, PlayerAppearanceStruct hiddenSlots)
    {
        if (VanityDresser.InvertEmptyHidden.Value)
        {
            Helm = hiddenSlots._hideVanityHelm 
                ? string.Empty : string.IsNullOrEmpty(vanityStruct._helmTag) 
                    ? null : vanityStruct._helmTag;
            Chest = hiddenSlots._hideVanityChest 
                ? string.Empty : string.IsNullOrEmpty(vanityStruct._chestTag) 
                    ? null : vanityStruct._chestTag;
            Leggings = hiddenSlots._hideVanityLeggings 
                ? string.Empty : string.IsNullOrEmpty(vanityStruct._leggingTag) 
                    ? null : vanityStruct._leggingTag;
            Cape = hiddenSlots._hideVanityCape 
                ? string.Empty : string.IsNullOrEmpty(vanityStruct._capeTag) 
                    ? null : vanityStruct._capeTag;
            Shield = string.IsNullOrEmpty(vanityStruct._shieldTag) ? null : vanityStruct._shieldTag;
        }
        else
        {
            Helm = hiddenSlots._hideVanityHelm ? null : vanityStruct._helmTag ?? string.Empty;
            Chest = hiddenSlots._hideVanityChest ? null : vanityStruct._chestTag ?? string.Empty;
            Leggings = hiddenSlots._hideVanityLeggings ? null : vanityStruct._leggingTag ?? string.Empty;
            Cape = hiddenSlots._hideVanityCape ? null : vanityStruct._capeTag ?? string.Empty;
            Shield = vanityStruct._shieldTag ?? string.Empty;
        }
    }
    
    [JsonProperty] internal string? Helm = string.Empty;
    [JsonProperty] internal string? Chest = string.Empty;
    [JsonProperty] internal string? Leggings = string.Empty;
    [JsonProperty] internal string? Cape = string.Empty;
    [JsonProperty] internal string? Shield = string.Empty;
}