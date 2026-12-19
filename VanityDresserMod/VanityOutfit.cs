using System.Runtime.CompilerServices;
using Newtonsoft.Json;

namespace VanityDresser;

[JsonObject]
internal class VanityOutfit
{
    internal VanityOutfit()
    {
    }
    
    internal VanityOutfit(EquipSyncStruct vanityStruct, 
        PlayerAppearanceStruct appearanceStruct, 
        bool saveDye = true, 
        Slots? saveHbDye = null)
    {
        if (VanityDresser.InvertEmptyHidden.Value)
        {
            Helm = appearanceStruct._hideVanityHelm 
                ? string.Empty : string.IsNullOrEmpty(vanityStruct._helmTag) 
                    ? null : vanityStruct._helmTag;
            Chest = appearanceStruct._hideVanityChest 
                ? string.Empty : string.IsNullOrEmpty(vanityStruct._chestTag) 
                    ? null : vanityStruct._chestTag;
            Leggings = appearanceStruct._hideVanityLeggings 
                ? string.Empty : string.IsNullOrEmpty(vanityStruct._leggingTag) 
                    ? null : vanityStruct._leggingTag;
            Cape = appearanceStruct._hideVanityCape 
                ? string.Empty : string.IsNullOrEmpty(vanityStruct._capeTag) 
                    ? null : vanityStruct._capeTag;
            Shield = string.IsNullOrEmpty(vanityStruct._shieldTag) ? null : vanityStruct._shieldTag;
        }
        else
        {
            Helm = appearanceStruct._hideVanityHelm ? null : vanityStruct._helmTag ?? string.Empty;
            Chest = appearanceStruct._hideVanityChest ? null : vanityStruct._chestTag ?? string.Empty;
            Leggings = appearanceStruct._hideVanityLeggings ? null : vanityStruct._leggingTag ?? string.Empty;
            Cape = appearanceStruct._hideVanityCape ? null : vanityStruct._capeTag ?? string.Empty;
            Shield = vanityStruct._shieldTag ?? string.Empty;
        }

        Dye = saveDye
              && appearanceStruct._dyeIndex < GameManager._current._statLogics._armorDyes.Length
              && appearanceStruct._dyeIndex >= 0
            ? GameManager._current._statLogics._armorDyes[appearanceStruct._dyeIndex]._itemName ?? string.Empty
            : string.Empty;
        
        if (VanityDresser.HomebreweryPresent)
        {
            GetHomebrewerySlotDyeInfo(saveHbDye ?? (saveDye ? Slots.Helm | Slots.Chest | Slots.Leggings | Slots.Cape : 0));
        }
    }

    [MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
    private void GetHomebrewerySlotDyeInfo(Slots flags)
    {
        if ((flags & Slots.Helm) != 0)
        {
            HelmDye = new HomebrewerySlotDye(Slots.Helm);
        }
        if ((flags & Slots.Chest) != 0)
        {
            ChestDye = new HomebrewerySlotDye(Slots.Chest);
        }
        if ((flags & Slots.Leggings) != 0)
        {
            LeggingsDye = new HomebrewerySlotDye(Slots.Leggings);
        }
        if ((flags & Slots.Cape) != 0)
        {
            CapeDye = new HomebrewerySlotDye(Slots.Cape);
        }
    }

    internal void UpdateToHomebreweryV5()
    {
        Helm = Helm?.Replace("#HB#", string.Empty).Replace('`', '-');
        Chest = Chest?.Replace("#HB#", string.Empty).Replace('`', '-');
        Leggings = Leggings?.Replace("#HB#", string.Empty).Replace('`', '-');
        Cape = Cape?.Replace("#HB#", string.Empty).Replace('`', '-');
        Shield = Shield?.Replace("#HB#", string.Empty).Replace('`', '-');
        Dye = Dye?.Replace("#HB#", string.Empty).Replace('`', '-');
    }

    [JsonProperty] internal string? Helm = string.Empty;
    [JsonProperty] internal string? Chest = string.Empty;
    [JsonProperty] internal string? Leggings = string.Empty;
    [JsonProperty] internal string? Cape = string.Empty;
    [JsonProperty] internal string? Shield = string.Empty;
    [JsonProperty] internal string? Dye = string.Empty;
    [JsonProperty] internal HomebrewerySlotDye? HelmDye;
    [JsonProperty] internal HomebrewerySlotDye? ChestDye;
    [JsonProperty] internal HomebrewerySlotDye? LeggingsDye;
    [JsonProperty] internal HomebrewerySlotDye? CapeDye;
}