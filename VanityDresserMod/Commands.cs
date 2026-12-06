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
    private const string CmdList = "list";
    private readonly string[] _cmdListAlias = 
        ["lst", 
        "browse", 
        "catalogue"];
    private const string CmdDelete = "delete";
    private readonly string[] _cmdDeleteAlias = 
        ["del", 
        "remove", 
        "burn"];
    private const string CmdReload = "reload";
    private readonly string[] _cmdReloadAlias = 
        ["rld", 
        "initialize", 
        "init"];
    private const string CmdNamespaceFirst = "namespaceFirst";
    private readonly string[] _cmdNamespaceFirstAlias = 
        ["nsf"];
    private const string CmdDefaultNamespace = "defaultNamespace";
    private readonly string[] _cmdDefaultNamespaceAlias = 
        ["dns", 
        "namespace", 
        "ns"];
    private const string CmdDefaultNamespaceIsCharacterSlot = "defaultNamespaceIsCharacterSlot";
    private readonly string[] _cmdDefaultNamespaceIsCharacterSlotAlias = 
        ["dcs", 
        "namespaceIsSlot",
        "namespaceIsCharacterSlot",
        "namespaceIsCharSlot",
        "namespaceIsChar",
        "defaultNamespaceIsCharacter",
        "defaultNamespaceIsChar",
        "defaultNamespaceIsSlot", 
        "defaultNamespaceIsCharSlot"];

    //Common terms & phrases
    private const string TermUsage = "Usage: /";
    private const string TermNamespace = "<namespace>";
    internal const string TermOptionalNamespace = "<optional:namespace>";
    internal const string TermOutfitName = "<outfitName>";
    private static string PhraseOptionalNamespaceOutfitName => CfgNamespaceFirst ? 
        $"{TermOptionalNamespace} {TermOutfitName}" : 
        $"{TermOutfitName} {TermOptionalNamespace}";
    private static string PhraseCommandUsage(string command) => $"{TermUsage}{ClrSys}{CmdRoot} {command}{ClrEnd} {ClrUsr}{PhraseOptionalNamespaceOutfitName}{ClrEnd}";
    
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
    private static bool CfgNamespaceFirst
    {
        get => VanityDresserMod.NamespaceFirst.Value;
        set => VanityDresserMod.NamespaceFirst.Value = value;
    }

    private static bool CfgDefaultNamespaceIsCharacterSlot
    {
        get => VanityDresserMod.DefaultNamespaceIsCharacterSlot.Value;
        set => VanityDresserMod.DefaultNamespaceIsCharacterSlot.Value = value;
    }

    private static string CfgDefaultNamespace
    {
        get => VanityDresserMod.DefaultNamespace.Value;
        set => VanityDresserMod.DefaultNamespace.Value = value; //Sanitize?
    }
    
    //ModCommand object references to update help messages at runtime
    private ModCommand? _saveCommand;
    private ModCommand? _loadCommand;
    private ModCommand? _deleteCommand;
    
    [MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
    internal void RegisterCommands()
    {
        //Performing this outside the constructor so the logger is guaranteed initialized
        _data.LoadFile();

        var commandRoot = new CommandProvider(CmdRoot, $"{ModInfo.NAME} commands.");
    
        CommandProvider.Root.RegisterProvider(commandRoot);
        CommandProvider.Root.RegisterAlias(CmdRootAlias, commandRoot);
        
        _saveCommand = commandRoot.RegisterCommand(CmdSave, 
            "Saves your currently equipped vanity items as an outfit with the given name.", 
            PhraseCommandUsage(CmdSave), 
            SaveCommand);
        commandRoot.RegisterAlias(_cmdSaveAlias, _saveCommand);
        _loadCommand = commandRoot.RegisterCommand(CmdLoad,
            "Loads a saved outfit by name.",
            PhraseCommandUsage(CmdLoad),
            LoadCommand);
        commandRoot.RegisterAlias(_cmdLoadAlias, _loadCommand);
        commandRoot.RegisterAlias(_cmdListAlias,
            commandRoot.RegisterCommand(CmdList, 
            "Lists all saved outfits. Optionally lists all outfits within a given namespace.",
            $"{TermUsage}{ClrSys}{CmdRoot} {CmdList}{ClrEnd} {ClrUsr}{TermOptionalNamespace}{ClrEnd}",
            ListCommand));
        _deleteCommand = commandRoot.RegisterCommand(CmdDelete,
            "Removes a saved outfit by name.",
            PhraseCommandUsage(CmdDelete),
            DeleteCommand);
        commandRoot.RegisterAlias(_cmdDeleteAlias, _deleteCommand);
        commandRoot.RegisterAlias(_cmdReloadAlias,
            commandRoot.RegisterCommand(CmdReload,
            "Reloads outfit data from file.",
            $"{TermUsage}{ClrSys}{CmdRoot} {CmdReload}{ClrEnd}",
            ReloadCommand));
        commandRoot.RegisterAlias(_cmdNamespaceFirstAlias,
            commandRoot.RegisterCommand(CmdNamespaceFirst,
            $"Toggles {VanityDresserMod.NamespaceFirst.Definition.Key} behavior; whether commands use {TermOptionalNamespace} {TermOutfitName} or {TermOutfitName} {TermOptionalNamespace} format.",
            $"{TermUsage}{ClrSys}{CmdRoot} {CmdNamespaceFirst}{ClrEnd}",
            NamespaceFirstCommand));
        commandRoot.RegisterAlias(_cmdDefaultNamespaceAlias,
            commandRoot.RegisterCommand(CmdDefaultNamespace,
            $"Sets the {VanityDresserMod.DefaultNamespace.Definition.Key} string; what namespace is used when none is provided.",
            $"{TermUsage}{ClrSys}{CmdRoot} {CmdDefaultNamespace}{ClrEnd} {ClrUsr}{TermNamespace}{ClrEnd}",
            DefaultNamespaceCommand));
        commandRoot.RegisterAlias(_cmdDefaultNamespaceIsCharacterSlotAlias,
            commandRoot.RegisterCommand(CmdDefaultNamespaceIsCharacterSlot,
            $"Toggles {VanityDresserMod.DefaultNamespaceIsCharacterSlot.Definition.Key} behavior; does what it says on the tin. Overrides {VanityDresserMod.DefaultNamespace.Definition.Key} setting.",
            $"{TermUsage}{ClrSys}{CmdRoot} {CmdDefaultNamespaceIsCharacterSlot}{ClrEnd}",
            DefaultNamespaceIsCharacterSlotCommand));
    }

    private bool SaveCommand(Caller caller, string[] args)
    {
        if (args.Length is < 1 or > 2)
        {
            Utils.NotifyCaller(caller, InvalidArgLength("1-2", args.Length));
            return false;
        }

        Utils.NotifyCaller(caller, 
            _data.Save(args[0]) ? 
                $"New outfit saved as {ClrUsr}{args[0]}{ClrEnd}." : 
                $"{ClrErr}Outfit {ClrEnd}{ClrUsr}{args[0]}{ClrEnd}{ClrErr} already exists.{ClrEnd}");
        
        return true;
    }

    private bool LoadCommand(Caller caller, string[] args)
    {
        if (args.Length is < 1 or > 2)
        {
            Utils.NotifyCaller(caller, InvalidArgLength("1-2", args.Length));
            return false;
        }
        
        Utils.NotifyCaller(caller, 
            _data.Load(args[0]) ? 
                $"Loaded outfit {ClrUsr}{args[0]}{ClrEnd}." : 
                $"{ClrErr}Outfit {ClrEnd}{ClrUsr}{args[0]}{ClrEnd}{ClrErr} does not exist.{ClrEnd}");

        return true;
    }
    

    private bool ListCommand(Caller caller, string[] args)
    {
        if (args.Length is < 0 or > 1)
        {
            Utils.NotifyCaller(caller, InvalidArgLength("0-1", args.Length));
            return false;
        }

        var message = new StringBuilder();
        message.AppendLine("List of outfits:");
        foreach (var entry in _data.GetOutfitNames())
        {
            message.AppendLine(entry);
        }

        Utils.NotifyCaller(caller, $"{message}");

        return true;
    }

    private bool DeleteCommand(Caller caller, string[] args)
    {
        if (args.Length is < 1 or > 2)
        {
            Utils.NotifyCaller(caller, InvalidArgLength("1-2", args.Length));
            return false;
        }
        
        Utils.NotifyCaller(caller, 
            _data.Delete(args[0]) ? 
                $"Removed outfit {ClrUsr}{args[0]}{ClrEnd}." : 
                $"{ClrErr}Outfit {ClrEnd}{ClrUsr}{args[0]}{ClrEnd}{ClrErr} does not exist.{ClrEnd}");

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

    private bool NamespaceFirstCommand(Caller caller, string[] args)
    {
        if (args.Length > 0)
        {
            Utils.NotifyCaller(caller, InvalidArgLength("0", args.Length));
            return false;
        }
        
        CfgNamespaceFirst = !CfgNamespaceFirst;
        
        //Update help messages
        _saveCommand?.DetailedHelpMessage = PhraseCommandUsage(CmdSave);
        _loadCommand?.DetailedHelpMessage = PhraseCommandUsage(CmdLoad);
        _deleteCommand?.DetailedHelpMessage = PhraseCommandUsage(CmdDelete);
        
        Utils.NotifyCaller(caller, 
            $"{ClrSys}{VanityDresserMod.NamespaceFirst.Definition.Key}{ClrEnd} has been set to {ClrUsr}{CfgNamespaceFirst}{ClrEnd}.");
        
        return true;
    }

    private static bool DefaultNamespaceIsCharacterSlotCommand(Caller caller, string[] args)
    {
        if (args.Length > 0)
        {
            Utils.NotifyCaller(caller, InvalidArgLength("0", args.Length));
            return false;
        }
        
        CfgDefaultNamespaceIsCharacterSlot = !CfgDefaultNamespaceIsCharacterSlot;
        Utils.NotifyCaller(caller, 
            $"{ClrSys}{VanityDresserMod.DefaultNamespaceIsCharacterSlot.Definition.Key}{ClrEnd} has been set to {ClrUsr}{CfgDefaultNamespaceIsCharacterSlot}{ClrEnd}.");
        
        return true;
    }

    private static bool DefaultNamespaceCommand(Caller caller, string[] args)
    {
        if (args.Length != 1)
        {
            Utils.NotifyCaller(caller, InvalidArgLength("1", args.Length));
            return false;
        }
        
        CfgDefaultNamespace = args[0];
        Utils.NotifyCaller(caller, 
            $"{ClrSys}{VanityDresserMod.DefaultNamespace.Definition.Key}{ClrEnd} has been set to {ClrUsr}{CfgDefaultNamespace}{ClrEnd}.");

        return true;
    }
}