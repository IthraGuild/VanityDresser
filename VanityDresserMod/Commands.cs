using static VanityDresser.CommandsHelper;
using System.Runtime.CompilerServices;
using System.Text;
using AtlyssCommandLib.API;

namespace VanityDresser;

internal class Commands
{
    //Cache and file management
    //Made internal so main can make the initial call to LoadFile(), due to logger initialization timing
    internal readonly Storage Data = new();
    
    //ModCommand object references to update help messages at runtime
    private ModCommand? _saveCommand;
    private ModCommand? _updateCommand;
    private ModCommand? _loadCommand;
    private ModCommand? _deleteCommand;
    private ModCommand? _renameCommand;
    private ModCommand? _listCommand;

    internal void UpdateHelpText()
    {
        //Normally shouldn't dig into private properties, but there's no other way to do this
        _saveCommand?.DetailedHelpMessage = PhraseCommandUsage(CmdSave, true);
        _updateCommand?.DetailedHelpMessage = PhraseCommandUsage(CmdUpdate, true);
        _loadCommand?.DetailedHelpMessage = PhraseCommandUsage(CmdLoad);
        _deleteCommand?.DetailedHelpMessage = PhraseCommandUsage(CmdDelete);
        _renameCommand?.DetailedHelpMessage = PhraseRenameUsage;
        _listCommand?.DetailedHelpMessage = PhraseListUsage;
    }
    
    //Utility
    
    private void ListOutfits(ref StringBuilder message, string? wardrobe, string? outfit)
    {
        var outfits = Data.GetOutfitNames(ref wardrobe, outfit);
        message.AppendLine($"{WrapWardrobe(wardrobe)}{ClrTxt("'s outfits", ClrMsg)}" +
                           $"{(outfit == null 
                               ? string.Empty 
                               : (ClrTxt(" that match ", ClrMsg) + ClrTxt(outfit, ClrHnt)))}" +
                           $"{ClrTxt(":", ClrMsg)}");
        var len = message.Length;
        foreach (var entry in outfits)
        {
            message.Append($"{ClrTxt(entry, ClrOut)}{TermSeparator}");
        }
        if (message.Length > len)
        {
            message.Remove(message.Length - TermSeparator.Length, TermSeparator.Length);
        }
    }

    //Commands
    
    [MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
    internal void RegisterCommands()
    {
        var commandRoot = new CommandProvider(CmdRoot, $"{ModInfo.NAME} commands.");
    
        CommandProvider.Root.RegisterProvider(commandRoot);
        CommandProvider.Root.RegisterAlias(CmdRootAlias, commandRoot);
        
        _saveCommand = commandRoot.RegisterCommand(CmdSave, 
            "Saves your current vanity items and dye to an outfit.", 
            PhraseCommandUsage(CmdSave, true), 
            SaveCommand);
        commandRoot.RegisterAlias(CmdSaveAlias, _saveCommand);
        _loadCommand = commandRoot.RegisterCommand(CmdLoad,
            "Loads an outfit.",
            PhraseCommandUsage(CmdLoad),
            LoadCommand);
        commandRoot.RegisterAlias(CmdLoadAlias, _loadCommand);
        _deleteCommand = commandRoot.RegisterCommand(CmdDelete, 
            "Removes an outfit.",
            PhraseCommandUsage(CmdDelete),
            DeleteCommand);
        commandRoot.RegisterAlias(CmdDeleteAlias, _deleteCommand);
        _updateCommand = commandRoot.RegisterCommand(CmdUpdate, 
            "Updates an outfit with your current vanity items and dye.", 
            PhraseCommandUsage(CmdUpdate, true), 
            UpdateCommand);
        commandRoot.RegisterAlias(CmdUpdateAlias, _updateCommand);
        _renameCommand = commandRoot.RegisterCommand(CmdRename,
            "Renames an outfit. Can move between wardrobes.",
            PhraseRenameUsage,
            RenameCommand);
        commandRoot.RegisterAlias(CmdRenameAlias, _renameCommand);
        commandRoot.RegisterAlias(CmdRenameWardrobeAlias,
            commandRoot.RegisterCommand(CmdRenameWardrobe,
                "Rename a wardrobe. Can merge with existing wardrobes.",
                $"{ClrTxt($"{TermUsage}{CmdRoot} {CmdRenameWardrobe}", ClrMsg)} " +
                $"{ClrTxt($"{TermWardrobe} {TermWardrobe}", ClrHnt)}",
                RenameWardrobeCommand));
        _listCommand = commandRoot.RegisterCommand(CmdList, 
            "Lists all outfits within a wardrobe. Can also search by nearest match.",
            PhraseListUsage,
            ListCommand);
        commandRoot.RegisterAlias(CmdListAlias, _listCommand);
        commandRoot.RegisterAlias(CmdListAllAlias,
            commandRoot.RegisterCommand(CmdListAll, 
                "Lists all outfits by wardrobe. Can also search by nearest match.",
                $"{ClrTxt($"{TermUsage}{CmdRoot} {CmdListAll} {TermOptionalOutfit}", ClrMsg)}",
                ListAllCommand));
        commandRoot.RegisterAlias(CmdListWardrobeAlias,
            commandRoot.RegisterCommand(CmdListWardrobe,
                "Lists all wardrobes. Can also search by nearest match.",
                PhraseListWardrobeUsage,
                ListWardrobeCommand));
        commandRoot.RegisterAlias(CmdReloadAlias,
            commandRoot.RegisterCommand(CmdReload,
                "Reloads outfit data from file.",
                $"{ClrTxt($"{TermUsage}{CmdRoot} {CmdReload}", ClrMsg)}",
                ReloadCommand));
    }
    
    private bool SaveCommand(Caller caller, string[] args)
    {
        if (!CheckArgsSaveUpdate(args, 
                out var err, 
                out var outfit, 
                out var wardrobe, 
                out var saveDye, 
                out var saveHbDye))
        {
            Utils.NotifyCaller(caller, err ?? NullError(CmdSave));
            return false;
        }
        
        Utils.NotifyCaller(caller,
            Data.Save(ref outfit, ref wardrobe, saveDye, saveHbDye)
                ? $"{ClrTxt("Saved outfit ", ClrMsg)}{OrderOutfitWardrobe(outfit, wardrobe)}" +
                  $"{ClrTxt(".", ClrMsg)}"
                : $"{ClrTxt("Outfit ", ClrErr)}{OrderOutfitWardrobe(outfit, wardrobe)}" +
                  $"{ClrTxt(" already exists.", ClrErr)}");

        return true;
    }

    private bool LoadCommand(Caller caller, string[] args)
    {
        if (!CheckArgsLoadDelete(args, out var err, out var outfit, out var wardrobe))
        {
            Utils.NotifyCaller(caller, err ?? NullError(CmdLoad));
            return false;
        }
        
        Utils.NotifyCaller(caller, 
            Data.Load(ref outfit, ref wardrobe) ? 
                $"{ClrTxt("Loaded outfit ", ClrMsg)}{OrderOutfitWardrobe(outfit, wardrobe)}" +
                $"{ClrTxt(".", ClrMsg)}" : 
                $"{ClrTxt("Outfit ", ClrErr)}{OrderOutfitWardrobe(outfit, wardrobe)}" +
                $"{ClrTxt(" not found in wardrobe.", ClrErr)}");

        return true;
    }
    
    private bool DeleteCommand(Caller caller, string[] args)
    {
        if (!CheckArgsLoadDelete(args, out var err, out var outfit, out var wardrobe))
        {
            Utils.NotifyCaller(caller, err ?? NullError(CmdDelete));
            return false;
        }
        
        Utils.NotifyCaller(caller, 
            Data.Delete(ref outfit, ref wardrobe) ? 
                $"{ClrTxt("Removed outfit ", ClrMsg)}{OrderOutfitWardrobe(outfit, wardrobe)}" +
                $"{ClrTxt(".", ClrMsg)}" : 
                $"{ClrTxt("Outfit ", ClrErr)}{OrderOutfitWardrobe(outfit, wardrobe)}" +
                $"{ClrTxt(" not found in wardrobe.", ClrErr)}");

        return true;
    }
    
    private bool UpdateCommand(Caller caller, string[] args)
    {
        if (!CheckArgsSaveUpdate(args, 
                out var err, 
                out var outfit, 
                out var wardrobe, 
                out var saveDye, 
                out var saveHbDye))
        {
            Utils.NotifyCaller(caller, err ?? NullError(CmdUpdate));
            return false;
        }
        
        Utils.NotifyCaller(caller,
            Data.Update(ref outfit, ref wardrobe, saveDye, saveHbDye)
                ? $"{ClrTxt("Updated outfit ", ClrMsg)}{OrderOutfitWardrobe(outfit, wardrobe)}" +
                  $"{ClrTxt(".", ClrMsg)}"
                : $"{ClrTxt("Outfit ", ClrErr)}{OrderOutfitWardrobe(outfit, wardrobe)}" +
                  $"{ClrTxt(" not found in wardrobe.", ClrErr)}");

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
                if (VanityDresser.AlwaysUseDefault.Value)
                {
                    goto default;
                }
                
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
                if (VanityDresser.AlwaysUseDefault.Value)
                {
                    goto default;
                }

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
                Utils.NotifyCaller(caller, InvalidArgLength(!VanityDresser.WardrobeFirst.Value 
                    ? "2-4" 
                    : "2", 
                    args.Length));
                return false;
        }

        var retVal = Data.RenameOutfit(ref oldOutfit, ref oldWardrobe, ref newOutfit, ref newWardrobe);
        switch (retVal)
        {
            case 0:
                Utils.NotifyCaller(caller, $"{ClrTxt("Renamed ", ClrMsg)}" +
                                           $"{OrderOutfitWardrobe(oldOutfit, oldWardrobe)}" +
                                           $"{ClrTxt(" to ", ClrMsg)}" +
                                           $"{OrderOutfitWardrobe(newOutfit, newWardrobe)}" +
                                           $"{ClrTxt(".", ClrMsg)}");
                break;
            case 1:
                Utils.NotifyCaller(caller, $"{ClrTxt("Outfit ", ClrErr)}" +
                                           $"{OrderOutfitWardrobe(oldOutfit, oldWardrobe)}" +
                                           $"{ClrTxt(" not found in wardrobe.", ClrErr)}");
                break;
            case 2:
                Utils.NotifyCaller(caller, 
                    $"{ClrTxt("Cannot rename outfit ", ClrErr)}" +
                    $"{OrderOutfitWardrobe(oldOutfit, oldWardrobe)}{ClrTxt(", outfit ", ClrErr)}{
                        OrderOutfitWardrobe(newOutfit, newWardrobe)}{ClrTxt(" already exists.", ClrErr)}");
                break;
            default:
                Utils.NotifyCaller(caller, UnhandledCase(retVal, CmdRename));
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
                Utils.NotifyCaller(caller, $"{ClrTxt("Wardrobe ", ClrMsg)}" +
                                           $"{WrapWardrobe(oldWardrobe)}{ClrTxt(" renamed to ", ClrMsg)}" +
                                           $"{WrapWardrobe(newWardrobe)}{ClrTxt(".", ClrMsg)}");
                break;
            case 1:
                Utils.NotifyCaller(caller, $"{ClrTxt("Wardrobe ", ClrErr)}" +
                                           $"{WrapWardrobe(oldWardrobe)}{ClrTxt(" not found.", ClrErr)}");
                break;
            case 2:
                Utils.NotifyCaller(caller, $"{ClrTxt("Wardrobe ", ClrMsg)}" +
                                           $"{WrapWardrobe(oldWardrobe)}{ClrTxt(" merged into ", ClrMsg)}" +
                                           $"{WrapWardrobe(newWardrobe)}{ClrTxt(".", ClrMsg)}");
                break;
            case 3:
                Utils.NotifyCaller(caller, $"{ClrTxt("Wardrobe ", ClrErr)}" +
                                           $"{WrapWardrobe(oldWardrobe)}" +
                                           $"{ClrTxt(" partially merged into ", ClrErr)}" +
                                           $"{WrapWardrobe(newWardrobe)}" +
                                           $"{ClrTxt(" due to outfit name conflicts.", ClrErr)}");
                break;
            default:
                Utils.NotifyCaller(caller, UnhandledCase(retVal, CmdRenameWardrobe));
                break;
        }

        return true;
    }

    private bool ListCommand(Caller caller, string[] args)
    {
        string? wardrobe = null;
        string? outfit = null;
        switch (args.Length)
        {
            case 0:
                break;
            case 1:
                if (VanityDresser.AlwaysUseDefault.Value)
                {
                    outfit = args[0];
                    break;
                }
                
                wardrobe = args[0];
                break;
            case 2:
                if (VanityDresser.AlwaysUseDefault.Value)
                {
                    goto default;
                }
                
                outfit = args[1];
                goto case 1;
            default:
                Utils.NotifyCaller(caller, InvalidArgLength(!VanityDresser.AlwaysUseDefault.Value 
                    ? "0 - 2" 
                    : "0 - 1", 
                    args.Length));
                return false;
        }

        var message = new StringBuilder();
        ListOutfits(ref message, wardrobe, outfit);
        
        VanityDresser.Log.LogDebug($"{message}");
        Utils.NotifyCaller(caller, $"{message}");

        return true;
    }

    private bool ListAllCommand(Caller caller, string[] args)
    {
        string? outfit = null;
        switch (args.Length)
        {
            case 0:
                break;
            case 1:
                outfit = args[0];
                break;
            default:
                Utils.NotifyCaller(caller, InvalidArgLength("0", args.Length));
                return false;
        }
        
        var message = new StringBuilder();
        message.AppendLine($"{ClrTxt("All outfits:", ClrMsg)}");
        foreach (var entry in Data.GetAllWardrobeNames(null))
        {
            ListOutfits(ref message, entry, outfit);
            message.AppendLine();
        }
        
        VanityDresser.Log.LogDebug($"{message}");
        Utils.NotifyCaller(caller, $"{message}");
        
        return true;
    }

    private bool ListWardrobeCommand(Caller caller, string[] args)
    {
        string? wardrobe = null;
        switch (args.Length)
        {
            case 0:
                break;
            case 1:
                if (VanityDresser.AlwaysUseDefault.Value)
                {
                    goto default;
                }
                
                wardrobe = args[0];
                break;
            default:
                Utils.NotifyCaller(caller, InvalidArgLength(!VanityDresser.AlwaysUseDefault.Value 
                        ? "0 - 1" 
                        : "0", 
                    args.Length));
                return false;
        }
        
        var message = new StringBuilder();
        message.AppendLine($"{ClrTxt("All wardrobes", ClrMsg)}" +
                           $"{(wardrobe == null 
                               ? string.Empty 
                               : (ClrTxt(" that match ", ClrMsg) + ClrTxt(wardrobe, ClrHnt)))}" +
                           $"{ClrTxt(":", ClrMsg)}");
        var len = message.Length;
        foreach (var entry in Data.GetAllWardrobeNames(wardrobe))
        {
            message.Append($"{WrapWardrobe(entry)}{TermSeparator}");
        }
        if (message.Length > len)
        {
            message.Remove(message.Length - TermSeparator.Length, TermSeparator.Length);
        }
        VanityDresser.Log.LogDebug($"{message}");
        Utils.NotifyCaller(caller, $"{message}");
        
        return true;
    }

    private bool ReloadCommand(Caller caller, string[] args)
    {
        if (args.Length != 0)
        {
            Utils.NotifyCaller(caller, InvalidArgLength("0", args.Length));
            return false;
        }
        
        Utils.NotifyCaller(caller,
            Data.LoadFile() ?
                $"{ClrTxt("Outfit data reloaded from file.", ClrMsg)}" :
                $"{ClrTxt("Reload failed!", ClrErr)}");

        return true;
    }
}