using BepInEx;
using Newtonsoft.Json;

namespace VanityDresser;

internal class Storage
{
    //<wardrobe, <name, outfit>>
    private Dictionary<string, Dictionary<string, VanityOutfit>> _outfitDict = new(StringComparer.OrdinalIgnoreCase);

    //Perform a shallow copy of the nested dictionary
    //Aims to preserve StringComparer.OrdinalIgnoreCase
    private bool SetOutfitDict(Dictionary<string, Dictionary<string, VanityOutfit>>? newDict)
    {
        if (newDict == null)
        {
            return false;
        }

        //So we can restore values in event of failure
        var stash = _outfitDict;
        var success = true;

        _outfitDict.Clear();
        foreach (var wardrobe in newDict)
        {
            //This instantiation may need to get split out
            if (!_outfitDict.TryAdd(wardrobe.Key,
                    new Dictionary<string, VanityOutfit>(StringComparer.OrdinalIgnoreCase)))
            {
                success = false;
                break;
            }
            foreach (var outfit in wardrobe.Value)
            {
                if (_outfitDict[wardrobe.Key].TryAdd(outfit.Key, outfit.Value))
                {
                    continue;
                }
                success = false;
                break;
            }
        }

        if (!success)
        {
            _outfitDict = stash;
        }
        return success;
    }
    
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
            VanityDresser.Log.LogDebug("Save directory not found, generating: " + OutfitDataDirectory);
            try
            {
                Directory.CreateDirectory(OutfitDataDirectory);
            }
            catch (Exception e)
            {
                VanityDresser.Log.LogError("Unable to create save directory. Exception: " + e.Message);
                return;
            }
        }

        try
        {
            File.WriteAllText(OutfitDataFile, JsonConvert.SerializeObject(_outfitDict, Formatting.Indented));
        }
        catch (Exception e)
        {
            VanityDresser.Log.LogError("Unable to save cache as JSON. Exception: " + e.Message);
            return;
        }
        
        VanityDresser.Log.LogInfo("Saved cache to JSON file.");
        VanityDresser.Log.LogDebug("JSON file: " + OutfitDataFile);
    }

    //While it'd make sense to call this from inside a constructor, the logger isn't initialized by then.
    //The Unity logger could be used instead, but that may not log to BepInEx console depending on user config.
    //So, it's on whoever initializes this object to call this function.
    internal bool LoadFile()
    {
        if (!File.Exists(OutfitDataFile))
        {
            VanityDresser.Log.LogInfo("File not found; using cached data.");
            VanityDresser.Log.LogDebug("File not found: " + OutfitDataFile);
            return false;
        }

        var success = true;
        Dictionary<string, Dictionary<string, VanityOutfit>>? cache = null;
        try
        {
            cache = 
                JsonConvert.DeserializeObject<Dictionary<string, Dictionary<string, VanityOutfit>>>(
                    File.ReadAllText(OutfitDataFile)
                    );
        }
        catch (Exception e)
        {
            success = false;
            VanityDresser.Log.LogError("Unable to load cache from JSON file. Exception: " + e.Message);
        }

        if (success && SetOutfitDict(cache))
        {
            VanityDresser.Log.LogInfo("Loaded cache from JSON file.");
        }
        else
        {
            VanityDresser.Log.LogError("Falling back to cached data.");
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
            VanityDresser.Log.LogInfo($"{wardrobe} :: {outfit} already exists in cache, aborting save.");
            return false;
        }
        VanityDresser.Log.LogInfo($"{wardrobe} :: {outfit} saved to cache.");

        SaveFile();

        return true;
    }

    internal bool Load(string outfit, string? wardrobe = null)
    {
        wardrobe ??= Helpers.GetDefaultWardrobe;

        if (!_outfitDict.ContainsKey(wardrobe) ||
            !_outfitDict[wardrobe].TryGetValue(outfit, out var vanity))
        {
            VanityDresser.Log.LogInfo($"{wardrobe} :: {outfit} not found in cache, aborting load.");
            return false;
        }

        Helpers.UpdateVanity(vanity);
        VanityDresser.Log.LogInfo($"Loaded {wardrobe} :: {outfit} from cache.");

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
            VanityDresser.Log.LogInfo($"{wardrobe} :: {outfit} not found in cache, aborting delete.");
            return false;
        }
        VanityDresser.Log.LogInfo($"{wardrobe} :: {outfit} deleted from cache.");
        if (_outfitDict[wardrobe].Count == 0 && !_outfitDict.Remove(wardrobe))
        {
            VanityDresser.Log.LogWarning($"Wardrobe {wardrobe} is empty but unable to be removed.");
        }

        SaveFile();

        return true;
    }
}