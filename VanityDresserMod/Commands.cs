using System.Runtime.CompilerServices;
using System.Text;
using AtlyssCommandLib.API;

namespace VanityDresserMod;

internal class Commands
{
    private const string Root = "vd";
    private readonly Storage _data = new();
    
    [MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
    internal void RegisterCommands()
    {
        var commandRoot = new CommandProvider(Root, "Vanity Dresser commands");
        CommandProvider.Root.RegisterProvider(commandRoot);
        
        commandRoot.RegisterCommand("save", "Saves an outfit", SaveCommand);
        commandRoot.RegisterCommand("load", "Loads a saved outfit", LoadCommand);
        commandRoot.RegisterCommand("list", "Lists all saved outfits", ListCommand);
        commandRoot.RegisterCommand("delete", "Deletes a saved outfit", DeleteCommand);
    }

    private bool SaveCommand(Caller caller, string[] args)
    {
        if (args.Length != 1)
        {
            Utils.NotifyCaller(caller, $"Usage: {Root} save <outfitName>");
            return false;
        }

        Utils.NotifyCaller(caller, 
            _data.Save(args[0]) ? 
                $"New outfit saved as {args[0]}" : 
                $"Outfit {args[0]} already exists.");
        
        return true;
    }

    private bool LoadCommand(Caller caller, string[] args)
    {
        if (args.Length != 1)
        {
            Utils.NotifyCaller(caller, $"Usage: {Root} load <outfitName>");
            return false;
        }
        
        Utils.NotifyCaller(caller, 
            _data.Load(args[0]) ? 
                $"Loaded outfit {args[0]}" : 
                $"Outfit {args[0]} does not exist.");

        return true;
    }
    

    private bool ListCommand(Caller caller, string[] args)
    {
        if (args.Length > 0)
        {
            Utils.NotifyCaller(caller, $"Usage: {Root} list");
            return false;
        }

        var message = new StringBuilder();
        foreach (var entry in _data.GetOutfitNames())
        {
            message.AppendLine(entry);
        }

        Utils.NotifyCaller(caller, $"{message}");

        return true;
    }

    private bool DeleteCommand(Caller caller, string[] args)
    {
        if (args.Length != 1)
        {
            Utils.NotifyCaller(caller, $"Usage: {Root} delete <outfitName>");
            return false;
        }
        
        Utils.NotifyCaller(caller, 
            _data.Delete(args[0]) ? 
                $"Removed outfit {args[0]}" : 
                $"Outfit {args[0]} does not exist.");

        return true;
    }
}