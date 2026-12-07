using BepInEx;
using Newtonsoft.Json;

namespace VanityDresserMod;

internal class Storage
{
    //<wardrobe, <name, outfit>>
    private Dictionary<string, Dictionary<string, VanityOutfit>> _outfitDict = new(StringComparer.OrdinalIgnoreCase);
    
    private static string OutfitDataDirectory => 
        Path.Combine(Path.GetDirectoryName(Paths.ExecutablePath)!, 
            "ATLYSS_Data", 
            "profileCollections", 
            "Vanity_Dresser");
    private static string OutfitDataFile => 
        Path.Combine(OutfitDataDirectory, 
            "outfitData.json");

    private void SaveFile()
    {
        if (!Directory.Exists(OutfitDataDirectory))
        {
            VanityDresserMod.Log.LogDebug("Save directory not found, generating: " + OutfitDataDirectory);
            try
            {
                Directory.CreateDirectory(OutfitDataDirectory);
            }
            catch (Exception e)
            {
                VanityDresserMod.Log.LogError("Unable to create save directory. Exception: " + e.Message);
                return;
            }
        }

        try
        {
            File.WriteAllText(OutfitDataFile, JsonConvert.SerializeObject(_outfitDict, Formatting.Indented));
        }
        catch (Exception e)
        {
            VanityDresserMod.Log.LogError("Unable to save cache as JSON. Exception: " + e.Message);
            return;
        }
        
        VanityDresserMod.Log.LogInfo("Saved cache to JSON file.");
        VanityDresserMod.Log.LogDebug("JSON file: " + OutfitDataFile);
    }

    //While it'd make sense to call this from inside a constructor, the logger isn't initialized by then.
    //The Unity logger could be used instead, but that may not log to BepInEx console depending on user config.
    //So, it's on whoever initializes this object to call this function.
    internal bool LoadFile()
    {
        if (!File.Exists(OutfitDataFile))
        {
            VanityDresserMod.Log.LogInfo("File not found; using cached data.");
            VanityDresserMod.Log.LogDebug("File not found: " + OutfitDataFile);
            return false;
        }

        var success = true;
        var stash = _outfitDict;
        try
        {
            JsonConvert.PopulateObject(File.ReadAllText(OutfitDataFile), _outfitDict);
        }
        catch (Exception e)
        {
            success = false;
            VanityDresserMod.Log.LogError("Unable to load cache from JSON file. Exception: " + e.Message);
        }

        if (success)
        {
            VanityDresserMod.Log.LogInfo("Loaded cache from JSON file.");
        }
        else
        {
            _outfitDict = stash;
            VanityDresserMod.Log.LogError("Falling back to cached data.");
        }

        return success;
    }

    internal bool Save(string outfit, string? wardrobe = null)
    {
        wardrobe ??= Helpers.GetDefaultWardrobe;

        if (!_outfitDict.ContainsKey(wardrobe))
        {
            //The instantiation has to be split out or else the attribute won't stick
            var temp = new Dictionary<string, VanityOutfit>(StringComparer.OrdinalIgnoreCase);
            _outfitDict.Add(wardrobe, temp);
        }

        if (!_outfitDict[wardrobe].TryAdd(outfit,
                new VanityOutfit(Player._mainPlayer._pEquipment._vanitySyncStruct)))
        {
            VanityDresserMod.Log.LogInfo($"{wardrobe} :: {outfit} already exists in cache, aborting save.");
            return false;
        }
        VanityDresserMod.Log.LogInfo($"{wardrobe} :: {outfit} saved to cache.");

        SaveFile();

        return true;
    }

    internal bool Load(string outfit, string? wardrobe = null)
    {
        wardrobe ??= Helpers.GetDefaultWardrobe;

        if (!_outfitDict.ContainsKey(wardrobe) ||
            !_outfitDict[wardrobe].TryGetValue(outfit, out var vanity))
        {
            VanityDresserMod.Log.LogInfo($"{wardrobe} :: {outfit} not found in cache, aborting load.");
            return false;
        }

        Helpers.UpdateVanity(vanity);
        VanityDresserMod.Log.LogInfo($"Loaded {wardrobe} :: {outfit} from cache.");

        return true;
    }

    //Needs to be updated to indicate namespace and/or filter by it
    internal List<string> GetOutfitNames(string? wardrobe = null)
    {
        wardrobe ??= Helpers.GetDefaultWardrobe;

        return _outfitDict.TryGetValue(wardrobe, out var outfits) ? outfits.Keys.ToList() : [];
    }

    internal List<string> GetAllOutfitNames()
    {
        List<string> names = [];

        foreach (var wardrobe in _outfitDict)
        {
            foreach (var outfit in wardrobe.Value)
            {
                names.Add($"{Helpers.OrderOutfitWardrobe(outfit.Key, wardrobe.Key)}");
            }
        }
        
        return names;
    }

    internal bool Delete(string outfit, string? wardrobe = null)
    {
        wardrobe ??= Helpers.GetDefaultWardrobe;

        if (!_outfitDict.ContainsKey(wardrobe) || !_outfitDict[wardrobe].Remove(outfit))
        {
            VanityDresserMod.Log.LogInfo($"{wardrobe} :: {outfit} not found in cache, aborting delete.");
            return false;
        }
        VanityDresserMod.Log.LogInfo($"{wardrobe} :: {outfit} deleted from cache.");
        if (_outfitDict[wardrobe].Count == 0 && !_outfitDict.Remove(wardrobe))
        {
            VanityDresserMod.Log.LogWarning($"Wardrobe {wardrobe} is empty but unable to be removed.");
        }

        SaveFile();

        return true;
    }
}