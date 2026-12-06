using BepInEx;
using Newtonsoft.Json;

namespace VanityDresserMod;

internal class Storage
{
    private Dictionary<string, VanityOutfit> _outfitDict = new();
    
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
            _outfitDict = 
                JsonConvert.DeserializeObject<Dictionary<string, VanityOutfit>>(
                    File.ReadAllText(OutfitDataFile)
                    )!; //Suppress null warning because we check for null later
        }
        catch (Exception e)
        {
            success = false;
            VanityDresserMod.Log.LogError("Unable to load cache from JSON file. Exception: " + e.Message);
        }
        if (_outfitDict == null)
        {
            success = false;
            VanityDresserMod.Log.LogError("JSON deserialization returned a null object.");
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

    internal bool Save(string outfitName)
    {
        if (!_outfitDict.TryAdd(outfitName, 
                new VanityOutfit(Player._mainPlayer._pEquipment._vanitySyncStruct)))
        {
            VanityDresserMod.Log.LogInfo($"{outfitName} already exists in cache, aborting save.");
            return false;
        }
        VanityDresserMod.Log.LogInfo($"{outfitName} saved to cache.");
        
        SaveFile();
        
        return true;
    }
    
    internal bool Load(string outfitName)
    {
        if (!_outfitDict.TryGetValue(outfitName, out var vanity))
        {
            VanityDresserMod.Log.LogInfo($"{outfitName} not found in cache, aborting load.");
            return false;
        }
        
        Helpers.UpdateVanity(vanity);
        VanityDresserMod.Log.LogInfo($"Loaded {outfitName} from cache.");
        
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
            VanityDresserMod.Log.LogInfo($"{outfitName} not found in cache, aborting delete.");
            return false;
        }
        VanityDresserMod.Log.LogInfo($"{outfitName} deleted from cache.");
        
        SaveFile();
        
        return true;
    }
}