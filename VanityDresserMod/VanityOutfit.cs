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
        HomebrewerySlotDyeState? saveHbDye = null)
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
            GetHomebrewerySlotDyeInfo(saveHbDye ?? new HomebrewerySlotDyeState(saveDye));
        }
    }

    private static bool DyeParamsEqual(ScriptableArmorDye? dye1, HomebrewerySlotDyeInfo? dye2)
    {
        return dye1 != null 
               && dye1._dyeParams != null
               && dye2 != null 
               && dye2.DyeInfo != null
               && dye1._dyeParams._brightness.Equals(dye2.DyeInfo._brightness) 
               && dye1._dyeParams._contrast.Equals(dye2.DyeInfo._contrast) 
               && dye1._dyeParams._hue.Equals(dye2.DyeInfo._hue) 
               && dye1._dyeParams._saturation.Equals(dye2.DyeInfo._saturation);
    }

    private void GetHomebrewerySlotDyeInfo(HomebrewerySlotDyeState flags)
    {
        //Don't save HB info if slot is UnDye while main dye is saved or if dye params match main's
        //Prevents redundant set while cutting down file size
        ScriptableArmorDye? dye = (ScriptableArmorDye)(GameManager._current.Locate_Item(Dye));
        if (flags.Helm == HbDye.Dye 
            || (flags.Helm == HbDye.UnDye && Dye == string.Empty))
        {
            HelmDye = new HomebrewerySlotDyeInfo(Slots.Helm, flags.Helm);
            //Prevent double setting the dye value
            if (DyeParamsEqual(dye, HelmDye))
            {
                HelmDye = null;
            }
        }
        if (flags.Chest == HbDye.Dye
            || (flags.Chest == HbDye.UnDye && Dye == string.Empty))
        {
            ChestDye = new HomebrewerySlotDyeInfo(Slots.Chest, flags.Chest);
            if (DyeParamsEqual(dye, ChestDye))
            {
                ChestDye = null;
            }
        }
        if (flags.Leggings == HbDye.Dye
            || (flags.Leggings == HbDye.UnDye && Dye == string.Empty))
        {
            LeggingsDye = new HomebrewerySlotDyeInfo(Slots.Leggings, flags.Leggings);
            if (DyeParamsEqual(dye, LeggingsDye))
            {
                LeggingsDye = null;
            }
        }
        if (flags.Cape == HbDye.Dye
            || (flags.Cape == HbDye.UnDye && Dye == string.Empty))
        {
            CapeDye = new HomebrewerySlotDyeInfo(Slots.Cape, flags.Cape);
            if (DyeParamsEqual(dye, CapeDye))
            {
                CapeDye = null;
            }
        }
    }

    internal void UpdateToHomebreweryV5()
    {
        Helm = Helm?.Replace("#HB#", string.Empty).Replace('`', '-');
        Chest = Chest?.Replace("#HB#", string.Empty).Replace('`', '-');
        Leggings = Leggings?.Replace("#HB#", string.Empty).Replace('`', '-');
        Cape = Cape?.Replace("#HB#", string.Empty).Replace('`', '-');
        Shield = Shield?.Replace("#HB#", string.Empty).Replace('`', '-');
        Dye = Dye.Replace("#HB#", string.Empty).Replace('`', '-');
    }

    [JsonProperty] internal string? Helm = string.Empty;
    [JsonProperty] internal string? Chest = string.Empty;
    [JsonProperty] internal string? Leggings = string.Empty;
    [JsonProperty] internal string? Cape = string.Empty;
    [JsonProperty] internal string? Shield = string.Empty;
    [JsonProperty] internal string Dye = string.Empty;
    [JsonProperty] internal HomebrewerySlotDyeInfo? HelmDye;
    [JsonProperty] internal HomebrewerySlotDyeInfo? ChestDye;
    [JsonProperty] internal HomebrewerySlotDyeInfo? LeggingsDye;
    [JsonProperty] internal HomebrewerySlotDyeInfo? CapeDye;
}