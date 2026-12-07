namespace VanityDresserMod;

internal static class Helpers
{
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

    private static string _successDebug(string slot, string value) =>
        $"Equipped \"{value}\" to {slot} slot.";
    private static string _failureDebug(string slot, string value) =>
        $"{slot} item \"{value}\" either not found or already equipped.";

    internal static string GetCurrentCharacterSlot => 
        (ProfileDataManager._current.SelectedFileIndex+1).ToString();
    
    internal static string GetDefaultWardrobe => 
        VanityDresserMod.DefaultWardrobeIsCharacterSlot.Value ? 
        GetCurrentCharacterSlot :
        VanityDresserMod.DefaultWardrobe.Value;

    internal static string OrderOutfitWardrobe(string outfit, string? wardrobe) => 
        wardrobe == null ? 
        $"{outfit}" : 
        (VanityDresserMod.WardrobeFirst.Value
        ? $"{wardrobe} {outfit}"
        : $"{outfit} {wardrobe}");

    
    
    internal static void UpdateVanity(VanityOutfit vanityData)
    {
        //Get & set the object by name for each slot
        //If a name isn't found (such as being empty) or results in an object that matches
        //the already set vanity item, no changes are made to that slot
        var item = (ScriptableEquipment)(GameManager._current.Locate_Item(vanityData.Helm));
        if (item && item != Player._mainPlayer._pEquipment._equips[Slot[Slots.Helm]]._vanityEquip)
        {
            Player._mainPlayer._pEquipment._equips[Slot[Slots.Helm]]._vanityEquip = item;
            VanityDresserMod.Log.LogDebug(_successDebug(Slot[Slots.Helm], vanityData.Helm));
        }
        else
        {
            VanityDresserMod.Log.LogDebug(_failureDebug(Slot[Slots.Helm], vanityData.Helm));
        }
        item = (ScriptableEquipment)(GameManager._current.Locate_Item(vanityData.Chest));
        if (item && item != Player._mainPlayer._pEquipment._equips[Slot[Slots.Chest]]._vanityEquip)
        {
            Player._mainPlayer._pEquipment._equips[Slot[Slots.Chest]]._vanityEquip = item;
            VanityDresserMod.Log.LogDebug(_successDebug(Slot[Slots.Chest], vanityData.Chest));
        }
        else
        {
            VanityDresserMod.Log.LogDebug(_failureDebug(Slot[Slots.Chest], vanityData.Chest));
        }
        item = (ScriptableEquipment)(GameManager._current.Locate_Item(vanityData.Leggings));
        if (item && item != Player._mainPlayer._pEquipment._equips[Slot[Slots.Leggings]]._vanityEquip)
        {
            Player._mainPlayer._pEquipment._equips[Slot[Slots.Leggings]]._vanityEquip = item;
            VanityDresserMod.Log.LogDebug(_successDebug(Slot[Slots.Leggings], vanityData.Leggings));
        }
        else
        {
            VanityDresserMod.Log.LogDebug(_failureDebug(Slot[Slots.Leggings], vanityData.Leggings));
        }
        item = (ScriptableEquipment)(GameManager._current.Locate_Item(vanityData.Cape));
        if (item && item != Player._mainPlayer._pEquipment._equips[Slot[Slots.Cape]]._vanityEquip)
        {
            Player._mainPlayer._pEquipment._equips[Slot[Slots.Cape]]._vanityEquip = item;
            VanityDresserMod.Log.LogDebug(_successDebug(Slot[Slots.Cape], vanityData.Cape));
        }
        else
        {
            VanityDresserMod.Log.LogDebug(_failureDebug(Slot[Slots.Cape], vanityData.Cape));
        }
        item = (ScriptableEquipment)(GameManager._current.Locate_Item(vanityData.Shield));
        if (item && item != Player._mainPlayer._pEquipment._equips[Slot[Slots.Shield]]._vanityEquip)
        {
            Player._mainPlayer._pEquipment._equips[Slot[Slots.Shield]]._vanityEquip = item;
            VanityDresserMod.Log.LogDebug(_successDebug(Slot[Slots.Shield], vanityData.Shield));
        }
        else
        {
            VanityDresserMod.Log.LogDebug(_failureDebug(Slot[Slots.Shield], vanityData.Shield));
        }
        
        //This updates the inventory icons if you were looking at them
        //Not needed if the inventory isn't open but also not harmful either
        VanityDresserMod.Log.LogDebug("Refreshing inventory icons...");
        TabMenu._current._itemCell.Refresh_EquipCells();
        //Performs the most important part:  S P A R K L E S
        VanityDresserMod.Log.LogDebug("Creating sparkles...");
        Player._mainPlayer._pEquipment._pVisual.Cmd_VanitySparkleEffect();
        //Syncs the changed vanity struct with other players
        VanityDresserMod.Log.LogDebug("Syncing vanity struct...");
        Player._mainPlayer._pEquipment.Init_SendVanityStruct();
        VanityDresserMod.Log.LogDebug("UpdateVanity done!");
    }
}