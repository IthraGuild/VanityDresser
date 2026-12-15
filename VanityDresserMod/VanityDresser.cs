using System.Runtime.CompilerServices;
using BepInEx;
using BepInEx.Bootstrap;
using BepInEx.Configuration;
using BepInEx.Logging;
using Nessie.ATLYSS.EasySettings;

namespace VanityDresser;

[BepInPlugin(ModInfo.GUID, ModInfo.NAME, ModInfo.VERSION)]
[BepInProcess("ATLYSS.exe")]
[BepInDependency("Soggy_Pancake.CommandLib")]
[BepInDependency("EasySettings", BepInDependency.DependencyFlags.SoftDependency)]
public class VanityDresser : BaseUnityPlugin
{
    internal static ManualLogSource Log = null!;

    internal static ConfigEntry<bool> WardrobeFirst = null!;
    internal static ConfigEntry<string> DefaultWardrobe = null!;
    internal static ConfigEntry<Helpers.DefaultWardrobeOverride> DefaultWardrobeOverride = null!;
    internal static ConfigEntry<bool> InvertEmptyHidden = null!;
    
    private readonly Commands _command = new();
    
    public VanityDresser()
    {
        Log = Logger;
        
        WardrobeFirst = Config.Bind("Wardrobe", 
            "WardrobeFirst", 
            false, 
            $"When enabled, commands which support an optional wardrobe interpret the argument order as {
                Commands.TermOptionalWardrobe} {Commands.TermOutfit} instead of {Commands.TermOutfit} {
                    Commands.TermOptionalWardrobe}.");
        DefaultWardrobe = Config.Bind("Wardrobe",
            "DefaultWardrobe",
            "ATLYSS",
            $"When {Commands.TermOptionalWardrobe} is omitted from a command, this wardrobe is used.");
        DefaultWardrobeOverride = Config.Bind("Wardrobe",
            "DefaultWardrobeOverride",
            Helpers.DefaultWardrobeOverride.Slot,
            $"Overrides {
                DefaultWardrobe.Definition.Key} to use the specified data from the current character instead. i.e. {
                    Helpers.DefaultWardrobeOverride.Slot} uses the current character's slot number.");
        InvertEmptyHidden = Config.Bind("Outfit",
            "InvertEmptyHidden",
            false,
            $"When enabled, swaps the behavior of empty and hidden vanity slots when saving. " +
            $"Empty will mean clear while hidden will mean no change.");
        UnityEngine.Debug.Log($"{ModInfo.NAME} constructed!");
    }

    private void Awake()
    {
        Log.LogInfo($"Initializing {ModInfo.NAME}...");

        try
        {
            _command.Data.LoadFile();
        }
        catch (Exception e)
        {
            Log.LogError("File load encountered an unhandled exception! Please report this to the mod author!");
            Log.LogError($"Exception: {e}");
        }

        if (Chainloader.PluginInfos.ContainsKey("Soggy_Pancake.CommandLib"))
        {
            RegisterCommandLibCommands();
        }

        if (Chainloader.PluginInfos.ContainsKey("EasySettings"))
        {
            RegisterEasySettings();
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
            Log.LogError("Failed to register commands for CommandLib! Please report this to the mod author!");
            Log.LogError($"Exception: {e}");
        }
    }

    [MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
    private void RegisterEasySettings()
    {
        try
        {
            Settings.OnInitialized.AddListener(() =>
            {
                var tab = Settings.ModTab;
                tab.AddHeader(ModInfo.GUID);
                tab.AddToggle("Toggle Wardrobe First Syntax", WardrobeFirst);
                tab.AddTextField("Default Wardrobe", DefaultWardrobe, "Wardrobe...");
                tab.AddDropdown("Override Default with Character...", DefaultWardrobeOverride);
                tab.AddToggle("Invert Empty/Hidden Slot Behavior", InvertEmptyHidden);
            });
            Settings.OnApplySettings.AddListener(() =>
            {
                Config.Save();
                _command.UpdateHelpText();
            });
        }
        catch (Exception e)
        {
            Log.LogWarning("Failed to register settings for EasySettings! Please report this to the mod author!");
            Log.LogWarning($"Exception: {e}");
        }
    }
}