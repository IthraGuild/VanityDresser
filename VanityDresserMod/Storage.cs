using BepInEx;
using Newtonsoft.Json;

namespace VanityDresser;

internal class Storage
{
    private static readonly StringComparer Comparer = StringComparer.OrdinalIgnoreCase;
    
    //<wardrobe, <name, outfit>>
    private Dictionary<string, Dictionary<string, VanityOutfit>> _outfitDict = new(Comparer);
    private Dictionary<string, KeyValuePair<string, Dictionary<string, string>>> _outfitNameDict = new(Comparer);
    
    private static string OutfitDataDirectory => 
        Path.Combine(Path.GetDirectoryName(Paths.ExecutablePath)!, 
            "ATLYSS_Data", 
            "profileCollections", 
            "Vanity_Dresser");
    private static string OutfitDataFile => 
        Path.Combine(OutfitDataDirectory, 
            "outfitData.json");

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
        var stashName = _outfitNameDict;
        var success = true;

        _outfitDict.Clear();
        _outfitNameDict.Clear();
        foreach (var wardrobe in newDict)
        {
            if (!_outfitDict.TryAdd(wardrobe.Key,
                    new Dictionary<string, VanityOutfit>(Comparer))
                || !_outfitNameDict.TryAdd(wardrobe.Key,
                    new KeyValuePair<string, 
                        Dictionary<string, string>>(wardrobe.Key, new Dictionary<string, string>(Comparer))))
            {
                success = false;
                break;
            }
            foreach (var outfit in wardrobe.Value)
            {
                if (_outfitDict[wardrobe.Key].TryAdd(outfit.Key, outfit.Value)
                    && _outfitNameDict[wardrobe.Key].Value.TryAdd(outfit.Key, outfit.Key))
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
            _outfitNameDict = stashName;
        }
        return success;
    }
    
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

        _ = Task.Run(async () => await File.WriteAllTextAsync(OutfitDataFile, JsonConvert.SerializeObject(_outfitDict, Formatting.Indented)).ContinueWith(SaveFileCompletionHandler));
    }

    private static void SaveFileCompletionHandler(Task task)
    {
        if (task.IsCompletedSuccessfully)
        {
            VanityDresser.Log.LogInfo("Saved cache to JSON file.");
            VanityDresser.Log.LogDebug("JSON file: " + OutfitDataFile);
        }
        else
        {
            VanityDresser.Log.LogError("Unable to save cache as JSON.");
            if (task.Exception is not null)
            {
                foreach (var e in task.Exception.InnerExceptions)
                {
                    VanityDresser.Log.LogError("Exception: " + e.Message);
                }
            }
            else
            {
                VanityDresser.Log.LogError("Task unsuccessful with status: " + task.Status);
            }
        }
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

    internal bool Save(ref string outfit, ref string? wardrobe)
    {
        var wardrobeIsNull = wardrobe is null;
        wardrobe ??= Helpers.GetDefaultWardrobe;
        
        if (_outfitDict.TryAdd(wardrobe, new Dictionary<string, VanityOutfit>(Comparer)))
        {
            _outfitNameDict.Add(wardrobe,
                new KeyValuePair<string, Dictionary<string, string>>(wardrobe,
                    new Dictionary<string, string>(Comparer)));
        }

        if (!_outfitDict[wardrobe].TryAdd(outfit, new VanityOutfit(Player._mainPlayer._pEquipment._vanitySyncStruct)))
        {
            outfit = _outfitNameDict[wardrobe].Value[outfit];
            VanityDresser.Log.LogInfo($"{_outfitNameDict[wardrobe].Key} :: {outfit} already exists in cache, aborting save.");

            wardrobe = wardrobeIsNull ? null : wardrobe = _outfitNameDict[wardrobe].Key;
            return false;
        }
        
        _outfitNameDict[wardrobe].Value.Add(outfit, outfit);
        VanityDresser.Log.LogInfo($"{_outfitNameDict[wardrobe].Key} :: {outfit} saved to cache.");

        SaveFile();

        wardrobe = wardrobeIsNull ? null : _outfitNameDict[wardrobe].Key;
        return true;
    }

    internal bool Update(ref string outfit, ref string? wardrobe)
    {
        var wardrobeIsNull = wardrobe is null;
        wardrobe ??= Helpers.GetDefaultWardrobe;

        if (!_outfitDict.ContainsKey(wardrobe) || !_outfitDict[wardrobe].ContainsKey(outfit))
        {
            if (_outfitDict.ContainsKey(wardrobe))
            {
                wardrobe = _outfitNameDict[wardrobe].Key;
            }
            VanityDresser.Log.LogInfo($"{wardrobe} :: {outfit} not found in cache, aborting update.");
            if (wardrobeIsNull)
            {
                wardrobe = null;
            }
            return false;
        }

        _outfitDict[wardrobe][outfit] = new VanityOutfit(Player._mainPlayer._pEquipment._vanitySyncStruct);
        outfit = _outfitNameDict[wardrobe].Value[outfit];
        VanityDresser.Log.LogInfo($"{_outfitNameDict[wardrobe].Key} :: {outfit} updated in cache.");

        SaveFile();

        wardrobe = wardrobeIsNull ? null : _outfitNameDict[wardrobe].Key;
        return true;
    }

    internal bool Load(ref string outfit, ref string? wardrobe)
    {
        var wardrobeIsNull = wardrobe is null;
        wardrobe ??= Helpers.GetDefaultWardrobe;

        if (
            !(_outfitDict.ContainsKey(wardrobe) 
              || Helpers.NearestMatch(wardrobe, _outfitDict.Keys.ToList(), ref wardrobe))
            || !(_outfitDict[wardrobe].ContainsKey(outfit) 
                 || Helpers.NearestMatch(outfit, _outfitDict[wardrobe].Keys.ToList(), ref outfit))
            )
        {
            if (_outfitDict.ContainsKey(wardrobe))
            {
                wardrobe = _outfitNameDict[wardrobe].Key;
            }
            VanityDresser.Log.LogInfo($"{wardrobe} :: {outfit} not found in cache, aborting load.");
            if (wardrobeIsNull)
            {
                wardrobe = null;
            }
            return false;
        }
        
        Helpers.UpdateVanity(_outfitDict[wardrobe][outfit]);
        outfit = _outfitNameDict[wardrobe].Value[outfit];
        VanityDresser.Log.LogInfo($"Loaded {_outfitNameDict[wardrobe].Key} :: {outfit} from cache.");
        
        wardrobe = wardrobeIsNull ? null : _outfitNameDict[wardrobe].Key;
        return true;
    }

    internal bool Delete(ref string outfit, ref string? wardrobe)
    {
        var wardrobeIsNull = wardrobe is null;
        wardrobe ??= Helpers.GetDefaultWardrobe;

        if (!_outfitDict.ContainsKey(wardrobe) || !_outfitDict[wardrobe].Remove(outfit))
        {
            if (_outfitDict.ContainsKey(wardrobe))
            {
                wardrobe = _outfitNameDict[wardrobe].Key;
            }
            VanityDresser.Log.LogInfo($"{wardrobe} :: {outfit} not found in cache, aborting delete.");
            if (wardrobeIsNull)
            {
                wardrobe = null;
            }
            return false;
        }
        
        wardrobe = _outfitNameDict[wardrobe].Key;
        outfit = _outfitNameDict[wardrobe].Value[outfit];
        _outfitNameDict[wardrobe].Value.Remove(outfit);
        VanityDresser.Log.LogInfo($"{wardrobe} :: {outfit} deleted from cache.");
        if (_outfitDict[wardrobe].Count == 0)
        {
            if (_outfitDict.Remove(wardrobe))
            {
                _outfitNameDict.Remove(wardrobe);
            }
            else
            {
                VanityDresser.Log.LogWarning($"Wardrobe {wardrobe} is empty but unable to be removed.");
            }
        }

        SaveFile();

        if (wardrobeIsNull)
        {
            wardrobe = null;
        }
        return true;
    }

    internal List<string> GetOutfitNames(ref string? wardrobe)
    {
        wardrobe ??= Helpers.GetDefaultWardrobe;

        List<string> names = [];

        if (!(_outfitDict.ContainsKey(wardrobe)
              || Helpers.NearestMatch(wardrobe, _outfitDict.Keys.ToList(), ref wardrobe)))
        {
            return names;
        }
        
        names = _outfitDict[wardrobe].Keys.ToList();
        names.Sort(Comparer);
        return names;
    }

    internal List<string> GetAllOutfitNames(string? color1 = null, string? color2 = null)
    {
        List<string> names = [];
        
        var wardrobes = _outfitDict.Keys.ToList();
        wardrobes.Sort(Comparer);
        foreach (var wardrobe in wardrobes)
        {
            var outfits = _outfitDict[wardrobe].Keys.ToList();
            outfits.Sort(Comparer);
            foreach (var outfit in outfits)
            {
                names.Add($"{Helpers.OrderOutfitWardrobe(outfit, wardrobe, color1, color2)}");
            }
        }
        
        return names;
    }

    internal List<string> GetAllWardrobeNames()
    {
        List<string> names = [];

        foreach (var wardrobe in _outfitDict)
        {
            names.Add($"{wardrobe.Key}");
        }
        
        names.Sort(Comparer);
        
        return names;
    }
}