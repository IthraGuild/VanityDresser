using System.Runtime.CompilerServices;
using BepInEx;
using BepInEx.Bootstrap;
using BepInEx.Configuration;
using BepInEx.Logging;

namespace VanityDresserMod;

[BepInPlugin(ModInfo.GUID, ModInfo.NAME, ModInfo.VERSION)]
[BepInProcess("ATLYSS.exe")]
[BepInDependency("Soggy_Pancake.CommandLib")]
public class VanityDresserMod : BaseUnityPlugin
{
    internal static ManualLogSource Log = null!;

    internal static ConfigEntry<bool> WardrobeFirst = null!;
    internal static ConfigEntry<string> DefaultWardrobe = null!;
    internal static ConfigEntry<bool> DefaultWardrobeIsCharacterSlot = null!;
    
    private readonly Commands _command = new();
    
    public VanityDresserMod()
    {
        Log = base.Logger;
        
        WardrobeFirst = Config.Bind("Wardrobe", 
            "WardrobeFirst", 
            false, 
            $"When enabled, commands which support an optional wardrobe interpret the argument order as {Commands.TermOptionalWardrobe} {Commands.TermOutfit} instead of {Commands.TermOutfit} {Commands.TermOptionalWardrobe}.");
        DefaultWardrobe = Config.Bind("Wardrobe",
            "DefaultWardrobe",
            "ATLYSS",
            $"When {Commands.TermOptionalWardrobe} is omitted from a command, this wardrobe is used.");
        DefaultWardrobeIsCharacterSlot = Config.Bind("Wardrobe",
            "DefaultWardrobeIsCharacterSlot",
            true,
            $"When enabled, uses the current character's slot number as the default wardrobe instead of what's defined in {DefaultWardrobe.Definition.Key}. e.g. Slot01 is \"1\"");
        UnityEngine.Debug.Log($"{ModInfo.NAME} constructed!");
    }

    private void Awake()
    {
        Log.LogInfo($"Initializing {ModInfo.NAME}...");

        //Need to sanitize DefaultWardrobe
        if (Chainloader.PluginInfos.ContainsKey("Soggy_Pancake.CommandLib"))
        {
            RegisterCommandLibCommands();
        }
        
        Log.LogInfo("Done!");
    }

    [MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
    private void RegisterCommandLibCommands()
    {
        try
        {
            _command.RegisterCommands();
        }
        catch (Exception e)
        {
            Log.LogWarning("Failed to register commands for CommandLib! Please report this to the mod author!");
            Log.LogWarning($"Exception: {e}");
        }
    }
}