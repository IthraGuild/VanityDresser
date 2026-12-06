using System.Runtime.CompilerServices;
using BepInEx;
using UnityEngine;
using BepInEx.Bootstrap;
using BepInEx.Configuration;
using BepInEx.Logging;
using UnityEngine.UIElements;

namespace VanityDresserMod;

[BepInPlugin(ModInfo.GUID, ModInfo.NAME, ModInfo.VERSION)]
[BepInProcess("ATLYSS.exe")]
[BepInDependency("Soggy_Pancake.CommandLib")]
public class VanityDresserMod : BaseUnityPlugin
{
    internal static ManualLogSource Log = null!;

    internal static ConfigEntry<bool> NamespaceFirst = null!;
    internal static ConfigEntry<string> DefaultNamespace = null!;
    internal static ConfigEntry<bool> DefaultNamespaceIsCharacterSlot = null!;
    
    private readonly Commands _command = new();
    
    public VanityDresserMod()
    {
        Log = base.Logger;
        
        NamespaceFirst = Config.Bind("Namespace", 
            "NamespaceFirst", 
            true, 
            $"When enabled, commands which support an optional namespace interpret the argument order as {Commands.TermOptionalNamespace} {Commands.TermOutfitName} instead of {Commands.TermOutfitName} {Commands.TermOptionalNamespace}.");
        DefaultNamespace = Config.Bind("Namespace",
            "DefaultNamespace",
            "0",
            $"When {Commands.TermOptionalNamespace} is omitted, this namespace is used. The namespace \"0\" can see ALL outfits in ALL namespaces, in addition to those within \"0\".");
        DefaultNamespaceIsCharacterSlot = Config.Bind("Namespace",
            "DefaultNamespaceIsCharacterSlot",
            true,
            "When enabled, uses the current character's slot number as the default namespace instead of what's defined in DefaultNamespace. e.g. Slot01 is \"1\"");
        UnityEngine.Debug.Log($"{ModInfo.NAME} constructed!");
    }

    private void Awake()
    {
        Log.LogInfo($"Initializing {ModInfo.NAME}...");

        //Need to sanitize DefaultNamespace
//        DefaultNamespace.Value.IndexOfAny([' ', '\t', '\n', '\r']);
//        if (DefaultNamespace.Value.Contains(WhiteSpace))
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