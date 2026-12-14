using System.Runtime.CompilerServices;
using System.Text;
using AtlyssCommandLib.API;

namespace VanityDresser;

internal class Commands
{
    //Cache and file management
    //Made internal so main can make the initial call to LoadFile(), due to logger initialization timing
    internal readonly Storage Data = new();
    
    //Command strings and their aliases
    private const string CmdRoot = "vd";
    private const string CmdRootAlias = "VanityDresser";
    private const string CmdSave = "save";
    private readonly string[] _cmdSaveAlias = 
        ["sav", 
        "register", 
        "tag",
        "add"];
    private const string CmdUpdate = "update";
    private readonly string[] _cmdUpdateAlias =
        ["upd",
        "overwrite", 
        "rewrite", 
        "redo"];
    private const string CmdLoad = "load";
    private readonly string[] _cmdLoadAlias = 
        ["lod", 
        "equip", 
        "wear",
        "use"];
    private const string CmdDelete = "delete";
    private readonly string[] _cmdDeleteAlias = 
        ["del", 
        "remove", 
        "burn"];
    private const string CmdRename = "rename";
    private readonly string[] _cmdRenameAlias =
        ["rnm"];
    private const string CmdRenameWardrobe = "renameWardrobe";
    private readonly string[] _cmdRenameWardrobeAlias =
        ["rnw",
        "renameWdr",
        "migrate",
        "merge"];
    private const string CmdList = "list";
    private readonly string[] _cmdListAlias = 
        ["lst", 
        "browse"];
    private const string CmdListAll = "listAll";
    private readonly string[] _cmdListAllAlias = 
        ["lsa", 
        "browseAll"];
    private const string CmdListWardrobe = "listWardrobe";
    private readonly string[] _cmdListWardrobeAlias =
        ["lsw",
        "listWdr",
        "listWardrobes",
        "browseWdr",
        "browseWardrobe",
        "browseWardrobes"];
    private const string CmdReload = "reload";
    private readonly string[] _cmdReloadAlias = 
        ["rld", 
        "initialize", 
        "init",
        "refresh"];

    //Common terms & phrases
    private const string TermUsage = "Usage: /";
    private const string TermWardrobe = "<wardrobe>";
    internal const string TermOptionalWardrobe = "<optional:wardrobe>";
    internal const string TermOutfit = "<outfit>";
    private static string PhraseOptionalWardrobeOutfit => VanityDresser.WardrobeFirst.Value ? 
        $"{TermOptionalWardrobe} {TermOutfit}" : 
        $"{TermOutfit} {TermOptionalWardrobe}";

    private static string PhraseCommandUsage(string command) => 
        $"{TermUsage}{Helpers.ClrSys}{CmdRoot} {command}{Helpers.ClrEnd} {Helpers.ClrUsr}{
            PhraseOptionalWardrobeOutfit}{Helpers.ClrEnd}";
    private static string PhraseRenameUsage(string command) => 
        $"{TermUsage}{Helpers.ClrSys}{CmdRoot} {command}{Helpers.ClrEnd} {Helpers.ClrUsr}{
            PhraseOptionalWardrobeOutfit} {PhraseOptionalWardrobeOutfit}{Helpers.ClrEnd}";
    
    //Error reporting
    private static string InvalidArgLength(string expected, int received) => 
        $"{Helpers.ClrErr}Expected {Helpers.ClrEnd}{Helpers.ClrSys}{expected}{Helpers.ClrEnd}{
            Helpers.ClrErr} argument(s), but received {Helpers.ClrEnd}{Helpers.ClrUsr}{received}{Helpers.ClrEnd}{
                Helpers.ClrErr}.{Helpers.ClrEnd}";

    private static string UnhandledCase(int caseNum, string func) => 
        $"Unhandled case {caseNum} reached in {func} command. Notify the author!";
    
    //ModCommand object references to update help messages at runtime
    private ModCommand? _saveCommand;
    private ModCommand? _updateCommand;
    private ModCommand? _loadCommand;
    private ModCommand? _deleteCommand;
    private ModCommand? _renameCommand;

    internal void UpdateHelpText()
    {
        //Normally shouldn't dig into private properties, but there's no other way to do this
        _saveCommand?.DetailedHelpMessage = PhraseCommandUsage(CmdSave);
        _updateCommand?.DetailedHelpMessage = PhraseCommandUsage(CmdUpdate);
        _loadCommand?.DetailedHelpMessage = PhraseCommandUsage(CmdLoad);
        _deleteCommand?.DetailedHelpMessage = PhraseCommandUsage(CmdDelete);
        _renameCommand?.DetailedHelpMessage = PhraseRenameUsage(CmdRename);
    }
    
    [MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
    internal void RegisterCommands()
    {
        var commandRoot = new CommandProvider(CmdRoot, $"{ModInfo.NAME} commands.");
    
        CommandProvider.Root.RegisterProvider(commandRoot);
        CommandProvider.Root.RegisterAlias(CmdRootAlias, commandRoot);
        
        _saveCommand = commandRoot.RegisterCommand(CmdSave, 
            "Saves your current vanity items to an outfit.", 
            PhraseCommandUsage(CmdSave), 
            SaveCommand);
        commandRoot.RegisterAlias(_cmdSaveAlias, _saveCommand);
        _updateCommand = commandRoot.RegisterCommand(CmdUpdate, 
            "Updates an outfit with your current vanity items.", 
            PhraseCommandUsage(CmdUpdate), 
            UpdateCommand);
        commandRoot.RegisterAlias(_cmdUpdateAlias, _updateCommand);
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
        _renameCommand = commandRoot.RegisterCommand(CmdRename,
            "Renames an outfit. Can move between wardrobes.",
            PhraseRenameUsage(CmdRename),
            RenameCommand);
        commandRoot.RegisterAlias(_cmdRenameAlias, _renameCommand);
        commandRoot.RegisterAlias(_cmdRenameWardrobeAlias,
            commandRoot.RegisterCommand(CmdRenameWardrobe,
                "Rename a wardrobe. Can merge with existing wardrobes.",
                $"{TermUsage}{Helpers.ClrSys}{CmdRoot} {CmdRenameWardrobe}{Helpers.ClrEnd} {
                    Helpers.ClrUsr}{TermWardrobe} {TermWardrobe}{Helpers.ClrEnd}",
                RenameWardrobeCommand));
        commandRoot.RegisterAlias(_cmdListAlias,
            commandRoot.RegisterCommand(CmdList, 
                "Lists all outfits within a wardrobe.",
                $"{TermUsage}{Helpers.ClrSys}{CmdRoot} {CmdList}{Helpers.ClrEnd} {Helpers.ClrUsr}{
                    TermOptionalWardrobe}{Helpers.ClrEnd}",
                ListCommand));
        commandRoot.RegisterAlias(_cmdListAllAlias,
            commandRoot.RegisterCommand(CmdListAll, 
                "Lists all outfits by wardrobe.",
                $"{TermUsage}{Helpers.ClrSys}{CmdRoot} {CmdListAll}{Helpers.ClrEnd}",
                ListAllCommand));
        commandRoot.RegisterAlias(_cmdListWardrobeAlias,
            commandRoot.RegisterCommand(CmdListWardrobe,
                "Lists all wardrobes.",
                $"{TermUsage}{Helpers.ClrSys}{CmdRoot} {CmdListWardrobe}{Helpers.ClrEnd}",
                ListWardrobeCommand));
        commandRoot.RegisterAlias(_cmdReloadAlias,
            commandRoot.RegisterCommand(CmdReload,
                "Reloads outfit data from file.",
                $"{TermUsage}{Helpers.ClrSys}{CmdRoot} {CmdReload}{Helpers.ClrEnd}",
                ReloadCommand));
    }

    private bool SaveCommand(Caller caller, string[] args)
    {
        string outfit;
        string? wardrobe = null;
        
        //This code block appears multiple times,
        //but I'm not quite sure how to factor it out into a helper function due to how many variables it'd require
        switch (args.Length)
        {
            case 1:
                outfit = args[0];
                break;
            case 2:
                if (VanityDresser.WardrobeFirst.Value)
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
            Data.Save(ref outfit, ref wardrobe)
                ? $"Saved outfit {Helpers.OrderOutfitWardrobe(outfit, wardrobe)}."
                : $"{Helpers.ClrErr}Outfit {Helpers.ClrEnd}{Helpers.OrderOutfitWardrobe(outfit, wardrobe)}{
                    Helpers.ClrErr} already exists.{Helpers.ClrEnd}");

        return true;
    }

    private bool UpdateCommand(Caller caller, string[] args)
    {
        string outfit;
        string? wardrobe = null;
        
        switch (args.Length)
        {
            case 1:
                outfit = args[0];
                break;
            case 2:
                if (VanityDresser.WardrobeFirst.Value)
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
            Data.Update(ref outfit, ref wardrobe)
                ? $"Updated outfit {Helpers.OrderOutfitWardrobe(outfit, wardrobe)}."
                : $"{Helpers.ClrErr}Outfit {Helpers.ClrEnd}{Helpers.OrderOutfitWardrobe(outfit, wardrobe)}{
                    Helpers.ClrErr} not found in wardrobe.{Helpers.ClrEnd}");

        return true;
    }

    private bool LoadCommand(Caller caller, string[] args)
    {
        string outfit;
        string? wardrobe = null;
        
        switch (args.Length)
        {
            case 1:
                outfit = args[0];
                break;
            case 2:
                if (VanityDresser.WardrobeFirst.Value)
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
            Data.Load(ref outfit, ref wardrobe) ? 
                $"Loaded outfit {Helpers.OrderOutfitWardrobe(outfit, wardrobe)}." : 
                $"{Helpers.ClrErr}Outfit {Helpers.ClrEnd}{Helpers.OrderOutfitWardrobe(outfit, wardrobe)}{
                    Helpers.ClrErr} not found in wardrobe.{Helpers.ClrEnd}");

        return true;
    }
    

    private bool ListCommand(Caller caller, string[] args)
    {
        string? wardrobe = null;
        switch (args.Length)
        {
            case 0:
                break;
            case 1:
                wardrobe = args[0];
                break;
            default:
                Utils.NotifyCaller(caller, InvalidArgLength("0-1", args.Length));
                return false;
        }

        var names = Data.GetOutfitNames(ref wardrobe);
        var message = new StringBuilder();
        message.AppendLine($"{Helpers.WrapWardrobe(wardrobe)}'s outfits:");
        foreach (var entry in names)
        {
            message.AppendLine($"{Helpers.ClrUsr}{entry}{Helpers.ClrEnd}");
        }
        VanityDresser.Log.LogDebug($"{message}");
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
        foreach (var entry in Data.GetAllOutfitNames(Helpers.ClrUsr, Helpers.ClrWrp))
        {
            message.AppendLine($"{entry}");
        }
        VanityDresser.Log.LogDebug($"{message}");
        Utils.NotifyCaller(caller, $"{message}");
        
        return true;
    }

    private bool ListWardrobeCommand(Caller caller, string[] args)
    {
        if (args.Length != 0)
        {
            Utils.NotifyCaller(caller, InvalidArgLength("0", args.Length));
            return false;
        }
        
        var message = new StringBuilder();
        message.AppendLine("All wardrobes:");
        foreach (var entry in Data.GetAllWardrobeNames())
        {
            message.AppendLine($"{Helpers.WrapWardrobe(entry)}");
        }
        VanityDresser.Log.LogDebug($"{message}");
        Utils.NotifyCaller(caller, $"{message}");
        
        return true;
    }

    private bool DeleteCommand(Caller caller, string[] args)
    {
        string outfit;
        string? wardrobe = null;
        
        switch (args.Length)
        {
            case 1:
                outfit = args[0];
                break;
            case 2:
                if (VanityDresser.WardrobeFirst.Value)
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
            Data.Delete(ref outfit, ref wardrobe) ? 
                $"Removed outfit {Helpers.OrderOutfitWardrobe(outfit, wardrobe)}." : 
                $"{Helpers.ClrErr}Outfit {Helpers.ClrEnd}{Helpers.OrderOutfitWardrobe(outfit, wardrobe)}{
                    Helpers.ClrErr} not found in wardrobe.{Helpers.ClrEnd}");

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
            Data.LoadFile() ?
                "Outfit data reloaded from file." :
                $"{Helpers.ClrErr}Reload failed!{Helpers.ClrEnd}");

        return true;
    }

    private bool RenameCommand(Caller caller, string[] args)
    {
        string oldOutfit;
        string newOutfit;
        string? oldWardrobe = null;
        string? newWardrobe = null;

        switch (args.Length)
        {
            case 2:
                oldOutfit = args[0];
                newOutfit = args[1];
                break;
            case 3:
                if (VanityDresser.WardrobeFirst.Value)
                {
                    oldWardrobe = args[0];
                    oldOutfit = args[1];
                }
                else
                {
                    oldOutfit = args[0];
                    oldWardrobe = args[1];
                }
                newOutfit = args[2];
                break;
            case 4:
                if (VanityDresser.WardrobeFirst.Value)
                {
                    oldWardrobe = args[0];
                    oldOutfit = args[1];
                    newWardrobe = args[2];
                    newOutfit = args[3];
                }
                else
                {
                    oldOutfit = args[0];
                    oldWardrobe = args[1];
                    newOutfit = args[2];
                    newWardrobe = args[3];
                }
                break;
            default:
                Utils.NotifyCaller(caller, InvalidArgLength("2-4", args.Length));
                return false;
        }

        var retVal = Data.RenameOutfit(ref oldOutfit, ref oldWardrobe, ref newOutfit, ref newWardrobe);
        switch (retVal)
        {
            case 0:
                Utils.NotifyCaller(caller, $"Renamed {Helpers.OrderOutfitWardrobe(oldOutfit, oldWardrobe)} to {
                    Helpers.OrderOutfitWardrobe(newOutfit, newWardrobe)}.");
                break;
            case 1:
                Utils.NotifyCaller(caller, 
                    $"{Helpers.ClrErr}Outfit {Helpers.ClrEnd}{Helpers.OrderOutfitWardrobe(oldOutfit, 
                        oldWardrobe)}{Helpers.ClrErr} not found in wardrobe.{Helpers.ClrEnd}");
                break;
            case 2:
                Utils.NotifyCaller(caller, 
                    $"{Helpers.ClrErr}Cannot rename outfit {Helpers.ClrEnd}{Helpers.OrderOutfitWardrobe(
                        oldOutfit, oldWardrobe)}{Helpers.ClrErr}, outfit {Helpers.ClrEnd}{Helpers.OrderOutfitWardrobe(
                        newOutfit, newWardrobe)}{Helpers.ClrErr} already exists.{Helpers.ClrEnd}");
                break;
            default:
                Utils.NotifyCaller(caller, UnhandledCase(retVal, "Rename"));
                break;
        }
        
        return true;
    }

    private bool RenameWardrobeCommand(Caller caller, string[] args)
    {
        if (args.Length != 2)
        {
            Utils.NotifyCaller(caller, InvalidArgLength("2", args.Length));
            return false;
        }
        var oldWardrobe = args[0];
        var newWardrobe = args[1];

        var retVal = Data.RenameWardrobe(ref oldWardrobe, ref newWardrobe);
        switch (retVal)
        {
            case 0:
                Utils.NotifyCaller(caller, $"Wardrobe {Helpers.WrapWardrobe(oldWardrobe)} renamed to {
                    Helpers.WrapWardrobe(newWardrobe)}.");
                break;
            case 1:
                Utils.NotifyCaller(caller, $"{Helpers.ClrErr}Wardrobe {Helpers.ClrEnd}{
                    Helpers.WrapWardrobe(oldWardrobe)}{Helpers.ClrErr} not found.{Helpers.ClrEnd}");
                break;
            case 2:
                Utils.NotifyCaller(caller, $"Wardrobe {Helpers.WrapWardrobe(oldWardrobe)} merged into {
                    Helpers.WrapWardrobe(newWardrobe)}.");
                break;
            case 3:
                Utils.NotifyCaller(caller, $"{Helpers.ClrErr}Wardrobe {Helpers.ClrEnd}{
                    Helpers.WrapWardrobe(oldWardrobe)}{Helpers.ClrErr} partially merged into {Helpers.ClrEnd}{
                        Helpers.WrapWardrobe(newWardrobe)}{Helpers.ClrErr} due to outfit name conflicts.{
                            Helpers.ClrEnd}");
                break;
            default:
                Utils.NotifyCaller(caller, UnhandledCase(retVal, "RenameWardrobe"));
                break;
        }

        return true;
    }
}