using System.Runtime.CompilerServices;
using System.Text;
using AtlyssCommandLib.API;

namespace VanityDresserMod;

internal class Commands
{
    //Command strings and their aliases
    private const string CmdRoot = "vd";
    private const string CmdRootAlias = "VanityDresser";
    private const string CmdSave = "save";
    private readonly string[] _cmdSaveAlias = 
        ["sav", 
        "register", 
        "tag"];
    private const string CmdLoad = "load";
    private readonly string[] _cmdLoadAlias = 
        ["lod", 
        "equip", 
        "wear"];
    private const string CmdDelete = "delete";
    private readonly string[] _cmdDeleteAlias = 
        ["del", 
        "remove", 
        "burn"];
    private const string CmdList = "list";
    private readonly string[] _cmdListAlias = 
        ["lst", 
        "browse", 
        "catalogue"];
    private const string CmdListAll = "listAll";
    private readonly string[] _cmdListAllAlias = 
        ["lsa", 
        "browseAll", 
        "catalogueAll"];
    private const string CmdReload = "reload";
    private readonly string[] _cmdReloadAlias = 
        ["rld", 
        "initialize", 
        "init"];
    private const string CmdWardrobeFirst = "wardrobeFirst";
    private readonly string[] _cmdWardrobeFirstAlias = 
        ["wdf",
        "flipSyntax",
        "syntaxFlip"];
    private const string CmdDefaultWardrobe = "defaultWardrobe";
    private readonly string[] _cmdDefaultWardrobeAlias = 
        ["dwd",
        "default"];
    private const string CmdDefaultWardrobeIsCharacterSlot = "wardrobeIsCharSlot";
    private readonly string[] _cmdDefaultWardrobeIsCharacterSlotAlias = 
        ["wcs",
        "char",
        "character",
        "charSlot",
        "characterSlot",
        "wardrobeIsSlot",
        "wardrobeIsChar",
        "wardrobeIsCharacterSlot",
        "defaultWardrobeIsSlot", 
        "defaultWardrobeIsChar",
        "defaultWardrobeIsCharacter",
        "defaultWardrobeIsCharSlot",
        "defaultWardrobeIsCharacterSlot"];
    private const string CmdCurrentWardrobe = "currentWardrobe";
    private readonly string[] _cmdCurrentWardrobeAlias =
        ["cwd",
        "current"];

    //Common terms & phrases
    private const string TermUsage = "Usage: /";
    private const string TermWardrobe = "<wardrobe>";
    internal const string TermOptionalWardrobe = "<optional:wardrobe>";
    internal const string TermOutfit = "<outfit>";
    private static string PhraseOptionalWardrobeOutfit => CfgWardrobeFirst ? 
        $"{TermOptionalWardrobe} {TermOutfit}" : 
        $"{TermOutfit} {TermOptionalWardrobe}";

    private static string PhraseWardrobeFirstHelp => $"Switches {PhraseOptionalWardrobeOutfit} syntax order.";
    private static string PhraseCommandUsage(string command) => $"{TermUsage}{ClrSys}{CmdRoot} {command}{ClrEnd} {ClrUsr}{PhraseOptionalWardrobeOutfit}{ClrEnd}";
    
    //Color coding
    private const string ClrEnd = "</color>";
    private const string ClrCyan = "<color=#00ffffff>";
    private const string ClrYellow = "<color=#ffff00ff>";
    private const string ClrRed = "<color=#ff0000ff>";
    private const string ClrUsr = ClrCyan;
    private const string ClrSys = ClrYellow;
    private const string ClrErr = ClrRed;
    
    //Error reporting
    private static string InvalidArgLength(string expected, int received) => $"{ClrErr}Expected {ClrEnd}{ClrSys}{expected}{ClrEnd}{ClrErr} argument(s), but received {ClrEnd}{ClrUsr}{received}{ClrEnd}{ClrErr}.{ClrEnd}";
    
    //Cache and file management
    private readonly Storage _data = new();
    
    //Config aliases
    private static bool CfgWardrobeFirst
    {
        get => VanityDresserMod.WardrobeFirst.Value;
        set => VanityDresserMod.WardrobeFirst.Value = value;
    }

    private static bool CfgDefaultWardrobeIsCharacterSlot
    {
        get => VanityDresserMod.DefaultWardrobeIsCharacterSlot.Value;
        set => VanityDresserMod.DefaultWardrobeIsCharacterSlot.Value = value;
    }

    private static string CfgDefaultWardrobe
    {
        get => VanityDresserMod.DefaultWardrobe.Value;
        set => VanityDresserMod.DefaultWardrobe.Value = value; //Sanitize?
    }
    
    //ModCommand object references to update help messages at runtime
    private ModCommand? _saveCommand;
    private ModCommand? _loadCommand;
    private ModCommand? _deleteCommand;
    private ModCommand? _wardrobeFirstCommand;
    
    [MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
    internal void RegisterCommands()
    {
        //Performing this outside the constructor so the logger is guaranteed initialized
        _data.LoadFile();

        var commandRoot = new CommandProvider(CmdRoot, $"{ModInfo.NAME} commands.");
    
        CommandProvider.Root.RegisterProvider(commandRoot);
        CommandProvider.Root.RegisterAlias(CmdRootAlias, commandRoot);
        
        _saveCommand = commandRoot.RegisterCommand(CmdSave, 
            "Saves your current vanity items to an outfit.", 
            PhraseCommandUsage(CmdSave), 
            SaveCommand);
        commandRoot.RegisterAlias(_cmdSaveAlias, _saveCommand);
        _loadCommand = commandRoot.RegisterCommand(CmdLoad,
            "Loads an outfit.",
            PhraseCommandUsage(CmdLoad),
            LoadCommand);
        commandRoot.RegisterAlias(_cmdLoadAlias, _loadCommand);
        _deleteCommand = commandRoot.RegisterCommand(CmdDelete,
            "Removes an outfit.",
            PhraseCommandUsage(CmdDelete),
            DeleteCommand);
        commandRoot.RegisterAlias(_cmdDeleteAlias, _deleteCommand);
        commandRoot.RegisterAlias(_cmdListAlias,
            commandRoot.RegisterCommand(CmdList, 
            "Lists all outfits within a wardrobe.",
            $"{TermUsage}{ClrSys}{CmdRoot} {CmdList}{ClrEnd} {ClrUsr}{TermOptionalWardrobe}{ClrEnd}",
            ListCommand));
        commandRoot.RegisterAlias(_cmdListAllAlias,
            commandRoot.RegisterCommand(CmdListAll, 
            "Lists all outfits by wardrobe.",
            $"{TermUsage}{ClrSys}{CmdRoot} {CmdListAll}{ClrEnd}",
            ListAllCommand));
        commandRoot.RegisterAlias(_cmdReloadAlias,
            commandRoot.RegisterCommand(CmdReload,
            "Reloads outfit data from file.",
            $"{TermUsage}{ClrSys}{CmdRoot} {CmdReload}{ClrEnd}",
            ReloadCommand));
        _wardrobeFirstCommand = commandRoot.RegisterCommand(CmdWardrobeFirst,
            PhraseWardrobeFirstHelp,
            $"{TermUsage}{ClrSys}{CmdRoot} {CmdWardrobeFirst}{ClrEnd}",
            WardrobeFirstCommand);
        commandRoot.RegisterAlias(_cmdWardrobeFirstAlias, _wardrobeFirstCommand);
        commandRoot.RegisterAlias(_cmdDefaultWardrobeAlias,
            commandRoot.RegisterCommand(CmdDefaultWardrobe,
            $"Set what wardrobe is used when none is given.",
            $"{TermUsage}{ClrSys}{CmdRoot} {CmdDefaultWardrobe}{ClrEnd} {ClrUsr}{TermWardrobe}{ClrEnd}",
            DefaultWardrobeCommand));
        commandRoot.RegisterAlias(_cmdDefaultWardrobeIsCharacterSlotAlias,
            commandRoot.RegisterCommand(CmdDefaultWardrobeIsCharacterSlot,
            $"Overrides {VanityDresserMod.DefaultWardrobe.Definition.Key} to be character's slot.",
            $"{TermUsage}{ClrSys}{CmdRoot} {CmdDefaultWardrobeIsCharacterSlot}{ClrEnd}",
            DefaultWardrobeIsCharacterSlotCommand));
        commandRoot.RegisterAlias(_cmdCurrentWardrobeAlias,
            commandRoot.RegisterCommand(CmdCurrentWardrobe,
            $"Displays {VanityDresserMod.DefaultWardrobe.Definition.Key} and {VanityDresserMod.DefaultWardrobeIsCharacterSlot.Definition.Key}'s state.",
            $"{TermUsage}{ClrSys}{CmdRoot} {CmdCurrentWardrobe}{ClrEnd}",
            CurrentWardrobeCommand));
    }

    private bool SaveCommand(Caller caller, string[] args)
    {
        string outfit = null!;
        string? wardrobe = null;
        
        //This code block appears multiple times,
        //but I'm not quite sure how to factor it out into a helper function due to how many variables it'd require
        switch (args.Length)
        {
            case 1:
                outfit = args[0];
                break;
            case 2:
                if (VanityDresserMod.WardrobeFirst.Value)
                {
                    wardrobe = args[0];
                    outfit = args[1];
                }
                else
                {
                    outfit = args[0];
                    wardrobe = args[1];
                }
                break;
            default:
                Utils.NotifyCaller(caller, InvalidArgLength("1-2", args.Length));
                return false;
        }

        Utils.NotifyCaller(caller,
            _data.Save(outfit, wardrobe)
                ? $"Saved outfit {ClrUsr}{Helpers.OrderOutfitWardrobe(outfit, wardrobe)}{ClrEnd}."
                : $"{ClrErr}Outfit {ClrEnd}{ClrUsr}{Helpers.OrderOutfitWardrobe(outfit, wardrobe)}{ClrEnd}{ClrErr} already exists.{ClrEnd}");

        return true;
    }

    private bool LoadCommand(Caller caller, string[] args)
    {
        string outfit = null!;
        string? wardrobe = null;
        
        switch (args.Length)
        {
            case 1:
                outfit = args[0];
                break;
            case 2:
                if (VanityDresserMod.WardrobeFirst.Value)
                {
                    wardrobe = args[0];
                    outfit = args[1];
                }
                else
                {
                    outfit = args[0];
                    wardrobe = args[1];
                }
                break;
            default:
                Utils.NotifyCaller(caller, InvalidArgLength("1-2", args.Length));
                return false;
        }
        
        Utils.NotifyCaller(caller, 
            _data.Load(outfit, wardrobe) ? 
                $"Loaded outfit {ClrUsr}{Helpers.OrderOutfitWardrobe(outfit, wardrobe)}{ClrEnd}." : 
                $"{ClrErr}Outfit {ClrEnd}{ClrUsr}{Helpers.OrderOutfitWardrobe(outfit, wardrobe)}{ClrEnd}{ClrErr} does not exist.{ClrEnd}");

        return true;
    }
    

    private bool ListCommand(Caller caller, string[] args)
    {
        var message = new StringBuilder();
        List<string> names = null!;
        switch (args.Length)
        {
            case 0:
                message.AppendLine($"{ClrUsr}{Helpers.GetDefaultWardrobe}{ClrEnd}'s outfits:");
                names = _data.GetOutfitNames();
                break;
            case 1:
                message.AppendLine($"{ClrUsr}{args[0]}{ClrEnd}'s outfits:");
                names = _data.GetOutfitNames(args[0]);
                break;
            default:
                Utils.NotifyCaller(caller, InvalidArgLength("0-1", args.Length));
                return false;
        }

        foreach (var entry in names)
        {
            message.AppendLine($"{ClrUsr}{entry}{ClrEnd}");
        }
        VanityDresserMod.Log.LogInfo($"{message}");
        Utils.NotifyCaller(caller, $"{message}");

        return true;
    }

    private bool ListAllCommand(Caller caller, string[] args)
    {
        if (args.Length != 0)
        {
            Utils.NotifyCaller(caller, InvalidArgLength("0", args.Length));
            return false;
        }
        
        var message = new StringBuilder();
        message.AppendLine("All outfits:");
        foreach (var entry in _data.GetAllOutfitNames())
        {
            message.AppendLine($"{ClrUsr}{entry}{ClrEnd}");
        }
        VanityDresserMod.Log.LogInfo($"{message}");
        Utils.NotifyCaller(caller, $"{message}");
        
        return true;
    }

    private bool DeleteCommand(Caller caller, string[] args)
    {
        string outfit = null!;
        string? wardrobe = null;
        
        switch (args.Length)
        {
            case 1:
                outfit = args[0];
                break;
            case 2:
                if (VanityDresserMod.WardrobeFirst.Value)
                {
                    wardrobe = args[0];
                    outfit = args[1];
                }
                else
                {
                    outfit = args[0];
                    wardrobe = args[1];
                }
                break;
            default:
                Utils.NotifyCaller(caller, InvalidArgLength("1-2", args.Length));
                return false;
        }
        
        Utils.NotifyCaller(caller, 
            _data.Delete(outfit, wardrobe) ? 
                $"Removed outfit {ClrUsr}{Helpers.OrderOutfitWardrobe(outfit, wardrobe)}{ClrEnd}." : 
                $"{ClrErr}Outfit {ClrEnd}{ClrUsr}{Helpers.OrderOutfitWardrobe(outfit, wardrobe)}{ClrEnd}{ClrErr} does not exist.{ClrEnd}");

        return true;
    }

    private bool ReloadCommand(Caller caller, string[] args)
    {
        if (args.Length > 0)
        {
            Utils.NotifyCaller(caller, InvalidArgLength("0", args.Length));
            return false;
        }
        
        Utils.NotifyCaller(caller,
            _data.LoadFile() ?
                "Outfit data reloaded from file." :
                $"{ClrErr}Reload failed!{ClrEnd}");

        return true;
    }

    private bool WardrobeFirstCommand(Caller caller, string[] args)
    {
        if (args.Length > 0)
        {
            Utils.NotifyCaller(caller, InvalidArgLength("0", args.Length));
            return false;
        }
        
        CfgWardrobeFirst = !CfgWardrobeFirst;
        
        //Update help messages
        _saveCommand?.DetailedHelpMessage = PhraseCommandUsage(CmdSave);
        _loadCommand?.DetailedHelpMessage = PhraseCommandUsage(CmdLoad);
        _deleteCommand?.DetailedHelpMessage = PhraseCommandUsage(CmdDelete);
        _wardrobeFirstCommand?.HelpMessage = PhraseWardrobeFirstHelp;
        
        Utils.NotifyCaller(caller, 
            $"{ClrSys}{VanityDresserMod.WardrobeFirst.Definition.Key}{ClrEnd} set to {ClrUsr}{CfgWardrobeFirst}{ClrEnd}.");
        
        return true;
    }

    private static bool DefaultWardrobeIsCharacterSlotCommand(Caller caller, string[] args)
    {
        if (args.Length > 0)
        {
            Utils.NotifyCaller(caller, InvalidArgLength("0", args.Length));
            return false;
        }
        
        CfgDefaultWardrobeIsCharacterSlot = !CfgDefaultWardrobeIsCharacterSlot;
        Utils.NotifyCaller(caller, 
            $"{ClrSys}{VanityDresserMod.DefaultWardrobeIsCharacterSlot.Definition.Key}{ClrEnd} set to {ClrUsr}{CfgDefaultWardrobeIsCharacterSlot}{ClrEnd}.");
        
        return true;
    }

    private static bool DefaultWardrobeCommand(Caller caller, string[] args)
    {
        if (args.Length != 1)
        {
            Utils.NotifyCaller(caller, InvalidArgLength("1", args.Length));
            return false;
        }
        
        CfgDefaultWardrobe = args[0];
        Utils.NotifyCaller(caller, 
            $"{ClrSys}{VanityDresserMod.DefaultWardrobe.Definition.Key}{ClrEnd} set to {ClrUsr}{CfgDefaultWardrobe}{ClrEnd}.");

        return true;
    }

    private static bool CurrentWardrobeCommand(Caller caller, string[] args)
    {
        if (args.Length > 0)
        {
            Utils.NotifyCaller(caller, InvalidArgLength("0", args.Length));
            return false;
        }
        
        Utils.NotifyCaller(caller,
            $"{ClrUsr}{Helpers.GetDefaultWardrobe}{ClrEnd} : {ClrUsr}{CfgDefaultWardrobeIsCharacterSlot}{ClrEnd}");

        return true;
    }
}