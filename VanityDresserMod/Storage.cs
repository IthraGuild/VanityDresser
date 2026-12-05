using BepInEx;
using Newtonsoft.Json;

namespace VanityDresserMod;

internal class Storage
{
    private Dictionary<string, VanityOutfit> _outfitDict = new();
    
    private static string OutfitDataDirectory => Path.Combine(Path.GetDirectoryName(Paths.ExecutablePath)!, "ATLYSS_Data", "profileCollections", "Vanity_Dresser");
    private static string OutfitDataFile => Path.Combine(OutfitDataDirectory, "outfitData.json");

    internal Storage()
    {
        LoadFile();
    }
    
    private void SaveFile()
    {
        if (!Directory.Exists(OutfitDataDirectory))
        {
            Directory.CreateDirectory(OutfitDataDirectory);
        }

        File.WriteAllText(OutfitDataFile, JsonConvert.SerializeObject(_outfitDict, Formatting.Indented));
    }

    private void LoadFile()
    {
        if (!File.Exists(OutfitDataFile))
        {
            return;
        }
        
        var temp = JsonConvert.DeserializeObject<Dictionary<string, VanityOutfit>>(File.ReadAllText(OutfitDataFile));
        if (temp == null)
        {
            //log JSON error
            return;
        }
        _outfitDict = temp;
    }

    internal bool Save(string outfitName)
    {
        if (!_outfitDict.TryAdd(outfitName, 
                new VanityOutfit(Player._mainPlayer._pEquipment._vanitySyncStruct)))
        {
            return false;
        }
        
        //serialize data
        SaveFile();
        
        return true;
    }
    
    internal bool Load(string outfitName)
    {
        if (!_outfitDict.TryGetValue(outfitName, out var vanity))
        {
            return false;
        }
        
        Helpers.UpdateVanity(vanity);
        return true;
    }
    
    internal List<string> GetOutfitNames()
    {
        return _outfitDict.Keys.ToList();
    }

    internal bool Delete(string outfitName)
    {
        if (!_outfitDict.Remove(outfitName))
        {
            return false;
        }
        
        //remove entry from serialization
        SaveFile();
        
        return true;
    }
}