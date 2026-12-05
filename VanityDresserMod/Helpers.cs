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
    
    private static readonly Dictionary<Slots, string> Slot = new Dictionary<Slots, string>
    {
        {Slots.Helm, "Helm"},
        {Slots.Chest, "Chest"},
        {Slots.Leggings, "Leggings"},
        {Slots.Cape, "Cape"},
        {Slots.Shield, "Shield"},
    };
    
    internal static void UpdateVanity(VanityOutfit vanityData)
    {
        //Get & set the object by name for each slot
        var item = (ScriptableEquipment)(GameManager._current.Locate_Item(vanityData.Helm));
        if (item && item != Player._mainPlayer._pEquipment._equips[Slot[Slots.Helm]]._vanityEquip)
        {
            Player._mainPlayer._pEquipment._equips[Slot[Slots.Helm]]._vanityEquip = item;
        }
        item = (ScriptableEquipment)(GameManager._current.Locate_Item(vanityData.Chest));
        if (item && item != Player._mainPlayer._pEquipment._equips[Slot[Slots.Chest]]._vanityEquip)
        {
            Player._mainPlayer._pEquipment._equips[Slot[Slots.Chest]]._vanityEquip = item;
        }
        item = (ScriptableEquipment)(GameManager._current.Locate_Item(vanityData.Leggings));
        if (item && item != Player._mainPlayer._pEquipment._equips[Slot[Slots.Leggings]]._vanityEquip)
        {
            Player._mainPlayer._pEquipment._equips[Slot[Slots.Leggings]]._vanityEquip = item;
        }
        item = (ScriptableEquipment)(GameManager._current.Locate_Item(vanityData.Cape));
        if (item && item != Player._mainPlayer._pEquipment._equips[Slot[Slots.Cape]]._vanityEquip)
        {
            Player._mainPlayer._pEquipment._equips[Slot[Slots.Cape]]._vanityEquip = item;
        }
        item = (ScriptableEquipment)(GameManager._current.Locate_Item(vanityData.Shield));
        if (item && item != Player._mainPlayer._pEquipment._equips[Slot[Slots.Shield]]._vanityEquip)
        {
            Player._mainPlayer._pEquipment._equips[Slot[Slots.Shield]]._vanityEquip = item;
        }
        
        TabMenu._current._itemCell.Refresh_EquipCells();
        Player._mainPlayer._pEquipment._pVisual.Cmd_VanitySparkleEffect();
        Player._mainPlayer._pEquipment.Init_SendVanityStruct();
    }
}