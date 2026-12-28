using System.Runtime.CompilerServices;
using BepInEx;
using Homebrewery;
using Homebrewery.Code.Component;
using Homebrewery.Code.Enums;
using Fastenshtein;

namespace VanityDresser;

internal static class StorageHelper
{
    internal const StringComparison DefaultStringComparison = StringComparison.OrdinalIgnoreCase;
    internal static readonly StringComparer Comparer = StringComparer.FromComparison(DefaultStringComparison);

    //Paths
    
    internal static string OutfitDataDirectory => 
        Path.Combine(Path.GetDirectoryName(Paths.ExecutablePath)!, 
            "ATLYSS_Data", 
            "profileCollections", 
            "Vanity_Dresser");
    
    internal static string OutfitDataFile => 
        Path.Combine(OutfitDataDirectory, 
            "outfitData.json");

    //Error reporting
    
    private static string _successDebug(string slot, string? value) =>
        $"Equipped \"{value ?? string.Empty}\" to {slot} slot.";
    private static string _failureDebug(string slot, string? value) =>
        $"{slot} item \"{value ?? string.Empty}\" either not found or already equipped.";

    //Default Wardrobe
    
    private static string GetCurrentCharacterSlot => 
        (ProfileDataManager._current.SelectedFileIndex+1).ToString();
    private static string GetCurrentCharacterName =>
        Player._mainPlayer._nickname;
    private static string GetCurrentCharacterRace =>
        Player._mainPlayer._pVisual._playerAppearanceStruct._setRaceTag;
    private static string GetCurrentCharacterClass => Player._mainPlayer._pStats._syncClass == string.Empty
        ? GameManager._current._statLogics._emptyClassName
        : Player._mainPlayer._pStats._syncClassTier > 0
        ? Player._mainPlayer._pStats._class._playerClassTiers[Player._mainPlayer._pStats._syncClassTier-1]._classTierName
        : Player._mainPlayer._pStats._class._className;
    internal static string GetDefaultWardrobe => VanityDresser.DefaultWardrobeOverride.Value switch
    {
        DefaultWardrobeOverrides.Class => GetCurrentCharacterClass,
        DefaultWardrobeOverrides.Name => GetCurrentCharacterName,
        DefaultWardrobeOverrides.Race => GetCurrentCharacterRace,
        DefaultWardrobeOverrides.Slot => GetCurrentCharacterSlot,
        _ => VanityDresser.DefaultWardrobe.Value
    };

    //Utility
    
    internal static List<string> GetNearestMatches(string name, List<string> names, StringComparison comparison)
    {
        if (name.Length < VanityDresser.NearestMatchTrigger.Value)
        {
            return [];
        }
        
        names.Sort(StringComparer.FromComparison(comparison));
        
        var matches = (from n in names.Where(n => n.Contains(name, comparison)) 
            orderby n.Length 
            select n).ToList();
        if (matches.Count > 0)
        {
            return matches;
        }

        List<Tuple<int, string>> leven = [];
        foreach (var n in names)
        {
            var dist = AutoCompleteLevenshtein.Distance(name, n);
            VanityDresser.Log.LogDebug($"LevenshteinDistance: {name} -> {n} = {dist}");
            if (dist > VanityDresser.MaxEditDistance.Value)
            {
                continue;
            }
            leven.Add(new Tuple<int, string>(dist, n));
        }
        
        return (from n in leven orderby n.Item1 select n.Item2).ToList();
    }
    
    //match is ref instead of out because we want to leave the value as-is on failure
    internal static bool NearestMatch(string name, List<string> names, ref string match, 
        StringComparison comparison = DefaultStringComparison)
    {
        var cache = GetNearestMatches(name, names, comparison).FirstOrDefault();
        if (cache == null)
        {
            return false;
        }

        match = cache;
        return true;
    }
    
    internal static void UpdateVanity(VanityOutfit vanityData)
    {
        //Get & set the object by name for each slot
        //If a name isn't found (such as being empty) or results in an object that matches
        //the already set vanity item, no changes are made to that slot
        //If a name is null, the slot is unset
        ScriptableEquipment? item;

        if (vanityData.Helm != null)
        {
            item = (ScriptableEquipment)(GameManager._current.Locate_Item(vanityData.Helm));
            if (item && item != Player._mainPlayer._pEquipment._equips[nameof(Slots.Helm)]._vanityEquip)
            {
                Player._mainPlayer._pEquipment._equips[nameof(Slots.Helm)]._vanityEquip = item;
                VanityDresser.Log.LogDebug(_successDebug(nameof(Slots.Helm), vanityData.Helm));
            }
            else
            {
                VanityDresser.Log.LogDebug(_failureDebug(nameof(Slots.Helm), vanityData.Helm));
            }
        }
        else
        {
            Player._mainPlayer._pEquipment._equips[nameof(Slots.Helm)]._vanityEquip = null;
            VanityDresser.Log.LogDebug(_successDebug(nameof(Slots.Helm), vanityData.Helm));
        }

        if (vanityData.Chest != null)
        {
            item = (ScriptableEquipment)(GameManager._current.Locate_Item(vanityData.Chest));
            if (item && item != Player._mainPlayer._pEquipment._equips[nameof(Slots.Chest)]._vanityEquip)
            {
                Player._mainPlayer._pEquipment._equips[nameof(Slots.Chest)]._vanityEquip = item;
                VanityDresser.Log.LogDebug(_successDebug(nameof(Slots.Chest), vanityData.Chest));
            }
            else
            {
                VanityDresser.Log.LogDebug(_failureDebug(nameof(Slots.Chest), vanityData.Chest));
            }
        }
        else
        {
            Player._mainPlayer._pEquipment._equips[nameof(Slots.Chest)]._vanityEquip = null;
            VanityDresser.Log.LogDebug(_successDebug(nameof(Slots.Chest), vanityData.Chest));
        }

        if (vanityData.Leggings != null)
        {
            item = (ScriptableEquipment)(GameManager._current.Locate_Item(vanityData.Leggings));
            if (item && item != Player._mainPlayer._pEquipment._equips[nameof(Slots.Leggings)]._vanityEquip)
            {
                Player._mainPlayer._pEquipment._equips[nameof(Slots.Leggings)]._vanityEquip = item;
                VanityDresser.Log.LogDebug(_successDebug(nameof(Slots.Leggings), vanityData.Leggings));
            }
            else
            {
                VanityDresser.Log.LogDebug(_failureDebug(nameof(Slots.Leggings), vanityData.Leggings));
            }
        }
        else
        {
            Player._mainPlayer._pEquipment._equips[nameof(Slots.Leggings)]._vanityEquip = null;
            VanityDresser.Log.LogDebug(_successDebug(nameof(Slots.Leggings), vanityData.Leggings));
        }

        if (vanityData.Cape != null)
        {
            item = (ScriptableEquipment)(GameManager._current.Locate_Item(vanityData.Cape));
            if (item && item != Player._mainPlayer._pEquipment._equips[nameof(Slots.Cape)]._vanityEquip)
            {
                Player._mainPlayer._pEquipment._equips[nameof(Slots.Cape)]._vanityEquip = item;
                VanityDresser.Log.LogDebug(_successDebug(nameof(Slots.Cape), vanityData.Cape));
            }
            else
            {
                VanityDresser.Log.LogDebug(_failureDebug(nameof(Slots.Cape), vanityData.Cape));
            }
        }
        else
        {
            Player._mainPlayer._pEquipment._equips[nameof(Slots.Cape)]._vanityEquip = null;
            VanityDresser.Log.LogDebug(_successDebug(nameof(Slots.Cape), vanityData.Cape));
        }

        if (vanityData.Shield != null)
        {
            item = (ScriptableEquipment)(GameManager._current.Locate_Item(vanityData.Shield));
            if (item && item != Player._mainPlayer._pEquipment._equips[nameof(Slots.Shield)]._vanityEquip)
            {
                Player._mainPlayer._pEquipment._equips[nameof(Slots.Shield)]._vanityEquip = item;
                VanityDresser.Log.LogDebug(_successDebug(nameof(Slots.Shield), vanityData.Shield));
            }
            else
            {
                VanityDresser.Log.LogDebug(_failureDebug(nameof(Slots.Shield), vanityData.Shield));
            }
        }
        else
        {
            Player._mainPlayer._pEquipment._equips[nameof(Slots.Shield)]._vanityEquip = null;
            VanityDresser.Log.LogDebug(_successDebug(nameof(Slots.Shield), vanityData.Shield));
        }
        
        //Apply dye
        var dye = (ScriptableArmorDye)(GameManager._current.Locate_Item(vanityData.Dye));
        if (dye)
        {
            VanityDresser.Log.LogDebug($"Applying {dye._itemName}...");
            //Applies the dye
            dye.Use_Consumable(Player._mainPlayer._statusEntity);
            //Syncs usage as client
            Player._mainPlayer._pInventory.Cmd_UseConsumable(new ItemData{_itemName = vanityData.Dye});
        }
        
        //Apply HB dye slots
        if (VanityDresser.HomebreweryPresent)
        {
            VanityDresser.Log.LogDebug("Applying HB dye slots...");
            ApplyHomebreweryDyeInfo(vanityData);
        }
        
        //This updates the inventory icons if you were looking at them
        //Not needed if the inventory isn't open but also not harmful either
        VanityDresser.Log.LogDebug("Refreshing inventory icons...");
        TabMenu._current._itemCell.Refresh_EquipCells();
        //Performs the most important part:  S P A R K L E S
        VanityDresser.Log.LogDebug("Creating sparkles...");
        Player._mainPlayer._pEquipment._pVisual.Cmd_VanitySparkleEffect();
        //Syncs the changed vanity struct with other players
        VanityDresser.Log.LogDebug("Syncing vanity struct...");
        Player._mainPlayer._pEquipment.Init_SendVanityStruct();
        
        VanityDresser.Log.LogDebug("UpdateVanity done!");
    }

    [MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
    private static void ApplyHomebreweryDyeInfo(VanityOutfit vanityData)
    {
        var anySlotDyed = false;
        if (vanityData.HelmDye != null)
        {
            CharDisplayManager._local.SetSlotDye(FolderType.Helm, 
                vanityData.HelmDye.DyeInfo 
                ?? Player._mainPlayer._pVisual._playerRaceModel._equipDisplay._setArmorDye._dyeParams);
            anySlotDyed = true;
        }
        if (vanityData.ChestDye != null)
        {
            CharDisplayManager._local.SetSlotDye(FolderType.Chestpiece, 
                vanityData.ChestDye.DyeInfo 
                ?? Player._mainPlayer._pVisual._playerRaceModel._equipDisplay._setArmorDye._dyeParams);
            anySlotDyed = true;
        }
        if (vanityData.LeggingsDye != null)
        {
            CharDisplayManager._local.SetSlotDye(FolderType.Leggings, 
                vanityData.LeggingsDye.DyeInfo 
                ?? Player._mainPlayer._pVisual._playerRaceModel._equipDisplay._setArmorDye._dyeParams);
            anySlotDyed = true;
        }
        if (vanityData.CapeDye != null)
        {
            CharDisplayManager._local.SetSlotDye(FolderType.Cape, 
                vanityData.CapeDye.DyeInfo 
                ?? Player._mainPlayer._pVisual._playerRaceModel._equipDisplay._setArmorDye._dyeParams);
            anySlotDyed = true;
        }
        if(anySlotDyed)
        {
            CT.AllDyesOut();
        }
    }
}