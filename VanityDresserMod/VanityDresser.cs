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
[BepInDependency("Homebrewery", BepInDependency.DependencyFlags.SoftDependency)]
public class VanityDresser : BaseUnityPlugin
{
    internal static ManualLogSource Log = null!;

    internal static ConfigEntry<bool> WardrobeFirst = null!;
    internal static ConfigEntry<string> DefaultWardrobe = null!;
    internal static ConfigEntry<DefaultWardrobeOverrides> DefaultWardrobeOverride = null!;
    internal static ConfigEntry<bool> AlwaysUseDefault = null!;
    internal static ConfigEntry<bool> InvertEmptyHidden = null!;
    internal static ConfigEntry<Colors> OutfitColor = null!;
    internal static ConfigEntry<Colors> WardrobeColor = null!;
    private static ConfigEntry<string> _homebreweryVersion = null!;
    
    internal static bool HomebreweryPresent;
    
    private readonly Commands _command = new();
    
    public VanityDresser()
    {
        Log = Logger;
        
        WardrobeFirst = Config.Bind("Wardrobe", 
            "WardrobeFirst", 
            false, 
            $"When enabled, commands which support an optional wardrobe interpret the argument order as " +
            $"{CommandsHelper.TermOptionalWardrobe} {CommandsHelper.TermOutfit} instead of " +
            $"{CommandsHelper.TermOutfit} {CommandsHelper.TermOptionalWardrobe}.");
        DefaultWardrobe = Config.Bind("Wardrobe",
            "DefaultWardrobe",
            "ATLYSS",
            $"When {CommandsHelper.TermOptionalWardrobe} is omitted from a command, this wardrobe is used.");
        AlwaysUseDefault = Config.Bind("Wardrobe",
            "AlwaysUseDefault",
            false,
            $"When enabled, disables {CommandsHelper.TermOptionalWardrobe} arguments, forcing " +
            $"{DefaultWardrobe.Definition.Key} to be used.");
        DefaultWardrobeOverride = Config.Bind("Wardrobe",
            "DefaultWardrobeOverride",
            DefaultWardrobeOverrides.Slot,
            $"Overrides {DefaultWardrobe.Definition.Key} to use the specified data from the current " +
            $"character instead. i.e. {DefaultWardrobeOverrides.Slot} uses the current character's slot number.");
        InvertEmptyHidden = Config.Bind("Outfit",
            "InvertEmptyHidden",
            false,
            $"When enabled, swaps the behavior of empty and hidden vanity slots when saving. " +
            $"Empty will mean clear while hidden will mean no change.");
        OutfitColor = Config.Bind("Accessibility",
            "OutfitColor",
            Colors.Cyan,
            "Determines the color of outfit names in chat messages.");
        WardrobeColor = Config.Bind("Accessibility",
            "WardrobeColor",
            Colors.Cyan,
            "Determines the color of wardrobe names in chat messages.");
        _homebreweryVersion = Config.Bind("Misc", 
            "HomebreweryVersion", 
            "4.7.42", 
            "Record of last Homebrewery version booted with. Used to quietly fix data for HB updates.");
        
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

        HomebreweryPresent = false;
        if (Chainloader.PluginInfos.TryGetValue("Homebrewery", out var homebrewery))
        {
            var previousVersion = new Version(_homebreweryVersion.Value).Major;
            if (homebrewery.Metadata.Version.Major == 4)
            {
                HomebreweryPresent = true;
                if (previousVersion > 4)
                {
                    Log.LogError($"Homebrewery downgraded to V{homebrewery.Metadata.Version}, " +
                                 $"outfit data for modded items will be in incorrect format!");
                }
            }
            else
            {
                Log.LogError($"Homebrewery V{homebrewery.Metadata.Version} is unsupported by the current version! " +
                             $"Upgrade Homebrewery to V4 to enable dependent features.");
                Log.LogError($"Homebrewery V{homebrewery.Metadata.Version} is unsupported by the current version! " +
                             (homebrewery.Metadata.Version.Major > 4 
                                 ? "Disabling Homebrewery dependent features until this mod is updated." 
                                 : "Upgrade Homebrewery to V4 to enable dependent features."));
                if (previousVersion == 4
                    && homebrewery.Metadata.Version.Major > 4)
                {
                    _command.Data.UpdateToHomebreweryV5();
                }
            }
            
            _homebreweryVersion.Value = homebrewery.Metadata.Version.ToString();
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
                tab.AddToggle("Always Use Default Wardrobe", AlwaysUseDefault);
                tab.AddDropdown("Override Default with Character...", DefaultWardrobeOverride);
                tab.AddToggle("Invert Empty/Hidden Slot Behavior", InvertEmptyHidden);
                tab.AddDropdown("Color of Outfit Names", OutfitColor);
                tab.AddDropdown("Color of Wardrobe Names", WardrobeColor);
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