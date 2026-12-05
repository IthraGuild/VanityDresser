using System.Runtime.CompilerServices;
using System.Text;
using AtlyssCommandLib.API;

namespace VanityDresserMod;

internal class Commands
{
    private const string Root = "vd";
    private const string RootAlias = "vanitydresser";
    private readonly Storage _data = new();
    
    [MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
    internal void RegisterCommands()
    {
        //Performing this outside the constructor so the logger is guaranteed initialized
        _data.LoadFile();
        
        var commandRoot = new CommandProvider(Root, "Vanity Dresser commands");
        CommandProvider.Root.RegisterProvider(commandRoot);
        CommandProvider.Root.RegisterAlias(RootAlias, commandRoot);
        
        commandRoot.RegisterAlias(["sv"], 
            commandRoot.RegisterCommand("save", 
            "Saves an outfit", 
            $"Usage: {Root} save <outfitName>", 
            SaveCommand));
        commandRoot.RegisterAlias(["ld"],
            commandRoot.RegisterCommand("load", 
            "Loads a saved outfit", 
            $"Usage: {Root} load <outfitName>",
            LoadCommand));
        commandRoot.RegisterAlias(["ls"],
            commandRoot.RegisterCommand("list", 
            "Lists all saved outfits",
            $"Usage: {Root} list",
            ListCommand));
        commandRoot.RegisterAlias(["dl"],
            commandRoot.RegisterCommand("delete", 
            "Deletes a saved outfit", 
            $"Usage: {Root} delete <outfitName>",
            DeleteCommand));
        commandRoot.RegisterAlias(["rl"],
            commandRoot.RegisterCommand("reload",
            "Reloads outfit data from file.",
            $"Usage: {Root} reload",
            ReloadCommand));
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

    private bool ReloadCommand(Caller caller, string[] args)
    {
        if (args.Length > 0)
        {
            Utils.NotifyCaller(caller, $"Usage: {Root} reload");
            return false;
        }
        
        Utils.NotifyCaller(caller,
            _data.LoadFile() ?
                "Outfit data reloaded from file." :
                "Reload failed!");

        return true;
    }
}