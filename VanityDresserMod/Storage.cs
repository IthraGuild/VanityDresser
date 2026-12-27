using static VanityDresser.StorageHelper;
using Newtonsoft.Json;

namespace VanityDresser;

internal class Storage
{
    //<wardrobe, <name, outfit>>
    private Dictionary<string, Dictionary<string, VanityOutfit>> _outfitDict = new(Comparer);
    private Dictionary<string, KeyValuePair<string, Dictionary<string, string>>> _outfitNameDict = new(Comparer);
    
    //Utility

    internal void UpdateToHomebreweryV5()
    {
        foreach (var wardrobe in _outfitDict.Values)
        {
            foreach (var outfit in wardrobe)
            {
                outfit.Value.UpdateToHomebreweryV5();
            }
        }
        SaveFile();
    }
    
    private void RemoveEmptyWardrobe(string wardrobe)
    {
        if (_outfitDict[wardrobe].Count != 0)
        {
            return;
        }
        
        if (_outfitDict.Remove(wardrobe))
        {
            _outfitNameDict.Remove(wardrobe);
        }
        else
        {
            VanityDresser.Log.LogWarning($"Wardrobe {wardrobe} is empty but unable to be removed.");
        }
    }
    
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

    //File IO
    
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

        _ = Task.Run(async () => await File.WriteAllTextAsync(OutfitDataFile, 
            JsonConvert.SerializeObject(_outfitDict, VanityDresser.JsonFormatting.Value))
            .ContinueWith(SaveFileCompletionHandler));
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
            if (task.Exception != null)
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

    //Cache management
    
    internal bool Save(ref string outfit, 
        ref string? wardrobe, 
        bool saveDye = true, 
        HomebrewerySlotDyeState? saveHbDye = null)
    {
        var wardrobeIsNull = wardrobe is null;
        wardrobe ??= GetDefaultWardrobe;
        
        if (_outfitDict.TryAdd(wardrobe, new Dictionary<string, VanityOutfit>(Comparer)))
        {
            _outfitNameDict.Add(wardrobe,
                new KeyValuePair<string, Dictionary<string, string>>(wardrobe,
                    new Dictionary<string, string>(Comparer)));
        }

        if (!_outfitDict[wardrobe].TryAdd(outfit, 
                new VanityOutfit(Player._mainPlayer._pEquipment._vanitySyncStruct, 
                    Player._mainPlayer._pVisual._playerAppearanceStruct,
                    saveDye,
                    saveHbDye)))
        {
            outfit = _outfitNameDict[wardrobe].Value[outfit];
            VanityDresser.Log.LogInfo($"{_outfitNameDict[wardrobe].Key} :: {
                outfit} already exists in cache, aborting save.");

            wardrobe = wardrobeIsNull ? null : wardrobe = _outfitNameDict[wardrobe].Key;
            return false;
        }
        
        _outfitNameDict[wardrobe].Value.Add(outfit, outfit);
        VanityDresser.Log.LogInfo($"{_outfitNameDict[wardrobe].Key} :: {outfit} saved to cache.");

        SaveFile();

        wardrobe = wardrobeIsNull ? null : _outfitNameDict[wardrobe].Key;
        return true;
    }

    internal bool Load(ref string outfit, ref string? wardrobe)
    {
        var wardrobeIsNull = wardrobe is null;
        wardrobe ??= GetDefaultWardrobe;

        if (
            !(_outfitDict.ContainsKey(wardrobe) 
              || NearestMatch(wardrobe, _outfitDict.Keys.ToList(), ref wardrobe))
            || !(_outfitDict[wardrobe].ContainsKey(outfit) 
                 || NearestMatch(outfit, _outfitDict[wardrobe].Keys.ToList(), ref outfit))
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
        
        UpdateVanity(_outfitDict[wardrobe][outfit]);
        outfit = _outfitNameDict[wardrobe].Value[outfit];
        VanityDresser.Log.LogInfo($"Loaded {_outfitNameDict[wardrobe].Key} :: {outfit} from cache.");
        
        if (VanityDresser.SaveOnLoad.Value)
        {
            ProfileDataManager._current.Save_ProfileData();
        }
        
        wardrobe = wardrobeIsNull ? null : _outfitNameDict[wardrobe].Key;
        return true;
    }

    internal bool Delete(ref string outfit, ref string? wardrobe)
    {
        var wardrobeIsNull = wardrobe is null;
        wardrobe ??= GetDefaultWardrobe;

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
        RemoveEmptyWardrobe(wardrobe);

        SaveFile();

        if (wardrobeIsNull)
        {
            wardrobe = null;
        }
        return true;
    }
    
    internal bool Update(ref string outfit, 
        ref string? wardrobe, 
        bool saveDye = true, 
        HomebrewerySlotDyeState? saveHbDye = null)
    {
        var wardrobeIsNull = wardrobe is null;
        wardrobe ??= GetDefaultWardrobe;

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

        _outfitDict[wardrobe][outfit] = new VanityOutfit(Player._mainPlayer._pEquipment._vanitySyncStruct,
            Player._mainPlayer._pVisual._playerAppearanceStruct,
            saveDye,
            saveHbDye);
        outfit = _outfitNameDict[wardrobe].Value[outfit];
        VanityDresser.Log.LogInfo($"{_outfitNameDict[wardrobe].Key} :: {outfit} updated in cache.");

        SaveFile();

        wardrobe = wardrobeIsNull ? null : _outfitNameDict[wardrobe].Key;
        return true;
    }

    internal int RenameOutfit(ref string oldOutfit, 
        ref string? oldWardrobe, 
        ref string newOutfit, 
        ref string? newWardrobe)
    {
        const int success = 0;
        const int doesNotExist = 1;
        const int nameCollision = 2;
        
        var oldWardrobeIsNull = oldWardrobe is null;
        var newWardrobeIsNull = newWardrobe is null;
        
        oldWardrobe ??= GetDefaultWardrobe;

        //Check oldOutfit exists
        if (!_outfitDict.ContainsKey(oldWardrobe) || !_outfitDict[oldWardrobe].ContainsKey(oldOutfit))
        {
            if (_outfitDict.ContainsKey(oldWardrobe))
            {
                oldWardrobe = _outfitNameDict[oldWardrobe].Key;
            }
            VanityDresser.Log.LogInfo($"{oldWardrobe} :: {oldOutfit} not found in cache, aborting rename.");
            if (oldWardrobeIsNull)
            {
                oldWardrobe = null;
            }
            return doesNotExist;
        }
        
        //Make names case correct
        oldWardrobe = _outfitNameDict[oldWardrobe].Key;
        newWardrobe ??= oldWardrobe;
        oldOutfit = _outfitNameDict[oldWardrobe].Value[oldOutfit];
        
        //Ensure newWardrobe exists
        if (_outfitDict.TryAdd(newWardrobe, new Dictionary<string, VanityOutfit>(Comparer)))
        {
            _outfitNameDict.Add(newWardrobe, new KeyValuePair<string, Dictionary<string, string>>(newWardrobe, 
                new Dictionary<string, string>(Comparer)));
        }
        //Ensure newWardrobe is case correct for messages
        else if (!newWardrobeIsNull)
        {
            newWardrobe = _outfitNameDict[newWardrobe].Key;
        }
        
        //Recapitalizing existing entry
        if (newOutfit.Equals(oldOutfit, DefaultStringComparison) 
            && newWardrobe.Equals(oldWardrobe, DefaultStringComparison))
        {
            //Remove the outfit and add it back with the recapitalized key
            var outfit = _outfitDict[oldWardrobe][oldOutfit];
            _outfitDict[oldWardrobe].Remove(oldOutfit);
            _outfitDict[newWardrobe].Add(newOutfit, outfit);
        }
        //Try copying to the new entry
        else if (_outfitDict[newWardrobe].TryAdd(newOutfit, _outfitDict[oldWardrobe][oldOutfit]))
        {
            _outfitDict[oldWardrobe].Remove(oldOutfit);
        }
        //Name collision
        else
        {
            newOutfit = _outfitNameDict[newWardrobe].Value[newOutfit];
            VanityDresser.Log.LogInfo(
                $"{newWardrobe} :: {newOutfit} already exists in cache, aborting rename of {oldWardrobe} :: " +
                $"{oldOutfit}.");
                
            if (oldWardrobeIsNull)
            {
                oldWardrobe = null;
            }
            if (newWardrobeIsNull)
            {
                newWardrobe = null;
            }
            return nameCollision;
        }
        //Rename successful
        _outfitNameDict[oldWardrobe].Value.Remove(oldOutfit);
        _outfitNameDict[newWardrobe].Value.Add(newOutfit, newOutfit);
        RemoveEmptyWardrobe(oldWardrobe);
        VanityDresser.Log.LogInfo($"{oldWardrobe} :: {oldOutfit} renamed to {newWardrobe} :: {newOutfit}.");
        
        SaveFile();
        
        if (oldWardrobeIsNull)
        {
            oldWardrobe = null;
        }
        if (newWardrobeIsNull)
        {
            newWardrobe = null;
        }
        return success;
    }

    internal int RenameWardrobe(ref string oldWardrobe, ref string newWardrobe)
    {
        const int renameSuccess = 0;
        const int doesNotExist = 1;
        const int mergeSuccess = 2;
        const int mergeFailure = 3;

        if (!_outfitDict.TryGetValue(oldWardrobe, out var oldWardrobeData))
        {
            VanityDresser.Log.LogInfo($"{oldWardrobe} not found in cache, aborting wardrobe rename.");
            return doesNotExist;
        }
        var oldWardrobeNameData = _outfitNameDict[oldWardrobe];
        oldWardrobe = _outfitNameDict[oldWardrobe].Key;

        //Rename oldWardrobe
        if (!_outfitDict.ContainsKey(newWardrobe) 
            || oldWardrobe.Equals(newWardrobe, DefaultStringComparison))
        {
            _outfitDict.Remove(oldWardrobe);
            _outfitNameDict.Remove(oldWardrobe);
            _outfitDict.Add(newWardrobe, oldWardrobeData);
            _outfitNameDict.Add(newWardrobe, 
                new KeyValuePair<string, Dictionary<string, string>>(newWardrobe, oldWardrobeNameData.Value));
            VanityDresser.Log.LogInfo($"Renamed wardrobe {oldWardrobe} to {newWardrobe}.");
            
            SaveFile();
            
            return renameSuccess;
        }

        //Merge oldWardrobe into newWardrobe
        var success = true;
        List<string> toRemove = [];
        foreach (var outfit in oldWardrobeData)
        {
            if (_outfitDict[newWardrobe].TryAdd(outfit.Key, outfit.Value))
            {
                _outfitNameDict[newWardrobe].Value.Add(outfit.Key, outfit.Key);
                toRemove.Add(outfit.Key);
            }
            else
            {
                VanityDresser.Log.LogInfo($"Cannot migrate {oldWardrobe} :: {outfit.Key} to " +
                                          $"{_outfitNameDict[newWardrobe].Key}, already exists.");
                success = false;
            }
        }
        foreach (var key in toRemove)
        {
            _outfitDict[oldWardrobe].Remove(key);
            _outfitNameDict[oldWardrobe].Value.Remove(key);
        }
        RemoveEmptyWardrobe(oldWardrobe);
        
        //Rename newWardrobe
        var newWardrobeData = _outfitDict[newWardrobe];
        var newWardrobeNameData = _outfitNameDict[newWardrobe];
        _outfitDict.Remove(newWardrobe);
        _outfitNameDict.Remove(newWardrobe);
        _outfitDict.Add(newWardrobe, newWardrobeData);
        _outfitNameDict.Add(newWardrobe, 
            new KeyValuePair<string, Dictionary<string, string>>(newWardrobe, newWardrobeNameData.Value));
        VanityDresser.Log.LogInfo($"{(success ? "Merged" : "Partially merged")} {oldWardrobe} into {newWardrobe}.");

        SaveFile();
        
        return success ? mergeSuccess : mergeFailure;
    }

    internal List<string> GetOutfitNames(ref string? wardrobe, string? outfit)
    {
        wardrobe ??= GetDefaultWardrobe;

        List<string> names = [];

        if (!(_outfitDict.ContainsKey(wardrobe)
              || NearestMatch(wardrobe, _outfitDict.Keys.ToList(), ref wardrobe)))
        {
            return names;
        }
        
        wardrobe = _outfitNameDict[wardrobe].Key;
        if (outfit == null)
        {
            names = _outfitDict[wardrobe].Keys.ToList();
            names.Sort(Comparer);
        }
        else
        {
            names = GetNearestMatches(outfit, _outfitDict[wardrobe].Keys.ToList(), DefaultStringComparison);
        }
        return names;
    }

    internal List<string> GetAllWardrobeNames(string? wardrobe)
    {
        List<string> names = [];

        if (wardrobe == null)
        {
            foreach (var entry in _outfitDict)
            {
                names.Add($"{entry.Key}");
            }
            names.Sort(Comparer);
        }
        else
        {
            names = GetNearestMatches(wardrobe, _outfitDict.Keys.ToList(), DefaultStringComparison);
        }
        
        return names;
    }
}