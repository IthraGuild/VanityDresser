using System.Runtime.CompilerServices;
using BepInEx;
using UnityEngine;
using BepInEx.Bootstrap;
using BepInEx.Logging;

namespace VanityDresserMod;

[BepInPlugin(ModInfo.GUID, ModInfo.NAME, ModInfo.VERSION)]
[BepInProcess("ATLYSS.exe")]
[BepInDependency("Soggy_Pancake.CommandLib")]
public class VanityDresserMod : BaseUnityPlugin
{
    private static ManualLogSource _logger = null!;
//    internal static ConfigEntry<bool> Enabled = null!;
//    internal static ConfigEntry<string> Test = null!;
    private readonly Commands _command = new();
    
    public VanityDresserMod()
    {
        _logger = base.Logger;
//        Enabled = Config.Bind("General", "Enabled", true, "Does nothing for now.");
//        Test = Config.Bind("Storage", "Test", string.Empty, "Does nothing for now.");
        UnityEngine.Debug.Log($"{ModInfo.NAME} constructed!");
    }

    private void Awake()
    {
        UnityEngine.Debug.Log($"Hello from {ModInfo.NAME}!");
        UnityEngine.Debug.Log($"Application version is ${Application.version}.");

        if (Chainloader.PluginInfos.ContainsKey("Soggy_Pancake.CommandLib"))
        {
            RegisterCommandLibCommands();
        }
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
            _logger.LogWarning("Failed to register commands for CommandLib! Please report this to the mod author!");
            _logger.LogWarning($"Exception: {e}");
        }
    }
}