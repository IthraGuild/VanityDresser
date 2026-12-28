using System.Runtime.CompilerServices;
using BepInEx;
using BepInEx.Bootstrap;
using BepInEx.Configuration;
using BepInEx.Logging;
using Nessie.ATLYSS.EasySettings;
using Newtonsoft.Json;
using UnityEngine;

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
    internal static ConfigEntry<HbBitOrder> HbDyeHBitFieldOrder = null!;
    internal static ConfigEntry<Formatting> JsonFormatting = null!;
    internal static ConfigEntry<bool> SaveOnLoad = null!;
    internal static ConfigEntry<int> NearestMatchTrigger = null!;
    internal static ConfigEntry<int> MaxEditDistance = null!;
    
    internal static bool HomebreweryPresent;
    private static readonly Version MinSupportedHb = new(4, 7, 42);
    private static readonly Version MaxSupportedHb = new(4, 7, 64);
    private static readonly Version BreakingHb = new(4, 7, 65);
    
    private readonly Commands _command = new();
    private GameObject _toggleSyntax = null!;
    private GameObject _hbHBitField = null!;
    
    public VanityDresser()
    {
        Log = Logger;
        
        DefaultWardrobe = Config.Bind("DefaultWardrobe",
            "DefaultWardrobe",
            "ATLYSS",
            $"When {CommandsHelper.TermOptionalWardrobe} is omitted from a command, this wardrobe is used.");
        DefaultWardrobeOverride = Config.Bind("DefaultWardrobe",
            "DefaultWardrobeOverride",
            DefaultWardrobeOverrides.Slot,
            $"Overrides {DefaultWardrobe.Definition.Key} to use the specified data from the current " +
            $"character instead. i.e. {DefaultWardrobeOverrides.Slot} uses the current character's slot number.");
        AlwaysUseDefault = Config.Bind("DefaultWardrobe",
            "AlwaysUseDefault",
            false,
            $"When enabled, disables {CommandsHelper.TermOptionalWardrobe} arguments, forcing " +
            $"{DefaultWardrobe.Definition.Key} to be used.");
        WardrobeFirst = Config.Bind("BehaviorOptions", 
            "WardrobeFirst", 
            false, 
            $"When enabled, commands which support an optional wardrobe interpret the argument order as " +
            $"{CommandsHelper.TermOptionalWardrobe} {CommandsHelper.TermOutfit} instead of " +
            $"{CommandsHelper.TermOutfit} {CommandsHelper.TermOptionalWardrobe}.");
        InvertEmptyHidden = Config.Bind("BehaviorOptions",
            "InvertEmptyHidden",
            false,
            $"When enabled, swaps the behavior of empty and hidden vanity slots when saving. " +
            $"Empty will mean clear while hidden will mean no change.");
        HbDyeHBitFieldOrder = Config.Bind("BehaviorOptions",
            "HBDyeHBitFieldOrder",
            HbBitOrder.HeChLgCp,
            $"Determines the hbit order of {CommandsHelper.TermOptionalHBitField}, left-to-right.");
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
        JsonFormatting = Config.Bind("Misc", 
            "JsonFormatting", 
            Formatting.Indented, 
            "Determines the formatting of the save data file. " +
            "Omitting formatting reduces file size at the cost of human readability.");
        SaveOnLoad = Config.Bind("Misc", 
            "SaveOnLoad", 
            true, 
            "When enabled, triggers a character save whenever an outfit is loaded.");
        NearestMatchTrigger = Config.Bind("NearestMatch", 
            "NearestMatchTrigger", 
            3, 
            new ConfigDescription("Determines the minimum string length needed to trigger nearest match results.", 
                new AcceptableValueRange<int>(1,10)));
        MaxEditDistance = Config.Bind("NearestMatch", 
            "LevenshteinDistance", 
            2, 
            new ConfigDescription("Determines the maximum Levenshtein distance allowed for secondary nearest match.", 
                new AcceptableValueRange<int>(1,10)));
        
        Debug.Log($"{ModInfo.NAME} constructed!");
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
            var previousVersion = new Version(_homebreweryVersion.Value);
            if (MinSupportedHb <= homebrewery.Metadata.Version 
                && homebrewery.Metadata.Version <= MaxSupportedHb)
            {
                HomebreweryPresent = true;
                if (previousVersion >= BreakingHb)
                {
                    Log.LogError($"Homebrewery downgraded to V{homebrewery.Metadata.Version}, " +
                                 $"outfit data for modded items will be in incorrect format!");
                }
            }
            else
            {
                Log.LogError($"Homebrewery V{homebrewery.Metadata.Version} is unsupported by the current version! " +
                             (homebrewery.Metadata.Version > MaxSupportedHb 
                                 ? "Disabling Homebrewery dependent features until this mod is updated." 
                                 : $"Upgrade Homebrewery to V{MinSupportedHb} to enable dependent features."));
                if (previousVersion < BreakingHb
                    && homebrewery.Metadata.Version >= BreakingHb)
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

    //These attributes are needed if calling code from another .dll that might not be present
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

    private void HideEasySetting()
    {
        _toggleSyntax.SetActive(!AlwaysUseDefault.Value);
        _hbHBitField.SetActive(HomebreweryPresent);
    }

    [MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
    private void RegisterEasySettings()
    {
        try
        {
            Settings.OnInitialized.AddListener(() =>
            {
                var tab = Settings.GetOrAddCustomTab("Vanity Dresser");
                tab.AddHeader("Default Wardrobe");
                tab.AddTextField("Default Wardrobe", DefaultWardrobe, "Wardrobe...");
                tab.AddDropdown("Override Default with Character...", DefaultWardrobeOverride);
                tab.AddToggle("Always Use Default Wardrobe", AlwaysUseDefault);
                tab.AddHeader("Behavior Options");
                _toggleSyntax = tab.AddToggle("Toggle Wardrobe First Syntax", WardrobeFirst).Root.gameObject;
                tab.AddToggle("Invert Empty/Hidden Slot Behavior", InvertEmptyHidden);
                tab.AddAdvancedSlider("Nearest Match Length", NearestMatchTrigger);
                tab.AddAdvancedSlider("Secondary Match Distance", MaxEditDistance);
                _hbHBitField = tab.AddDropdown("Homebrewery Dye HBit Field Order", 
                    HbDyeHBitFieldOrder).Root.gameObject;
                tab.AddHeader("Accessibility / Customization");
                tab.AddDropdown("Color of Wardrobe Names", WardrobeColor);
                tab.AddDropdown("Color of Outfit Names", OutfitColor);
                HideEasySetting();
            });
            Settings.OnApplySettings.AddListener(() =>
            {
                Config.Save();
                _command.UpdateHelpText();
                HideEasySetting();
            });
        }
        catch (Exception e)
        {
            Log.LogWarning("Failed to register settings for EasySettings! Please report this to the mod author!");
            Log.LogWarning($"Exception: {e}");
        }
    }
}