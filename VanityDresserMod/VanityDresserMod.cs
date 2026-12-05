using System.Runtime.CompilerServices;
using BepInEx;
using UnityEngine;
using BepInEx.Bootstrap;
using BepInEx.Configuration;
using BepInEx.Logging;

namespace VanityDresserMod;

[BepInPlugin(ModInfo.GUID, ModInfo.NAME, ModInfo.VERSION)]
[BepInProcess("ATLYSS.exe")]
[BepInDependency("Soggy_Pancake.CommandLib")]
public class VanityDresserMod : BaseUnityPlugin
{
    internal static ManualLogSource? Log;

    internal static ConfigEntry<bool> NamespaceFirst = null!;
    internal static ConfigEntry<string> DefaultNamespace = null!;
    internal static ConfigEntry<bool> DefaultNamespaceIsSlot = null!;
    
    private readonly Commands _command = new();
    
    public VanityDresserMod()
    {
        Log = base.Logger;
        
        NamespaceFirst = Config.Bind("Namespace", 
            "NamespaceFirst", 
            true, 
            "When enabled, 2 argument commands are interpreted as <namespace> <outfit>, instead of <outfit> <namespace>.");
        DefaultNamespace = Config.Bind("Namespace",
            "DefaultNamespace",
            "0",
            "The namespace used when none is provided in a command. i.e. <outfit>");
        DefaultNamespaceIsSlot = Config.Bind("Namespace",
            "DefaultNamespaceIsSlot",
            true,
            "When enabled, sets the default namespace to the current character's slot number. e.g. Slot001 is \"1\"");
        UnityEngine.Debug.Log($"{ModInfo.NAME} constructed!");
    }

    private void Awake()
    {
        Log?.LogInfo($"Initializing {ModInfo.NAME}...");
        
        if (Chainloader.PluginInfos.ContainsKey("Soggy_Pancake.CommandLib"))
        {
            RegisterCommandLibCommands();
        }
        
        Log?.LogInfo("Done!");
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
            Log?.LogWarning("Failed to register commands for CommandLib! Please report this to the mod author!");
            Log?.LogWarning($"Exception: {e}");
        }
    }
}