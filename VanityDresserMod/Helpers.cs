namespace VanityDresser;

internal static class Helpers
{
    internal const StringComparison DefaultStringComparison = StringComparison.OrdinalIgnoreCase;
    
    //This struct and the following dictionary are for maintenance
    //If kiseff ever updates the names of slots, I only need to update here to fix everywhere
    private enum Slots
    {
        Helm = 0,
        Chest,
        Leggings,
        Cape,
        Shield
    };
    
    private static readonly Dictionary<Slots, string> Slot = new()
    {
        {Slots.Helm, "Helm"},
        {Slots.Chest, "Chest"},
        {Slots.Leggings, "Leggings"},
        {Slots.Cape, "Cape"},
        {Slots.Shield, "Shield"},
    };

    private static string _successDebug(string slot, string? value) =>
        $"Equipped \"{value ?? string.Empty}\" to {slot} slot.";
    private static string _failureDebug(string slot, string? value) =>
        $"{slot} item \"{value ?? string.Empty}\" either not found or already equipped.";

    //Color coding
    internal const string ClrEnd = "</color>";
    internal const string ClrUsr = "<color=#0ff>"; //Cyan
    internal const string ClrSys = "<color=#ff0>"; //Yellow
    internal const string ClrErr = "<color=#f00>"; //Red
    internal const string ClrWrp = "<color=#088>"; //Teal
    
    internal static string WrapWardrobe(string? wardrobe, string? color1 = ClrUsr, string? color2 = ClrWrp) => 
        wardrobe == null 
            ? string.Empty 
            : $"{color2 ?? string.Empty}[{(color2 == null ? string.Empty : ClrEnd)}" +
              $"{color1 ?? string.Empty}{wardrobe}{(color1 == null ? string.Empty : ClrEnd)}" +
              $"{color2 ?? string.Empty}]{(color2 == null ? string.Empty : ClrEnd)}";


    internal enum DefaultWardrobeOverride
    {
        None,
        Slot,
        Name
    }
    
    internal static string GetCurrentCharacterSlot => 
        (ProfileDataManager._current.SelectedFileIndex+1).ToString();

    internal static string GetCurrentCharacterName =>
        Player._mainPlayer._nickname;

    internal static string GetDefaultWardrobe => VanityDresser.DefaultWardrobeOverride.Value switch
    {
        DefaultWardrobeOverride.Name => GetCurrentCharacterName,
        DefaultWardrobeOverride.Slot => GetCurrentCharacterSlot,
        _ => VanityDresser.DefaultWardrobe.Value
    };

    internal static string OrderOutfitWardrobe(string outfit, 
        string? wardrobe, 
        string? color1 = ClrUsr, 
        string? color2 = ClrWrp) => 
        wardrobe == null ? 
        $"{color1 ?? string.Empty}{outfit}{(color1 == null ? string.Empty : ClrEnd)}" : 
        (VanityDresser.WardrobeFirst.Value
        ? $"{WrapWardrobe(wardrobe, color1, color2)} " +
          $"{color1 ?? string.Empty}{outfit}{(color1 == null ? string.Empty : ClrEnd)}"
        : $"{color1 ?? string.Empty}{outfit}{(color1 == null ? string.Empty : ClrEnd)} " +
          $"{WrapWardrobe(wardrobe, color1, color2)}");

    //match is ref instead of out because we want to leave the value as-is on failure
    internal static bool NearestMatch(string name, List<string> names, ref string match, 
        StringComparison comparison = DefaultStringComparison)
    {
        if (name.Length < 3)
        {
            return false;
        }
        
        var cache = match;
        
        match = (from n in names.Where(n => n.Contains(name, comparison))
                orderby n.Length
                select n)
            .FirstOrDefault();
        if (match is not null)
        {
            return true;
        }

        match = cache;
        return false;
    }
    
    
    internal static void UpdateVanity(VanityOutfit vanityData)
    {
        //Get & set the object by name for each slot
        //If a name isn't found (such as being empty) or results in an object that matches
        //the already set vanity item, no changes are made to that slot
        //If a name is null, the slot is unset
        ScriptableEquipment? item = null;

        if (vanityData.Helm is not null)
        {
            item = (ScriptableEquipment)(GameManager._current.Locate_Item(vanityData.Helm));
            if (item && item != Player._mainPlayer._pEquipment._equips[Slot[Slots.Helm]]._vanityEquip)
            {
                Player._mainPlayer._pEquipment._equips[Slot[Slots.Helm]]._vanityEquip = item;
                VanityDresser.Log.LogDebug(_successDebug(Slot[Slots.Helm], vanityData.Helm));
            }
            else
            {
                VanityDresser.Log.LogDebug(_failureDebug(Slot[Slots.Helm], vanityData.Helm));
            }
        }
        else
        {
            Player._mainPlayer._pEquipment._equips[Slot[Slots.Helm]]._vanityEquip = null;
            VanityDresser.Log.LogDebug(_successDebug(Slot[Slots.Helm], vanityData.Helm));
        }

        if (vanityData.Chest is not null)
        {
            item = (ScriptableEquipment)(GameManager._current.Locate_Item(vanityData.Chest));
            if (item && item != Player._mainPlayer._pEquipment._equips[Slot[Slots.Chest]]._vanityEquip)
            {
                Player._mainPlayer._pEquipment._equips[Slot[Slots.Chest]]._vanityEquip = item;
                VanityDresser.Log.LogDebug(_successDebug(Slot[Slots.Chest], vanityData.Chest));
            }
            else
            {
                VanityDresser.Log.LogDebug(_failureDebug(Slot[Slots.Chest], vanityData.Chest));
            }
        }
        else
        {
            Player._mainPlayer._pEquipment._equips[Slot[Slots.Chest]]._vanityEquip = null;
            VanityDresser.Log.LogDebug(_successDebug(Slot[Slots.Chest], vanityData.Chest));
        }

        if (vanityData.Leggings is not null)
        {
            item = (ScriptableEquipment)(GameManager._current.Locate_Item(vanityData.Leggings));
            if (item && item != Player._mainPlayer._pEquipment._equips[Slot[Slots.Leggings]]._vanityEquip)
            {
                Player._mainPlayer._pEquipment._equips[Slot[Slots.Leggings]]._vanityEquip = item;
                VanityDresser.Log.LogDebug(_successDebug(Slot[Slots.Leggings], vanityData.Leggings));
            }
            else
            {
                VanityDresser.Log.LogDebug(_failureDebug(Slot[Slots.Leggings], vanityData.Leggings));
            }
        }
        else
        {
            Player._mainPlayer._pEquipment._equips[Slot[Slots.Leggings]]._vanityEquip = null;
            VanityDresser.Log.LogDebug(_successDebug(Slot[Slots.Leggings], vanityData.Leggings));
        }

        if (vanityData.Cape is not null)
        {
            item = (ScriptableEquipment)(GameManager._current.Locate_Item(vanityData.Cape));
            if (item && item != Player._mainPlayer._pEquipment._equips[Slot[Slots.Cape]]._vanityEquip)
            {
                Player._mainPlayer._pEquipment._equips[Slot[Slots.Cape]]._vanityEquip = item;
                VanityDresser.Log.LogDebug(_successDebug(Slot[Slots.Cape], vanityData.Cape));
            }
            else
            {
                VanityDresser.Log.LogDebug(_failureDebug(Slot[Slots.Cape], vanityData.Cape));
            }
        }
        else
        {
            Player._mainPlayer._pEquipment._equips[Slot[Slots.Cape]]._vanityEquip = null;
            VanityDresser.Log.LogDebug(_successDebug(Slot[Slots.Cape], vanityData.Cape));
        }

        if (vanityData.Shield is not null)
        {
            item = (ScriptableEquipment)(GameManager._current.Locate_Item(vanityData.Shield));
            if (item && item != Player._mainPlayer._pEquipment._equips[Slot[Slots.Shield]]._vanityEquip)
            {
                Player._mainPlayer._pEquipment._equips[Slot[Slots.Shield]]._vanityEquip = item;
                VanityDresser.Log.LogDebug(_successDebug(Slot[Slots.Shield], vanityData.Shield));
            }
            else
            {
                VanityDresser.Log.LogDebug(_failureDebug(Slot[Slots.Shield], vanityData.Shield));
            }
        }
        else
        {
            Player._mainPlayer._pEquipment._equips[Slot[Slots.Shield]]._vanityEquip = null;
            VanityDresser.Log.LogDebug(_successDebug(Slot[Slots.Shield], vanityData.Shield));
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
}